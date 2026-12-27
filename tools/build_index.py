#!/usr/bin/env python3
"""Scan site/lessons/**/*.html and write site/assets/manifest.js (window.UNITS = [...]; window.LESSONS = [...]).

Each lesson declares metadata in <meta name="lesson:..."> tags (track, order, id, unit, summary, minutes)
plus <title>. Files starting with "_" are ignored (drafts / templates).
`lesson:unit` must be one of the unit ids in UNITS below (the index groups lessons track -> unit -> lesson).
Run after adding or renaming a lesson:   python tools/build_index.py
"""
import json, re, sys
from html import unescape
from pathlib import Path

SITE = Path(__file__).resolve().parent.parent / "site"

# Topic hierarchy shown on the index page. Order inside a track = list order; lessons inside a unit sort by lesson:order.
UNITS = [
    ("basics-1", "basics", "البداية: البرنامج والمتغيّرات والعمليات"),
    ("basics-2", "basics", "النصوص والدوال الرياضية"),
    ("basics-3", "basics", "الشروط (if)"),
    ("basics-4", "basics", "حلقات التكرار وجدول التتبّع"),
    ("basics-5", "basics", "العمليات الخارجية (static methods) وتطبيقها: مونتي كارلو"),
    ("basics-6", "basics", "المصفوفات: الحلقات المتداخلة، الخوارزميات، التصنيف والبحث"),
    ("basics-7", "basics", "الفئات والكائنات"),
    ("basics-8", "basics", "مواضيع متقدّمة: switch والمصفوفات الثنائية"),
    ("basics-9", "basics", "التحضير للامتحان"),
    ("ds-1", "ds", "الاستدعاء الذاتي (Recursion)"),
    ("ds-2", "ds", "الكفاءة (Big-O) وتطبيقها: فيبوناتشي وأكرمان"),
    ("ds-3", "ds", "الراصة Stack والدور Queue"),
    ("ds-4", "ds", "سلسلة الحلقات Node والقوائم المترابطة"),
    ("ds-5", "ds", "الأشجار البينارية BinNode"),
    ("ds-6", "ds", "التحضير للامتحان"),
    ("ds-7", "ds", "المسار: البرمجة الموجّهة كائنات (الفصل الثاني)"),
]
META = re.compile(r'<meta\s+name="lesson:(\w+)"\s+content="([^"]*)"', re.I)
TITLE = re.compile(r"<title>(.*?)</title>", re.I | re.S)


def main() -> int:
    lessons, problems = [], []
    unit_ids = {u[0] for u in UNITS}
    for f in sorted((SITE / "lessons").rglob("*.html")):
        if f.name.startswith("_"):
            continue
        html = f.read_text(encoding="utf-8")
        meta = {k: unescape(v) for k, v in META.findall(html)}
        t = TITLE.search(html)
        rel = f.relative_to(SITE).as_posix()
        for need in ("track", "order", "summary", "unit"):
            if need not in meta:
                problems.append(f"{rel}: missing <meta name=\"lesson:{need}\">")
        if meta.get("unit") and meta["unit"] not in unit_ids:
            problems.append(f"{rel}: unknown lesson:unit \"{meta['unit']}\" (see UNITS in tools/build_index.py)")
        if not t:
            problems.append(f"{rel}: missing <title>")
            continue
        lessons.append({
            "file": rel,
            "track": meta.get("track", "basics"),
            "unit": meta.get("unit", ""),
            "order": int(meta.get("order", 999)),
            "id": meta.get("id", ""),
            "title": unescape(t.group(1).strip()),
            "summary": meta.get("summary", ""),
            "minutes": int(meta.get("minutes", 0) or 0),
        })
    lessons.sort(key=lambda l: (l["track"], l["order"]))
    for u, track, _ in UNITS:
        orders = [l["order"] for l in lessons if l["unit"] == u]
        later = [l for l in lessons if l["track"] == track and l["unit"] != u and orders
                 and min(orders) < l["order"] < max(orders)]
        for l in later:
            problems.append(f"{l['file']}: lesson order {l['order']} falls inside unit {u} but belongs to {l['unit']}")
    units, per_track = [], {}
    for u, t, title in UNITS:
        per_track[t] = per_track.get(t, 0) + 1
        units.append({"id": u, "track": t, "no": per_track[t], "title": title})
    out = SITE / "assets" / "manifest.js"
    out.write_text("window.UNITS = " + json.dumps(units, ensure_ascii=False, indent=1) + ";\n"
                   "window.LESSONS = " + json.dumps(lessons, ensure_ascii=False, indent=1) + ";\n", encoding="utf-8")
    print(f"wrote {out.relative_to(SITE.parent)}: {len(lessons)} lessons")
    for p in problems:
        print("WARN", p)
    return 1 if problems else 0


if __name__ == "__main__":
    sys.exit(main())
