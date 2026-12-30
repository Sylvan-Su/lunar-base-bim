from PIL import Image, ImageDraw, ImageFont, ImageOps

D = r"D:\BIM课程\figs\基地渲染"
items = [
    ("星环-核心.png", "(a) 主楼星环：核心舱 + 三层环 + 四向连桥"),
    ("星环-剖轴测.png", "(b) 星环剖轴测：三层楼板、幕墙、屋顶花园"),
    ("总览-英雄.png", "(c) 夜景总览：星环群与月面基地"),
    ("核心舱-半剖.png", "(d) 核心舱半剖：三层生活/工作空间"),
]
W, H = 2440, 1460
cw, ch = 1100, 570
mx, my = 40, 100
gapx, gapy = 40, 70
bg = (11, 15, 23)
img = Image.new("RGB", (W, H), bg)
d = ImageDraw.Draw(img)
f_title = ImageFont.truetype("C:/Windows/Fonts/msyh.ttc", 50)
f_lab = ImageFont.truetype("C:/Windows/Fonts/msyh.ttc", 26)
d.text((44, 24), "月面基地主楼 · 三层星环", font=f_title, fill=(245, 247, 250))

for i, (fn, label) in enumerate(items):
    r, c = divmod(i, 2)
    x = mx + c * (cw + gapx)
    y = my + r * (ch + gapy)
    im = Image.open(f"{D}\\{fn}").convert("RGB")
    im = ImageOps.contain(im, (cw, ch), Image.LANCZOS)
    ox = x + (cw - im.width) // 2
    oy = y + (ch - im.height) // 2
    img.paste(im, (ox, oy))
    d.rectangle([x - 2, y - 2, x + cw + 2, y + ch + 2], outline=(62, 78, 104), width=2)
    d.text((x, y + ch + 10), label, font=f_lab, fill=(212, 220, 232))

img.save(r"D:\BIM课程\figs\基地星环四视图.png")
print("ok", img.size)
