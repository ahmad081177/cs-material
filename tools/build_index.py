#!/usr/bin/env python3
"""Scan site/lessons/**/*.html and write site/assets/manifest.js (window.LESSONS = [...]).

Each lesson declares metadata in <meta name="lesson:..."> tags (track, order, id, summary, minutes)
plus <title>. Files starting with "_" are ignored (drafts / templates).
Run after adding or renaming a lesson:   python tools/build_index.py
"""
import json, re, sys
from html import unescape
from pathlib import Path

SITE = Path(__file__).resolve().parent.parent / "site"
META = re.compile(r'<meta\s+name="lesson:(\w+)"\s+content="([^"]*)"', re.I)
TITLE = re.compile(r"<title>(.*?)</title>", re.I | re.S)


def main() -> int:
    lessons, problems = [], []
    for f in sorted((SITE / "lessons").rglob("*.html")):
        if f.name.startswith("_"):
            continue
        html = f.read_text(encoding="utf-8")
        meta = {k: unescape(v) for k, v in META.findall(html)}
        t = TITLE.search(html)
        rel = f.relative_to(SITE).as_posix()
        for need in ("track", "order", "summary"):
            if need not in meta:
                problems.append(f"{rel}: missing <meta name=\"lesson:{need}\">")
        if not t:
            problems.append(f"{rel}: missing <title>")
            continue
        lessons.append({
            "file": rel,
            "track": meta.get("track", "basics"),
            "order": int(meta.get("order", 999)),
            "id": meta.get("id", ""),
            "title": unescape(t.group(1).strip()),
            "summary": meta.get("summary", ""),
            "minutes": int(meta.get("minutes", 0) or 0),
        })
    lessons.sort(key=lambda l: (l["track"], l["order"]))
    out = SITE / "assets" / "manifest.js"
    out.write_text("window.LESSONS = " + json.dumps(lessons, ensure_ascii=False, indent=1) + ";\n", encoding="utf-8")
    print(f"wrote {out.relative_to(SITE.parent)}: {len(lessons)} lessons")
    for p in problems:
        print("WARN", p)
    return 1 if problems else 0


if __name__ == "__main__":
    sys.exit(main())
