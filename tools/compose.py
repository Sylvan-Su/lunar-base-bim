# -*- coding: utf-8 -*-
"""把四张 Revit 视图拼成一张 —— 裁白边、统一高度、加中文小标题。"""
import os
from PIL import Image, ImageChops, ImageDraw, ImageFont

BASE = r"D:\Desktop\BIM课程\figs"
OUT = r"D:\Desktop\BIM课程\figs\建筑模型_四视图.png"

items = [
    ("revit_建筑轴测_着色.png", "(a) 外观：覆土完成态"),
    ("revit_建筑结构_着色.png", "(b) 结构：去除覆土与沙袋"),
    ("revit_建筑夹层_着色.png", "(c) 夹层：楼板与铺位"),
    ("revit_建筑半剖_着色.png", "(d) 半剖：壳体、内衬与设施"),
]

def trim(path, pad=18):
    im = Image.open(path).convert("RGB")
    bg = Image.new("RGB", im.size, (255, 255, 255))
    diff = ImageChops.difference(im, bg)
    box = diff.getbbox()
    if box:
        x0, y0, x1, y1 = box
        x0 = max(0, x0 - pad); y0 = max(0, y0 - pad)
        x1 = min(im.width, x1 + pad); y1 = min(im.height, y1 + pad)
        im = im.crop((x0, y0, x1, y1))
    return im

imgs = [trim(os.path.join(BASE, f)) for f, _ in items]

H = 700                      # 每格统一高度
scaled = []
for im in imgs:
    w = int(im.width * H / im.height)
    scaled.append(im.resize((w, H), Image.LANCZOS))

cols = scaled
W = sum(im.width for im in cols) + (len(cols) - 1) * 24
canvas = Image.new("RGB", (W, H + 92), "white")
draw = ImageDraw.Draw(canvas)
font = ImageFont.truetype(r"C:\Windows\Fonts\simhei.ttf", 30)

x = 0
for im, (_, cap) in zip(cols, items):
    canvas.paste(im, (x, 0))
    tw = draw.textlength(cap, font=font)
    draw.text((x + (im.width - tw) / 2, H + 26), cap, fill=(20, 20, 20), font=font)
    x += im.width + 24

canvas.save(OUT)
print("saved", OUT, canvas.size)
