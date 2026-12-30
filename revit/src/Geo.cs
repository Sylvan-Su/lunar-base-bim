using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Autodesk.Revit.DB;

namespace LunarBIM
{
    public static class Log
    {
        public static readonly string Dir = @"D:\BIM课程\.tmp_bim";
        public static readonly string Path = Dir + @"\revit_addin.log";

        public static void W(string msg)
        {
            try
            {
                Directory.CreateDirectory(Dir);
                File.AppendAllText(Path, DateTime.Now.ToString("HH:mm:ss") + "  " + msg + Environment.NewLine, Encoding.UTF8);
            }
            catch { }
        }
    }

    // 纯数学工具：所有坐标以“米”为单位，写面时才换算成 Revit 内部单位
    public static class G
    {
        public const double D2R = Math.PI / 180.0;

        public static double M(double m) { return UnitUtils.ConvertToInternalUnits(m, DisplayUnitType.DUT_METERS); }
        public static XYZ P(double x, double y, double z) { return new XYZ(x, y, z); }
        public static XYZ Q(XYZ p) { return new XYZ(M(p.X), M(p.Y), M(p.Z)); }
        public static XYZ Add(XYZ a, XYZ b) { return new XYZ(a.X + b.X, a.Y + b.Y, a.Z + b.Z); }
        public static XYZ Sub(XYZ a, XYZ b) { return new XYZ(a.X - b.X, a.Y - b.Y, a.Z - b.Z); }
        public static XYZ Mul(XYZ a, double s) { return new XYZ(a.X * s, a.Y * s, a.Z * s); }
        public static double Dot(XYZ a, XYZ b) { return a.X * b.X + a.Y * b.Y + a.Z * b.Z; }
        public static XYZ Cross(XYZ a, XYZ b) { return new XYZ(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X); }
        public static double Len(XYZ a) { return Math.Sqrt(a.X * a.X + a.Y * a.Y + a.Z * a.Z); }
        public static XYZ Unit(XYZ a)
        {
            double l = Len(a);
            if (l < 1e-12) return new XYZ(0, 0, 0);
            return new XYZ(a.X / l, a.Y / l, a.Z / l);
        }
        public static XYZ RotZ(XYZ p, double deg)
        {
            double a = deg * D2R, c = Math.Cos(a), s = Math.Sin(a);
            return new XYZ(p.X * c - p.Y * s, p.X * s + p.Y * c, p.Z);
        }
        public static XYZ RotX(XYZ p, double deg)
        {
            double a = deg * D2R, c = Math.Cos(a), s = Math.Sin(a);
            return new XYZ(p.X, p.Y * c - p.Z * s, p.Y * s + p.Z * c);
        }
        public static XYZ RotY(XYZ p, double deg)
        {
            double a = deg * D2R, c = Math.Cos(a), s = Math.Sin(a);
            return new XYZ(p.X * c + p.Z * s, p.Y, -p.X * s + p.Z * c);
        }
        public static XYZ Rot(XYZ p, double yawDeg, double pitchDeg)
        {
            return RotZ(RotX(p, pitchDeg), yawDeg);
        }
        public static XYZ Polar(double r, double deg, double z)
        {
            double a = deg * D2R;
            return new XYZ(r * Math.Cos(a), r * Math.Sin(a), z);
        }
        public static double Area2(XYZ a, XYZ b, XYZ c)
        {
            return 0.5 * Len(Cross(Sub(b, a), Sub(c, a)));
        }
        public static double Rnd(Random r, double a, double b) { return a + (b - a) * r.NextDouble(); }
    }

    // 同一 Zone 共享一组按材质分桶的 TessellatedShapeBuilder；
    // Mesh 只是“带默认材质”的写入视图，Tri/Quad 可逐面指定材质。
    public class Mesh
    {
        readonly Dictionary<ElementId, TessellatedShapeBuilder> _b;
        readonly ElementId _def;
        readonly Action _count;

