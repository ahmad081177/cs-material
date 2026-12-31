#!/usr/bin/env python3
"""Hebrew translation pipeline (translation memory + deterministic build).  See i18n/he/README.md.

The Arabic page in site/ is the single source of truth. For every page we extract the *translatable segments*
(inner HTML of block elements, attribute texts, Arabic code comments, JS string literals). Code, markup, numbers and
trace tables are never touched. The Hebrew page site/he/<same path> is then BUILT = Arabic page with every segment
replaced by its Hebrew translation (+ mechanical fixes: lang, font, asset paths, manifest). Translations are stored per
page in i18n/he/tm/<page>.json, keyed by a hash of the Arabic text, so when the Arabic changes only the changed segments
become pending again.

  python tools/he/hei18n.py status [--next N]       refresh TMs, rewrite i18n/he/PROGRESS.md, list the next N pending pages
  python tools/he/hei18n.py todo <page> [--chars N] print pending segments of a page (id + Arabic), at most ~N chars
  python tools/he/hei18n.py merge <page> <file|->   merge translations ("### id" blocks) into the TM (validated)
  python tools/he/hei18n.py build [page ...|--all]  write site/he/<page> for pages with no pending segment (+ verify)
  python tools/he/hei18n.py verify [page ...|--all] re-verify built Hebrew pages against the Arabic source

<page> is the path relative to site/, e.g. lessons/basics/b01-intro.html  (a unique substring such as b01-intro also works).
"""
import argparse, difflib, hashlib, json, re, subprocess, sys
from collections import Counter
from html.parser import HTMLParser
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent.parent
SITE = ROOT / "site"
TM_DIR = ROOT / "i18n" / "he" / "tm"
PROGRESS = ROOT / "i18n" / "he" / "PROGRESS.md"
AR = re.compile("[\u0600-\u06FF\u0750-\u077F\uFB50-\uFDFF\uFE70-\uFEFF]")
ARL = re.compile("[\u0621-\u064A\u066E-\u06D3\u0750-\u077F\uFB50-\uFDFF\uFE70-\uFEFF]")   # Arabic letters only (no punctuation)
HEB = re.compile("[\u05D0-\u05EA]")
COMMENT = re.compile(r"<!--.*?-->", re.S)

VOID = {"area", "base", "br", "col", "embed", "hr", "img", "input", "link", "meta", "param", "source", "track", "wbr"}
INLINE = {"a", "abbr", "b", "bdi", "bdo", "big", "br", "button", "cite", "code", "data", "del", "dfn", "em", "font", "i", "img",
          "input", "ins", "kbd", "label", "mark", "q", "s", "samp", "small", "span", "strike", "strong", "sub", "sup", "time",
          "tt", "u", "var", "wbr"}
SKIP_ATTRS = {"href", "src", "class", "id", "style", "type", "name", "rel", "lang", "dir", "charset", "viewport"}


# ----------------------------------------------------------------------------- tokenizer / tree
class _Tok(HTMLParser):
    def __init__(self, src):
        super().__init__(convert_charrefs=False)
        self.src, self.toks, self.starts = src, [], [0]
        for m in re.finditer("\n", src):
            self.starts.append(m.end())

    def off(self):
        l, c = self.getpos()
        return self.starts[l - 1] + c

    def handle_starttag(self, tag, attrs): self.toks.append(("start", self.off(), tag))
    def handle_startendtag(self, tag, attrs): self.toks.append(("selfclose", self.off(), tag))
    def handle_endtag(self, tag): self.toks.append(("end", self.off(), tag))
    def handle_data(self, data): self.toks.append(("text", self.off(), None))
    def handle_entityref(self, name): self.toks.append(("text", self.off(), None))
    def handle_charref(self, name): self.toks.append(("text", self.off(), None))
    def handle_comment(self, data): self.toks.append(("comment", self.off(), None))
    def handle_decl(self, decl): self.toks.append(("decl", self.off(), None))
    def handle_pi(self, data): self.toks.append(("decl", self.off(), None))
    def unknown_decl(self, data): self.toks.append(("decl", self.off(), None))


