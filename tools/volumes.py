# -*- coding: utf-8 -*-
"""按分层点文件统计各层体积与场地统计量，供报告表格使用。"""
import numpy as np, os

M = r"D:\Desktop\BIM课程\models"
def load(name):
    p = np.loadtxt(os.path.join(M, name), delimiter=",", encoding="utf-8")
    return p.reshape(int(round(len(p) ** 0.5)), -1, 3)

top = load("surface_top.csv")
ny, nx = top.shape[0], top.shape[1]
cell = 50.0 * 50.0
area = (nx - 1) * (ny - 1) * cell

z = lambda g: g[:, :, 2]
Ztop, Z1, Z2, Z3 = z(top), z(load("surface_soil_base.csv")), z(load("surface_ejecta_base.csv")), z(load("surface_model_base.csv"))

print("网格 %d x %d  单元面积 %.0f m2  场地面积 %.3f km2" % (ny, nx, cell, area / 1e6))
print("顶面高程 %.1f ~ %.1f m，起伏 %.1f m" % (Ztop.min(), Ztop.max(), Ztop.max() - Ztop.min()))

for name, a, b in (("月壤层", Ztop, Z1), ("溅射角砾岩层", Z1, Z2), ("基岩层", Z2, Z3)):
    v = np.abs(a - b).sum() * cell
    print("%-8s 平均厚度 %.1f m  体积 %.2e m3 (%.2f km3)" % (name, np.abs(a - b).mean(), v, v / 1e9))

# 坡度统计
gy, gx = np.gradient(Ztop, 50.0, 50.0)
sl = np.degrees(np.arctan(np.sqrt(gx ** 2 + gy ** 2)))
print("坡度 均值 %.2f°  中位数 %.2f°  P90 %.2f°  最大 %.2f°" % (sl.mean(), np.median(sl), np.percentile(sl, 90), sl.max()))
print("坡度<10° 的面积占比 %.1f%%" % ((sl < 10).mean() * 100))