        readonly string _zone;

        public Mesh(Dictionary<ElementId, TessellatedShapeBuilder> bucket, ElementId def, Action count, string zone)
        {
            _b = bucket;
            _def = def;
            _count = count;
            _zone = zone;
        }

        TessellatedShapeBuilder B(ElementId mat)
        {
            ElementId key = mat ?? _def;
            TessellatedShapeBuilder b;
            if (!_b.TryGetValue(key, out b))
            {
                b = new TessellatedShapeBuilder();
                b.OpenConnectedFaceSet(false);
                _b[key] = b;
            }
            return b;
        }

        public void Tri(XYZ a, XYZ b, XYZ c, ElementId mat = null)
        {
            if (G.Area2(a, b, c) < 1e-7) return;
            ElementId mm = mat ?? _def;
            B(mm).AddFace(new TessellatedFace(new XYZ[] { G.Q(a), G.Q(b), G.Q(c) }, mm));
            MeshRecorder.Add(a, b, c, mm, _zone);
            _count();
        }

        public void Quad(XYZ a, XYZ b, XYZ c, XYZ d, ElementId mat = null)
        {
            Tri(a, b, c, mat);
            Tri(a, c, d, mat);
        }
    }

    // 一个 Zone = 一张 DirectShape
    public class Zone
    {
        readonly Document _doc;
        readonly string _name;
        readonly Dictionary<ElementId, TessellatedShapeBuilder> _bucket = new Dictionary<ElementId, TessellatedShapeBuilder>();
        int _faces;

        public Zone(Document doc, string name)
        {
            _doc = doc;
            _name = name;
        }

        public string Name { get { return _name; } }

        public Mesh M(ElementId mat)
        {
            return new Mesh(_bucket, mat, delegate { _faces++; }, _name);
        }

        public int Faces { get { return _faces; } }

        public void Commit()
        {
            List<GeometryObject> geos = new List<GeometryObject>();
            int bad = 0;
            foreach (KeyValuePair<ElementId, TessellatedShapeBuilder> kv in _bucket)
            {
                try
                {
                    kv.Value.CloseConnectedFaceSet();
                    kv.Value.Build();
                    TessellatedShapeBuilderResult res = kv.Value.GetBuildResult();
                    if (res != null) geos.AddRange(res.GetGeometricalObjects());
                }
                catch (Exception ex)
                {
                    bad++;
                    Log.W("mesh fail " + _name + ": " + ex.Message);
                }
            }
            if (geos.Count == 0) { Log.W("zone empty: " + _name); return; }
            try
            {
                DirectShape ds = DirectShape.CreateElement(_doc, new ElementId(BuiltInCategory.OST_GenericModel));
                ds.SetShape(geos);
                try { ds.Name = _name; } catch { }
                ds.ApplicationId = "LunarBIM";
                ds.ApplicationDataId = _name;
                Log.W("zone " + _name + " faces=" + Faces + " bad=" + bad);
            }
            catch (Exception ex)
            {
                Log.W("zone create fail " + _name + ": " + ex.Message);
            }
        }
    }

    public static class MAT
    {
        public static readonly Dictionary<int, int[]> Rgb = new Dictionary<int, int[]>();

        public static ElementId Regolith, RegolithDark, Pad, Shell, ShellWarm, Orange, Glass, Metal, DarkMetal,
            Solar, Gold, Floor, Wall, Wood, FabricBlue, FabricTeal, FabricOrange, Plant, PlantDark,
            GlowCyan, GlowWarm, Yellow, Red, White, Black, Screen, Rubber, EarthBlue, EarthGreen,
    EarthCloud, Photo1, Photo2, Photo3, Photo4, Water, Food, Suit, Visor, Concrete, Ice,
    FlagRed, FlagYellow;

