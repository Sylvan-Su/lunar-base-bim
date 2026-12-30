# -*- coding: utf-8 -*-
"""把《上篇》Markdown 定稿排成中文课程报告 DOCX。

要点：封面、目录、摘要、Abstract、正文分节；正文页码重新起算；
宋体正文、黑体标题、黑白三线表；目录页码由外部回填。
"""
from __future__ import annotations

import argparse
import json
import re
from pathlib import Path

from docx import Document
from docx.enum.section import WD_SECTION_START
from docx.enum.style import WD_STYLE_TYPE
from docx.enum.table import WD_ALIGN_VERTICAL, WD_TABLE_ALIGNMENT
from docx.enum.text import (WD_ALIGN_PARAGRAPH, WD_BREAK, WD_LINE_SPACING,
                            WD_TAB_ALIGNMENT, WD_TAB_LEADER)
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Cm, Pt, RGBColor


ROOT = Path(r"D:\BIM课程")
MD_PATH = ROOT / "report" / "上篇_BIM在地外建造中的应用_综述.md"
DOCX_PATH = ROOT / "report" / "上篇_BIM在地外建造中的应用_综述.docx"
BLACK = RGBColor(0, 0, 0)
TEXT_WIDTH_CM = 15.0
SUP_TRANS = str.maketrans("⁰¹²³⁴⁵⁶⁷⁸⁹⁻", "0123456789-")
SUP_PATTERN = re.compile(r"([⁰¹²³⁴⁵⁶⁷⁸⁹⁻]+)")


# ---------- 字体与段落 ----------
def force_fonts(rpr, name: str) -> None:
    """把 rPr 中的东亚、西文、复文与复杂文种字体全部设为 name。"""
    rfonts = rpr.find(qn("w:rFonts"))
    if rfonts is None:
        rfonts = OxmlElement("w:rFonts")
        rpr.insert(0, rfonts)
    for attr in ("w:asciiTheme", "w:hAnsiTheme", "w:eastAsiaTheme", "w:cstheme"):
        if qn(attr) in rfonts.attrib:
            del rfonts.attrib[qn(attr)]
    for attr in ("w:ascii", "w:hAnsi", "w:eastAsia", "w:cs"):
        rfonts.set(qn(attr), name)


def set_run(run, name: str = "SimSun", size: float = 12, bold: bool = False):
    """设置单个 run 的字体、字号、粗细与纯黑颜色。"""
    run.font.name = name
    run.font.size = Pt(size)
    run.font.bold = bold
    run.font.color.rgb = BLACK
    force_fonts(run._element.get_or_add_rPr(), name)
    return run


def style_fonts(style, name: str, size: float, bold: bool = False) -> None:
    """统一设置样式字体，并去掉主题字体，避免被 Office 主题覆盖。"""
    style.font.name = name
    style.font.size = Pt(size)
    style.font.bold = bold
    style.font.color.rgb = BLACK
    force_fonts(style.element.get_or_add_rPr(), name)


def add_rich_text(paragraph, text: str, name: str = "SimSun",
                  size: float = 12, base_bold: bool = False) -> None:
    """转换行内 **加粗**，并把 Unicode 上标改为真正的上标格式。"""
    pieces = re.split(r"(\*\*.+?\*\*)", text)
    for piece in pieces:
        if not piece:
            continue
        is_bold = piece.startswith("**") and piece.endswith("**")
        content = piece[2:-2] if is_bold else piece
        # 表格单元格内的 <br> 转为强制换行，用来避免拆开术语
        for seg_no, segment in enumerate(content.split("<br>")):
            if seg_no:
                paragraph.add_run().add_break(WD_BREAK.LINE)
            for sub in SUP_PATTERN.split(segment):
                if not sub:
                    continue
                is_sup = bool(SUP_PATTERN.fullmatch(sub))
                shown = sub.translate(SUP_TRANS) if is_sup else sub
                run = set_run(paragraph.add_run(shown), name, size, base_bold or is_bold)
                if is_sup:
                    # 用普通数字加上标属性，避免回退到 Segoe UI
                    run.font.superscript = True


