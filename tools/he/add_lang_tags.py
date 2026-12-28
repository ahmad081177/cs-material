#!/usr/bin/env python3
"""One-off / idempotent: make every Arabic page load assets/langmap.js + assets/lang.js (language bootstrap + switch button).
Inserted right after the <meta name="viewport"> line, so the redirect for returning Hebrew readers runs before first paint.
Run again after adding pages by hand (the lesson template already contains the tags)."""
import re, sys
from pathlib import Path
SITE = Path(__file__).resolve().parent.parent.parent / "site"
n = 0
for f in sorted(SITE.rglob("*.html")):
    rel = f.relative_to(SITE).as_posix()
    if rel.startswith("he/") or f.name.startswith("_"):
        continue
    s = f.read_bytes().decode("utf-8")
    if "assets/lang.js" in s:
        continue
    up = "../" * (rel.count("/"))
    nl = "\r\n" if "\r\n" in s else "\n"
    tag = f'<script src="{up}assets/langmap.js"></script><script src="{up}assets/lang.js"></script>'
    s2, k = re.subn(r'(<meta\s+name="viewport"[^>]*>)', lambda m: m.group(1) + nl + tag, s, count=1)
    if not k:
        print("no viewport meta:", rel); continue
    f.write_bytes(s2.encode("utf-8")); n += 1
print("tags added to", n, "pages")