        static ElementId C(Document d, string name, int r, int g, int b, int alpha)
        {
            Material m = null;
            foreach (Element e in new FilteredElementCollector(d).OfClass(typeof(Material)))
            {
                if (e.Name == name) { m = e as Material; break; }
            }
            if (m == null)
            {
                ElementId id = Material.Create(d, name);
                m = d.GetElement(id) as Material;
            }
            if (m != null)
            {
                m.Color = new Color((byte)r, (byte)g, (byte)b);
                if (alpha > 0) m.Transparency = alpha;
                Rgb[m.Id.IntegerValue] = new int[] { r, g, b, alpha };
            }
            return m == null ? ElementId.InvalidElementId : m.Id;
        }

        public static void Init(Document d)
        {
            Regolith = C(d, "月壤", 126, 120, 112, 0);
            RegolithDark = C(d, "月壤阴影", 92, 87, 80, 0);
            Pad = C(d, "着陆坪混凝土", 68, 70, 74, 0);
            Shell = C(d, "基地白壳", 236, 236, 230, 0);
            ShellWarm = C(d, "暖白内衬", 224, 219, 208, 0);
            Orange = C(d, "国际橙", 230, 108, 30, 0);
            Glass = C(d, "玻璃", 176, 212, 220, 55);
            Metal = C(d, "铝合金", 158, 163, 168, 0);
            DarkMetal = C(d, "深色金属", 56, 59, 63, 0);
            Solar = C(d, "光伏板", 20, 30, 56, 0);
            Gold = C(d, "金色隔热膜", 210, 168, 74, 0);
            Floor = C(d, "舱内地板", 158, 162, 166, 0);
            Wall = C(d, "舱内隔墙", 226, 227, 223, 0);
            Wood = C(d, "木饰面", 150, 104, 64, 0);
            FabricBlue = C(d, "蓝色织物", 44, 80, 132, 0);
            FabricTeal = C(d, "青色织物", 38, 120, 118, 0);
            FabricOrange = C(d, "橙色织物", 208, 118, 48, 0);
            Plant = C(d, "植物", 53, 126, 58, 0);
            PlantDark = C(d, "植物暗部", 32, 86, 40, 0);
            GlowCyan = C(d, "冷光灯", 120, 238, 255, 0);
            GlowWarm = C(d, "暖光灯", 255, 214, 148, 0);
            Yellow = C(d, "警示黄", 236, 190, 46, 0);
            Red = C(d, "警示红", 182, 48, 42, 0);
            White = C(d, "纯白", 246, 246, 243, 0);
            Black = C(d, "黑色", 30, 32, 35, 0);
            Screen = C(d, "屏幕", 26, 38, 58, 0);
            Rubber = C(d, "橡胶", 34, 35, 37, 0);
            EarthBlue = C(d, "地球海洋", 38, 98, 178, 0);
            EarthGreen = C(d, "地球陆地", 58, 128, 78, 0);
            EarthCloud = C(d, "地球云层", 236, 241, 246, 0);
            Photo1 = C(d, "照片暖色", 210, 160, 120, 0);
            Photo2 = C(d, "照片蓝色", 90, 130, 170, 0);
            Photo3 = C(d, "照片绿色", 110, 150, 110, 0);
            Photo4 = C(d, "照片粉色", 200, 130, 140, 0);
            Water = C(d, "水", 56, 130, 180, 30);
            Food = C(d, "食物", 190, 150, 90, 0);
        Suit = C(d, "宇航服", 240, 240, 236, 0);
        Visor = C(d, "面罩", 40, 60, 80, 20);
            FlagRed = C(d, "国旗红", 238, 28, 37, 0);
            FlagYellow = C(d, "国旗黄", 255, 222, 0, 0);
            Concrete = C(d, "混凝土", 145, 145, 140, 0);
            Ice = C(d, "冰", 200, 225, 235, 25);
        }
    }

