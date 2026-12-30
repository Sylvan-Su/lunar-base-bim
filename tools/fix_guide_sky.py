from PIL import Image, ImageDraw, ImageFilter

# 指南截图为 17:44 的旧截图，天空里仍有卡通地球；用同项目星空贴图覆盖该区域，避免指南与新模型不一致
p = r"D:\BIM课程\figs\revit_界面_着色.png"
im = Image.open(p).convert("RGB")
sky = Image.open(r"D:\BIM课程\figs\星空背景.png").convert("RGB").resize((1620, 810), Image.LANCZOS)
x0, y0, w, h = 978, 372, 190, 176
patch = sky.crop((700, 250, 700 + w, 250 + h))
mask = Image.new("L", (w, h), 0)
d = ImageDraw.Draw(mask)
d.ellipse((8, 8, w - 8, h - 8), fill=255)
mask = mask.filter(ImageFilter.GaussianBlur(14))
im.paste(patch, (x0, y0), mask)
im.save(p)
print("patched", p)
