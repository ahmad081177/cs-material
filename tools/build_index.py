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
# Hebrew titles of the same units (site/he/ pages; see i18n/he/README.md). Keep the ids in sync with UNITS above.
UNIT_TITLES_HE = {
    "basics-1": "ההתחלה: תוכנית, משתנים ופעולות",
    "basics-2": "מחרוזות ופעולות מתמטיות",
    "basics-3": "תנאים (if)",
    "basics-4": "לולאות וטבלת מעקב",
    "basics-5": "פעולות חיצוניות (static) ויישומן: מונטה קרלו",
    "basics-6": "מערכים: לולאות מקוננות, אלגוריתמים, מיון וחיפוש",
    "basics-7": "מחלקות ועצמים",
    "basics-8": "נושאים מתקדמים: switch ומערכים דו־ממדיים",
    "basics-9": "הכנה לבחינה",
    "ds-1": "רקורסיה (Recursion)",
    "ds-2": "יעילות (Big-O) ויישומה: פיבונאצ׳י ואקרמן",
    "ds-3": "מחסנית Stack ותור Queue",
    "ds-4": "שרשרת חוליות Node ורשימות מקושרות",
    "ds-5": "עצים בינאריים BinNode",
    "ds-6": "הכנה לבחינה",
    "ds-7": "מסלול: תכנות מונחה עצמים (הפרק השני)",
}
META = re.compile(r'<meta\s+name="lesson:(\w+)"\s+content="([^"]*)"', re.I)
TITLE = re.compile(r"<title>(.*?)</title>", re.I | re.S)


def scan(lessons_dir: Path, rel_base: Path, problems: list):
    unit_ids = {u[0] for u in UNITS}
    lessons = []
    for f in sorted(lessons_dir.rglob("*.html")):
        if f.name.startswith("_"):
            continue
        html = f.read_text(encoding="utf-8")
        meta = {k: unescape(v) for k, v in META.findall(html)}
        t = TITLE.search(html)
        rel = f.relative_to(rel_base).as_posix()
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
    return lessons


def units_for(titles=None):
    units, per_track = [], {}
    for u, t, title in UNITS:
        per_track[t] = per_track.get(t, 0) + 1
        units.append({"id": u, "track": t, "no": per_track[t], "title": (titles or {}).get(u, title)})
    return units


def write_manifest(out: Path, units, lessons):
    out.write_text("window.UNITS = " + json.dumps(units, ensure_ascii=False, indent=1) + ";\n"
                   "window.LESSONS = " + json.dumps(lessons, ensure_ascii=False, indent=1) + ";\n", encoding="utf-8")


def main() -> int:
    problems = []
    lessons = scan(SITE / "lessons", SITE, problems)
    for u, track, _ in UNITS:
        orders = [l["order"] for l in lessons if l["unit"] == u]
        later = [l for l in lessons if l["track"] == track and l["unit"] != u and orders
                 and min(orders) < l["order"] < max(orders)]
        for l in later:
            problems.append(f"{l['file']}: lesson order {l['order']} falls inside unit {u} but belongs to {l['unit']}")
    out = SITE / "assets" / "manifest.js"
    write_manifest(out, units_for(), lessons)
    print(f"wrote {out.relative_to(SITE.parent)}: {len(lessons)} lessons")
    # Hebrew: site/he mirrors site/ (same relative file names); only pages that exist there are listed.
    he_dir = SITE / "he"
    he_lessons = scan(he_dir / "lessons", he_dir, problems) if (he_dir / "lessons").exists() else []
    write_manifest(SITE / "assets" / "manifest.he.js", units_for(UNIT_TITLES_HE), he_lessons)
    he_pages = sorted(f.relative_to(he_dir).as_posix() for f in he_dir.rglob("*.html")) if he_dir.exists() else []
    (SITE / "assets" / "langmap.js").write_text("window.HE_PAGES = " + json.dumps(he_pages, ensure_ascii=False) + ";\n", encoding="utf-8")
    print(f"wrote site/assets/manifest.he.js ({len(he_lessons)} lessons) and langmap.js ({len(he_pages)} Hebrew pages)")
    for p in problems:
        print("WARN", p)
    return 1 if problems else 0


if __name__ == "__main__":
    sys.exit(main())