class El:
    def __init__(self, name, s, se):
        self.name, self.s, self.se, self.ce, self.e, self.kids = name, s, se, None, None, []


class Tx:
    def __init__(self, s, e, comment=False):
        self.s, self.e, self.comment = s, e, comment


def parse(src):
    p = _Tok(src)
    p.feed(src)
    p.close()
    toks = p.toks
    ends = [t[1] for t in toks[1:]] + [len(src)]
    root = El("#root", 0, 0)
    root.ce = root.e = len(src)
    stack = [root]
    for (kind, s, name), e in zip(toks, ends):
        top = stack[-1]
        if kind in ("text", "comment", "decl"):
            if kind == "decl":
                continue
            if top.kids and isinstance(top.kids[-1], Tx) and top.kids[-1].comment == (kind == "comment") and kind == "text" and top.kids[-1].e == s:
                top.kids[-1].e = e
            else:
                top.kids.append(Tx(s, e, kind == "comment"))
        elif kind in ("start", "selfclose"):
            el = El(name, s, e)
            top.kids.append(el)
            if kind == "selfclose" or name in VOID:
                el.ce, el.e = e, e
            else:
                stack.append(el)
        elif kind == "end":
            idx = next((i for i in range(len(stack) - 1, 0, -1) if stack[i].name == name), None)
            if idx is None:
                continue
            while len(stack) > idx + 1:
                x = stack.pop()
                x.ce, x.e = s, s
            x = stack.pop()
            x.ce, x.e = s, e
    for x in stack[1:]:
        x.ce, x.e = len(src), len(src)
    return root


# ----------------------------------------------------------------------------- segment extraction
ATTR = re.compile(r"""\s([\w:.-]+)\s*=\s*(?:"([^"]*)"|'([^']*)')""")
JS_TOK = re.compile(r"""//[^\n]*|/\*.*?\*/|'(?:[^'\\\n]|\\.)*'|"(?:[^"\\\n]|\\.)*\"""", re.S)


def seg_id(kind, q, text):
    return hashlib.sha1(f"{kind}\0{q}\0{text}".encode("utf-8")).hexdigest()[:10]


def extract(src):
    """-> list of dict(kind, q, s, e, text, id) in document order (positions into src)."""
    root = parse(src)
    out = []

    def add(kind, s, e, q=""):
        t = src[s:e]
        if t.strip() and AR.search(COMMENT.sub("", t)):
            out.append({"kind": kind, "q": q, "s": s, "e": e, "text": t, "id": seg_id(kind, q, t)})

    def inline_ok(el):
        return el.name in INLINE and all(inline_ok(k) for k in el.kids if isinstance(k, El))

    def attrs_of(el):
        raw = src[el.s:el.se]
        for m in ATTR.finditer(raw):
            name = m.group(1).lower()
            if name in SKIP_ATTRS:
                continue
            g = 2 if m.group(2) is not None else 3
            if AR.search(m.group(g)):
                add("attr", el.s + m.start(g), el.s + m.end(g), '"' if g == 2 else "'")

    def pre_segs(el):
        a, b = el.se, el.ce
        pos = a
        for line in src[a:b].split("\n"):
            m = AR.search(line)
            if m:
                c = re.search(r"//[ \t]*", line)
                if c and c.start() < m.start():
                    st, en = c.end(), len(line.rstrip())
                else:
                    st = m.start()
                    en = max(i for i, ch in enumerate(line) if AR.match(ch)) + 1
                add("pre", pos + st, pos + en)
            pos += len(line) + 1

    def script_segs(el):
        a, b = el.se, el.ce
        js = src[a:b]
        for m in JS_TOK.finditer(js):
            t = m.group(0)
            if t[0] in "'\"" and AR.search(t):
                add("js", a + m.start() + 1, a + m.end() - 1, t[0])

    def walk(el):
        if el.name != "#root":
            attrs_of(el)
        if el.name == "script":
            if not re.search(r"\ssrc\s*=", src[el.s:el.se]):
                script_segs(el)
            return
        if el.name == "style":
            return
        if el.name == "pre":
            pre_segs(el)
            return
        run = []

        def flush():
            if run:
                s, e = run[0].s, run[-1].e
                t = src[s:e]
                add("html", s + len(t) - len(t.lstrip()), e - (len(t) - len(t.rstrip())))
            run.clear()

        for k in el.kids:
            if isinstance(k, Tx) or inline_ok(k):
                run.append(k)
            else:
                flush()
                walk(k)
        flush()

    walk(root)
    out.sort(key=lambda x: x["s"])
    return out


