import json
d=json.load(open(r"D:\Desktop\BIM课程\refs\all.json",encoding="utf-8"))
for want in ("barker2016","zhou2025","carrier1991","cesaretti2014"):
    for p in d["papers"]:
        if p["key"]==want:
            print("=== ",want)
            print(json.dumps(p,ensure_ascii=False,indent=1)[:1200])
