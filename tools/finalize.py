# -*- coding: utf-8 -*-
"""把正文里的 @key 换成 [n]，按首次出现顺序生成 GB/T 7714 参考文献表。"""
import json, re, shutil, os, sys

BASE = r"D:\Desktop\BIM课程"
MD = os.path.join(BASE, "report", "上篇_BIM在地外建造中的应用_综述.md")
ALL = os.path.join(BASE, "refs", "all.json")

raw = open(MD, encoding="utf-8").read()
if "@" in raw:
    shutil.copyfile(MD, MD + ".bak")
    md = raw
else:
    md = open(MD + ".bak", encoding="utf-8").read()

papers = {p["key"]: p for p in json.load(open(ALL, encoding="utf-8"))["papers"]}

order = []
for k in re.findall(r"@([A-Za-z][A-Za-z0-9_]*)", md):
    if k not in order:
        order.append(k)

miss = [k for k in order if k not in papers]
if miss:
    print("缺少条目:", miss); sys.exit(1)

CJK = re.compile(r"[\u4e00-\u9fff]")

def initials(given):
    parts = re.findall(r"[A-Za-z]+", given)
    return " ".join(p[0].upper() for p in parts if p)

def fmt_authors(p):
    if CJK.search(p.get("title", "")):
        a = (p.get("authors") or "").strip()
        return a.replace(",", ", ").replace("，", ", ")
    ca = p.get("cr_authors") or []
    names = []
    for n in ca:
        if "," in n:
            fam, giv = n.split(",", 1)
            names.append("%s %s" % (fam.strip().upper(), initials(giv)))
        else:
            names.append(n.upper())
    if not names:
        names = [(p.get("authors") or "").replace(" et al.", "").strip().upper()]
    if len(names) > 3:
        return ", ".join(names[:3]) + ", et al."
    return ", ".join(names)

TY = {"journal": "J", "conference": "C", "proceedings": "C", "book": "M",
      "chapter": "M", "report": "M", "thesis": "D"}

def fmt(p):
    zh = bool(CJK.search(p.get("title", "")))
    t = p.get("title", "").strip().rstrip(".")
    ty = TY.get((p.get("type") or "").lower(), "J")
    if zh:
        venue = p.get("venue") or ""
        vol = p.get("volume") or ""
        iss = p.get("issue") or ""
        pg = p.get("pages") or p.get("page") or ""
    else:
        venue = p.get("cr_venue") or p.get("venue") or ""
        vol = p.get("cr_volume") or p.get("volume") or ""
        iss = p.get("cr_issue") or p.get("issue") or ""
        pg = p.get("cr_page") or p.get("pages") or p.get("page") or ""
    year = p.get("year") or (p.get("cr_year") or "")
    doi = (p.get("doi") or "").strip()

    # venue 里已经含卷期页时先切掉
    venue = re.split(r",\s*\d", venue)[0].strip().rstrip(",")

    au = fmt_authors(p).rstrip(".")
    s = "%s. %s[%s]. " % (au, t, ty)
    if ty == "M" and not vol:
        s += "%s, %s" % (venue, year)
    else:
        s += "%s, %s" % (venue, year)
        if vol:
            s += ", %s" % vol
        if iss:
            s += "(%s)" % iss
        if pg:
            s += ": %s" % pg
    s += "."
    if doi and not doi.lower().startswith("http"):
        s += " DOI: %s." % doi
    return s

num = {k: i + 1 for i, k in enumerate(order)}
body = re.sub(r"@([A-Za-z][A-Za-z0-9_]*)", lambda m: "[%d]" % num[m.group(1)], md)
body = body.rstrip() + "\n\n---\n\n## 参考文献\n\n"
body += "\n".join("[%d] %s" % (num[k], fmt(papers[k])) for k in order) + "\n"
open(MD, "w", encoding="utf-8").write(body)

print("引用条目: %d" % len(order))
print("未引用条目: %s" % sorted(set(papers) - set(order)))
print("剩余 @ 占位:", len(re.findall(r"@[A-Za-z]", body)))
print("\n样例：")
for k in order[:3] + order[-2:]:
    print(" [%d] %s" % (num[k], fmt(papers[k])))