# ----------------------------------------------------------------------------- validation of one translation
TAG = re.compile(r"<(/?)([A-Za-z][\w:-]*)([^>]*)>")
LATIN = re.compile(r"[A-Za-z_][A-Za-z0-9_]*")


def skeleton(t):
    res = []
    for m in TAG.finditer(COMMENT.sub("", t)):
        cls = re.search(r"""class\s*=\s*["']([^"']*)""", m.group(3))
        res.append((m.group(1), m.group(2).lower(), cls.group(1) if cls else ""))
    return res


def plain(t):
    t = COMMENT.sub(" ", t)
    t = TAG.sub(" ", t)
    return re.sub(r"&#?\w+;", " ", t)


def validate(seg, he, force=False):
    errs = []
    ar = seg["text"]
    if not he.strip():
        return ["empty translation"]
    if AR.search(COMMENT.sub("", he)):
        errs.append("Arabic letters remain: " + "".join(AR.findall(he))[:20])
    if not HEB.search(he) and ARL.search(COMMENT.sub("", ar)):
        errs.append("no Hebrew letters")
    if skeleton(ar) != skeleton(he):
        errs.append(f"HTML tags differ: Arabic has {[('/' if a else '') + b for a, b, c in skeleton(ar)]} / Hebrew has {[('/' if a else '') + b for a, b, c in skeleton(he)]} (tag order, tag names and class attributes must be identical)")
    if seg["kind"] == "attr" and seg["q"] in he:
        errs.append(f"raw {seg['q']} inside an attribute value (use &quot; or the Hebrew quote marks ״ ׳)")
    if seg["kind"] == "js" and seg["q"] in re.sub(r"\\.", "", he):
        errs.append(f"unescaped {seg['q']} inside a JS string")
    if seg["kind"] == "js" and ("\n" in he):
        errs.append("newline inside a JS string")
    if not force:
        da, dh = Counter(re.findall(r"\d+", plain(ar))), Counter(re.findall(r"\d+", plain(he)))
        if da != dh:
            errs.append(f"numbers differ: Arabic {dict(da)} / Hebrew {dict(dh)} (add ! after the id to override: '### id !')")
        la, lh = Counter(LATIN.findall(plain(ar))), Counter(LATIN.findall(plain(he)))
        miss = [w for w, n in la.items() if lh[w] < n]
        if miss:
            errs.append(f"Latin/code words missing in Hebrew: {miss} (keep identifiers/English terms; '### id !' to override)")
    return errs


# ----------------------------------------------------------------------------- placeholders (keep code spans out of the agent's way)
PH = re.compile(r"\[\[(\d+)\]\]")


def mask(text):
    """Replace inline elements that contain no Arabic (<code>x</code>, <span class="en">Stack</span>, <b>25</b> ...) by [[n]]."""
    root = parse(text)
    reps = []

    def walk(kids):
        for k in kids:
            if isinstance(k, El):
                full = text[k.s:k.e]
                if k.name not in ("br", "wbr") and not AR.search(COMMENT.sub("", full)):
                    reps.append((k.s, k.e, full))
                else:
                    walk(k.kids)

    walk(root.kids)
    out, pos, raws = [], 0, []
    for s_, e_, full in reps:
        out.append(text[pos:s_])
        raws.append(full)
        out.append(f"[[{len(raws)}]]")
        pos = e_
    out.append(text[pos:])
    return "".join(out), raws


