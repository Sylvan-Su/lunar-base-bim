# -*- coding: utf-8 -*-
"""把 LOLA 5 m DEM 导成 Revit 地形表面可导入的点文件（局部坐标，米）。"""
import os
import numpy as np
from PIL import Image

DEM = r"D:\Desktop\BIM课程\data\pgda_site04\Site04_5mpp_surf.tif"
OUT = r"D:\Desktop\BIM课程\models"
os.makedirs(OUT, exist_ok=True)

img = Image.open(DEM)
a = np.array(img, dtype=np.float32, copy=True)
a[a < -1e5] = np.nan
a -= np.nanmin(a)                      # 相对图内最低点，米

px = int(6000 / 5)                     # 6 km / 5 m = 1200 px
ny, nx = a.shape
best = None
for iy in range(0, ny - px, 120):
    for ix in range(0, nx - px, 120):
        w = a[iy:iy + px:6, ix:ix + px:6]
        if np.isnan(w).any():
            continue
        rng = float(w.max() - w.min())
        rough = float(np.abs(np.diff(w, axis=0)).mean() + np.abs(np.diff(w, axis=1)).mean())
        if 200 < rng < 550:
            score = abs(rng - 380) + 6.0 * rough
            if best is None or score < best[0]:
                best = (score, iy, ix, rng)
if best is None:                        # 与示意图同一套回退逻辑，保证窗口一致
    for iy in range(0, ny - px, 120):
        for ix in range(0, nx - px, 120):
            w = a[iy:iy + px:6, ix:ix + px:6]
            if np.isnan(w).any():
                continue
            rng = float(w.max() - w.min())
            rough = float(np.abs(np.diff(w, axis=0)).mean() + np.abs(np.diff(w, axis=1)).mean())
            score = rough
            if best is None or score < best[0]:
                best = (score, iy, ix, rng)
_, iy0, ix0, rng = best

win = a[iy0:iy0 + px, ix0:ix0 + px]
z0 = float(np.nanmin(win))
win = win - z0                          # 场地内最低点 = 0 m 基准
print("window px iy0=%d ix0=%d relief=%.1f m" % (iy0, ix0, rng))

for grid in (100.0, 50.0):
    step = int(round(grid / 5))
    zz = win[::step, ::step]
    ny2, nx2 = zz.shape
    # 局部坐标原点放在场地中心，x 东、y 北
    xs = (np.arange(nx2) - (nx2 - 1) / 2.0) * grid
    ys = ((ny2 - 1) / 2.0 - np.arange(ny2)) * grid   # 图像行号向下 = 向南
    X, Y = np.meshgrid(xs, ys)
    pts = np.column_stack([X.ravel(), Y.ravel(), zz.ravel()])
    fn = os.path.join(OUT, "terrain_%02dm.csv" % int(grid))
    np.savetxt(fn, pts, fmt="%.3f", delimiter=",")
    print("%s  %d 点  %d x %d  步长 %.0f m  z %.2f~%.2f m  %.1f MB"
          % (fn, len(pts), nx2, ny2, grid, zz.min(), zz.max(), os.path.getsize(fn) / 1e6))

# 顺带导出分层界面（供 Dynamo 生成实体用）
step = int(round(50.0 / 5))
zz = win[::step, ::step]
ny2, nx2 = zz.shape
xs = (np.arange(nx2) - (nx2 - 1) / 2.0) * 50.0
ys = ((ny2 - 1) / 2.0 - np.arange(ny2)) * 50.0
X, Y = np.meshgrid(xs, ys)
for name, d in (("top", 0.0), ("soil_base", 12.0), ("ejecta_base", 132.0), ("model_base", 300.0)):
    Z = zz - d
    pts = np.column_stack([X.ravel(), Y.ravel(), Z.ravel()])
    fn = os.path.join(OUT, "surface_%s.csv" % name)
    np.savetxt(fn, pts, fmt="%.3f", delimiter=",")
    print(fn, "%d 点  z %.2f~%.2f" % (len(pts), Z.min(), Z.max()))
