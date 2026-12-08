#!/usr/bin/env python3
"""Static audit of lesson HTML for systemic defects that the overflow check cannot see.

    python tools/audit_lessons.py            # all lessons;  exit 1 if any problem
    python tools/audit_lessons.py site/lessons/ds/d05-stack.html

Checks:
  walk-lines   data-walk references a line number beyond the code block's length (or an unreachable group)
  walk-caps    data-caps count != data-walk groups
  td-en        <td class="en"> (breaks table layout)
  h2-number    <h2> starting with "1)" / "2." (number lands on the wrong end in RTL)
  arabic-code  Arabic letters inside <pre class="code"> or <div class="out"> (bidi scramble, not exam style)
  bad-terms    wrong/legacy terms: بوليني, الصنف (class), مؤشر used for pointer-like contexts is NOT auto-checked
  inline-style style="..." count (informational, flagged if > 3 per lesson)
  meta         missing lesson:* meta tags / title
  dup-id       two lessons with the same lesson:id
"""
import re, sys, glob, os
from html import unescape

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
files = sys.argv[1:] or sorted(glob.glob(os.path.join(ROOT, 'site', 'lessons', '**', '*.html'), recursive=True))
files = [f for f in files if not os.path.basename(f).startswith('_')]
AR = re.compile(r'[؀-ۿ]')
problems, ids = 0, {}

def lines_of(block):
    t = unescape(re.sub(r'<[^>]+>', '', block)).replace('\r', '')
    ls = t.split('\n')
    while ls and not ls[0].strip(): ls.pop(0)
    while ls and not ls[-1].strip(): ls.pop()
    return ls

def parse_lines(spec):
    out = []
    for p in spec.split(','):
        a = [int(x) for x in p.split('-') if x.strip().isdigit()]
        if len(a) == 1: out.append(a[0])
        elif len(a) == 2: out += list(range(a[0], a[1] + 1))
    return out

for f in files:
    rel = os.path.relpath(f, ROOT).replace('\\', '/')
    s = open(f, encoding='utf-8').read()
    slides = re.findall(r'<section.*?</section>', s, re.S)
    msgs = []
    for i, sl in enumerate(slides, 1):
        for m in re.finditer(r'<pre class="code[^"]*"([^>]*)>(.*?)</pre>', sl, re.S):
            attrs, body = m.group(1), m.group(2)
            w = re.search(r'data-walk="([^"]*)"', attrs)
            if w:
                n = len(lines_of(body))
                groups = w.group(1).split('|')
                mx = max([max(parse_lines(g) or [0]) for g in groups])
                if mx > n: msgs.append(f'walk-lines  s{i}: walk references line {mx} but code has {n} lines')
                c = re.search(r'data-caps="([^"]*)"', attrs)
                if c and len(c.group(1).split('|')) != len(groups):
                    msgs.append(f'walk-caps   s{i}: {len(groups)} walk groups but {len(c.group(1).split("|"))} captions')
            # Arabic *comments* in code render acceptably (verified visually); only flag Arabic outside comments
            for ln in unescape(re.sub(r'<[^>]+>', '', body)).splitlines():
                if AR.search(ln.split('//')[0]):
                    msgs.append(f'arabic-code s{i}: Arabic text in code (not a comment)'); break
        for m in re.finditer(r'<div class="out[^"]*"[^>]*>(.*?)</div>', sl, re.S):
            if AR.search(unescape(re.sub(r'<[^>]+>', '', m.group(1)))):
                msgs.append(f'arabic-code s{i}: Arabic text inside an output box')
        if re.search(r'<td class="en"', sl): msgs.append(f'td-en       s{i}: <td class="en"> breaks table layout')
        h = re.search(r'<h2[^>]*>\s*(\d+[\).]|[A-Za-z]\))', sl)
        if h: msgs.append(f'h2-number   s{i}: title starts with "{h.group(1)}" (wrong end in RTL) — use «النوع 1:» style')
    text = unescape(re.sub(r'<[^>]+>', ' ', s))
    for bad in ('بوليني', 'الصنف'):
        if bad in text: msgs.append(f'bad-terms   "{bad}" appears {text.count(bad)}×')
    ninl = len(re.findall(r'\sstyle="', s))
    if ninl > 3: msgs.append(f'inline-style {ninl} inline style= attributes (prefer classes)')
    meta = dict(re.findall(r'<meta name="lesson:(\w+)" content="([^"]*)"', s))
    for k in ('track', 'order', 'id', 'summary', 'minutes'):
        if k not in meta: msgs.append(f'meta        missing lesson:{k}')
    if 'id' in meta:
        if meta['id'] in ids: msgs.append(f'dup-id      {meta["id"]} also in {ids[meta["id"]]}')
        ids[meta['id']] = rel
    if msgs:
        problems += len(msgs)
        print(f'{rel}: {len(slides)} slides')
        for m in msgs: print('   ' + m)
    else:
        print(f'{rel}: {len(slides)} slides  ✅')
print('\nTOTAL problems:', problems)
sys.exit(1 if problems else 0)
