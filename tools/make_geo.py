from PIL import Image, ImageDraw, ImageFont, ImageOps

D = r"D:\BIM课程\figs\地质模型"
FONT = "C:/Windows/Fonts/msyh.ttc"

def fit(im, w, h):
    return ImageOps.contain(im, (w, h), Image.LANCZOS)

# ---------- four-view ----------
items = [
    ("地质-总览.png", "(a) 总览：600 m 直径 × 300 m 深，三层地质体"),
    ("地质-剖切.png", "(b) 四分之一物理剖切：地层、包体、熔岩管、冰透镜"),
    ("地质-剖面.png", "(c) 过核心舱的薄切片：三层地层 + 3 个钻孔"),
    ("地质-顶视.png", "(d) 顶面投影：基地建筑轮廓与钻孔位置"),
]
W, H = 2440, 1460
img = Image.new("RGB", (W, H), (12, 16, 24))
d = ImageDraw.Draw(img)
f_title = ImageFont.truetype(FONT, 54)
f_lab = ImageFont.truetype(FONT, 28)
d.text((44, 28), "月面基地 · 对应地质模型（Revit 2018）", font=f_title, fill=(245, 247, 250))
for i, (fn, label) in enumerate(items):
    r, c = divmod(i, 2)
    x = 40 + c * 1190
    y = 110 + r * 650
    im = fit(Image.open(f"{D}\\{fn}").convert("RGB"), 1150, 560)
    img.paste(im, (x + (1150 - im.width) // 2, y + (560 - im.height) // 2))
    d.rectangle([x - 2, y - 2, x + 1152, y + 562], outline=(58, 72, 96), width=2)
    d.text((x, y + 572), label, font=f_lab, fill=(210, 218, 230))
img.save(r"D:\BIM课程\figs\地质模型四视图.png")
print("四视图", img.size)

# ---------- annotated top view ----------
top = Image.open(f"{D}\\地质-顶视.png").convert("RGB")
W2, H2 = top.size
d = ImageDraw.Draw(top, "RGBA")
f = ImageFont.truetype(FONT, 34)
f_small = ImageFont.truetype(FONT, 28)
cx, cy, s = W2 / 2, H2 / 2, W2 / 660.0

def pix(x, y):
    return (cx + x * s, cy - y * s)

def label(text, xy, tx, ty, color=(255, 235, 170)):
    px, py = pix(*xy)
    L = int(d.textlength(text, font=f)) + 20
    box = (tx - 10, ty - 6, tx + L, ty + 46)
    d.rectangle(box, fill=(10, 14, 22, 210), outline=(120, 140, 160, 255), width=2)
    d.line([tx + (0 if px < tx else L), ty + 20, px, py], fill=color + (230,), width=3)
    d.ellipse([px - 7, py - 7, px + 7, py + 7], outline=color + (255,), width=3)
    d.text((tx + 4, ty), text, font=f, fill=(245, 247, 250))

label("核心舱 / 三层星环", (0, 0), 1250, 1010)
label("居住穹顶 A–D", (58, 58), 1330, 760)
label("温室 R18", (0, 104), 790, 690)
label("综合楼 54×24 m", (0, 150), 1180, 460)
label("机库 26×40 m", (0, -92), 790, 1380)
label("着陆坪 R22", (0, -172), 1170, 1800)
label("火箭区 4 枚", (134, -98), 1590, 1400)
label("陨石坑观测广场", (118, 92), 1560, 690)
label("卫星洁净间", (95, 42), 1530, 930)
label("3 个钻孔 −120 / 0 / +120 m", (-120, 0), 230, 1130)
d.rectangle((40, 34, 900, 170), fill=(10, 14, 22, 220), outline=(120, 140, 160, 255), width=2)
d.text((56, 42), "月面基地投影 · 地下地质模型顶视", font=ImageFont.truetype(FONT, 40), fill=(250, 250, 250, 255))
d.text((56, 102), "青 = 建筑投影　橙 = 着陆区 / 火箭区 / 坑缘　黄 = 钻孔", font=f_small, fill=(230, 236, 244, 255))
d.text((W2 - 630, H2 - 62), "同坐标：x 向东，y 向北，z=0 为月面", font=f_small, fill=(230, 236, 244, 255))
top.save(f"{D}\\地质-顶视_标注.png")
print("标注顶视", top.size)

# ---------- base + geology correspondence ----------
A = Image.open(r"D:\BIM课程\figs\基地渲染\总览-轴测.png").convert("RGB")
B = Image.open(r"D:\BIM课程\figs\地质模型\地质-总览.png").convert("RGB")
W3, H3 = 2400, 1220
out = Image.new("RGB", (W3, H3), (10, 14, 22))
d = ImageDraw.Draw(out)
ft = ImageFont.truetype(FONT, 50)
fs = ImageFont.truetype(FONT, 28)
d.text((40, 24), "同一坐标 · 地上基地与地下地质", font=ft, fill=(245, 247, 250))
a = fit(A, 1130, 850); b = fit(B, 1130, 850)
out.paste(a, (40 + (1130 - a.width) // 2, 110 + (850 - a.height) // 2))
out.paste(b, (1210 + (1130 - b.width) // 2, 110 + (850 - b.height) // 2))
d.rectangle([40, 110, 1170, 960], outline=(58, 72, 96), width=2)
d.rectangle([1210, 110, 2340, 960], outline=(58, 72, 96), width=2)
d.text((50, 970), "(a) 月面综合基地 · Revit 建筑模型", font=fs, fill=(220, 228, 238))
d.text((1220, 970), "(b) 对应地质模型 · 600 m 直径 × 300 m 深", font=fs, fill=(220, 228, 238))
d.text((50, 1040), "月壤 0 ~ −12 m   |   溅射角砾岩 −12 ~ −132 m   |   基岩 −132 ~ −300 m", font=ImageFont.truetype(FONT, 36), fill=(255, 222, 150))
d.text((50, 1110), "建筑与地质共用同一局部坐标：x 向东、y 向北、z=0 为月面；顶面青色轮廓为基地投影，黄圈为 3 个钻孔。", font=fs, fill=(200, 210, 224))
out.save(r"D:\BIM课程\figs\基地地质对应.png")
print("对应图", out.size)
