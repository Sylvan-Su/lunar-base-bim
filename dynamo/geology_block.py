# -*- coding: utf-8 -*-
# Dynamo for Revit 2020 / IronPython 2.7
# 作用：读 4 个分层点文件，生成 3 个封闭实体（月壤层 / 溅射角砾岩层 / 基岩层）作为 DirectShape。
# 用法：Dynamo 新建 → 拖一个 Python Script 节点 → 双击 → 全选清空 → 粘贴本文件 → Run。
import clr
import System
clr.AddReference('RevitAPI')
clr.AddReference('RevitServices')
from Autodesk.Revit.DB import (TessellatedShapeBuilder, TessellatedShapeBuilderOutcome, TessellatedFace,
                               XYZ, ElementId, DirectShape, BuiltInCategory, BuiltInParameter, Transaction)
from RevitServices.Persistence import DocumentManager

doc = DocumentManager.Instance.CurrentDBDocument
M2FT = 3.280839895
BASE = r"D:\Desktop\BIM课程\models"
ID = ElementId.InvalidElementId


def load_grid(name):
    lines = System.IO.File.ReadAllLines(System.IO.Path.Combine(BASE, name))
    pts = []
    for s in lines:
        s = s.strip()
        if not s:
            continue
        a = s.split(',')
        pts.append((float(a[0]), float(a[1]), float(a[2])))
    xs = sorted(set(p[0] for p in pts))
    ys = sorted(set(p[1] for p in pts))
    xi = dict((v, i) for i, v in enumerate(xs))
    yi = dict((v, i) for i, v in enumerate(ys))
    z = [[0.0] * len(xs) for _ in range(len(ys))]
    for x, y, v in pts:
        z[yi[y]][xi[x]] = v
    return xs, ys, z


def X(x, y, z):
    return XYZ(x * M2FT, y * M2FT, z * M2FT)


def quad(b, p0, p1, p2, p3):
    b.AddFace(TessellatedFace([p0, p1, p2], ID))
    b.AddFace(TessellatedFace([p0, p2, p3], ID))


def build_layer(top, bot, name):
    xs, ys, ZT = top
    _, _, ZB = bot
    nx, ny = len(xs), len(ys)
    b = TessellatedShapeBuilder()
    b.OpenConnectedFaceSet(True)
    # 上下两个曲面
    for j in range(ny - 1):
        for i in range(nx - 1):
            x0, x1, y0, y1 = xs[i], xs[i + 1], ys[j], ys[j + 1]
            quad(b, X(x0, y0, ZT[j][i]), X(x1, y0, ZT[j][i + 1]),
                 X(x1, y1, ZT[j + 1][i + 1]), X(x0, y1, ZT[j + 1][i]))
            quad(b, X(x0, y0, ZB[j][i]), X(x0, y1, ZB[j][i]),
                 X(x1, y1, ZB[j + 1][i + 1]), X(x1, y0, ZB[j][i + 1]))
    # 四条侧壁
    for i in range(nx - 1):
        x0, x1 = xs[i], xs[i + 1]
        quad(b, X(x0, ys[0], ZT[0][i]), X(x1, ys[0], ZT[0][i + 1]),
             X(x1, ys[0], ZB[0][i + 1]), X(x0, ys[0], ZB[0][i]))
        quad(b, X(x0, ys[-1], ZT[-1][i]), X(x0, ys[-1], ZB[-1][i]),
             X(x1, ys[-1], ZB[-1][i + 1]), X(x1, ys[-1], ZT[-1][i + 1]))
    for j in range(ny - 1):
        y0, y1 = ys[j], ys[j + 1]
        quad(b, X(xs[0], y0, ZT[j][0]), X(xs[0], y0, ZB[j][0]),
             X(xs[0], y1, ZB[j + 1][0]), X(xs[0], y1, ZT[j + 1][0]))
        quad(b, X(xs[-1], y0, ZT[j][-1]), X(xs[-1], y1, ZT[j + 1][-1]),
             X(xs[-1], y1, ZB[j + 1][-1]), X(xs[-1], y0, ZB[j][-1]))
    b.Build()
    res = b.GetBuildResult()
    if res.Outcome != TessellatedShapeBuilderOutcome.Solid:
        return None
    ds = DirectShape.CreateElement(doc, ElementId(BuiltInCategory.OST_GenericModel))
    ds.SetShape(res.GetGeometricalObjects())
    ds.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS).Set(name)
    return ds


top = load_grid("surface_top_100m.csv")
soil = load_grid("surface_soil_base_100m.csv")
ejec = load_grid("surface_ejecta_base_100m.csv")
base = load_grid("surface_model_base_100m.csv")

t = Transaction(doc, "geology block")
t.Start()
made = []
made.append(build_layer(top, soil, u"月壤层 12 m"))
made.append(build_layer(soil, ejec, u"溅射角砾岩层 120 m"))
made.append(build_layer(ejec, base, u"基岩层 168 m"))
t.Commit()

OUT = [d.Id.IntegerValue if d else -1 for d in made]
