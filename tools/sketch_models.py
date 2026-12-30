# -*- coding: utf-8 -*-
"""两个模型的轴测示意图：左=三层地质块体（真实 LOLA 5 m DEM）；右=月面科研站剖切轴测。"""
import numpy as np, matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from mpl_toolkits.mplot3d.art3d import Poly3DCollection
from matplotlib.colors import LightSource
from matplotlib.patches import Patch
from PIL import Image

plt.rcParams["font.sans-serif"] = ["Microsoft YaHei", "SimHei"]
plt.rcParams["axes.unicode_minus"] = False

DEM = r"D:\Desktop\BIM课程\data\pgda_site04\Site04_5mpp_surf.tif"
img = Image.open(DEM)
a = np.array(img, dtype=np.float32, copy=True)
a[a < -1e5] = np.nan
a -= np.nanmin(a)                      # 米，相对最低点

# ---- 选一块 6 km 见方、起伏适中、没有空洞的窗口 ----
px = int(6000 / 5)                     # 5 m/px -> 1200 px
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
if best is None:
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
z = a[iy0:iy0 + px:12, ix0:ix0 + px:12] / 1000.0        # km
ny, nx = z.shape
L = 6.0
x = np.linspace(0, L, nx)
y = np.linspace(0, L, ny)
X, Y = np.meshgrid(x, y)

T1, T2, BASE = 0.012, 0.132, 0.300
z1, z2 = z - T1, z - T2
zb = np.full_like(z, z.min() - BASE)

fig = plt.figure(figsize=(13.2, 6.2), dpi=230)
ax = fig.add_subplot(1, 2, 1, projection="3d")

ls = LightSource(azdeg=315, altdeg=40)
rgb = ls.shade(z, cmap=plt.cm.Greys_r, vert_exag=60, blend_mode="soft")
ax.plot_surface(X, Y, z, facecolors=rgb, rstride=1, cstride=1,
                linewidth=0, antialiased=True, shade=False)

G = ["0.92", "0.68", "0.40"]
ED = dict(edgecolor="0.15", linewidth=0.5)

def side(fixed, val, along_x, idx):
    if along_x:
        tt = x
        top, m1, m2, bt = z[val, :], z1[val, :], z2[val, :], zb[val, :]
        P = lambda arr: list(zip(tt, np.full_like(tt, y[val]), arr))
    else:
        tt = y
        top, m1, m2, bt = z[:, val], z1[:, val], z2[:, val], zb[:, val]
        P = lambda arr: list(zip(np.full_like(tt, x[val]), tt, arr))
    for lo, hi, c in ((bt, m2, G[2]), (m2, m1, G[1]), (m1, top, G[0])):
        ax.add_collection3d(Poly3DCollection([P(hi) + P(lo)[::-1]], facecolor=c, **ED))

side(0, 0, True, 0)          # y = y[0]
side(0, -1, True, len(y) - 1)
side(1, 0, False, 0)         # x = x[0]
side(1, -1, False, len(x) - 1)

ax.set_xlim(0, L); ax.set_ylim(0, L)
ax.set_zlim(z.min() - BASE - 0.01, z.max() + 0.01)
ax.set_box_aspect((1, 1, 0.46))
ax.view_init(elev=20, azim=-62)
ax.set_axis_off()
ax.set_title("地质模型：6 km 块体的三层结构", fontsize=11.5, pad=-4)

fig.legend(handles=[Patch(facecolor=G[0], edgecolor="0.15", label="月壤层  12 m"),
                    Patch(facecolor=G[1], edgecolor="0.15", label="溅射角砾岩层  120 m"),
                    Patch(facecolor=G[2], edgecolor="0.15", label="基岩（斜长岩）  168 m")],
           loc="lower left", bbox_to_anchor=(0.055, 0.10), frameon=False, fontsize=9.5)

# ---------------- 右：建筑模型（沿 y=0 剖开，看内衬） ----------------
ax2 = fig.add_subplot(1, 2, 2, projection="3d")
R, RIN, RC, HC = 5.0, 3.5, 5.5, 2.5
th = np.linspace(0, np.pi, 121)          # 只保留 y>=0 的一半
phi = np.linspace(0, np.pi / 2, 41)

def half_dome(r, z0, **kw):
    T, P = np.meshgrid(th, phi)
    ax2.plot_surface(r * np.cos(T) * np.sin(P), r * np.sin(T) * np.sin(P),
                     z0 + r * np.cos(P), **kw)

def half_tube(r, z0, z1, **kw):
    T, Z = np.meshgrid(th, [z0, z1])
    ax2.plot_surface(r * np.cos(T), r * np.sin(T), Z, **kw)

