# -*- coding: utf-8 -*-
"""合并五簇文献 JSON：去重、补全书目字段（Crossref 优先、OpenAlex 兜底）、生成统一 key。"""
import json, re, os, ssl, time, urllib.request, urllib.parse, unicodedata

BASE = r"D:\Desktop\BIM课程"
REF = os.path.join(BASE, "refs")
OUT = os.path.join(REF, "all.json")
CLUSTERS = ["A", "B", "C", "D", "E", "F"]

KEY_MAP = {
    "关于未来月球基地建筑方案的构想": "mei2022",
    "月球驻人基地研究综述与关键技术分析": "zhang2023",
    "基于月面原位资源的月球基地建造技术": "feng2021",
    "月面基础设施建造任务需求与关键技术调查分析": "zhou2025",
    "极端环境下月球基地智能建造技术展望": "xue2024",
    "模拟月壤3D打印致密化成型研究": "liu2023",
    "辐射烧结硬化模拟月壤的物理和力学性能试验研究": "hua2025",
    "月球资源勘测与原位利用进展及关键挑战": "tong2024",
    "月壤工程地质特性综述": "huang2013",
    "充气式月球居住舱及其关键技术研究进展": "chi2024",
    "驻人月球科研站建筑设计系统工程研究": "pan2023",
    "Research on Architectural Design System Engineering of Manned Lunar Research Station": "pan2023",
    "嫦娥五号角砾岩岩屑中矿物及玻璃的地球化学特征": "wangss2025",
    "一种基于Dynamo的复杂地质体参数化三维建模方法": "ma2021",
    "3D geological implicit modeling method of regular voxel splitting": "ligeo2022",
    "3-D Geological Modeling": "mao2012",
    "Reflections on early lunar base design": "haeuplik2023",
    "Parametric and Visual Programming BIM Applied to Museums": "loturco2022",
    "Geological modelling from field data and geological knowledge": "calcagno2008",
    "Towards efficient BIM use of geotechnical data": "elsibaii2022",
    "From Geotechnical Data to GeoBIM Models": "fonsati2023",
    "Research on Modeling Method of 3D Geological Entity Model Based on BIM": "huang2020",
    "Development of Data Integration and Sharing for Geotechnical Engineering": "wu2021",
    "Integration of BIM and GIS in sustainable built environment": "wang2019",
    "Digital twins for urban underground space": "babanagar2025",
    # ---- D 簇：authors 字段是"名 姓"顺序，自动取姓会得到 d2010 之类，逐条指定 ----
    "Initial observations from the Lunar Orbiter Laser Altimeter": "smith2010",
    "A new lunar digital elevation model from the Lunar Orbiter Laser Altimeter": "barker2016",
    "Extracting accurate and precise topography from LROC narrow angle camera": "henriksen2017",
    "Geometric Quality Assessment of Chang'E-2 Global DEM Product": "xin2020",
    "Regolith thickness over the lunar nearside": "fa2012",
    "A young multilayered terrane of the northern Mare Imbrium": "xiao2015",
    "Lunar regolith and substructure at Chang'E-4 landing site": "zhang2021",
    "Direct evidence of surface exposed water ice in the lunar polar regions": "li2018",
    "Illumination conditions of the lunar polar regions using LOLA topography": "mazarico2011",
    "A multi-objective multi-factor integrated method for comprehensive lunar": "liy2025",
    "An Engineering Guide to Lunar Geotechnical Properties": "connolly2023",
    "Physical Properties of the Lunar Surface": "carrier1991",
}

def deaccent(s):
    return "".join(c for c in unicodedata.normalize("NFD", s) if unicodedata.category(c) != "Mn")

def surname_key(p):
    a = (p.get("authors") or "").split(",")[0].strip()
    a = a.split()[0] if a else "anon"
    a = re.sub(r"[^A-Za-z]", "", deaccent(a)).lower()
    return f"{a}{p.get('year','')}"

def pick_key(p):
    t = p.get("title", "")
    for k, v in KEY_MAP.items():
        if t.startswith(k) or k.startswith(t):
            return v
    return surname_key(p)

