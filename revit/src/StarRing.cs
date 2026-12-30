using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace LunarBIM
{
    /// <summary>
    /// 主楼星环：在核心舱与四座居住穹顶外面加 3 层环形楼板、玻璃幕墙、
    /// 多层空中连桥和一条绕核心舱的螺旋坡道，形成“几层星环”的效果。
    /// 环层标高 5 / 10 / 15 m，加地面层共 4 层。
    /// </summary>
    public static class StarRing
    {
        const double R2D = 180.0 / Math.PI;
        static readonly double[] LV = { 5.0, 10.0, 15.0 };

        public static void Build(Document doc)
        {
            Zone z = new Zone(doc, "主楼-三层星环");
            Mesh deck = z.M(MAT.Floor), glass = z.M(MAT.Glass), frame = z.M(MAT.White),
                 rail = z.M(MAT.Glass), plant = z.M(MAT.Plant), soil = z.M(MAT.Concrete),
                 glow = z.M(MAT.GlowCyan), orange = z.M(MAT.Orange), dark = z.M(MAT.DarkMetal),
                 solar = z.M(MAT.Solar), wood = z.M(MAT.Wood);

            // 1) 核心舱外三圈星环
            for (int k = 0; k < LV.Length; k++)
            {
                Ring(z, deck, glass, frame, rail, plant, soil, glow, orange, dark,
                     0, 0, 27.0, 38.0, LV[k], true);
                CoreStruts(z, frame, LV[k]);
            }
            Roof(z, deck, frame, rail, plant, soil, solar, glow, 0, 0, 27.0, 38.0, true);

            // 2) 四座居住穹顶外三圈碟形环
            double[][] hab = new double[][] {
                new double[]{ 58, 58 }, new double[]{ -58, 58 },
                new double[]{ -58, -58 }, new double[]{ 58, -58 } };
            foreach (double[] c in hab)
            {
                for (int k = 0; k < LV.Length; k++)
                {
                    Ring(z, deck, glass, frame, rail, plant, soil, glow, orange, dark,
                         c[0], c[1], 15.5, 21.5, LV[k], false);
                    HabitatColumns(z, frame, c[0], c[1], LV[k]);
                }
                Roof(z, deck, frame, rail, plant, soil, solar, glow, c[0], c[1], 15.5, 21.5, false);
            }

            // 3) 核心舱到四座居住穹顶的三层空中连桥
            double[] dirs = { 45, 135, 225, 315 };
            foreach (double a in dirs)
                for (int k = 0; k < LV.Length; k++)
                    Bridge(z, deck, glass, frame, glow, orange, a, LV[k]);

            // 4) 绕核心舱的螺旋坡道（0 → 15 m）
            Ramp(z, deck, glass, frame, glow, wood);

            z.Commit();
        }

        // 一圈环层：环形楼板 + 外围玻璃幕墙 + 内侧栏板 + 花池 + 灯带 + 与主体连接的短廊
        static void Ring(Zone z, Mesh deck, Mesh glass, Mesh frame, Mesh rail, Mesh plant,
                         Mesh soil, Mesh glow, Mesh orange, Mesh dark,
                         double cx, double cy, double rIn, double rOut, double z0, bool core)
        {
            int n = 72;
            // 楼板
            Geo.RingZ(deck, cx, cy, z0, z0 + 0.35, rIn, rOut, n);
            // 外围玻璃幕墙（薄环）+ 上下边框
            Geo.RingZ(glass, cx, cy, z0 + 0.35, z0 + 4.15, rOut - 0.10, rOut + 0.08, n);
            Geo.RingZ(frame, cx, cy, z0 + 0.35, z0 + 0.55, rOut - 0.16, rOut + 0.14, n);
            Geo.RingZ(frame, cx, cy, z0 + 2.15, z0 + 2.35, rOut - 0.16, rOut + 0.14, n);
            Geo.RingZ(frame, cx, cy, z0 + 4.10, z0 + 4.30, rOut - 0.16, rOut + 0.14, n);
            // 内侧玻璃栏板 + 扶手
            Geo.RingZ(rail, cx, cy, z0 + 0.35, z0 + 1.10, rIn, rIn + 0.07, n);
            Geo.RingZ(frame, cx, cy, z0 + 1.08, z0 + 1.18, rIn - 0.02, rIn + 0.10, n);
            // 灯带
            Geo.RingZ(glow, cx, cy, z0 + 4.02, z0 + 4.10, rOut - 0.05, rOut + 0.02, n);

            int mull = core ? 48 : 32;
            for (int i = 0; i < mull; i++)
            {
                double a = i * 360.0 / mull;
                double ca = Math.Cos(a * G.D2R), sa = Math.Sin(a * G.D2R);
                Geo.Box(frame, cx + rOut * ca, cy + rOut * sa, z0 + 2.22, 0.10, 0.10, 4.0, a, 0);
                // 内侧栏板立柱
                if (i % 2 == 0)
                    Geo.Box(frame, cx + (rIn + 0.22) * ca, cy + (rIn + 0.22) * sa, z0 + 0.88, 0.07, 0.07, 1.05, a, 0);
            }

            // 花池 + 绿植（沿外环）
            int np = core ? 10 : 7;
            for (int i = 0; i < np; i++)
            {
                double a = i * 360.0 / np + 10;
                double ca = Math.Cos(a * G.D2R), sa = Math.Sin(a * G.D2R);
                double pr = rOut - 2.1;
                double px = cx + pr * ca, py = cy + pr * sa;
                // 花池主体 + 深色土面，土面上种灌木（不是一块绿色平桌）
                Geo.Box(soil, px, py, z0 + 0.82, 3.1, 1.25, 0.90, a + 90, 0);
                Geo.Box(soil, px, py, z0 + 1.32, 2.9, 1.05, 0.14, a + 90, 0);
                double ya = (a + 90) * G.D2R;
                double cyaw = Math.Cos(ya), syaw = Math.Sin(ya);
                for (int s = 0; s < 4; s++)
                {
                    double lx = (s - 1.5) * 0.62;
                    double ly = (s % 2 == 0) ? 0.26 : -0.26;
                    double wx = px + lx * cyaw - ly * syaw;
                    double wy = py + lx * syaw + ly * cyaw;
                    Geo.Sphere(plant, G.P(wx, wy, z0 + 1.56 + 0.10 * (s % 2)),
                               0.30 + 0.05 * (s % 2), 8, 5);
                }
                if (i % 2 == 0)
                {
                    Geo.CylZ(plant, px, py, z0 + 1.3, z0 + 2.5, 0.09, 8);
                    Geo.Sphere(plant, G.P(px, py, z0 + 2.6), 0.42, 10, 6);
                }
                // 花池外沿橙色细线
                Geo.Box(orange, px, py, z0 + 0.44, 3.2, 1.35, 0.05, a + 90, 0);
            }

            // 与主体连接的短廊 / 门洞
            int nc = core ? 12 : 8;
            for (int i = 0; i < nc; i++)
            {
                double a = i * 360.0 / nc + 15;
                double ca = Math.Cos(a * G.D2R), sa = Math.Sin(a * G.D2R);
                double r0 = core ? 25.8 : 15.2;
                double r1 = rIn + 0.25;
                double mid = (r0 + r1) / 2;
                Geo.Box(deck, cx + mid * ca, cy + mid * sa, z0 + 0.18, r1 - r0, 2.4, 0.28, a, 0);
                Geo.Box(dark, cx + (r0 + 0.15) * ca, cy + (r0 + 0.15) * sa, z0 + 1.25, 0.16, 2.0, 2.5, a, 0);
            }
        }

        // 核心舱外侧斜撑
        static void CoreStruts(Zone z, Mesh frame, double z0)
        {
            for (int i = 0; i < 12; i++)
            {
                double a = i * 30 + 15;
                double ca = Math.Cos(a * G.D2R), sa = Math.Sin(a * G.D2R);
                Geo.CylBetween(frame,
                    G.P(26.0 * ca, 26.0 * sa, z0 - 2.6),
                    G.P(36.4 * ca, 36.4 * sa, z0 + 0.15), 0.18, 8, false);
            }
        }

        // 居住穹顶外环柱
        static void HabitatColumns(Zone z, Mesh frame, double cx, double cy, double z0)
        {
            for (int i = 0; i < 8; i++)
            {
                double a = (22.5 + i * 45) * G.D2R;
                double x = cx + 20.9 * Math.Cos(a), y = cy + 20.9 * Math.Sin(a);
                Geo.CylBetween(frame, G.P(x, y, 0.05), G.P(x, y, z0 + 4.2), 0.20, 8, false);
            }
        }

        // 顶层环形屋面 + 光伏/花池
        static void Roof(Zone z, Mesh deck, Mesh frame, Mesh rail, Mesh plant, Mesh soil,
                         Mesh solar, Mesh glow, double cx, double cy, double rIn, double rOut, bool core)
        {
            double zr = 19.2;
            int n = 72;
            Geo.RingZ(deck, cx, cy, zr, zr + 0.30, rIn, rOut, n);
            Geo.RingZ(frame, cx, cy, zr + 0.30, zr + 0.45, rOut - 0.18, rOut + 0.12, n);
            Geo.RingZ(rail, cx, cy, zr + 0.30, zr + 1.05, rOut - 0.02, rOut + 0.05, n);
            Geo.RingZ(glow, cx, cy, zr + 0.32, zr + 0.38, rIn + 0.04, rIn + 0.10, n);

            int npl = core ? 8 : 5;
            for (int i = 0; i < npl; i++)
            {
                double a = (i * 360.0 / npl + 20) * G.D2R;
                double pr = rOut - 2.0;
                double px = cx + pr * Math.Cos(a), py = cy + pr * Math.Sin(a);
                Geo.Box(soil, px, py, zr + 0.70, 2.8, 1.1, 0.55, a * R2D + 90, 0);
                Geo.Box(soil, px, py, zr + 1.03, 2.6, 0.9, 0.14, a * R2D + 90, 0);
                double ya = a + Math.PI / 2.0;
                double cyaw = Math.Cos(ya), syaw = Math.Sin(ya);
                for (int s = 0; s < 3; s++)
                {
                    double lx = (s - 1.0) * 0.62;
                    double ly = (s % 2 == 0) ? 0.22 : -0.22;
                    double wx = px + lx * cyaw - ly * syaw;
                    double wy = py + lx * syaw + ly * cyaw;
                    Geo.Sphere(plant, G.P(wx, wy, zr + 1.24 + 0.06 * (s % 2)),
                               0.26 + 0.04 * (s % 2), 8, 5);
                }
            }
            int ns = core ? 6 : 3;
            for (int i = 0; i < ns; i++)
            {
                double a = (i * 360.0 / ns + 8) * G.D2R;
                double pr = rOut - 5.0;
                Vehicles.SolarPanel(solar, cx + pr * Math.Cos(a), cy + pr * Math.Sin(a), zr + 0.35, a * R2D, 4.6, 2.7);
            }
        }

        // 多层空中连桥：从核心环外缘 R38 到居住环外缘 R60.5
        static void Bridge(Zone z, Mesh deck, Mesh glass, Mesh frame, Mesh glow, Mesh orange,
                           double aDeg, double z0)
        {
            double a = aDeg * G.D2R;
            double ca = Math.Cos(a), sa = Math.Sin(a);
            double x0 = 38.3, x1 = 60.2;
            double cx = (x0 + x1) / 2 * ca, cy = (x0 + x1) / 2 * sa;
            double len = x1 - x0;
            Geo.Box(deck, cx, cy, z0 + 0.20, len, 3.6, 0.35, aDeg, 0);
            Geo.Box(orange, cx, cy, z0 + 0.40, len, 3.65, 0.05, aDeg, 0);
            Geo.Box(glow, cx, cy, z0 + 0.42, len - 0.8, 0.16, 0.04, aDeg, 0);
            // 两侧玻璃栏板
            double px = -sa * 1.78, py = ca * 1.78;
            for (int s = -1; s <= 1; s += 2)
            {
                Geo.Box(glass, cx + s * px, cy + s * py, z0 + 1.45, len, 0.06, 2.4, aDeg, 0);
                Geo.Box(frame, cx + s * px, cy + s * py, z0 + 2.68, len, 0.08, 0.08, aDeg, 0);
            }
            // 桥面横梁
            for (int i = 0; i < 5; i++)
            {
                double t = x0 + (i + 0.5) * len / 5;
                Geo.Box(frame, t * ca, t * sa, z0 + 0.06, 0.18, 3.8, 0.16, aDeg, 0);
            }
            // 两端门架
            for (int e = 0; e < 2; e++)
            {
                double t = e == 0 ? x0 - 0.4 : x1 + 0.4;
                Geo.Box(frame, t * ca, t * sa, z0 + 2.35, 0.25, 4.0, 4.6, aDeg, 0);
                Geo.Box(glass, t * ca, t * sa, z0 + 2.35, 0.12, 3.5, 4.2, aDeg, 0);
            }
        }

        // 螺旋坡道：绕核心舱一圈半，从地面到 15 m
        static void Ramp(Zone z, Mesh deck, Mesh glass, Mesh frame, Mesh glow, Mesh wood)
        {
            int N = 132;
            double turns = 1.35, R = 42.0, zTop = 15.0;
            for (int i = 0; i < N; i++)
            {
                double a = 360.0 * turns * i / N;
                double zz = 0.18 + zTop * i / N;
                double ca = Math.Cos(a * G.D2R), sa = Math.Sin(a * G.D2R);
                double x = R * ca, y = R * sa;
                // 踏板
                Geo.Box(deck, x, y, zz, 2.7, 2.8, 0.16, a + 90, 0);
                if (i % 2 == 0)
                {
                    // 两侧栏杆立柱
                    double ox = -sa * 1.35, oy = ca * 1.35;
                    Geo.Box(glass, x + ox, y + oy, zz + 0.9, 0.05, 2.6, 1.6, a + 90, 0);
                    Geo.Box(glass, x - ox, y - oy, zz + 0.9, 0.05, 2.6, 1.6, a + 90, 0);
                    Geo.Box(frame, x + ox, y + oy, zz + 1.7, 0.07, 2.7, 0.07, a + 90, 0);
                    Geo.Box(frame, x - ox, y - oy, zz + 1.7, 0.07, 2.7, 0.07, a + 90, 0);
                }
                if (i % 3 == 0)
                    Geo.Box(glow, x, y, zz + 0.10, 2.4, 0.10, 0.04, a + 90, 0);
                if (i % 22 == 0 && zz > 2.0)
                    Geo.CylBetween(frame, G.P(x, y, 0.10), G.P(x, y, zz - 0.05), 0.16, 8, false);
            }
            // 坡道与顶层环的短连接
            double ea = 360.0 * turns;
            double ex = R * Math.Cos(ea * G.D2R), ey = R * Math.Sin(ea * G.D2R);
            Geo.Box(deck, (R + 37.8) / 2 * Math.Cos(ea * G.D2R), (R + 37.8) / 2 * Math.Sin(ea * G.D2R),
                15.15, 4.2, 2.6, 0.18, ea + 90, 0);
        }
    }
}
