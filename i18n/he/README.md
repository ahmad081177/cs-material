# Hebrew version of the site — how it works and how to translate

The Arabic pages in `site/` are the **source of truth**. The Hebrew twin of every page lives at the same path under `site/he/`
and is **generated**: Arabic page + translation memory (TM). Never edit `site/he/*.html` by hand.

```
site/lessons/basics/b01-intro.html        Arabic (source, default language)
i18n/he/tm/lessons/basics/b01-intro.html.json   translation memory: [{id, kind, q, ar, he}]   <- translators fill "he"
site/he/lessons/basics/b01-intro.html     generated Hebrew page (committed, because GitHub Pages serves site/ as is)
i18n/he/PROGRESS.md                       generated checklist of all pages (tick = fully translated, built, verified)
```

The TM key is a hash of the Arabic text. Edit the Arabic later → only the changed segments become pending again; everything else keeps its Hebrew.
Segments = the inner HTML of text blocks, plus attribute texts (`title`, `data-caps`, meta summary…), Arabic code comments and JS strings.
**Code, markup, numbers, trace tables and diagrams are never part of a segment and cannot be damaged.**

## Commands (run from the repo root, Python 3)

| | |
|---|---|
| `python tools/he/hei18n.py status --next 8` | refresh all TMs, rewrite `PROGRESS.md`, list the next pending pages |
| `python tools/he/hei18n.py todo <page> [--chars 14000]` | print pending segments of a page: `### <id> [kind]` + Arabic text |
| `python tools/he/hei18n.py merge <page> <file>` | validate + store translations (a file of `### <id>` blocks, see below) |
| `python tools/he/hei18n.py build <page>` | when nothing is pending: write `site/he/<page>`, verify, refresh manifest/langmap |
| `python tools/he/hei18n.py verify --all` | re-verify every built Hebrew page |
| `python tools/he/hei18n.py build --all --strict` / `verify --all --strict` | CI mode: fail on any pending page or missing Hebrew page (a stale page can no longer deploy silently) |
| `python tools/he/hei18n.py borrowed` / `accept <page>` | list / approve translations reused from another page (flagged `borrowed` in the TM; same Arabic text can need a different Hebrew in another context) |
| `python -m unittest discover -s tests/he` | unit tests of the extractor / TM / strict build |
| `node tools/check_lessons.mjs site/he/lessons/…html` or `--all-he` | headless overflow / console check (Hebrew text length differs from Arabic!) |

`<page>` is the path relative to `site/` (`lessons/basics/b01-intro.html`); a unique substring (`b01-intro`) also works.

**Edited Arabic text:** the segment becomes pending (new hash) but the nearest old translation (similarity ≥ 0.75) is kept as a `draft` and printed by `todo` as a `# DRAFT` comment — review, adapt, `merge`. Nothing is published until it is merged.

## Translation file format (what you write, what `merge` reads)

```
### 8b2199a30c
מבוא: אלגוריתמים והתוכנית הראשונה

### 70deaf6b2b
אלגוריתמים והתוכנית הראשונה בשפת [[1]]
```
* One block per segment, copying the **id** from `todo`. The text may span several lines. Use `### <id> !` only to override the
  number/Latin-word checks when the Hebrew legitimately differs (say why in your report).
* `[[1]]`, `[[2]]`… stand for inline code/English spans that need no translation (`<code>x</code>`, `<span class="en">Stack</span>`,
  `<b>25</b>`). Keep **each placeholder exactly once**; you may move them where Hebrew word order needs them.
* All other tags that appear in the Arabic text (`<b>`, `<span class="term">…`, `<br>`, `<span class="note">`) must appear in the Hebrew
  **in the same order with the same names and `class` values**. Translate only the human text between/inside them.
* `[attr]` segments are attribute values (HTML-escaped already): no raw `"` — use `״` (Hebrew gershayim) or `&quot;`.
  `[js]` segments are JavaScript string literals: no unescaped quote of the same kind, no line breaks.
  `[pre]` segments are Arabic comments / captions inside code blocks (the code itself is not shown).
* Merge errors tell you exactly what is wrong (Arabic letters left, tag mismatch, number differs…). Fix and merge again; accepted blocks are kept.

