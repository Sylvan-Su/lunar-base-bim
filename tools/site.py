# -*- coding: utf-8 -*-
"""从 LOLA 5 m 极区 DEM 里挑一个"能建 + 有地形"的 6 km 场地，结果写 site.json。"""
import json
import sys
import numpy as np
from PIL import Image

DEM = sys.argv[1] if len(sys.argv) > 1 else r"D:\Desktop\BIM课程\data\pgda_site04\Site04_5mpp_surf.tif"
OUT = sys.argv[2] if len(sys.argv) > 2 else r"D:\Desktop\BIM课程\models\site.json"

img = Image.open(DEM)
a = np.array(img, dtype=np.float32, copy=True)
a[a < -1e5] = np.nan
a -= np.nanmin(a)                       # 米

px = int(6000 / 5)                      # 1200 px = 6 km
cs = int(300 / 5)                       # 300 px = 1.5 km 中心区
ny, nx = a.shape

def slope_rms(w):
    gy, gx = np.gradient(w, 5.0, 5.0)
    return float(np.degrees(np.arctan(np.sqrt(gx ** 2 + gy ** 2))).std() + np.degrees(np.arctan(np.sqrt(gx ** 2 + gy ** 2))).mean())

rows = []
for iy in range(0, ny - px, 60):
    for ix in range(0, nx - px, 60):
        w = a[iy:iy + px:12, ix:ix + px:12]        # 60 m 抽样做粗筛
        if np.isnan(w).any():
            continue
        relief = float(w.max() - w.min())
        if not (200 < relief < 800):
            continue
        c = a[iy + (px - cs) // 2: iy + (px + cs) // 2, ix + (px - cs) // 2: ix + (px + cs) // 2]
        if np.isnan(c).any():
            continue
        gy, gx = np.gradient(c, 5.0, 5.0)
        sl = np.degrees(np.arctan(np.sqrt(gx ** 2 + gy ** 2)))
        flat = float(sl.mean())
        if flat > 8.0:                                # 中心 1.5 km 平均坡度上限
            continue
        rows.append((flat, relief, iy, ix, float(sl.max())))

rows.sort(key=lambda r: r[0] - 0.004 * r[1])          # 越平越好，同时奖励起伏
print("候选数", len(rows))
for r in rows[:8]:
    print("  flat=%.2f° relief=%.0f m max=%.1f° iy=%d ix=%d" % (r[0], r[1], r[4], r[2], r[3]))

flat, relief, iy, ix, slmax = rows[0]
c = a[iy + (px - cs) // 2: iy + (px + cs) // 2, ix + (px - cs) // 2: ix + (px + cs) // 2]
z0 = float(np.nanmin(a[iy:iy + px, ix:ix + px]))
site = dict(iy0=int(iy), ix0=int(ix), px=int(px), flat_deg=round(flat, 2), flat_max_deg=round(slmax, 1),
            relief_m=round(relief, 1), zmin_m=round(z0, 2), resolution_m=5.0,
            extent_m=6000.0, center_elev_m=round(float(np.nanmean(c)) - z0, 1))
with open(OUT, "w", encoding="utf-8") as f:
    json.dump(site, f, ensure_ascii=False, indent=2)
print("选定:", site)