def unmask(he, raws):
    found = [int(n) for n in PH.findall(he)]
    if sorted(found) != list(range(1, len(raws) + 1)):
        return None, f"placeholders: the Arabic has [[1]]..[[{len(raws)}]], each must appear exactly once in the Hebrew (found {found})"
    return PH.sub(lambda m: raws[int(m.group(1)) - 1], he), None


# ----------------------------------------------------------------------------- translation memory
def pages():
    res = []
    for f in sorted(SITE.rglob("*.html")):
        rel = f.relative_to(SITE).as_posix()
        if rel.startswith(("he/", "practice/")) or f.name.startswith("_"):   # practice/ = Arabic-only question bank (JS data), no Hebrew twin
            continue
        res.append(rel)
    return res


def order_key(rel):
    d = rel.split("/")
    grp = {"index.html": 0, "teacher.html": 1}.get(rel, None)
    if grp is not None:
        return (grp, rel)
    tracks = {"lessons/basics": 2, "lessons/ds": 3, "homework": 4, "mock": 5}
    return (tracks.get("/".join(d[:-1]), 9), rel)


def tm_path(rel):
    return TM_DIR / (rel + ".json")


def read_src(rel):
    return (SITE / rel).read_bytes().decode("utf-8").replace("\r\n", "\n")


def load_tm(rel):
    p = tm_path(rel)
    if p.exists():
        return {s["id"]: s for s in json.loads(p.read_text(encoding="utf-8"))["segments"]}
    return {}


_GLOBAL = None
_CONFLICTS = {}   # id -> {he, ...} when different pages hold different translations for the same Arabic text


def global_index():
    global _GLOBAL
    if _GLOBAL is None:
        _GLOBAL = {}
        _CONFLICTS.clear()
        if TM_DIR.exists():
            for p in sorted(TM_DIR.rglob("*.json"), key=lambda q: q.as_posix()):   # sorted: first page (by path) wins, deterministic
                for s in json.loads(p.read_text(encoding="utf-8"))["segments"]:
                    if s.get("he"):
                        if s["id"] in _GLOBAL and _GLOBAL[s["id"]] != s["he"]:
                            _CONFLICTS.setdefault(s["id"], {_GLOBAL[s["id"]]}).add(s["he"])
                        _GLOBAL.setdefault(s["id"], s["he"])
    return _GLOBAL


def fuzzy_draft(seg_text, kind, orphans, min_ratio=0.75):
    """Nearest previous (orphaned) translation of the same kind: (he, ratio) or None. Only a draft, the segment stays pending."""
    best = None
    a = plain(seg_text)
    for o in orphans:
        if o.get("kind") != kind:
            continue
        sm = difflib.SequenceMatcher(None, a, plain(o["ar"]), autojunk=False)
        if sm.real_quick_ratio() < min_ratio or sm.quick_ratio() < min_ratio:
            continue
        r = sm.ratio()
        if r >= min_ratio and (best is None or r > best[1]):
            best = (o["he"], round(r, 2))
    return best


def refresh(rel, write=True):
    """Re-extract the Arabic page; returns (segments incl. 'he', raw extraction)."""
    src = read_src(rel)
    ext = extract(src)
    old, gidx, segs, seen = load_tm(rel), global_index(), [], set()
    ids = {x["id"] for x in ext}
    orphans = [o for i, o in old.items() if i not in ids and o.get("he")]   # translations whose Arabic text was edited
    for x in ext:
        if x["id"] in seen:
            continue
        seen.add(x["id"])
        o = old.get(x["id"]) or {}
        he, borrowed = o.get("he") or "", bool(o.get("borrowed")) and bool(o.get("he"))
        if not he and x["id"] in gidx:                       # same Arabic text translated on another page: reuse, but flag for review
            he, borrowed = gidx[x["id"]], True
        seg = {"id": x["id"], "kind": x["kind"], "q": x["q"], "ar": x["text"], "he": he}
        if borrowed:
            seg["borrowed"] = True
        if not he:
            d = ({"he": o["draft"], "ratio": o.get("draft_ratio", 0)} if o.get("draft") else None) or \
                (lambda f: f and {"he": f[0], "ratio": f[1]})(fuzzy_draft(x["text"], x["kind"], orphans))
            if d:
                seg["draft"], seg["draft_ratio"] = d["he"], d["ratio"]
        segs.append(seg)
    if write:
        p = tm_path(rel)
        p.parent.mkdir(parents=True, exist_ok=True)
        new = json.dumps({"page": rel, "segments": segs}, ensure_ascii=False, indent=1) + "\n"
        if not p.exists() or p.read_text(encoding="utf-8") != new:
            p.write_text(new, encoding="utf-8")
    return segs, ext


