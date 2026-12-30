using System;
using System.IO;
using System.Reflection;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Events;

namespace LunarBIM
{
    public class App : IExternalApplication
    {
        static readonly string Flag = Path.Combine(Log.Dir, "AUTORUN.txt");

        public Result OnStartup(UIControlledApplication app)
        {
            try
            {
                try { app.CreateRibbonTab("月面基地"); } catch { }
                RibbonPanel p = app.CreateRibbonPanel("月面基地", "建造与出图");
                string asm = Assembly.GetExecutingAssembly().Location;

                PushButtonData b1 = new PushButtonData("LunarBuild", "生成综合基地", asm, "LunarBIM.CmdBuild");
                b1.ToolTip = "按当前设计参数重新生成整套月面基地（约 1–3 分钟）";
                p.AddItem(b1);

                PushButtonData b2 = new PushButtonData("LunarExport", "导出效果图", asm, "LunarBIM.CmdExport");
                b2.ToolTip = "把“总览/半剖/各层/舱室”等视图导出为 PNG";
                p.AddItem(b2);

                PushButtonData b3 = new PushButtonData("LunarGeo", "生成对应地质模型", asm, "LunarBIM.CmdGeo");
                b3.ToolTip = "用同一坐标系生成 600 m×300 m 的三层月面地质模型，并与基地平面轮廓对应";
                p.AddItem(b3);

                Log.W("ribbon ready");
            }
            catch (Exception ex)
            {
                Log.W("ribbon fail: " + ex.Message);
            }

            app.Idling += OnIdle;
            Log.W("startup");
            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication app)
        {
            app.Idling -= OnIdle;
            return Result.Succeeded;
        }

        static void OnIdle(object sender, IdlingEventArgs e)
        {
            try
            {
                if (!File.Exists(Flag)) return;
                string mode = "BUILD";
                try { mode = File.ReadAllText(Flag).Trim(); } catch { }
                File.Delete(Flag);
                UIApplication uiApp = sender as UIApplication;
                if (uiApp == null) { Log.W("idle sender not UIApplication"); return; }
                uiApp.Idling -= OnIdle;
                Log.W("autorun start");
                string path = string.Equals(mode, "GEO", StringComparison.OrdinalIgnoreCase)
                    ? GeoModel.Run(uiApp) : Build.Run(uiApp);
                Log.W("autorun ok " + path);
            }
            catch (Exception ex)
            {
                Log.W("autorun err " + ex);
            }
        }
    }

    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public class CmdBuild : IExternalCommand
    {
        public Result Execute(ExternalCommandData cd, ref string message, ElementSet elements)
        {
            try
            {
                string path = Build.Run(cd.Application);
                TaskDialog.Show("月面基地", "已生成并已打开：\n" + path);
                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                Log.W("cmd build err " + ex);
                message = ex.Message;
                TaskDialog.Show("月面基地 - 失败", ex.Message);
                return Result.Failed;
            }
        }
    }

    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public class CmdExport : IExternalCommand
    {
        public Result Execute(ExternalCommandData cd, ref string message, ElementSet elements)
        {
            try
            {
                UIDocument uidoc = cd.Application.ActiveUIDocument;
                if (uidoc == null) { message = "请先打开月面基地项目"; return Result.Failed; }
                Views.ExportAll(uidoc);
                TaskDialog.Show("月面基地", "图片已导出到：\n" + Views.PngDir);
                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                Log.W("cmd export err " + ex);
                message = ex.Message;
                return Result.Failed;
            }
        }
    }

    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public class CmdGeo : IExternalCommand
    {
        public Result Execute(ExternalCommandData cd, ref string message, ElementSet elements)
        {
            try
            {
                string path = GeoModel.Run(cd.Application);
                TaskDialog.Show("月面地质", "已生成并已打开：\n" + path);
                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                Log.W("cmd geo err " + ex);
                message = ex.Message;
                TaskDialog.Show("月面地质 - 失败", ex.Message);
                return Result.Failed;
            }
        }
    }
}
