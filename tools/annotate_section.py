from PIL import Image, ImageDraw, ImageFont

src = r"D:\BIM课程\figs\地质模型\地质-剖面.png"
out = r"D:\BIM课程\figs\地质模型\地质-剖面_标注.png"
im = Image.open(src).convert("RGB")
W, H = im.size
d = ImageDraw.Draw(im, "RGBA")
FONT = "C:/Windows/Fonts/msyh.ttc"
f = ImageFont.truetype(FONT, 30)
fs = ImageFont.truetype(FONT, 24)

def px(x, z):
    return (1100 + x * 3.55, (25 - z) * 3.43)

def lab(text, xy, tx, ty, color=(255, 232, 170)):
    x, y = px(*xy)
    L = int(d.textlength(text, font=f)) + 18
    d.rectangle((tx - 8, ty - 4, tx + L + 4, ty + 42), fill=(8, 12, 20, 225), outline=(120, 142, 164, 255), width=2)
    d.line([tx + (L if x > tx else 0), ty + 20, x, y], fill=color + (235,), width=3)
    d.ellipse([x - 6, y - 6, x + 6, y + 6], outline=color + (255,), width=3)
    d.text((tx + 2, ty + 2), text, font=f, fill=(245, 247, 250))

lab("月壤 0 ~ −12 m", (-270, -5), 60, 94)
lab("溅射角砾岩 −12 ~ −132 m", (-270, -65), 60, 300)
lab("基岩 −132 ~ −300 m", (-270, -220), 60, 855)
lab("3 个钻孔 −120 / 0 / +120 m", (0, 8), 890, 52)
lab("中心钻塔 26 m", (0, 14), 1190, 10)
lab("冰透镜 −112 m", (78, -112), 1180, 365)
lab("断层（−48 → −112 m）", (-75, -150), 300, 520)
lab("熔岩管 −190 m", (-80, -190), 290, 700)
lab("第二条熔岩管 −240 m", (150, -240), 1650, 790)
lab("冰透镜 −72 m", (-214, -72), 80, 420)

d.rectangle((40, H - 76, 1220, H - 14), fill=(8, 12, 20, 225), outline=(120, 142, 164, 255), width=2)
d.text((52, H - 68), "剖面线 y=0（过核心舱）　竖向未放大　钻孔黄色刻度每 50 m", font=fs, fill=(235, 240, 248, 255))
im.save(out)
print("saved", out, W, H)
