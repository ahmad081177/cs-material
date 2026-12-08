#!/usr/bin/env python3
"""Extract text from every PDF under docs/ into .scratch/txt/ (git-ignored).

    python -I tools/extract_pdfs.py            # all PDFs
Requires PyMuPDF (pip install pymupdf).

CAVEATS (learned the hard way):
  * Arabic text extracts with corrupted letters (e.g. ي -> ر/ت). NEVER copy Arabic terms from the
    extracted text; read the rendered page image instead (tools/pdf_page.py).
  * Hebrew in exam papers is often in reversed/visual order, so Hebrew keyword greps are unreliable
    (a recursion question may not contain the word "רקורסיה" at all). Code identifiers
    (Stack<, Queue<, Node<, BinNode<, foo/goo) extract reliably.
  * Some files are scanned images with no text layer (t381_2018, t381_2019): render and read visually.
"""
import glob, os, sys
import fitz  # PyMuPDF

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DOCS, OUT = os.path.join(ROOT, "docs"), os.path.join(ROOT, ".scratch", "txt")
os.makedirs(OUT, exist_ok=True)
for p in sorted(glob.glob(os.path.join(DOCS, "**", "*.pdf"), recursive=True)):
    d = fitz.open(p)
    name = os.path.relpath(p, DOCS).replace(os.sep, "__").replace(" ", "_")
    txt = "\n".join(f"--- page {i + 1} ---\n" + pg.get_text() for i, pg in enumerate(d))
    open(os.path.join(OUT, name + ".txt"), "w", encoding="utf-8").write(txt)
    print(f"{len(d):3d} pages {len(txt):7d} chars  {name}" + ("   <-- NO TEXT (scanned)" if len(txt) < 2000 else ""))