    public static class Geo
    {
        public static void Box(Mesh m, double cx, double cy, double cz, double dx, double dy, double dz, double yaw, double pitch, ElementId mat = null)
        {
            XYZ c = G.P(cx, cy, cz);
            XYZ[] p = new XYZ[8];
            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 2; j++)
                    for (int k = 0; k < 2; k++)
                    {
                        double x = (i == 0 ? -0.5 : 0.5) * dx;
                        double y = (j == 0 ? -0.5 : 0.5) * dy;
                        double z = (k == 0 ? -0.5 : 0.5) * dz;
                        p[i * 4 + j * 2 + k] = G.Add(c, G.Rot(new XYZ(x, y, z), yaw, pitch));
                    }
            m.Quad(p[0], p[3], p[2], p[1], mat);   // 底
            m.Quad(p[4], p[5], p[6], p[7], mat);   // 顶
            m.Quad(p[0], p[1], p[5], p[4], mat);   // 前
            m.Quad(p[1], p[2], p[6], p[5], mat);   // 右
            m.Quad(p[2], p[3], p[7], p[6], mat);   // 后
            m.Quad(p[3], p[0], p[4], p[7], mat);   // 左
        }

        public static void Box(Mesh m, double cx, double cy, double cz, double dx, double dy, double dz)
        {
            Box(m, cx, cy, cz, dx, dy, dz, 0, 0);
        }

