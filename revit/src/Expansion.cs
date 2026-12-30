using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace LunarBIM
{
    // 扩建：核心舱电梯、北侧三层综合楼（两部电梯）、火箭/卫星区
    public static class Expansion
    {
        public static void Build(Document doc)
        {
            CoreElevator(doc);
            Tower(doc);
            RocketField(doc);
            Log.W("expansion done");
        }

        static void Box(Zone z, ElementId mat, double cx, double cy, double z0,
            double dx, double dy, double dz, double yaw = 0, double pitch = 0)
        {
            Geo.Box(z.M(mat), cx, cy, z0 + dz / 2.0, dx, dy, dz, yaw, pitch);
        }

        static void Cyl(Zone z, ElementId mat, double cx, double cy, double z0, double z1, double r, int n)
        {
            Geo.CylZ(z.M(mat), cx, cy, z0, z1, r, n);
        }

        // ---------------- 电梯：2.5 m 玻璃井道 + 轿厢 + 每层门 ----------------
        static void Elevator(Zone z, double cx, double cy, double z0, double z1, double[] stops, bool doorSouth)
        {
            Mesh gm = z.M(MAT.Glass), mm = z.M(MAT.Metal), dm = z.M(MAT.DarkMetal), lm = z.M(MAT.GlowWarm);
            double h = z1 - z0, r = 1.25;
            // 四角钢柱
            foreach (double sx in new double[] { -1, 1 })
                foreach (double sy in new double[] { -1, 1 })
                    Geo.Box(mm, cx + sx * r, cy + sy * r, z0 + h / 2, 0.12, 0.12, h, 0, 0);
            // 四片玻璃
            Geo.Box(gm, cx, cy - r, z0 + h / 2, 2.5, 0.06, h, 0, 0);
            Geo.Box(gm, cx, cy + r, z0 + h / 2, 2.5, 0.06, h, 0, 0);
            Geo.Box(gm, cx - r, cy, z0 + h / 2, 0.06, 2.5, h, 0, 0);
            Geo.Box(gm, cx + r, cy, z0 + h / 2, 0.06, 2.5, h, 0, 0);
            // 每层门套 + 两扇门
            double dy = doorSouth ? -r : r;
            foreach (double s in stops)
            {
                Geo.Box(mm, cx, cy + dy, s + 1.1, 2.0, 0.16, 2.2, 0, 0);         // 门套
                Geo.Box(dm, cx - 0.52, cy + dy - (doorSouth ? 0.09 : -0.09), s + 1.05, 1.0, 0.06, 2.05, 0, 0);
                Geo.Box(dm, cx + 0.52, cy + dy - (doorSouth ? 0.09 : -0.09), s + 1.05, 1.0, 0.06, 2.05, 0, 0);
                Geo.Box(lm, cx + (doorSouth ? 1.55 : -1.55), cy + dy, s + 1.25, 0.22, 0.10, 0.42, 0, 0);
            }
            // 轿厢（停在上层）
            double car = stops[stops.Length - 1] + 0.25;
            Geo.Box(mm, cx, cy, car + 1.15, 2.0, 2.0, 2.3, 0, 0);
            Geo.Box(dm, cx, cy - 0.95, car + 1.15, 1.7, 0.04, 2.1, 0, 0);
            Geo.Box(lm, cx, cy + 0.86, car + 1.9, 1.6, 0.10, 0.10, 0, 0);
            // 缆绳 + 机房
            foreach (double sx in new double[] { -0.8, 0.8 })
                Geo.CylBetween(mm, G.P(cx + sx, cy, car + 2.3), G.P(cx + sx, cy, z1 + 0.6), 0.025, 5, false);
            Geo.Box(mm, cx, cy, z1 + 0.55, 2.4, 2.4, 0.6, 0, 0);
            Geo.Box(dm, cx, cy, z1 + 0.20, 2.2, 2.2, 0.10, 0, 0);
        }

        static void CoreElevator(Document doc)
        {
            Zone z = new Zone(doc, "核心舱-电梯");
            Elevator(z, -6, -6, 0.28, 15.2, new double[] { 0.28, 5.28, 11.28 }, true);
            // 电梯厅地面标识
            Box(z, MAT.GlowCyan, -6, -4.35, 0.30, 2.0, 0.35, 0.02);
            z.Commit();
        }

        // ---------------- 北侧三层综合楼 ----------------
        static void Tower(Document doc)
        {
            Zone shell = new Zone(doc, "扩建-综合楼-壳体与楼板");
            Zone inner = new Zone(doc, "扩建-综合楼-三层内部");
            Zone elev = new Zone(doc, "扩建-综合楼-电梯");
            Mesh sc = shell.M(MAT.Concrete), sm = shell.M(MAT.ShellWarm), sg = shell.M(MAT.Glass);
            Mesh so = shell.M(MAT.Orange), sme = shell.M(MAT.Metal), sd = shell.M(MAT.DarkMetal);

            double cx = 0, cy = 150, W = 54, D = 24, x0 = -27, x1 = 27, y0 = 138, y1 = 162;
            // 基础
            Geo.Box(sc, cx, cy, -0.25, 56, 26, 0.50, 0, 0);
            // 12 根钢柱
            foreach (double x in new double[] { -24, -16, -8, 8, 16, 24 })
                foreach (double y in new double[] { -10, 10 })
                    Geo.Box(sme, x, y + cy, 6.0, 0.45, 0.45, 12.0, 0, 0);
            // 三层楼板 + 屋面（中庭留洞）
            double[] fs = { 0.0, 4.0, 8.0, 12.0 };
            foreach (double f in fs)
            {
                double zz = f - 0.25;
                Geo.Box(sc, -17, cy, zz + 0.125, 20, 24, 0.25, 0, 0);
                Geo.Box(sc, 17, cy, zz + 0.125, 20, 24, 0.25, 0, 0);
                Geo.Box(sc, 0, cy - 8.5, zz + 0.125, 14, 11, 0.25, 0, 0);
                Geo.Box(sc, 0, cy + 8.5, zz + 0.125, 14, 11, 0.25, 0, 0);
            }
            // 中庭玻璃顶
            Geo.Box(sg, 0, cy, 12.12, 14, 10, 0.08, 0, 0);
            foreach (double x in new double[] { -7, -3.5, 0, 3.5, 7 })
                Geo.Box(sme, x, cy, 12.16, 0.10, 10, 0.16, 0, 0);

            // 南、北玻璃幕墙：18 跨 × 3 层
            for (int i = 0; i < 18; i++)
            {
                double x = -25.5 + i * 3.0;
                foreach (double y in new double[] { -12.05, 12.05 })
                {
                    Geo.Box(sg, x, cy + y, 2.0, 2.72, 0.06, 3.55, 0, 0);
                    Geo.Box(sg, x, cy + y, 6.0, 2.72, 0.06, 3.55, 0, 0);
                    Geo.Box(sg, x, cy + y, 10.0, 2.72, 0.06, 3.55, 0, 0);
                }
            }
            // 竖挺 + 楼层橙色腰线
            for (int i = 0; i <= 18; i++)
            {
                double x = -27 + i * 3.0;
                foreach (double y in new double[] { -12.1, 12.1 })
                    Geo.Box(sme, x, cy + y, 6.0, 0.12, 0.16, 12.0, 0, 0);
            }
            foreach (double f in new double[] { 0.1, 4.0, 8.0, 12.0 })
            {
                Geo.Box(so, cx, cy - 12.2, f, 54, 0.22, 0.22, 0, 0);
                Geo.Box(so, cx, cy + 12.2, f, 54, 0.22, 0.22, 0, 0);
                Geo.Box(so, -27.2, cy, f, 0.22, 24, 0.22, 0, 0);
                Geo.Box(so, 27.2, cy, f, 0.22, 24, 0.22, 0, 0);
            }
            // 东西山墙 + 窗
            foreach (double x in new double[] { -27, 27 })
            {
                Geo.Box(sm, x, cy, 6.0, 0.4, 24, 12.0, 0, 0);
                for (int f = 0; f < 3; f++)
                    for (int k = 0; k < 4; k++)
                        Geo.Box(sg, x + (x > 0 ? 0.22 : -0.22), cy - 8 + k * 5.3, 2.0 + f * 4.0, 0.06, 3.6, 2.2, 0, 0);
            }
            // 屋面栏杆、女儿墙
            Geo.Box(sm, 0, cy - 12, 12.55, 54, 0.25, 0.9, 0, 0);
            Geo.Box(sm, 0, cy + 12, 12.55, 54, 0.25, 0.9, 0, 0);
            Geo.Box(sm, -27, cy, 12.55, 0.25, 24, 0.9, 0, 0);
            Geo.Box(sm, 27, cy, 12.55, 0.25, 24, 0.9, 0, 0);

            // 屋顶光伏 + 天线 + 屋顶花园
            for (int i = 0; i < 6; i++)
                Vehicles.SolarPanel(shell.M(MAT.Solar), -20 + i * 8, cy + 6, 12.2, 0, 6.0, 3.2);
            for (int i = 0; i < 4; i++)
                Box(shell, MAT.Plant, -18 + i * 12, cy - 8, 12.4, 3.2, 1.2, 0.7);
            Cyl(shell, MAT.Metal, 20, cy - 6, 12.2, 18.2, 0.10, 8);
            Geo.CylBetween(shell.M(MAT.White), G.P(20, cy - 6, 18.2), G.P(20, cy - 6, 19.4), 0.55, 8, true);

            // 与温室连接的连廊
            Geo.CylBetween(sm, G.P(0, 122, 2.5), G.P(0, 138, 2.5), 2.5, 18, false);
            for (int i = 0; i < 6; i++)
                Geo.Torus(sme, G.P(0, 124 + i * 2.6, 2.5), XYZ.BasisY, 2.55, 0.09, 18, 6);
            Geo.Box(sc, 0, 130, 0.15, 5.0, 16, 0.25, 0, 0);
            for (int i = 0; i < 5; i++)
                Box(shell, MAT.GlowWarm, 0, 124 + i * 3.2, 4.2, 1.2, 0.2, 0.08);

            // 内部：三层 12 间宿舍 + 公共空间
            for (int f = 0; f < 3; f++)
            {
                double zf = f * 4.0;
                // 房间隔墙
                foreach (double x in new double[] { -16, 16 })
                    Geo.Box(inner.M(MAT.Wall), x, cy, zf + 1.75, 0.16, 20, 3.5, 0, 0);
                Geo.Box(inner.M(MAT.Wall), -16, cy, zf + 1.75, 16, 0.16, 3.5, 0, 0);
                Geo.Box(inner.M(MAT.Wall), 16, cy, zf + 1.75, 16, 0.16, 3.5, 0, 0);
                // 4 间房
                for (int s = 0; s < 4; s++)
                {
                    double rx = (s % 2 == 0) ? -20 : 20;
                    double ry = (s / 2 == 0) ? -6 : 6;
                    Parts.Bed(inner.M(MAT.ShellWarm), rx - 3.0, cy + ry, zf + 0.02, 0, MAT.FabricTeal);
                    Parts.Table(inner.M(MAT.Wood), rx + 2.0, cy + ry, zf + 0.02, 1.8, 0.8, 0.75, 0);
                    Parts.Chair(inner.M(MAT.FabricBlue), rx + 2.0, cy + ry - 0.8, zf + 0.02, 0, MAT.FabricBlue);
                    double side = rx < 0 ? -1 : 1;
                    Parts.Locker(inner.M(MAT.Metal), rx + side * 5.2, cy + ry, zf + 0.02, 0, MAT.Metal, 2);
                    Parts.Plant(inner.M(MAT.Plant), rx + side * 5.0, cy + ry + 3.0, zf + 0.02, 0.7);
                    Box(inner, MAT.GlowWarm, rx, cy + ry, zf + 3.25, 2.2, 0.25, 0.08);
                }
                // 中庭树 + 桥 + 灯
                if (f == 0)
                {
                    Parts.Plant(inner.M(MAT.Plant), -6.0, cy - 4.2, zf + 0.02, 0.8);
                }
                else
                {
                    Parts.Plant(inner.M(MAT.Plant), 0, cy, zf + 0.05, 0.9);
                }
                if (f > 0)
                {
                    Geo.Box(inner.M(MAT.Metal), 0, cy, zf - 0.05, 14, 2.4, 0.18, 0, 0);
                    Parts.Handrail(inner.M(MAT.Metal), G.P(-7, cy - 1.2, zf + 0.9), G.P(7, cy - 1.2, zf + 0.9), 1.0);
                    Parts.Handrail(inner.M(MAT.Metal), G.P(-7, cy + 1.2, zf + 0.9), G.P(7, cy + 1.2, zf + 0.9), 1.0);
                }
            }
            // 底层餐厅 + 实验区（覆盖部分房间）
            for (int i = 0; i < 2; i++)
            {
                double tx = (i == 0 ? -2.0 : 2.0);
                Parts.Table(inner.M(MAT.Wood), tx, cy + 2.5, 0.02, 2.6, 1.0, 0.75, 0);
                Parts.Chair(inner.M(MAT.FabricOrange), tx, cy + 1.4, 0.02, 0, MAT.FabricOrange);
                Parts.Chair(inner.M(MAT.FabricOrange), tx, cy + 3.6, 0.02, 180, MAT.FabricOrange);
            }
            for (int i = 0; i < 2; i++)
            {
                Parts.ServerRack(inner.M(MAT.DarkMetal), 20, cy - 8 + i * 2.2, 0.02, 0);
                Parts.Screen(inner.M(MAT.Screen), 23.5, cy - 6 + i * 4, 0.02, 2.0, 1.2, 270, true);
            }

            // 两部电梯（中庭内，南向开门）
            Elevator(elev, -4.5, cy, 0.0, 12.0, new double[] { 0.0, 4.0, 8.0 }, true);
            Elevator(elev, 4.5, cy, 0.0, 12.0, new double[] { 0.0, 4.0, 8.0 }, true);
            // 电梯厅地面
            Geo.Box(elev.M(MAT.GlowCyan), 0, cy - 4.2, 0.10, 10.0, 1.2, 0.02, 0, 0);

            shell.Commit();
            inner.Commit();
            elev.Commit();
        }

        // ---------------- 火箭 / 卫星 ----------------
        static void Pad(Zone z, double cx, double cy, double r)
        {
            Mesh dm = z.M(MAT.Pad), wm = z.M(MAT.White), om = z.M(MAT.Orange), lm = z.M(MAT.GlowWarm);
            Geo.CylZ(dm, cx, cy, -0.05, 0.15, r, 40);
            Geo.RingZ(wm, cx, cy, 0.15, 0.18, r - 0.6, r - 0.4, 40);
            for (int i = 0; i < 12; i++)
            {
                double a = i * 30;
                double x = cx + (r - 1.2) * Math.Cos(a * G.D2R), y = cy + (r - 1.2) * Math.Sin(a * G.D2R);
                Geo.Box(om, x, y, 0.19, 1.0, 0.22, 0.04, a, 0);
                Geo.CylZ(lm, cx + (r + 0.5) * Math.Cos(a * G.D2R), cy + (r + 0.5) * Math.Sin(a * G.D2R), 0.1, 0.9, 0.10, 6);
            }
            // 防爆堤
            for (int i = 0; i < 8; i++)
            {
                double a = 22.5 + i * 45;
                Geo.Box(z.M(MAT.RegolithDark), cx + (r + 5) * Math.Cos(a * G.D2R), cy + (r + 5) * Math.Sin(a * G.D2R),
                    0.8, 5.5, 2.2, 1.6, a, 0);
            }
        }

        static void Gantry(Zone z, double cx, double cy, double h)
        {
            Mesh mm = z.M(MAT.Yellow), dm = z.M(MAT.DarkMetal);
            foreach (double sx in new double[] { -3, 3 })
                foreach (double sy in new double[] { -3, 3 })
                    Geo.CylBetween(mm, G.P(cx + sx, cy + sy, 0), G.P(cx + sx, cy + sy, h), 0.10, 6, false);
            for (int i = 1; i <= 5; i++)
            {
                double zz = i * h / 6.0;
                Geo.Box(mm, cx, cy - 3, zz, 6.2, 0.10, 0.10, 0, 0);
                Geo.Box(mm, cx, cy + 3, zz, 6.2, 0.10, 0.10, 0, 0);
                Geo.Box(mm, cx - 3, cy, zz, 0.10, 6.2, 0.10, 0, 0);
                Geo.Box(mm, cx + 3, cy, zz, 0.10, 6.2, 0.10, 0, 0);
            }
            Geo.Box(mm, cx, cy, h + 0.3, 8.5, 0.25, 0.25, 0, 0);
            Geo.Box(dm, cx - 4.2, cy, h + 0.3, 0.8, 1.2, 1.0, 0, 0);
            Geo.CylBetween(dm, G.P(cx + 3, cy, h + 0.1), G.P(cx + 3, cy, h - 5.0), 0.04, 5, false);
            Geo.Box(dm, cx + 3, cy, h - 5.2, 0.5, 0.5, 0.4, 0, 0);
        }

        static void Rocket(Zone z, double cx, double cy, double h, double r)
        {
            Mesh wm = z.M(MAT.White), sm = z.M(MAT.ShellWarm), om = z.M(MAT.Orange), dm = z.M(MAT.DarkMetal), gm = z.M(MAT.Gold);
            // 芯级
            Geo.CylZ(wm, cx, cy, 1.2, h - 3.0, r, 24);
            Geo.CylZ(om, cx, cy, h - 4.2, h - 3.7, r + 0.04, 24);
            Geo.CylZ(om, cx, cy, h - 8.0, h - 7.5, r + 0.04, 24);
            // 整流罩/鼻锥
            Geo.CylZ(wm, cx, cy, h - 3.0, h - 1.5, r * 0.72, 20);
            Geo.CylZ(wm, cx, cy, h - 1.5, h - 0.4, r * 0.42, 18);
            Geo.CylZ(wm, cx, cy, h - 0.4, h, r * 0.16, 12);
            // 4 个助推器
            foreach (double sx in new double[] { -1, 1 })
                foreach (double sy in new double[] { -1, 1 })
                {
                    double bx = cx + sx * (r + 0.55), by = cy + sy * (r + 0.55);
                    Geo.CylZ(wm, bx, by, 1.2, h - 7.5, 0.55, 16);
                    Geo.CylZ(om, bx, by, h - 8.0, h - 7.5, 0.58, 16);
                    Geo.CylZ(dm, bx, by, 0.8, 1.2, 0.35, 12);
                    Geo.CylZ(dm, bx, by, 0.2, 0.8, 0.50, 12);
                }
            // 芯级发动机
            Geo.CylZ(dm, cx, cy, 0.4, 1.2, 0.85, 18);
            Geo.CylZ(dm, cx, cy, 0.0, 0.4, 0.55, 14);
            // 尾翼
            for (int i = 0; i < 4; i++)
            {
                double a = i * 90;
                Geo.Box(om, cx + (r + 0.5) * Math.Cos(a * G.D2R), cy + (r + 0.5) * Math.Sin(a * G.D2R),
                    1.8, 0.12, 1.6, 1.8, a, 0);
            }
            // 金箔 + 窗 / 标识
            Geo.CylZ(gm, cx, cy, h - 6.5, h - 5.8, r + 0.03, 20);
            Geo.Box(dm, cx + r * 0.75, cy, h - 2.4, 0.30, 0.30, 0.30, 0, 0);
        }

        static void Satellite(Zone z, double cx, double cy, double z0)
        {
            Mesh gm = z.M(MAT.Gold), sm = z.M(MAT.Solar), mm = z.M(MAT.Metal), wm = z.M(MAT.White), dm = z.M(MAT.DarkMetal);
            // 支架
            Geo.CylZ(mm, cx, cy, z0, z0 + 1.4, 0.10, 8);
            Geo.Box(mm, cx, cy, z0 + 0.1, 2.4, 2.4, 0.15, 0, 0);
            // 星体
            Geo.Box(gm, cx, cy, z0 + 2.4, 2.0, 2.0, 2.4, 0, 0);
            Geo.Box(dm, cx - 0.6, cy - 1.01, z0 + 2.5, 0.5, 0.04, 0.5, 0, 0);
            Geo.Box(wm, cx + 0.6, cy - 1.01, z0 + 2.5, 0.5, 0.04, 0.5, 0, 0);
            // 太阳翼
            foreach (double sx in new double[] { -1, 1 })
            {
                Geo.Box(sm, cx + sx * 3.4, cy, z0 + 3.0, 4.8, 0.08, 1.6, 0, 0);
                Geo.Box(mm, cx + sx * 1.05, cy, z0 + 3.0, 0.12, 0.12, 1.8, 0, 0);
            }
            // 天线
            Geo.CylBetween(mm, G.P(cx, cy + 1.0, z0 + 3.6), G.P(cx, cy + 1.7, z0 + 3.9), 0.05, 6, false);
            Geo.Sphere(z.M(MAT.White), G.P(cx, cy + 1.75, z0 + 3.95), 0.40, 12, 8);
            Geo.CylBetween(dm, G.P(cx, cy, z0 + 4.7), G.P(cx, cy, z0 + 5.3), 0.03, 5, false);
        }

        static void RocketField(Document doc)
        {
            Zone z = new Zone(doc, "扩建-火箭与卫星区");
            Mesh sc = z.M(MAT.Concrete);
            // 两座中型火箭坪
            Pad(z, 108, -124, 12);
            Gantry(z, 108, -124, 20);
            Rocket(z, 108, -124, 18, 1.8);
            Pad(z, 134, -98, 12);
            Gantry(z, 134, -98, 20);
            Rocket(z, 134, -98, 18, 1.8);
            // 两座小探空火箭
            Pad(z, 155, -60, 5);
            Rocket(z, 155, -60, 9, 1.0);
            Pad(z, 160, -80, 5);
            Rocket(z, 160, -80, 9, 1.0);
            // 燃料罐
            foreach (double[] p in new double[][] { new double[] { 98, -136 }, new double[] { 118, -136 }, new double[] { 144, -110 }, new double[] { 146, -88 } })
                Vehicles.Tank(z.M(MAT.Metal), p[0], p[1], 0.0, 1.4, 4.5);
            // 火箭总装厂房 30×20×30，南门
            Mesh mm = z.M(MAT.Metal), sm = z.M(MAT.ShellWarm), dm = z.M(MAT.DarkMetal), om = z.M(MAT.Orange), lm = z.M(MAT.GlowWarm);
            double ax = 120, ay = -52, aw = 30, ad = 20, ah = 30;
            // 做成有 16 m 宽门洞的厂房，而不是实心盒子，里面 18 m 火箭能看见
            Geo.Box(sm, ax, ay + ad / 2 - 0.2, ah / 2, aw, 0.4, ah, 0, 0);
            Geo.Box(sm, ax - aw / 2 + 0.2, ay, ah / 2, 0.4, ad, ah, 0, 0);
            Geo.Box(sm, ax + aw / 2 - 0.2, ay, ah / 2, 0.4, ad, ah, 0, 0);
            // 南门洞：两侧墙垛 + 门楣
            Geo.Box(sm, ax - 11.5, ay - ad / 2 + 0.2, 12, 7, 0.4, 24, 0, 0);
            Geo.Box(sm, ax + 11.5, ay - ad / 2 + 0.2, 12, 7, 0.4, 24, 0, 0);
            Geo.Box(sm, ax, ay - ad / 2 + 0.2, 27, 16, 0.4, 6, 0, 0);
            Geo.Box(sc, ax, ay, 0.05, aw, ad, 0.3, 0, 0);
            Geo.Box(om, ax, ay - ad / 2 + 0.0, 24.2, 17, 0.35, 0.5, 0, 0);
            for (int i = 0; i < 4; i++)
                Geo.Box(lm, ax - 12 + i * 8, ay - ad / 2 - 0.5, 28.0, 3.0, 0.4, 0.3, 0, 0);
            Geo.Box(mm, ax, ay, ah + 0.4, aw + 1, ad + 1, 0.8, 0, 0);
            for (int i = 0; i < 3; i++)
            {
                Geo.Box(lm, ax - 10, ay + 8, 5.0 + i * 10, 0.4, 0.3, 0.3, 0, 0);
                Geo.Box(lm, ax + 10, ay + 8, 5.0 + i * 10, 0.4, 0.3, 0.3, 0, 0);
            }
            Gantry(z, ax, ay, 24);
            Rocket(z, ax, ay, 18, 1.8);
            // 卫星展示/总装洁净间：带白色钢框的玻璃亭，不再是蓝色实心玻璃块
            foreach (double[] p in new double[][] { new double[] { 92, 8 }, new double[] { 104, 18 }, new double[] { 80, 22 } })
                Satellite(z, p[0], p[1], 0.0);
            double sx = 95, sy = 42, bw = 14, bd = 10, bh = 5.6;
            Mesh cg = z.M(MAT.Glass);
            Geo.Box(sc, sx, sy, 0.25, bw + 1.2, bd + 1.2, 0.5, 0, 0);
            Geo.Box(sm, sx, sy, 0.58, bw, bd, 0.16, 0, 0);
            // 四角柱与顶框
            foreach (double dx in new double[] { -1, 1 })
                foreach (double dy in new double[] { -1, 1 })
                    Geo.Box(mm, sx + dx * (bw / 2 - 0.18), sy + dy * (bd / 2 - 0.18), 0.66 + bh / 2, 0.32, 0.32, bh, 0, 0);
            Geo.Box(mm, sx, sy, 0.66 + bh + 0.12, bw + 0.35, bd + 0.35, 0.24, 0, 0);
            // 四面玻璃墙（南面中间留 4 m 门洞）
            Geo.Box(cg, sx, sy + bd / 2 - 0.04, 0.66 + bh / 2, bw, 0.08, bh, 0, 0);
            Geo.Box(cg, sx - bw / 2 + 0.04, sy, 0.66 + bh / 2, 0.08, bd, bh, 0, 0);
            Geo.Box(cg, sx + bw / 2 - 0.04, sy, 0.66 + bh / 2, 0.08, bd, bh, 0, 0);
            Geo.Box(cg, sx - 4.5, sy - bd / 2 + 0.04, 0.66 + bh / 2, 5.0, 0.08, bh, 0, 0);
            Geo.Box(cg, sx + 4.5, sy - bd / 2 + 0.04, 0.66 + bh / 2, 5.0, 0.08, bh, 0, 0);
            // 竖梃（贴在外表面，避免穿玻璃）与门框
            for (int i = 0; i <= 7; i++)
            {
                double x = sx - bw / 2 + i * bw / 7.0;
                Geo.Box(sm, x, sy - bd / 2 - 0.06, 0.66 + bh / 2, 0.12, 0.12, bh, 0, 0);
                Geo.Box(sm, x, sy + bd / 2 + 0.06, 0.66 + bh / 2, 0.12, 0.12, bh, 0, 0);
            }
            for (int i = 0; i <= 5; i++)
            {
                double y = sy - bd / 2 + i * bd / 6.0;
                Geo.Box(sm, sx - bw / 2 - 0.06, y, 0.66 + bh / 2, 0.12, 0.12, bh, 0, 0);
                Geo.Box(sm, sx + bw / 2 + 0.06, y, 0.66 + bh / 2, 0.12, 0.12, bh, 0, 0);
            }
            Geo.Box(om, sx - 2.0, sy - bd / 2 - 0.04, 0.66 + bh / 2, 0.16, 0.16, bh, 0, 0);
            Geo.Box(om, sx + 2.0, sy - bd / 2 - 0.04, 0.66 + bh / 2, 0.16, 0.16, bh, 0, 0);
            Geo.Box(om, sx, sy - bd / 2 - 0.04, 0.66 + bh - 0.02, 4.2, 0.16, 0.16, 0, 0);
            // 屋顶玻璃 + 白色檐口
            Geo.Box(cg, sx, sy, 0.66 + bh + 0.28, bw - 0.2, bd - 0.2, 0.10, 0, 0);
            Geo.Box(sm, sx, sy - bd / 2, 0.66 + bh + 0.34, bw + 0.4, 0.20, 0.18, 0, 0);
            // 内部顶灯与展台
            foreach (double dx in new double[] { -4.0, 4.0 })
                foreach (double dy in new double[] { -2.5, 2.5 })
                    Geo.Box(lm, sx + dx, sy + dy, 0.66 + bh - 0.12, 1.6, 0.22, 0.10, 0, 0);
            // 卫星放在东侧展台，避开正门视线；北墙加工作台与工具车，避免玻璃亭显得空
            Geo.CylZ(mm, sx + 2.4, sy - 1.2, 0.58, 0.92, 2.1, 24, MAT.Metal);
            Satellite(z, sx + 2.4, sy - 1.2, 0.92);
            Geo.Box(sm, sx - 3.2, sy + 3.6, 1.05, 5.2, 1.0, 0.85, 0, 0);
            Geo.Box(dm, sx - 3.2, sy + 3.05, 1.35, 4.6, 0.08, 0.55, 0, 0);
            Geo.Box(mm, sx - 0.4, sy + 2.4, 0.95, 0.8, 0.6, 1.3, 0, 0);
            // 4 面卫星天线
            foreach (double[] p in new double[][] { new double[] { 70, 50 }, new double[] { 78, 56 }, new double[] { 86, 62 }, new double[] { 94, 68 } })
                Vehicles.Dish(z.M(MAT.White), p[0], p[1], 0.0, 0, 8);
            z.Commit();
        }
    }
}
