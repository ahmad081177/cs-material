#!/usr/bin/env python3
"""Render PDF pages to PNG so they can be READ VISUALLY (the Read tool cannot open PDFs here: no poppler).

    python -I tools/pdf_page.py docs/899271/T271_2025.pdf 2 4 7      # pages are 1-based
Writes .scratch/pages/<pdfname>_p<N>.png at 80 dpi (readable, small). Use --dpi=130 for dense pages.
Then open the PNG with the Read tool. Use this for: Arabic terms, diagrams (lists/trees/queues), scanned exams.
"""
import os, sys
import fitz

args = [a for a in sys.argv[1:] if not a.startswith("--")]
dpi = next((int(a.split("=")[1]) for a in sys.argv[1:] if a.startswith("--dpi=")), 80)
if len(args) < 2:
    sys.exit(__doc__)
pdf, pages = args[0], [int(x) for x in args[1:]]
out = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), ".scratch", "pages")
os.makedirs(out, exist_ok=True)
doc = fitz.open(pdf)
for n in pages:
    path = os.path.join(out, f"{os.path.splitext(os.path.basename(pdf))[0]}_p{n}.png")
    doc[n - 1].get_pixmap(dpi=dpi).save(path)
    print(path)
