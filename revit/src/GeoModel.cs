using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace LunarBIM
{
    // 与“月面基地_综合.rvt”同一局部坐标系、同一场地圆盘 R=300 m 的对应地质模型。
    // 地面 z=0 对应基地场地坪；向下 300 m：月壤 12 m、溅射角砾岩 120 m、基岩 168 m。
    public static class GM
    {
        public static ElementId Rego0, Rego1, Rego2, Brec0, Brec1, Brec2, Brec3,
            Bed0, Bed1, Bed2, Ice, Void, Dike, ClastA, ClastB, Core1, Core2, Core3,
            MarkerA, MarkerB, Rim, Melt, Paleo, CraterFloor, CraterRim, Hill;

        static ElementId C(Document d, string name, int r, int g, int b, int alpha)
        {
            Material m = null;
            foreach (Element e in new FilteredElementCollector(d).OfClass(typeof(Material)))
                if (e.Name == name) { m = e as Material; break; }
            if (m == null)
            {
                ElementId id = Material.Create(d, name);
                m = d.GetElement(id) as Material;
            }
            if (m != null)
            {
                m.Color = new Color((byte)r, (byte)g, (byte)b);
                if (alpha > 0) m.Transparency = alpha;
            }
            return m == null ? ElementId.InvalidElementId : m.Id;
        }

        public static void Init(Document d)
        {
            Rego0 = C(d, "地质-月壤表层", 85, 78, 70, 0);
            Rego1 = C(d, "地质-月壤中部", 112, 103, 94, 0);
            Rego2 = C(d, "地质-月壤下部", 136, 126, 114, 0);
            Brec0 = C(d, "地质-角砾岩上段", 154, 130, 106, 0);
            Brec1 = C(d, "地质-角砾岩中上", 128, 105, 85, 0);
            Brec2 = C(d, "地质-角砾岩中下", 146, 122, 100, 0);
            Brec3 = C(d, "地质-角砾岩下段", 112, 91, 76, 0);
            Bed0 = C(d, "地质-基岩上段", 70, 79, 94, 0);
            Bed1 = C(d, "地质-基岩中段", 56, 65, 80, 0);
            Bed2 = C(d, "地质-基岩下段", 78, 87, 102, 0);
            Ice = C(d, "地质-水冰透镜体", 168, 214, 232, 0);
            Void = C(d, "地质-火山管空腔", 10, 12, 16, 0);
            Dike = C(d, "地质-基性岩脉", 42, 46, 54, 0);
            ClastA = C(d, "地质-浅色角砾", 196, 174, 148, 0);
            ClastB = C(d, "地质-深色角砾", 82, 68, 58, 0);
            Core1 = C(d, "地质-岩芯月壤", 204, 192, 172, 0);
            Core2 = C(d, "地质-岩芯角砾岩", 232, 218, 198, 0);
            Core3 = C(d, "地质-岩芯基岩", 164, 176, 196, 0);
            MarkerA = C(d, "地质-基地投影主色", 117, 220, 236, 0);
            MarkerB = C(d, "地质-基地投影辅色", 240, 132, 42, 0);
            Rim = C(d, "地质-钻孔环", 236, 190, 46, 0);
            Melt = C(d, "地质-冲击熔融层", 68, 58, 62, 0);
            Paleo = C(d, "地质-古风化壳", 160, 140, 112, 0);
            CraterFloor = C(d, "地质-坑底月壤", 66, 62, 58, 0);
            CraterRim = C(d, "地质-坑缘抛射物", 146, 134, 116, 0);
            Hill = C(d, "地质-低丘月壤", 110, 102, 92, 0);
        }
    }

    public static class GeoWorld
    {
        static void Cyl(Mesh m, double z0, double z1, ElementId mat)
        {
            Geo.CylZ(m, 0, 0, z0, z1, 300, 144, mat);
        }

        static void Borehole(Zone z, double x, double y, bool rig)
        {
            Mesh m = z.M(GM.Core1);
            Geo.CylZ(m, x, y, -12, 0, 1.25, 20, GM.Core1);
            Geo.CylZ(m, x, y, -132, -12, 1.25, 20, GM.Core2);
            Geo.CylZ(m, x, y, -300, -132, 1.25, 20, GM.Core3);
            Geo.RingZ(m, x, y, 0.0, 0.45, 1.6, 3.0, 24, GM.Rim);
            Geo.RingZ(m, x, y, 0.45, 0.60, 1.6, 2.1, 24, GM.Rim);
            if (!rig) return;

            Mesh met = z.M(GM.Rim);
            // 钻塔：四腿 + 十字撑 + 顶部天车 + 钻杆
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sy = -1; sy <= 1; sy += 2)
                    Geo.CylBetween(met, G.P(x + sx * 2.1, y + sy * 2.1, 0.5),
                        G.P(x + sx * 0.75, y + sy * 0.75, 11.5), 0.13, 8, true, GM.Rim);
            for (int k = 0; k < 4; k++)
            {
                double zz = 2.5 + k * 2.6;
                double rr = 2.1 - (zz - 0.5) / 11.0 * 1.35;
                Geo.Box(met, x, y, zz, rr * 2, 0.12, 0.12, 0, 0, GM.Rim);
                Geo.Box(met, x, y, zz, 0.12, rr * 2, 0.12, 0, 0, GM.Rim);
                if (k < 3)
                {
                    double z2 = zz + 2.6;
                    double r2 = rr - 0.32;
                    Geo.CylBetween(met, G.P(x - rr, y - rr, zz), G.P(x + r2, y + r2, z2), 0.07, 6, false, GM.Rim);
                }
            }
            Geo.Box(met, x, y, 11.7, 2.0, 2.0, 0.5, 0, 0, GM.Rim);
            Geo.Box(met, x, y, 12.2, 1.0, 1.0, 0.6, 0, 0, GM.Rim);
            Geo.CylZ(met, x, y, 0.6, 12.0, 0.22, 10, GM.Rim);
            // 钻具房与小平台
            Geo.Box(met, x + 4.5, y + 3.2, 1.6, 3.4, 3.0, 2.8, 0, 0, GM.MarkerB);
            Geo.Box(met, x + 4.5, y + 3.2, 3.1, 3.8, 3.4, 0.3, 0, 0, GM.Core3);
            // 岩芯箱：三段对应三层
            for (int i = 0; i < 3; i++)
            {
                Geo.Box(met, x - 5.2, y - 4.8 + i * 1.15, 0.35, 5.0, 0.9, 0.5, 0, 0, GM.Core1);
                Geo.Box(met, x - 3.0, y - 4.8 + i * 1.15, 0.35, 1.4, 0.9, 0.52, 0, 0, GM.Core2);
                Geo.Box(met, x - 1.3, y - 4.8 + i * 1.15, 0.35, 1.8, 0.9, 0.54, 0, 0, GM.Core3);
            }
        }

        static void Rect(Mesh m, double cx, double cy, double halfX, double halfY, ElementId mat)
        {
            Geo.Box(m, cx - halfX, cy, 0.10, 0.7, halfY * 2, 0.14, 0, 0, mat);
            Geo.Box(m, cx + halfX, cy, 0.10, 0.7, halfY * 2, 0.14, 0, 0, mat);
            Geo.Box(m, cx, cy - halfY, 0.10, halfX * 2, 0.7, 0.14, 0, 0, mat);
            Geo.Box(m, cx, cy + halfY, 0.10, halfX * 2, 0.7, 0.14, 0, 0, mat);
        }

        public static void Build(Document doc)
        {
            Random rnd = new Random(20261226);

            // 1) 月壤层 0~-12 m（三个亚层）
            Zone rz = new Zone(doc, "地质-月壤层 0~12m");
            Mesh rm = rz.M(GM.Rego2);
            Cyl(rm, -12, -9, GM.Rego2);
            Cyl(rm, -9, -5, GM.Rego1);
            Cyl(rm, -5, 0, GM.Rego0);
            rz.Commit();

            // 2) 溅射角砾岩层 -12~-132 m（四个亚层）
            Zone bz = new Zone(doc, "地质-溅射角砾岩层 12~132m");
            Mesh bm = bz.M(GM.Brec0);
            Cyl(bm, -42, -12, GM.Brec0);
            Cyl(bm, -78, -42, GM.Brec1);
            Cyl(bm, -108, -78, GM.Brec2);
            Cyl(bm, -132, -108, GM.Brec3);
            bz.Commit();

            // 3) 基岩层 -132~-300 m（三个亚层）
            Zone kz = new Zone(doc, "地质-基岩层 132~300m");
            Mesh km = kz.M(GM.Bed0);
            Cyl(km, -180, -132, GM.Bed0);
            Cyl(km, -230, -180, GM.Bed1);
            Cyl(km, -300, -230, GM.Bed2);
            kz.Commit();

            // 4) 角砾包体：放在 y=0 与 x=0 两条剖面上，剖切时能看到密集的角砾
            Zone cz = new Zone(doc, "地质-角砾包体与岩脉");
            Mesh cm = cz.M(GM.ClastA);
            for (int i = 0; i < 34; i++)
            {
                double zz = G.Rnd(rnd, -126, -18);
                double x = G.Rnd(rnd, -270, 270);
                double r = G.Rnd(rnd, 1.2, 4.6);
                if (i % 3 == 0) Geo.Rock(cm, x, G.Rnd(rnd, -2.5, 2.5), zz, r, rnd);
                else
                {
                    Geo.Rock(cm, G.Rnd(rnd, -2.5, 2.5), G.Rnd(rnd, -270, 270), zz, r, rnd);
                }
            }
            for (int i = 0; i < 20; i++)
            {
                double zz = G.Rnd(rnd, -126, -16);
                double r = G.Rnd(rnd, 1.0, 3.0);
                Geo.Rock(cm, G.Rnd(rnd, -270, 270), G.Rnd(rnd, -1.5, 1.5), zz, r, rnd);
            }
            Mesh clastDark = cz.M(GM.ClastB);
            for (int i = 0; i < 18; i++)
                Geo.Rock(clastDark, G.Rnd(rnd, -260, 260), G.Rnd(rnd, -1.5, 1.5),
                    G.Rnd(rnd, -128, -18), G.Rnd(rnd, 0.8, 2.8), rnd);

            // 基性岩脉（竖直），在 y=0 剖面显示为两条深色脉
            Mesh dk = cz.M(GM.Dike);
            Geo.Box(dk, 70, 0, -216, 5.0, 120, 168, 0, 0, GM.Dike);
            Geo.Box(dk, -150, 0, -226, 7.0, 110, 148, 0, 0, GM.Dike);
            Geo.Box(dk, 190, 0, -180, 3.5, 90, 96, 0, 0, GM.Dike);
            cz.Commit();

            // 5) 熔岩管（沿 y 方向，中心 x=-80, z=-190, 半径 13 m）+ 天窗
            Zone lz = new Zone(doc, "地质-熔岩管与天窗");
            Mesh lm = lz.M(GM.Void);
            Geo.CylBetween(lm, G.P(-80, -268, -190), G.P(-80, 268, -190), 13, 40, true, GM.Void);
            Geo.CylZ(lm, -80, 70, -177, 0.0, 6.0, 24, GM.Void);
            Geo.RingZ(lz.M(GM.Rim), -80, 70, 0.0, 0.35, 6.2, 8.0, 28, GM.Rim);
            lz.Commit();

            // 6) 水冰透镜体：两个，切开后是浅蓝色透镜
            Zone iz = new Zone(doc, "地质-水冰透镜体");
            Mesh im = iz.M(GM.Ice);
            Geo.CylZ(im, 78, 0, -116, -108, 30, 48, GM.Ice);
            Geo.CylZ(im, -184, 0, -100, -96, 18, 36, GM.Ice);
            Geo.CylZ(im, 40, 0, -60, -57, 10, 28, GM.Ice);
            iz.Commit();

            // 7) 钻孔：y=0 剖面上三根，中心有钻塔
            Zone dz = new Zone(doc, "地质-钻孔与钻塔");
            Borehole(dz, -120, 0, false);
            Borehole(dz, 0, 0, true);
            Borehole(dz, 120, 0, false);
            dz.Commit();

            // 8) 基地投影：与地面基地位置一一对应的平面轮廓
            Zone pz = new Zone(doc, "地质-基地投影轮廓");
            Mesh pm = pz.M(GM.MarkerA);
            Geo.RingZ(pm, 0, 0, 0.04, 0.20, 25.5, 26.6, 112, GM.MarkerA);   // 核心舱
            Geo.RingZ(pm, 0, 0, 0.04, 0.20, 37.2, 38.4, 144, GM.MarkerA);   // 星环外缘
            Geo.RingZ(pm, 0, 104, 0.04, 0.20, 17.2, 18.4, 96, GM.MarkerA);    // 温室
            Geo.RingZ(pm, 0, -172, 0.04, 0.20, 21.2, 22.4, 112, GM.MarkerA);  // 着陆坪
            Geo.RingZ(pm, 118, 92, 0.04, 0.20, 24.8, 26.0, 96, GM.MarkerB);    // 陨石坑广场
            Geo.RingZ(pm, 118, 92, 0.04, 0.20, 30.0, 31.2, 112, GM.MarkerB);
            Geo.RingZ(pm, 65, -150, 0.04, 0.20, 17.2, 18.4, 96, GM.MarkerB);   // 火箭坪
            Geo.RingZ(pm, 108, -124, 0.04, 0.20, 13.2, 14.4, 80, GM.MarkerB);
            Geo.RingZ(pm, 134, -98, 0.04, 0.20, 9.2, 10.4, 64, GM.MarkerB);

            // 四座居住穹顶：外环 R15、星环 R15.5~21.5，及四向连桥投影
            double[] aa = { 45, 135, 225, 315 };
            foreach (double a in aa)
            {
                XYZ c = G.Polar(82, a, 0);
                Geo.RingZ(pm, c.X, c.Y, 0.04, 0.20, 14.4, 15.5, 96, GM.MarkerA);
                Geo.RingZ(pm, c.X, c.Y, 0.04, 0.20, 20.8, 22.0, 112, GM.MarkerA);
                XYZ mid = G.Polar(50, a, 0);
                Geo.Box(pm, mid.X, mid.Y, 0.10, 1.0, 22.0, 0.14, a, 0, GM.MarkerB);
            }
            Rect(pm, 0, -92, 13, 20, GM.MarkerA);    // 机库
            Rect(pm, 0, 150, 27, 12, GM.MarkerA);    // 三层综合楼
            Rect(pm, 95, 42, 7, 5, GM.MarkerA);      // 卫星洁净间
            // 场地边界
            Geo.RingZ(pm, 0, 0, 0.04, 0.18, 298.5, 300.5, 192, GM.MarkerB);
            pz.Commit();

            // 9) 地表碎石：只放在基地投影之外，避免遮住轮廓
            Zone sz = new Zone(doc, "地质-地表碎石");
            Mesh sm = sz.M(GM.Rego1);
            for (int i = 0; i < 48; i++)
            {
                double a = G.Rnd(rnd, 0, 360), r = G.Rnd(rnd, 218, 286);
                XYZ p = G.Polar(r, a, 0);
                if (p.X > 70 && p.X < 165 && p.Y > 60 && p.Y < 130) continue;
                Geo.Rock(sm, p.X, p.Y, G.Rnd(rnd, 0.2, 1.3), G.Rnd(rnd, 1.2, 4.2), rnd);
            }
            sz.Commit();
            GeoDetail.Top(doc);
        }
    }

    public static class GeoModel
    {
        public static readonly string OutDir = @"D:\BIM课程\models\revit";
        public static readonly string Rvt = OutDir + @"\月面地质_对应模型.rvt";

        public static string Run(UIApplication uiApp)
        {
            Log.W("geo build begin");
            MeshRecorder.Reset();
            Directory.CreateDirectory(OutDir);
            Application app = uiApp.Application;
            Document doc = app.NewProjectDocument(UnitSystem.Metric);
            if (doc == null) throw new Exception("无法新建地质项目");
            Log.W("geo new doc title=" + doc.Title);

            using (Transaction t = new Transaction(doc, "月面基地对应地质模型"))
            {
                t.Start();
                MAT.Init(doc);
                GM.Init(doc);
                GeoWorld.Build(doc);
                GeoCut.Build(doc);
                GeoDetail.Cuts(doc);
                t.Commit();
            }

            try
            {
                doc.ProjectInformation.Name = "月面基地 · 对应地质模型";
                doc.ProjectInformation.Number = "BIM-2026-LUNAR-GEO";
                doc.ProjectInformation.Status = "方案设计";
            }
            catch { }
            Log.W("geo elements=" + new FilteredElementCollector(doc).GetElementCount());
            try
            {
                MeshRecorder.Export3ds(@"D:\BIM课程\models\hotmap\月面地质_对应.3ds", "LG", delegate(string n) {
                    if (n.StartsWith("地质剖切") || n.StartsWith("地质剖面")) return false;
                    if (n.Contains("投影") || n.Contains("微地貌") || n.Contains("地表低丘") || n.Contains("地表碎石")) return false;
                    return true;
                });
            }
            catch (Exception ex) { Log.W("hotmap export geo fail: " + ex); }

            SaveAsOptions so = new SaveAsOptions();
            so.OverwriteExistingFile = true;
            doc.SaveAs(Rvt, so);
            Log.W("geo saved " + Rvt);
            var warns = doc.GetWarnings();
            Log.W("geo warnings=" + warns.Count);
            for (int i = 0; i < warns.Count && i < 10; i++) Log.W("geo warn: " + warns[i].GetDescriptionText());
            doc.Close(false);

            UIDocument uidoc = null;
            try { uidoc = uiApp.OpenAndActivateDocument(Rvt); }
            catch (Exception ex) { Log.W("geo open failed: " + ex.Message); uidoc = uiApp.ActiveUIDocument; }
            if (uidoc == null) throw new Exception("无法打开生成的地质模型");
            GeoViews.RequestExport(uiApp);
            Log.W("geo build done");
            return Rvt;
        }
    }

    public static class GeoViews
    {
        public static readonly string PngDir = @"D:\BIM课程\figs\地质模型";
        public static readonly string StarPath = @"D:\BIM课程\figs\星空背景.png";
        static ExternalEvent _exportEvent;

        static readonly Color SkyDark = new Color(2, 3, 8);
        static readonly Color HorDark = new Color(12, 18, 32);
        static readonly Color GndDark = new Color(6, 8, 12);
        static readonly Color SkyLight = new Color(244, 246, 249);
        static readonly Color HorLight = new Color(226, 230, 236);
        static readonly Color GndLight = new Color(206, 211, 218);

        static void Setup(View3D v, double[] eye, double[] tgt, double[] b, XYZ up, bool dark)
        {
            XYZ e = G.Q(G.P(eye[0], eye[1], eye[2]));
            XYZ t = G.Q(G.P(tgt[0], tgt[1], tgt[2]));
            XYZ f = G.Unit(G.Sub(t, e));
            XYZ u = G.Unit(G.Sub(up, G.Mul(f, G.Dot(up, f))));
            if (G.Len(u) < 1e-6) u = XYZ.BasisY;
            v.SetOrientation(new ViewOrientation3D(e, u, f));
            BoundingBoxXYZ bb = new BoundingBoxXYZ();
            bb.Transform = Transform.Identity;
            bb.Min = G.Q(G.P(b[0], b[1], b[2]));
            bb.Max = G.Q(G.P(b[3], b[4], b[5]));
            v.SetSectionBox(bb);
            v.IsSectionBoxActive = true;
            v.DisplayStyle = DisplayStyle.Shading;
            v.DetailLevel = ViewDetailLevel.Fine;
            v.ShadowIntensity = dark ? 70 : 35;
            if (dark && File.Exists(StarPath))
                v.SetBackground(ViewDisplayBackground.CreateImage(StarPath,
                    ViewDisplayBackgroundImageFlags.FitToScreen, new UV(0, 0), new UV(1, 1)));
            else if (dark)
                v.SetBackground(ViewDisplayBackground.CreateGradient(SkyDark, HorDark, GndDark));
            else
                v.SetBackground(ViewDisplayBackground.CreateGradient(SkyLight, HorLight, GndLight));
        }

        static View3D Iso(Document doc, ViewFamilyType vft, string name, double[] eye, double[] tgt, double[] b, bool dark)
        {
            View3D v = View3D.CreateIsometric(doc, vft.Id);
            v.Name = name;
            Setup(v, eye, tgt, b, XYZ.BasisZ, dark);
            return v;
        }

        static View3D Top(Document doc, ViewFamilyType vft, string name, double[] b, bool dark)
        {
            View3D v = View3D.CreateIsometric(doc, vft.Id);
            v.Name = name;
            Setup(v, new double[] { 0, 0, 600 }, new double[] { 0, 0, 0 }, b, XYZ.BasisY, dark);
            return v;
        }

        static void HideZones(Document doc, View3D v, params string[] names)
        {
            List<ElementId> ids = new List<ElementId>();
            foreach (Element e in new FilteredElementCollector(doc).OfClass(typeof(DirectShape)))
            {
                DirectShape ds = e as DirectShape;
                string key = ds == null ? null : ds.ApplicationDataId;
                if ((e.Name != null && names.Contains(e.Name)) ||
                    (key != null && names.Contains(key))) ids.Add(e.Id);
            }
            if (ids.Count > 0) v.HideElements(ids);
            Log.W("hide " + v.Name + " ids=" + ids.Count + " of " + names.Length);
        }

        public static void ExportAll(UIDocument uidoc)
        {
            Document doc = uidoc.Document;
            Directory.CreateDirectory(PngDir);
            ViewFamilyType vft = new FilteredElementCollector(doc).OfClass(typeof(ViewFamilyType))
                .Cast<ViewFamilyType>().FirstOrDefault(x => x.ViewFamily == ViewFamily.ThreeDimensional);
            if (vft == null) throw new Exception("找不到三维视图类型");
            List<View3D> list = new List<View3D>();

            using (Transaction t = new Transaction(doc, "地质模型视图"))
            {
                t.Start();
                foreach (View3D vv in new FilteredElementCollector(doc).OfClass(typeof(View3D)).Cast<View3D>())
                {
                    if (vv.IsTemplate) continue;
                    vv.DisplayStyle = DisplayStyle.Shading;
                    if (vv.ShadowIntensity <= 0) vv.ShadowIntensity = 30;
                }

                list.Add(Iso(doc, vft, "地质-总览",
                    new double[] { 520, -680, 250 }, new double[] { 0, 0, -110 },
                    new double[] { -310, -310, -310, 310, 310, 30 }, true));
                View3D vcut = Iso(doc, vft, "地质-剖切",
                    new double[] { 430, 470, 80 }, new double[] { -90, -90, -125 },
                    new double[] { -310, -310, -310, 2, 2, 35 }, false);
                View3D vsec = Iso(doc, vft, "地质-剖面",
                    new double[] { 0, -760, -70 }, new double[] { 0, 0, -140 },
                    new double[] { -310, -12, -310, 310, 12, 25 }, false);
                list.Add(Top(doc, vft, "地质-顶视",
                    new double[] { -310, -310, -1, 310, 310, 15 }, false));
                View3D vdeep = Iso(doc, vft, "地质-深部",
                    new double[] { 70, -330, -120 }, new double[] { -20, 0, -190 },
                    new double[] { -190, -12, -285, 120, 12, -70 }, false);
                View3D vdrill = Iso(doc, vft, "地质-钻孔",
                    new double[] { 28, -34, 18 }, new double[] { 0, 0, 5 },
                    new double[] { -14, -14, 0.4, 18, 18, 17 }, false);
                string[] full = new string[] {
                    "地质-月壤层 0~12m", "地质-溅射角砾岩层 12~132m", "地质-基岩层 132~300m",
                    "地质-角砾包体与岩脉", "地质-熔岩管与天窗", "地质-水冰透镜体",
                    "地质-钻孔与钻塔", "地质-基地投影轮廓", "地质-地表碎石",
                    "地质-陨石坑微地貌", "地质-地表低丘与小坑", "地质-基地投影-能源区" };
                HideZones(doc, vcut, full);
                HideZones(doc, vsec, full);
                HideZones(doc, vdeep, full);
                string[] quart = new string[] {
                    "地质剖切-月壤层", "地质剖切-角砾岩层", "地质剖切-基岩层",
                    "地质剖切-包体岩脉与熔岩管", "地质剖切-细部" };
                HideZones(doc, vsec, quart);
                HideZones(doc, vdeep, quart);
                list.Add(vcut);
                list.Add(vsec);
                list.Add(vdeep);
                list.Add(vdrill);
                t.Commit();
            }

            foreach (View3D v in list)
            {
                try
                {
                    uidoc.ActiveView = v;
                    uidoc.RefreshActiveView();
                    ImageExportOptions io = new ImageExportOptions();
                    io.ExportRange = ExportRange.CurrentView;
                    io.FilePath = Path.Combine(PngDir, v.Name);
                    io.HLRandWFViewsFileType = ImageFileType.PNG;
                    io.ShadowViewsFileType = ImageFileType.PNG;
                    io.ImageResolution = ImageResolution.DPI_300;
                    io.ZoomType = ZoomFitType.FitToPage;
                    io.FitDirection = FitDirectionType.Horizontal;
                    io.PixelSize = 2200;
                    doc.ExportImage(io);
                    Log.W("geo export " + v.Name + " -> " + io.FilePath);
                }
                catch (Exception ex) { Log.W("geo export fail " + v.Name + ": " + ex.Message); }
            }

            try { uidoc.ActiveView = list[0]; uidoc.RefreshActiveView(); } catch { }
            try { doc.Save(); Log.W("geo views saved to rvt"); }
            catch (Exception ex) { Log.W("geo views save fail: " + ex.Message); }
        }

        class ExportHandler : IExternalEventHandler
        {
            public void Execute(UIApplication app)
            {
                try
                {
                    UIDocument uidoc = app.ActiveUIDocument;
                    if (uidoc == null) { Log.W("geo export err: no active document"); return; }
                    ExportAll(uidoc);
                }
                catch (Exception ex) { Log.W("geo export err " + ex); }
            }
            public string GetName() { return "LunarBIM Geology Export"; }
        }

        public static void RequestExport(UIApplication app)
        {
            if (_exportEvent == null) _exportEvent = ExternalEvent.Create(new ExportHandler());
            _exportEvent.Raise();
            Log.W("geo export queued");
        }
    }
}
