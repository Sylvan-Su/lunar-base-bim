using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace LunarBIM
{
    // 舱内精装：指挥、实验、餐饮、医疗、居住、休眠、休闲、健身、气闸宇航服、温室
    public static class Interiors
    {
        const double Z0 = 0.28, Z2 = 5.02, Z3 = 11.02;
        static readonly Random R = new Random(2026);

        public static void Build(Document doc)
        {
            CoreGround(doc);
            CoreF2(doc);
            CoreF3(doc);
            SuitBay(doc);
            Habitats(doc);
            Greenhouse(doc);
            HangarExtra(doc);
        }

        static void P(double r, double a, out double x, out double y)
        {
            x = r * Math.Cos(a * G.D2R);
            y = r * Math.Sin(a * G.D2R);
        }

        static void Light(Mesh m, double r, double a, double z, double w, double d)
        {
            double x, y; P(r, a, out x, out y);
            Geo.Box(m, x, y, z, w, d, 0.05, a, 0);
        }

        // 径向隔墙（带门洞）
        static void RadialWall(Mesh m, Mesh md, double a, double r0, double r1, double z0, double h, double doorR)
        {
            double th = 0.16;
            double x0, y0, x1, y1;
            double g0 = doorR - 0.72, g1 = doorR + 0.72;
            Seg(m, a, r0, g0, z0, h, th);
            Seg(m, a, g1, r1, z0, h, th);
            // 门楣
            P(g0, a, out x0, out y0); P(g1, a, out x1, out y1);
            Geo.Box(m, (x0 + x1) / 2, (y0 + y1) / 2, z0 + 2.25 + (h - 2.25) / 2, g1 - g0, th, h - 2.25, a, 0);
            // 门框与滑门
            for (int i = 0; i < 2; i++)
            {
                P(i == 0 ? g0 : g1, a, out x0, out y0);
                Geo.CylZ(md, x0, y0, z0, z0 + 2.25, 0.07, 8);
            }
            P(g0 + 0.36, a, out x0, out y0);
            Geo.Box(md, x0, y0, z0 + 1.1, 0.72, 0.06, 2.15, a, 0);
            P(g1 - 0.36, a, out x1, out y1);
            Geo.Box(md, x1, y1, z0 + 1.1, 0.72, 0.06, 2.15, a, 0);
        }

        static void Seg(Mesh m, double a, double r0, double r1, double z0, double h, double th)
        {
            double x0, y0, x1, y1;
            P(r0, a, out x0, out y0); P(r1, a, out x1, out y1);
            double len = r1 - r0;
            Geo.Box(m, (x0 + x1) / 2, (y0 + y1) / 2, z0 + h / 2, len, th, h, a, 0);
        }

        static void DiningSet(Zone z, double r, double a, double z0, double tw, double td)
        {
            double x, y; P(r, a, out x, out y);
            Parts.Table(z.M(MAT.Wood), x, y, z0, tw, td, 0.76, a + 90);
            for (int i = 0; i < 4; i++)
            {
                double dx = (i == 0 ? -1 : i == 1 ? 1 : 0) * (tw / 2 + 0.35);
                double dy = (i == 2 ? -1 : i == 3 ? 1 : 0) * (td / 2 + 0.35);
                XYZ p = Parts.L(x, y, a + 90, dx, dy);
                double yaw = Math.Atan2(-dx, dy) / G.D2R + a + 90;
                Parts.Chair(z.M(MAT.FabricBlue), p.X, p.Y, z0, yaw);
            }
        }

        // ---------------- 一层 ----------------
        static void CoreGround(Document doc)
        {
            Zone z = new Zone(doc, "核心舱-一层 指挥/实验/餐饮/医疗");
            Mesh mw = z.M(MAT.Wall);
            Mesh md = z.M(MAT.DarkMetal);
            Mesh mgl = z.M(MAT.GlowWarm);
            Mesh mcy = z.M(MAT.GlowCyan);
            Mesh mfl = z.M(MAT.Floor);
            double[] walls = { 55, 115, 175, 235, 295, 355 };
            foreach (double a in walls) RadialWall(mw, md, a, 9.2, 24.45, Z0, 4.35, 10.2);
            // 房间灯
            foreach (double a in new double[] { 25, 85, 145, 205, 265, 325 })
            {
                Light(mgl, 12, a, 4.56, 2.2, 0.9);
                Light(mgl, 18, a, 4.56, 2.2, 0.9);
                Light(mgl, 23, a, 4.56, 2.2, 0.9);
                double x, y; P(9.0, a, out x, out y);
                Geo.Box(mcy, x, y, 4.58, 0.6, 0.10, 0.04, a, 0);
            }
            // 入口地面导视
            Geo.Box(mfl, 8.0, 0, Z0 + 0.005, 1.2, 26.0, 0.01, 0, 0);
            for (int i = 0; i < 6; i++)
                Geo.Box(mcy, 8.0, 2.0 + i * 3.6, Z0 + 0.01, 0.9, 0.18, 0.02, 0, 0);

            // 指挥中心（55–115°，中心 85°）
            for (int i = 0; i < 3; i++)
            {
                double a = 68 + i * 17;
                double x, y; P(17.0, a, out x, out y);
                Parts.Console(z.M(MAT.DarkMetal), x, y, Z0, a - 90);
                double cx, cy; P(15.4, a, out cx, out cy);
                Parts.Chair(z.M(MAT.FabricBlue), cx, cy, Z0, a + 90);
            }
            {
                double x, y; P(24.15, 85, out x, out y);
                Parts.Screen(z.M(MAT.Screen), x, y, Z0 + 1.55, 7.0, 3.4, 85 + 90, false);
                Parts.Screen(z.M(MAT.Screen), x, y, Z0 + 3.35, 2.0, 1.0, 85 + 90, false);
            }
            DiningSet(z, 12.2, 85, Z0, 2.4, 1.1);
            {
                double x, y; P(22.8, 68, out x, out y);
                Parts.Shelf(z.M(MAT.Metal), x, y, Z0, 2.6, 0.45, 2.0, 68 + 90, true);
                double x2, y2; P(22.8, 102, out x2, out y2);
                Parts.Shelf(z.M(MAT.Metal), x2, y2, Z0, 2.6, 0.45, 2.0, 102 + 90, true);
            }

            // 实验室（115–175°，中心 145°）
            for (int i = 0; i < 2; i++)
            {
                double a = 122 + i * 46;
                double x, y; P(16.5, a, out x, out y);
                Parts.Table(z.M(MAT.Metal), x, y, Z0, 4.2, 1.0, 0.86, a + 90);
                for (int k = 0; k < 3; k++)
                {
                    XYZ p = Parts.L(x, y, a + 90, -1.3 + k * 1.3, -0.9);
                    Parts.Stool(z.M(MAT.Metal), p.X, p.Y, Z0, a + 90);
                }
            }
            {
                double x, y; P(21.5, 145, out x, out y);
                Geo.Box(z.M(MAT.DarkMetal), x, y, Z0 + 0.9, 2.4, 1.2, 1.8, 145 + 90, 0);
                Geo.Box(z.M(MAT.Glass), x, y, Z0 + 1.25, 1.9, 1.0, 0.9, 145 + 90, 0);
                Geo.Box(z.M(MAT.White), x, y, Z0 + 1.8, 2.2, 0.9, 0.1, 145 + 90, 0);
                double x2, y2; P(23.3, 134, out x2, out y2);
                Parts.Shelf(z.M(MAT.Metal), x2, y2, Z0, 2.0, 0.5, 2.0, 134 + 90, true);
                double x3, y3; P(23.3, 156, out x3, out y3);
                Parts.Shelf(z.M(MAT.Metal), x3, y3, Z0, 2.0, 0.5, 2.0, 156 + 90, false);
                // 显微镜
                for (int i = 0; i < 2; i++)
                {
                    double xm, ym; P(17.0, 128 + i * 34, out xm, out ym);
                    Geo.CylZ(z.M(MAT.DarkMetal), xm, ym, Z0 + 0.9, Z0 + 1.02, 0.18, 10);
                    Geo.CylBetween(z.M(MAT.DarkMetal), G.P(xm, ym, Z0 + 1.0), G.P(xm, ym, Z0 + 1.42), 0.04, 6, true);
                    Geo.CylBetween(z.M(MAT.DarkMetal), G.P(xm, ym, Z0 + 1.38), G.P(xm + 0.18, ym, Z0 + 1.38), 0.03, 6, true);
                }
            }

            // 餐厅与厨房（175–235°，中心 205°）
            {
                double x, y; P(21.3, 205, out x, out y);
                Parts.Kitchen(z.M(MAT.Metal), x, y, Z0, 7.2, 205 + 90);
                DiningSet(z, 14.0, 190, Z0, 2.0, 1.0);
                DiningSet(z, 15.2, 205, Z0, 2.0, 1.0);
                DiningSet(z, 14.0, 220, Z0, 2.0, 1.0);
                double sx, sy; P(18.0, 205, out sx, out sy);
                Geo.Box(z.M(MAT.Wood), sx, sy, Z0 + 0.55, 5.6, 1.0, 1.1, 205 + 90, 0);
                for (int i = 0; i < 5; i++)
                    Geo.Box(z.M(i % 2 == 0 ? MAT.Food : MAT.Plant), sx + 2.3 * Math.Cos(205 * G.D2R) - i * 1.1 * Math.Sin(205 * G.D2R),
                        sy + 2.3 * Math.Sin(205 * G.D2R) + i * 1.1 * Math.Cos(205 * G.D2R), Z0 + 1.16, 0.4, 0.35, 0.12, 205, 0);
                double mx, my; P(23.9, 205, out mx, out my);
                Parts.Screen(z.M(MAT.Screen), mx, my, Z0 + 1.5, 2.6, 1.4, 205 + 90, false);
            }

            // 医疗舱（295–355°，中心 325°）
            for (int i = 0; i < 2; i++)
            {
                double a = 310 + i * 30;
                double x, y; P(18.0, a, out x, out y);
                Parts.Bed(z.M(MAT.FabricTeal), x, y, Z0, a + 90, MAT.FabricTeal);
                double mx, my; P(16.0, a, out mx, out my);
                Geo.Box(z.M(MAT.Metal), mx, my, Z0 + 1.35, 0.5, 0.45, 0.65, a, 0);
                Geo.Box(z.M(MAT.Screen), mx, my, Z0 + 1.45, 0.42, 0.04, 0.38, a, 0);
                // 隐私帘
                for (int k = 0; k < 3; k++)
                {
                    double aa = a + 180 + (k - 1) * 24;
                    double px, py; P(19.4, aa, out px, out py);
                    Geo.Box(z.M(MAT.FabricBlue), px, py, Z0 + 1.9, 0.04, 2.4, 2.6, aa, 0);
                }
                Geo.Box(z.M(MAT.GlowWarm), x, y, Z0 + 2.8, 1.6, 0.5, 0.06, a, 0);
            }
            {
                double x, y; P(22.8, 325, out x, out y);
                Parts.Shelf(z.M(MAT.Metal), x, y, Z0, 2.4, 0.5, 2.0, 325 + 90, false);
                double sx, sy; P(14.0, 340, out sx, out sy);
                Geo.Box(z.M(MAT.Metal), sx, sy, Z0 + 0.5, 1.4, 0.6, 0.9, 340, 0);
                Geo.Box(z.M(MAT.White), sx, sy, Z0 + 0.98, 1.4, 0.6, 0.06, 340, 0);
                Geo.CylBetween(z.M(MAT.Metal), G.P(sx, sy, Z0 + 1.0), G.P(sx, sy, Z0 + 1.8), 0.03, 6, false);
                Geo.CylZ(z.M(MAT.Metal), sx, sy, Z0 + 1.75, Z0 + 1.82, 0.22, 10);
            }

            // 储藏与洗衣（235–295°）
            for (int i = 0; i < 4; i++)
            {
                double a = 245 + i * 15;
                double x, y; P(20.0 + (i % 2) * 3.0, a, out x, out y);
                Parts.Shelf(z.M(MAT.Metal), x, y, Z0, 2.8, 0.55, 2.2, a + 90, i < 2);
            }
            for (int i = 0; i < 6; i++)
            {
                double a = 242 + i * 17;
                double x, y; P(12.5 + (i % 2) * 2.2, a, out x, out y);
                Parts.Crate(z.M(MAT.Orange), x, y, Z0, a, 0.8);
            }
            for (int i = 0; i < 4; i++)
            {
                double x, y; P(15.0, 238 + i * 18, out x, out y);
                Parts.Barrel(z.M(MAT.Metal), x, y, Z0, 0);
            }
            {
                double x, y; P(22.5, 280, out x, out y);
                Parts.Shower(z.M(MAT.Glass), x, y, Z0, 280 + 90);
                double tx, ty; P(22.5, 288, out tx, out ty);
                Parts.Toilet(z.M(MAT.White), tx, ty, Z0, 288 + 90);
                Parts.Mirror(z.M(MAT.Metal), tx, ty, Z0, 0.9, 0.8, 288 + 90);
            }

            // 入口大厅（355–55°）
            {
                double x, y; P(13.5, 25, out x, out y);
                Geo.Box(z.M(MAT.Wood), x, y, Z0 + 0.55, 3.4, 0.9, 1.1, 25 + 90, 0);
                Geo.Box(z.M(MAT.Metal), x, y, Z0 + 1.12, 3.5, 1.0, 0.06, 25 + 90, 0);
                Geo.Box(z.M(MAT.Screen), x, y, Z0 + 1.45, 1.1, 0.05, 0.55, 25 + 90, 0);
                Parts.Chair(z.M(MAT.FabricTeal), x, y - 1.0, Z0, 25 + 90);
                double cx, cy; P(18.5, 12, out cx, out cy);
                Parts.Sofa(z.M(MAT.FabricOrange), cx, cy, Z0, 2.4, 12 + 90, MAT.FabricOrange);
                double dx2, dy2; P(18.5, 38, out dx2, out dy2);
                Parts.Sofa(z.M(MAT.FabricTeal), dx2, dy2, Z0, 2.4, 38 + 90, MAT.FabricTeal);
                double tx, ty; P(18.5, 25, out tx, out ty);
                Parts.CoffeeTable(z.M(MAT.Wood), tx, ty, Z0, 2.0, 0.9, 25 + 90);
                for (int i = 0; i < 4; i++)
                {
                    double px, py; P(22.0, 8 + i * 12, out px, out py);
                    Parts.Plant(z.M(MAT.Plant), px, py, Z0, 1.0);
                }
                double sx, sy; P(23.8, 35, out sx, out sy);
                Parts.Screen(z.M(MAT.Screen), sx, sy, Z0 + 1.6, 3.2, 1.8, 35 + 90, false);
            }
            z.Commit();
        }

        // ---------------- 二层 ----------------
        static void CoreF2(Document doc)
        {
            Zone z = new Zone(doc, "核心舱-二层 居住/休眠/照片墙/卫浴");
            Mesh mw = z.M(MAT.Wall);
            Mesh md = z.M(MAT.DarkMetal);
            Mesh mgl = z.M(MAT.GlowWarm);
            double[] walls = { 55, 115, 175, 235, 295, 355 };
            foreach (double a in walls) RadialWall(mw, md, a, 9.2, 24.45, Z2, 4.2, 10.2);
            foreach (double a in new double[] { 25, 85, 145, 205, 265, 325 })
            {
                Light(mgl, 12, a, 9.08, 2.2, 0.9);
                Light(mgl, 18, a, 9.08, 2.2, 0.9);
                Light(mgl, 23, a, 9.08, 2.2, 0.9);
            }

            // 三间乘员舱
            double[][] rooms = new double[][] {
                new double[] { 12, 42, 25 }, new double[] { 68, 102, 85 }, new double[] { 312, 342, 327 } };
            foreach (double[] rm in rooms)
                CrewRoom(z, rm[0], rm[1], rm[2]);

            // 休眠舱（115–175°）
            for (int i = 0; i < 3; i++)
            {
                double a = 128 + i * 17;
                double x, y;
                P(12.6, a, out x, out y);
                Parts.HiberPod(z.M(MAT.ShellWarm), x, y, Z2, a + 180, i);
                P(21.0, a, out x, out y);
                Parts.HiberPod(z.M(MAT.ShellWarm), x, y, Z2, a, i + 3);
                double px, py; P(16.8, a, out px, out py);
                Geo.CylZ(z.M(MAT.DarkMetal), px, py, Z2 + 3.2, Z2 + 3.8, 0.12, 8);
                Geo.Box(z.M(MAT.GlowCyan), px, py, Z2 + 3.12, 0.9, 0.18, 0.06, a, 0);
            }
            {
                double x, y; P(17.0, 145, out x, out y);
                Parts.Console(z.M(MAT.DarkMetal), x, y, Z2, 145 + 90);
                double ox, oy; P(22.8, 145, out ox, out oy);
                for (int i = 0; i < 3; i++)
                    Geo.CylZ(z.M(MAT.Metal), ox + (i - 1) * 0.6, oy, Z2 + 0.2, Z2 + 1.7, 0.20, 12);
                Geo.Box(z.M(MAT.Screen), x, y, Z2 + 1.7, 2.0, 0.05, 1.1, 145, 0);
            }

            // 照片墙与阅读角（175–235°）
            for (int i = 0; i < 3; i++)
            {
                double a = 185 + i * 20;
                double x, y; P(22.6, a, out x, out y);
                Parts.PhotoWall(z.M(MAT.Wall), x, y, Z2, a - 90, 2.3);
            }
            {
                double x, y; P(15.5, 205, out x, out y);
                Parts.Shelf(z.M(MAT.Wood), x, y, Z2, 2.8, 0.45, 2.1, 205 + 90, true);
                Parts.Sofa(z.M(MAT.FabricBlue), x, y - 2.2, Z2, 1.8, 205 + 90, MAT.FabricBlue);
                Parts.Sofa(z.M(MAT.FabricTeal), x, y + 2.2, Z2, 1.8, 205 + 90, MAT.FabricTeal);
                Parts.CoffeeTable(z.M(MAT.Wood), x, y, Z2, 1.8, 0.8, 205 + 90);
                Parts.Rug(z.M(MAT.FabricOrange), x, y, Z2, 3.4, 2.6, 205 + 90, MAT.FabricOrange);
                double lx, ly; P(21.5, 205, out lx, out ly);
                Geo.Box(z.M(MAT.Metal), lx - 1.2, ly, Z2 + 0.55, 0.8, 0.8, 1.1, 205, 0);
                Geo.Box(z.M(MAT.Metal), lx + 1.2, ly, Z2 + 0.55, 0.8, 0.8, 1.1, 205, 0);
                Parts.Shelf(z.M(MAT.Metal), lx, ly + 2.4, Z2, 2.4, 0.5, 2.0, 205 + 90, false);
            }

            // 卫浴（235–295°）
            for (int i = 0; i < 3; i++)
            {
                double a = 245 + i * 20;
                double x, y; P(21.8, a, out x, out y);
                Parts.Shower(z.M(MAT.Glass), x, y, Z2, a + 90);
                double tx, ty; P(16.0, a, out tx, out ty);
                Parts.Toilet(z.M(MAT.White), tx, ty, Z2, a - 90);
                double sx, sy; P(18.8, a, out sx, out sy);
                Geo.Box(z.M(MAT.Metal), sx, sy, Z2 + 0.55, 1.2, 0.55, 0.9, a + 90, 0);
                Geo.Box(z.M(MAT.White), sx, sy, Z2 + 1.0, 1.2, 0.55, 0.05, a + 90, 0);
                Parts.Mirror(z.M(MAT.Metal), sx, sy, Z2, 1.0, 0.8, a + 90);
            }
            z.Commit();
        }

        static void CrewRoom(Zone z, double a0, double a1, double ac)
        {
            double x, y;
            for (int i = 0; i < 2; i++)
            {
                double a = a0 + (a1 - a0) * (i == 0 ? 0.3 : 0.7);
                P(18.6, a, out x, out y);
                Parts.SleepPod(z.M(MAT.ShellWarm), x, y, Z2, a, i % 2);
            }
            P(23.0, a0 + 4, out x, out y);
            Parts.Locker(z.M(MAT.Metal), x, y, Z2, a0 + 4 - 90, MAT.Metal, 3);
            P(12.5, ac, out x, out y);
            Parts.Table(z.M(MAT.Wood), x, y, Z2, 1.6, 0.8, 0.74, ac + 90);
            Parts.Chair(z.M(MAT.FabricBlue), x, y - 0.9, Z2, ac + 90 + 180);
            Parts.Chair(z.M(MAT.FabricBlue), x, y + 0.9, Z2, ac + 90);
            P(22.8, ac, out x, out y);
            Parts.Screen(z.M(MAT.Screen), x, y, Z2 + 1.2, 1.6, 0.9, ac + 90, false);
            P(10.5, ac + 20, out x, out y);
            Parts.Plant(z.M(MAT.Plant), x, y, Z2, 0.9);
            P(13.0, ac - 22, out x, out y);
            Parts.Shelf(z.M(MAT.Wood), x, y, Z2, 1.8, 0.4, 1.8, ac - 22 + 90, true);
        }

        // ---------------- 三层 ----------------
        static void CoreF3(Document doc)
        {
            Zone z = new Zone(doc, "核心舱-三层 休闲/健身/观景");
            Mesh mgl = z.M(MAT.GlowWarm);
            Mesh mcy = z.M(MAT.GlowCyan);
            // 环形慢跑道与灯带
            Geo.RingZ(z.M(MAT.DarkMetal), 0, 0, Z3, Z3 + 0.02, 19.8, 22.4, 64);
            for (int i = 0; i < 24; i++)
                Geo.Box(mcy, 21.1 * Math.Cos(i * 15 * G.D2R), 21.1 * Math.Sin(i * 15 * G.D2R), Z3 + 0.03, 0.8, 0.10, 0.01, i * 15, 0);
            for (int i = 0; i < 12; i++)
            {
                double a = i * 30 + 15;
                Light(mgl, 14, a, 16.2, 1.2, 0.6);
            }

            // 休闲区（0–120°）
            for (int i = 0; i < 3; i++)
            {
                double a = 20 + i * 35;
                double x, y; P(18.5, a, out x, out y);
                Parts.Sofa(z.M(i == 0 ? MAT.FabricOrange : i == 1 ? MAT.FabricTeal : MAT.FabricBlue),
                    x, y, Z3, 2.6, a - 90, MAT.FabricBlue);
            }
            {
                double x, y; P(15.0, 55, out x, out y);
                Parts.CoffeeTable(z.M(MAT.Wood), x, y, Z3, 2.4, 1.2, 55 + 90);
                Parts.Rug(z.M(MAT.FabricTeal), x, y, Z3, 5.2, 3.6, 55 + 90, MAT.FabricTeal);
                double sx, sy; P(23.6, 55, out sx, out sy);
                Parts.Screen(z.M(MAT.Screen), sx, sy, Z3 + 1.3, 6.0, 3.2, 55 + 90, false);
                double bx, by; P(12.0, 20, out bx, out by);
                Parts.Shelf(z.M(MAT.Wood), bx, by, Z3, 3.2, 0.5, 2.2, 20 + 90, true);
                double gx, gy; P(16.0, 92, out gx, out gy);
                Geo.Box(z.M(MAT.Wood), gx, gy, Z3 + 0.75, 2.0, 1.1, 0.12, 92 + 90, 0);
                Geo.Box(z.M(MAT.Wood), gx, gy, Z3 + 0.38, 0.2, 0.2, 0.8, 92 + 90, 0);
                for (int i = 0; i < 4; i++)
                {
                    XYZ p = Parts.L(gx, gy, 92 + 90, (i < 2 ? -0.75 : 0.75), (i % 2 == 0 ? -0.7 : 0.7));
                    Parts.Chair(z.M(MAT.FabricOrange), p.X, p.Y, Z3, 92 + 90 + (i < 2 ? -90 : 90));
                }
            }
            // 吧台
            {
                double x, y; P(21.0, 108, out x, out y);
                Geo.Box(z.M(MAT.Wood), x, y, Z3 + 0.55, 5.0, 0.8, 1.1, 108 + 90, 0);
                Geo.Box(z.M(MAT.DarkMetal), x, y, Z3 + 1.12, 5.2, 0.9, 0.06, 108 + 90, 0);
                for (int i = 0; i < 4; i++)
                {
                    XYZ p = Parts.L(x, y, 108 + 90, -1.8 + i * 1.2, -0.9);
                    Parts.Stool(z.M(MAT.Metal), p.X, p.Y, Z3, 108 + 90);
                }
            }

            // 健身区（120–200°）
            {
                double x, y; P(19.0, 140, out x, out y);
                Parts.Treadmill(z.M(MAT.DarkMetal), x, y, Z3, 140 + 90);
                P(18.0, 158, out x, out y);
                Parts.GymBike(z.M(MAT.Metal), x, y, Z3, 158 + 90);
                P(20.0, 176, out x, out y);
                Parts.WeightRack(z.M(MAT.DarkMetal), x, y, Z3, 176 + 90);
                P(23.6, 158, out x, out y);
                Geo.Box(z.M(MAT.Metal), x, y, Z3 + 1.6, 0.10, 7.0, 2.6, 158 + 90, 0);
                P(14.5, 150, out x, out y);
                Geo.Box(z.M(MAT.FabricBlue), x, y, Z3 + 0.03, 4.0, 2.4, 0.04, 150 + 90, 0);
                P(14.5, 172, out x, out y);
                Geo.Box(z.M(MAT.FabricTeal), x, y, Z3 + 0.03, 3.2, 2.0, 0.04, 172 + 90, 0);
            }

            // 观景区（200–280°）
            for (int i = 0; i < 4; i++)
            {
                double a = 210 + i * 20;
                double x, y; P(21.5, a, out x, out y);
                Geo.Box(z.M(MAT.Wood), x, y, Z3 + 0.42, 2.6, 0.55, 0.10, a + 90, 0);
                Geo.Box(z.M(MAT.Metal), x, y, Z3 + 0.20, 0.10, 0.50, 0.42, a + 90, 0);
            }
            for (int i = 0; i < 2; i++)
            {
                double a = 220 + i * 25;
                double x, y; P(15.0, a, out x, out y);
                Parts.Telescope(z.M(MAT.Metal), x, y, Z3, a);
            }
            for (int i = 0; i < 5; i++)
            {
                double a = 205 + i * 15;
                double x, y; P(23.0, a, out x, out y);
                Geo.Box(z.M(MAT.Wood), x, y, Z3 + 0.35, 0.8, 0.8, 0.65, a + 90, 0);
                Parts.Plant(z.M(MAT.Plant), x, y, Z3 + 0.68, 0.7);
            }

            // 娱乐区（280–360°）
            {
                double x, y; P(16.0, 305, out x, out y);
                Geo.Box(z.M(MAT.Wood), x, y, Z3 + 0.78, 2.2, 1.2, 0.12, 305 + 90, 0);
                Geo.Box(z.M(MAT.DarkMetal), x, y, Z3 + 0.40, 0.3, 0.3, 0.8, 305 + 90, 0);
                for (int i = 0; i < 4; i++)
                {
                    XYZ p = Parts.L(x, y, 305 + 90, (i < 2 ? -0.8 : 0.8), (i % 2 == 0 ? -0.75 : 0.75));
                    Parts.Chair(z.M(MAT.FabricTeal), p.X, p.Y, Z3, 305 + 90 + (i < 2 ? -90 : 90));
                }
                // VR 站立区
                for (int i = 0; i < 2; i++)
                {
                    double a = 328 + i * 12;
                    double vx, vy; P(19.5, a, out vx, out vy);
                    Geo.CylZ(z.M(MAT.DarkMetal), vx, vy, Z3, Z3 + 0.10, 1.0, 16);
                    Geo.Torus(mcy, G.P(vx, vy, Z3 + 0.12), G.P(0, 0, 1), 0.95, 0.03, 20, 5);
                    Geo.Box(z.M(MAT.White), vx, vy, Z3 + 1.65, 0.28, 0.20, 0.16, a, 0);
                    Geo.Box(z.M(MAT.Black), vx, vy, Z3 + 1.65, 0.24, 0.05, 0.10, a, 0);
                    Geo.CylBetween(z.M(MAT.Metal), G.P(vx, vy, Z3 + 1.7), G.P(vx, vy, Z3 + 2.2), 0.02, 5, false);
                }
                // 音乐角
                double kx, ky; P(19.5, 348, out kx, out ky);
                Geo.Box(z.M(MAT.Black), kx, ky, Z3 + 0.75, 1.4, 0.35, 0.10, 348 + 90, 25);
                Geo.Box(z.M(MAT.Black), kx, ky, Z3 + 0.42, 1.2, 0.30, 0.45, 348 + 90, 0);
                for (int i = 0; i < 2; i++)
                {
                    double sx, sy; P(22.5, 342 + i * 12, out sx, out sy);
                    Geo.Box(z.M(MAT.Black), sx, sy, Z3 + 0.7, 0.5, 0.5, 1.3, 342 + i * 12, 0);
                }
                // 艺术墙
                double ax, ay; P(23.8, 315, out ax, out ay);
                Geo.Box(z.M(MAT.Wall), ax, ay, Z3 + 1.8, 5.0, 0.06, 2.4, 315 + 90, 0);
                for (int i = 0; i < 5; i++)
                    Geo.Box(z.M(i % 2 == 0 ? MAT.Orange : MAT.FabricTeal), ax, ay, Z3 + 1.5 + (i % 2) * 0.7,
                        0.8, 0.03, 0.8, 315 + 90, 0);
            }

            // 绿植与吊灯
            for (int i = 0; i < 10; i++)
            {
                double a = i * 36 + 9;
                double x, y; P(23.2, a, out x, out y);
                Parts.Plant(z.M(MAT.Plant), x, y, Z3, 0.8 + (i % 3) * 0.1);
            }
            for (int i = 0; i < 12; i++)
            {
                double a = i * 30 + 15;
                double x, y; P(14, a, out x, out y);
                Geo.CylBetween(z.M(MAT.Metal), G.P(x, y, 17.0), G.P(x, y, 14.2), 0.012, 4, false);
                Geo.Sphere(z.M(MAT.GlowWarm), G.P(x, y, 14.1), 0.16, 8, 5);
            }
            // 休闲区墙面相框（绕开 55° 的屏幕）
            for (int i = 0; i < 3; i++)
            {
                double a = 30 + i * 38;
                double x, y; P(22.62, a, out x, out y);
                Geo.Box(z.M(MAT.Wood), x, y, Z3 + 1.55, 1.8, 0.07, 1.15, a + 90, 0);
                Geo.Box(z.M(i == 0 ? MAT.Photo1 : i == 1 ? MAT.Photo3 : MAT.Photo4),
                    x, y, Z3 + 1.55, 1.55, 0.03, 0.92, a + 90, 0);
            }
            z.Commit();
        }

        // ---------------- 宇航服舱 ----------------
        static void SuitBay(Document doc)
        {
            Zone z = new Zone(doc, "宇航服舱-内部 更衣/检漏/工具");
            double cx = Layout.SuitX, cy = 0, R0 = Layout.SuitR - 0.6;
            Mesh mgl = z.M(MAT.GlowWarm);
            Mesh mcy = z.M(MAT.GlowCyan);
            Geo.CylZ(z.M(MAT.Floor), cx, cy, Z0, Z0 + 0.02, R0, 48);
            // 6 套宇航服
            for (int i = 0; i < 6; i++)
            {
                double a = 30 + i * 60;
                double x = cx + 6.9 * Math.Cos(a * G.D2R), y = 6.9 * Math.Sin(a * G.D2R);
                Parts.SuitDetail(z.M(MAT.Suit), x, y, Z0, a - 90);
                Geo.CylZ(z.M(MAT.Metal), x, y, Z0, Z0 + 0.06, 0.5, 12);
            }
            // 长凳、柜子
            for (int i = 0; i < 3; i++)
            {
                double a = 0 + i * 120;
                double x = cx + 4.8 * Math.Cos(a * G.D2R), y = 4.8 * Math.Sin(a * G.D2R);
                Geo.Box(z.M(MAT.Wood), x, y, Z0 + 0.45, 2.4, 0.45, 0.10, a + 90, 0);
                for (int k = 0; k < 2; k++)
                    Geo.Box(z.M(MAT.Metal), x + (k == 0 ? -1.0 : 1.0) * Math.Cos(a * G.D2R), y + (k == 0 ? -1.0 : 1.0) * Math.Sin(a * G.D2R), Z0 + 0.22, 0.08, 0.40, 0.45, a + 90, 0);
            }
            for (int i = 0; i < 2; i++)
            {
                double a = i == 0 ? 60 : 240;
                double lx = cx + 6.3 * Math.Cos(a * G.D2R), ly = cy + 6.3 * Math.Sin(a * G.D2R);
                Parts.Locker(z.M(MAT.Metal), lx, ly, Z0, a + 90, MAT.Metal, 3);
            }
            // 工具墙、头盔架、靴架
            Parts.ToolWall(z.M(MAT.DarkMetal), cx - 6.9, cy, Z0, -90);
            {
                double a = 300, yw = a + 90;
                double hx = cx + 6.3 * Math.Cos(a * G.D2R), hy = cy + 6.3 * Math.Sin(a * G.D2R);
                Geo.Box(z.M(MAT.Metal), hx, hy, Z0 + 1.4, 3.2, 0.35, 0.15, yw, 0);
                for (int i = 0; i < 3; i++)
                {
                    XYZ hp = G.Add(G.P(hx, hy, 0), G.RotZ(G.P(-1.0 + i * 1.0, 0, 0), yw));
                    Geo.Sphere(z.M(MAT.Suit), G.P(hp.X, hp.Y, Z0 + 1.65), 0.20, 12, 8);
                    Geo.Box(z.M(MAT.Visor), hp.X, hp.Y - 0.17, Z0 + 1.65, 0.24, 0.04, 0.15, yw, 0);
                }
            }
            {
                double a = 120, yw = a + 90;
                double bx = cx + 6.2 * Math.Cos(a * G.D2R), by = cy + 6.2 * Math.Sin(a * G.D2R);
                Geo.Box(z.M(MAT.Metal), bx, by, Z0 + 0.55, 2.6, 0.6, 0.10, yw, 0);
                for (int i = 0; i < 4; i++)
                {
                    XYZ bp = G.Add(G.P(bx, by, 0), G.RotZ(G.P(-0.9 + i * 0.55, 0, 0), yw));
                    Geo.Box(z.M(MAT.DarkMetal), bp.X, bp.Y, Z0 + 0.68, 0.24, 0.34, 0.16, yw, 0);
                }
            }
            // 检漏台与 O2 站
            Geo.Box(z.M(MAT.Metal), cx + 2.8, cy + 4.6, Z0 + 0.45, 3.0, 1.1, 0.10, 0, 0);
            for (int i = 0; i < 4; i++)
                Geo.Box(z.M(MAT.Metal), cx + 1.5 + i * 0.8, cy + 4.6, Z0 + 0.22, 0.08, 1.0, 0.45, 0, 0);
            for (int i = 0; i < 2; i++)
            {
                Geo.CylZ(z.M(MAT.Metal), cx + 5.1, cy + 4.8 + i * 0.8, Z0, Z0 + 1.8, 0.26, 12);
                Geo.CylZ(z.M(MAT.Orange), cx + 5.1, cy + 4.8 + i * 0.8, Z0 + 1.8, Z0 + 2.0, 0.18, 10);
            }
            // 洗消气淋
            Geo.CylZ(z.M(MAT.Glass), cx - 3.8, cy + 4.8, Z0, Z0 + 2.6, 1.2, 16);
            Geo.CylZ(z.M(MAT.Metal), cx - 3.8, cy + 4.8, Z0 + 2.6, Z0 + 2.8, 1.4, 16);
            for (int i = 0; i < 6; i++)
            {
                double a = i * 60;
                Geo.CylBetween(z.M(MAT.Metal), G.P(cx - 3.8 + 1.2 * Math.Cos(a * G.D2R), cy + 4.8 + 1.2 * Math.Sin(a * G.D2R), Z0 + 0.1),
                    G.P(cx - 3.8 + 1.2 * Math.Cos(a * G.D2R), cy + 4.8 + 1.2 * Math.Sin(a * G.D2R), Z0 + 2.5), 0.04, 5, false);
            }
            // 任务板与灯
            Parts.Screen(z.M(MAT.Screen), cx + 6.7, cy, Z0 + 1.2, 3.6, 1.6, 270, false);
            for (int i = 0; i < 6; i++)
            {
                double a = i * 60 + 30;
                Geo.Box(mgl, cx + 6.2 * Math.Cos(a * G.D2R), cy + 6.2 * Math.Sin(a * G.D2R), Z0 + 4.5, 1.2, 0.35, 0.06, a + 90, 0);
            }
            Geo.Box(mcy, cx, cy, Z0 + 0.01, 4.0, 4.0, 0.02, 45, 0);
            for (int i = 0; i < 4; i++)
                Parts.Crate(z.M(MAT.Orange), cx - 4.8 + (i % 2) * 0.9, cy + 4.6 + (i / 2) * 0.9, Z0, 12 * i, 0.7);
            z.Commit();
        }

        // ---------------- 四座居住穹顶内部 ----------------
        static void Habitats(Document doc)
        {
            for (int k = 0; k < 4; k++)
            {
                double ang = 45 + k * 90;
                double cx = Layout.DomeDist * Math.Cos(ang * G.D2R);
                double cy = Layout.DomeDist * Math.Sin(ang * G.D2R);
                Zone z = new Zone(doc, "居住穹顶-" + (char)('A' + k) + " 内部");
                Mesh mfl = z.M(MAT.Floor);
                Geo.CylZ(mfl, cx, cy, Z0, Z0 + 0.02, Layout.DomeR - 0.9, 36);
                // 圆桌与四椅
                Parts.Table(z.M(MAT.Wood), cx + 1.2, cy, Z0, 1.8, 1.0, 0.75, 0);
                for (int i = 0; i < 4; i++)
                {
                    double a = i * 90 + 45;
                    Parts.Chair(z.M(MAT.FabricBlue), cx + 1.2 + 1.4 * Math.Cos(a * G.D2R), cy + 1.0 * Math.Sin(a * G.D2R), Z0, a + 90);
                }
                // 三张床
                for (int i = 0; i < 3; i++)
                {
                    double a = 30 + i * 120;
                    double bx = cx + 9.6 * Math.Cos(a * G.D2R), by = cy + 9.6 * Math.Sin(a * G.D2R);
                    Parts.Bed(z.M(MAT.FabricTeal), bx, by, Z0, a + 90, MAT.FabricTeal);
                    double lx = cx + 11.8 * Math.Cos(a * G.D2R), ly = cy + 11.8 * Math.Sin(a * G.D2R);
                    Parts.Locker(z.M(MAT.Metal), lx, ly, Z0, a - 90, MAT.Metal, 2);
                }
                // 小厨房、卫浴、屏幕、植物
                double kx = cx - 4.0, ky = cy - 6.0;
                Geo.Box(z.M(MAT.Metal), kx, ky, Z0 + 0.45, 3.0, 0.7, 0.9, 0, 0);
                Geo.Box(z.M(MAT.Metal), kx, ky, Z0 + 0.92, 3.0, 0.7, 0.06, 0, 0);
                Geo.CylZ(z.M(MAT.DarkMetal), kx - 0.8, ky, Z0 + 0.92, Z0 + 0.95, 0.20, 10);
                Geo.Box(z.M(MAT.DarkMetal), kx + 1.0, ky, Z0 + 0.92, 0.6, 0.4, 0.03, 0, 0);
                Parts.Screen(z.M(MAT.Screen), cx + 3.0, cy + 8.2, Z0 + 1.2, 1.8, 1.0, 180, false);
                for (int i = 0; i < 4; i++)
                {
                    double a = 20 + i * 90;
                    Parts.Plant(z.M(MAT.Plant), cx + 7.0 * Math.Cos(a * G.D2R), cy + 7.0 * Math.Sin(a * G.D2R), Z0, 0.85);
                }
                // 卫浴小间
                Geo.Box(z.M(MAT.Wall), cx - 2.0, cy + 8.0, Z0 + 1.3, 4.0, 0.12, 2.6, 0, 0);
                Geo.Box(z.M(MAT.Wall), cx - 4.0, cy + 6.0, Z0 + 1.3, 0.12, 4.0, 2.6, 0, 0);
                Parts.Toilet(z.M(MAT.White), cx - 3.3, cy + 7.2, Z0, 0);
                Parts.Shower(z.M(MAT.Glass), cx - 0.8, cy + 6.0, Z0, 0);
                z.Commit();
            }
        }

        // ---------------- 温室内部 ----------------
        static void Greenhouse(Document doc)
        {
            Zone z = new Zone(doc, "温室-种植与灌溉");
            double cx = 0, cy = Layout.GreenY;
            Geo.CylZ(z.M(MAT.Floor), cx, cy, Z0, Z0 + 0.02, Layout.GreenR - 1.2, 48);
            Geo.RingZ(z.M(MAT.Floor), cx, cy, Z0, Z0 + 0.03, 5.5, 7.5, 48);
            // 8 组种植槽
            for (int i = 0; i < 8; i++)
            {
                double a = i * 45;
                double bx = cx + 12.8 * Math.Cos(a * G.D2R), by = cy + 12.8 * Math.Sin(a * G.D2R);
                Geo.Box(z.M(MAT.Metal), bx, by, Z0 + 0.45, 5.6, 1.8, 0.9, a + 90, 0);
                Geo.Box(z.M(MAT.PlantDark), bx, by, Z0 + 0.88, 5.2, 1.5, 0.06, a + 90, 0);
                for (int k = 0; k < 6; k++)
                {
                    XYZ p = Parts.L(bx, by, a + 90, -2.2 + k * 0.88, 0);
                    Geo.Sphere(z.M(k % 2 == 0 ? MAT.Plant : MAT.PlantDark), G.P(p.X, p.Y, Z0 + 1.0), 0.28 + (k % 3) * 0.05, 8, 5);
                    Geo.CylBetween(z.M(MAT.PlantDark), G.P(p.X, p.Y, Z0 + 0.9), G.P(p.X, p.Y, Z0 + 1.0), 0.02, 4, false);
                }
                // 补光灯
                Geo.Box(z.M(MAT.GlowWarm), bx, by, Z0 + 3.6, 5.2, 0.25, 0.06, a + 90, 0);
                Geo.CylBetween(z.M(MAT.Metal), G.P(bx, by, Z0 + 3.6), G.P(bx, by, Z0 + 4.1), 0.02, 4, false);
            }
            // 中央树池
            Geo.CylZ(z.M(MAT.Metal), cx, cy, Z0, Z0 + 0.6, 2.6, 24);
            Geo.CylZ(z.M(MAT.PlantDark), cx, cy, Z0 + 0.55, Z0 + 0.62, 2.4, 24);
            Tree(z, cx, cy, Z0 + 0.62, 3.4);
            // 环形步道、灌溉主管
            Geo.RingZ(z.M(MAT.Pad), cx, cy, Z0 + 0.02, Z0 + 0.05, 8.2, 10.0, 48);
            Geo.Torus(z.M(MAT.Metal), G.P(cx, cy, Z0 + 2.8), G.P(0, 0, 1), 10.5, 0.10, 48, 6);
            for (int i = 0; i < 8; i++)
            {
                double a = i * 45;
                Geo.CylBetween(z.M(MAT.Metal), G.P(cx + 10.5 * Math.Cos(a * G.D2R), cy + 10.5 * Math.Sin(a * G.D2R), Z0 + 2.8),
                    G.P(cx + 12.8 * Math.Cos(a * G.D2R), cy + 12.8 * Math.Sin(a * G.D2R), Z0 + 3.55), 0.05, 6, false);
                Geo.CylBetween(z.M(MAT.Metal), G.P(cx + 12.8 * Math.Cos(a * G.D2R), cy + 12.8 * Math.Sin(a * G.D2R), Z0 + 3.55),
                    G.P(cx + 12.8 * Math.Cos(a * G.D2R), cy + 12.8 * Math.Sin(a * G.D2R), Z0 + 0.9), 0.04, 6, false);
            }
            // 工作台、水箱、控制屏、采收箱
            Geo.Box(z.M(MAT.Metal), cx + 14.0, cy - 3.0, Z0 + 0.45, 3.2, 0.9, 0.9, 90, 0);
            Geo.Box(z.M(MAT.Wood), cx + 14.0, cy - 3.0, Z0 + 0.93, 3.2, 0.9, 0.06, 90, 0);
            Geo.CylZ(z.M(MAT.Metal), cx - 13.5, cy + 5.0, Z0, Z0 + 2.4, 1.2, 18);
            Geo.CylZ(z.M(MAT.Ice), cx - 13.5, cy + 5.0, Z0 + 2.4, Z0 + 2.45, 1.1, 18);
            Parts.Screen(z.M(MAT.Screen), cx + 13.8, cy + 5.0, Z0 + 1.4, 2.2, 1.2, 90, false);
            for (int i = 0; i < 6; i++)
                Parts.Crate(z.M(MAT.Orange), cx + 6.0 + (i % 3) * 1.2, cy - 9.0 + (i / 3) * 1.4, Z0, 0, 0.7);
            // 树
            for (int i = 0; i < 6; i++)
            {
                double a = 30 + i * 60;
                Tree(z, cx + 15.2 * Math.Cos(a * G.D2R), cy + 15.2 * Math.Sin(a * G.D2R), Z0 + 0.02, 2.2);
            }
            // 长凳
            for (int i = 0; i < 3; i++)
            {
                double a = 20 + i * 120;
                double bx, by; P(8.9, a, out bx, out by);
                Geo.Box(z.M(MAT.Wood), bx, by, Z0 + 0.42, 2.2, 0.5, 0.08, a + 90, 0);
                Geo.Box(z.M(MAT.Metal), bx, by, Z0 + 0.20, 0.10, 0.45, 0.42, a + 90, 0);
            }
            // 立体水培架（4 组，补足温室中部的种植密度）
            for (int i = 0; i < 4; i++)
            {
                double a = 45 + i * 90;
                double rx = cx + 6.0 * Math.Cos(a * G.D2R), ry = cy + 6.0 * Math.Sin(a * G.D2R);
                for (int k = 0; k < 3; k++)
                {
                    double zz = Z0 + 0.5 + k * 0.68;
                    Geo.Box(z.M(MAT.Metal), rx, ry, zz, 2.6, 0.75, 0.06, a + 90, 0);
                    Geo.Box(z.M(MAT.PlantDark), rx, ry, zz + 0.08, 2.3, 0.60, 0.08, a + 90, 0);
                    for (int j = 0; j < 5; j++)
                    {
                        XYZ p = Parts.L(rx, ry, a + 90, -0.9 + j * 0.45, 0);
                        Geo.Sphere(z.M(j % 2 == 0 ? MAT.Plant : MAT.PlantDark), G.P(p.X, p.Y, zz + 0.28), 0.16, 7, 4);
                    }
                }
                for (int k = 0; k < 2; k++)
                {
                    XYZ p = Parts.L(rx, ry, a + 90, k == 0 ? -1.2 : 1.2, 0);
                    Geo.CylBetween(z.M(MAT.Metal), G.P(p.X, p.Y, Z0), G.P(p.X, p.Y, Z0 + 2.15), 0.04, 5, false);
                }
                Geo.Box(z.M(MAT.GlowWarm), rx, ry, Z0 + 2.35, 2.4, 0.12, 0.04, a + 90, 0);
            }
            z.Commit();
        }

        static void Tree(Zone z, double x, double y, double z0, double h)
        {
            Geo.CylZ(z.M(MAT.Wood), x, y, z0, z0 + h, 0.18, 8);
            for (int i = 0; i < 4; i++)
            {
                double a = i * 90 + 20;
                Geo.Sphere(z.M(i % 2 == 0 ? MAT.Plant : MAT.PlantDark),
                    G.P(x + 0.7 * Math.Cos(a * G.D2R), y + 0.7 * Math.Sin(a * G.D2R), z0 + h * 0.75 + (i % 2) * 0.4), 0.9, 10, 6);
            }
            Geo.Sphere(z.M(MAT.Plant), G.P(x, y, z0 + h + 0.5), 1.0, 12, 7);
        }

        // ---------------- 机库内部补充 ----------------
        static void HangarExtra(Document doc)
        {
            Zone z = new Zone(doc, "机库-维修与起重");
            double y0 = Layout.HangarY0, y1 = Layout.HangarY1;
            // 工作台与工具墙
            for (int i = 0; i < 2; i++)
            {
                double x = (i == 0 ? -1 : 1) * 9.5;
                Geo.Box(z.M(MAT.Metal), x, y1 - 8, 0.9, 3.6, 0.9, 1.0, 0, 0);
                Geo.Box(z.M(MAT.Wood), x, y1 - 8, 1.42, 3.6, 0.9, 0.06, 0, 0);
                Parts.ToolWall(z.M(MAT.DarkMetal), x + (i == 0 ? 1.8 : -1.8), y1 - 9.5, 0.3, 90);
            }
            // 顶部行车
            Geo.Box(z.M(MAT.Metal), 0, y1 - 12, 9.0, 20, 0.4, 0.4, 0, 0);
            Geo.Box(z.M(MAT.Orange), 0, y1 - 12, 8.7, 1.4, 1.4, 0.5, 0, 0);
            Geo.CylBetween(z.M(MAT.Metal), G.P(0, y1 - 12, 8.6), G.P(0, y1 - 12, 5.2), 0.03, 5, false);
            Geo.Box(z.M(MAT.Metal), 0, y1 - 12, 5.0, 1.1, 1.1, 0.4, 0, 0);
            // 灯
            for (int i = 0; i < 6; i++)
            {
                double y = y0 + 8 + i * 7;
                Geo.Box(z.M(MAT.GlowWarm), 0, y, 10.6, 3.0, 0.35, 0.06, 0, 0);
                Geo.CylBetween(z.M(MAT.Metal), G.P(0, y, 10.6), G.P(0, y, 11.4), 0.02, 4, false);
            }
            // 燃料/冷却液罐与货架
            for (int i = 0; i < 3; i++)
                Geo.CylZ(z.M(MAT.Metal), -10.5, y1 - 16 - i * 2.6, 0.24, 2.4, 1.0, 14);
            for (int i = 0; i < 2; i++)
                Parts.Shelf(z.M(MAT.Metal), 8.5, y0 + 12 + i * 3.0, 0.24, 3.2, 0.6, 2.2, 90, i == 0);
            z.Commit();
        }
    }
}