def resolve(arg):
    allp = pages()
    if arg in allp:
        return arg
    hits = [p for p in allp if arg in p]
    if len(hits) == 1:
        return hits[0]
    sys.exit(f"page '{arg}': " + ("no match" if not hits else "ambiguous: " + ", ".join(hits)))


# ----------------------------------------------------------------------------- build
def to_he(src, rel):
    src = re.sub(r"(<html\b[^>]*\blang=)([\"'])ar\2", r"\1\2he\2", src, count=1)
    src = src.replace("assets/manifest.js", "assets/manifest.he.js").replace("Tajawal", "Heebo")
    src = re.sub(r"""((?:src|href)\s*=\s*["'])((?:\.\./)*)(assets/)""", r"\1\2../\3", src)
    return src


def build_page(rel):
    segs, ext = refresh(rel)
    tm = {s["id"]: s["he"] for s in segs}
    pending = [s for s in segs if not s["he"]]
    if pending:
        return False, f"{len(pending)}/{len(segs)} segments pending"
    src = read_src(rel)
    parts, pos = [], 0
    for x in ext:
        parts.append(src[pos:x["s"]])
        parts.append(tm[x["id"]])
        pos = x["e"]
    parts.append(src[pos:])
    out = to_he("".join(parts), rel)
    dst = SITE / "he" / rel
    problems = verify_text(rel, out)
    if problems["errors"]:
        return False, "verify failed: " + "; ".join(problems["errors"][:5])
    dst.parent.mkdir(parents=True, exist_ok=True)
    if not dst.exists() or dst.read_bytes().decode("utf-8").replace("\r\n", "\n") != out:
        dst.write_bytes(out.encode("utf-8"))
    return True, ("; ".join(problems["warnings"][:3]) if problems["warnings"] else "ok")


H2 = re.compile(r"<h2\b[^>]*>(.*?)</h2>", re.S)
AR_SOL = re.compile(r"^\s*(حلول|حلّ?)(?![\u0621-\u0652])")
HE_SOL = re.compile(r"^\s*(?:פתרון|פתרונות)(?![\u05D0-\u05EA])")


GLOSSARY = json.loads((Path(__file__).with_name("glossary.json")).read_text(encoding="utf-8")) if Path(__file__).with_name("glossary.json").exists() else {}