# ---------- 文档级样式与页面 ----------
def setup_document(doc: Document) -> None:
    """设置 A4、页边距、正文样式、标题样式与参考文献样式。"""
    sec = doc.sections[0]
    sec.page_width = Cm(21.0)
    sec.page_height = Cm(29.7)
    sec.top_margin = Cm(2.54)
    sec.bottom_margin = Cm(2.54)
    sec.left_margin = Cm(3.0)
    sec.right_margin = Cm(3.0)
    sec.header_distance = Cm(1.5)
    sec.footer_distance = Cm(1.5)

    normal = doc.styles["Normal"]
    style_fonts(normal, "SimSun", 12)
    normal.paragraph_format.line_spacing = 1.5
    normal.paragraph_format.space_before = Pt(0)
    normal.paragraph_format.space_after = Pt(0)
    normal.paragraph_format.first_line_indent = Pt(24)
    normal.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.LEFT
    normal.paragraph_format.widow_control = True

    h1 = doc.styles["Heading 1"]
    style_fonts(h1, "SimHei", 16, True)
    h1.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.CENTER
    h1.paragraph_format.first_line_indent = Pt(0)
    h1.paragraph_format.line_spacing = 1.2
    h1.paragraph_format.space_before = Pt(0)
    h1.paragraph_format.space_after = Pt(18)
    h1.paragraph_format.keep_with_next = True

    h2 = doc.styles["Heading 2"]
    style_fonts(h2, "SimHei", 14, True)
    h2.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.LEFT
    h2.paragraph_format.first_line_indent = Pt(0)
    h2.paragraph_format.line_spacing = 1.25
    h2.paragraph_format.space_before = Pt(12)
    h2.paragraph_format.space_after = Pt(6)
    h2.paragraph_format.keep_with_next = True

    ref = doc.styles.add_style("Reference Entry", WD_STYLE_TYPE.PARAGRAPH)
    ref.base_style = doc.styles["Normal"]
    style_fonts(ref, "SimSun", 10.5)
    ref.paragraph_format.first_line_indent = Cm(-0.74)
    ref.paragraph_format.left_indent = Cm(0.74)
    ref.paragraph_format.line_spacing = 1.15
    ref.paragraph_format.space_before = Pt(0)
    ref.paragraph_format.space_after = Pt(1.5)
    ref.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.LEFT
    ref.paragraph_format.keep_together = True

    props = doc.core_properties
    props.title = "BIM 在地外建造中的应用研究综述"
    props.subject = "——面向月球基地的地质建模、栖息舱设计与施工模拟"
    props.author = "苏世龙"
    props.last_modified_by = "苏世龙"
    props.keywords = "建筑信息模型；地外建造；月球基地；三维地质建模；选址；原位资源利用"
    props.comments = "BIM 课程报告（上篇）"
    props.language = "zh-CN"


def new_section(doc: Document, fmt: str, start: int, with_page: bool = True):
    """新建下一页节，设置页码格式与起始值，并解除页脚链接。"""
    sec = doc.add_section(WD_SECTION_START.NEW_PAGE)
    sec.page_width = Cm(21.0)
    sec.page_height = Cm(29.7)
    sec.top_margin = Cm(2.54)
    sec.bottom_margin = Cm(2.54)
    sec.left_margin = Cm(3.0)
    sec.right_margin = Cm(3.0)
    sec.header_distance = Cm(1.5)
    sec.footer_distance = Cm(1.5)
    pg = sec._sectPr.find(qn("w:pgNumType"))
    if pg is None:
        pg = OxmlElement("w:pgNumType")
        sec._sectPr.append(pg)
    pg.set(qn("w:fmt"), fmt)
    pg.set(qn("w:start"), str(start))
    sec.footer.is_linked_to_previous = False
    footer_p = sec.footer.paragraphs[0]
    footer_p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    footer_p.paragraph_format.first_line_indent = Pt(0)
    footer_p.paragraph_format.line_spacing = 1.0
    if with_page:
        add_page_field(footer_p)
    return sec


def add_page_field(paragraph) -> None:
    """在段落中插入 PAGE 域，自动显示节内页码。"""
    run = paragraph.add_run()
    set_run(run, "SimSun", 10.5)
    begin = OxmlElement("w:fldChar")
    begin.set(qn("w:fldCharType"), "begin")
    instr = OxmlElement("w:instrText")
    instr.set(qn("xml:space"), "preserve")
    instr.text = " PAGE "
    sep = OxmlElement("w:fldChar")
    sep.set(qn("w:fldCharType"), "separate")
    val = OxmlElement("w:t")
    val.text = "1"
    end = OxmlElement("w:fldChar")
    end.set(qn("w:fldCharType"), "end")
    for node in (begin, instr, sep, val, end):
        run._r.append(node)


