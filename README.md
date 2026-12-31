# cs-material
C# material for highschool students in israel.

# Web Site
https://ahmad081177.github.io/cs-material/

## Local development

From the repository root, start a static server with Python 3:

```powershell
python -m http.server 8000 --directory site
```

Open http://localhost:8000/. Refresh the browser after editing files; press
Ctrl+C in the terminal to stop the server. No build step is needed.

After adding or renaming a lesson, update the lesson list:

```powershell
python tools\build_index.py
```

## Hebrew version / language switch

The site is Arabic by default; every page has a Hebrew twin under `site/he/` (same file names) and a language button
(«עברית» / «العربية») — on the index pages, in the slide bottom bar and in the homework/mock toolbars. The choice is kept in
`localStorage` (key `cs-lang`) and returning Hebrew readers are redirected from Arabic URLs; `?lang=he|ar` forces it.

`site/he/` is **generated** (Arabic page + translation memory in `i18n/he/tm/`). Progress checklist: `i18n/he/PROGRESS.md`.
How to translate / resume in a new session: `i18n/he/README.md`. Short version:

```powershell
python tools/he/hei18n.py status --next 8     # what is left (also rewrites PROGRESS.md)
python tools/he/hei18n.py build --all         # regenerate every Hebrew page that is fully translated
```

## Teaching modes (buttons in the bottom bar of every lesson)

- **Solutions are hidden** behind a green «إظهار الحل» button (click to show, click again to hide).
  Whole solution slides (titles starting «حل» / «حلّ» / «حلول») are hidden the same way automatically.
- **«أساسي» = core lesson only** (`?core`): skips slides tagged «متقدّم» in the title, or marked
  `<section class="slide enrich">`.
- **«المعلّم» = teacher mode** (`?teacher`): all solutions start open.
- Flags combine with print: `?core&print` = core handout for students, `?teacher&print` = answer key.

Lessons are grouped into units on the index page: each lesson declares
`<meta name="lesson:unit" content="…">`, and the unit list lives in
`UNITS` inside `tools/build_index.py`.

## Renumbering of 2026-12-27

Lessons were reordered and renumbered so the index reads in teaching order, and the files were renamed
to match their codes (`tools/rename-to-codes.ps1`). Old code → new code:
B24→B14 (Monte Carlo), B14→B15, B17→B16, B15→B17, B16→B18, B18/B18X→B19/B19X, B21–B23→B20–B22,
B19→B23 (switch), B20/B20X→B24/B24X; D03B→D05, D04X→D05X, D05…D16 → D06…D17. New: B26, D18–D24 (OOP track).
Older documents (the review report) use the old codes.

## Teaching modes, homework, mocks

- `site/teacher.html` — teacher guide (pacing, homework table, exam-question → lesson map).
- `site/homework/<code>-homework.html` — one sheet per lesson; `site/mock/` — six timed mock exams.
- [Bagrut-style practice bank](site/practice/index.html) — 60 original Arabic multipart questions in basics, data structures, and OOP, with search, filters, and printing. Every question has a worked solution (collapsed «إظهار الحل» block; all code and trace values were compiled and run — see `tests/practice/`).
- [Exam source catalog](docs/exam-analysis/README.md) — question-by-question research and source coverage for planning future exercises.
- [Initial Markdown practice](docs/exam-practice/README.md) — the earlier small set, organized by paper; separate from the web bank.
- Checks (run in a terminal): `tools\verify\run-checks.ps1` (all outputs on slides, sheets and mocks; 723 PASS on
  27 Dec 2026) and `tools\verify\run-must-fail.ps1` (every «خطأ برمجيّ» claim really fails to compile; 108 PASS).

## Tasks for later

- [x] Rename lesson files to match the new codes.
- [x] Update `curriculum.md` in the build-lesson skill to the new codes and order (the rename script fixed file
  names there, but the lesson table and unit descriptions still describe the old order).
- [x] Group related lessons by topic in the navigation: track → unit → lessons.
- [x] Stack/queue implementations split into
  [D09](site/lessons/ds/d09-stack-queue-arrays.html) (arrays, before Node) and
  [D13](site/lessons/ds/d13-stack-queue-nodes.html) (nodes, after linked lists).
- [ ] Improve introductions and prerequisite order:
  - [x] Introduce Node from scratch in [D10](site/lessons/ds/d10-node.html):
    data structures, chain of nodes, building `IntNode`, then `Node<T>`.
  - [x] Nested loops moved right after 1D arrays, before array algorithms, counting
    arrays, sorting and 2D arrays ([B16](site/lessons/basics/b16-nested-loops.html)).
  - [ ] Review the first introductions of `Stack<T>`, `Queue<T>`, and
    `BinNode<T>` in [D06](site/lessons/ds/d06-stack.html),
    [D07](site/lessons/ds/d07-queue.html), and
    [D14](site/lessons/ds/d14-binary-trees-1.html). Clarify the supplied
    classes/library and how to use them; D14 already introduces tree-node
    structure and operations.
  - [ ] Revisit the advanced loop examples in
    [B05](site/lessons/basics/b05-strings.html): they preview `if` and `for`
    before their dedicated lessons (B07 and B09). They are labelled as previews.
  - [x] Scan all lessons for references to later lessons; remaining ones are
    explicitly marked as previews («نظرة مسبقة» / «سنتعلّمه لاحقًا»).