def verify_text(rel, out):
    errors, warnings = [], []
    stripped = re.sub(r"<script\b[^>]*>.*?</script>", lambda m: "", COMMENT.sub("", out), flags=re.S)
    if AR.search(stripped):
        ctx = AR.search(stripped)
        errors.append("Arabic letters left in page near: " + stripped[max(0, ctx.start() - 40):ctx.start() + 40].replace("\n", " "))
    if AR.search(re.sub(r"//[^\n]*|/\*.*?\*/", "", "".join(re.findall(r"<script\b[^>]*>(.*?)</script>", COMMENT.sub("", out), flags=re.S)), flags=re.S)):
        errors.append("Arabic letters left in an inline <script>")
    if not re.search(r"<html\b[^>]*\blang=[\"']he[\"']", out):
        errors.append('missing <html lang="he">')
    for t in GLOSSARY.get("terms", []):
        for pat in t.get("forbid", []):
            if re.search(r"(?<![\u05D0-\u05EA])[\u05D0-\u05EA]?" + pat, re.sub(r"<[^>]+>", " ", stripped)):
                errors.append(f"forbidden term «{pat}» (use «{t['use']}»; see tools/he/glossary.json)")
    # solution-slide predicate parity (slides.js hides slides by title pattern)
    src = read_src(rel)
    a = [bool(AR_SOL.search(re.sub(r"<[^>]+>", "", m))) for m in H2.findall(src)]
    h = [bool(HE_SOL.search(re.sub(r"<[^>]+>", "", m))) for m in H2.findall(out)]
    if a != h:
        bad = [i + 1 for i, (x, y) in enumerate(zip(a, h)) if x != y]
        errors.append(f"solution-slide titles must start with «פתרון»/«פתרונות» exactly when the Arabic title starts with «حل»/«حلول» (h2 #{bad[:6]}; teaching slides «الحل…» -> «הפתרון…»)")
    # relative links must resolve (missing Hebrew sibling pages are only a warning while the translation is in progress)
    dst_dir = (SITE / "he" / rel).parent
    no_js = re.sub(r"<script\b[^>]*>.*?</script>", "", COMMENT.sub("", out), flags=re.S)   # hrefs built inside scripts are not links
    for m in re.finditer(r"""(?:href|src)\s*=\s*["']([^"'#?:]+)""", no_js):
        t = m.group(1)
        if t.startswith(("http", "mailto", "javascript", "data", "//")) or not t.strip():
            continue
        if "docs/" in t:   # repo docs outside site/ (not published; same link exists in the Arabic page)
            warnings.append(f"link outside site: {t}")
            continue
        tgt = (dst_dir / t).resolve()
        if tgt.exists():
            continue
        try:
            r = tgt.relative_to((SITE / "he").resolve()).as_posix()
        except ValueError:
            errors.append(f"broken link {t}")
            continue
        if (SITE / r).exists():
            warnings.append(f"link to not-yet-translated page {r}")
        else:
            errors.append(f"broken link {t}")
    return {"errors": errors, "warnings": sorted(set(warnings))}


def cmd_verify(args):
    bad = 0
    for rel in (pages() if args.all or not args.page else [resolve(p) for p in args.page]):
        dst = SITE / "he" / rel
        if not dst.exists():
            if getattr(args, "strict", False):
                bad += 1
                print("FAIL", rel, "no Hebrew page (site/he) - not translated/built")
            continue
        r = verify_text(rel, dst.read_bytes().decode("utf-8"))
        if r["errors"]:
            bad += 1
            print("FAIL", rel, "; ".join(r["errors"]))
    print("verify:", "all good" if not bad else f"{bad} page(s) failing")
    return 1 if bad else 0


# ----------------------------------------------------------------------------- commands
def cmd_build(args):
    ok = fail = skip = 0
    for rel in (pages() if args.all or not args.page else [resolve(p) for p in args.page]):
        good, msg = build_page(rel)
        if good:
            ok += 1
            if msg != "ok":
                print("built", rel, "(" + msg + ")")
        elif "pending" in msg:
            skip += 1
        else:
            fail += 1
            print("FAIL", rel, msg)
    r = subprocess.run([sys.executable, str(ROOT / "tools" / "build_index.py")], check=False, stdout=subprocess.DEVNULL)
    if r.returncode:
        print("FAIL tools/build_index.py exited with", r.returncode)
        fail += 1
    print(f"build: {ok} built/up-to-date, {skip} skipped (pending translations), {fail} failed")
    if skip and getattr(args, "strict", False):
        print("STRICT: pages with pending translations are not allowed (stale Hebrew would stay published)")
        return 1
    return 1 if fail else 0


def parse_blocks(text):
    """'### <id> [kind]' header (optionally with a '!' to override the number/Latin-word checks), then the Hebrew text."""
    blocks = {}
    for m in re.finditer(r"^###[ \t]+([0-9a-f]{10})([^\n]*)\n(.*?)(?=^###[ \t]+[0-9a-f]{10}|\Z)", text, re.S | re.M):
        blocks[m.group(1)] = (m.group(3).strip("\n").strip(), "!" in m.group(2))
    return blocks