# ---------- Markdown 解析 ----------
def parse_blocks(lines: list[str]) -> list[tuple[str, object]]:
    """把 Markdown 拆成 h1/h2/p/caption/table 五类块。"""
    blocks: list[tuple[str, object]] = []
    i = 0
    in_refs = False
    while i < len(lines):
        raw = lines[i].rstrip("\n")
        s = raw.strip()
        if not s or s == "---":
            i += 1
            continue
        if raw.startswith("### "):
            blocks.append(("h2", raw[4:].strip()))
            i += 1
            continue
        if raw.startswith("## "):
            heading_text = raw[3:].strip()
            in_refs = heading_text == "参考文献"
            blocks.append(("h1", heading_text))
            i += 1
            continue
        if in_refs:
            # 参考文献每行一条；不能按正文规则把连续行并成一段
            blocks.append(("ref", s))
            i += 1
            continue
        if raw.lstrip().startswith("|"):
            rows: list[list[str]] = []
            while i < len(lines) and lines[i].lstrip().startswith("|"):
                cells = [c.strip() for c in lines[i].strip().strip("|").split("|")]
                if not all(re.fullmatch(r":?-{2,}:?", c.replace(" ", "")) for c in cells):
                    rows.append(cells)
                i += 1
            blocks.append(("table", rows))
            continue
        if re.match(r"^表\d+-\d+\s", s):
            blocks.append(("caption", s))
            i += 1
            continue
        buf = [s]
        i += 1
        while i < len(lines):
            nxt = lines[i].strip()
            if (not nxt or nxt == "---" or lines[i].startswith("#")
                    or lines[i].lstrip().startswith("|")
                    or re.match(r"^表\d+-\d+\s", nxt)):
                break
            buf.append(nxt)
            i += 1
        blocks.append(("p", "".join(buf)))
    return blocks


# ---------- 封面、目录、摘要 ----------
def add_cover(doc: Document, title: str, subtitle: str, author: str) -> None:
    """生成黑白封面，封面所在节不设页码。"""
    first = doc.sections[0]
    first.footer.is_linked_to_previous = False
    first.footer.paragraphs[0].text = ""

    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.first_line_indent = Pt(0)
    p.paragraph_format.space_before = Pt(70)
    p.paragraph_format.space_after = Pt(0)
    p.paragraph_format.line_spacing = 1.2
    set_run(p.add_run("BIM 课程报告 · 上篇"), "SimHei", 14, True)

    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.first_line_indent = Pt(0)
    p.paragraph_format.space_before = Pt(44)
    p.paragraph_format.space_after = Pt(14)
    p.paragraph_format.line_spacing = 1.3
    set_run(p.add_run(title), "SimHei", 24, True)

    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.first_line_indent = Pt(0)
    p.paragraph_format.space_before = Pt(0)
    p.paragraph_format.space_after = Pt(0)
    p.paragraph_format.line_spacing = 1.4
    set_run(p.add_run(subtitle), "SimHei", 16, False)

    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.first_line_indent = Pt(0)
    p.paragraph_format.space_before = Pt(56)
    p.paragraph_format.space_after = Pt(0)
    p.paragraph_format.line_spacing = 1.3
    set_run(p.add_run(author), "SimSun", 16, False)

    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.first_line_indent = Pt(0)
    p.paragraph_format.space_before = Pt(205)
    p.paragraph_format.space_after = Pt(0)
    p.paragraph_format.line_spacing = 1.3
    set_run(p.add_run("2026 年 12 月"), "SimSun", 14, False)


def add_toc(doc: Document, headings: list[tuple[str, str]], pages: dict[str, int]) -> None:
    """插入静态目录；条目与页码之间用点线制表位连接。"""
    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.first_line_indent = Pt(0)
    p.paragraph_format.space_before = Pt(0)
    p.paragraph_format.space_after = Pt(18)
    p.paragraph_format.line_spacing = 1.2
    set_run(p.add_run("目  录"), "SimHei", 18, True)

    for kind, text in headings:
        p = doc.add_paragraph()
        pf = p.paragraph_format
        pf.first_line_indent = Pt(0)
        pf.alignment = WD_ALIGN_PARAGRAPH.LEFT
        pf.tab_stops.add_tab_stop(Cm(TEXT_WIDTH_CM), WD_TAB_ALIGNMENT.RIGHT, WD_TAB_LEADER.DOTS)
        if kind == "h1":
            pf.left_indent = Pt(0)
            pf.space_before = Pt(5)
            pf.space_after = Pt(2)
            pf.line_spacing = Pt(24)
            set_run(p.add_run(text), "SimHei", 12, True)
            set_run(p.add_run("\t" + str(pages.get(text, 0))), "SimHei", 10.5, True)
        else:
            pf.left_indent = Cm(0.74)
            pf.space_before = Pt(0)
            pf.space_after = Pt(0)
            pf.line_spacing = Pt(18)
            set_run(p.add_run(text), "SimSun", 10.5, False)
            set_run(p.add_run("\t" + str(pages.get(text, 0))), "SimSun", 10.5, False)


