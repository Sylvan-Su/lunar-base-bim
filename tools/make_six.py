from PIL import Image, ImageDraw, ImageFont, ImageOps

D = r"D:\BIM课程\figs\基地渲染"
items = [
    ("总览-英雄.png", "(a) 总览：核心舱、居住穹顶、温室、综合楼、火箭区"),
    ("核心舱-半剖.png", "(b) 核心舱半剖：三层生活/工作空间"),
    ("综合楼-剖轴测.png", "(c) 三层综合楼：宿舍、餐厅、两部玻璃电梯"),
    ("休闲层.png", "(d) 休闲层：沙发、茶几、屏幕、观景窗"),
    ("火箭卫星区.png", "(e) 火箭区：4 枚火箭、总装厂房、龙门塔"),
    ("卫星区.png", "(f) 卫星区：3 台卫星、洁净间、4 面天线"),
]
W, H = 2520, 1440
cols, rows = 3, 2
cw, ch = 800, 560
mx, my = 40, 110
gapx, gapy = 40, 60
bg = (12, 16, 24)
img = Image.new("RGB", (W, H), bg)
d = ImageDraw.Draw(img)
f_title = ImageFont.truetype("C:/Windows/Fonts/msyh.ttc", 54)
f_lab = ImageFont.truetype("C:/Windows/Fonts/msyh.ttc", 28)
d.text((44, 28), "月面基地 · 六视图（Revit 2018）", font=f_title, fill=(245, 247, 250))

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
    d.text((x, y + ch + 8), label, font=f_lab, fill=(210, 218, 230))

img.save(r"D:\BIM课程\figs\基地六视图.png")
print("ok", img.size)