## Workflow for one page

1. `python tools/he/hei18n.py todo <page> --chars 14000 > .scratch/he/<name>.todo.txt` (repeat after each merge until nothing is pending)
2. Read the glossary + style rules below. Translate each segment; write `.scratch/he/<name>.in.txt` in the block format above.
3. `python tools/he/hei18n.py merge <page> .scratch/he/<name>.in.txt` → fix rejected blocks → repeat steps 1–3 until `0 pending`.
4. `python tools/he/hei18n.py build <page>` (must say `1 built/up-to-date`), then
   `node tools/check_lessons.mjs site/he/<page>` for lessons (no overflowing slides, no console errors). If a slide overflows,
   shorten the Hebrew wording of that slide (do not touch the layout).
5. Do **not** edit `PROGRESS.md`, `site/assets/*`, other pages' TMs or the Arabic source. Report: page, segments, any `!` overrides,
   terms you were unsure of.

`.scratch/` is git-ignored; the TM json files are the deliverable (they are committed).

## Style rules

* Modern, simple **Israeli Hebrew** in the voice of a classroom / Bagrut paper, addressing students in the plural imperative
  (`שימו לב`, `עקבו`, `כתבו`, `חשבו`). Short sentences. Same tone and meaning as the Arabic; do not add or drop content; do not explain more.
* No nikud. Western digits `0-9`. Hebrew punctuation; acronyms with gershayim (`ש״ח`, `מס״ד`); keep «…» quotation marks as in the Arabic.
* Code, identifiers, operators, output and English terms stay exactly as they are (they are in `[[n]]` placeholders or inside tags).
* First appearance of a term in a lesson: Hebrew + English as in the Arabic (`<span class="term">מחסנית<span class="en">Stack</span></span>`).
  The Arabic page already wraps the English; just translate the word before it.
* Arabic first names are **transliterated** (أحمد→אחמד, ليلى→לילה, سلمى→סלמה, يوسف→יוסף, مريم→מרים, خالد→ח׳אלד, ...); keep the same
  Hebrew spelling for the same person everywhere. Currency شيكل→שקל / ש״ח; علامة (grade) → ציון.
* **Slide titles that decide behaviour** (slides.js hides them by title):
  * solution slides: Arabic title starts with bare «حل» / «حلول» → Hebrew title must start with bare **«פתרון» / «פתרונות»**;
  * teaching slides that start with «الحل…» (e.g. «الحل التراجعي») → **«הפתרון…»** (with the article) so they are *not* hidden;
  * a `<summary>` that only says «الحل» → «פתרון»;
  * advanced slides carry `<span class="tag">متقدّم</span>` → `<span class="tag">מתקדם</span>`.
* Difficulty badges (`class="lvl l1..l4"`): سهل→קל, متوسط→בינוני, صعب→קשה, صعب جدًا / تحدٍّ→קשה מאוד / אתגר.
* Typical exam phrasing: «ما هو الناتج؟» → «מה יודפס / מה הפלט?»; «تتبّعوا» → «עקבו אחר ההרצה»; «اكتبوا عملية…» → «כתבו פעולה…»;
  «ما هدف العملية؟» → «מהי מטרת הפעולה?»; «جدول تتبّع» → «טבלת מעקב»; «نموذج 899371» → «שאלון 899371».

## Glossary — Arabic → Hebrew (Bagrut terms; use these, not alternatives)