def add_front_matter(doc: Document, title: str, blocks: list[tuple[str, object]],
                     break_before: bool, line_spacing: float | None = None) -> None:
    """生成摘要页或 Abstract 页，标题与正文均黑白。"""
    p = doc.add_paragraph(style="Heading 1")
    if break_before:
        p.paragraph_format.page_break_before = True
    set_run(p.add_run(title), "SimHei", 16, True)
    for kind, value in blocks:
        if kind != "p":
            continue
        p = doc.add_paragraph(style="Normal")
        if line_spacing is not None:
            p.paragraph_format.line_spacing = line_spacing
        add_rich_text(p, str(value), "SimSun", 12)


# ---------- 正文元素 ----------
def add_caption(doc: Document, text: str) -> None:
    """添加位于表格上方的表题，黑体五号、居中、与下表同页。"""
    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    pf = p.paragraph_format
    pf.first_line_indent = Pt(0)
    pf.line_spacing = 1.15
    pf.space_before = Pt(6)
    pf.space_after = Pt(4)
    pf.keep_with_next = True
    set_run(p.add_run(text), "SimHei", 10.5, True)


def set_cell_border_bottom(cell) -> None:
    """只给表头单元格补一条 0.75 磅下框线，不添加任何底纹。"""
    tc_pr = cell._tc.get_or_add_tcPr()
    borders = OxmlElement("w:tcBorders")
    bottom = OxmlElement("w:bottom")
    bottom.set(qn("w:val"), "single")
    bottom.set(qn("w:sz"), "6")
    bottom.set(qn("w:space"), "0")
    bottom.set(qn("w:color"), "000000")
    borders.append(bottom)
    tc_pr.append(borders)


def set_table_borders(table) -> None:
    """设置三线表：顶线、底线 1.5 磅，其余内部与左右边框清空。"""
    tbl_pr = table._tbl.tblPr
    borders = OxmlElement("w:tblBorders")
    for side in ("top", "left", "bottom", "right", "insideH", "insideV"):
        el = OxmlElement(f"w:{side}")
        if side in ("top", "bottom"):
            el.set(qn("w:val"), "single")
            el.set(qn("w:sz"), "12")
            el.set(qn("w:space"), "0")
            el.set(qn("w:color"), "000000")
        else:
            el.set(qn("w:val"), "nil")
        borders.append(el)
    tbl_pr.append(borders)
    layout = OxmlElement("w:tblLayout")
    layout.set(qn("w:type"), "fixed")
    tbl_pr.append(layout)
    margins = OxmlElement("w:tblCellMar")
    for side, val in (("top", 55), ("left", 85), ("bottom", 55), ("right", 85)):
        el = OxmlElement(f"w:{side}")
        el.set(qn("w:w"), str(val))
        el.set(qn("w:type"), "dxa")
        margins.append(el)
    tbl_pr.append(margins)


def add_table(doc: Document, rows: list[list[str]]) -> None:
    """按黑白三线表排表：表头重复、行不跨页、所有文字纯黑。"""
    n_rows, n_cols = len(rows), len(rows[0])
    table = doc.add_table(rows=n_rows, cols=n_cols)
    table.alignment = WD_TABLE_ALIGNMENT.CENTER
    table.autofit = False
    table_pt = 9.5
    if n_cols == 4:
        widths = [2.8, 4.35, 4.8, 3.05]
    else:
        widths = [1.1, 2.9, 3.9, 3.6, 3.5]
    for j, width in enumerate(widths):
        table.columns[j].width = Cm(width)
    set_table_borders(table)
    for i, row in enumerate(rows):
        tr = table.rows[i]
        tr_pr = tr._tr.get_or_add_trPr()
        tr_pr.append(OxmlElement("w:cantSplit"))
        if i == 0:
            tr_pr.append(OxmlElement("w:tblHeader"))
        for j, value in enumerate(row):
            cell = tr.cells[j]
            cell.width = Cm(widths[j])
            cell.vertical_alignment = WD_ALIGN_VERTICAL.CENTER
            p = cell.paragraphs[0]
            pf = p.paragraph_format
            pf.first_line_indent = Pt(0)
            pf.left_indent = Pt(0)
            pf.right_indent = Pt(0)
            pf.space_before = Pt(1.5)
            pf.space_after = Pt(1.5)
            pf.line_spacing = 1.15
            # 行内段落与下一行同页，使整张表不跨页
            pf.keep_with_next = i < n_rows - 1
            if i == 0:
                p.alignment = WD_ALIGN_PARAGRAPH.CENTER
                add_rich_text(p, value, "SimHei", table_pt, True)
            else:
                long_text = len(value) > 10
                p.alignment = WD_ALIGN_PARAGRAPH.LEFT if (n_cols == 5 and j >= 1) else WD_ALIGN_PARAGRAPH.CENTER
                add_rich_text(p, value, "SimSun", table_pt, False)
    for cell in table.rows[0].cells:
        set_cell_border_bottom(cell)


