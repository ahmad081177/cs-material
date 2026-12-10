# Batch brief — rules for agents that build several lessons in parallel

You are one of several agents, each building a **different set of lessons** at the same time in the same repo
(`d:\ws\personal\school\cs-material`). The teacher has pre-approved everything: **do not ask questions; decide, document, continue.**

## Read first (in this order)
1. `.claude/skills/build-lesson/SKILL.md` (workflow + non-negotiables + teacher decisions)
2. `references/curriculum.md` (your lessons' rows, the whole order, guard-rails) · `references/terminology-ar.md` · `references/pedagogy.md` · `references/components.md`
3. **`site/lessons/basics/b01-intro.html` — the exemplar.** Match its tone, depth, slide rhythm, component use, Arabic quality.
4. `docs/material.MD` (teacher scope) — and the syllabus chapter text in `.scratch/txt/CS_1-2-4_ver_2-63.pdf.txt` (Hebrew order may be scrambled; render pages with `tools/pdf_page.py` if unsure).

## Hard rules (parallel safety)
- **Write only your own lesson files:** `site/lessons/<track>/<id>-<slug>.html` (e.g. `b02-variables.html`, `d05-stack.html`; lowercase ASCII) and scratch files under `.scratch/<ID>/`.
- **Never edit** shared files: `site/assets/*`, `references/*`, `SKILL.md`, `tools/*`, other agents' lessons, `manifest.js`, `.gitignore`. Do **not** run `build_index.py`, **do not** commit/push, **do not** start servers, **do not** use the Playwright MCP browser (shared!).
  If you need an engine feature that doesn't exist, **work around it with existing components** and list the request in your report.
- Verification tools (safe in parallel): `pwsh -NoProfile -File tools/verify/run.ps1 <file.cs>` and `node tools/check_lessons.mjs --shots 2,8,14,20 <lesson.html>`.
- Lesson metadata `<meta name="lesson:order">` = the number of the ID (B07 → 7, D05 → 5); `lesson:id` = `B07`; track `basics` or `ds`; `lesson:unit` = the unit id from `curriculum.md` → Units (e.g. `basics-3`).

## Content bar (the teacher asked for: step-by-step, very detailed, lots of examples, all in Arabic)
- **22–32 slides per lesson**, ~45–60 min. Follow `pedagogy.md` §1–2: recap/hook → goals → concept blocks (idea → smallest example → trace → variation → more examples → mistake) → common mistakes → exam-style → quiz → recap → homework (easy → exam level, + ★ challenge).
- **≥3–5 worked examples per concept, increasing difficulty**; **≥3 exam-style questions with solutions** (side-by-side `.cols` layout so the solution fits); trace tables (`table.trace`, row-by-row) for every loop/array/recursion example; diagrams via the macros; at least one `.quiz`.
- **Ground exam-style questions in real papers:** look at 2–3 real Bagrut questions on your topic (`docs/899371`, `docs/899271`, `docs/899381`; questions = `T*`/`t*` files; render pages with `tools/pdf_page.py` and Read the PNG; `.scratch/txt/*` has text). Model *skill and style*; write **original** questions; cite only «على نمط: نموذج 899371، صيف 2026، سؤال 1». Never copy `Pitaron*` solutions or paste exam text.
- **Every code example must be compiled and run** (`run.ps1`); every printed output and trace value on a slide comes from a real run (instrument the code to print its trace, then copy). For DS lessons `using Unit4.CollectionsLib;` gives Stack/Queue/Node/BinNode (see `tools/verify/Unit4.cs`; API names exactly as in `docs/material.MD`).
- Code style like the exam: Allman braces, PascalCase methods. Mystery functions named `Foo/Goo/What/Mmm/Sod`. C# only.
- **Respect order & scope:** use only constructs taught in earlier lessons (see curriculum order) plus this lesson's. No `List<T>`, no `Array.*` helpers, no inheritance, no LINQ. `foreach`, `Substring`, linear search are allowed (from their lessons on). Mark advanced material with `<span class="tag">متقدّم</span>`.
- **Arabic:** official terms from `terminology-ar.md` §A; proposed terms §B (teacher edited some: char=رمز, string=نص, parameter=بارامتر, sorting=تصنيف). English in brackets at first use via `.term`/`.en`. **Bidi:** wrap every bare English/code/expression/number-expression inside Arabic sentences in `<code class="i">` or `<span class="en">`. Watch the traps: «حلقة»(=Node) vs «حلقة تكرار»(loop), «مؤشر»(=index) vs «توجيهة»(reference). Re-read your own Arabic for typos and nonsense words (a previous draft had one).
- Slide limits: ≤6 lines prose, ≤12 lines code (use `sm`/`xs` code classes sparingly). Progressive reveal with `.fragment`. Never show a finished trace table.
- Don't dump whole programs when a fragment teaches; but do show complete runnable programs for the key examples (with `using System;` + class + Main) at least once per lesson.

## Before reporting (all required)
1. `node tools/check_lessons.mjs --shots <4+ slide numbers: a code walk, a trace/diagram, an exam slide, the recap> <your lessons>` → **must print ✅ for every lesson** (fix overflows by splitting/condensing; fix JS errors). **Read the screenshots** and fix any visual problem (clipping, scrambled bidi, wrong diagram).
2. Self-review against `pedagogy.md` §5 checklist.

## Final report (concise, ≤25 lines, plain text) — your only output to the lead
Per lesson: file, slide count, topics covered, #worked examples / #exam-style Qs. Then: **(a)** new Arabic terms you coined (not in glossary), **(b)** scope questions/assumptions, **(c)** engine/component requests or workarounds, **(d)** anything not verified or known weak spots, **(e)** suggestions for other lessons (gaps you noticed).
