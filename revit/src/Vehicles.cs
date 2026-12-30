using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace LunarBIM
{
    // 月面车辆、机器人、着陆器与场地设备
    public static class Vehicles
    {
        static readonly Random R = new Random(77);

        static XYZ L(double cx, double cy, double yaw, double x, double y, double z)
        {
            XYZ p = G.Add(G.P(cx, cy, 0), G.RotZ(G.P(x, y, 0), yaw));
            return G.P(p.X, p.Y, z);
        }

        static void Cone(Mesh m, XYZ a, XYZ b, double ra, double rb, int n)
        {
            XYZ ax = G.Unit(G.Sub(b, a));
            XYZ up = Math.Abs(ax.Z) < 0.9 ? G.P(0, 0, 1) : G.P(1, 0, 0);
            XYZ e1 = G.Unit(G.Cross(ax, up));
            XYZ e2 = G.Cross(ax, e1);
            for (int i = 0; i < n; i++)
            {
                double a0 = i * 2 * Math.PI / n, a1 = (i + 1) * 2 * Math.PI / n;
                XYZ a0p = G.Add(a, G.Add(G.Mul(e1, ra * Math.Cos(a0)), G.Mul(e2, ra * Math.Sin(a0))));
                XYZ a1p = G.Add(a, G.Add(G.Mul(e1, ra * Math.Cos(a1)), G.Mul(e2, ra * Math.Sin(a1))));
                XYZ b0p = G.Add(b, G.Add(G.Mul(e1, rb * Math.Cos(a0)), G.Mul(e2, rb * Math.Sin(a0))));
                XYZ b1p = G.Add(b, G.Add(G.Mul(e1, rb * Math.Cos(a1)), G.Mul(e2, rb * Math.Sin(a1))));
                m.Quad(a0p, a1p, b1p, b0p);
            }
            Geo.Disk(m, a, G.Mul(ax, -1), ra, n);
            Geo.Disk(m, b, ax, rb, n);
        }

        static void Wheel(Mesh m, XYZ c, double r, double w, double yaw)
        {
            XYZ ax = G.RotZ(G.P(0, 1, 0), yaw);
            Geo.CylBetween(m, G.Add(c, G.Mul(ax, -w / 2)), G.Add(c, G.Mul(ax, w / 2)), r * 0.62, 14, true);
            Geo.Torus(m, c, ax, r * 0.86, r * 0.13, 18, 6);
            for (int i = 0; i < 8; i++)
            {
                double a = i * 45 * G.D2R;
                XYZ d = G.Add(G.Mul(ax, 0), G.P(Math.Cos(a), 0, Math.Sin(a)));
                XYZ p = G.Add(c, G.Mul(G.RotZ(G.P(Math.Cos(a), 0, Math.Sin(a)), yaw), r * 0.88));
                Geo.Box(m, p.X, p.Y, p.Z, 0.07, w * 0.9, 0.10, yaw, 0);
            }
            Geo.CylBetween(m, G.Add(c, G.Mul(ax, -w / 2 - 0.02)), G.Add(c, G.Mul(ax, w / 2 + 0.02)), r * 0.22, 10, true);
        }

        // ---------- 月球车 ----------
        public static void Rover(Mesh m, double cx, double cy, double z0, double yaw)
        {
            // 底盘与悬挂
            Geo.Box(m, cx, cy, z0 + 1.00, 4.30, 2.10, 0.46, yaw, 0);
            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 3; j++)
                {
                    double x = (i == 0 ? -1 : 1) * 1.45;
                    double y = (j - 1) * 1.20;
                    XYZ w = L(cx, cy, yaw, x, y, z0 + 0.52);
                    Wheel(m, w, 0.52, 0.36, yaw);
                    XYZ a = L(cx, cy, yaw, x * 0.72, y, z0 + 0.95);
                    Geo.CylBetween(m, a, w, 0.07, 6, true);
                }
            // 舱体、窗带、车顶
            Geo.Box(m, cx, cy, z0 + 1.95, 3.00, 2.00, 1.55, yaw, 0);
            Geo.Box(m, cx, cy, z0 + 2.20, 3.04, 2.04, 0.55, yaw, 0);
            for (int i = 0; i < 2; i++)
            {
                double y = (i == 0 ? -1 : 1) * 1.01;
                Geo.Box(m, cx, cy, z0 + 2.15, 2.35, 0.04, 0.55, yaw, 0);
                Geo.Box(m, L(cx, cy, yaw, 0, y, z0 + 2.15).X, L(cx, cy, yaw, 0, y, z0 + 2.15).Y, z0 + 2.15, 2.30, 0.02, 0.50, yaw, 0);
            }
            // 前窗与车灯
            Geo.Box(m, L(cx, cy, yaw, 0, -1.02, z0 + 2.15).X, L(cx, cy, yaw, 0, -1.02, z0 + 2.15).Y, z0 + 2.15, 1.9, 0.04, 0.55, yaw, 0);
            for (int i = 0; i < 2; i++)
            {
                double x = (i == 0 ? -1 : 1) * 0.95;
                Geo.Box(m, L(cx, cy, yaw, x, -1.06, z0 + 1.55).X, L(cx, cy, yaw, x, -1.06, z0 + 1.55).Y, z0 + 1.55, 0.22, 0.06, 0.16, yaw, 0);
            }
            // 车顶光伏与设备箱
            Geo.Box(m, cx, cy, z0 + 2.86, 3.1, 1.9, 0.07, yaw, 18);
            Geo.Box(m, cx, cy, z0 + 2.78, 2.6, 1.55, 0.03, yaw, 18);
            Geo.Box(m, L(cx, cy, yaw, 0, 0.55, z0 + 2.75).X, L(cx, cy, yaw, 0, 0.55, z0 + 2.75).Y, z0 + 2.75, 1.2, 0.55, 0.32, yaw, 0);
            // 尾部货箱、机械臂
            Geo.Box(m, L(cx, cy, yaw, 0, 1.45, z0 + 1.35).X, L(cx, cy, yaw, 0, 1.45, z0 + 1.35).Y, z0 + 1.35, 2.2, 0.95, 0.85, yaw, 0);
            XYZ arm0 = L(cx, cy, yaw, 0, -1.02, z0 + 1.40);
            XYZ arm1 = L(cx, cy, yaw, 0, -1.95, z0 + 1.70);
            XYZ arm2 = L(cx, cy, yaw, 0, -2.35, z0 + 1.20);
            Geo.CylBetween(m, arm0, arm1, 0.09, 8, true);
            Geo.CylBetween(m, arm1, arm2, 0.07, 8, true);
            Geo.Box(m, arm2.X, arm2.Y, arm2.Z, 0.28, 0.35, 0.22, yaw, 0);
            // 梯子、扶手、天线
            for (int i = 0; i < 4; i++)
                Geo.Box(m, L(cx, cy, yaw, 1.08, -0.55 + i * 0.28, z0 + 1.1).X, L(cx, cy, yaw, 1.08, -0.55 + i * 0.28, z0 + 1.1).Y, z0 + 1.1, 0.05, 0.22, 0.04, yaw, 0);
            Geo.CylBetween(m, L(cx, cy, yaw, 1.08, -0.75, z0 + 0.6), L(cx, cy, yaw, 1.08, 0.55, z0 + 1.7), 0.025, 6, false);
            Geo.CylBetween(m, L(cx, cy, yaw, -0.9, 1.0, z0 + 2.7), G.Add(L(cx, cy, yaw, -0.9, 1.0, z0 + 2.7), G.P(0, 0, 0.55)), 0.02, 6, false);
            Geo.Sphere(m, G.Add(L(cx, cy, yaw, -0.9, 1.0, z0 + 2.7), G.P(0, 0, 0.55)), 0.05, 6, 4);
            // 轮眉与警示条
            for (int j = 0; j < 3; j++)
                Geo.Box(m, L(cx, cy, yaw, 0, (j - 1) * 1.20, z0 + 1.18).X, L(cx, cy, yaw, 0, (j - 1) * 1.20, z0 + 1.18).Y, z0 + 1.18, 4.0, 0.10, 0.08, yaw, 0);
            Geo.Box(m, L(cx, cy, yaw, 0, -1.03, z0 + 1.05).X, L(cx, cy, yaw, 0, -1.03, z0 + 1.05).Y, z0 + 1.05, 1.2, 0.04, 0.12, yaw, 0);
        }

        // ---------- 小型巡视机器人 ----------
        public static void Robot(Mesh m, double cx, double cy, double z0, double yaw, bool drill)
        {
            Geo.Box(m, cx, cy, z0 + 0.32, 1.15, 0.85, 0.22, yaw, 0);
            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 2; j++)
                {
                    double x = (i == 0 ? -1 : 1) * 0.42;
                    double y = (j == 0 ? -1 : 1) * 0.30;
                    Wheel(m, L(cx, cy, yaw, x, y, z0 + 0.18), 0.19, 0.14, yaw);
                }
            // 桅杆与相机头
            Geo.CylBetween(m, L(cx, cy, yaw, 0, 0.20, z0 + 0.40), L(cx, cy, yaw, 0, 0.20, z0 + 1.35), 0.055, 8, true);
            Geo.Box(m, L(cx, cy, yaw, 0, 0.12, z0 + 1.42).X, L(cx, cy, yaw, 0, 0.12, z0 + 1.42).Y, z0 + 1.42, 0.36, 0.22, 0.16, yaw, 0);
            Geo.CylBetween(m, L(cx, cy, yaw, 0, -0.02, z0 + 1.45), L(cx, cy, yaw, 0, -0.18, z0 + 1.45), 0.05, 8, true);
            // 太阳能板
            Geo.Box(m, L(cx, cy, yaw, 0, 0.20, z0 + 0.52).X, L(cx, cy, yaw, 0, 0.20, z0 + 0.52).Y, z0 + 0.52, 0.95, 0.65, 0.04, yaw, 0);
            // 机械臂
            XYZ s0 = L(cx, cy, yaw, 0, -0.35, z0 + 0.45);
            XYZ s1 = L(cx, cy, yaw, 0.28, -0.72, z0 + 0.80);
            XYZ s2 = L(cx, cy, yaw, 0.10, -0.95, z0 + 0.55);
            Geo.CylBetween(m, s0, s1, 0.045, 6, true);
            Geo.CylBetween(m, s1, s2, 0.035, 6, true);
            Geo.Box(m, s2.X, s2.Y, s2.Z, 0.12, 0.14, 0.10, yaw, 0);
            // 灯、天线、样品筐
            Geo.Box(m, L(cx, cy, yaw, 0, -0.44, z0 + 0.40).X, L(cx, cy, yaw, 0, -0.44, z0 + 0.40).Y, z0 + 0.40, 0.25, 0.03, 0.06, yaw, 0);
            Geo.CylBetween(m, L(cx, cy, yaw, 0.4, 0.35, z0 + 0.4), L(cx, cy, yaw, 0.4, 0.35, z0 + 0.95), 0.015, 5, false);
            Geo.Box(m, L(cx, cy, yaw, -0.45, 0.30, z0 + 0.42).X, L(cx, cy, yaw, -0.45, 0.30, z0 + 0.42).Y, z0 + 0.42, 0.22, 0.28, 0.16, yaw, 0);
            if (drill)
            {
                Geo.CylBetween(m, L(cx, cy, yaw, 0, 0.42, z0 + 0.45), L(cx, cy, yaw, 0, 0.42, z0 + 1.55), 0.04, 8, true);
                Geo.CylBetween(m, L(cx, cy, yaw, 0, 0.42, z0 + 0.45), L(cx, cy, yaw, 0, 0.42, z0 + 0.05), 0.03, 8, true);
                Geo.Box(m, L(cx, cy, yaw, 0, 0.42, z0 + 1.45).X, L(cx, cy, yaw, 0, 0.42, z0 + 1.45).Y, z0 + 1.45, 0.34, 0.30, 0.22, yaw, 0);
            }
        }

        // ---------- 着陆器 ----------
        public static void Lander(Mesh m, double cx, double cy, double z0, double yaw)
        {
            // 四条腿
            for (int i = 0; i < 4; i++)
            {
                double a = 45 + i * 90;
                XYZ hip = L(cx, cy, yaw, 2.3 * Math.Cos(a * G.D2R), 2.3 * Math.Sin(a * G.D2R), z0 + 2.6);
                XYZ foot = L(cx, cy, yaw, 3.9 * Math.Cos(a * G.D2R), 3.9 * Math.Sin(a * G.D2R), z0 + 0.22);
                Geo.CylBetween(m, hip, foot, 0.11, 8, true);
                Geo.CylBetween(m, L(cx, cy, yaw, 1.2 * Math.Cos(a * G.D2R), 1.2 * Math.Sin(a * G.D2R), z0 + 1.7), foot, 0.07, 8, true);
                Geo.CylZ(m, foot.X, foot.Y, z0 + 0.18, z0 + 0.26, 0.42, 12);
            }
            // 下降级：金色隔热筒 + 发动机
            Geo.CylZ(m, cx, cy, z0 + 2.4, z0 + 5.4, 2.55, 28);
            Geo.CylZ(m, cx, cy, z0 + 5.35, z0 + 5.55, 2.45, 28);
            Geo.CylZ(m, cx, cy, z0 + 2.35, z0 + 2.55, 2.65, 28);
            for (int i = 0; i < 8; i++)
            {
                double a = i * 45 * G.D2R;
                Geo.Box(m, cx + 2.56 * Math.Cos(a), cy + 2.56 * Math.Sin(a), z0 + 3.9, 0.05, 1.15, 2.6, a / G.D2R, 0);
            }
            Cone(m, G.P(cx, cy, z0 + 2.42), G.P(cx, cy, z0 + 1.30), 0.72, 1.05, 20);
            Geo.CylZ(m, cx, cy, z0 + 1.25, z0 + 1.45, 0.55, 16);
            // 上升级：白舱 + 窗 + 舱门 + 梯
            Geo.CylZ(m, cx, cy, z0 + 5.5, z0 + 7.8, 2.05, 24);
            Geo.CylZ(m, cx, cy, z0 + 7.75, z0 + 8.15, 1.55, 24);
            Geo.CylZ(m, cx, cy, z0 + 8.10, z0 + 8.30, 0.95, 20, MAT.Metal);
            for (int i = 0; i < 4; i++)
            {
                double a = 30 + i * 90;
                XYZ p = L(cx, cy, yaw, 2.10 * Math.Cos(a * G.D2R), 2.10 * Math.Sin(a * G.D2R), z0 + 6.8);
                Geo.Box(m, p.X, p.Y, p.Z, 0.62, 0.05, 0.42, a, 0);
            }
            XYZ h = L(cx, cy, yaw, 0, -2.10, z0 + 6.55);
            Geo.Box(m, h.X, h.Y, h.Z, 0.82, 0.10, 1.25, yaw, 0);
            for (int i = 0; i < 5; i++)
                Geo.Box(m, L(cx, cy, yaw, 0, -2.35, z0 + 5.95 - i * 0.28).X, L(cx, cy, yaw, 0, -2.35, z0 + 5.95 - i * 0.28).Y, z0 + 5.95 - i * 0.28, 0.55, 0.05, 0.05, yaw, 0);
            // 侧贮箱与金色隔热
            for (int i = 0; i < 4; i++)
            {
                double a = 45 + i * 90;
                XYZ p = L(cx, cy, yaw, 2.55 * Math.Cos(a * G.D2R), 2.55 * Math.Sin(a * G.D2R), z0 + 3.3);
                Geo.Sphere(m, p, 0.55, 12, 8);
            }
            // 顶部天线与光伏
            Geo.CylBetween(m, G.P(cx, cy, z0 + 8.3), G.P(cx, cy, z0 + 9.1), 0.05, 6, true);
            Geo.Box(m, cx, cy, z0 + 9.2, 0.65, 0.65, 0.06, yaw, 0);
            Geo.Box(m, cx, cy, z0 + 9.28, 0.55, 0.55, 0.02, yaw, 0);
            Geo.CylBetween(m, L(cx, cy, yaw, 1.6, 0.2, z0 + 8.0), L(cx, cy, yaw, 1.6, 0.2, z0 + 9.2), 0.03, 6, false);
        }

        // ---------- 太阳能板 ----------
        public static void SolarPanel(Mesh m, double cx, double cy, double z0, double yaw, double w, double h)
        {
            Geo.Box(m, cx, cy, z0 + 0.06, w + 0.6, 1.2, 0.12);
            for (int i = 0; i < 2; i++)
            {
                double x = (i == 0 ? -1 : 1) * w * 0.28;
                Geo.CylZ(m, L(cx, cy, yaw, x, 0, 0).X, L(cx, cy, yaw, x, 0, 0).Y, z0 + 0.12, z0 + 1.65, 0.06, 6);
            }
            Geo.CylBetween(m, L(cx, cy, yaw, -w * 0.42, 0, z0 + 1.65), L(cx, cy, yaw, w * 0.42, 0, z0 + 1.65), 0.05, 6, true);
            XYZ c = L(cx, cy, yaw, 0, 0, z0 + 2.55);
            Geo.Box(m, c.X, c.Y, c.Z, w, h, 0.09, yaw, 34);
            for (int i = 0; i < 2; i++)
                Geo.Box(m, c.X, c.Y, c.Z, w - 0.1, h - 0.1, 0.03, yaw, 34);
            for (int i = 0; i < 4; i++)
            {
                XYZ p = L(cx, cy, yaw, 0, -h / 2 + 0.25 + i * h / 4, z0 + 2.55 - (h / 2 - 0.25 - i * h / 4) * 0.55);
                Geo.Box(m, p.X, p.Y, p.Z, w * 0.9, 0.03, 0.02, yaw, 0);
            }
            // 背面斜撑
            Geo.CylBetween(m, L(cx, cy, yaw, 0, 0.4, z0 + 1.65), L(cx, cy, yaw, 0, 0.30, z0 + 2.35), 0.04, 6, false);
        }

        // ---------- 储罐 ----------
        public static void Tank(Mesh m, double cx, double cy, double z0, double r, double h)
        {
            Geo.CylZ(m, cx, cy, z0 + 0.45, z0 + h, r, 24);
            Geo.Sphere(m, G.P(cx, cy, z0 + 0.45), r, 24, 10);
            Geo.Sphere(m, G.P(cx, cy, z0 + h), r, 24, 10);
            for (int i = 0; i < 3; i++)
                Geo.Torus(m, G.P(cx, cy, z0 + h * (0.30 + i * 0.22)), G.P(0, 0, 1), r + 0.03, 0.035, 24, 6);
            Geo.CylZ(m, cx, cy, z0, z0 + 0.45, r + 0.35, 24, MAT.Concrete);
            // 梯子
            for (int i = 0; i < 8; i++)
                Geo.Box(m, cx + r + 0.16, cy, z0 + 0.55 + i * (h - 0.6) / 7, 0.05, 0.50, 0.04);
            for (int i = 0; i < 2; i++)
                Geo.CylBetween(m, G.P(cx + r + 0.16, cy + (i == 0 ? -0.25 : 0.25), z0 + 0.5),
                    G.P(cx + r + 0.16, cy + (i == 0 ? -0.25 : 0.25), z0 + h - 0.1), 0.025, 6, false);
            // 顶部阀门与侧管
            Geo.CylZ(m, cx + r * 0.35, cy, z0 + h + r, z0 + h + r + 0.5, 0.12, 10);
            Geo.Torus(m, G.P(cx + r * 0.35, cy, z0 + h + r + 0.55), G.P(1, 0, 0), 0.22, 0.04, 12, 6);
            Geo.TubePath(m, new XYZ[] { G.P(cx + r * 0.35, cy, z0 + h + r + 0.55), G.P(cx + r + 0.55, cy, z0 + h + r + 0.55),
                G.P(cx + r + 0.55, cy, z0 + 0.3), G.P(cx + r + 1.2, cy, z0 + 0.3) }, 0.075, 8);
            Geo.Box(m, cx + r + 0.55, cy + 0.2, z0 + h * 0.55, 0.08, 0.22, 0.22, 0, 0);
        }

        // ---------- 通信天线 ----------
        public static void Dish(Mesh m, double cx, double cy, double z0, double yaw, double R)
        {
            Geo.CylZ(m, cx, cy, z0, z0 + 0.35, 1.3, 16, MAT.Concrete);
            Geo.CylZ(m, cx, cy, z0 + 0.35, z0 + 2.6, 0.30, 12);
            Geo.Box(m, cx, cy, z0 + 2.75, 0.9, 0.9, 0.35, yaw, 0);
            XYZ vertex = G.P(cx, cy, z0 + 3.05);
            XYZ d = G.Unit(G.RotZ(G.P(0, -0.72, 0.70), yaw));
            XYZ up = G.P(0, 0, 1);
            XYZ e1 = G.Unit(G.Cross(d, up));
            XYZ e2 = G.Cross(d, e1);
            int n = 24, rings = 6;
            XYZ prevC = vertex;
            for (int k = 1; k <= rings; k++)
            {
                double rad = R * k / rings;
                double dep = 0.55 * (rad / R) * (rad / R);
                XYZ c = G.Add(vertex, G.Mul(d, -dep));
                for (int i = 0; i < n; i++)
                {
                    double a0 = i * 2 * Math.PI / n, a1 = (i + 1) * 2 * Math.PI / n;
                    XYZ p0 = G.Add(c, G.Add(G.Mul(e1, rad * Math.Cos(a0)), G.Mul(e2, rad * Math.Sin(a0))));
                    XYZ p1 = G.Add(c, G.Add(G.Mul(e1, rad * Math.Cos(a1)), G.Mul(e2, rad * Math.Sin(a1))));
                    if (k == 1) m.Tri(vertex, p0, p1);
                    else
                    {
                        double rr = R * (k - 1) / rings;
                        double dd = 0.55 * (rr / R) * (rr / R);
                        XYZ cp = G.Add(vertex, G.Mul(d, -dd));
                        XYZ q0 = G.Add(cp, G.Add(G.Mul(e1, rr * Math.Cos(a0)), G.Mul(e2, rr * Math.Sin(a0))));
                        XYZ q1 = G.Add(cp, G.Add(G.Mul(e1, rr * Math.Cos(a1)), G.Mul(e2, rr * Math.Sin(a1))));
                        m.Quad(q0, q1, p1, p0);
                    }
                }
                if (k == rings)
                {
                    Geo.Torus(m, c, d, rad, 0.06, n, 6);
                    // 三脚架与馈源
                    XYZ focus = G.Add(vertex, G.Mul(d, 1.9));
                    for (int t = 0; t < 3; t++)
                    {
                        double a = t * 120 * G.D2R;
                        XYZ rim = G.Add(c, G.Add(G.Mul(e1, rad * Math.Cos(a)), G.Mul(e2, rad * Math.Sin(a))));
                        Geo.CylBetween(m, rim, focus, 0.035, 5, false);
                    }
                    Geo.CylZ(m, vertex.X, vertex.Y, vertex.Z, focus.Z, 0.10, 10);
                }
            }
            Geo.Box(m, cx, cy, z0 + 2.2, 0.9, 0.15, 0.5, yaw, 0);
        }

        // ---------- 集装箱 ----------
        public static void Container(Mesh m, double cx, double cy, double z0, double yaw, double len)
        {
            Geo.Box(m, cx, cy, z0 + 1.35, len, 2.44, 2.60, yaw, 0);
            for (int i = 0; i < 9; i++)
            {
                double x = -len / 2 + 0.35 + i * (len - 0.7) / 8;
                Geo.Box(m, L(cx, cy, yaw, x, -1.23, z0 + 1.35).X, L(cx, cy, yaw, x, -1.23, z0 + 1.35).Y, z0 + 1.35, 0.07, 0.04, 2.45, yaw, 0);
            }
            Geo.Box(m, L(cx, cy, yaw, len / 2 + 0.03, 0, z0 + 1.35).X, L(cx, cy, yaw, len / 2 + 0.03, 0, z0 + 1.35).Y, z0 + 1.35, 0.05, 2.30, 2.45, yaw, 0);
            for (int i = 0; i < 2; i++)
                Geo.Box(m, L(cx, cy, yaw, len / 2 + 0.06, (i == 0 ? -0.5 : 0.5), z0 + 1.35).X, L(cx, cy, yaw, len / 2 + 0.06, (i == 0 ? -0.5 : 0.5), z0 + 1.35).Y, z0 + 1.35, 0.03, 0.05, 2.0, yaw, 0);
            Geo.Box(m, L(cx, cy, yaw, 0, -1.25, z0 + 1.80).X, L(cx, cy, yaw, 0, -1.25, z0 + 1.80).Y, z0 + 1.80, 1.8, 0.02, 0.45, yaw, 0, MAT.White);
            for (int i = 0; i < 4; i++)
                Geo.Box(m, L(cx, cy, yaw, -len / 2 + 0.3 + i * (len - 0.6) / 3, 0, z0 + 0.02).X, L(cx, cy, yaw, -len / 2 + 0.3 + i * (len - 0.6) / 3, 0, z0 + 0.02).Y, z0 + 0.02, 0.5, 2.4, 0.10, yaw, 0);
        }

        // ---------- 打印龙门与建筑打印机 ----------
        public static void Printer(Mesh m, double cx, double cy, double z0, double yaw, double span, double len)
        {
            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 2; j++)
                {
                    double x = (i == 0 ? -1 : 1) * span / 2, y = (j == 0 ? -1 : 1) * len / 2;
                    Geo.Box(m, L(cx, cy, yaw, x, y, z0 + 3.0).X, L(cx, cy, yaw, x, y, z0 + 3.0).Y, z0 + 3.0, 0.35, 0.35, 6.0, yaw, 0);
                }
            for (int i = 0; i < 2; i++)
            {
                double y = (i == 0 ? -1 : 1) * len / 2;
                Geo.Box(m, L(cx, cy, yaw, 0, y, z0 + 6.0).X, L(cx, cy, yaw, 0, y, z0 + 6.0).Y, z0 + 6.0, span + 0.4, 0.30, 0.30, yaw, 0);
            }
            Geo.Box(m, L(cx, cy, yaw, 0, 0, z0 + 6.15).X, L(cx, cy, yaw, 0, 0, z0 + 6.15).Y, z0 + 6.15, span + 0.4, 0.25, 0.35, yaw, 0);
            // 打印头
            Geo.Box(m, L(cx, cy, yaw, 0, 0, z0 + 5.55).X, L(cx, cy, yaw, 0, 0, z0 + 5.55).Y, z0 + 5.55, 0.75, 0.55, 0.55, yaw, 0);
            Geo.CylZ(m, L(cx, cy, yaw, 0, 0, z0 + 5.25).X, L(cx, cy, yaw, 0, 0, z0 + 5.25).Y, z0 + 4.9, z0 + 5.25, 0.10, 10);
            Geo.CylZ(m, L(cx, cy, yaw, 0, 0, z0 + 4.85).X, L(cx, cy, yaw, 0, 0, z0 + 4.85).Y, z0 + 4.80, z0 + 4.85, 0.06, 10);
            // 打印中的弧形墙体（层纹）
            int layers = 26;
            for (int k = 0; k < layers; k++)
            {
                double z = z0 + 0.06 + k * 0.11;
                double rad = 1.65;
                for (int s = 0; s < 30; s++)
                {
                    double a0 = -60 + s * 4, a1 = a0 + 4.2;
                    XYZ p0 = L(cx, cy, yaw, rad * Math.Cos(a0 * G.D2R), rad * Math.Sin(a0 * G.D2R), z);
                    XYZ p1 = L(cx, cy, yaw, rad * Math.Cos(a1 * G.D2R), rad * Math.Sin(a1 * G.D2R), z);
                    Geo.CylBetween(m, p0, p1, 0.075, 5, false);
                }
            }
            // 料斗、传送带、控制柜
            Geo.CylZ(m, L(cx, cy, yaw, span / 2 - 0.8, len / 2 - 0.4, z0).X, L(cx, cy, yaw, span / 2 - 0.8, len / 2 - 0.4, z0).Y, z0 + 3.0, z0 + 4.4, 0.75, 14, MAT.Metal);
            Cone(m, G.P(L(cx, cy, yaw, span / 2 - 0.8, len / 2 - 0.4, z0 + 2.2).X, L(cx, cy, yaw, span / 2 - 0.8, len / 2 - 0.4, z0 + 2.2).Y, z0 + 3.2),
                G.P(L(cx, cy, yaw, span / 2 - 0.8, len / 2 - 0.4, z0 + 2.2).X, L(cx, cy, yaw, span / 2 - 0.8, len / 2 - 0.4, z0 + 2.2).Y, z0 + 2.2), 0.75, 0.15, 14);
            Geo.Box(m, L(cx, cy, yaw, -span / 2 + 0.6, len / 2 - 0.3, z0 + 0.9).X, L(cx, cy, yaw, -span / 2 + 0.6, len / 2 - 0.3, z0 + 0.9).Y, z0 + 0.9, 1.2, 0.5, 1.8, yaw, 0);
            Geo.Box(m, L(cx, cy, yaw, -span / 2 + 0.6, len / 2 - 0.56, z0 + 1.2).X, L(cx, cy, yaw, -span / 2 + 0.6, len / 2 - 0.56, z0 + 1.2).Y, z0 + 1.2, 0.6, 0.03, 0.4, yaw, 0, MAT.Screen);
        }

        // ---------- 通信塔 ----------
        public static void Tower(Mesh m, double cx, double cy, double z0, double h)
        {
            int seg = 5;
            for (int i = 0; i < 4; i++)
            {
                double a = 45 + i * 90;
                XYZ b0 = G.P(cx + 2.0 * Math.Cos(a * G.D2R), cy + 2.0 * Math.Sin(a * G.D2R), z0);
                XYZ b1 = G.P(cx + 0.55 * Math.Cos(a * G.D2R), cy + 0.55 * Math.Sin(a * G.D2R), z0 + h);
                Geo.CylBetween(m, b0, b1, 0.06, 6, false);
                for (int s = 0; s < seg; s++)
                {
                    double t0 = (double)s / seg, t1 = (double)(s + 1) / seg;
                    XYZ p0 = G.Add(b0, G.Mul(G.Sub(b1, b0), t0));
                    XYZ p1 = G.Add(b0, G.Mul(G.Sub(b1, b0), t1));
                    Geo.CylBetween(m, p0, p1, 0.05, 6, false);
                }
            }
            for (int s = 0; s < 6; s++)
            {
                double t0 = (double)s / 6, t1 = (double)(s + 1) / 6;
                for (int i = 0; i < 4; i++)
                {
                    double a0 = 45 + i * 90, a1 = 45 + (i + 1) * 90;
                    double r0 = 2.0 + (0.55 - 2.0) * t0, r1 = 2.0 + (0.55 - 2.0) * t1;
                    XYZ p0 = G.P(cx + r0 * Math.Cos(a0 * G.D2R), cy + r0 * Math.Sin(a0 * G.D2R), z0 + t0 * h);
                    XYZ p1 = G.P(cx + r1 * Math.Cos(a1 * G.D2R), cy + r1 * Math.Sin(a1 * G.D2R), z0 + t1 * h);
                    Geo.CylBetween(m, p0, p1, 0.025, 4, false);
                }
            }
            Geo.CylZ(m, cx, cy, z0 + h, z0 + h + 0.9, 0.08, 8);
            Geo.Sphere(m, G.P(cx, cy, z0 + h + 0.95), 0.16, 8, 5);
            for (int i = 0; i < 3; i++)
                Geo.Box(m, cx, cy, z0 + h * (0.55 + i * 0.12), 1.2, 1.2, 0.12, 0, 0, MAT.Metal);
            Geo.Box(m, cx, cy, z0 + h * 0.72, 2.4, 0.12, 0.55, 20, 0);
        }

        // ---------- 着陆坪 ----------
        public static void LandingPad(Mesh m, double cx, double cy, double z0, double r)
        {
            Geo.CylZ(m, cx, cy, z0 - 0.25, z0 + 0.02, r, 48, MAT.Pad);
            Geo.RingZ(m, cx, cy, z0 + 0.02, z0 + 0.04, r - 1.2, r - 0.6, 48);
            Geo.RingZ(m, cx, cy, z0 + 0.02, z0 + 0.04, r * 0.35, r * 0.35 + 0.35, 48);
            for (int i = 0; i < 8; i++)
            {
                double a = i * 45;
                XYZ p = G.P(cx + (r - 3.0) * Math.Cos(a * G.D2R), cy + (r - 3.0) * Math.Sin(a * G.D2R), z0 + 0.05);
                Geo.Box(m, p.X, p.Y, p.Z, 1.6, 0.35, 0.05, a + 90, 0, MAT.Yellow);
            }
            for (int i = 0; i < 12; i++)
            {
                double a = i * 30;
                XYZ p = G.P(cx + (r + 0.8) * Math.Cos(a * G.D2R), cy + (r + 0.8) * Math.Sin(a * G.D2R), z0 + 0.35);
                Geo.CylZ(m, p.X, p.Y, z0, z0 + 0.4, 0.10, 6, MAT.Metal);
                Geo.Sphere(m, G.P(p.X, p.Y, z0 + 0.42), 0.12, 6, 4, MAT.GlowCyan);
            }
            // 中心 H 标记
            Geo.Box(m, cx - 1.0, cy, z0 + 0.05, 0.4, 3.0, 0.04, 0, 0, MAT.White);
            Geo.Box(m, cx + 1.0, cy, z0 + 0.05, 0.4, 3.0, 0.04, 0, 0, MAT.White);
            Geo.Box(m, cx, cy, z0 + 0.05, 1.6, 0.4, 0.04, 0, 0, MAT.White);
        }

        // ---------- 旗帜 ----------
        public static void Flag(Mesh m, double cx, double cy, double z0)
        {
            Geo.CylZ(m, cx, cy, z0, z0 + 4.0, 0.04, 6, MAT.Metal);
            Geo.Box(m, cx + 0.65, cy, z0 + 3.55, 1.15, 0.03, 0.70, 0, 0, MAT.Red);
            Geo.Box(m, cx + 0.65, cy, z0 + 3.55, 1.15, 0.035, 0.23, 0, 0, MAT.Yellow);
        }
    }
}
