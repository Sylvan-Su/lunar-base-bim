from PIL import Image, ImageDraw, ImageFont, ImageOps

D = r"D:\BIM课程\figs\基地渲染"
items = [
    ("入口-CHINA.png", "(a) 入口：CHINA 标识 + 五星红旗 + 卫星"),
    ("通道-舱门.png", "(b) 连接通道：橙色压力舱门 + 舷窗 + 警示条"),
    ("宇航服-细节.png", "(c) 宇航服：光滑面罩、国旗胸章、氧气背包"),
    ("宇航服舱.png", "(d) 宇航服舱：多套宇航服、更衣柜、头盔架"),
]
W, H = 2400, 1460
cols, rows = 2, 2
cw, ch = 1100, 620
mx, my = 40, 90
gapx, gapy = 40, 70
img = Image.new("RGB", (W, H), (12, 16, 24))
d = ImageDraw.Draw(img)
f_title = ImageFont.truetype("C:/Windows/Fonts/msyh.ttc", 50)
f_lab = ImageFont.truetype("C:/Windows/Fonts/msyh.ttc", 27)
d.text((44, 22), "月面基地 · 中国标识、舱门与宇航服", font=f_title, fill=(245, 247, 250))
for i, (fn, label) in enumerate(items):
    r, c = divmod(i, cols)
    x = mx + c * (cw + gapx)
    y = my + r * (ch + gapy)
    im = Image.open(f"{D}\\{fn}").convert("RGB")
    im = ImageOps.contain(im, (cw, ch), Image.LANCZOS)
    ox = x + (cw - im.width) // 2
    oy = y + (ch - im.height) // 2
    img.paste(im, (ox, oy))
    d.rectangle([x - 2, y - 2, x + cw + 2, y + ch + 2], outline=(58, 72, 96), width=2)
    d.text((x, y + ch + 10), label, font=f_lab, fill=(210, 218, 230))
img.save(r"D:\BIM课程\figs\基地中国元素四视图.png")
print("ok", img.size)