def add_body(doc: Document, blocks: list[tuple[str, object]]) -> None:
    """排正文：章标题另起页，节标题跟随正文，参考文献用悬挂缩进。"""
    in_refs = False
    prev_kind = ""
    for kind, value in blocks:
        if kind == "h1":
            text = str(value)
            in_refs = (text == "参考文献")
            p = doc.add_paragraph(style="Heading 1")
            # 正文连续排；参考文献及文末随感各自另起页
            if text in ("参考文献", "写在最后：我对 BIM 与地外建造的思考"):
                p.paragraph_format.page_break_before = True
            set_run(p.add_run(text), "SimHei", 16, True)
        elif kind == "h2":
            p = doc.add_paragraph(style="Heading 2")
            set_run(p.add_run(str(value)), "SimHei", 14, True)
        elif kind == "caption":
            add_caption(doc, str(value))
        elif kind == "table":
            add_table(doc, value)  # type: ignore[arg-type]
        elif kind == "ref":
            p = doc.add_paragraph(style="Reference Entry")
            add_rich_text(p, str(value), "SimSun", 10.5)
        elif kind == "p":
            p = doc.add_paragraph(style="Normal")
            if prev_kind == "table":
                p.paragraph_format.space_before = Pt(6)
            add_rich_text(p, str(value), "SimSun", 12)
        prev_kind = kind


def main() -> None:
    """入口：读 Markdown、组装各节、回填目录页码、保存 DOCX。"""
    ap = argparse.ArgumentParser()
    ap.add_argument("--pages", default="", help="页码映射 JSON；首轮不传，目录暂以 0 占位")
    ap.add_argument("--out", default=str(DOCX_PATH))
    args = ap.parse_args()
    lines = MD_PATH.read_text(encoding="utf-8").splitlines()
    title = lines[0].removeprefix("# ").strip()
    subtitle = lines[2].removeprefix("## ").strip()
    author = next(line.strip() for line in lines[:8] if line.strip().startswith("202407020"))
    idx_zh = next(i for i, l in enumerate(lines) if l.strip() == "## 摘要")
    idx_en = next(i for i, l in enumerate(lines) if l.strip() == "## Abstract")
    idx_body = next(i for i, l in enumerate(lines) if l.strip() == "## 1 引言")
    zh_blocks = parse_blocks(lines[idx_zh + 1: idx_en])
    en_blocks = parse_blocks(lines[idx_en + 1: idx_body])
    body_blocks = parse_blocks(lines[idx_body:])
    headings = [(kind, str(value)) for kind, value in body_blocks if kind in ("h1", "h2")]
    pages: dict[str, int] = {}
    if args.pages:
        data = json.loads(Path(args.pages).read_text(encoding="utf-8"))
        pages = {k: int(v) for k, v in data["pages"].items()}

    doc = Document()
    setup_document(doc)
    add_cover(doc, title, subtitle, author)
    new_section(doc, "lowerRoman", 1, with_page=True)
    add_toc(doc, headings, pages)
    add_front_matter(doc, "摘要", zh_blocks, break_before=True)
    add_front_matter(doc, "Abstract", en_blocks, break_before=True, line_spacing=1.10)
    new_section(doc, "decimal", 1, with_page=True)
    add_body(doc, body_blocks)

    out = Path(args.out)
    out.parent.mkdir(parents=True, exist_ok=True)
    doc.save(out)
    print(f"saved: {out}")
    print(f"body headings: {len(headings)}; toc pages provided: {len(pages)}")


if __name__ == "__main__":
    main()
