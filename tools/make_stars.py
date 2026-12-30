from PIL import Image, ImageDraw, ImageFilter
import numpy as np

W, H = 4096, 2048
rng = np.random.default_rng(20261226)

# 深空渐变：顶部近黑，向下略偏蓝紫
y = np.linspace(0, 1, H)[:, None, None]
top = np.array([3, 5, 11], float)
bot = np.array([9, 13, 25], float)
bg = top + (bot - top) * y
img = np.broadcast_to(bg, (H, W, 3)).copy()

# 极淡的银河带：低分辨率噪声 + 高斯模糊后叠加
noise = rng.random((64, 32))
band = Image.fromarray((noise * 255).astype('uint8')).resize((W, H), Image.BICUBIC).filter(ImageFilter.GaussianBlur(28))
b = np.asarray(band, float) / 255.0
yy, xx = np.mgrid[0:H, 0:W]
d = np.abs((xx / W) * 0.65 + (yy / H) * 0.55 - 0.62)
bandmask = np.exp(-(d / 0.14) ** 2) * 0.16
img += (bandmask * b * 26)[..., None] * np.array([0.65, 0.75, 1.0])
img = np.clip(img, 0, 255).astype('uint8')
im = Image.fromarray(img)
dr = ImageDraw.Draw(im)

# 细密小星：大小 1–3 px，避免大光斑
n = 9000
xs = rng.integers(0, W, n)
ys = rng.integers(0, H, n)
br = np.clip(rng.normal(150, 55, n), 45, 245).astype(int)
for x, y0, v in zip(xs, ys, br):
    s = 1 if rng.random() < 0.82 else 2
    tint = int(v * 0.88), int(v * 0.92), int(v)
    dr.rectangle([x, y0, x + s - 1, y0 + s - 0], fill=tint)

# 少量亮星：小核 + 极淡的 4–6 px 光晕
for _ in range(36):
    x = int(rng.integers(20, W - 20)); y0 = int(rng.integers(20, H - 20))
    v = int(rng.integers(185, 245))
    glow = Image.new('L', (17, 17), 0)
    gd = ImageDraw.Draw(glow)
    gd.ellipse((6, 6, 10, 10), fill=90)
    glow = glow.filter(ImageFilter.GaussianBlur(3))
    patch = Image.new('RGB', (17, 17), (int(v*0.85), int(v*0.92), v))
    im.paste(patch, (x - 8, y0 - 8), glow)
    dr.ellipse((x - 1, y0 - 1, x + 1, y0 + 1), fill=(248, 250, 255))

im.save(r"D:\BIM课程\figs\星空背景_clean.png")
print("ok", im.size)
