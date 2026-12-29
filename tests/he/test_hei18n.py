"""Unit tests for tools/he/hei18n.py (extractor, TM, validation, strict build). Run: python -m unittest discover -s tests/he -v
They work on a throw-away site/ + TM in a temp dir and never touch the real pages."""
import json, sys, tempfile, unittest
from pathlib import Path
from unittest import mock

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / "tools" / "he"))
import hei18n as h  # noqa: E402

PAGE = """<!DOCTYPE html>
<html lang="ar" dir="rtl"><head><meta charset="utf-8"><title>مقدمة</title></head>
<body>
<h1>الدرس الأول</h1>
<p>اكتبوا برنامجًا يطبع <code>Console.WriteLine("hi")</code> على الشاشة.</p>
<pre class="code">int x = 5; // العدد الأول
</pre>
</body></html>
"""


class Base(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory()
        root = Path(self.tmp.name)
        self.site, self.tm = root / "site", root / "tm"
        (self.site / "lessons").mkdir(parents=True)
        self.patches = [mock.patch.object(h, "SITE", self.site), mock.patch.object(h, "TM_DIR", self.tm),
                        mock.patch.object(h, "_GLOBAL", None)]
        for p in self.patches:
            p.start()
        h._CONFLICTS.clear()

    def tearDown(self):
        for p in self.patches:
            p.stop()
        self.tmp.cleanup()

    def write(self, rel, text, crlf=False):
        f = self.site / rel
        f.parent.mkdir(parents=True, exist_ok=True)
        f.write_bytes((text.replace("\n", "\r\n") if crlf else text).encode("utf-8"))

    def tmfile(self, rel, segs):
        f = h.tm_path(rel)
        f.parent.mkdir(parents=True, exist_ok=True)
        f.write_text(json.dumps({"page": rel, "segments": segs}, ensure_ascii=False), encoding="utf-8")


class Extraction(Base):
    def test_id_is_stable(self):          # changing the hash input would orphan every translation
        self.assertEqual(h.seg_id("html", "", "مرحبا"), h.seg_id("html", "", "مرحبا"))
        self.assertEqual(len(h.seg_id("html", "", "x")), 10)
        self.assertEqual(h.seg_id("html", "", "مرحبا"), "2189b59a63")

    def test_code_is_not_a_segment_and_roundtrip_is_identity(self):
        ext = h.extract(PAGE)
        self.assertTrue(ext)
        for x in ext:
            self.assertNotIn("int x", x["text"].split("//")[0] if x["kind"] == "pre" else "")
        out, pos = [], 0
        for x in ext:                       # splice every segment with itself -> byte-identical page
            out += [PAGE[pos:x["s"]], x["text"]]
            pos = x["e"]
        out.append(PAGE[pos:])
        self.assertEqual("".join(out), PAGE)

    def test_inline_code_becomes_placeholder(self):
        seg = [x for x in h.extract(PAGE) if "برنامجًا" in x["text"]][0]
        masked, raws = h.mask(seg["text"])
        self.assertIn("[[1]]", masked)
        self.assertEqual(len(raws), 1)
        self.assertIn("Console.WriteLine", raws[0])
        back, err = h.unmask(masked, raws)
        self.assertIsNone(err)
        self.assertEqual(back, seg["text"])

    def test_crlf_and_lf_give_same_ids(self):
        self.write("lessons/a.html", PAGE)
        self.write("lessons/b.html", PAGE, crlf=True)
        self.assertNotIn("\r", h.read_src("lessons/b.html"))
        self.assertEqual([x["id"] for x in h.extract(h.read_src("lessons/a.html"))],
                         [x["id"] for x in h.extract(h.read_src("lessons/b.html"))])


class Validation(Base):
    def test_validate(self):
        seg = [x for x in h.extract(PAGE) if x["kind"] == "html" and "الدرس" in x["text"]][0]
        self.assertEqual(h.validate(seg, "השיעור הראשון"), [])
        self.assertTrue(h.validate(seg, "الدرس الأول"))           # Arabic left over
        seg2 = [x for x in h.extract("<p>اقرأوا <b>الفقرة</b> الآن.</p>") if x["kind"] == "html"][0]
        self.assertTrue(h.validate(seg2, "קראו את הפסקה עכשיו."))   # <b> dropped

    def test_unmask_rejects_missing_placeholder(self):
        _, err = h.unmask("טקסט בלי מציין", ["<code>x</code>"])
        self.assertTrue(err)

    def test_glossary_forbidden_term_fails_verify(self):
        page = '<html lang="he" dir="rtl"><body><p>נושא: הורשה בשפת C#</p></body></html>'
        self.write("lessons/g.html", "<html lang=\"ar\"><body><p>توريث</p></body></html>")
        with mock.patch.object(h, "GLOSSARY", {"terms": [{"use": "ירושה", "forbid": ["הורשה"]}]}):
            self.assertTrue(any("forbidden term" in e for e in h.verify_text("lessons/g.html", page)["errors"]))
            ok = page.replace("הורשה", "ירושה")
            self.assertFalse(any("forbidden term" in e for e in h.verify_text("lessons/g.html", ok)["errors"]))


class TranslationMemory(Base):
    def test_borrowed_translation_is_flagged_and_deterministic(self):
        self.write("lessons/a.html", PAGE)
        self.write("lessons/b.html", PAGE)
        h1 = [x for x in h.extract(PAGE) if "الدرس" in x["text"]][0]
        for rel, he in (("lessons/z.html", "זזז"), ("lessons/a2.html", "אאא")):   # two other pages, different Hebrew for one id
            self.tmfile(rel, [{"id": h1["id"], "kind": h1["kind"], "q": h1["q"], "ar": h1["text"], "he": he}])
        segs, _ = h.refresh("lessons/b.html")
        s = [x for x in segs if x["id"] == h1["id"]][0]
        self.assertEqual(s["he"], "אאא")                  # sorted path order: a2 before z
        self.assertTrue(s.get("borrowed"))
        self.assertEqual(len(h._CONFLICTS), 1)

    def test_page_local_translation_wins_and_is_not_flagged(self):
        self.write("lessons/a.html", PAGE)
        h1 = [x for x in h.extract(PAGE) if "الدرس" in x["text"]][0]
        self.tmfile("lessons/a.html", [{"id": h1["id"], "kind": h1["kind"], "q": h1["q"], "ar": h1["text"], "he": "מקומי"}])
        s = [x for x in h.refresh("lessons/a.html")[0] if x["id"] == h1["id"]][0]
        self.assertEqual(s["he"], "מקומי")
        self.assertNotIn("borrowed", s)

    def test_small_arabic_edit_gives_fuzzy_draft_but_stays_pending(self):
        self.write("lessons/a.html", PAGE)
        old = [x for x in h.extract(PAGE) if "برنامجًا" in x["text"]][0]
        self.tmfile("lessons/a.html", [{"id": old["id"], "kind": old["kind"], "q": old["q"], "ar": old["text"], "he": "כתבו תוכנית [[1]] על המסך."}])
        self.write("lessons/a.html", PAGE.replace("برنامجًا", "برنامجًا صغيرًا"))      # small edit -> new id
        segs, _ = h.refresh("lessons/a.html")
        s = [x for x in segs if "صغيرًا" in x["ar"]][0]
        self.assertEqual(s["he"], "")                    # still pending: nothing publishes without review
        self.assertIn("תוכנית", s["draft"])
        self.assertGreaterEqual(s["draft_ratio"], 0.75)

    def test_merge_clears_draft_and_borrowed(self):
        self.write("lessons/a.html", PAGE)
        segs, _ = h.refresh("lessons/a.html")
        s = [x for x in segs if x["kind"] == "html" and "الدرس" in x["ar"]][0]
        s["draft"], s["draft_ratio"], s["borrowed"] = "x", 0.9, True
        h.tm_path("lessons/a.html").write_text(json.dumps({"page": "lessons/a.html", "segments": segs}, ensure_ascii=False), encoding="utf-8")
        f = Path(self.tmp.name) / "in.txt"
        f.write_text(f"### {s['id']}\nהשיעור הראשון\n", encoding="utf-8")
        ns = type("A", (), {"page": "lessons/a.html", "file": str(f)})()
        self.assertEqual(h.cmd_merge(ns), 0)
        t = [x for x in json.loads(h.tm_path("lessons/a.html").read_text(encoding="utf-8"))["segments"] if x["id"] == s["id"]][0]
        self.assertEqual(t["he"], "השיעור הראשון")
        for k in ("draft", "draft_ratio", "borrowed"):
            self.assertNotIn(k, t)


class StrictBuild(Base):
    def test_strict_fails_on_pending_page_and_default_does_not(self):
        self.write("lessons/a.html", PAGE)
        ns = lambda strict: type("A", (), {"all": True, "page": [], "strict": strict})()
        with mock.patch.object(h.subprocess, "run", return_value=mock.Mock(returncode=0)):
            self.assertEqual(h.cmd_build(ns(False)), 0)
            self.assertEqual(h.cmd_build(ns(True)), 1)

    def test_build_index_failure_is_fatal(self):
        ns = type("A", (), {"all": True, "page": [], "strict": False})()
        with mock.patch.object(h.subprocess, "run", return_value=mock.Mock(returncode=2)):
            self.assertEqual(h.cmd_build(ns), 1)

    def test_strict_verify_flags_missing_hebrew_page(self):
        self.write("lessons/a.html", PAGE)
        ns = lambda strict: type("A", (), {"all": True, "page": [], "strict": strict})()
        self.assertEqual(h.cmd_verify(ns(False)), 0)
        self.assertEqual(h.cmd_verify(ns(True)), 1)


if __name__ == "__main__":
    unittest.main()
