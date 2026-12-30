using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Drawing;
using System.Drawing.Imaging;
using Autodesk.Revit.DB;

namespace LunarBIM
{
    public class TriRec
    {
        public float ax, ay, az, bx, by, bz, cx, cy, cz;
        public int mat;
        public string zone;
    }

    // 在建模时记录所有三角面（米），供 HotMap 导入的 3DS 使用；不改变 Revit 几何
    public static class MeshRecorder
    {
        public static readonly List<TriRec> Tris = new List<TriRec>();

        public static void Reset() { Tris.Clear(); }

        public static void Add(XYZ a, XYZ b, XYZ c, ElementId mat, string zone)
        {
            TriRec t = new TriRec();
            t.ax = (float)a.X; t.ay = (float)a.Y; t.az = (float)a.Z;
            t.bx = (float)b.X; t.by = (float)b.Y; t.bz = (float)b.Z;
            t.cx = (float)c.X; t.cy = (float)c.Y; t.cz = (float)c.Z;
            t.mat = mat == null ? 0 : mat.IntegerValue;
            t.zone = zone;
            Tris.Add(t);
        }

        public static string Export3ds(string path, string prefix, Func<string, bool> include)
        {
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
            Dictionary<int, List<TriRec>> byMat = new Dictionary<int, List<TriRec>>();
            // HotMap 的 3DS 导入按材质贴图取色：给每个材质写一张 8×8 纯色 PNG，
            // 并在材质块里写 A010 环境色、A020 漫反射色和 A200 贴图，避免显示成白模。
            List<int> matIds = new List<int>(MAT.Rgb.Keys);
            matIds.Sort();
            Dictionary<int, string> texNames = new Dictionary<int, string>();
            string texDir = System.IO.Path.GetDirectoryName(path);
            for (int mi = 0; mi < matIds.Count; mi++)
            {
                string tn = "T" + mi.ToString("00") + ".PNG";
                texNames[matIds[mi]] = tn;
                int[] tc = MAT.Rgb[matIds[mi]];
                using (Bitmap bmp = new Bitmap(8, 8))
                {
                    for (int yy = 0; yy < 8; yy++)
                        for (int xx = 0; xx < 8; xx++)
                            bmp.SetPixel(xx, yy, System.Drawing.Color.FromArgb(
                                Math.Max(0, Math.Min(255, tc[0])),
                                Math.Max(0, Math.Min(255, tc[1])),
                                Math.Max(0, Math.Min(255, tc[2]))));
                    bmp.Save(System.IO.Path.Combine(texDir, tn), ImageFormat.Png);
                }
            }
            int included = 0;
            foreach (TriRec t in Tris)
            {
                if (include != null && !include(t.zone)) continue;
                List<TriRec> l;
                if (!byMat.TryGetValue(t.mat, out l)) { l = new List<TriRec>(); byMat[t.mat] = l; }
                l.Add(t);
                included++;
            }

            int objects = 0;
            using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.ReadWrite))
            using (BinaryWriter w = new BinaryWriter(fs))
            {
                ThreeDsChunk cw = new ThreeDsChunk(fs, w);
                long main = cw.Begin(0x4D4D);
                long edit = cw.Begin(0x3D3D);
                long ver = cw.Begin(0x0002);
                w.Write((uint)3);
                cw.End(ver);

                // 每种材质一个 3DS 材质块，颜色取 MAT.Init 里的 RGB
                foreach (KeyValuePair<int, List<TriRec>> kv in byMat)
                {
                    int[] rgb = new int[] { 190, 190, 190, 0 };
                    if (MAT.Rgb.ContainsKey(kv.Key)) rgb = MAT.Rgb[kv.Key];
                    string mn = "M" + kv.Key;
                    long mat = cw.Begin(0xAFFF);
                    cw.NameChunk(0xA000, mn);
                    long amb = cw.Begin(0xA010);
                    long a11 = cw.Begin(0x0011); w.Write((byte)rgb[0]); w.Write((byte)rgb[1]); w.Write((byte)rgb[2]); cw.End(a11);
                    long a12 = cw.Begin(0x0012); w.Write((byte)rgb[0]); w.Write((byte)rgb[1]); w.Write((byte)rgb[2]); cw.End(a12);
                    cw.End(amb);
                    long diff = cw.Begin(0xA020);
                    long col = cw.Begin(0x0010);
                    w.Write((byte)rgb[0]); w.Write((byte)rgb[1]); w.Write((byte)rgb[2]);
                    cw.End(col);
                    long col11 = cw.Begin(0x0011);
                    w.Write((byte)rgb[0]); w.Write((byte)rgb[1]); w.Write((byte)rgb[2]);
                    cw.End(col11);
                    long col12 = cw.Begin(0x0012);
                    w.Write((byte)rgb[0]); w.Write((byte)rgb[1]); w.Write((byte)rgb[2]);
                    cw.End(col12);
                    cw.End(diff);
                    long spec = cw.Begin(0xA030);
                    long s11 = cw.Begin(0x0011); w.Write((byte)255); w.Write((byte)255); w.Write((byte)255); cw.End(s11);
                    cw.End(spec);
                    // 与 HotMap 示例 3DS 相同的 A200 贴图块布局：7 字符文件名 + 空终止
                    long map = cw.Begin(0xA200);
                    w.Write(new byte[] { 0x30, 0x00, 0x08, 0x00, 0x00, 0x00, 0x64, 0x00, 0x00, 0xA3, 0x0E, 0x00, 0x00, 0x00 });
                    string tx = texNames.ContainsKey(kv.Key) ? texNames[kv.Key] : "T00.PNG";
                    cw.Name(tx);
                    w.Write(new byte[] { 0x51, 0xA3, 0x08, 0x00, 0x00, 0x00, 0x00, 0x00 });
                    w.Write(new byte[] { 0x53, 0xA3, 0x0A, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 });
                    cw.End(map);
                    if (rgb[3] > 0)
                    {
                        long tr = cw.Begin(0xA050);
                        w.Write((float)rgb[3] / 100f);
                        cw.End(tr);
                    }
                    cw.End(mat);
                }

                foreach (KeyValuePair<int, List<TriRec>> kv in byMat)
                {
                    string mn = "M" + kv.Key;
                    List<TriRec> list = kv.Value;
                    List<float[]> verts = new List<float[]>();
                    List<int[]> faces = new List<int[]>();
                    Dictionary<long, int> map = new Dictionary<long, int>();
                    int triIndex = 0;

                    for (int i = 0; i < list.Count; i++)
                    {
                        TriRec t = list[i];
                        long[] keys = new long[] { Key(t.ax, t.ay, t.az), Key(t.bx, t.by, t.bz), Key(t.cx, t.cy, t.cz) };
                        int newCount = 0;
                        for (int k = 0; k < 3; k++) if (!map.ContainsKey(keys[k])) newCount++;
                        if ((verts.Count + newCount > 60000 || faces.Count >= 60000) && faces.Count > 0)
                        {
                            objects++;
                            cw.WriteMesh(prefix + objects.ToString("0000"), verts, faces, mn);
                            verts = new List<float[]>();
                            faces = new List<int[]>();
                            map = new Dictionary<long, int>();
                        }

                        int[] idx = new int[3];
                        float[][] ps = new float[][] {
                            new float[] { t.ax, t.ay, t.az },
                            new float[] { t.bx, t.by, t.bz },
                            new float[] { t.cx, t.cy, t.cz }
                        };
                        for (int k = 0; k < 3; k++)
                        {
                            int id;
                            if (!map.TryGetValue(keys[k], out id))
                            {
                                id = verts.Count;
                                verts.Add(ps[k]);
                                map[keys[k]] = id;
                            }
                            idx[k] = id;
                        }
                        faces.Add(idx);
                        triIndex++;
                    }
                    if (faces.Count > 0)
                    {
                        objects++;
                        cw.WriteMesh(prefix + objects.ToString("0000"), verts, faces, mn);
                    }
                }

                cw.End(edit);
                cw.End(main);
                w.Flush();
            }