ssl_ctx = ssl.create_default_context()
ssl_ctx.check_hostname = False
ssl_ctx.verify_mode = ssl.CERT_NONE
UA = {"User-Agent": "BIM-course-refcheck/1.0 (mailto:student@example.edu)"}

def get_json(url):
    req = urllib.request.Request(url, headers=UA)
    with urllib.request.urlopen(req, timeout=30, context=ssl_ctx) as r:
        return json.loads(r.read().decode("utf-8"))

def crossref(doi):
    if not doi or not doi.startswith("10."):
        return None
    if re.match(r"10\.(3969|15982|13204|15302|3981|16708|11835|11908|18654|12050)/", doi):
        return None
    for attempt in range(2):
        try:
            m = get_json("https://api.crossref.org/works/" + urllib.parse.quote(doi, safe="/"))["message"]
            out = {"src": "crossref"}
            out["venue"] = (m.get("container-title") or [""])[0]
            out["volume"] = m.get("volume", "")
            out["issue"] = m.get("issue", "")
            out["page"] = m.get("page", "")
            for f in ("published-print", "published-online", "issued"):
                if m.get(f, {}).get("date-parts"):
                    out["year"] = m[f]["date-parts"][0][0]
                    break
            out["authors"] = [f"{a.get('family','')}, {a.get('given','')}".strip(", ")
                              for a in (m.get("author") or []) if a.get("family")]
            if out["authors"]:
                return out
        except Exception:
            time.sleep(1.2)
    return None

def openalex(doi):
    if not doi:
        return None
    try:
        m = get_json("https://api.openalex.org/works/doi:" + urllib.parse.quote(doi, safe="/"))
    except Exception:
        return None
    b = m.get("biblio") or {}
    out = {"src": "openalex"}
    out["venue"] = ((m.get("primary_location") or {}).get("source") or {}).get("display_name", "")
    out["volume"] = b.get("volume", "") or ""
    out["issue"] = b.get("issue", "") or ""
    p1, p2 = b.get("first_page"), b.get("last_page")
    out["page"] = f"{p1}-{p2}" if p1 and p2 and p1 != p2 else (p1 or "")
    out["year"] = m.get("publication_year")
    out["authors"] = [a["author"]["display_name"] for a in (m.get("authorships") or [])]
    return out if out["venue"] else None

papers, seen = [], {}
for c in CLUSTERS:
    fp = os.path.join(REF, f"{c}.json")
    if not os.path.exists(fp):
        continue
    with open(fp, encoding="utf-8-sig") as f:
        data = json.load(f)
    for p in data["papers"]:
        p["cluster"] = c
        k = (p.get("doi") or "").strip().lower() or (p.get("url") or "").lower()
        if k in seen:
            if c == "F":  # 中文条目字段更全，优先替换
                papers[papers.index(seen[k])] = p
                seen[k] = p
            continue
        seen[k] = p
        papers.append(p)

print("unique papers:", len(papers))
for p in papers:
    p["key"] = pick_key(p)

for i, p in enumerate(papers):
    meta = crossref(p.get("doi")) or openalex(p.get("doi"))
    if meta:
        for f in ("venue", "volume", "issue", "page", "year"):
            if meta.get(f) and not (f == "year" and p.get("year")):
                p[f"cr_{f}"] = meta[f]
        if meta.get("authors"):
            p["cr_authors"] = meta["authors"]
        p["cr_src"] = meta["src"]
    else:
        p["cr_src"] = "none"
    time.sleep(0.15)

with open(OUT, "w", encoding="utf-8") as f:
    json.dump({"papers": papers}, f, ensure_ascii=False, indent=1)

md = open(os.path.join(BASE, "report", "上篇_BIM在地外建造中的应用_综述.md"), encoding="utf-8").read()
cited = set(re.findall(r"@([A-Za-z][A-Za-z0-9_]*)", md))
keys = [p["key"] for p in papers]
print("未匹配的引用 key:", sorted(cited - set(keys)))
print("未被引用条目数:", len(set(keys) - cited))
print("已引用条目数:", len(cited & set(keys)))
print("\n补全情况：")
for p in papers:
    print(f"  {p['key']:<20} {p.get('cr_src','-'):<9} vol={p.get('cr_volume','')!s:<6} page={p.get('cr_page','')!s:<12} {p['title'][:48]}")

