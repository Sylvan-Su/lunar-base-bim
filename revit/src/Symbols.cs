using System;
using Autodesk.Revit.DB;

namespace LunarBIM
{
    // 中国标识：主入口门架、核心环屋面、总装厂房、综合楼入口；中国国旗
    public static class Symbols
    {
        public static void Build(Document doc)
        {
            Zone z = new Zone(doc, "标识-中国国旗与CHINA字样");
            Mesh shell = z.M(MAT.ShellWarm);
            Mesh post = z.M(MAT.Metal);
            Mesh red = z.M(MAT.FlagRed);

            // 1) 主入口门架：气闸与宇航服舱之间的通道上方
            Geo.Box(post, 72.0, 3.42, 2.50, 0.25, 0.25, 5.0, 0, 0);
            Geo.Box(post, 72.0, -3.42, 2.50, 0.25, 0.25, 5.0, 0, 0);
            Geo.Box(post, 72.0, 0, 5.00, 6.90, 0.25, 0.22, 90, 0);
            Parts.ChinaSign(shell, 72.0, 0, 5.02, 90, 1.00);

            // 2) 核心环外侧屋面檐口（0°方向）
            Parts.ChinaSign(shell, 38.15, 0, 16.90, 90, 1.20);

            // 3) 火箭总装厂房南立面
            Parts.ChinaSign(shell, 120.0, -62.35, 18.40, 0, 1.35);

            // 4) 综合楼南入口
            Parts.ChinaSign(shell, 0, 137.70, 4.50, 0, 0.90);

            // 国旗：主入口、综合楼前、着陆区、火箭区、总装厂房
            Parts.ChinaFlag(red, 75.0, 8.5, 0.30, 90, 1.00);
            Parts.ChinaFlag(red, 10.0, 132.0, 0.30, 90, 1.10);
            Parts.ChinaFlag(red, -12.0, -146.0, 0.20, 0, 1.10);
            Parts.ChinaFlag(red, 108.0, -112.0, 0.20, 0, 1.00);
            Parts.ChinaFlag(red, 120.0, -70.0, 0.20, 0, 1.00);

            z.Commit();
        }
    }
}