def sec_arc(r_out, r_in, c, ec="0.2", lw=0.5, yo=-0.05):
    """y=0 平面上的半环剖面：圆柱段 + 穹顶段"""
    for rr, sgn in ((r_out, 1), (r_in, -1)):
        pass
    xs = np.linspace(-r_out, r_out, 60)
    outer = [(v, yo, HC + np.sqrt(max(r_out ** 2 - v ** 2, 0))) for v in xs]
    inner = [(v, yo, HC + np.sqrt(max(r_in ** 2 - v ** 2, 0))) for v in xs]
    poly = [(-r_out, yo, 0.0), (-r_out, yo, HC)] + outer + [(r_out, yo, HC), (r_out, yo, 0.0),
            (r_in, yo, 0.0), (r_in, yo, HC)] + inner[::-1] + [(-r_in, yo, HC), (-r_in, yo, 0.0)]
    ax2.add_collection3d(Poly3DCollection([poly], facecolor=c, edgecolor=ec, linewidth=lw))

# 远处半边的壳与外覆盖
half_dome(RC, HC, color="0.70", edgecolor="none", rstride=4, cstride=6, alpha=1.0)
half_tube(RC, 0.0, HC, color="0.70", edgecolor="none")
half_dome(RIN, HC, color="0.995", edgecolor="none", rstride=4, cstride=6, alpha=1.0)
half_tube(RIN, 0.0, HC, color="0.995", edgecolor="none")

# 剖面：覆土带 / 打印壳 / 空腔
sec_arc(RC, R, "0.62")
sec_arc(R, RIN, "0.86")
sec_arc(RIN, 0.0, "0.995", ec="0.35", lw=0.9)
ax2.plot([-RIN, RIN], [-0.05, -0.05], [0, 0], color="0.45", lw=1.0)

# 气闸：沿 +x，画在剖面上
xa0, xa1 = R * 0.72, R + 3.2
ax2.add_collection3d(Poly3DCollection([[(xa0, -0.05, 0.45), (xa1, -0.05, 0.45), (xa1, -0.05, 2.95),
                                        (xa0, -0.05, 2.95)]], facecolor="0.93",
                                       edgecolor="0.25", linewidth=0.9))
Xa, Ya = np.meshgrid([xa0, xa1], np.linspace(-np.pi / 2, np.pi / 2, 40))
ax2.plot_surface(Xa, 1.1 * np.sin(Ya), 1.7 + 1.1 * np.cos(Ya), color="0.96",
                 edgecolor="none", alpha=1.0)
for xv in (xa0, xa1):
    ax2.plot(np.full(40, xv), 1.1 * np.sin(np.linspace(-np.pi / 2, np.pi / 2, 40)),
             1.7 + 1.1 * np.cos(np.linspace(-np.pi / 2, np.pi / 2, 40)), color="0.25", lw=0.9)

# 场地
gx, gy = np.meshgrid(np.linspace(-11, 11, 2), np.linspace(0, 7, 2))
ax2.plot_surface(gx, gy, np.zeros_like(gx), color="0.965", edgecolor="none")
ax2.plot([-11, 11], [0, 0], [0, 0], color="0.5", lw=0.6)

# 光伏
ax2.add_collection3d(Poly3DCollection([[(-11.6, 6.6, 0.9), (-7.9, 6.6, 0.9),
                                        (-7.9, 3.9, 0.9), (-11.6, 3.9, 0.9)]],
                                      facecolor="0.35", edgecolor="0.15", linewidth=0.6))

ax2.set_xlim(-12, 13); ax2.set_ylim(0, 9); ax2.set_zlim(-0.3, 8.6)
ax2.set_box_aspect((1.35, 0.42, 0.45))
ax2.view_init(elev=20, azim=-72)
ax2.set_axis_off()
ax2.set_title("建筑模型：打印壳 + 内衬舱 + 气闸（沿轴线剖开）", fontsize=11.5, pad=-4)
ax2.text(7.6, -0.4, 3.5, "气闸", fontsize=9, color="0.20")
ax2.text(-11.8, 3.2, 1.5, "光伏", fontsize=9, color="0.20")
ax2.text(-8.8, -0.4, 6.4, "覆土 0.5 m", fontsize=9, color="0.25")
ax2.text(-8.8, -0.4, 5.4, "打印壳 1.5 m", fontsize=9, color="0.25")
ax2.text(0.0, -0.9, 1.4, "内衬舱 φ7 m", fontsize=9, color="0.25", ha="center")

fig.subplots_adjust(left=0.0, right=1.0, top=0.93, bottom=0.02, wspace=0.0)
out = r"D:\Desktop\BIM课程\figs\两个模型轴测示意.png"
fig.savefig(out, facecolor="white")
print("saved", out, "| crop relief m:", round(rng * 1000), "| grid", z.shape)


