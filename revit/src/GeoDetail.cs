using System;
using Autodesk.Revit.DB;

namespace LunarBIM
{
    // 地质模型第二轮精细化：坑缘微地貌、低丘、薄层标志层、断层、熔岩管分支、二次熔岩管、附加冰体。
    public static class GeoDetail
    {
        static void Rect(Mesh m, double cx, double cy, double hx, double hy, ElementId mat)
        {
            Geo.Box(m, cx, cy, 0.11, hx * 2, 0.5, 0.16, 0, 0, mat);
            Geo.Box(m, cx, cy - hy, 0.11, hx * 2, 0.5, 0.16, 0, 0, mat);
            Geo.Box(m, cx, cy + hy, 0.11, hx * 2, 0.5, 0.16, 0, 0, mat);
            Geo.Box(m, cx - hx, cy, 0.11, 0.5, hy * 2, 0.16, 0, 0, mat);
            Geo.Box(m, cx + hx, cy, 0.11, 0.5, hy * 2, 0.16, 0, 0, mat);
        }

        public static void Top(Document doc)
        {
            Random rnd = new Random(261226);

            // --- 陨石坑微地貌：坑底、外侧坑缘、坑缘巨石；不覆盖原有橙色投影环 ---
            Zone cz = new Zone(doc, "地质-陨石坑微地貌");
            Mesh cf = cz.M(GM.CraterFloor);
            Geo.CylZ(cf, 118, 92, 0.00, 0.07, 22.6, 64, GM.CraterFloor);
            Geo.RingZ(cf, 118, 92, 0.07, 0.10, 8.0, 8.8, 48, GM.CraterFloor);
            Geo.RingZ(cf, 118, 92, 0.07, 0.10, 15.2, 16.0, 56, GM.CraterFloor);
            Mesh cr = cz.M(GM.CraterRim);
            Geo.RingZ(cr, 118, 92, 0.00, 0.55, 31.4, 33.4, 88, GM.CraterRim);
            Geo.RingZ(cr, 118, 92, 0.00, 1.10, 33.4, 35.8, 96, GM.CraterRim);
            Mesh cb = cz.M(GM.ClastB);
            for (int i = 0; i < 30; i++)
            {
                double a = 31.0 + i * 360.0 / 30.0 + G.Rnd(rnd, -4, 4);
                double r = G.Rnd(rnd, 31.5, 35.6);
                XYZ p = G.Polar(r, a, 0);
                Geo.Rock(cb, 118 + p.X, 92 + p.Y, G.Rnd(rnd, 0.4, 1.3), G.Rnd(rnd, 0.8, 2.6), rnd);
            }
            cz.Commit();

            // --- 场地外的洼地与低丘（自然地貌）---
            Zone hz = new Zone(doc, "地质-地表低丘与小坑");
            Mesh hm = hz.M(GM.Hill);
            double[,] hills = { { -220, 145, 28 }, { 210, 120, 28 }, { -200, -150, 28 }, { 190, -165, 30 }, { -80, 235, 26 }, { 110, 230, 24 } };
            for (int i = 0; i < hills.GetLength(0); i++)
            {
                double x = hills[i, 0], y = hills[i, 1], r = hills[i, 2];
                Geo.Sphere(hm, G.P(x, y, -r * 0.86), r, 22, 10, GM.Hill);
            }
            Mesh hf = hz.M(GM.CraterFloor);
            double[,] mini = { { -210, 80, 11 }, { 188, -224, 9 }, { -150, 230, 7 } };
            for (int i = 0; i < mini.GetLength(0); i++)
            {
                double x = mini[i, 0], y = mini[i, 1], r = mini[i, 2];
                Geo.CylZ(hf, x, y, 0.0, 0.05, r, 32, GM.CraterFloor);
                Geo.RingZ(hz.M(GM.CraterRim), x, y, 0.0, r * 0.10, r, r * 1.20, 40, GM.CraterRim);
            }
            hz.Commit();

            // --- 基地投影补充：太阳能阵列、ISRU 储罐、通信塔、环路 ---
            Zone ez = new Zone(doc, "地质-基地投影-能源区");
            Mesh em = ez.M(GM.MarkerB);
            for (int ix = 0; ix < 3; ix++)
                for (int iy = 0; iy < 4; iy++)
                    Rect(em, -92 + ix * 14, -16 - iy * 14, 6.2, 4.0, GM.MarkerB);
            Geo.RingZ(em, -88, 62, 0.04, 0.14, 8.6, 9.8, 48, GM.MarkerB);
            Geo.RingZ(em, -88, 62, 0.04, 0.14, 5.4, 6.2, 40, GM.MarkerB);
            Geo.RingZ(em, -74, 70, 0.04, 0.14, 5.6, 6.5, 40, GM.MarkerB);
            Geo.RingZ(em, -58, -78, 0.04, 0.14, 1.8, 2.7, 24, GM.MarkerB);
            Geo.RingZ(em, 0, 0, 0.04, 0.12, 61.5, 63.0, 128, GM.MarkerB);
            ez.Commit();
        }