def cmd_merge(args):
    rel = resolve(args.page)
    segs, ext = refresh(rel)
    byid = {s["id"]: s for s in segs}
    ext_by = {x["id"]: x for x in ext}
    text = sys.stdin.read() if args.file == "-" else Path(args.file).read_text(encoding="utf-8")
    blocks = parse_blocks(text)
    if not blocks:
        sys.exit("no '### <id>' blocks found")
    good = bad = 0
    for i, (he, force) in blocks.items():
        if i not in byid:
            print(f"  ! {i}: unknown id for this page (extract changed?)")
            bad += 1
            continue
        he = he.replace("،", ",").replace("؛", ";").replace("؟", "?")   # Arabic punctuation -> ASCII
        ar_ = byid[i]["ar"]
        he = ar_[:len(ar_) - len(ar_.lstrip())] + he.strip() + ar_[len(ar_.rstrip()):]   # keep the Arabic segment's edge whitespace (JS strings like " دقيقة")
        if byid[i]["kind"] == "html":
            he, perr = unmask(he, mask(byid[i]["ar"])[1])
            if perr:
                bad += 1
                print(f"  ! {i}: {perr}\n      Arabic: {mask(byid[i]['ar'])[0][:140]}")
                continue
        errs = validate(ext_by[i], he, force)
        if errs:
            bad += 1
            print(f"  ! {i}: " + " | ".join(errs) + f"\n      Arabic: {byid[i]['ar'][:140]}")
            continue
        byid[i]["he"] = he
        for k in ("borrowed", "draft", "draft_ratio"):
            byid[i].pop(k, None)
        good += 1
    p = tm_path(rel)
    p.write_text(json.dumps({"page": rel, "segments": segs}, ensure_ascii=False, indent=1) + "\n", encoding="utf-8")
    left = sum(1 for s in segs if not s["he"])
    print(f"merged {good}, rejected {bad}; page {rel}: {len(segs) - left}/{len(segs)} translated, {left} pending")
    return 1 if bad else 0


def cmd_todo(args):
    rel = resolve(args.page)
    segs, _ = refresh(rel)
    pend = [s for s in segs if not s["he"]]
    used = 0
    shown_n = 0
    for s in pend:
        if used and used + len(s["ar"]) > args.chars:
            break
        shown = mask(s["ar"])[0] if s["kind"] == "html" else s["ar"]
        print(f"### {s['id']}  [{s['kind']}]\n{shown}\n")
        if s.get("draft"):
            d = s["draft"].replace("\n", "\n# ")
            print(f"# DRAFT from an earlier, similar Arabic text (similarity {s.get('draft_ratio')}) - review, adapt, merge:\n# {d}\n")
        used += len(shown) + 30
        shown_n += 1
    print(f"# {rel}: {len(segs)} segments, {len(pend)} pending; showing {shown_n}, {len(pend) - shown_n} remaining (run todo again after merging)", file=sys.stderr)
    return 0