            long bytes = new FileInfo(path).Length;
            string s = "3ds " + path + " tris=" + included + " objects=" + objects + " bytes=" + bytes;
            Log.W(s);
            return s;
        }

        static long Key(float x, float y, float z)
        {
            long qx = (long)Math.Round((double)x * 1000.0) + 1048576L;
            long qy = (long)Math.Round((double)y * 1000.0) + 1048576L;
            long qz = (long)Math.Round((double)z * 1000.0) + 1048576L;
            return qx | (qy << 21) | (qz << 42);
        }
    }

    class ThreeDsChunk
    {
        readonly FileStream _fs;
        readonly BinaryWriter _w;

        public ThreeDsChunk(FileStream fs, BinaryWriter w) { _fs = fs; _w = w; }

        public long Begin(int id)
        {
            long p = _fs.Position;
            _w.Write((ushort)id);
            _w.Write((uint)0);
            return p;
        }

        public void End(long start)
        {
            _w.Flush();
            long end = _fs.Position;
            _fs.Position = start + 2;
            _w.Write((uint)(end - start));
            _fs.Position = end;
        }

        public void Name(string s)
        {
            byte[] b = Encoding.ASCII.GetBytes(s);
            _w.Write(b);
            _w.Write((byte)0);
        }

        public void NameChunk(int id, string s)
        {
            long p = Begin(id);
            Name(s);
            End(p);
        }

        public void WriteMesh(string name, List<float[]> verts, List<int[]> faces, string matName)
        {
            long obj = Begin(0x4000);
            Name(name);
            long mesh = Begin(0x4100);
            long v = Begin(0x4110);
            _w.Write((ushort)verts.Count);
            foreach (float[] p in verts) { _w.Write(p[0]); _w.Write(p[1]); _w.Write(p[2]); }
            End(v);
            long f = Begin(0x4120);
            _w.Write((ushort)faces.Count);
            foreach (int[] t in faces)
            {
                _w.Write((ushort)t[0]); _w.Write((ushort)t[1]); _w.Write((ushort)t[2]);
                _w.Write((ushort)0);
            }
            End(f);
            long m = Begin(0x4130);
            Name(matName);
            _w.Write((ushort)faces.Count);
            for (int i = 0; i < faces.Count; i++) _w.Write((ushort)i);
            End(m);
            End(mesh);
            End(obj);
        }
    }
}
