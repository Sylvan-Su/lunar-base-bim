using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace LunarBIM
{
    // 生成一套可交付的三维视图，并逐张导出 PNG
    public static class Views
    {
        public static readonly string PngDir = @"D:\BIM课程\figs\基地渲染";
        public static readonly string StarPath = @"D:\BIM课程\figs\星空背景.png";

        static ExternalEvent _exportEvent;

        class ExportHandler : IExternalEventHandler
        {
            public void Execute(UIApplication app)
            {
                try
                {
                    UIDocument uidoc = app.ActiveUIDocument;
                    if (uidoc == null) { Log.W("export err: no active document"); return; }
                    ExportAll(uidoc);
                }
                catch (Exception ex)
                {
                    Log.W("export err " + ex);
                }
            }

            public string GetName() { return "LunarBIM Export"; }
        }

        // Idling 里不能直接切 ActiveView，排到外部事件里再做
        public static void RequestExport(UIApplication app)
        {
            if (_exportEvent == null) _exportEvent = ExternalEvent.Create(new ExportHandler());
            _exportEvent.Raise();
            Log.W("export queued");
        }

        static readonly Color SkyDark = new Color(2, 3, 8);
        static readonly Color HorDark = new Color(12, 18, 32);
        static readonly Color GndDark = new Color(6, 8, 12);
        static readonly Color SkyLight = new Color(244, 246, 249);
        static readonly Color HorLight = new Color(226, 230, 236);
        static readonly Color GndLight = new Color(206, 211, 218);

        public static void ExportAll(UIDocument uidoc)
        {
            Document doc = uidoc.Document;
            Directory.CreateDirectory(PngDir);
            ViewFamilyType vft = new FilteredElementCollector(doc)
                .OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>()
                .FirstOrDefault(x => x.ViewFamily == ViewFamily.ThreeDimensional);
            if (vft == null) throw new Exception("找不到三维视图类型");

            List<View3D> list = new List<View3D>();
            using (Transaction t = new Transaction(doc, "基地视图"))
            {
                t.Start();
                // 默认的三维视图改成“打开就能看”的着色总览，并保存到 rvt
                View3D def = new FilteredElementCollector(doc).OfClass(typeof(View3D))
                    .Cast<View3D>().FirstOrDefault(x => !x.IsTemplate &&
                        (x.Name == "{三维}" || x.Name == "三维" || x.Name == "三维视图" || x.Name == "3D View"));
                // 无论默认视图叫什么，先把所有三维视图切成着色，避免一打开就是线框
                foreach (View3D vv in new FilteredElementCollector(doc).OfClass(typeof(View3D)).Cast<View3D>())
                {
                    if (vv.IsTemplate) continue;
                    vv.DisplayStyle = DisplayStyle.Shading;
                    if (vv.ShadowIntensity <= 0) vv.ShadowIntensity = 25;
                }
                if (def != null)
                {
                    def.Name = "★ 打开先看-总览（着色）";
                    Setup(def, new double[] { 190, -235, 140 }, new double[] { 0, -5, 20 },
                        new double[] { -200, -200, -6, 200, 200, 250 }, XYZ.BasisZ, true);
                    def.IsSectionBoxActive = false;
                    Log.W("default 3d view styled: " + def.Name);
                }
                // 总览：低机位英雄视角 + 高空轴测 + 正俯视
                list.Add(Iso(doc, vft, "总览-英雄", new double[] { 190, -235, 140 }, new double[] { 0, -5, 20 },
                    new double[] { -200, -200, -6, 200, 200, 250 }, true));
                list.Add(Iso(doc, vft, "总览-轴测", new double[] { 235, -255, 165 }, new double[] { 0, 0, 14 },
                    new double[] { -202, -202, -8, 202, 202, 250 }, true));
                list.Add(Top(doc, vft, "总览-俯视", -200, -200, -6, 200, 200, 20, true));

                // 核心舱剖切
                list.Add(Iso(doc, vft, "核心舱-半剖", new double[] { 118, -102, 76 }, new double[] { 0, 0, 12 },
                    new double[] { -30, -30, -2, 1.5, 30, 40 }, true));
                list.Add(Iso(doc, vft, "核心舱-一层剖轴测", new double[] { 34, 34, 30 }, new double[] { 0, 0, 1.5 },
                    new double[] { -1, -1, -1, 24, 24, 4.4 }, false));
                list.Add(Iso(doc, vft, "核心舱-二层剖轴测", new double[] { 34, 34, 34 }, new double[] { 0, 0, 7 },
                    new double[] { -1, -1, 4.9, 24, 24, 9.6 }, false));
                View3D v3f = Iso(doc, vft, "核心舱-三层剖轴测", new double[] { 30, -30, 34 }, new double[] { 0, 0, 13.2 },
                    new double[] { -1, -1, 10.7, 24, 24, 17.6 }, false);
                HideZones(doc, v3f, "核心舱-壳体与基础", "外立面-舷窗与灯带");
                list.Add(v3f);
                list.Add(Top(doc, vft, "核心舱-一层", -30, -30, -1, 30, 30, 4.4, false));
                list.Add(Top(doc, vft, "核心舱-二层", -30, -30, 4.9, 30, 30, 9.6, false));
                list.Add(Top(doc, vft, "核心舱-三层", -30, -30, 10.7, 30, 30, 17.6, false));

                // 室内近景
                list.Add(Persp(doc, vft, "指挥中心", new double[] { 7, 12, 2.4 }, new double[] { 0, 22, 2.6 },
                    new double[] { -2, 6, -1, 26, 26, 4.6 }, false));
                list.Add(Persp(doc, vft, "休眠舱", new double[] { -16.5, 3.0, 6.7 }, new double[] { -7.0, 17.5, 6.2 },
                    new double[] { -24, -24, 4.9, 24, 24, 9.6 }, false));
                list.Add(Persp(doc, vft, "休闲层", new double[] { 6.5, 9.0, 12.35 }, new double[] { 14, 20, 12.05 },
                    new double[] { -0.5, -0.5, 10.7, 24, 24, 17.6 }, false));
                list.Add(Persp(doc, vft, "休闲层-观景", new double[] { -5.0, -8.5, 12.35 }, new double[] { -17, -19, 12.2 },
                    new double[] { -24, -24, 10.7, 24, 24, 17.6 }, false));
                list.Add(Iso(doc, vft, "宇航服舱-剖轴测", new double[] { 62, 24, 12 }, new double[] { 62, 0, 1.3 },
                    new double[] { 52, -9, -0.5, 72, 9, 2.8 }, false));
                list.Add(Persp(doc, vft, "宇航服舱", new double[] { 62, 16, 7.5 }, new double[] { 62, 0, 1.4 },
                    new double[] { 52, -9, -0.5, 72, 9, 4.6 }, false));

                // 温室与机库
                list.Add(Persp(doc, vft, "温室", new double[] { 4, 90, 1.75 }, new double[] { 2, 116, 2.4 },
                    new double[] { -20, 82, -1, 20, 126, 20 }, false));
                list.Add(Iso(doc, vft, "温室-剖轴测", new double[] { 0, 132, 12 }, new double[] { 0, 102, 1.5 },
                    new double[] { -18, 84, -1, 18, 104, 10 }, false));
                list.Add(Persp(doc, vft, "机库", new double[] { 0, -125, 2.2 }, new double[] { 0, -100, 3.0 },
                    new double[] { -14, -114, -1, 14, -70, 14 }, false));
                list.Add(Iso(doc, vft, "机库-剖轴测", new double[] { 0, -58, 10 }, new double[] { 0, -102, 2 },
                    new double[] { -13, -114, -0.5, 13, -95, 10 }, false));

                // 场地与车队
                list.Add(Iso(doc, vft, "月球车队", new double[] { 130, -100, 28 }, new double[] { 75, -56, 2 },
                    new double[] { 45, -100, -2, 125, -25, 35 }, false));
                list.Add(Iso(doc, vft, "着陆区", new double[] { 95, -235, 50 }, new double[] { 25, -165, 10 },
                    new double[] { -45, -225, -2, 110, -125, 60 }, false));
                list.Add(Iso(doc, vft, "能源与ISRU", new double[] { -150, -20, 55 }, new double[] { -80, 30, 2 },
                    new double[] { -175, -55, -2, -25, 110, 40 }, false));
                // 扩建：北侧三层综合楼 + 火箭卫星区
                list.Add(Iso(doc, vft, "总览-北侧", new double[] { 170, 270, 120 }, new double[] { 0, 80, 15 },
                    new double[] { -210, -210, -8, 210, 230, 250 }, true));
                list.Add(Iso(doc, vft, "综合楼-剖轴测", new double[] { 55, 110, 38 }, new double[] { 0, 152, 6 },
                    new double[] { -30, 148, -2, 30, 166, 16 }, false));
                list.Add(Persp(doc, vft, "综合楼-内部", new double[] { 0, 134, 4.5 }, new double[] { 0, 152, 4.0 },
                    new double[] { -20, 139, -1, 20, 161, 12 }, false));
                list.Add(Iso(doc, vft, "火箭卫星区", new double[] { 165, -150, 80 }, new double[] { 110, -70, 15 },
                    new double[] { 60, -175, -2, 180, -20, 70 }, false));
                list.Add(Iso(doc, vft, "卫星区", new double[] { 150, 80, 45 }, new double[] { 88, 25, 4 },
                    new double[] { 60, -10, -2, 170, 80, 45 }, false));
                list.Add(Iso(doc, vft, "星环-总览", new double[] { 150, -190, 55 }, new double[] { 0, 0, 20 },
                    new double[] { -115, -115, -6, 115, 115, 120 }, false));
                list.Add(Iso(doc, vft, "星环-剖轴测", new double[] { 95, -95, 50 }, new double[] { 0, 0, 12 },
                    new double[] { -115, -115, -3, 2, 115, 80 }, false));
                list.Add(Iso(doc, vft, "星环-核心", new double[] { 95, -120, 45 }, new double[] { 0, 0, 16 },
                    new double[] { -55, -55, -6, 55, 55, 50 }, false));
                list.Add(Persp(doc, vft, "星环-连桥", new double[] { 34, 34, 11.4 }, new double[] { 60, 60, 11.2 },
                    new double[] { 22, 22, 4, 66, 66, 24 }, false));
                list.Add(Persp(doc, vft, "通道-舱门", new double[] { 34, 34, 2.6 }, new double[] { 46, 46, 2.2 },
                    new double[] { -200, -200, -2, 200, 200, 20 }, true));
                list.Add(Iso(doc, vft, "入口-CHINA", new double[] { 92, 14, 10 }, new double[] { 72, 0, 5.5 },
                    new double[] { 62, -16, -1, 104, 16, 18 }, false));
                list.Add(Persp(doc, vft, "宇航服-细节", new double[] { 64.5, -1.0, 1.65 }, new double[] { 68.2, -3.2, 1.55 },
                    new double[] { 61, -6, 0.2, 71, 2, 3.4 }, false));
                list.Add(Iso(doc, vft, "陨石坑广场", new double[] { 144, 116, 28 }, new double[] { 118, 92, -0.5 },
                    new double[] { 96, 70, -6, 146, 116, 32 }, false));
                list.Add(Persp(doc, vft, "卫星洁净间", new double[] { 112, 58, 12 }, new double[] { 95, 42, 2.8 },
                    new double[] { 80, 30, -1, 112, 56, 18 }, false));
                list.Add(Persp(doc, vft, "国旗特写", new double[] { 82, 9.4, 5.6 }, new double[] { 75, 9.4, 5.6 },
                    new double[] { 72, 5, 3.5, 84, 13, 8 }, false));

                t.Commit();
            }

            foreach (View3D v in list)
            {
                try
                {
                    uidoc.ActiveView = v;
                    uidoc.RefreshActiveView();
                    ImageExportOptions io = new ImageExportOptions();
                    io.ExportRange = ExportRange.CurrentView;
                    io.FilePath = Path.Combine(PngDir, v.Name);
                    io.HLRandWFViewsFileType = ImageFileType.PNG;
                    io.ShadowViewsFileType = ImageFileType.PNG;
                    io.ImageResolution = ImageResolution.DPI_300;
                    io.ZoomType = ZoomFitType.FitToPage;
                    io.FitDirection = FitDirectionType.Horizontal;
                    io.PixelSize = 2200;
                    doc.ExportImage(io);
                    Log.W("export " + v.Name + " -> " + io.FilePath);
                }
                catch (Exception ex)
                {
                    Log.W("export fail " + v.Name + ": " + ex.Message);
                }
            }
            try
            {
                uidoc.ActiveView = list[0];
                uidoc.RefreshActiveView();
            }
            catch { }
            // 视图是在 rvt 保存之后才创建的，这里必须再存一次，否则项目浏览器里看不到
            try
            {
                doc.Save();
                Log.W("views saved to rvt");
            }
            catch (Exception ex)
            {
                Log.W("save views err " + ex.Message);
            }
        }

        // 剖轴测里按 DirectShape 名称隐藏外壳，露出内部
        static void HideZones(Document doc, View3D v, params string[] names)
        {
            List<ElementId> ids = new List<ElementId>();
            foreach (Element e in new FilteredElementCollector(doc).OfClass(typeof(DirectShape)))
            {
                if (e.Name != null && names.Contains(e.Name)) ids.Add(e.Id);
            }
            if (ids.Count > 0) v.HideElements(ids);
        }

        static View3D Iso(Document doc, ViewFamilyType vft, string name, double[] eye, double[] tgt, double[] b, bool dark)
        {
            View3D v = View3D.CreateIsometric(doc, vft.Id);
            v.Name = name;
            Setup(v, eye, tgt, b, XYZ.BasisZ, dark);
            return v;
        }

        static View3D Persp(Document doc, ViewFamilyType vft, string name, double[] eye, double[] tgt, double[] b, bool dark)
        {
            View3D v = View3D.CreatePerspective(doc, vft.Id);
            v.Name = name;
            Setup(v, eye, tgt, b, XYZ.BasisZ, dark);
            return v;
        }

        static View3D Top(Document doc, ViewFamilyType vft, string name, double x0, double y0, double z0, double x1, double y1, double z1, bool dark)
        {
            View3D v = View3D.CreateIsometric(doc, vft.Id);
            v.Name = name;
            Setup(v, new double[] { 0, 0, 300 }, new double[] { 0, 0, 0 },
                new double[] { x0, y0, z0, x1, y1, z1 }, XYZ.BasisY, dark);
            return v;
        }

        static void Setup(View3D v, double[] eye, double[] tgt, double[] b, XYZ up, bool dark)
        {
            XYZ e = G.Q(G.P(eye[0], eye[1], eye[2]));
            XYZ t = G.Q(G.P(tgt[0], tgt[1], tgt[2]));
            XYZ f = G.Unit(G.Sub(t, e));
            // 相机 up 必须与视线严格垂直，否则 Revit 抛 ArgumentsInconsistentException
            XYZ u = G.Unit(G.Sub(up, G.Mul(f, G.Dot(up, f))));
            if (G.Len(u) < 1e-6) u = XYZ.BasisY;
            v.SetOrientation(new ViewOrientation3D(e, u, f));

            BoundingBoxXYZ bb = new BoundingBoxXYZ();
            bb.Transform = Transform.Identity;
            bb.Min = G.Q(G.P(b[0], b[1], b[2]));
            bb.Max = G.Q(G.P(b[3], b[4], b[5]));
            v.SetSectionBox(bb);
            v.IsSectionBoxActive = true;

            v.DisplayStyle = DisplayStyle.Shading;
            v.DetailLevel = ViewDetailLevel.Fine;
            v.ShadowIntensity = dark ? 70 : 35;
            if (dark)
            {
                if (File.Exists(StarPath))
                {
                    UV ll = new UV(0, 0);
                    UV ur = new UV(1, 1);
                    v.SetBackground(ViewDisplayBackground.CreateImage(StarPath,
                        ViewDisplayBackgroundImageFlags.FitToScreen, ll, ur));
                }
                else
                {
                    v.SetBackground(ViewDisplayBackground.CreateGradient(SkyDark, HorDark, GndDark));
                }
            }
            else
            {
                v.SetBackground(ViewDisplayBackground.CreateGradient(SkyLight, HorLight, GndLight));
            }
        }
    }
}
