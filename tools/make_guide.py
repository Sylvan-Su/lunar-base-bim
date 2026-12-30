from PIL import Image, ImageDraw, ImageFont

SHOT = r"D:\BIM课程\figs\revit_界面_着色.png"
OUT = r"D:\BIM课程\figs\Revit看模型指南.png"

W, H = 2400, 1600
bg = (13, 17, 26)
panel = (24, 31, 46)
accent = (255, 132, 45)
white = (245, 247, 250)
muted = (176, 184, 198)
cyan = (80, 220, 255)

font_title = ImageFont.truetype("C:/Windows/Fonts/msyh.ttc", 60)
font_sub = ImageFont.truetype("C:/Windows/Fonts/msyh.ttc", 30)
font_step = ImageFont.truetype("C:/Windows/Fonts/msyh.ttc", 31)
font_small = ImageFont.truetype("C:/Windows/Fonts/msyh.ttc", 24)
font_num = ImageFont.truetype("C:/Windows/Fonts/msyh.ttc", 34)

img = Image.new("RGB", (W, H), bg)
d = ImageDraw.Draw(img)
d.text((44, 34), "Revit 2018 看模型 · 5 步", font=font_title, fill=white)
d.text((46, 110), "月面基地_综合.rvt  ·  着色视图  ·  内外都能看", font=font_sub, fill=muted)

shot = Image.open(SHOT).convert("RGB")
sw, sh = 1500, 1000
shot = shot.resize((sw, sh))
sx, sy = 40, 180
img.paste(shot, (sx, sy))
d.rectangle([sx - 2, sy - 2, sx + sw + 2, sy + sh + 2], outline=(65, 78, 100), width=3)

# 右侧面板
px, py, pw, ph = 1580, 180, 780, 1320
d.rounded_rectangle([px, py, px + pw, py + ph], radius=18, fill=panel, outline=(58, 72, 96), width=2)

def wrap(text, font, maxw):
    lines, cur = [], ""
    for ch in text:
        if d.textlength(cur + ch, font=font) <= maxw:
            cur += ch
        else:
            lines.append(cur)
            cur = ch
    if cur:
        lines.append(cur)
    return lines

steps = [
    ("1", "打开 月面基地_综合.rvt，等模型加载完。"),
    ("2", "左侧 项目浏览器 → 视图(全部) → 三维视图 → 双击 总览-英雄（看外面）。"),
    ("3", "看里面：双击 核心舱-半剖 / 星环-剖轴测 / 综合楼-内部。"),
    ("4", "底部 视图控制栏 → 视觉样式 → 着色；不要选 线框。"),
    ("5", "Shift + 中键拖动 = 旋转；滚轮 = 缩放；中键拖动 = 平移。"),
]
ty = py + 34
for n, text in steps:
    d.ellipse([px + 26, ty, px + 72, ty + 46], fill=accent)
    bb = d.textbbox((0, 0), n, font=font_num)
    d.text((px + 49 - (bb[2] - bb[0]) / 2, ty + 2), n, font=font_num, fill=(20, 24, 32))
    lines = wrap(text, font_step, pw - 130)
    for i, ln in enumerate(lines):
        d.text((px + 90, ty + 1 + i * 44), ln, font=font_step, fill=white)
    ty += max(84, 34 + len(lines) * 44)

ty += 8
d.line([px + 26, ty, px + pw - 26, ty], fill=(70, 84, 108), width=2)
d.text((px + 26, ty + 22), "自己剖开：", font=font_step, fill=accent)
for i, ln in enumerate(wrap("视图 → 勾选 剖面框，拖蓝色箭头，就能切到任意一层。", font_small, pw - 60)):
    d.text((px + 26, ty + 64 + i * 34), ln, font=font_small, fill=white)
for i, ln in enumerate(wrap("所有视图都在 三维视图 下面，共 38 个。", font_small, pw - 60)):
    d.text((px + 26, ty + 150 + i * 34), ln, font=font_small, fill=muted)

# 截图坐标换算
def sp(x, y):
    return (sx + x * sw / 1620, sy + y * sh / 1080)

# 项目浏览器框
bx0, by0 = sp(8, 600)
bx1, by1 = sp(246, 790)
d.rectangle([bx0, by0, bx1, by1], outline=accent, width=5)
d.text((bx0 + 4, by0 - 36), "① 项目浏览器", font=font_small, fill=accent)

# 顶部“视图”选项卡
tx0, ty0 = sp(452, 18)
tx1, ty1 = sp(512, 62)
d.rectangle([tx0, ty0, tx1, ty1], outline=(255, 210, 60), width=4)
d.line([tx1 + 8, ty0 + 18, tx1 + 74, ty0 + 18], fill=(255, 210, 60), width=3)
d.text((tx1 + 82, ty0 + 2), "② 视图 → 用户界面", font=font_small, fill=(255, 210, 60))

# 模型标注
mx, my = sp(760, 470)
d.ellipse([mx - 42, my - 42, mx + 42, my + 42], outline=accent, width=5)
d.text((mx + 58, my - 16), "着色后的模型", font=font_small, fill=accent)

# 底部：视觉样式说明（截图里被 Windows 任务栏挡住，单独用文字框）
d.rounded_rectangle([sx + 10, sy + sh - 92, sx + 560, sy + sh - 24], radius=10,
                    fill=(18, 24, 34), outline=cyan, width=3)
d.text((sx + 26, sy + sh - 76), "③ 视觉样式在绘图区底部（任务栏上方）", font=font_small, fill=cyan)

# 底部总提示
d.text((44, H - 54), "提示：项目浏览器被关掉时，点顶部 视图 → 用户界面 → 勾选 项目浏览器。", font=font_small, fill=muted)
d.text((W - 590, H - 54), r"D:\BIM课程\models\revit\月面基地_综合.rvt", font=font_small, fill=(120, 132, 150))

img.save(OUT)
print(OUT, img.size)