        static void QuarterBand(Zone z, double z0, double z1, ElementId mat)
        {
            // 半径略收 0.4 m，避免与四分之一主体外弧重面；径向切面只差 0.4 m，出图不可见。
            GeoCut.Sector(z.M(mat), z0, z1, 299.6, 180, 270, 36, mat);
        }

        static void SlabBand(Zone z, double z0, double z1, ElementId mat)
        {
            Geo.Box(z.M(mat), 0, 0, (z0 + z1) / 2, 600, 16, z1 - z0, 0, 0, mat);
        }

        public static void Cuts(Document doc)
        {
            // --- 四分之一体的细节：古风化壳、冲击熔融层、分级层、断层、分支管、第二条熔岩管、附加冰 ---
            Zone q = new Zone(doc, "地质剖切-细部");
            QuarterBand(q, -9.2, -8.0, GM.Paleo);
            QuarterBand(q, -15.0, -12.0, GM.Melt);
            QuarterBand(q, -37.0, -35.4, GM.ClastA);
            QuarterBand(q, -64.0, -62.5, GM.Bed0);
            QuarterBand(q, -96.0, -94.4, GM.ClastA);
            QuarterBand(q, -122.0, -120.4, GM.Bed1);
            Geo.CylBetween(q.M(GM.Dike), G.P(-48, 0, 0), G.P(-112, 0, -300), 2.6, 12, false, GM.Dike);
            Geo.CylBetween(q.M(GM.Void), G.P(-80, 0, -190), G.P(-140, 0, -160), 4.2, 20, false, GM.Void);
            Geo.Box(q.M(GM.Ice), -214, -20, -72, 28, 20, 4, 0, 0, GM.Ice);
            Geo.Box(q.M(GM.Ice), -36, -32, -58, 12, 20, 2.5, 0, 0, GM.Ice);
            q.Commit();

            // --- 薄切片的细节 ---
            Zone s = new Zone(doc, "地质剖面-细部");
            SlabBand(s, -9.2, -8.0, GM.Paleo);
            SlabBand(s, -15.0, -12.0, GM.Melt);
            SlabBand(s, -37.0, -35.4, GM.ClastA);
            SlabBand(s, -64.0, -62.5, GM.Bed0);
            SlabBand(s, -96.0, -94.4, GM.ClastA);
            SlabBand(s, -122.0, -120.4, GM.Bed1);
            Geo.CylBetween(s.M(GM.Dike), G.P(-48, 0, 0), G.P(-112, 0, -300), 2.6, 12, false, GM.Dike);
            Geo.CylBetween(s.M(GM.Void), G.P(-80, 0, -190), G.P(-140, 0, -160), 4.2, 20, false, GM.Void);
            Geo.CylBetween(s.M(GM.Void), G.P(150, -8, -240), G.P(150, 8, -240), 7.0, 24, true, GM.Void);
            Geo.Torus(s.M(GM.MarkerB), G.P(150, -8.2, -240), G.P(0, 1, 0), 7.6, 0.45, 28, 8, GM.MarkerB);
            Geo.Box(s.M(GM.Ice), -214, 0, -72, 28, 16, 4, 0, 0, GM.Ice);
            Geo.Box(s.M(GM.Ice), -36, 0, -58, 12, 16, 2.5, 0, 0, GM.Ice);
            // 岩芯深度刻度：每 50 m 一道
            for (int k = 0; k < 3; k++)
                for (int d = 50; d <= 250; d += 50)
                    Geo.Box(s.M(GM.Rim), -120 + k * 120, 0, -d, 4.2, 16.4, 0.28, 0, 0, GM.Rim);
            s.Commit();
        }
    }
}
