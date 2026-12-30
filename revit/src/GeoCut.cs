using System;
using Autodesk.Revit.DB;

namespace LunarBIM
{
    // 剖切/剖面用“真实切开的实体”而不是 Revit 的剖切盒：
    // 3D 剖切盒的切面在着色模式下是统一的灰色，会把地层颜色全部盖掉。
    public static class GeoCut
    {
        public static void Sector(Mesh m, double z0, double z1, double R, double a0, double a1, int n, ElementId mat)
        {
            XYZ c0 = G.P(0, 0, z0), c1 = G.P(0, 0, z1);
            for (int i = 0; i < n; i++)
            {
                double aa = a0 + (a1 - a0) * i / n, ab = a0 + (a1 - a0) * (i + 1) / n;
                XYZ a0b = G.Polar(R, aa, z0), a1b = G.Polar(R, ab, z0);
                XYZ a0t = G.Polar(R, aa, z1), a1t = G.Polar(R, ab, z1);
                m.Tri(c1, a0t, a1t, mat);
                m.Tri(c0, a1b, a0b, mat);
                m.Quad(a0b, a1b, a1t, a0t, mat);
            }
            XYZ p0b = G.Polar(R, a0, z0), p0t = G.Polar(R, a0, z1);
            XYZ p1b = G.Polar(R, a1, z0), p1t = G.Polar(R, a1, z1);
            m.Quad(c0, p0b, p0t, c1, mat);
            m.Quad(c0, c1, p1t, p1b, mat);
        }

        static void QuarterLayer(Zone z, double z0, double z1, ElementId mat)
        {
            Sector(z.M(mat), z0, z1, 300, 180, 270, 36, mat);
        }

        static void SlabLayer(Zone z, double z0, double z1, ElementId mat)
        {
            Geo.Box(z.M(mat), 0, 0, (z0 + z1) / 2, 600, 16, z1 - z0, 0, 0, mat);
        }

        public static void Build(Document doc)
        {
            Random rnd = new Random(260126);

            // ---- 西南四分之一实体（“地质-剖切”）：两个径向切面有真实地层颜色 ----
            Zone q = new Zone(doc, "地质剖切-月壤层");
            QuarterLayer(q, -12, -9, GM.Rego2);
            QuarterLayer(q, -9, -5, GM.Rego1);
            QuarterLayer(q, -5, 0, GM.Rego0);
            q.Commit();

            Zone q2 = new Zone(doc, "地质剖切-角砾岩层");
            QuarterLayer(q2, -42, -12, GM.Brec0);
            QuarterLayer(q2, -78, -42, GM.Brec1);
            QuarterLayer(q2, -108, -78, GM.Brec2);
            QuarterLayer(q2, -132, -108, GM.Brec3);
            q2.Commit();

            Zone q3 = new Zone(doc, "地质剖切-基岩层");
            QuarterLayer(q3, -180, -132, GM.Bed0);
            QuarterLayer(q3, -230, -180, GM.Bed1);
            QuarterLayer(q3, -300, -230, GM.Bed2);
            q3.Commit();

            Zone q4 = new Zone(doc, "地质剖切-包体岩脉与熔岩管");
            Mesh qm = q4.M(GM.ClastA);
            for (int i = 0; i < 28; i++)
            {
                double zz = G.Rnd(rnd, -126, -18);
                double x = -G.Rnd(rnd, 8, 270), y = -G.Rnd(rnd, 8, 270);
                Geo.Rock(qm, x, y, zz, G.Rnd(rnd, 1.2, 4.8), rnd);
            }
            Mesh qd = q4.M(GM.ClastB);
            for (int i = 0; i < 12; i++)
            {
                double zz = G.Rnd(rnd, -126, -18);
                Geo.Rock(qd, -G.Rnd(rnd, 20, 260), -G.Rnd(rnd, 6, 90), zz, G.Rnd(rnd, 1.0, 3.2), rnd);
            }
            Mesh qk = q4.M(GM.Dike);
            Geo.Box(qk, -150, -40, -226, 7, 80, 148, 0, 0, GM.Dike);
            Geo.Box(qk, -62, -35, -216, 5, 70, 168, 0, 0, GM.Dike);
            Geo.CylBetween(q4.M(GM.Void), G.P(-80, -268, -190), G.P(-80, 0, -190), 13, 40, true, GM.Void);
            Geo.Box(q4.M(GM.Ice), -184, -10, -98, 36, 20, 4, 0, 0, GM.Ice);
            q4.Commit();

            // ---- 物理薄切片（“地质-剖面”“地质-深部”），厚 16 m ----
            Zone s = new Zone(doc, "地质剖面-月壤层");
            SlabLayer(s, -12, -9, GM.Rego2);
            SlabLayer(s, -9, -5, GM.Rego1);
            SlabLayer(s, -5, 0, GM.Rego0);
            s.Commit();

            Zone s2 = new Zone(doc, "地质剖面-角砾岩层");
            SlabLayer(s2, -42, -12, GM.Brec0);
            SlabLayer(s2, -78, -42, GM.Brec1);
            SlabLayer(s2, -108, -78, GM.Brec2);
            SlabLayer(s2, -132, -108, GM.Brec3);
            s2.Commit();

            Zone s3 = new Zone(doc, "地质剖面-基岩层");
            SlabLayer(s3, -180, -132, GM.Bed0);
            SlabLayer(s3, -230, -180, GM.Bed1);
            SlabLayer(s3, -300, -230, GM.Bed2);
            s3.Commit();

            Zone s4 = new Zone(doc, "地质剖面-构造与钻孔");
            Mesh sm = s4.M(GM.ClastA);
            for (int i = 0; i < 26; i++)
            {
                double zz = G.Rnd(rnd, -126, -20);
                double x = G.Rnd(rnd, -280, 280);
                Geo.Rock(sm, x, G.Rnd(rnd, -8.5, -7.0), zz, G.Rnd(rnd, 1.2, 4.2), rnd);
            }
            Geo.Box(s4.M(GM.Dike), 70, 0, -216, 5, 16, 168, 0, 0, GM.Dike);
            Geo.Box(s4.M(GM.Dike), -150, 0, -226, 7, 16, 148, 0, 0, GM.Dike);
            Geo.Box(s4.M(GM.Dike), 190, 0, -180, 3.5, 16, 96, 0, 0, GM.Dike);
            Geo.CylBetween(s4.M(GM.Void), G.P(-80, -8, -190), G.P(-80, 8, -190), 13, 40, true, GM.Void);
            Geo.Torus(s4.M(GM.MarkerB), G.P(-80, -8.2, -190), G.P(0, 1, 0), 13.8, 0.55, 36, 8, GM.MarkerB);
            Geo.Box(s4.M(GM.Ice), 78, 0, -112, 60, 16, 8, 0, 0, GM.Ice);
            Geo.Box(s4.M(GM.Ice), -184, 0, -98, 36, 16, 4, 0, 0, GM.Ice);
            Geo.Box(s4.M(GM.Ice), 40, 0, -58.5, 20, 16, 3, 0, 0, GM.Ice);
            s4.Commit();

            Zone s5 = new Zone(doc, "地质剖面-钻孔与钻塔");
            CutBorehole(s5, -120, 0, false);
            CutBorehole(s5, 0, 0, true);
            CutBorehole(s5, 120, 0, false);
            s5.Commit();
        }

