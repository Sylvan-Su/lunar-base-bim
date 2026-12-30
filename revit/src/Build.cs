using System;
using System.Collections.Generic;
using System.IO;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace LunarBIM
{
    // 新建项目 -> 建基地 -> 保存 -> 打开 -> 出图
    public static class Build
    {
        public static readonly string OutDir = @"D:\BIM课程\models\revit";
        public static readonly string Rvt = OutDir + @"\月面基地_综合.rvt";

        public static string Run(UIApplication uiApp)
        {
            Log.W("build begin");
            MeshRecorder.Reset();
            Directory.CreateDirectory(OutDir);
            Application app = uiApp.Application;

            Document doc = app.NewProjectDocument(UnitSystem.Metric);
            if (doc == null) throw new Exception("无法新建项目（可能是样板缺失）");
            Log.W("new doc title=" + doc.Title + " path=" + doc.PathName);

            using (Transaction t = new Transaction(doc, "月面基地"))
            {
                t.Start();
                MAT.Init(doc);
                Site.Build(doc);
                Hub.Build(doc);
                Interiors.Build(doc);
            SciFi.Build(doc);
            Expansion.Build(doc);
            StarRing.Build(doc);
            Symbols.Build(doc);
                t.Commit();
            }

            try
            {
                doc.ProjectInformation.Name = "月面基地 · 综合模型";
                doc.ProjectInformation.Number = "BIM-2026-LUNAR";
                doc.ProjectInformation.Status = "方案设计";
            }
            catch { }

            Log.W("elements=" + new FilteredElementCollector(doc).GetElementCount());
            try
            {
                MeshRecorder.Export3ds(@"D:\BIM课程\models\hotmap\月面基地_综合.3ds", "LB", null);
            }
            catch (Exception ex) { Log.W("hotmap export base fail: " + ex); }

            SaveAsOptions so = new SaveAsOptions();
            so.OverwriteExistingFile = true;
            doc.SaveAs(Rvt, so);
            Log.W("saved " + Rvt);
            // 记录 Revit 警告，交付时用来证明“无模型错误”
            var warns = doc.GetWarnings();
            Log.W("warnings=" + warns.Count);
            for (int wi = 0; wi < warns.Count && wi < 10; wi++)
                Log.W("warn: " + warns[wi].GetDescriptionText());
            doc.Close(false);

            UIDocument uidoc = null;
            try
            {
                uidoc = uiApp.OpenAndActivateDocument(Rvt);
            }
            catch (Exception ex)
            {
                Log.W("open failed: " + ex.Message);
                uidoc = uiApp.ActiveUIDocument;
            }
            if (uidoc == null) throw new Exception("无法打开生成的 rvt");

            Views.RequestExport(uiApp);
            Log.W("build done");
            return Rvt;
        }
    }
}