| Arabic | Hebrew | English |
|---|---|---|
| مصفوفة | מערך | array |
| فئة | מחלקה | class |
| عملية (دالة/طريقة) | פעולה | function / method |
| عملية خارجية (static) | פעולה חיצונית (static) | static method |
| كائن / كائنات | עצם / עצמים | object |
| صفات / صفة | תכונות / תכונה | property / attribute |
| عملية بنائية | פעולה בונה | constructor |
| عملية بنائية ناسخة | פעולה בונה מעתיקה | copy constructor |
| عملية قراءة (Get) / كتابة (Set) | פעולת Get / פעולת Set | getter / setter |
| نمط | טיפוס | type |
| مباني معطيات / مبنى المعطيات | מבני נתונים / מבנה נתונים | data structure |
| دور | תור | Queue |
| راصة | מחסנית | Stack |
| راصة الاستدعاءات | מחסנית הקריאות | call stack |
| شجرة بينارية | עץ בינרי (as in the papers; never «בינארי» for trees) | binary tree |
| حلقة (Node) | חוליה | Node |
| سلسلة حلقات | שרשרת חוליות | chain of nodes |
| قائمة مترابطة | רשימה מקושרת | linked list |
| حد (عنصر) | איבר | element |
| ليست فارغة | לא ריקה | not empty |
| عملية تراجعية / حل تراجعي | פעולה רקורסיבית / פתרון רקורסיבי | recursive |
| استدعاء ذاتي | רקורסיה | recursion |
| شرط التوقّف | תנאי עצירה | base case |
| حلقة تكرار | לולאה | loop |
| مسح | סריקה | scan / traversal |
| ادعاء الدخول / الخروج | טענת כניסה / טענת יציאה | pre/postcondition |
| عامل | אופרטור | operator |
| تعبير منطقي / بولياني | ביטוי לוגי / בוליאני | boolean expression |
| مؤشر (Index) | אינדקס | array index |
| توجيهة | הפניה | reference |
| ظهور | מופע | instance |
| هدف العملية | מטרת הפעולה | purpose of the function |
| تعقيدات زمن التشغيل | סיבוכיות זמן ריצה | complexity |
| رتبة النمو O(n) | סדר גודל O(n) | big-O order |
| عقدة (في شجرة) | צומת | tree node |
| جذر / ورقة / فرع / مستوى / مسار | שורש / עלה / הסתעפות / רמה / מסלול | root / leaf / branch / level / path |
| شجرة فرعية | תת־עץ | subtree |
| ابن أيمن / ابن أيسر | בן ימני / בן שמאלי | right / left child |
| المسح الأولي / الداخلي / النهائي | סריקה תחילית / תוכית / סופית | pre / in / post-order |
| المسح العرضي / للعمق | חיפוש לרוחב / חיפוש לעומק | BFS / DFS |
| متغيّر | משתנה | variable |
| عدد صحيح | מספר שלם | int |
| عدد عشري | מספר ממשי | double |
| رمز | תו | char |
| نص | מחרוזת | string |
| قيمة بوليانية | ערך בוליאני | bool |
| شرط | תנאי | condition |
| إسناد (تعيين) | השמה | assignment |
| برنامج / خوارزمية | תוכנית / אלגוריתם | program / algorithm |
| ترجمة / تشغيل | הידור / הרצה | compile / run |
| بارامتر | פרמטר | parameter |
| قيمة مُرجَعة | ערך מוחזר | return value |
| دورة (loop round) | איטרציה (not «סבב») | iteration |
| وسيط (argument) | פרמטר (not «ארגומנט») | parameter |
| استدعاء | קריאה | call |
| جدول تتبّع | טבלת מעקב | trace table |
| عدّاد / مُجمِّع | מונה / צובר | counter / accumulator |
| تغليف | הכמסה | encapsulation |
| خاص / عام | פרטי / ציבורי | private / public |
| تصنيف / بحث | מיון / חיפוש | sort / search |
| استثناء (خطأ في زمن التشغيل) | חריגה (שגיאת זמן ריצה) | exception |
| نموذج (שאלון) | שאלון | exam paper |
| مسألة / تمرين / واجب | בעיה / תרגיל / שיעורי בית | problem / exercise / homework |
| مثال / ملاحظة / تذكير | דוגמה / הערה / תזכורת | example / note / reminder |
| الحل | פתרון | solution |
| تلخيص / أسئلة امتحانات | סיכום / שאלות בחינה | summary / exam questions |
| درس / وحدة | שיעור / יחידה | lesson / unit |
| قمّة الراصة | ראש המחסנית (never «פסגת»; «פסגה» only for a local maximum / peak in an array) | stack top |
| رأس / نهاية الدور | ראש התור / סוף התור | queue head / tail |
| خطأ ترجمة | שגיאת הידור (not «קומפילציה») | compile error |
| الفئة الأساس / الوارثة | מחלקת אב / מחלקה יורשת (not «מחלקת בסיס») | base / derived class |
| كومة (أوراق، كرات) | ערמה (not «ערימה») | pile |
| امتحان البجروت | בחינת הבגרות (not «מבחן») | the Bagrut exam |
| عملية (لا «دالة») | פעולה (not «פונקציה», except a mathematical function of n) | method |

