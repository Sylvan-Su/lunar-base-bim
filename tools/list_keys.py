import json,io,sys
d=json.load(open(r"D:\Desktop\BIM课程\refs\all.json",encoding="utf-8"))
for p in d["papers"]:
    print("%-2s %-18s %s" % (p["cluster"], p["key"], p["title"][:70]))