        static void CutBorehole(Zone z, double x, double y, bool rig)
        {
            Mesh m = z.M(GM.Core1);
            Geo.CylZ(m, x, y, -12, 0, 1.25, 20, GM.Core1);
            Geo.CylZ(m, x, y, -132, -12, 1.25, 20, GM.Core2);
            Geo.CylZ(m, x, y, -300, -132, 1.25, 20, GM.Core3);
            Geo.RingZ(m, x, y, 0.0, 0.45, 1.6, 3.0, 24, GM.Rim);
            Geo.RingZ(m, x, y, 0.45, 0.60, 1.6, 2.1, 24, GM.Rim);
            if (!rig) return;
            Mesh met = z.M(GM.Rim);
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
                    Geo.CylBetween(met, G.P(x - rr, y - rr, zz),
                        G.P(x + rr - 0.32, y + rr - 0.32, zz + 2.6), 0.07, 6, false, GM.Rim);
            }
            Geo.Box(met, x, y, 11.7, 2.0, 2.0, 0.5, 0, 0, GM.Rim);
            Geo.Box(met, x, y, 12.2, 1.0, 1.0, 0.6, 0, 0, GM.Rim);
            Geo.CylZ(met, x, y, 0.6, 12.0, 0.22, 10, GM.Rim);
            Geo.Box(met, x + 4.5, y + 3.2, 1.6, 3.4, 3.0, 2.8, 0, 0, GM.MarkerB);
            Geo.Box(met, x + 4.5, y + 3.2, 3.1, 3.8, 3.4, 0.3, 0, 0, GM.Core3);
            for (int i = 0; i < 3; i++)
            {
                Geo.Box(met, x - 5.2, y - 4.8 + i * 1.15, 0.35, 5.0, 0.9, 0.5, 0, 0, GM.Core1);
                Geo.Box(met, x - 3.0, y - 4.8 + i * 1.15, 0.35, 1.4, 0.9, 0.52, 0, 0, GM.Core2);
                Geo.Box(met, x - 1.3, y - 4.8 + i * 1.15, 0.35, 1.8, 0.9, 0.54, 0, 0, GM.Core3);
            }
        }
    }
}
