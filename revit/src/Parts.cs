using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace LunarBIM
{
    // 家具与舱内小物件：全部以“米”为单位，z0 为所在地面标高
    public static class Parts
    {
        static readonly Random R = new Random(20261213);
        static readonly ElementId[] BOOKS = { MAT.Photo1, MAT.Photo2, MAT.Photo3, MAT.Photo4, MAT.Orange, MAT.FabricTeal, MAT.White };

        public static XYZ L(double cx, double cy, double yaw, double x, double y)
        {
            return G.Add(G.P(cx, cy, 0), G.RotZ(G.P(x, y, 0), yaw));
        }

        static void B(Mesh m, double cx, double cy, double yaw, double x, double y, double z, double dx, double dy, double dz, ElementId mat = null)
        {
            XYZ p = L(cx, cy, yaw, x, y);
            Geo.Box(m, p.X, p.Y, z, dx, dy, dz, yaw, 0, mat);
        }

        static void Leg(Mesh m, double cx, double cy, double yaw, double x, double y, double z0, double z1, double r)
        {
            XYZ p = L(cx, cy, yaw, x, y);
            Geo.CylZ(m, p.X, p.Y, z0, z1, r, 6);
        }

        // ---------- 桌、椅、凳 ----------
        public static void Table(Mesh m, double cx, double cy, double z0, double w, double d, double h, double yaw)
        {
            B(m, cx, cy, yaw, 0, 0, z0 + h, w, d, 0.07);
            B(m, cx, cy, yaw, 0, 0, z0 + h - 0.08, w - 0.2, d - 0.2, 0.05);
            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 2; j++)
                {
                    double x = (i == 0 ? -1 : 1) * (w / 2 - 0.09);
                    double y = (j == 0 ? -1 : 1) * (d / 2 - 0.09);
                    Leg(m, cx, cy, yaw, x, y, z0, z0 + h, 0.035);
                }
        }

        public static void Chair(Mesh m, double cx, double cy, double z0, double yaw, ElementId fabric)
        {
            B(m, cx, cy, yaw, 0, 0, z0 + 0.45, 0.46, 0.46, 0.07);
            B(m, cx, cy, yaw, 0, 0.20, z0 + 0.70, 0.46, 0.07, 0.48);
            B(m, cx, cy, yaw, 0, 0.17, z0 + 0.52, 0.40, 0.03, 0.30);
            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 2; j++)
                {
                    double x = (i == 0 ? -1 : 1) * 0.18;
                    double y = (j == 0 ? -1 : 1) * 0.18;
                    Leg(m, cx, cy, yaw, x, y, z0, z0 + 0.42, 0.02);
                }
        }

        public static void Chair(Mesh m, double cx, double cy, double z0, double yaw)
        {
            Chair(m, cx, cy, z0, yaw, MAT.FabricBlue);
        }

        public static void Stool(Mesh m, double cx, double cy, double z0, double yaw)
        {
            XYZ p = G.P(cx, cy, 0);
            Geo.CylZ(m, cx, cy, z0 + 0.62, z0 + 0.68, 0.19, 12);
            for (int i = 0; i < 3; i++)
            {
                double a = i * 120 * G.D2R + yaw * G.D2R;
                Geo.CylBetween(m, G.P(cx + 0.14 * Math.Cos(a), cy + 0.14 * Math.Sin(a), z0 + 0.62),
                    G.P(cx + 0.22 * Math.Cos(a), cy + 0.22 * Math.Sin(a), z0), 0.022, 5, false);
            }
        }

        public static void Sofa(Mesh m, double cx, double cy, double z0, double w, double yaw, ElementId mat)
        {
            double d = 0.95;
            B(m, cx, cy, yaw, 0, 0, z0 + 0.22, w, d, 0.44);
            B(m, cx, cy, yaw, 0, d / 2 - 0.10, z0 + 0.62, w, 0.20, 0.80);
            B(m, cx, cy, yaw, -w / 2 + 0.08, 0, z0 + 0.42, 0.16, d, 0.55);
            B(m, cx, cy, yaw, w / 2 - 0.08, 0, z0 + 0.42, 0.16, d, 0.55);
            int n = w > 2.0 ? 3 : 2;
            for (int i = 0; i < n; i++)
            {
                double x = -w / 2 + w * (i + 0.5) / n;
                B(m, cx, cy, yaw, x, -0.04, z0 + 0.50, w / n - 0.10, d - 0.30, 0.16);
                B(m, cx, cy, yaw, x, 0.10, z0 + 0.82, w / n - 0.12, 0.16, 0.34);
            }
        }

        public static void CoffeeTable(Mesh m, double cx, double cy, double z0, double w, double d, double yaw)
        {
            B(m, cx, cy, yaw, 0, 0, z0 + 0.38, w, d, 0.05);
            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 2; j++)
                    Leg(m, cx, cy, yaw, (i == 0 ? -1 : 1) * (w / 2 - 0.08), (j == 0 ? -1 : 1) * (d / 2 - 0.08), z0, z0 + 0.36, 0.025);
        }

        public static void Bed(Mesh m, double cx, double cy, double z0, double yaw, ElementId blanket)
        {
            double w = 1.05, l = 2.05;
            B(m, cx, cy, yaw, 0, 0, z0 + 0.28, w, l, 0.32);
            B(m, cx, cy, yaw, 0, 0, z0 + 0.47, w - 0.10, l - 0.10, 0.18);
            B(m, cx, cy, yaw, 0, -l / 2 + 0.28, z0 + 0.60, w - 0.24, 0.38, 0.12);
            B(m, cx, cy, yaw, 0, 0.18, z0 + 0.57, w - 0.08, l - 0.75, 0.07);
            // 床头板与两侧小灯
            B(m, cx, cy, yaw, 0, -l / 2 - 0.03, z0 + 0.55, w + 0.12, 0.08, 1.1);
            B(m, cx, cy, yaw, w / 2 - 0.06, -l / 2 + 0.20, z0 + 0.95, 0.10, 0.10, 0.10);
            B(m, cx, cy, yaw, -w / 2 + 0.06, -l / 2 + 0.20, z0 + 0.95, 0.10, 0.10, 0.10);
        }

        public static void Locker(Mesh m, double cx, double cy, double z0, double yaw, ElementId body, int count)
        {
            double w = 0.52, d = 0.55, h = 1.95;
            for (int i = 0; i < count; i++)
            {
                double x = (i - (count - 1) / 2.0) * (w + 0.02);
                B(m, cx, cy, yaw, x, 0, z0 + h / 2, w, d, h);
                B(m, cx, cy, yaw, x, -d / 2 - 0.01, z0 + h / 2, w - 0.06, 0.03, h - 0.10);
                B(m, cx, cy, yaw, x, -d / 2 - 0.03, z0 + 1.10, 0.035, 0.04, 0.22);
                for (int k = 0; k < 4; k++)
                    B(m, cx, cy, yaw, x, -d / 2 - 0.03, z0 + 1.55 + k * 0.07, w - 0.16, 0.02, 0.015);
                B(m, cx, cy, yaw, x, -d / 2 - 0.04, z0 + 0.22, w - 0.16, 0.015, 0.10);
            }
        }

        public static void Shelf(Mesh m, double cx, double cy, double z0, double w, double d, double h, double yaw, bool books)
        {
            B(m, cx, cy, yaw, -w / 2 + 0.02, 0, z0 + h / 2, 0.04, d, h);
            B(m, cx, cy, yaw, w / 2 - 0.02, 0, z0 + h / 2, 0.04, d, h);
            B(m, cx, cy, yaw, 0, d / 2 - 0.02, z0 + h / 2, w, 0.04, h);
            int n = 4;
            for (int i = 0; i <= n; i++)
                B(m, cx, cy, yaw, 0, 0, z0 + i * h / n, w, d, 0.035);
            if (!books) return;
            for (int s = 0; s < n; s++)
            {
                double z = z0 + s * h / n + 0.02;
                double x = -w / 2 + 0.10;
                while (x < w / 2 - 0.12)
                {
                    double bw = 0.03 + R.NextDouble() * 0.035;
                    double bh = 0.22 + R.NextDouble() * 0.12;
                    ElementId c = BOOKS[R.Next(BOOKS.Length)];
                    B(m, cx, cy, yaw, x + bw / 2, 0.03, z + bh / 2, bw, d * 0.62, bh);
                    x += bw + 0.006;
                }
            }
        }

        public static void Screen(Mesh m, double cx, double cy, double z0, double w, double h, double yaw, bool stand)
        {
            B(m, cx, cy, yaw, 0, 0, z0 + h / 2 + (stand ? 1.0 : 0.0), w, 0.06, h);
            B(m, cx, cy, yaw, 0, -0.04, z0 + h / 2 + (stand ? 1.0 : 0.0), w - 0.08, 0.02, h - 0.08);
            double zc = z0 + h / 2 + (stand ? 1.0 : 0.0);
            B(m, cx, cy, yaw, 0, -0.055, zc + h / 2 - 0.04, w - 0.12, 0.02, 0.03);
            if (stand)
            {
                B(m, cx, cy, yaw, 0, 0.02, z0 + 0.52, 0.09, 0.09, 0.95);
                B(m, cx, cy, yaw, 0, 0, z0 + 0.04, 0.65, 0.45, 0.08);
            }
        }

        public static void Console(Mesh m, double cx, double cy, double z0, double yaw)
        {
            B(m, cx, cy, yaw, 0, 0, z0 + 0.78, 2.4, 0.85, 0.09);
            B(m, cx, cy, yaw, 0, 0, z0 + 0.40, 2.2, 0.10, 0.75);
            for (int i = 0; i < 3; i++)
            {
                double x = (i - 1) * 0.75;
                B(m, cx, cy, yaw, x, 0.05, z0 + 1.32, 0.68, 0.06, 0.48);
                B(m, cx, cy, yaw, x, 0.01, z0 + 1.32, 0.60, 0.03, 0.40);
                B(m, cx, cy, yaw, x, -0.22, z0 + 0.86, 0.50, 0.14, 0.03);
                B(m, cx, cy, yaw, x, 0.02, z0 + 0.30, 0.06, 0.06, 0.55);
            }
            B(m, cx, cy, yaw, 0, -0.42, z0 + 0.90, 0.45, 0.02, 0.03);
        }

        public static void Plant(Mesh m, double cx, double cy, double z0, double scale)
        {
            Geo.CylZ(m, cx, cy, z0, z0 + 0.38 * scale, 0.20 * scale, 12);
            Geo.CylZ(m, cx, cy, z0 + 0.30 * scale, z0 + 0.40 * scale, 0.18 * scale, 12);
            Geo.CylZ(m, cx, cy, z0 + 0.38 * scale, z0 + 0.42 * scale, 0.17 * scale, 12);
            int n = 7;
            for (int i = 0; i < n; i++)
            {
                double a = i * 360.0 / n + 11;
                double r = (0.10 + R.NextDouble() * 0.22) * scale;
                double h = (0.45 + R.NextDouble() * 0.55) * scale;
                XYZ p = G.P(cx + r * Math.Cos(a * G.D2R), cy + r * Math.Sin(a * G.D2R), z0 + 0.42 * scale + h / 2);
                Geo.Box(m, p.X, p.Y, p.Z, 0.22 * scale, 0.05 * scale, h, a, 35);
                XYZ q = G.P(cx + (r + 0.10) * Math.Cos(a * G.D2R), cy + (r + 0.10) * Math.Sin(a * G.D2R), z0 + 0.42 * scale + h);
                Geo.Box(m, q.X, q.Y, q.Z, 0.16 * scale, 0.04 * scale, 0.16 * scale, a, 15);
            }
        }

        public static void Rug(Mesh m, double cx, double cy, double z0, double w, double d, double yaw, ElementId mat)
        {
            B(m, cx, cy, yaw, 0, 0, z0 + 0.012, w, d, 0.02);
        }

        // ---------- 厨房、卫浴 ----------
        public static void Kitchen(Mesh m, double cx, double cy, double z0, double len, double yaw)
        {
            B(m, cx, cy, yaw, 0, 0, z0 + 0.46, len, 0.65, 0.92);
            B(m, cx, cy, yaw, 0, -0.02, z0 + 0.94, len, 0.68, 0.06);
            B(m, cx, cy, yaw, 0, 0.26, z0 + 1.75, len, 0.34, 0.70);
            // 水槽
            B(m, cx, cy, yaw, -len / 2 + 0.55, -0.05, z0 + 0.97, 0.52, 0.40, 0.03, MAT.DarkMetal);
            Geo.CylBetween(m, L(cx, cy, yaw, -len / 2 + 0.55, 0.28), G.Add(L(cx, cy, yaw, -len / 2 + 0.55, 0.28), G.P(0, 0, 0.30)), 0.02, 6, false);
            // 灶台四眼与旋钮
            for (int i = 0; i < 4; i++)
            {
                double x = len / 2 - 1.0 + (i % 2) * 0.45;
                double y = (i / 2) * 0.34 - 0.17;
                Geo.CylZ(m, L(cx, cy, yaw, x, y).X, L(cx, cy, yaw, x, y).Y, z0 + 0.97, z0 + 0.99, 0.13, 12);
            }
            for (int i = 0; i < 4; i++)
                B(m, cx, cy, yaw, len / 2 - 1.0 + i * 0.14, -0.30, z0 + 0.72, 0.08, 0.03, 0.03);
            // 冰箱
            B(m, cx, cy, yaw, len / 2 + 0.47, 0, z0 + 1.05, 0.85, 0.75, 2.10);
            B(m, cx, cy, yaw, len / 2 + 0.47, -0.38, z0 + 1.40, 0.78, 0.03, 1.10);
            B(m, cx, cy, yaw, len / 2 + 0.47, -0.40, z0 + 1.10, 0.03, 0.04, 0.30);
        }

        public static void Toilet(Mesh m, double cx, double cy, double z0, double yaw)
        {
            B(m, cx, cy, yaw, 0, 0.20, z0 + 0.60, 0.44, 0.20, 0.72);
            Geo.CylZ(m, cx, cy, z0 + 0.28, z0 + 0.42, 0.22, 12);
            B(m, cx, cy, yaw, 0, 0, z0 + 0.44, 0.40, 0.52, 0.06);
            B(m, cx, cy, yaw, 0, -0.02, z0 + 0.20, 0.26, 0.34, 0.26);
        }

        public static void Shower(Mesh m, double cx, double cy, double z0, double yaw)
        {
            B(m, cx, cy, yaw, 0, 0, z0 + 0.06, 1.0, 1.0, 0.12);
            B(m, cx, cy, yaw, 0, -0.50, z0 + 1.10, 1.0, 0.03, 2.0, MAT.Glass);
            B(m, cx, cy, yaw, 0.50, 0, z0 + 1.10, 0.03, 1.0, 2.0, MAT.Glass);
            B(m, cx, cy, yaw, -0.50, 0, z0 + 1.10, 0.03, 1.0, 2.0, MAT.Glass);
            Geo.CylBetween(m, L(cx, cy, yaw, 0, 0.44), G.Add(L(cx, cy, yaw, 0, 0.44), G.P(0, 0, 1.9)), 0.02, 6, false);
            Geo.CylBetween(m, L(cx, cy, yaw, 0, 0.44), G.Add(L(cx, cy, yaw, 0, 0.44), G.P(0, -0.5, 2.0)), 0.02, 6, false);
            Geo.CylZ(m, L(cx, cy, yaw, 0, -0.10).X, L(cx, cy, yaw, 0, -0.10).Y, z0 + 2.0, z0 + 2.04, 0.10, 12);
            B(m, cx, cy, yaw, 0, 0.40, z0 + 2.06, 0.30, 0.20, 0.06);
        }

        public static void Mirror(Mesh m, double cx, double cy, double z0, double w, double h, double yaw)
        {
            B(m, cx, cy, yaw, 0, 0, z0 + h / 2 + 0.9, w + 0.06, 0.03, h + 0.06);
            B(m, cx, cy, yaw, 0, -0.025, z0 + h / 2 + 0.9, w, 0.01, h);
        }

        // ---------- 娱乐与健身 ----------
        public static void Treadmill(Mesh m, double cx, double cy, double z0, double yaw)
        {
            B(m, cx, cy, yaw, 0, 0, z0 + 0.18, 0.85, 2.0, 0.16);
            B(m, cx, cy, yaw, 0, 0.10, z0 + 0.27, 0.70, 1.55, 0.03, MAT.Black);
            B(m, cx, cy, yaw, 0, -0.92, z0 + 0.75, 0.10, 0.10, 1.10);
            B(m, cx, cy, yaw, 0, -0.86, z0 + 1.32, 0.90, 0.06, 0.55);
            B(m, cx, cy, yaw, 0, -0.89, z0 + 1.35, 0.60, 0.03, 0.30);
            B(m, cx, cy, yaw, 0, -0.95, z0 + 1.05, 0.90, 0.06, 0.06);
        }

        public static void GymBike(Mesh m, double cx, double cy, double z0, double yaw)
        {
            B(m, cx, cy, yaw, 0, 0, z0 + 0.18, 0.32, 1.35, 0.12);
            B(m, cx, cy, yaw, 0, 0.20, z0 + 0.55, 0.32, 0.32, 0.35);
            B(m, cx, cy, yaw, 0, -0.35, z0 + 0.85, 0.40, 0.40, 0.42);
            Geo.CylZ(m, L(cx, cy, yaw, 0, -0.20).X, L(cx, cy, yaw, 0, -0.20).Y, z0 + 0.45, z0 + 0.95, 0.34, 20, MAT.Metal);
            B(m, cx, cy, yaw, 0, 0.52, z0 + 0.92, 0.34, 0.22, 0.10);
            Geo.CylBetween(m, L(cx, cy, yaw, 0, 0.52), G.Add(L(cx, cy, yaw, 0, 0.52), G.P(0, 0, 0.55)), 0.03, 6, false);
            B(m, cx, cy, yaw, 0, 0.52, z0 + 1.50, 0.55, 0.08, 0.08);
        }

        public static void WeightRack(Mesh m, double cx, double cy, double z0, double yaw)
        {
            B(m, cx, cy, yaw, 0, 0, z0 + 0.95, 2.2, 0.55, 0.06);
            B(m, cx, cy, yaw, 0, 0, z0 + 0.45, 2.2, 0.55, 0.06);
            B(m, cx, cy, yaw, -1.05, 0, z0 + 0.70, 0.08, 0.55, 1.40);
            B(m, cx, cy, yaw, 1.05, 0, z0 + 0.70, 0.08, 0.55, 1.40);
            for (int i = 0; i < 6; i++)
            {
                double x = -0.85 + i * 0.34;
                Geo.CylZ(m, L(cx, cy, yaw, x, 0).X, L(cx, cy, yaw, x, 0).Y, z0 + 0.48, z0 + 0.54, 0.20, 14, MAT.DarkMetal);
                Geo.CylZ(m, L(cx, cy, yaw, x, 0).X, L(cx, cy, yaw, x, 0).Y, z0 + 0.95, z0 + 1.01, 0.17, 14, MAT.DarkMetal);
            }
            B(m, cx, cy, yaw, 0, -0.55, z0 + 0.40, 1.8, 0.40, 0.08);
            B(m, cx, cy, yaw, 0, -0.55, z0 + 0.20, 0.10, 0.10, 0.40);
        }

        public static void Telescope(Mesh m, double cx, double cy, double z0, double yaw)
        {
            for (int i = 0; i < 3; i++)
            {
                double a = i * 120 * G.D2R;
                Geo.CylBetween(m, G.P(cx, cy, z0 + 1.1), G.P(cx + 0.55 * Math.Cos(a), cy + 0.55 * Math.Sin(a), z0), 0.025, 6, false);
            }
            XYZ c = G.P(cx, cy, z0 + 1.18);
            XYZ dir = G.RotZ(G.P(0, 0, 1), 0);
            XYZ d = G.RotZ(G.P(0.45, -0.55, 0.70), yaw);
            Geo.CylBetween(m, G.Sub(c, G.Mul(d, 0.55)), G.Add(c, G.Mul(d, 0.55)), 0.11, 16, true);
            Geo.CylBetween(m, G.Add(c, G.Mul(d, 0.55)), G.Add(c, G.Mul(d, 0.72)), 0.09, 16, true);
            Geo.Sphere(m, c, 0.13, 10, 6);
        }

        // ---------- 宇航服 ----------
        public static void Suit(Mesh m, double cx, double cy, double z0, double yaw)
        {
            XYZ hip = L(cx, cy, yaw, 0, 0);
            // 立架与底盘
            Geo.CylZ(m, cx, cy, z0, z0 + 0.04, 0.46, 16);
            Geo.CylBetween(m, G.P(cx, cy, z0 + 0.04), G.P(cx, cy, z0 + 1.30), 0.035, 6, false);
            // 腿与靴
            for (int i = 0; i < 2; i++)
            {
                double s = (i == 0 ? -1 : 1);
                XYZ h = L(cx, cy, yaw, s * 0.14, 0);
                XYZ k = L(cx, cy, yaw, s * 0.15, -0.04);
                Geo.Capsule(m, G.P(h.X, h.Y, z0 + 1.00), G.P(k.X, k.Y, z0 + 0.55), 0.105, 10);
                Geo.CylBetween(m, G.P(k.X, k.Y, z0 + 0.55), G.P(k.X, k.Y, z0 + 0.16), 0.095, 10, true);
                B(m, cx, cy, yaw, s * 0.15, -0.07, z0 + 0.09, 0.20, 0.34, 0.18);
                B(m, cx, cy, yaw, s * 0.15, -0.07, z0 + 0.055, 0.21, 0.35, 0.05, MAT.DarkMetal);
                // 膝部加强
                B(m, cx, cy, yaw, s * 0.15, -0.10, z0 + 0.58, 0.15, 0.06, 0.16, MAT.Orange);
            }
            // 躯干
            B(m, cx, cy, yaw, 0, 0, z0 + 1.28, 0.46, 0.30, 0.62);
            B(m, cx, cy, yaw, 0, -0.16, z0 + 1.30, 0.30, 0.045, 0.20, MAT.Orange);
            B(m, cx, cy, yaw, 0, -0.17, z0 + 1.36, 0.10, 0.03, 0.04, MAT.White);
            // 背包
            B(m, cx, cy, yaw, 0, 0.21, z0 + 1.30, 0.40, 0.24, 0.66, MAT.ShellWarm);
            B(m, cx, cy, yaw, 0, 0.34, z0 + 1.34, 0.26, 0.03, 0.30, MAT.DarkMetal);
            // 肩、臂、手套
            for (int i = 0; i < 2; i++)
            {
                double s = (i == 0 ? -1 : 1);
                Geo.Sphere(m, L(cx, cy, yaw, s * 0.25, 0).X == 0 ? G.P(cx, cy, z0 + 1.50) : G.P(L(cx, cy, yaw, s * 0.25, 0).X, L(cx, cy, yaw, s * 0.25, 0).Y, z0 + 1.50), 0.10, 10, 6);
                XYZ sh = G.P(L(cx, cy, yaw, s * 0.26, 0).X, L(cx, cy, yaw, s * 0.26, 0).Y, z0 + 1.46);
                XYZ el = G.P(L(cx, cy, yaw, s * 0.34, -0.02).X, L(cx, cy, yaw, s * 0.34, -0.02).Y, z0 + 1.18);
                XYZ wr = G.P(L(cx, cy, yaw, s * 0.36, -0.10).X, L(cx, cy, yaw, s * 0.36, -0.10).Y, z0 + 0.98);
                Geo.Capsule(m, sh, el, 0.085, 10);
                Geo.Capsule(m, el, wr, 0.075, 10);
                B(m, cx, cy, yaw, s * 0.36, -0.15, z0 + 0.94, 0.13, 0.18, 0.13, MAT.FabricOrange);
                B(m, cx, cy, yaw, s * 0.34, -0.02, z0 + 1.17, 0.10, 0.06, 0.08, MAT.Orange);
            }
            // 头盔与面罩
            Geo.Sphere(m, G.P(L(cx, cy, yaw, 0, 0).X, L(cx, cy, yaw, 0, 0).Y, z0 + 1.72), 0.20, 16, 10);
            B(m, cx, cy, yaw, 0, -0.17, z0 + 1.73, 0.27, 0.06, 0.20, MAT.Visor);
            B(m, cx, cy, yaw, 0, -0.21, z0 + 1.73, 0.20, 0.02, 0.14, MAT.Glass);
            B(m, cx, cy, yaw, 0, -0.16, z0 + 1.88, 0.16, 0.03, 0.05, MAT.Orange);
            // 软管与细节
            Geo.TubePath(m, new XYZ[] { G.P(L(cx, cy, yaw, 0.15, 0.20).X, L(cx, cy, yaw, 0.15, 0.20).Y, z0 + 1.05),
                G.P(L(cx, cy, yaw, 0.20, 0.10).X, L(cx, cy, yaw, 0.20, 0.10).Y, z0 + 1.00),
                G.P(L(cx, cy, yaw, 0.15, -0.12).X, L(cx, cy, yaw, 0.15, -0.12).Y, z0 + 1.18) }, 0.02, 6);
        }

        // ---------- 精细版宇航服：光滑头盔、面罩、国旗臂章/胸章 ----------
        static void Star5(Mesh m, double cx, double cy, double yaw, double lx, double ly, double lz, double r, ElementId mat, double rotDeg = 0)
        {
            XYZ c = L(cx, cy, yaw, lx, ly);
            XYZ center = G.P(c.X, c.Y, lz);
            XYZ[] p = new XYZ[10];
            for (int k = 0; k < 10; k++)
            {
                double a = (rotDeg - 90 + k * 36) * G.D2R;
                double rr = (k % 2 == 0) ? r : r * 0.40;
                XYZ q = L(cx, cy, yaw, lx + rr * Math.Cos(a), ly);
                p[k] = G.P(q.X, q.Y, lz + rr * Math.Sin(a));
            }
            for (int k = 0; k < 10; k++) m.Tri(center, p[k], p[(k + 1) % 10], mat);
        }

        public static void SuitDetail(Mesh m, double cx, double cy, double z0, double yaw)
        {
            ElementId W = MAT.Suit, D = MAT.DarkMetal, O = MAT.Orange, V = MAT.Visor;
            ElementId R = MAT.FlagRed, Y = MAT.FlagYellow, Mt = MAT.Metal;
            // 背部支撑架（从背后托住，不再从身体中间穿过）
            Geo.CylZ(m, cx, cy, z0, z0 + 0.04, 0.52, 20, Mt);
            for (int s = -1; s <= 1; s += 2)
                B(m, cx, cy, yaw, s * 0.30, 0.30, z0 + 0.72, 0.05, 0.05, 1.42, Mt);
            B(m, cx, cy, yaw, 0, 0.30, z0 + 1.45, 0.66, 0.05, 0.05, Mt);
            // 靴子
            for (int i = 0; i < 2; i++)
            {
                double s = (i == 0 ? -1 : 1);
                B(m, cx, cy, yaw, s * 0.16, -0.06, z0 + 0.10, 0.22, 0.38, 0.20, W);
                XYZ toe = L(cx, cy, yaw, s * 0.16, -0.20);
                Geo.Sphere(m, G.P(toe.X, toe.Y, z0 + 0.10), 0.10, 14, 10, W);
                B(m, cx, cy, yaw, s * 0.16, -0.10, z0 + 0.025, 0.23, 0.40, 0.05, D);
                B(m, cx, cy, yaw, s * 0.16, -0.14, z0 + 0.21, 0.19, 0.24, 0.04, O);
            }
            // 腿：髋球、腿筒、膝球、小腿、踝环
            for (int i = 0; i < 2; i++)
            {
                double s = (i == 0 ? -1 : 1);
                XYZ hip = G.P(L(cx, cy, yaw, s * 0.16, 0).X, L(cx, cy, yaw, s * 0.16, 0).Y, z0 + 1.00);
                XYZ knee = G.P(L(cx, cy, yaw, s * 0.17, -0.04).X, L(cx, cy, yaw, s * 0.17, -0.04).Y, z0 + 0.58);
                XYZ ankle = G.P(L(cx, cy, yaw, s * 0.16, -0.06).X, L(cx, cy, yaw, s * 0.16, -0.06).Y, z0 + 0.20);
                Geo.Sphere(m, hip, 0.125, 16, 10, W);
                Geo.Capsule(m, hip, knee, 0.112, 16, W);
                Geo.Sphere(m, knee, 0.115, 16, 10, W);
                Geo.Capsule(m, knee, ankle, 0.095, 16, W);
                Geo.Torus(m, ankle, G.P(0, 0, 1), 0.095, 0.022, 12, 6, O);
                B(m, cx, cy, yaw, s * 0.17, -0.115, z0 + 0.58, 0.15, 0.055, 0.17, O);
                B(m, cx, cy, yaw, s * 0.26, 0.03, z0 + 0.78, 0.10, 0.16, 0.22, W);
            }
            // 躯干、腰环
            B(m, cx, cy, yaw, 0, 0, z0 + 1.28, 0.44, 0.30, 0.58, W);
            B(m, cx, cy, yaw, 0, 0, z0 + 0.99, 0.38, 0.27, 0.18, W);
            Geo.Torus(m, G.P(cx, cy, z0 + 1.02), G.P(0, 0, 1), 0.22, 0.025, 20, 8, O);
            // 胸前控制板、按钮、铭牌、国旗胸章
            B(m, cx, cy, yaw, 0, -0.16, z0 + 1.32, 0.24, 0.055, 0.18, D);
            for (int i = 0; i < 3; i++)
                B(m, cx, cy, yaw, -0.07 + i * 0.07, -0.195, z0 + 1.38, 0.035, 0.02, 0.035, i == 1 ? Y : MAT.GlowCyan);
            B(m, cx, cy, yaw, 0.14, -0.16, z0 + 1.18, 0.12, 0.012, 0.05, Y);
            B(m, cx, cy, yaw, -0.15, -0.158, z0 + 1.41, 0.19, 0.012, 0.12, R);
            Star5(m, cx, cy, yaw, -0.20, -0.166, z0 + 1.45, 0.024, Y);
            Star5(m, cx, cy, yaw, -0.11, -0.166, z0 + 1.48, 0.010, Y);
            // 肩、臂、肘、手、手指
            for (int i = 0; i < 2; i++)
            {
                double s = (i == 0 ? -1 : 1);
                XYZ sh = G.P(L(cx, cy, yaw, s * 0.28, 0).X, L(cx, cy, yaw, s * 0.28, 0).Y, z0 + 1.48);
                XYZ el = G.P(L(cx, cy, yaw, s * 0.36, -0.02).X, L(cx, cy, yaw, s * 0.36, -0.02).Y, z0 + 1.18);
                XYZ wr = G.P(L(cx, cy, yaw, s * 0.38, -0.10).X, L(cx, cy, yaw, s * 0.38, -0.10).Y, z0 + 0.97);
                Geo.Sphere(m, sh, 0.125, 16, 10, W);
                Geo.Capsule(m, sh, el, 0.095, 16, W);
                Geo.Sphere(m, el, 0.10, 16, 10, O);
                Geo.Capsule(m, el, wr, 0.082, 16, W);
                Geo.Torus(m, wr, G.P(0, 0, 1), 0.082, 0.020, 12, 6, D);
                B(m, cx, cy, yaw, s * 0.38, -0.15, z0 + 0.92, 0.14, 0.20, 0.14, O);
                XYZ gp = L(cx, cy, yaw, s * 0.38, -0.17);
                Geo.Sphere(m, G.P(gp.X, gp.Y, z0 + 0.86), 0.095, 14, 10, W);
                for (int f = 0; f < 3; f++)
                    B(m, cx, cy, yaw, s * (0.34 + f * 0.035), -0.25, z0 + 0.86, 0.026, 0.085, 0.026, D);
                // 左臂国旗臂章
                if (s < 0)
                {
                    B(m, cx, cy, yaw, -0.28, -0.085, z0 + 1.30, 0.16, 0.012, 0.10, R);
                    Star5(m, cx, cy, yaw, -0.32, -0.093, z0 + 1.33, 0.020, Y);
                }
            }
            // 背包、氧气瓶、天线、软管
            B(m, cx, cy, yaw, 0, 0.22, z0 + 1.30, 0.42, 0.24, 0.62, W);
            B(m, cx, cy, yaw, 0, 0.35, z0 + 1.30, 0.34, 0.035, 0.48, D);
            for (int s = -1; s <= 1; s += 2)
            {
                XYZ t = L(cx, cy, yaw, s * 0.14, 0.35);
                Geo.CylZ(m, t.X, t.Y, z0 + 0.98, z0 + 1.56, 0.075, 12, Mt);
                Geo.Sphere(m, G.P(t.X, t.Y, z0 + 1.56), 0.075, 12, 8, Mt);
            }
            Geo.CylBetween(m, G.P(L(cx, cy, yaw, 0.10, 0.22).X, L(cx, cy, yaw, 0.10, 0.22).Y, z0 + 1.60),
                G.P(L(cx, cy, yaw, 0.10, 0.22).X, L(cx, cy, yaw, 0.10, 0.22).Y, z0 + 1.92), 0.008, 5, false);
            Geo.TubePath(m, new XYZ[] {
                G.P(L(cx, cy, yaw, 0.18, 0.20).X, L(cx, cy, yaw, 0.18, 0.20).Y, z0 + 1.40),
                G.P(L(cx, cy, yaw, 0.22, 0.10).X, L(cx, cy, yaw, 0.22, 0.10).Y, z0 + 1.22),
                G.P(L(cx, cy, yaw, 0.12, -0.14).X, L(cx, cy, yaw, 0.12, -0.14).Y, z0 + 1.18) }, 0.022, 7);
            // 头盔：光滑球壳 + 前凸面罩 + 白色面罩圈 + 高光 + 头灯
            double hz = z0 + 1.75;
            XYZ hc = L(cx, cy, yaw, 0, 0);
            Geo.Sphere(m, G.P(hc.X, hc.Y, hz), 0.205, 32, 20, W);
            XYZ vc = L(cx, cy, yaw, 0, -0.060);
            Geo.Sphere(m, G.P(vc.X, vc.Y, hz + 0.005), 0.207, 32, 20, MAT.Visor);
            B(m, cx, cy, yaw, 0, -0.185, hz + 0.165, 0.34, 0.06, 0.055, W);
            B(m, cx, cy, yaw, 0, -0.175, hz - 0.160, 0.30, 0.06, 0.070, W);
            for (int s = -1; s <= 1; s += 2)
                B(m, cx, cy, yaw, s * 0.185, -0.110, hz + 0.005, 0.045, 0.07, 0.15, W);
            XYZ gl = L(cx, cy, yaw, 0, -0.252);
            Geo.Disk(m, G.P(gl.X, gl.Y, hz + 0.045), G.RotZ(G.P(0, -1, 0), yaw), 0.052, 20, MAT.GlowCyan);
            B(m, cx, cy, yaw, 0.15, -0.02, hz + 0.155, 0.10, 0.08, 0.06, W);
            B(m, cx, cy, yaw, 0.15, -0.065, hz + 0.155, 0.075, 0.015, 0.04, MAT.GlowCyan);
            Geo.Torus(m, G.P(cx, cy, z0 + 1.57), G.P(0, 0, 1), 0.145, 0.028, 20, 8, D);
        }

        // ---------- 国旗、CHINA 标识、隧道舱门 ----------
        public static void ChinaFlag(Mesh m, double cx, double cy, double z0, double yaw, double s)
        {
            double ph = 6.0 * s;
            Geo.CylZ(m, cx, cy, z0, z0 + ph, 0.055 * s, 8, MAT.Metal);
            Geo.Sphere(m, G.P(cx, cy, z0 + ph), 0.085 * s, 10, 6, MAT.Gold);
            // GB 标准：旗面 3:2；坐标从底边起算，大星中心 (5,15)、半径 3；四颗小星 (10,18)(12,16)(12,13)(10,11)、半径 1。
            double W = 1.80 * s, H = 1.20 * s;
            double zb = z0 + ph - 1.35 * s;
            double zc = zb + H / 2;
            for (int i = 0; i < 3; i++)
                B(m, cx, cy, yaw, (0.30 + 0.60 * i) * s, 0, zc, 0.60 * s, 0.02, H, MAT.FlagRed);
            double ux = W / 30.0, vz = H / 20.0;
            double gx = 5 * ux, gz = zb + 15 * vz;
            Star5(m, cx, cy, yaw, gx, -0.015, gz, 3 * ux, MAT.FlagYellow);
            double[][] ss = new double[][] { new double[] { 10, 18 }, new double[] { 12, 16 }, new double[] { 12, 13 }, new double[] { 10, 11 } };
            foreach (double[] q in ss)
            {
                double qx = q[0] * ux, qz = zb + q[1] * vz;
                double rot = Math.Atan2(gz - qz, gx - qx) * 180.0 / Math.PI + 90.0;
                Star5(m, cx, cy, yaw, qx, -0.015, qz, ux, MAT.FlagYellow, rot);
            }
        }

        public static void ChinaSign(Mesh m, double cx, double cy, double z0, double yaw, double s)
        {
            B(m, cx, cy, yaw, 0, 0, z0 + 1.15 * s, 6.6 * s, 0.14 * s, 2.30 * s, MAT.DarkMetal);
            B(m, cx, cy, yaw, 0, -0.08 * s, z0 + 1.15 * s, 6.30 * s, 0.02 * s, 2.00 * s, MAT.Black);
            B(m, cx, cy, yaw, 0, -0.10 * s, z0 + 2.08 * s, 6.20 * s, 0.02 * s, 0.09 * s, MAT.FlagRed);
            string[][] font = new string[5][];
            font[0] = new string[] { "01110", "10001", "10000", "10000", "10000", "10001", "01110" };
            font[1] = new string[] { "10001", "10001", "10001", "11111", "10001", "10001", "10001" };
            font[2] = new string[] { "11111", "00100", "00100", "00100", "00100", "00100", "11111" };
            font[3] = new string[] { "10001", "11001", "10101", "10011", "10001", "10001", "10001" };
            font[4] = new string[] { "01110", "10001", "10001", "11111", "10001", "10001", "10001" };
            double pitch = 0.215 * s, startX = -3.05 * s, startZ = z0 + 0.35 * s, step = 1.27 * s;
            for (int L = 0; L < 5; L++)
                for (int row = 0; row < 7; row++)
                    for (int col = 0; col < 5; col++)
                        if (font[L][row][col] == '1')
                        {
                            double lx = startX + L * step + col * pitch;
                            double lz = startZ + (6 - row) * pitch;
                            B(m, cx, cy, yaw, lx, -0.10 * s, lz, pitch * 0.90, 0.02 * s, pitch * 0.90, MAT.White);
                        }
            // 右下角标准小国旗（3:2，五星位置按 GB 比例缩放）
            double fw = 0.48 * s, fh = 0.32 * s;
            double fx = 2.31 * s, fz = z0 + 0.50 * s;
            B(m, cx, cy, yaw, fx + fw / 2, -0.10 * s, fz + fh / 2, fw, 0.02 * s, fh, MAT.FlagRed);
            double fux = fw / 30.0, fvz = fh / 20.0;
            double fgx = fx + 5 * fux, fgz = fz + 15 * fvz;
            Star5(m, cx, cy, yaw, fgx, -0.112 * s, fgz, 3 * fux, MAT.FlagYellow);
            double[][] fs = new double[][] { new double[] { 10, 18 }, new double[] { 12, 16 }, new double[] { 12, 13 }, new double[] { 10, 11 } };
            foreach (double[] q in fs)
            {
                double qx = fx + q[0] * fux, qz = fz + q[1] * fvz;
                double rot = Math.Atan2(fgz - qz, fgx - qx) * 180.0 / Math.PI + 90.0;
                Star5(m, cx, cy, yaw, qx, -0.112 * s, qz, fux, MAT.FlagYellow, rot);
            }
        }

        public static void TunnelDoor(Mesh m, double cx, double cy, double zc, double yaw, double r)
        {
            double yaw2 = yaw + 90;
            XYZ n = G.RotZ(G.P(1, 0, 0), yaw);
            // 封头板（堵住隧道端头，避免透视看到星空）
            B(m, cx, cy, yaw2, 0, 0, zc, 6.6, 0.16, 6.2, MAT.DarkMetal);
            B(m, cx, cy, yaw2, 0, -0.10, zc, 6.2, 0.03, 5.8, MAT.Wall);
            Geo.Torus(m, G.P(cx, cy, zc), n, r + 0.02, 0.14, 28, 8, MAT.Metal);
            // 舱门：白色门框 + 橙色门扇 + 舷窗 + 把手 + 黄黑警示条
            B(m, cx, cy, yaw2, 0, 0.04, zc, 2.55, 0.08, 2.75, MAT.White);
            B(m, cx, cy, yaw2, 0, 0.10, zc, 2.30, 0.12, 2.50, MAT.Orange);
            B(m, cx, cy, yaw2, 0, 0.18, zc + 0.52, 0.92, 0.03, 0.92, MAT.Glass);
            Geo.Disk(m, G.P(L(cx, cy, yaw2, 0, 0.19).X, L(cx, cy, yaw2, 0, 0.19).Y, zc + 0.52), n, 0.34, 24, MAT.GlowCyan);
            Geo.Torus(m, G.P(L(cx, cy, yaw2, 0, 0.20).X, L(cx, cy, yaw2, 0, 0.20).Y, zc + 0.52), n, 0.35, 0.035, 24, 8, MAT.White);
            B(m, cx, cy, yaw2, 0.92, 0.19, zc - 0.05, 0.06, 0.06, 0.68, MAT.Metal);
            B(m, cx, cy, yaw2, 0.62, 0.18, zc - 0.35, 0.55, 0.05, 0.06, MAT.Metal);
            for (int i = 0; i < 5; i++)
                B(m, cx, cy, yaw2, -1.00 + i * 0.5, 0.18, zc - 1.13, 0.34, 0.02, 0.16, i % 2 == 0 ? MAT.FlagYellow : MAT.Black);
            B(m, cx, cy, yaw2, -1.24, 0, zc, 0.10, 0.20, 2.80, MAT.White);
            B(m, cx, cy, yaw2, 1.24, 0, zc, 0.10, 0.20, 2.80, MAT.White);
            B(m, cx, cy, yaw2, 0, 0, zc + 1.36, 2.70, 0.20, 0.10, MAT.White);
            B(m, cx, cy, yaw2, 0, 0, zc - 1.36, 2.70, 0.20, 0.10, MAT.Orange);
            B(m, cx, cy, yaw2, 0.95, 0.04, zc + 0.95, 0.20, 0.05, 0.30, MAT.GlowCyan);
            Geo.Sphere(m, G.P(L(cx, cy, yaw2, 0, 0.12).X, L(cx, cy, yaw2, 0, 0.12).Y, zc + 1.22), 0.055, 10, 6, MAT.GlowWarm);
        }

        // ---------- 睡眠舱 / 休眠舱 ----------
        public static void SleepPod(Mesh m, double cx, double cy, double z0, double yaw, int level)
        {
            double r = 0.58, len = 2.10, baseZ = z0 + 0.42 + level * 1.22;
            XYZ ax = G.RotZ(G.P(1, 0, 0), yaw);
            XYZ c0 = G.P(cx, cy, 0);
            XYZ back = G.Add(c0, G.Mul(ax, len / 2));
            XYZ front = G.Sub(c0, G.Mul(ax, len / 2));
            // 筒壳（去前盖）
            Geo.CylBetween(m, G.P(front.X, front.Y, baseZ), G.P(back.X, back.Y, baseZ), r, 20, false);
            Geo.Sphere(m, G.P(back.X, back.Y, baseZ), r, 20, 10);
            Geo.Torus(m, G.P(front.X, front.Y, baseZ), ax, r, 0.055, 20, 8);
            // 床垫与枕头
            B(m, cx, cy, yaw, 0, 0.25, baseZ - 0.18, 0.92, 1.55, 0.16);
            B(m, cx, cy, yaw, 0, 0.86, baseZ - 0.03, 0.60, 0.34, 0.11);
            B(m, cx, cy, yaw, 0, -0.26, baseZ - 0.06, 0.98, 0.85, 0.08, MAT.FabricTeal);
            // 内灯带、门帘、铭牌
            B(m, cx, cy, yaw, 0, 0.28, baseZ + 0.43, 1.55, 0.05, 0.02, MAT.GlowWarm);
            B(m, cx, cy, yaw, -0.33, -0.80, baseZ + 0.02, 0.42, 0.03, 1.10, MAT.FabricBlue);
            B(m, cx, cy, yaw, 0.30, -0.83, baseZ + 0.10, 0.30, 0.02, 0.10, MAT.GlowCyan);
            // 支撑
            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 2; j++)
                {
                    double x = (i == 0 ? -0.42 : 0.42);
                    double y = (j == 0 ? -0.80 : 0.80);
                    B(m, cx, cy, yaw, x, y, z0 + (baseZ - z0) / 2, 0.07, 0.07, baseZ - z0);
                }
            B(m, cx, cy, yaw, 0, 0, z0 + 0.40 + level * 1.22, 1.05, 1.95, 0.07);
            // 爬梯（上层）
            if (level > 0)
            {
                for (int i = 0; i < 4; i++)
                    B(m, cx, cy, yaw, -0.62, -0.55 + i * 0.30, z0 + 0.35 + i * 0.30, 0.06, 0.28, 0.04);
                B(m, cx, cy, yaw, -0.62, -0.55, z0 + 0.70, 0.04, 0.04, 1.30);
                B(m, cx, cy, yaw, -0.62, 0.55, z0 + 0.70, 0.04, 0.04, 1.30);
            }
        }

        public static void HiberPod(Mesh m, double cx, double cy, double z0, double yaw, int idx)
        {
            double r = 0.62, len = 3.0, zc = z0 + 0.85;
            XYZ ax = G.RotZ(G.P(1, 0, 0), yaw);
            XYZ c0 = G.P(cx, cy, 0);
            XYZ back = G.Add(c0, G.Mul(ax, len / 2));
            XYZ front = G.Sub(c0, G.Mul(ax, len / 2));
            // 卧筒 + 后端封头
            Geo.CylBetween(m, G.P(front.X, front.Y, zc), G.P(back.X, back.Y, zc), r, 24, false);
            Geo.Sphere(m, G.P(back.X, back.Y, zc), r, 24, 12);
            // 前端法兰 + 观察窗 + 控制面板
            Geo.Torus(m, G.P(front.X, front.Y, zc), ax, r, 0.08, 24, 8);
            Geo.Disk(m, G.P(front.X - 0.01, front.Y, zc + 0.12), ax, 0.20, 20);
            Geo.Disk(m, G.P(front.X - 0.02, front.Y, zc + 0.12), ax, 0.17, 20);
            B(m, cx, cy, yaw, -len / 2 - 0.03, -0.34, zc - 0.32, 0.06, 0.34, 0.22, MAT.Orange);
            for (int i = 0; i < 6; i++)
                B(m, cx, cy, yaw, -len / 2 - 0.07, -0.44 + (i % 3) * 0.10, zc - 0.36 + (i / 3) * 0.07, 0.02, 0.05, 0.03,
                    (i % 2 == 0) ? MAT.GlowCyan : MAT.White);
            B(m, cx, cy, yaw, -len / 2 - 0.05, 0.26, zc + 0.40, 0.04, 0.30, 0.12, MAT.Screen);
            // 床垫、枕头、约束带
            B(m, cx, cy, yaw, 0, 0.15, zc - 0.30, 1.00, 2.45, 0.14);
            B(m, cx, cy, yaw, 0, 1.10, zc - 0.12, 0.55, 0.34, 0.12, MAT.White);
            for (int i = 0; i < 4; i++)
                B(m, cx, cy, yaw, 0, 0.55 - i * 0.52, zc - 0.18, 1.02, 0.06, 0.03, MAT.FabricOrange);
            // 内部灯带
            B(m, cx, cy, yaw, 0, 0.26, zc + 0.48, 2.3, 0.05, 0.02, MAT.GlowCyan);
            // 支座
            for (int i = 0; i < 2; i++)
            {
                double x = (i == 0 ? -0.85 : 0.85);
                B(m, cx, cy, yaw, x, 0, z0 + 0.30, 0.12, 0.62, 0.60);
                B(m, cx, cy, yaw, x, 0, z0 + 0.06, 0.12, 0.90, 0.12);
            }
            // 后端管路与编号
            Geo.TubePath(m, new XYZ[] { G.P(back.X, back.Y, zc - 0.35), G.P(back.X + 0.55, back.Y, zc - 0.35),
                G.P(back.X + 0.55, back.Y, z0 + 0.25), G.P(back.X + 0.20, back.Y, z0 + 0.25) }, 0.045, 6);
            B(m, cx, cy, yaw, -0.20, 0.55, zc + 0.62, 0.45, 0.02, 0.10, MAT.White);
            B(m, cx, cy, yaw, -0.20, 0.57, zc + 0.62, 0.36, 0.01, 0.05, MAT.Black);
            // 状态灯
            Geo.Sphere(m, G.P(back.X + 0.62, back.Y, z0 + 0.30), 0.06, 8, 5);
        }

        // ---------- 照片墙、工具墙、服务器 ----------
        public static void PhotoWall(Mesh m, double cx, double cy, double z0, double yaw, double w)
        {
            B(m, cx, cy, yaw, 0, 0, z0 + 1.55, w, 0.04, 2.0, MAT.Wall);
            ElementId[] ph = { MAT.Photo1, MAT.Photo2, MAT.Photo3, MAT.Photo4 };
            int cols = 4, rows = 2;
            for (int i = 0; i < cols; i++)
                for (int j = 0; j < rows; j++)
                {
                    double pw = w / cols - 0.10;
                    double phh = 0.48 + R.NextDouble() * 0.12;
                    double x = -w / 2 + w * (i + 0.5) / cols;
                    double z = z0 + 1.30 + j * 0.68;
                    B(m, cx, cy, yaw, x, -0.035, z, pw + 0.06, 0.03, phh + 0.06, MAT.Black);
                    B(m, cx, cy, yaw, x, -0.052, z, pw, 0.01, phh, ph[(i + j) % ph.Length]);
                    B(m, cx, cy, yaw, x, -0.060, z - phh / 2 + 0.07, pw * 0.8, 0.005, 0.04, MAT.White);
                }
            // 下方相册架与相册
            B(m, cx, cy, yaw, 0, -0.12, z0 + 0.78, w, 0.26, 0.05, MAT.Wood);
            for (int i = 0; i < 6; i++)
                B(m, cx, cy, yaw, -w / 2 + 0.20 + i * (w - 0.36) / 5, -0.14, z0 + 0.86, 0.20, 0.22, 0.10,
                    ph[i % ph.Length]);
            // 两侧绿植
            Plant(m, L(cx, cy, yaw, -w / 2 - 0.35, 0).X, L(cx, cy, yaw, -w / 2 - 0.35, 0).Y, z0, 0.8);
        }

        public static void ToolWall(Mesh m, double cx, double cy, double z0, double yaw)
        {
            B(m, cx, cy, yaw, 0, 0, z0 + 1.55, 2.6, 0.05, 1.7, MAT.DarkMetal);
            for (int i = 0; i < 5; i++)
                B(m, cx, cy, yaw, -1.15 + i * 0.57, -0.035, z0 + 1.70, 0.36, 0.02, 0.60, MAT.Metal);
            // 扳手、锤子、电钻
            for (int i = 0; i < 4; i++)
                B(m, cx, cy, yaw, -1.10 + i * 0.22, -0.07, z0 + 1.20, 0.035, 0.02, 0.55, MAT.White);
            B(m, cx, cy, yaw, 0.10, -0.07, z0 + 1.30, 0.05, 0.03, 0.34, MAT.Wood);
            B(m, cx, cy, yaw, 0.10, -0.07, z0 + 1.50, 0.16, 0.06, 0.08, MAT.DarkMetal);
            B(m, cx, cy, yaw, 0.72, -0.08, z0 + 1.25, 0.26, 0.12, 0.20, MAT.Orange);
            Geo.CylBetween(m, L(cx, cy, yaw, 0.72, -0.10), G.Add(L(cx, cy, yaw, 0.72, -0.10), G.P(0, 0, -0.30)), 0.03, 6, false);
            // 工具柜与安全帽
            B(m, cx, cy, yaw, 0, 0.35, z0 + 0.55, 2.6, 0.55, 1.10, MAT.Metal);
            for (int i = 0; i < 3; i++)
                B(m, cx, cy, yaw, -0.85 + i * 0.85, 0.62, z0 + 0.55, 0.75, 0.03, 0.95, MAT.Shell);
            for (int i = 0; i < 4; i++)
                Geo.Sphere(m, L(cx, cy, yaw, -0.60 + i * 0.40, -0.02).X == 0 ? G.P(cx, cy, z0 + 2.30) :
                    G.P(L(cx, cy, yaw, -0.60 + i * 0.40, -0.02).X, L(cx, cy, yaw, -0.60 + i * 0.40, -0.02).Y, z0 + 2.30), 0.14, 10, 6);
        }

        public static void ServerRack(Mesh m, double cx, double cy, double z0, double yaw)
        {
            B(m, cx, cy, yaw, 0, 0, z0 + 1.0, 0.75, 0.95, 2.0, MAT.DarkMetal);
            for (int i = 0; i < 9; i++)
            {
                B(m, cx, cy, yaw, 0, -0.42, z0 + 0.24 + i * 0.19, 0.66, 0.10, 0.15, MAT.Black);
                B(m, cx, cy, yaw, 0.22, -0.48, z0 + 0.24 + i * 0.19, 0.025, 0.01, 0.025, MAT.GlowCyan);
                B(m, cx, cy, yaw, 0.16, -0.48, z0 + 0.24 + i * 0.19, 0.025, 0.01, 0.025, MAT.GlowWarm);
            }
            B(m, cx, cy, yaw, 0, -0.05, z0 + 2.05, 0.60, 0.80, 0.10, MAT.Metal);
        }

        public static void Crate(Mesh m, double cx, double cy, double z0, double yaw, double s)
        {
            B(m, cx, cy, yaw, 0, 0, z0 + s * 0.45, s, s * 0.8, s * 0.9, MAT.Orange);
            B(m, cx, cy, yaw, 0, -s * 0.41, z0 + s * 0.45, s * 0.92, 0.02, s * 0.78, MAT.DarkMetal);
            B(m, cx, cy, yaw, 0, -s * 0.43, z0 + s * 0.55, s * 0.55, 0.02, s * 0.25, MAT.White);
            for (int i = 0; i < 2; i++)
            {
                B(m, cx, cy, yaw, (i == 0 ? -0.3 : 0.3) * s, 0, z0 + s * 0.45, 0.04, s * 0.82, s * 0.9, MAT.DarkMetal);
            }
        }

        public static void Barrel(Mesh m, double cx, double cy, double z0, double yaw)
        {
            Geo.CylZ(m, cx, cy, z0, z0 + 1.15, 0.30, 16);
            Geo.Torus(m, G.P(cx, cy, z0 + 0.28), G.P(0, 0, 1), 0.31, 0.03, 16, 6);
            Geo.Torus(m, G.P(cx, cy, z0 + 0.88), G.P(0, 0, 1), 0.31, 0.03, 16, 6);
            Geo.CylZ(m, cx, cy, z0 + 1.14, z0 + 1.16, 0.31, 16);
            B(m, cx, cy, yaw, 0, -0.30, z0 + 0.65, 0.28, 0.02, 0.30, MAT.White);
        }

        public static void Handrail(Mesh m, XYZ a, XYZ b, double h)
        {
            Geo.CylBetween(m, G.Add(a, G.P(0, 0, h)), G.Add(b, G.P(0, 0, h)), 0.03, 6, false);
            int n = Math.Max(2, (int)(G.Len(G.Sub(b, a)) / 1.2));
            for (int i = 0; i <= n; i++)
            {
                XYZ p = G.Add(a, G.Mul(G.Sub(b, a), (double)i / n));
                Geo.CylBetween(m, p, G.Add(p, G.P(0, 0, h)), 0.03, 6, false);
            }
        }
    }
}
