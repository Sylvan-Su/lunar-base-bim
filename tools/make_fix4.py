from PIL import Image, ImageDraw, ImageFont, ImageOps

D = r"D:\BIM课程\figs\基地渲染"
items = [
    ("国旗特写.png", "(a) 五星红旗：3:2，一大四小，四小星指向大星"),
    ("陨石坑广场.png", "(b) 陨石坑观测广场：坑缘、台地、纪念碑、国旗、石凳"),
    ("卫星洁净间.png", "(c) 卫星洁净间：白框玻璃、门洞、展台与卫星"),
    ("入口-CHINA.png", "(d) 入口 CHINA 门架与标准国旗"),
]
W, H = 2320, 1660
cols, rows = 2, 2
cw, ch = 1040, 660
mx, my = 50, 100
gapx, gapy = 60, 60
bg = (12, 16, 24)
img = Image.new("RGB", (W, H), bg)
d = ImageDraw.Draw(img)
f_title = ImageFont.truetype("C:/Windows/Fonts/msyh.ttc", 54)
f_lab = ImageFont.truetype("C:/Windows/Fonts/msyh.ttc", 30)
d.text((48, 24), "本轮修正 · 国旗 / 陨石坑广场 / 卫星洁净间 / 入口", font=f_title, fill=(245, 247, 250))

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

img.save(r"D:\BIM课程\figs\基地修正四视图.png")
print("ok", img.size)
