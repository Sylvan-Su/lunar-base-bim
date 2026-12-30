using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace LunarBIM
{
    // 科幻氛围与舱外细节：地球、舷窗灯带、宇航员、重型火箭、无人机、散热器、探照灯
    public static class SciFi
    {
        static readonly Random R = new Random(20261213);

        public static void Build(Document doc)
        {
            // 天空只保留星空背景；原先的球体地球太卡通，已移除
            Windows(doc);
            Astronauts(doc);
            RocketSite(doc);
            ExtraVehicles(doc);
            RadiatorsAndDishes(doc);
            Floodlights(doc);
            Drones(doc);
        }

        // ---------------- 地球 ----------------
        static void Earth(Document doc)
        {
            Zone z = new Zone(doc, "天体-地球");
            Mesh sea = z.M(MAT.EarthBlue);
            Mesh land = z.M(MAT.EarthGreen);
            Mesh cloud = z.M(MAT.EarthCloud);
            double cx = 175, cy = -100, cz = 205, Rr = 24;
            Geo.Sphere(sea, G.P(cx, cy, cz), Rr, 40, 20);
            // 极冠
            Geo.Sphere(cloud, G.P(cx, cy, cz + Rr * 0.93), 7.0, 20, 8);
            Geo.Sphere(cloud, G.P(cx, cy, cz - Rr * 0.95), 5.5, 16, 7);
            // 大陆：用几个略低于海面的绿色团块，只露出球面一点点
            for (int i = 0; i < 6; i++)
            {
                double lon = i * 61 + 12;
                double lat = -38 + i * 15;
                double rr = Rr * 0.985 * Math.Cos(lat * G.D2R);
                XYZ p = G.P(cx + rr * Math.Cos(lon * G.D2R), cy + rr * Math.Sin(lon * G.D2R), cz + Rr * 0.985 * Math.Sin(lat * G.D2R));
                Geo.Sphere(land, p, 2.4 + (i % 3) * 0.8, 12, 6);
            }
            // 云团：小球贴在球面上，远看是白色涡旋
            for (int i = 0; i < 9; i++)
            {
                double lon = i * 39 + 8;
                double lat = -48 + (i * 23) % 96;
                double rr = Rr * 1.005 * Math.Cos(lat * G.D2R);
                XYZ p = G.P(cx + rr * Math.Cos(lon * G.D2R), cy + rr * Math.Sin(lon * G.D2R), cz + Rr * 1.005 * Math.Sin(lat * G.D2R));
                Geo.Sphere(cloud, p, 2.2 + (i % 4) * 0.9, 12, 6);
            }
            z.Commit();
        }

        // ---------------- 舷窗与灯带 ----------------
        static void Windows(Document doc)
        {
            Zone z = new Zone(doc, "外立面-舷窗与灯带");
            Mesh mg = z.M(MAT.GlowCyan);
            Mesh mo = z.M(MAT.Orange);
            Mesh mf = z.M(MAT.DarkMetal);
            Mesh mw = z.M(MAT.GlowWarm);

            // 核心舱三层舷窗
            for (int lv = 0; lv < 3; lv++)
            {
                double zz = 3.0 + lv * 5.5;
                for (int i = 0; i < 24; i++)
                {
                    double a = i * 15;
                    double x = 25.9 * Math.Cos(a * G.D2R), y = 25.9 * Math.Sin(a * G.D2R);
                    Geo.Box(mf, x, y, zz, 2.0, 0.55, 1.30, a + 90, 0);
                    double gx = 26.06 * Math.Cos(a * G.D2R), gy = 26.06 * Math.Sin(a * G.D2R);
                    Geo.Box(mg, gx, gy, zz, 1.55, 0.30, 0.92, a + 90, 0);
                }
            }
            // 核心舱基座橙色环
            Geo.Torus(mo, G.P(0, 0, 0.9), G.P(0, 0, 1), 26.1, 0.16, 72, 4);

            // 四座居住穹顶舷窗
            for (int k = 0; k < 4; k++)
            {
                double a0 = 45 + k * 90;
                double cx = 82 * Math.Cos(a0 * G.D2R), cy = 82 * Math.Sin(a0 * G.D2R);
                Geo.Torus(mo, G.P(cx, cy, 0.8), G.P(0, 0, 1), 15.1, 0.14, 48, 4);
                for (int i = 0; i < 12; i++)
                {
                    double a = i * 30;
                    double x = cx + 14.92 * Math.Cos(a * G.D2R), y = cy + 14.92 * Math.Sin(a * G.D2R);
                    Geo.Box(mf, x, y, 5.0, 1.7, 0.5, 1.10, a + 90, 0);
                    double gx = cx + 15.05 * Math.Cos(a * G.D2R), gy = cy + 15.05 * Math.Sin(a * G.D2R);
                    Geo.Box(mg, gx, gy, 5.0, 1.25, 0.26, 0.76, a + 90, 0);
                }
                // 穹顶顶部信标
                Geo.CylZ(mf, cx, cy, 15.1, 15.6, 0.28, 10);
                Geo.Sphere(mw, G.P(cx, cy, 15.75), 0.20, 10, 6);
            }

            // 宇航服舱环窗
            for (int i = 0; i < 8; i++)
            {
                double a = i * 45 + 22.5;
                double x = 62 + 8.02 * Math.Cos(a * G.D2R), y = 8.02 * Math.Sin(a * G.D2R);
                Geo.Box(mf, x, y, 4.3, 1.5, 0.5, 0.95, a + 90, 0);
                Geo.Box(mg, 62 + 8.14 * Math.Cos(a * G.D2R), 8.14 * Math.Sin(a * G.D2R), 4.3, 1.1, 0.24, 0.66, a + 90, 0);
            }

            // 温室基座灯带
            for (int i = 0; i < 20; i++)
            {
                double a = i * 18;
                Geo.Box(mg, 18.15 * Math.Cos(a * G.D2R), 104 + 18.15 * Math.Sin(a * G.D2R), 1.3, 2.2, 0.16, 0.14, a + 90, 0);
            }

            // 机库南门灯带
            for (int i = 0; i < 7; i++)
                Geo.Box(mw, -12 + i * 4, -112.55, 8.9, 2.4, 0.12, 0.14, 0, 0);
            z.Commit();
        }

        // ---------------- 舱外宇航员 ----------------
        static XYZ A(double cx, double cy, double yaw, double x, double y, double z)
        {
            XYZ p = Parts.L(cx, cy, yaw, x, y);
            return G.P(p.X, p.Y, z);
        }

        static void Astronaut(Zone z, double cx, double cy, double z0, double yaw)
        {
            Parts.SuitDetail(z.M(MAT.Suit), cx, cy, z0, yaw);
            return;
            Mesh mw = z.M(MAT.Suit);
            Mesh mo = z.M(MAT.Orange);
            Mesh mv = z.M(MAT.Visor);
            Mesh mm = z.M(MAT.Metal);
            Mesh md = z.M(MAT.DarkMetal);

            XYZ torso = A(cx, cy, yaw, 0, 0, z0 + 1.13);
            Geo.Box(mw, torso.X, torso.Y, torso.Z, 0.48, 0.32, 0.60, yaw, 0);
            XYZ panel = A(cx, cy, yaw, 0, -0.17, z0 + 1.20);
            Geo.Box(mo, panel.X, panel.Y, panel.Z, 0.28, 0.04, 0.20, yaw, 0);
            XYZ pack = A(cx, cy, yaw, 0, 0.25, z0 + 1.18);
            Geo.Box(mw, pack.X, pack.Y, pack.Z, 0.40, 0.22, 0.52, yaw, 0);
            Geo.Box(md, pack.X, pack.Y, pack.Z + 0.18, 0.30, 0.10, 0.12, yaw, 0);

            XYZ helm = A(cx, cy, yaw, 0, -0.02, z0 + 1.58);
            Geo.Sphere(mw, helm, 0.185, 16, 10);
            XYZ visor = A(cx, cy, yaw, 0, -0.20, z0 + 1.58);
            Geo.Box(mv, visor.X, visor.Y, visor.Z, 0.24, 0.05, 0.15, yaw, 0);
            Geo.CylZ(mm, helm.X, helm.Y, z0 + 1.76, z0 + 1.80, 0.04, 6);

            for (int s = -1; s <= 1; s += 2)
            {
                XYZ sh = A(cx, cy, yaw, s * 0.29, 0, z0 + 1.40);
                XYZ el = A(cx, cy, yaw, s * 0.39, -0.03, z0 + 1.16);
                XYZ hd = A(cx, cy, yaw, s * 0.43, -0.07, z0 + 0.96);
                Geo.Sphere(mw, sh, 0.09, 10, 6);
                Geo.CylBetween(mw, sh, el, 0.075, 8, true);
                Geo.CylBetween(mw, el, hd, 0.070, 8, true);
                Geo.Box(mo, hd.X, hd.Y, hd.Z, 0.14, 0.14, 0.16, yaw, 0);
                Geo.Box(mo, el.X, el.Y, el.Z, 0.11, 0.11, 0.06, yaw, 0);

                XYZ hip = A(cx, cy, yaw, s * 0.13, 0, z0 + 0.84);
                XYZ knee = A(cx, cy, yaw, s * 0.14, 0, z0 + 0.48);
                XYZ foot = A(cx, cy, yaw, s * 0.15, -0.04, z0 + 0.14);
                Geo.CylBetween(mw, hip, knee, 0.095, 8, true);
                Geo.CylBetween(mw, knee, foot, 0.085, 8, true);
                Geo.Sphere(mw, knee, 0.085, 10, 6);
                Geo.Box(md, foot.X, foot.Y, z0 + 0.075, 0.22, 0.34, 0.15, yaw, 0);
                Geo.Box(mo, knee.X, knee.Y, z0 + 0.30, 0.10, 0.10, 0.05, yaw, 0);
            }
            // 背包生命维持软管
            XYZ h1 = A(cx, cy, yaw, 0.12, 0.22, z0 + 1.35);
            XYZ h2 = A(cx, cy, yaw, 0.16, 0.05, z0 + 1.25);
            XYZ h3 = A(cx, cy, yaw, 0.06, -0.15, z0 + 1.28);
            Geo.TubePath(mm, new XYZ[] { h1, h2, h3 }, 0.022, 5);
        }

        static void Astronauts(Document doc)
        {
            Zone z = new Zone(doc, "舱外活动-宇航员与旗标");
            Astronaut(z, 49.5, 5.0, 0.24, 95);
            Astronaut(z, 47.5, -6.0, 0.24, 130);
            Astronaut(z, 8.0, -160.0, 0.14, 35);
            Astronaut(z, -6.0, -166.0, 0.14, 205);
            Astronaut(z, 66.0, -60.0, 0.24, 265);
            Astronaut(z, 72.5, -52.0, 0.24, 95);
            Astronaut(z, 3.5, 86.0, 0.14, 5);
            Astronaut(z, 14.0, -104.0, 0.12, 180);
            Astronaut(z, 48.0, 80.0, 0.20, 45);
            Astronaut(z, -96.0, -30.0, 0.12, 60);
            Astronaut(z, 34.0, 20.0, 0.20, 300);
            Astronaut(z, 0.0, -30.0, 0.12, 0);

            // 旗杆与旗
            for (int i = 0; i < 3; i++)
            {
                double x = i == 0 ? 14 : i == 1 ? -12 : 30;
                double y = i == 0 ? -104 : i == 1 ? -120 : 40;
                Geo.CylZ(z.M(MAT.Metal), x, y, 0.12, 3.2, 0.04, 6);
                Geo.Box(z.M(i == 0 ? MAT.Red : i == 1 ? MAT.Orange : MAT.GlowCyan), x + 0.55, y, 2.55, 1.05, 0.03, 0.65, 0, 0);
            }
            z.Commit();
        }

        // ---------------- 重型火箭与第二着陆坪 ----------------
        static void RocketSite(Document doc)
        {
            Zone z = new Zone(doc, "重型火箭-着陆坪与发射塔");
            Mesh mw = z.M(MAT.White);
            Mesh mo = z.M(MAT.Orange);
            Mesh md = z.M(MAT.DarkMetal);
            Mesh mm = z.M(MAT.Metal);
            Mesh mg = z.M(MAT.GlowCyan);
            double cx = 65, cy = -150;

            // 坪面
            Geo.CylZ(z.M(MAT.Pad), cx, cy, 0.05, 0.14, 18, 48);
            Geo.CylZ(md, cx, cy, 0.14, 0.17, 15.0, 48);
            Geo.Torus(mo, G.P(cx, cy, 0.18), G.P(0, 0, 1), 15.0, 0.18, 48, 4);
            for (int i = 0; i < 12; i++)
            {
                double a = i * 30;
                Geo.Box(z.M(MAT.Yellow), cx + 15.8 * Math.Cos(a * G.D2R), cy + 15.8 * Math.Sin(a * G.D2R), 0.2, 1.6, 0.5, 0.06, a + 90, 0);
            }

            // 着陆腿
            for (int i = 0; i < 4; i++)
            {
                double a = 45 + i * 90;
                XYZ hip = G.P(cx + 2.4 * Math.Cos(a * G.D2R), cy + 2.4 * Math.Sin(a * G.D2R), 2.4);
                XYZ foot = G.P(cx + 4.5 * Math.Cos(a * G.D2R), cy + 4.5 * Math.Sin(a * G.D2R), 0.22);
                Geo.CylBetween(mm, hip, foot, 0.12, 8, true);
                Geo.CylZ(mm, foot.X, foot.Y, 0.18, 0.28, 0.45, 10);
            }
            // 箭体
            Geo.CylZ(mw, cx, cy, 2.2, 22.0, 3.0, 32);
            Geo.CylZ(mo, cx, cy, 8.2, 9.0, 3.03, 32);
            Geo.CylZ(md, cx, cy, 17.8, 18.6, 3.04, 32);
            Geo.CylZ(mo, cx, cy, 21.8, 22.6, 3.04, 32);
            double[] nr = { 2.9, 2.45, 1.9, 1.35, 0.8, 0.35 };
            for (int i = 0; i < nr.Length; i++)
                Geo.CylZ(mw, cx, cy, 22.6 + i * 1.35, 22.6 + (i + 1) * 1.35, nr[i], 32);
            // 助推器
            for (int i = 0; i < 4; i++)
            {
                double a = 45 + i * 90;
                double bx = cx + 3.55 * Math.Cos(a * G.D2R), by = cy + 3.55 * Math.Sin(a * G.D2R);
                Geo.CylZ(mw, bx, by, 1.8, 15.2, 1.15, 20);
                Geo.CylZ(mo, bx, by, 5.6, 6.1, 1.17, 20);
                Geo.CylZ(mw, bx, by, 15.2, 16.0, 1.05, 20);
                Geo.CylZ(mw, bx, by, 16.0, 16.7, 0.80, 20);
                Geo.CylZ(mw, bx, by, 16.7, 17.3, 0.50, 20);
                Geo.CylZ(mw, bx, by, 17.3, 17.8, 0.22, 20);
                Geo.Box(mo, bx, by, 2.4, 1.5, 1.5, 0.9, a, 0);
            }
            // 栅格舵与发动机
            for (int i = 0; i < 4; i++)
            {
                double a = 45 + i * 90;
                Geo.Box(md, cx + 3.25 * Math.Cos(a * G.D2R), cy + 3.25 * Math.Sin(a * G.D2R), 20.2, 0.12, 2.4, 2.0, a + 90, 0);
                for (int k = 0; k < 3; k++)
                    Geo.Box(mm, cx + 3.32 * Math.Cos(a * G.D2R), cy + 3.32 * Math.Sin(a * G.D2R), 19.4 + k * 0.55, 0.03, 2.3, 0.06, a + 90, 0);
                double ex = cx + 1.8 * Math.Cos(a * G.D2R), ey = cy + 1.8 * Math.Sin(a * G.D2R);
                Geo.CylZ(md, ex, ey, 0.9, 2.1, 0.62, 14);
                Geo.CylZ(md, ex, ey, 0.75, 0.95, 0.90, 14);
                Geo.CylZ(md, ex, ey, 2.1, 2.3, 0.40, 14);
            }
            // 发射台
            Geo.Box(md, cx, cy, 1.0, 9.0, 9.0, 0.6);
            Geo.Box(mm, cx, cy, 0.7, 12.0, 12.0, 0.3);
            // 塔架
            double tx = cx + 7.5, ty = cy;
            for (int i = 0; i < 4; i++)
            {
                double sx = (i == 0 || i == 3) ? -2 : 2;
                double sy = (i < 2) ? -2 : 2;
                Geo.Box(mm, tx + sx, ty + sy, 15.0, 0.24, 0.24, 30.0);
            }
            for (int k = 1; k <= 9; k++)
            {
                double zz = k * 3.0;
                Geo.Box(mm, tx, ty + 2, zz, 4.2, 0.16, 0.16);
                Geo.Box(mm, tx, ty - 2, zz, 4.2, 0.16, 0.16);
                Geo.Box(mm, tx + 2, ty, zz, 0.16, 4.2, 0.16);
                Geo.Box(mm, tx - 2, ty, zz, 0.16, 4.2, 0.16);
                if (k % 2 == 0)
                {
                    Geo.CylBetween(mm, G.P(tx - 2, ty - 2, zz - 3), G.P(tx + 2, ty + 2, zz), 0.05, 5, false);
                    Geo.CylBetween(mm, G.P(tx + 2, ty - 2, zz - 3), G.P(tx - 2, ty + 2, zz), 0.05, 5, false);
                }
            }
            Geo.Box(md, tx, ty, 22.0, 2.2, 2.2, 2.2);
            Geo.Box(mg, tx - 1.12, ty, 22.0, 0.05, 1.2, 1.0, 0, 0);
            Geo.Box(mm, tx - 7.0, ty, 20.0, 14.0, 0.5, 0.5);
            Geo.CylZ(mm, tx, ty, 30.0, 33.0, 0.10, 6);
            Geo.Sphere(z.M(MAT.Red), G.P(tx, ty, 33.2), 0.25, 8, 5);

            // 燃料罐
            for (int i = 0; i < 2; i++)
            {
                double x = cx - 13 + i * 6;
                Geo.CylZ(mw, x, cy + 6, 0.3, 6.0, 1.7, 20);
                Geo.Sphere(mw, G.P(x, cy + 6, 6.0), 1.7, 20, 10);
                Geo.Torus(md, G.P(x, cy + 6, 3.0), G.P(0, 0, 1), 1.75, 0.08, 20, 4);
                Geo.CylBetween(mm, G.P(x, cy + 4.3, 1.2), G.P(cx - 3.0, cy + 2.0, 1.2), 0.12, 6, false);
            }
            // 连接道路
            Geo.Box(z.M(MAT.Pad), 32, -161, 0.10, 40, 6.0, 0.20, 0, 0);
            z.Commit();
        }

        // ---------------- 扩展车队 ----------------
        static void ExtraVehicles(Document doc)
        {
            Zone z = new Zone(doc, "车辆段-扩展车队与吊车");
            Vehicles.Rover(z.M(MAT.White), 92, -50, 0.24, 10);
            Vehicles.Rover(z.M(MAT.Orange), 86, -70, 0.24, 160);
            Vehicles.Robot(z.M(MAT.White), 94, -62, 0.24, 180, true);
            Vehicles.Robot(z.M(MAT.ShellWarm), 66, -40, 0.24, 90, false);

            // 吊车
            double cx = 98, cy = -28;
            for (int i = 0; i < 4; i++)
            {
                double sx = (i == 0 || i == 3) ? -1.4 : 1.4;
                double sy = (i < 2) ? -1.4 : 1.4;
                Geo.Box(z.M(MAT.Yellow), cx + sx, cy + sy, 9.0, 0.28, 0.28, 18.0);
            }
            for (int k = 1; k <= 5; k++)
            {
                double zz = k * 3.2;
                Geo.Box(z.M(MAT.Yellow), cx, cy + 1.4, zz, 2.9, 0.14, 0.14);
                Geo.Box(z.M(MAT.Yellow), cx, cy - 1.4, zz, 2.9, 0.14, 0.14);
            }
            Geo.Box(z.M(MAT.Yellow), cx + 2.5, cy, 18.2, 20.0, 0.22, 0.22);       // 主臂
            Geo.Box(z.M(MAT.Yellow), cx - 3.5, cy, 18.5, 3.0, 1.2, 1.0);          // 配重
            Geo.CylBetween(z.M(MAT.Metal), G.P(cx + 10, cy, 18.1), G.P(cx + 10, cy, 9.0), 0.04, 6, false);
            Geo.Box(z.M(MAT.DarkMetal), cx + 10, cy, 8.8, 0.5, 0.5, 0.4);
            Geo.Box(z.M(MAT.Metal), cx, cy, 16.0, 2.0, 2.0, 2.0);

            // 备用集装箱
            for (int i = 0; i < 3; i++)
                Vehicles.Container(z.M(MAT.Orange), 48, -134 + i * 3.0, 0.20, 0, 5.4);
            z.Commit();
        }

        // ---------------- 散热器与天线 ----------------
        static void RadiatorsAndDishes(Document doc)
        {
            Zone z = new Zone(doc, "舱外-散热器与通信天线");
            Mesh mw = z.M(MAT.White);
            Mesh md = z.M(MAT.DarkMetal);
            Mesh mg = z.M(MAT.GlowCyan);
            for (int k = 0; k < 4; k++)
            {
                double a = 22.5 + k * 90;
                double x = 33 * Math.Cos(a * G.D2R), y = 33 * Math.Sin(a * G.D2R);
                Geo.Box(mw, x, y, 3.6, 9.0, 0.18, 5.0, a + 90, 0);
                for (int i = 0; i < 4; i++)
                    Geo.Box(mg, x, y, 3.6, 8.6, 0.03, 0.06, a + 90, 0);
                for (int s = -1; s <= 1; s += 2)
                    Geo.CylZ(md, x + s * 1.6 * Math.Cos((a + 90) * G.D2R), y + s * 1.6 * Math.Sin((a + 90) * G.D2R), 0.1, 3.6, 0.12, 8);
                Geo.CylBetween(md, G.P(x, y, 1.2), G.P(25.8 * Math.Cos(a * G.D2R), 25.8 * Math.Sin(a * G.D2R), 1.2), 0.18, 8, false);
            }
            // 居住穹顶天线
            Vehicles.Dish(z.M(MAT.White), 58, 58, 15.2, 35, 3.6);
            Vehicles.Dish(z.M(MAT.White), -58, -58, 15.2, 215, 3.4);
            Vehicles.Dish(z.M(MAT.White), -58, 58, 15.2, 135, 3.2);
            z.Commit();
        }

        // ---------------- 探照灯 ----------------
        static void Floodlights(Document doc)
        {
            Zone z = new Zone(doc, "场地-探照灯与导航灯");
            Mesh mm = z.M(MAT.Metal);
            Mesh mg = z.M(MAT.GlowWarm);
            Mesh mc = z.M(MAT.GlowCyan);
            for (int i = 0; i < 8; i++)
            {
                double a = i * 45 + 22.5;
                double x = 34 * Math.Cos(a * G.D2R), y = -172 + 34 * Math.Sin(a * G.D2R);
                Geo.CylZ(mm, x, y, 0.1, 6.2, 0.09, 6);
                Geo.Box(mm, x, y, 6.2, 1.2, 0.35, 0.28, a, 0);
                Geo.Box(mg, x, y, 6.2, 1.0, 0.10, 0.20, a, 0);
            }
            for (int i = 0; i < 6; i++)
            {
                double a = i * 60 + 30;
                double x = 65 + 24 * Math.Cos(a * G.D2R), y = -150 + 24 * Math.Sin(a * G.D2R);
                Geo.CylZ(mm, x, y, 0.1, 5.0, 0.08, 6);
                Geo.Box(mg, x, y, 5.0, 0.8, 0.25, 0.18, a, 0);
            }
            for (int i = 0; i < 4; i++)
            {
                double a = i * 90;
                double x = 31 * Math.Cos(a * G.D2R), y = 31 * Math.Sin(a * G.D2R);
                Geo.CylZ(mm, x, y, 0.1, 4.2, 0.07, 6);
                Geo.Sphere(mc, G.P(x, y, 4.35), 0.18, 8, 5);
            }
            z.Commit();
        }

        // ---------------- 无人机 ----------------
        static void Drones(Document doc)
        {
            Zone z = new Zone(doc, "场地-无人机");
            Mesh md = z.M(MAT.DarkMetal);
            Mesh mm = z.M(MAT.Metal);
            Mesh mg = z.M(MAT.GlowCyan);
            foreach (double[] p in new double[][] { new double[] { 26, -34, 13 }, new double[] { 62, -92, 10 }, new double[] { -42, 6, 14 } })
            {
                double x = p[0], y = p[1], zz = p[2];
                Geo.Box(md, x, y, zz, 0.55, 0.55, 0.20);
                for (int i = 0; i < 4; i++)
                {
                    double a = 45 + i * 90;
                    double ax = x + 0.55 * Math.Cos(a * G.D2R), ay = y + 0.55 * Math.Sin(a * G.D2R);
                    Geo.CylBetween(mm, G.P(x, y, zz), G.P(ax, ay, zz), 0.03, 5, false);
                    Geo.CylZ(mm, ax, ay, zz + 0.06, zz + 0.09, 0.26, 10);
                    Geo.CylZ(mg, ax, ay, zz + 0.09, zz + 0.10, 0.22, 10);
                }
                Geo.Sphere(mg, G.P(x, y, zz + 0.14), 0.06, 8, 5);
            }
            z.Commit();
        }
    }
}