        public static void BoxMinMax(Mesh m, double x0, double x1, double y0, double y1, double z0, double z1)
        {
            Box(m, (x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2, x1 - x0, y1 - y0, z1 - z0, 0, 0);
        }

        public static void CylZ(Mesh m, double cx, double cy, double z0, double z1, double r, int n, ElementId mat = null)
        {
            XYZ c = G.P(cx, cy, 0);
            for (int i = 0; i < n; i++)
            {
                double a0 = i * 2 * Math.PI / n, a1 = (i + 1) * 2 * Math.PI / n;
                XYZ p0 = G.Add(c, new XYZ(r * Math.Cos(a0), r * Math.Sin(a0), 0));
                XYZ p1 = G.Add(c, new XYZ(r * Math.Cos(a1), r * Math.Sin(a1), 0));
                m.Quad(G.P(p0.X, p0.Y, z0), G.P(p1.X, p1.Y, z0), G.P(p1.X, p1.Y, z1), G.P(p0.X, p0.Y, z1), mat);
                m.Tri(G.P(cx, cy, z1), G.P(p0.X, p0.Y, z1), G.P(p1.X, p1.Y, z1), mat);
                m.Tri(G.P(cx, cy, z0), G.P(p1.X, p1.Y, z0), G.P(p0.X, p0.Y, z0), mat);
            }
        }

        public static void Disk(Mesh m, XYZ c, XYZ normal, double r, int n, ElementId mat = null)
        {
            XYZ ax = G.Unit(normal);
            XYZ up = Math.Abs(ax.Z) < 0.9 ? G.P(0, 0, 1) : G.P(1, 0, 0);
            XYZ e1 = G.Unit(G.Cross(ax, up));
            XYZ e2 = G.Cross(ax, e1);
            for (int i = 0; i < n; i++)
            {
                double a0 = i * 2 * Math.PI / n, a1 = (i + 1) * 2 * Math.PI / n;
                XYZ p0 = G.Add(c, G.Add(G.Mul(e1, r * Math.Cos(a0)), G.Mul(e2, r * Math.Sin(a0))));
                XYZ p1 = G.Add(c, G.Add(G.Mul(e1, r * Math.Cos(a1)), G.Mul(e2, r * Math.Sin(a1))));
                m.Tri(c, p0, p1, mat);
            }
        }

        public static void CylBetween(Mesh m, XYZ a, XYZ b, double r, int n, bool caps, ElementId mat = null)
        {
            XYZ ax = G.Unit(G.Sub(b, a));
            if (G.Len(ax) < 1e-9) return;
            XYZ up = Math.Abs(ax.Z) < 0.9 ? G.P(0, 0, 1) : G.P(1, 0, 0);
            XYZ e1 = G.Unit(G.Cross(ax, up));
            XYZ e2 = G.Cross(ax, e1);
            for (int i = 0; i < n; i++)
            {
                double a0 = i * 2 * Math.PI / n, a1 = (i + 1) * 2 * Math.PI / n;
                XYZ d0 = G.Add(G.Mul(e1, r * Math.Cos(a0)), G.Mul(e2, r * Math.Sin(a0)));
                XYZ d1 = G.Add(G.Mul(e1, r * Math.Cos(a1)), G.Mul(e2, r * Math.Sin(a1)));
                XYZ a0p = G.Add(a, d0), a1p = G.Add(a, d1), b0p = G.Add(b, d0), b1p = G.Add(b, d1);
                m.Quad(a0p, b0p, b1p, a1p, mat);
                if (caps)
                {
                    m.Tri(a, a0p, a1p, mat);
                    m.Tri(b, b1p, b0p, mat);
                }
            }
        }

        public static void Sphere(Mesh m, XYZ c, double r, int nu, int nv, ElementId mat = null)
        {
            for (int j = 0; j < nv; j++)
            {
                double p0 = -Math.PI / 2 + j * Math.PI / nv;
                double p1 = -Math.PI / 2 + (j + 1) * Math.PI / nv;
                double r0 = r * Math.Cos(p0), z0 = r * Math.Sin(p0);
                double r1 = r * Math.Cos(p1), z1 = r * Math.Sin(p1);
                for (int i = 0; i < nu; i++)
                {
                    double a0 = i * 2 * Math.PI / nu, a1 = (i + 1) * 2 * Math.PI / nu;
                    XYZ p00 = G.Add(c, new XYZ(r0 * Math.Cos(a0), r0 * Math.Sin(a0), z0));
                    XYZ p10 = G.Add(c, new XYZ(r0 * Math.Cos(a1), r0 * Math.Sin(a1), z0));
                    XYZ p11 = G.Add(c, new XYZ(r1 * Math.Cos(a1), r1 * Math.Sin(a1), z1));
                    XYZ p01 = G.Add(c, new XYZ(r1 * Math.Cos(a0), r1 * Math.Sin(a0), z1));
                    m.Quad(p00, p10, p11, p01, mat);
                }
            }
        }

        public static void Torus(Mesh m, XYZ c, XYZ axis, double R, double r, int nu, int nv, ElementId mat = null)
        {
            XYZ ax = G.Unit(axis);
            XYZ up = Math.Abs(ax.Z) < 0.9 ? G.P(0, 0, 1) : G.P(1, 0, 0);
            XYZ e1 = G.Unit(G.Cross(ax, up));
            XYZ e2 = G.Cross(ax, e1);
            for (int i = 0; i < nu; i++)
            {
                double u0 = i * 2 * Math.PI / nu, u1 = (i + 1) * 2 * Math.PI / nu;
                XYZ d0 = G.Add(G.Mul(e1, Math.Cos(u0)), G.Mul(e2, Math.Sin(u0)));
                XYZ d1 = G.Add(G.Mul(e1, Math.Cos(u1)), G.Mul(e2, Math.Sin(u1)));
                XYZ c0 = G.Add(c, G.Mul(d0, R));
                XYZ c1 = G.Add(c, G.Mul(d1, R));
                for (int j = 0; j < nv; j++)
                {
                    double v0 = j * 2 * Math.PI / nv, v1 = (j + 1) * 2 * Math.PI / nv;
                    XYZ p00 = G.Add(c0, G.Add(G.Mul(d0, r * Math.Cos(v0)), G.Mul(ax, r * Math.Sin(v0))));
                    XYZ p10 = G.Add(c1, G.Add(G.Mul(d1, r * Math.Cos(v0)), G.Mul(ax, r * Math.Sin(v0))));
                    XYZ p11 = G.Add(c1, G.Add(G.Mul(d1, r * Math.Cos(v1)), G.Mul(ax, r * Math.Sin(v1))));
                    XYZ p01 = G.Add(c0, G.Add(G.Mul(d0, r * Math.Cos(v1)), G.Mul(ax, r * Math.Sin(v1))));
                    m.Quad(p00, p10, p11, p01, mat);
                }
            }
        }

        public static void RingZ(Mesh m, double cx, double cy, double z0, double z1, double rIn, double rOut, int n, ElementId mat = null)
        {
            for (int i = 0; i < n; i++)
            {
                double a0 = i * 2 * Math.PI / n, a1 = (i + 1) * 2 * Math.PI / n;
                XYZ i0 = G.P(cx + rIn * Math.Cos(a0), cy + rIn * Math.Sin(a0), 0);
                XYZ i1 = G.P(cx + rIn * Math.Cos(a1), cy + rIn * Math.Sin(a1), 0);
                XYZ o0 = G.P(cx + rOut * Math.Cos(a0), cy + rOut * Math.Sin(a0), 0);
                XYZ o1 = G.P(cx + rOut * Math.Cos(a1), cy + rOut * Math.Sin(a1), 0);
                m.Quad(G.P(i0.X, i0.Y, z1), G.P(o0.X, o0.Y, z1), G.P(o1.X, o1.Y, z1), G.P(i1.X, i1.Y, z1), mat);
                m.Quad(G.P(o0.X, o0.Y, z0), G.P(i0.X, i0.Y, z0), G.P(i1.X, i1.Y, z0), G.P(o1.X, o1.Y, z0), mat);
                m.Quad(G.P(o0.X, o0.Y, z0), G.P(o1.X, o1.Y, z0), G.P(o1.X, o1.Y, z1), G.P(o0.X, o0.Y, z1), mat);
                m.Quad(G.P(i1.X, i1.Y, z0), G.P(i0.X, i0.Y, z0), G.P(i0.X, i0.Y, z1), G.P(i1.X, i1.Y, z1), mat);
            }
        }

        // 半球+圆柱壳体，带底环，法线朝外/朝内
        public static void DomeShell(Mesh m, double cx, double cy, double z0, double rOut, double wall, double cylH, int n, int seg, double maxPhi)
        {
            double rIn = rOut - wall;
            List<XYZ> po = Profile(rOut, z0, cylH, seg, maxPhi);
            List<XYZ> pi = Profile(rIn, z0, cylH, seg, maxPhi);
            for (int i = 0; i < n; i++)
            {
                double a0 = i * 2 * Math.PI / n, a1 = (i + 1) * 2 * Math.PI / n;
                double c0 = Math.Cos(a0), s0 = Math.Sin(a0), c1 = Math.Cos(a1), s1 = Math.Sin(a1);
                for (int k = 0; k < po.Count - 1; k++)
                {
                    XYZ o00 = G.P(cx + po[k].X * c0, cy + po[k].X * s0, po[k].Y);
                    XYZ o01 = G.P(cx + po[k].X * c1, cy + po[k].X * s1, po[k].Y);
                    XYZ o10 = G.P(cx + po[k + 1].X * c0, cy + po[k + 1].X * s0, po[k + 1].Y);
                    XYZ o11 = G.P(cx + po[k + 1].X * c1, cy + po[k + 1].X * s1, po[k + 1].Y);
                    m.Quad(o00, o01, o11, o10);
                    XYZ i00 = G.P(cx + pi[k].X * c0, cy + pi[k].X * s0, pi[k].Y);
                    XYZ i01 = G.P(cx + pi[k].X * c1, cy + pi[k].X * s1, pi[k].Y);
                    XYZ i10 = G.P(cx + pi[k + 1].X * c0, cy + pi[k + 1].X * s0, pi[k + 1].Y);
                    XYZ i11 = G.P(cx + pi[k + 1].X * c1, cy + pi[k + 1].X * s1, pi[k + 1].Y);
                    m.Quad(i00, i10, i11, i01);
                }
                m.Quad(G.P(cx + rOut * c0, cy + rOut * s0, z0), G.P(cx + rIn * c0, cy + rIn * s0, z0),
                       G.P(cx + rIn * c1, cy + rIn * s1, z0), G.P(cx + rOut * c1, cy + rOut * s1, z0));
            }
        }

        static List<XYZ> Profile(double r, double z0, double cylH, int seg, double maxPhi)
        {
            List<XYZ> p = new List<XYZ>();
            p.Add(G.P(r, z0, 0));
            p.Add(G.P(r, z0 + cylH, 0));
            for (int i = 1; i <= seg; i++)
            {
                double ph = maxPhi * i / seg;
                p.Add(G.P(r * Math.Cos(ph * G.D2R), z0 + cylH + r * Math.Sin(ph * G.D2R), 0));
            }
            return p;
        }

        // 半圆拱壳：轴向沿 y，横截面 x-z
        public static void ArchShell(Mesh m, double y0, double y1, double z0, double rOut, double wall, int n, double a0deg, double a1deg, bool capEnds)
        {
            double rIn = rOut - wall;
            double a0 = a0deg * G.D2R, a1 = a1deg * G.D2R;
            for (int i = 0; i < n; i++)
            {
                double t0 = a0 + (a1 - a0) * i / n, t1 = a0 + (a1 - a0) * (i + 1) / n;
                for (int s = 0; s < 2; s++)
                {
                    double r = (s == 0 ? rOut : rIn);
                    XYZ p00 = G.P(r * Math.Cos(t0), y0, z0 + r * Math.Sin(t0));
                    XYZ p01 = G.P(r * Math.Cos(t0), y1, z0 + r * Math.Sin(t0));
                    XYZ p10 = G.P(r * Math.Cos(t1), y0, z0 + r * Math.Sin(t1));
                    XYZ p11 = G.P(r * Math.Cos(t1), y1, z0 + r * Math.Sin(t1));
                    if (s == 0) m.Quad(p00, p01, p11, p10);
                    else m.Quad(p00, p10, p11, p01);
                }
                XYZ a00 = G.P(rIn * Math.Cos(t0), y0, z0 + rIn * Math.Sin(t0));
                XYZ a01 = G.P(rIn * Math.Cos(t0), y1, z0 + rIn * Math.Sin(t0));
                XYZ a10 = G.P(rIn * Math.Cos(t1), y0, z0 + rIn * Math.Sin(t1));
                XYZ a11 = G.P(rIn * Math.Cos(t1), y1, z0 + rIn * Math.Sin(t1));
                XYZ b00 = G.P(rOut * Math.Cos(t0), y0, z0 + rOut * Math.Sin(t0));
                XYZ b01 = G.P(rOut * Math.Cos(t0), y1, z0 + rOut * Math.Sin(t0));
                XYZ b10 = G.P(rOut * Math.Cos(t1), y0, z0 + rOut * Math.Sin(t1));
                XYZ b11 = G.P(rOut * Math.Cos(t1), y1, z0 + rOut * Math.Sin(t1));
                if (capEnds)
                {
                    m.Quad(a00, b00, b10, a10);
                    m.Quad(a01, a11, b11, b01);
                }
            }
        }

        public static void TubePath(Mesh m, IList<XYZ> pts, double r, int n, ElementId mat = null)
        {
            for (int i = 0; i < pts.Count - 1; i++)
            {
                CylBetween(m, pts[i], pts[i + 1], r, n, true, mat);
                if (i > 0) Sphere(m, pts[i], r * 1.02, 8, 5, mat);
            }
        }

        public static void Capsule(Mesh m, XYZ a, XYZ b, double r, int n, ElementId mat = null)
        {
            CylBetween(m, a, b, r, n, false, mat);
            Sphere(m, a, r, n, 8, mat);
            Sphere(m, b, r, n, 8, mat);
        }

        public static void Stairs(Mesh m, double x0, double y0, double z0, int steps, double rise, double run, double width, double yaw)
        {
            for (int i = 0; i < steps; i++)
            {
                double z = z0 + (i + 1) * rise / 2;
                double off = (i + 0.5) * run;
                XYZ c = G.Add(G.P(x0, y0, 0), G.RotZ(G.P(0, off, 0), yaw));
                Box(m, c.X, c.Y, z, width, run, (i + 1) * rise, yaw, 0);
            }
        }

        public static void SpiralStairs(Mesh m, double cx, double cy, double z0, double z1, double rIn, double rOut, double a0, double a1, int steps)
        {
            CylZ(m, cx, cy, z0, z1 + 0.9, rIn * 0.55, 16);
            double rMid = (rIn + rOut) / 2;
            for (int i = 0; i < steps; i++)
            {
                double a = a0 + (a1 - a0) * i / steps;
                double z = z0 + (z1 - z0) * (i + 0.5) / steps;
                XYZ c = G.P(cx + rMid * Math.Cos(a * G.D2R), cy + rMid * Math.Sin(a * G.D2R), z);
                Box(m, c.X, c.Y, z, rOut - rIn, (rOut - rIn) * 0.55, 0.16, a + 90, 0);
            }
        }

        public static void Railing(Mesh m, IList<XYZ> pts, double h, double r, int every)
        {
            for (int i = 0; i < pts.Count; i++)
            {
                if (i % every == 0 || i == pts.Count - 1)
                    CylBetween(m, pts[i], G.Add(pts[i], G.P(0, 0, h)), r, 6, false);
                if (i < pts.Count - 1)
                {
                    XYZ a = G.Add(pts[i], G.P(0, 0, h));
                    XYZ b = G.Add(pts[i + 1], G.P(0, 0, h));
                    CylBetween(m, a, b, r, 6, false);
                }
            }
        }

        public static void Rock(Mesh m, double x, double y, double z, double r, Random rnd)
        {
            XYZ c = G.P(x, y, z);
            int n = 7, nv = 4;
            for (int j = 0; j < nv; j++)
            {
                double p0 = -Math.PI / 2 + j * Math.PI / nv, p1 = -Math.PI / 2 + (j + 1) * Math.PI / nv;
                for (int i = 0; i < n; i++)
                {
                    double a0 = i * 2 * Math.PI / n, a1 = (i + 1) * 2 * Math.PI / n;
                    double k0 = 0.72 + 0.5 * rnd.NextDouble(), k1 = 0.72 + 0.5 * rnd.NextDouble();
                    XYZ p00 = G.Add(c, new XYZ(r * k0 * Math.Cos(p0) * Math.Cos(a0), r * k0 * Math.Cos(p0) * Math.Sin(a0), r * k0 * Math.Sin(p0)));
                    XYZ p10 = G.Add(c, new XYZ(r * k0 * Math.Cos(p0) * Math.Cos(a1), r * k0 * Math.Cos(p0) * Math.Sin(a1), r * k0 * Math.Sin(p0)));
                    XYZ p11 = G.Add(c, new XYZ(r * k1 * Math.Cos(p1) * Math.Cos(a1), r * k1 * Math.Cos(p1) * Math.Sin(a1), r * k1 * Math.Sin(p1)));
                    XYZ p01 = G.Add(c, new XYZ(r * k1 * Math.Cos(p1) * Math.Cos(a0), r * k1 * Math.Cos(p1) * Math.Sin(a0), r * k1 * Math.Sin(p1)));
                    m.Quad(p00, p10, p11, p01);
                }
            }
        }
    }
}
