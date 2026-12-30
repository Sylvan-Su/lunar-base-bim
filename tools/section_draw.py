# -*- coding: utf-8 -*-
"""科研站剖面图：按模型真实参数绘制，带尺寸与构件标注。"""
import numpy as np
import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import Polygon, Rectangle, FancyBboxPatch
from matplotlib import font_manager

plt.rcParams["font.family"] = "SimHei"
plt.rcParams["axes.unicode_minus"] = False

ROUT, WALL, CYLH, COVER = 5.0, 1.5, 2.5, 0.5
RIN = ROUT - WALL
GAP = 0.10
CIN = ROUT + GAP
COUT = ROUT + COVER

def arc(r, z0, a0, a1, n=160):
    a = np.radians(np.linspace(a0, a1, n))
    return np.column_stack([r * np.cos(a), z0 + r * np.sin(a)])

def full(chain):
    """chain: 右半轮廓（底→顶→内底），镜像成完整封闭轮廓"""
    c = np.asarray(chain, dtype=float)
    return np.vstack([c, c[::-1] * [-1, 1]])

def solid(ax, chain, **kw):
    ax.add_patch(Polygon(full(chain), closed=True, **kw))

fig, ax = plt.subplots(figsize=(14, 7.4))

# 地面
ax.add_patch(Rectangle((-16, -0.5), 34, 0.5, facecolor="0.9", edgecolor="0.45",
                       lw=0.8, hatch="...", zorder=1))
ax.plot([-16, 18], [0, 0], color="0.2", lw=1.6, zorder=3)

# 基础环梁
solid(ax, [[RIN, 0], [COUT, 0], [COUT, 0.6], [RIN, 0.6]],
      facecolor="0.60", edgecolor="0.1", lw=1.0, hatch="//", zorder=4)

# 打印壳体
shell = np.vstack([[ROUT, 0], [ROUT, CYLH], arc(ROUT, CYLH, 0, 90),
                   arc(RIN, CYLH, 90, 0), [RIN, 0]])
solid(ax, shell, facecolor="0.88", edgecolor="0.1", lw=1.2, hatch="..", zorder=5)

# 覆土层
cov = np.vstack([arc(CIN, CYLH, 0, 90), arc(COUT, CYLH, 90, 0)])
solid(ax, cov, facecolor="0.76", edgecolor="0.15", lw=1.0, hatch="\\\\", zorder=6)

# 内衬充气舱
lin = np.vstack([[RIN - 0.02, 0], [RIN - 0.02, CYLH], arc(RIN - 0.02, CYLH, 0, 90),
                 arc(RIN - 0.10, CYLH, 90, 0), [RIN - 0.10, 0]])
solid(ax, lin, facecolor="#8ea3b8", edgecolor="#33465a", lw=0.7, zorder=7)

# 夹层楼板
solid(ax, [[0.45, 3.0], [RIN - 0.10, 3.0], [RIN - 0.10, 3.16], [0.45, 3.16]],
      facecolor="0.72", edgecolor="0.1", lw=0.9, zorder=8)

def box(x0, x1, z0, z1):
    ax.add_patch(Rectangle((x0, z0), x1 - x0, z1 - z0, facecolor="#6b7380",
                           edgecolor="0.1", lw=0.7, zorder=9))

box(0.95, 2.95, 3.16, 3.61)              # 铺位
ax.add_patch(Rectangle((-2.95, 3.16), 2.0, 0.45, facecolor="#6b7380",
                       edgecolor="0.1", lw=0.7, zorder=9))
box(0.85, 2.65, 0.0, 0.78)               # 工作台
box(-2.55, -1.30, 0.0, 1.10)             # 生保机柜

# 月壤袋护坡：三层
def bag(x0, x1, z0, z1):
    for s in (1, -1):
        ax.add_patch(FancyBboxPatch((x0 if s > 0 else -x1, z0), x1 - x0, z1 - z0,
                                    boxstyle="round,pad=0.02,rounding_size=0.06",
                                    facecolor="#d9c9a8", edgecolor="0.25", lw=0.7, zorder=14))

for i, z in enumerate((0.02, 0.40, 0.78)):
    off = i * 0.15
    bag(5.55 + off, 6.30 + off, z, z + 0.36)

# 气闸 + 连接廊（矩形 + 半圆端头）
tube = np.vstack([[COUT, 0.05], [12.3, 0.05], arc(0, 0, 0, 0)[:0],
                  np.column_stack([12.3 + 1.2 * np.cos(np.radians(np.linspace(-90, 90, 60))),
                                   1.25 + 1.2 * np.sin(np.radians(np.linspace(-90, 90, 60)))]),
                  [12.3, 2.45], [COUT, 2.45]])
ax.add_patch(Polygon(tube, closed=True, facecolor="#8d9199", edgecolor="0.1",
                     lw=1.0, hatch="xx", zorder=10))

# ---------- 尺寸 ----------
def dim_h(x0, x1, y, text, dy=0.16):
    ax.annotate("", xy=(x0, y), xytext=(x1, y),
                arrowprops=dict(arrowstyle="<->", lw=1.0, color="0.05"))
    ax.text((x0 + x1) / 2, y + dy, text, ha="center", va="bottom", fontsize=11)

def dim_v(y0, y1, x, text):
    ax.annotate("", xy=(x, y0), xytext=(x, y1),
                arrowprops=dict(arrowstyle="<->", lw=1.0, color="0.05"))
    ax.text(x - 0.2, (y0 + y1) / 2, text, ha="right", va="center", fontsize=11)

dim_h(-ROUT, ROUT, -1.75, "10.0")
dim_h(-COUT, COUT, -1.15, "11.0（含覆土）")
dim_h(RIN, ROUT, -0.62, "1.5")
dim_v(0, CYLH, -6.9, "柱段 2.5")
dim_v(0, CYLH + ROUT, -9.2, "总高 7.5")


ax.text(-13.4, -0.92, "月面（压实整平）", fontsize=10, color="0.3")

# ---------- 标注 ----------
def note(xy, xytext, text, ha="left"):
    ax.annotate(text, xy=xy, xytext=xytext, fontsize=11, ha=ha, va="center",
                arrowprops=dict(arrowstyle="-", lw=0.8, color="0.1"))

note((4.6, 6.75), (6.4, 8.9), "覆土层 0.5 m")
note((2.6, 7.0), (9.0, 8.45), "打印壳体（月壤烧结）1.5 m")
note((3.42, 4.30), (6.4, 5.05), "内衬充气舱 φ7.0 m")
note((1.8, 3.08), (6.4, 3.35), "夹层楼板 +3.00")
note((1.8, 0.40), (6.4, 0.95), "工作台")
note((-1.9, 0.62), (-4.5, 1.95), "生保机柜", ha="right")
note((8.0, 1.25), (6.9, -0.75), "气闸 φ2.5 m")
note((11.0, 2.45), (12.6, 3.15), "连接廊")
note((-6.15, 0.80), (-8.9, 2.35), "月壤袋护坡（三层）", ha="right")

ax.set_xlim(-16.5, 16.5)
ax.set_ylim(-2.1, 9.6)
ax.set_aspect("equal")
ax.axis("off")
ax.set_title("月面科研站剖面（单位：m）", fontsize=15, pad=12)

plt.tight_layout()
out = r"D:\Desktop\BIM课程\figs\建筑_剖面图.png"
plt.savefig(out, dpi=200, facecolor="white")
print("saved", out)
