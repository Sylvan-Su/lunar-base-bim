using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace LunarBIM
{
    // 场地：月壤、陨石坑、道路、太阳能、ISRU、通信、车辆段、货运、打印、照明
    public static class Site
    {
        static readonly Random R = new Random(31415);
        public const double EXT = 190;   // 场地半宽

        public static void Build(Document doc)
        {
            Ground(doc);
            SolarFarm(doc);
            Isru(doc);
            Comms(doc);
            Depot(doc);
            Cargo(doc);
            PrinterYard(doc);
            Perimeter(doc);
        }

        static void Road(Mesh m, double x0, double y0, double x1, double y1, double w, ElementId mat)
        {
            double dx = x1 - x0, dy = y1 - y0;
            double len = Math.Sqrt(dx * dx + dy * dy);
            double ang = Math.Atan2(dy, dx) / G.D2R;
            Geo.Box(m, (x0 + x1) / 2, (y0 + y1) / 2, 0.04, len, w, 0.10, ang, 0, mat);
        }

        static void Ground(Document doc)
        {
            Zone z = new Zone(doc, "场地-月壤与陨石坑");
            Mesh m = z.M(MAT.Regolith);
            // 主场地
            Geo.CylZ(m, 0, 0, -0.40, 0.05, 300, 96);
            // 方形展示基座：把剖切边收成有意的模型底座，而不是一块浮板
            Geo.Box(m, 0, 0, -0.70, 600, 600, 1.40, 0, 0, MAT.RegolithDark);
            // 基座顶面四周的冷光边线（贴着剖切边，增强“模型底座”的完成度）
            Geo.Box(m, 0, 211.88, 0.066, 423.0, 0.12, 0.03, 0, 0, MAT.GlowCyan);
            Geo.Box(m, 0, -211.88, 0.066, 423.0, 0.12, 0.03, 0, 0, MAT.GlowCyan);
            Geo.Box(m, 211.88, 0, 0.066, 0.12, 423.0, 0.03, 0, 0, MAT.GlowCyan);
            Geo.Box(m, -211.88, 0, 0.066, 0.12, 423.0, 0.03, 0, 0, MAT.GlowCyan);
            // 基地周边压实的月壤平台
            Geo.CylZ(m, 0, 0, 0.02, 0.10, 125, 64, MAT.Pad);
            Geo.CylZ(m, 0, 0, 0.10, 0.12, 118, 64, MAT.RegolithDark);
            // 道路：核心舱—气闸—车场—机库—着陆区
            Road(m, 24, 0, 110, 0, 6.5, MAT.Pad);
            Road(m, 0, -24, 0, -160, 8.0, MAT.Pad);
            Road(m, 60, -40, 78, -55, 5.0, MAT.Pad);
            Road(m, -30, 40, -85, 40, 5.0, MAT.Pad);
            Road(m, 0, 26, 0, 84, 6.0, MAT.Pad);
            // 车辙
            for (int i = 0; i < 2; i++)
                Road(m, 8 + i * 1.8 - 0.9, -24, 8 + i * 1.8 - 0.9, -155, 0.45, MAT.RegolithDark);
            // 地平线山脊：两排重叠低丘，连成连续轮廓
            for (int i = 0; i < 54; i++)
            {
                double a = i * (360.0 / 54) + R.NextDouble() * 3;
                double r = 188 + R.NextDouble() * 10;
                double rad = 9 + R.NextDouble() * 11;
                Geo.Sphere(m, G.P(r * Math.Cos(a * G.D2R), r * Math.Sin(a * G.D2R), -rad * 0.52), rad, 18, 7, MAT.RegolithDark);
            }
            for (int i = 0; i < 22; i++)
            {
                double a = i * (360.0 / 22) + 7 + R.NextDouble() * 4;
                double r = 179 + R.NextDouble() * 8;
                double rad = 5 + R.NextDouble() * 6;
                Geo.Sphere(m, G.P(r * Math.Cos(a * G.D2R), r * Math.Sin(a * G.D2R), -rad * 0.48), rad, 16, 6, MAT.RegolithDark);
            }
            // 陨石坑（东北）：三级台地 + 环形岩块 + 中央纪念碑/国旗/路径，做成“陨石坑观测广场”
            double cx = 118, cy = 92, cr = 26;
            // 场地基准面在 z=0.05，若做下沉坑会被整块地面盖住；改为“隆起坑缘”的环形坑，视觉上仍是碗状
            Geo.RingZ(m, cx, cy, 0.05, 0.60, 26, 31, 48, MAT.Regolith);
            Geo.RingZ(m, cx, cy, 0.60, 2.60, 22.5, 26.5, 48, MAT.RegolithDark);
            Geo.RingZ(m, cx, cy, 0.05, 2.20, 18, 22.5, 44, MAT.RegolithDark);
            Geo.RingZ(m, cx, cy, 0.05, 1.30, 12, 18, 36, MAT.RegolithDark);
            Geo.RingZ(m, cx, cy, 0.05, 0.70, 6, 12, 32, MAT.RegolithDark);
            Geo.CylZ(m, cx, cy, 0.05, 0.35, 6, 24, MAT.RegolithDark);
            // 坑缘岩块（替换原先像破碎混凝土块的方盒子）
            for (int i = 0; i < 36; i++)
            {
                double a = i * 10 + R.NextDouble() * 4;
                double rr = cr + 1.0 + R.NextDouble() * 3.0;
                double sz = 1.2 + R.NextDouble() * 2.4;
                Geo.Rock(m, cx + rr * Math.Cos(a * G.D2R), cy + rr * Math.Sin(a * G.D2R), 2.75, sz, R);
            }
            // 坑缘 8 个冷光标记桩
            for (int i = 0; i < 8; i++)
            {
                double a = i * 45 + 22.5;
                Geo.Box(m, cx + (cr + 4.2) * Math.Cos(a * G.D2R), cy + (cr + 4.2) * Math.Sin(a * G.D2R),
                    0.75, 0.35, 0.35, 0.9, a, 0, MAT.GlowCyan);
            }
            // 西侧下行步道（四段台阶）
            Geo.Box(m, cx - 29, cy, 0.65, 6, 2.4, 0.10, 0, 0, MAT.Pad);
            Geo.Box(m, cx - 24, cy, 2.65, 4, 2.4, 0.10, 0, 0, MAT.Pad);
            Geo.Box(m, cx - 19, cy, 2.25, 5, 2.4, 0.10, 0, 0, MAT.Pad);
            Geo.Box(m, cx - 14, cy, 1.35, 6, 2.4, 0.10, 0, 0, MAT.Pad);
            Geo.Box(m, cx - 8, cy, 0.75, 6, 2.4, 0.10, 0, 0, MAT.Pad);
            Geo.Box(m, cx - 3, cy, 0.40, 4, 2.4, 0.10, 0, 0, MAT.Pad);
            // 中央基座 + 纪念碑
            Geo.CylZ(m, cx, cy, 0.35, 1.00, 4.8, 24, MAT.Concrete);
            Geo.CylZ(m, cx, cy, 1.00, 1.20, 3.8, 24, MAT.White);
            Geo.Box(m, cx, cy, 1.50, 1.8, 1.8, 0.70, 0, 0, MAT.White);
            Geo.Box(m, cx, cy, 4.30, 1.2, 1.2, 5.20, 0, 0, MAT.White);
            Geo.Box(m, cx, cy, 7.60, 0.8, 0.8, 1.40, 0, 0, MAT.Gold);
            Geo.Sphere(m, G.P(cx, cy, 8.50), 0.35, 12, 8, MAT.Gold);
            // 坑底标准国旗
            Parts.ChinaFlag(m, cx + 5.5, cy, 0.35, 90, 0.7);
            // 四盏场地灯
            for (int i = 0; i < 4; i++)
            {
                double a = 45 + i * 90;
                double x = cx + 14 * Math.Cos(a * G.D2R), y = cy + 14 * Math.Sin(a * G.D2R);
                Geo.CylZ(m, x, y, 0.05, 3.0, 0.06, 8, MAT.Metal);
                Geo.Box(m, x, y, 3.1, 0.45, 0.45, 0.25, 0, 0, MAT.GlowWarm);
            }
            // 坑缘六张石凳
            for (int i = 0; i < 6; i++)
            {
                double a = 30 + i * 60;
                double x = cx + (cr + 4.0) * Math.Cos(a * G.D2R), y = cy + (cr + 4.0) * Math.Sin(a * G.D2R);
                Geo.Box(m, x, y, 0.62, 2.4, 0.65, 0.12, a + 90, 0, MAT.Wood);
                Geo.Box(m, x - 0.9 * Math.Cos(a * G.D2R), y - 0.9 * Math.Sin(a * G.D2R), 0.30, 0.18, 0.55, 0.55, a + 90, 0, MAT.Metal);
                Geo.Box(m, x + 0.9 * Math.Cos(a * G.D2R), y + 0.9 * Math.Sin(a * G.D2R), 0.30, 0.18, 0.55, 0.55, a + 90, 0, MAT.Metal);
            }
            // 岩石
            for (int i = 0; i < 90; i++)
            {
                double a = R.NextDouble() * 360;
                double rr = 30 + R.NextDouble() * 155;
                double x = rr * Math.Cos(a * G.D2R), y = rr * Math.Sin(a * G.D2R);
                if (Math.Abs(x) < 30 && Math.Abs(y) < 30) continue;
                if (y < -60 && y > -160 && Math.Abs(x) < 20) continue;
                double s = 0.35 + R.NextDouble() * R.NextDouble() * 3.2;
                Geo.Rock(m, x, y, s * 0.25, s, R);
            }
            // 着陆区外围防爆堤
            for (int i = 0; i < 12; i++)
            {
                double a = i * 30 + 15;
                if (Math.Abs(a - 90) < 20) continue;
                double rr = 28;
                Geo.Box(m, 0 + rr * Math.Cos(a * G.D2R), -172 + rr * Math.Sin(a * G.D2R), 0.55, 7.0, 1.6, 1.1, a + 90, 0, MAT.RegolithDark);
            }
            z.Commit();
        }

        static void SolarFarm(Document doc)
        {
            Zone z = new Zone(doc, "场地-太阳能阵列");
            Mesh m = z.M(MAT.Solar);
            Mesh mm = z.M(MAT.Metal);
            for (int row = 0; row < 4; row++)
                for (int col = 0; col < 5; col++)
                {
                    double x = -102 + col * 11.5;
                    double y = -36 + row * 22;
                    Vehicles.SolarPanel(m, x, y, 0.1, 0, 7.2, 4.6);
                    // 电缆沟与逆变柜
                    if (col == 0)
                    {
                        Geo.Box(mm, x - 5.5, y, 0.35, 1.0, 0.7, 0.55);
                        Geo.Box(mm, x - 5.5, y, 0.30, 0.8, 0.03, 0.30, 0, 0, MAT.Screen);
                    }
                }
            for (int i = 0; i < 3; i++)
                Geo.TubePath(mm, new XYZ[] { G.P(-108, -36, 0.15), G.P(-108, 30, 0.15), G.P(-40, 30, 0.15) }, 0.09, 6, MAT.DarkMetal);
            // 储能集装箱
            for (int i = 0; i < 3; i++)
                Vehicles.Container(mm, -116, -18 + i * 3.2, 0.1, 90, 6.0);
            z.Commit();
        }

        static void Isru(Document doc)
        {
            Zone z = new Zone(doc, "场地-水冰采掘与制氧");
            Mesh mm = z.M(MAT.Metal);
            Mesh mc = z.M(MAT.Concrete);
            // 平台
            Geo.Box(mc, -88, 62, 0.18, 46, 34, 0.36);
            for (int i = 0; i < 4; i++)
            {
                double x = -105 + i * 7.5;
                Vehicles.Tank(i % 2 == 0 ? z.M(MAT.White) : mm, x, 70, 0.36, 2.6, 9.0);
                Geo.TubePath(mm, new XYZ[] { G.P(x, 70, 0.6), G.P(x, 56, 0.6), G.P(-80, 56, 0.6) }, 0.12, 6);
            }
            // 处理厂房
            Geo.Box(mc, -78, 52, 3.2, 14, 9, 6.0);
            Geo.ArchShell(z.M(MAT.Shell), 47.5, 56.5, 6.2, 7.0, 0.4, 24, 0, 180, true);
            Geo.Box(mm, -76, 47.2, 2.0, 3.2, 0.4, 3.4, 0, 0, MAT.DarkMetal);
            Geo.CylZ(mm, -72, 55, 6.3, 12.0, 0.75, 14);
            Geo.CylZ(mm, -72, 55, 12.0, 12.4, 0.95, 14, MAT.DarkMetal);
            for (int i = 0; i < 3; i++)
                Geo.CylZ(mm, -84 + i * 3.2, 57, 6.3, 8.0, 0.35, 10);
            // 采掘车与钻机
            Vehicles.Robot(z.M(MAT.Orange), -100, 50, 0.36, 35, true);
            Vehicles.Robot(z.M(MAT.White), -96, 44, 0.36, 120, false);
            // 管路与阀门
            Geo.TubePath(mm, new XYZ[] { G.P(-80, 56, 0.6), G.P(-80, 40, 0.6), G.P(-60, 40, 0.6) }, 0.16, 8, MAT.Orange);
            z.Commit();
        }

        static void Comms(Document doc)
        {
            Zone z = new Zone(doc, "场地-通信与导航");
            Mesh mm = z.M(MAT.Metal);
            Vehicles.Tower(mm, -58, -78, 0.1, 46);
            Vehicles.Dish(mm, -48, -70, 0.1, 35, 4.2);
            Vehicles.Dish(mm, -68, -92, 0.1, 210, 3.0);
            Geo.Box(z.M(MAT.Shell), -54, -64, 2.0, 8, 6, 4.0);
            Geo.Box(mm, -54, -60.8, 1.4, 1.2, 0.3, 2.4, 0, 0, MAT.DarkMetal);
            Geo.Box(z.M(MAT.GlowCyan), -54, -64, 4.05, 6.0, 0.4, 0.15);
            z.Commit();
        }

        static void Depot(Document doc)
        {
            Zone z = new Zone(doc, "场地-车辆段");
            Mesh mm = z.M(MAT.Metal);
            Geo.Box(z.M(MAT.Pad), 78, -56, 0.12, 46, 34, 0.24);
            for (int i = 0; i < 5; i++)
                Geo.Box(mm, 58 + i * 9, -42, 0.35, 1.2, 1.0, 0.6, 0, 0, MAT.DarkMetal);
            Vehicles.Rover(z.M(MAT.White), 66, -52, 0.24, 0);
            Vehicles.Rover(z.M(MAT.ShellWarm), 80, -56, 0.24, 180);
            Vehicles.Rover(z.M(MAT.Orange), 66, -66, 0.24, 12);
            Vehicles.Robot(z.M(MAT.White), 90, -44, 0.24, 180, false);
            Vehicles.Robot(z.M(MAT.Yellow), 90, -50, 0.24, 200, true);
            for (int i = 0; i < 4; i++)
            {
                Geo.CylZ(mm, 61 + i * 8, -38, 0.24, 2.4, 0.12, 6);
                Geo.Box(z.M(MAT.GlowCyan), 61 + i * 8, -38, 2.5, 0.5, 0.3, 0.2);
            }
            Geo.Box(z.M(MAT.Shell), 96, -70, 2.4, 10, 8, 4.8);
            Geo.Box(z.M(MAT.DarkMetal), 96, -66, 2.2, 3.2, 0.3, 3.6);
            for (int i = 0; i < 3; i++)
                Vehicles.Container(mm, 52, -70 + i * 3.2, 0.24, 0, 6.0);
            z.Commit();
        }

        static void Cargo(Document doc)
        {
            Zone z = new Zone(doc, "场地-货运与着陆后勤");
            Mesh mm = z.M(MAT.Metal);
            Geo.Box(z.M(MAT.Pad), 40, -122, 0.10, 40, 22, 0.20);
            for (int i = 0; i < 6; i++)
            {
                double x = 26 + (i % 3) * 7.0;
                double y = -128 + (i / 3) * 3.2;
                Vehicles.Container(mm, x, y, 0.20, 90, 6.0);
            }
            for (int i = 0; i < 4; i++)
                Vehicles.Container(mm, 30 + i * 3.2, -112, 0.20, 0, 6.0);
            for (int i = 0; i < 3; i++)
                Vehicles.Container(mm, 52, -126 + i * 3.2, 0.20, 90, 6.0);
            // 龙门吊
            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 2; j++)
                    Geo.Box(mm, 20 + i * 12, -104 + j * 10, 5.0, 0.5, 0.5, 10.0);
            Geo.Box(mm, 26, -104, 10.1, 13, 0.5, 0.5);
            Geo.Box(mm, 26, -99, 10.1, 13, 0.5, 0.5);
            Geo.Box(mm, 26, -101.5, 9.9, 1.2, 5.4, 0.7);
            Geo.CylBetween(mm, G.P(26, -101.5, 9.5), G.P(26, -101.5, 6.2), 0.03, 6, false);
            Geo.Box(mm, 26, -101.5, 6.0, 0.9, 0.7, 0.4);
            Vehicles.Flag(mm, 12, -105, 0.2);
            z.Commit();
        }

        static void PrinterYard(Document doc)
        {
            Zone z = new Zone(doc, "场地-月壤3D打印场");
            Mesh mm = z.M(MAT.Metal);
            Geo.Box(z.M(MAT.Pad), 62, 82, 0.10, 34, 28, 0.20);
            Vehicles.Printer(mm, 62, 82, 0.20, 0, 18, 12);
            for (int i = 0; i < 4; i++)
                Vehicles.Container(mm, 46, 70 + i * 3.2, 0.20, 90, 6.0);
            // 成品拱壳
            Geo.ArchShell(z.M(MAT.Shell), 74, 90, 0.2, 5.5, 0.35, 32, 0, 180, true);
            z.Commit();
        }

        static void Perimeter(Document doc)
        {
            Zone z = new Zone(doc, "场地-边界与照明");
            Mesh mm = z.M(MAT.Metal);
            for (int i = 0; i < 16; i++)
            {
                double a = i * 22.5 + 5;
                double r = 150;
                double x = r * Math.Cos(a * G.D2R), y = r * Math.Sin(a * G.D2R);
                Geo.CylZ(mm, x, y, 0.1, 9.0, 0.16, 6);
                Geo.Box(mm, x, y, 9.0, 1.4, 1.4, 0.25, a, 0);
                Geo.Sphere(z.M(MAT.GlowCyan), G.P(x, y, 9.2), 0.22, 8, 5);
                Geo.Box(mm, x, y, 0.6, 0.8, 0.8, 1.2, a, 0);
            }
            for (int i = 0; i < 28; i++)
            {
                double a = i * 12.86;
                double r = 138;
                Geo.Box(mm, r * Math.Cos(a * G.D2R), r * Math.Sin(a * G.D2R), 0.65, 0.25, 0.25, 1.3, a, 0, MAT.Yellow);
            }
            Vehicles.Flag(mm, 14, 14, 0.12);
            z.Commit();
        }
    }
}
