using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace LunarBIM
{
    public static class Layout
    {
        public const double HubR = 26.0, HubWall = 1.2, HubCyl = 8.0;
        public const double HubIn = 24.8;
        public const double F2 = 5.0, F3 = 11.0;
        public const double DomeR = 15.0, DomeDist = 82.0, DomeWall = 0.7;
        public const double AirX = 44.0, AirR = 4.5;
        public const double SuitX = 62.0, SuitR = 9.0;
        public const double GreenR = 18.0, GreenY = 104.0;
        public const double HangarY0 = -112.0, HangarY1 = -72.0, HangarR = 13.0;
        public const double PadY = -172.0, PadR = 22.0;
        public const double TunnelR = 3.4, TunnelZ = 2.2;
    }

    public static class Hub
    {
        static readonly Random R = new Random(99);

        public static void Build(Document doc)
        {
            Core(doc);
            Floors(doc);
            Airlock(doc);
            Habitat(doc);
            Greenhouse(doc);
            Hangar(doc);
            Tunnels(doc);
            Landing(doc);
        }

        // ---------------- 核心舱壳体 ----------------
        static void Core(Document doc)
        {
            Zone z = new Zone(doc, "核心舱-壳体与基础");
            Mesh m = z.M(MAT.Shell);
            Mesh mo = z.M(MAT.Orange);
            Mesh mm = z.M(MAT.Metal);
            // 基础环梁
            Geo.RingZ(mm, 0, 0, -0.7, 0.9, 23.6, 28.6, 64);
            for (int i = 0; i < 12; i++)
            {
                double a = i * 30;
                Geo.Box(mm, 27.0 * Math.Cos(a * G.D2R), 27.0 * Math.Sin(a * G.D2R), 0.25, 1.6, 4.4, 1.8, a, 0, MAT.Concrete);
            }
            // 主壳体
            Geo.DomeShell(m, 0, 0, 0.4, Layout.HubR, Layout.HubWall, Layout.HubCyl, 64, 22, 90);
            // 环向加强带
            for (int i = 0; i < 5; i++)
            {
                double zz = 0.9 + i * 1.8;
                Geo.RingZ(mm, 0, 0, zz, zz + 0.16, Layout.HubR - 0.05, Layout.HubR + 0.18, 64);
            }
            // 竖向肋
            for (int i = 0; i < 28; i++)
            {
                double a = i * 360.0 / 28;
                XYZ p0 = G.Polar(Layout.HubR + 0.12, a, 1.0);
                XYZ p1 = G.Polar(Layout.HubR + 0.12, a, Layout.HubCyl + 0.4);
                Geo.CylBetween(m, p0, p1, 0.10, 6, false, MAT.ShellWarm);
                if (i % 4 == 0)
                    Geo.CylBetween(m, p1, G.Polar(Layout.HubR + 0.10, a, Layout.HubCyl + 2.2), 0.08, 5, false, MAT.ShellWarm);
            }
            // 橙色腰线与入口标识
            Geo.RingZ(mo, 0, 0, 2.2, 2.55, Layout.HubR + 0.02, Layout.HubR + 0.14, 64);
            Geo.RingZ(mo, 0, 0, 7.55, 7.85, Layout.HubR + 0.02, Layout.HubR + 0.14, 64);
            // 窗带（外贴）
            for (int i = 0; i < 16; i++)
            {
                double a = i * 22.5 + 11.25;
                foreach (double zz in new double[] { 3.7, 9.8 })
                {
                    if (zz > Layout.HubCyl + 3.5) continue;
                    XYZ c = G.Polar(Layout.HubR + 0.10, a, zz);
                    Geo.Box(m, c.X, c.Y, zz, 2.0, 0.20, 1.15, a, 0, MAT.DarkMetal);
                    XYZ g = G.Polar(Layout.HubR + 0.22, a, zz);
                    Geo.Box(m, g.X, g.Y, zz, 1.75, 0.08, 0.90, a, 0, MAT.Glass);
                    XYZ gl = G.Polar(Layout.HubR + 0.24, a, zz - 0.52);
                    Geo.Box(m, gl.X, gl.Y, zz - 0.52, 1.75, 0.04, 0.06, a, 0, MAT.GlowCyan);
                }
            }
            // 顶部观察舱
            Geo.CylZ(mm, 0, 0, 32.6, 34.2, 4.2, 24);
            Geo.CylZ(m, 0, 0, 34.2, 34.5, 4.2, 24);
            Geo.CylZ(m, 0, 0, 34.5, 36.0, 3.6, 24);
            Geo.Sphere(m, G.P(0, 0, 36.0), 3.6, 24, 12);
            Geo.CylZ(z.M(MAT.Glass), 0, 0, 35.0, 36.6, 2.9, 24);
            for (int i = 0; i < 8; i++)
            {
                double a = i * 45;
                Geo.Box(m, 3.6 * Math.Cos(a * G.D2R), 3.6 * Math.Sin(a * G.D2R), 35.4, 0.18, 0.18, 2.6, a, 0);
            }
            // 屋顶设备
            Geo.CylZ(mm, 3.5, 2.0, 36.2, 39.5, 0.35, 10);
            Geo.CylZ(mm, 3.5, 2.0, 39.5, 39.9, 0.55, 10);
            Vehicles.Dish(mm, -3.2, 2.6, 36.2, 160, 2.2);
            Geo.Sphere(z.M(MAT.Red), G.P(3.5, 2.0, 40.1), 0.22, 8, 5);
            // 入口门廊（东侧）
            Geo.Box(mm, Layout.HubR + 0.25, 0, 3.6, 1.4, 7.6, 7.0, 0, 0);
            Geo.Box(m, Layout.HubR + 0.55, 0, 3.6, 0.5, 6.4, 5.8, 0, 0);
            Geo.Box(mo, Layout.HubR + 0.95, 0, 6.9, 0.6, 7.8, 0.5, 0, 0);
            for (int i = 0; i < 2; i++)
                Geo.Box(z.M(MAT.GlowCyan), Layout.HubR + 1.2, (i == 0 ? -1 : 1) * 3.55, 3.2, 0.12, 0.16, 4.6, 0, 0);
            z.Commit();
        }

        // ---------------- 楼板、中庭、楼梯 ----------------
        static void Floors(Document doc)
        {
            Zone z = new Zone(doc, "核心舱-楼板与中庭");
            Mesh mf = z.M(MAT.Floor);
            Mesh mm = z.M(MAT.Metal);
            Mesh mo = z.M(MAT.Orange);
            // 首层地坪
            Geo.CylZ(mf, 0, 0, 0.10, 0.28, 24.7, 64);
            Geo.RingZ(mm, 0, 0, 0.02, 0.10, 23.8, 24.8, 64);
            // 二、三层环形楼板
            foreach (double f in new double[] { Layout.F2, Layout.F3 })
            {
                Geo.RingZ(mf, 0, 0, f - 0.32, f, 7.0, 24.7, 64);
                Geo.RingZ(mm, 0, 0, f - 0.36, f - 0.30, 7.0, 24.7, 64);
                Geo.RingZ(mm, 0, 0, f - 0.05, f + 0.02, 6.85, 7.15, 64);
                // 楼板边灯带
                Geo.RingZ(z.M(MAT.GlowCyan), 0, 0, f - 0.09, f - 0.05, 7.14, 7.24, 64);
                // 中庭栏杆
                for (int i = 0; i < 32; i++)
                {
                    double a = i * 11.25;
                    XYZ p = G.Polar(7.05, a, f);
                    Geo.CylBetween(mf, p, G.Add(p, G.P(0, 0, 1.05)), 0.022, 5, false);
                }
                Geo.Torus(mf, G.P(0, 0, f + 1.05), G.P(0, 0, 1), 7.05, 0.03, 48, 5);
            }
            // 中庭旋转楼梯（0 → 11 m）
            Geo.SpiralStairs(mf, 0, 0, 0.2, 11.0, 1.4, 6.5, 30, 750, 46);
            Geo.CylZ(mm, 0, 0, 0.2, 11.5, 0.85, 16);
            // 楼梯栏板（螺旋线）
            List<XYZ> rail = new List<XYZ>();
            for (int i = 0; i <= 60; i++)
            {
                double a = 30 + 720.0 * i / 60;
                double zz = 1.15 + 10.8 * i / 60;
                rail.Add(G.Polar(6.55, a, zz));
            }
            Geo.TubePath(mm, rail, 0.035, 5);
            // 中庭吊灯与月球模型
            Geo.CylBetween(mm, G.P(0, 0, 31.0), G.P(0, 0, 20.0), 0.04, 5, false);
            Geo.Sphere(z.M(MAT.ShellWarm), G.P(0, 0, 18.6), 1.7, 20, 12);
            for (int i = 0; i < 9; i++)
            {
                Geo.Disk(z.M(MAT.RegolithDark), G.P(0, 0, 18.6), G.P(1, 0, 0), 0.55, 8);
            }
            Geo.Torus(mm, G.P(0, 0, 20.6), G.P(0, 0, 1), 2.6, 0.06, 24, 5);
            // 三层边缘的悬挑观景台
            for (int i = 0; i < 3; i++)
            {
                double a = 60 + i * 120;
                XYZ c = G.Polar(22.5, a, Layout.F3 + 0.02);
                Geo.Box(mf, c.X, c.Y, Layout.F3 + 0.10, 6.0, 4.0, 0.18, a + 90, 0);
                Geo.Box(mo, c.X, c.Y, Layout.F3 + 0.20, 6.0, 0.16, 0.10, a + 90, 0);
            }
            z.Commit();
        }

        // ---------------- 气闸、宇航服舱 ----------------
        static void Airlock(Document doc)
        {
            Zone z = new Zone(doc, "气闸与宇航服舱-壳体");
            Mesh m = z.M(MAT.Shell);
            Mesh mm = z.M(MAT.Metal);
            Mesh mo = z.M(MAT.Orange);
            // 主气闸
            Geo.CylZ(m, Layout.AirX, 0, 0.10, 5.4, Layout.AirR, 28);
            Geo.Sphere(m, G.P(Layout.AirX, 0, 5.4), Layout.AirR, 28, 12);
            Geo.CylZ(mm, Layout.AirX, 0, 5.4, 5.6, Layout.AirR + 0.2, 28);
            for (int i = 0; i < 3; i++)
                Geo.Torus(mm, G.P(Layout.AirX, 0, 1.2 + i * 1.4), G.P(0, 0, 1), Layout.AirR + 0.05, 0.06, 28, 6);
            // 气闸四门
            for (int i = 0; i < 4; i++)
            {
                double a = i * 90;
                XYZ c = G.P(Layout.AirX + Layout.AirR * Math.Cos(a * G.D2R), Layout.AirR * Math.Sin(a * G.D2R), 2.2);
                Geo.Box(mm, c.X, c.Y, 2.2, 0.25, 2.6, 4.2, a, 0);
                Geo.Box(z.M(MAT.DarkMetal), c.X + 0.3 * Math.Cos(a * G.D2R), c.Y + 0.3 * Math.Sin(a * G.D2R), 2.2, 0.08, 2.2, 3.8, a, 0);
                Geo.Box(mo, c.X, c.Y, 4.35, 0.4, 2.8, 0.18, a, 0);
                for (int k = 0; k < 3; k++)
                    Geo.Box(z.M(MAT.GlowCyan), c.X + 0.42 * Math.Cos(a * G.D2R), c.Y + 0.42 * Math.Sin(a * G.D2R), 3.2, 0.06, 0.16, 0.5, a, 0);
            }
            // 顶部设备与警示灯
            Geo.CylZ(mm, Layout.AirX, 0, 8.6, 9.4, 1.1, 12);
            Geo.Sphere(z.M(MAT.Red), G.P(Layout.AirX, 0, 9.55), 0.25, 8, 5);
            // 宇航服舱（大圆顶）
            // 地坪 + 环形墙（原来是一个实心圆柱，会把里面的宇航服整个埋掉）
            Geo.CylZ(m, Layout.SuitX, 0, 0.10, 0.28, Layout.SuitR, 36);
            Geo.RingZ(m, Layout.SuitX, 0, 0.28, 4.6, Layout.SuitR - 0.55, Layout.SuitR, 36);
            Geo.DomeShell(m, Layout.SuitX, 0, 4.6, Layout.SuitR, 0.55, 0.0, 36, 18, 90);
            Geo.RingZ(mm, Layout.SuitX, 0, 0.10, 0.55, Layout.SuitR - 0.55, Layout.SuitR + 0.25, 36);
            for (int i = 0; i < 20; i++)
            {
                double a = i * 18;
                Geo.CylBetween(m, G.P(Layout.SuitX + (Layout.SuitR + 0.12) * Math.Cos(a * G.D2R), (Layout.SuitR + 0.12) * Math.Sin(a * G.D2R), 0.6),
                    G.P(Layout.SuitX + (Layout.SuitR + 0.12) * Math.Cos(a * G.D2R), (Layout.SuitR + 0.12) * Math.Sin(a * G.D2R), 4.6), 0.08, 5, false, MAT.ShellWarm);
            }
            // 西侧连接门、东侧货运门
            Geo.Box(mm, Layout.SuitX - Layout.SuitR, 0, 2.4, 0.5, 5.2, 5.0, 0, 0);
            Geo.Box(z.M(MAT.DarkMetal), Layout.SuitX - Layout.SuitR + 0.4, 0, 2.4, 0.12, 4.4, 4.4, 0, 0);
            Geo.Box(mo, Layout.SuitX - Layout.SuitR + 0.5, 0, 5.2, 0.2, 5.4, 0.5, 0, 0);
            Geo.Box(mm, Layout.SuitX + Layout.SuitR, 0, 2.6, 0.5, 6.0, 5.4, 0, 0);
            Geo.Box(m, Layout.SuitX + Layout.SuitR + 0.35, 0, 2.6, 0.2, 5.2, 4.6, 0, 0);
            for (int i = 0; i < 5; i++)
                Geo.Box(mo, Layout.SuitX + Layout.SuitR + 0.55, -2.4 + i * 1.2, 0.45, 0.12, 0.9, 0.6, 0, 0);
            // 外部坡道与灯
            Geo.Box(mm, Layout.SuitX + Layout.SuitR + 2.4, 0, 0.15, 4.8, 5.0, 0.3, 0, 3);
            for (int i = 0; i < 4; i++)
            {
                double a = 45 + i * 90;
                Geo.CylZ(mm, Layout.SuitX + (Layout.SuitR + 0.6) * Math.Cos(a * G.D2R), (Layout.SuitR + 0.6) * Math.Sin(a * G.D2R), 0.1, 3.4, 0.10, 6);
                Geo.Box(z.M(MAT.GlowWarm), Layout.SuitX + (Layout.SuitR + 0.6) * Math.Cos(a * G.D2R), (Layout.SuitR + 0.6) * Math.Sin(a * G.D2R), 3.45, 0.5, 0.3, 0.18, a, 0);
            }
            z.Commit();
        }

        // ---------------- 四座居住穹顶 ----------------
        static void Habitat(Document doc)
        {
            for (int k = 0; k < 4; k++)
            {
                double ang = 45 + k * 90;
                double cx = Layout.DomeDist * Math.Cos(ang * G.D2R);
                double cy = Layout.DomeDist * Math.Sin(ang * G.D2R);
                Zone z = new Zone(doc, "居住穹顶-" + (char)('A' + k));
                Mesh m = z.M(MAT.ShellWarm);
                Mesh mm = z.M(MAT.Metal);
                Mesh mo = z.M(MAT.Orange);
                Geo.RingZ(mm, cx, cy, -0.5, 0.7, Layout.DomeR - 0.8, Layout.DomeR + 0.7, 36);
                Geo.DomeShell(m, cx, cy, 0.6, Layout.DomeR, Layout.DomeWall, 4.2, 36, 16, 90);
                Geo.RingZ(mo, cx, cy, 1.8, 2.0, Layout.DomeR + 0.02, Layout.DomeR + 0.12, 36);
                // 窗
                for (int i = 0; i < 8; i++)
                {
                    double a = i * 45 + 22.5;
                    double x = cx + (Layout.DomeR + 0.08) * Math.Cos(a * G.D2R);
                    double y = cy + (Layout.DomeR + 0.08) * Math.Sin(a * G.D2R);
                    Geo.Box(z.M(MAT.Glass), x, y, 3.0, 1.4, 0.10, 1.0, a, 0);
                    Geo.Box(mm, x, y, 3.0, 1.55, 0.06, 1.15, a, 0);
                }
                // 屋顶设备
                Geo.CylZ(mm, cx, cy, Layout.DomeR + 4.9, Layout.DomeR + 5.5, 1.0, 12);
                Geo.Sphere(z.M(MAT.GlowCyan), G.P(cx, cy, Layout.DomeR + 5.7), 0.18, 8, 5);
                // 入口雨棚（朝向核心舱）
                double ina = ang + 180;
                XYZ door = G.P(cx + Layout.DomeR * Math.Cos(ina * G.D2R), cy + Layout.DomeR * Math.Sin(ina * G.D2R), 0);
                Geo.Box(mm, door.X, door.Y, 2.9, 3.6, 0.4, 0.3, ina, 0, MAT.Shell);
                for (int i = 0; i < 2; i++)
                    Geo.CylBetween(mm, G.P(door.X + (i == 0 ? -1.6 : 1.6) * Math.Sin(ina * G.D2R), door.Y + (i == 0 ? 1.6 : -1.6) * Math.Cos(ina * G.D2R), 0.1),
                        G.P(door.X + (i == 0 ? -1.6 : 1.6) * Math.Sin(ina * G.D2R), door.Y + (i == 0 ? 1.6 : -1.6) * Math.Cos(ina * G.D2R), 2.9), 0.06, 5, false);
                z.Commit();
            }
        }

        // ---------------- 温室 ----------------
        static void Greenhouse(Document doc)
        {
            Zone z = new Zone(doc, "温室穹顶-壳体");
            Mesh mm = z.M(MAT.ShellWarm);
            Mesh mg = z.M(MAT.Glass);
            double cx = 0, cy = Layout.GreenY;
            Geo.RingZ(mm, cx, cy, -0.5, 0.8, Layout.GreenR - 0.8, Layout.GreenR + 0.8, 48);
            Geo.CylZ(mm, cx, cy, 0.8, 5.6, Layout.GreenR, 48);
            Geo.RingZ(z.M(MAT.GlowCyan), cx, cy, 5.5, 5.65, Layout.GreenR + 0.02, Layout.GreenR + 0.15, 48);
            Geo.DomeShell(mg, cx, cy, 5.6, Layout.GreenR, 0.30, 0.0, 48, 16, 90);
            for (int i = 0; i < 24; i++)
            {
                double a = i * 15;
                List<XYZ> rib = new List<XYZ>();
                for (int s = 0; s <= 12; s++)
                {
                    double ph = 90.0 * s / 12;
                    rib.Add(G.P(cx + Layout.GreenR * Math.Cos(ph * G.D2R) * Math.Cos(a * G.D2R),
                        cy + Layout.GreenR * Math.Cos(ph * G.D2R) * Math.Sin(a * G.D2R),
                        5.6 + Layout.GreenR * Math.Sin(ph * G.D2R)));
                }
                Geo.TubePath(mm, rib, 0.10, 5);
            }
            for (int r = 1; r <= 3; r++)
            {
                double ph = 90.0 * r / 4;
                double rr = Layout.GreenR * Math.Cos(ph * G.D2R);
                Geo.Torus(mm, G.P(cx, cy, 5.6 + Layout.GreenR * Math.Sin(ph * G.D2R)), G.P(0, 0, 1), rr, 0.09, 48, 5);
            }
            // 顶部通风帽
            Geo.CylZ(mm, cx, cy, 5.6 + Layout.GreenR - 0.2, 5.6 + Layout.GreenR + 1.2, 1.2, 12);
            Geo.CylZ(mm, cx, cy, 5.6 + Layout.GreenR + 1.2, 5.6 + Layout.GreenR + 1.5, 1.6, 12);
            // 入口
            Geo.Box(mm, cx, cy - Layout.GreenR, 2.8, 4.0, 0.5, 4.4, 0, 0);
            Geo.Box(z.M(MAT.DarkMetal), cx, cy - Layout.GreenR + 0.4, 2.8, 3.4, 0.12, 3.8, 0, 0);
            z.Commit();
        }

        // ---------------- 机库 ----------------
        static void Hangar(Document doc)
        {
            Zone z = new Zone(doc, "机库-壳体与地坪");
            Mesh m = z.M(MAT.Shell);
            Mesh mm = z.M(MAT.Metal);
            Mesh mo = z.M(MAT.Orange);
            double y0 = Layout.HangarY0, y1 = Layout.HangarY1, rr = Layout.HangarR;
            Geo.Box(z.M(MAT.Floor), 0, (y0 + y1) / 2, 0.12, 2 * rr + 2, y1 - y0 + 2, 0.24);
            Geo.ArchShell(m, y0, y1, 0.20, rr, 0.55, 36, 0, 180, false);
            // 拱肋
            for (int i = 0; i <= 10; i++)
            {
                double y = y0 + (y1 - y0) * i / 10;
                List<XYZ> rib = new List<XYZ>();
                for (int s = 0; s <= 12; s++)
                {
                    double a = Math.PI * s / 12;
                    rib.Add(G.P((rr + 0.10) * Math.Cos(a), y, 0.2 + (rr + 0.10) * Math.Sin(a)));
                }
                Geo.TubePath(mm, rib, 0.09, 5);
            }
            // 南端门框（中间留空，机库门保持开启）
            Geo.Box(mm, -(rr + 0.6), y0 - 0.15, 4.5, 1.2, 0.5, 9.0, 0, 0);
            Geo.Box(mm, (rr + 0.6), y0 - 0.15, 4.5, 1.2, 0.5, 9.0, 0, 0);
            Geo.Box(mm, 0, y0 - 0.15, 8.7, 2 * rr + 2.4, 0.5, 0.9, 0, 0);
            for (int i = 0; i < 2; i++)
            {
                double x = (i == 0 ? -1 : 1) * 9.0;
                Geo.Box(mo, x, y0 - 0.5, 4.5, 8.0, 0.3, 8.6, 0, 0);
                for (int k = 0; k < 6; k++)
                    Geo.Box(z.M(MAT.GlowWarm), x, y0 - 0.70, 1.2 + k * 1.3, 7.2, 0.06, 0.12, 0, 0);
            }
            Geo.Box(mm, 0, y0 - 0.15, 9.1, 2 * rr + 2.4, 0.5, 0.4, 0, 0, MAT.Orange);
            // 北端设备间
            Geo.Box(m, 0, y1 - 2.5, 2.6, 10, 5, 5.2);
            Geo.Box(z.M(MAT.DarkMetal), 0, y1 - 5.05, 2.4, 3.0, 0.15, 2.4, 0, 0);
            // 侧向控制室
            Geo.Box(m, 10.5, y1 - 8, 2.2, 6, 7, 4.4);
            Geo.Box(z.M(MAT.Glass), 9.4, y1 - 8, 2.7, 0.08, 5.2, 1.4, 0, 0);
            Geo.Box(m, -10.0, y1 - 10, 2.0, 4.5, 5.0, 4.0);
            // 外部门坡道
            Geo.Box(z.M(MAT.Pad), 0, y0 - 6, 0.1, 14, 11, 0.2, 0, 0);
            z.Commit();

            // 机库内部设施（壳体之外另开 Zone，便于隐藏）
            Zone zi = new Zone(doc, "机库-内部设施");
            Mesh mi = zi.M(MAT.Metal);
            Mesh mf = zi.M(MAT.Floor);
            Vehicles.Rover(zi.M(MAT.White), -5, y0 + 10, 0.24, 0);
            Vehicles.Rover(zi.M(MAT.Orange), 6, y0 + 9, 0.24, 180);
            Vehicles.Robot(zi.M(MAT.White), 2, y0 + 17, 0.24, 90, true);
            for (int i = 0; i < 6; i++)
                Vehicles.Container(mi, -10 + i * 4.2, y1 - 10, 0.24, 0, 4.0);
            for (int i = 0; i < 2; i++)
                Geo.Box(mi, -10.5 + i * 1.4, y1 - 6, 1.2, 0.12, 5.0, 2.4, 0, 0);
            Geo.Box(mf, 8, y1 - 8, 0.25, 6, 7, 0.25);
            zi.Commit();
        }

        // ---------------- 连接隧道 ----------------
        static void Tunnels(Document doc)
        {
            Zone z = new Zone(doc, "连接隧道");
            // 核心舱 → 四座居住穹顶
            for (int k = 0; k < 4; k++)
            {
                double a = 45 + k * 90;
                Tunnel(z, Layout.HubR * Math.Cos(a * G.D2R), Layout.HubR * Math.Sin(a * G.D2R),
                    (Layout.DomeDist - Layout.DomeR) * Math.Cos(a * G.D2R), (Layout.DomeDist - Layout.DomeR) * Math.Sin(a * G.D2R));
            }
            // 核心舱 → 气闸 → 宇航服舱
            Tunnel(z, Layout.HubR, 0, Layout.AirX - Layout.AirR, 0);
            Tunnel(z, Layout.AirX + Layout.AirR, 0, Layout.SuitX - Layout.SuitR, 0);
            // 核心舱 → 温室
            Tunnel(z, 0, Layout.HubR, 0, Layout.GreenY - Layout.GreenR);
            z.Commit();
        }

        static void Tunnel(Zone z, double x0, double y0, double x1, double y1)
        {
            Mesh m = z.M(MAT.ShellWarm);
            Mesh mf = z.M(MAT.Floor);
            Mesh mm = z.M(MAT.Metal);
            Mesh mg = z.M(MAT.GlowCyan);
            double r = Layout.TunnelR, zc = Layout.TunnelZ;
            XYZ a = G.P(x0, y0, zc), b = G.P(x1, y1, zc);
            double len = G.Len(G.Sub(b, a));
            double yaw = Math.Atan2(y1 - y0, x1 - x0) / G.D2R;
            Geo.CylBetween(m, a, b, r, 28, false);
            Geo.CylBetween(m, a, b, r - 0.28, 28, false);
            XYZ tu = G.Unit(G.Sub(b, a));
            XYZ d0 = G.Add(a, G.Mul(tu, 0.45));
            XYZ d1 = G.Sub(b, G.Mul(tu, 0.45));
            Parts.TunnelDoor(m, d0.X, d0.Y, zc, yaw, r);
            Parts.TunnelDoor(m, d1.X, d1.Y, zc, yaw, r);
            Geo.CylBetween(mf, G.P(x0, y0, 0.15), G.P(x1, y1, 0.15), 0, 0, false);
            // 地坪
            Geo.Box(mf, (x0 + x1) / 2, (y0 + y1) / 2, 0.16, len, 5.2, 0.22, yaw, 0);
            // 加强环
            int n = Math.Max(2, (int)(len / 4.2));
            XYZ ax = G.Unit(G.Sub(b, a));
            for (int i = 1; i < n; i++)
            {
                XYZ c = G.Add(a, G.Mul(G.Sub(b, a), (double)i / n));
                Geo.Torus(mm, c, ax, r + 0.02, 0.14, 28, 6);
                for (int k = 0; k < 6; k++)
                {
                    double t = k * 60 * G.D2R;
                    XYZ up = Math.Abs(ax.Z) < 0.9 ? G.P(0, 0, 1) : G.P(1, 0, 0);
                    XYZ e1 = G.Unit(G.Cross(ax, up));
                    XYZ e2 = G.Cross(ax, e1);
                    XYZ p = G.Add(c, G.Add(G.Mul(e1, (r - 0.3) * Math.Cos(t)), G.Mul(e2, (r - 0.3) * Math.Sin(t))));
                    Geo.Torus(mm, c, ax, r + 0.02, 0.05, 4, 4);
                    break;
                }
            }
            // 顶灯
            int nl = Math.Max(2, (int)(len / 5.0));
            for (int i = 0; i <= nl; i++)
            {
                XYZ c = G.Add(a, G.Mul(G.Sub(b, a), i / (double)nl));
                Geo.Box(mg, c.X, c.Y, zc + r - 0.45, 1.2, 0.25, 0.06, yaw, 0);
                Geo.Box(mm, c.X, c.Y, zc + r - 0.36, 1.35, 0.32, 0.06, yaw, 0);
            }
            // 侧壁管线与扶手
            for (int i = 0; i < 2; i++)
            {
                double off = (i == 0 ? -1 : 1) * (r - 1.0);
                XYZ p0 = G.Add(G.P(x0, y0, 0), G.RotZ(G.P(0, off, 0), yaw));
                XYZ p1 = G.Add(G.P(x1, y1, 0), G.RotZ(G.P(0, off, 0), yaw));
                Geo.TubePath(i == 0 ? mm : z.M(MAT.Orange), new XYZ[] { G.P(p0.X, p0.Y, 1.1), G.P(p1.X, p1.Y, 1.1) }, 0.10, 6);
                Geo.TubePath(mm, new XYZ[] { G.P(p0.X, p0.Y, 0.55), G.P(p1.X, p1.Y, 0.55) }, 0.04, 5);
                Geo.TubePath(mm, new XYZ[] { G.P(p0.X, p0.Y, 1.0), G.P(p1.X, p1.Y, 1.0) }, 0.035, 5);
                for (int s = 0; s <= 8; s++)
                {
                    double t = (double)s / 8;
                    XYZ p = G.P(p0.X + (p1.X - p0.X) * t, p0.Y + (p1.Y - p0.Y) * t, 0.55);
                    Geo.CylBetween(mm, p, G.Add(p, G.P(0, 0, 0.45)), 0.028, 5, false);
                }
            }
            // 中部舱门框
            if (len > 30)
            {
                XYZ mid = G.Add(a, G.Mul(G.Sub(b, a), 0.5));
                Geo.Torus(mm, mid, ax, r - 0.15, 0.20, 28, 6);
                Parts.TunnelDoor(m, mid.X, mid.Y, zc, yaw, r);
            }
        }

        // ---------------- 着陆区 ----------------
        static void Landing(Document doc)
        {
            Zone z = new Zone(doc, "着陆区-着陆坪与着陆器");
            Mesh m = z.M(MAT.White);
            Vehicles.LandingPad(m, 0, Layout.PadY, 0.12, Layout.PadR);
            Vehicles.Lander(m, 0, Layout.PadY, 0.12, 0);
            // 着陆区配套
            Mesh mm = z.M(MAT.Metal);
            for (int i = 0; i < 4; i++)
            {
                double a = 45 + i * 90;
                double x = 30 * Math.Cos(a * G.D2R), y = Layout.PadY + 30 * Math.Sin(a * G.D2R);
                Geo.CylZ(mm, x, y, 0.1, 7.0, 0.12, 6);
                Geo.Box(z.M(MAT.GlowWarm), x, y, 7.1, 1.0, 0.8, 0.3, a, 0);
            }
            for (int i = 0; i < 3; i++)
                Vehicles.Container(mm, 24 + i * 3.2, Layout.PadY + 30, 0.12, 90, 6.0);
            Vehicles.Tank(z.M(MAT.Metal), -32, Layout.PadY + 26, 0.12, 2.2, 7.0);
            Geo.Box(z.M(MAT.ShellWarm), -32, Layout.PadY + 35, 1.7, 5.0, 4.0, 3.4);
            z.Commit();
        }
    }
}