def cmd_status(args):
    rows, tot_seg, done_seg, done_pages = [], 0, 0, 0
    all_p = sorted(pages(), key=order_key)
    for rel in all_p:
        segs, _ = refresh(rel)
        n, d = len(segs), sum(1 for s in segs if s["he"])
        built = (SITE / "he" / rel).exists()
        done = d == n and built
        tot_seg += n
        done_seg += d
        done_pages += done
        rows.append((rel, n, d, built, done))
    groups = [("Site shell", lambda r: r in ("index.html", "teacher.html")),
              ("Lessons — basics (C#, paper 899371)", lambda r: r.startswith("lessons/basics/")),
              ("Lessons — data structures / OOP (paper 899271)", lambda r: r.startswith("lessons/ds/")),
              ("Homework sheets", lambda r: r.startswith("homework/")),
              ("Mock exams", lambda r: r.startswith("mock/"))]
    L = ["# Hebrew translation — progress", "",
         "Generated by `python tools/he/hei18n.py status` (do not edit by hand; re-run it). `[x]` = every segment translated, page built and verified.",
         "Resume in any session / on any computer: `git pull`, then `python tools/he/hei18n.py status --next 8` and see `i18n/he/README.md`.", "",
         f"**Pages {done_pages}/{len(rows)} · segments {done_seg}/{tot_seg}**", ""]
    for title, f in groups:
        part = [r for r in rows if f(r[0])]
        if not part:
            continue
        L += [f"## {title} ({sum(1 for r in part if r[4])}/{len(part)})", ""]
        for rel, n, d, built, done in part:
            tail = "done" if done else (f"{d}/{n} segments" + ("" if built else ", not built"))
            L.append(f"- [{'x' if done else ' '}] `{rel}` — {tail}")
        L.append("")
    PROGRESS.parent.mkdir(parents=True, exist_ok=True)
    PROGRESS.write_text("\n".join(L), encoding="utf-8")
    print(f"pages {done_pages}/{len(rows)} done; segments {done_seg}/{tot_seg}; wrote {PROGRESS.relative_to(ROOT)}")
    nb = sum(1 for rel in all_p for x in load_tm(rel).values() if x.get("borrowed"))
    if nb:
        print(f"  {nb} borrowed translation(s) (reused from another page) await review: `hei18n.py borrowed` / `accept <page>`")
    if _CONFLICTS:
        print(f"  {len(_CONFLICTS)} Arabic text(s) have different Hebrew on different pages (first page by path is used for new pages)")
    if args.next:
        todo = [r for r in rows if not r[4]][:args.next]
        for rel, n, d, built, done in todo:
            print(f"  next: {rel}  ({n - d} pending of {n})")
    return 0


def cmd_borrowed(args):
    n = 0
    for rel in (pages() if not args.page else [resolve(args.page)]):
        for x in load_tm(rel).values():
            if x.get("borrowed"):
                n += 1
                print(f"{rel} {x['id']}\n   ar: {plain(x['ar'])[:90]}\n   he: {plain(x['he'])[:90]}")
    print(f"{n} borrowed segment(s)")
    return 0


def cmd_accept(args):
    """Mark the borrowed (shared) translations of a page as reviewed."""
    rel = resolve(args.page)
    segs, _ = refresh(rel)
    k = 0
    for x in segs:
        if x.pop("borrowed", None):
            k += 1
    tm_path(rel).write_text(json.dumps({"page": rel, "segments": segs}, ensure_ascii=False, indent=1) + "\n", encoding="utf-8")
    print(f"{rel}: {k} borrowed translation(s) accepted")
    return 0


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    sub = ap.add_subparsers(dest="cmd", required=True)
    s = sub.add_parser("status"); s.add_argument("--next", type=int, default=0); s.set_defaults(f=cmd_status)
    s = sub.add_parser("todo"); s.add_argument("page"); s.add_argument("--chars", type=int, default=14000); s.set_defaults(f=cmd_todo)
    s = sub.add_parser("merge"); s.add_argument("page"); s.add_argument("file"); s.set_defaults(f=cmd_merge)
    s = sub.add_parser("borrowed"); s.add_argument("page", nargs="?"); s.set_defaults(f=cmd_borrowed)
    s = sub.add_parser("accept"); s.add_argument("page"); s.set_defaults(f=cmd_accept)
    s = sub.add_parser("build"); s.add_argument("page", nargs="*"); s.add_argument("--all", action="store_true"); s.add_argument("--strict", action="store_true", help="fail when any page is skipped (pending)"); s.set_defaults(f=cmd_build)
    s = sub.add_parser("verify"); s.add_argument("page", nargs="*"); s.add_argument("--all", action="store_true"); s.add_argument("--strict", action="store_true", help="fail when a Hebrew page is missing"); s.set_defaults(f=cmd_verify)
    a = ap.parse_args()
    sys.stdout.reconfigure(encoding="utf-8")
    sys.exit(a.f(a))


if __name__ == "__main__":
    main()