More terms settled in the pilot (B01): إثراء→העשרה · خطأ→שגיאה (syntax error שגיאת תחביר, runtime שגיאת זמן ריצה, logic שגיאה לוגית; «أين الخطأ؟»→«איפה הטעות?» is fine for bug-hunt slides) · مترجم→מהדר · شيفرة مصدرية→קוד מקור ·
تعليمة→הוראה · علامة اقتباس→מרכאות · الفاصلة المنقوطة→נקודה־פסיק · تعليق (in code)→הערה · دورة (loop round)→איטרציה · نمط (pattern, not type)→תבנית ·
لغة برمجة→שפת תכנות · option labels أ ب ج د→א ב ג ד · إكمال→השלמה · تتبّع (tag)→מעקב · كتابة→כתיבה.
Wording not in the papers but kept (settled 2026-12-29): عدّاد→מונה · مُجمِّع→צובר · n!→עצרת · دورة→איטרציה (feminine: «האיטרציה הראשונה», «שלוש איטרציות»; «סבב» is forbidden) · وسيط (call argument)→פרמטר (never «ארגומנט»; formal vs actual: «פרמטר פורמלי» / «ערך הפרמטר») · عملية بنائية→פעולה בונה («בנאי» is an accepted synonym) · مثبّت/علم→דגל · عنصر حارس→זקיף · محدّد الوصول→מגדיר גישה · تعدّد أشكال→פולימורפיזם · تحميل زائد→העמסה · إعادة تعريف→דריסה. Official terms are mined in `tools/he/glossary.json`; `verify` enforces the forbid-lists.
A solution-slide title may be «פתרון …» or «פתרונות …» (e.g. «פתרון שיעורי הבית»).

If a term is missing, choose the Israeli Bagrut / CS-teacher wording, keep it consistent within the page, and list it in your report.

## STATUS / how to continue on another machine (written 2026-12-28)

Work was paused deliberately. Everything is in git: `git pull` and continue.

Setup on a new machine: Python 3 and Node; `cd tools && npm install` (only needed for `check_lessons.mjs`; Chromium for Playwright must exist,
the script finds it under `%LOCALAPPDATA%\ms-playwright`; otherwise `npx playwright-core install chromium`). Local preview:
`python -m http.server 8000 --directory site` (language button works on http://, `?lang=he` forces Hebrew).

Done: language switch + infrastructure, `index.html`, B01 and the lessons listed as `[x]` in `PROGRESS.md`. Partially translated pages keep their
finished segments in `tm/` (nothing is lost; `status` shows `d/n segments`). Pages not 100% translated are simply not built into `site/he/`,
and the language button then points to the Hebrew home instead.

To continue:
1. `python tools/he/hei18n.py status --next 12` — see the next pending pages (`PROGRESS.md` is rewritten).
2. Translate them. Either yourself/one Claude session following "Workflow for one page" above, or in parallel: give each Claude agent
   the prompt in `AGENT_BRIEF.md` + 3–6 pages (≈90K Arabic chars per agent worked well; 6 agents in parallel was fine).
   Suggested order: finish `lessons/basics` -> `lessons/ds` -> `homework/` (small, repetitive; shared strings are pre-filled from the TM) -> `mock/` -> `teacher.html`.
3. `python tools/he/hei18n.py build --all && python tools/he/hei18n.py verify --all`, then
   `node tools/check_lessons.mjs --all-he` (slides overflowing identically in the Arabic page are pre-existing; ignore them).
4. `python tools/he/hei18n.py status`, commit (`i18n/he/tm`, `i18n/he/PROGRESS.md`, `site/he`, `site/assets/manifest.he.js`, `site/assets/langmap.js`), push.

If you edit an Arabic page later: run `status`; changed text shows up as pending segments for that page only; re-translate those and `build`.
Known cosmetic: slides that already overflow in Arabic (see check output) overflow the same way in Hebrew.
