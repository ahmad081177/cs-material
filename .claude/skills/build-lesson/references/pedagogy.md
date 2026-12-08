# Pedagogy & lesson-writing rules

The deliverable is a **teaching deck**: the teacher presents it live to high-school students (age 15–18) preparing for the
Bagrut. It must also work as a self-study handout. The user asked for: step-by-step, well organised, very detailed, good
explanations, **lots of examples**, all in Arabic.

## 1. Shape of a lesson (≈45 min, 16–26 slides)
| # | Slide | Purpose |
|---|---|---|
| 1 | Title | topic, paper (نموذج), lesson ID |
| 2 | Recap/hook | 1 question or mini-puzzle that connects to the previous lesson and motivates this one |
| 3 | Goals | 3–4 measurable goals, phrased like the syllabus «מטרות ביצועיות» ("الطالب سيتتبّع… سيكتب…") |
| 4+ | **Concept blocks** (repeat 3–6×) | see §2 |
| … | Common mistakes | 1–2 slides: the exact errors students make (and the exam traps) |
| … | Exam-style practice | 2–4 slides, `slide exam`, original wording modelled on a real Bagrut question, with `details.sol` solution |
| … | Quick quiz | optional 1–3 `.quiz` slides for live polling-by-hand |
| last-1 | Recap | 3–5 bullet "what to remember" |
| last | Homework | numbered tasks, easy → exam level (+ "challenge" ★) |

Add `section` divider slides between concept blocks only if the lesson has ≥3 blocks.

## 2. A concept block (the unit of teaching) — "I do → we do → you do"
1. **Why/Idea** — plain-language definition + real-life analogy (box with a label, queue at the bakery, stack of plates…). One idea per slide.
2. **Smallest example** — 3–6 lines of code, run it, show the **Output** box. Use `data-walk` so each Next highlights the line being discussed with a caption.
3. **Trace it** — whenever code has a loop, branch, array or recursion: show a **trace table** revealed row by row (`table.trace`). A visual (array/stack/queue/list/tree/memory box) next to it for data structures.
4. **Variation** — change one thing (different input, edge case: empty, one element, negative, 0) and ask the class to predict **before** you reveal (use `.fragment`).
5. **Typical use / second example** — slightly harder; then a third. A concept block carries **3–5 worked examples, increasing in difficulty** (the user explicitly wants "lot of examples").
6. **Mistake** — what goes wrong (off-by-one, integer division, forgetting base case, `Pop` on empty stack, losing the rest of the list…).

Teach the *pattern*, then name it (e.g. "المُجمِّع accumulator pattern", "نمط التمرير على القائمة"). Reuse the same named
pattern in later lessons — Bagrut questions are variations on a small set of patterns.

## 3. Hard rules for slides
- **One idea per slide. ≤ 6 lines of prose, ≤ 12 lines of code** (font is projector-sized). If it doesn't fit, split. The
  engine flags overflow (`?check`) — a slide with overflow is a bug, fix it before finishing.
- Reveal progressively (`.fragment`) for anything the teacher will *discuss* (answers, next step). Never dump a finished
  trace table — always row-by-row.
- **Every code example is compiled/run** (`tools/verify/run.ps1`) and every printed output / trace value on a slide is the
  real result. Do **not** write outputs from memory. For Unit4 types use `tools/verify/Unit4.cs`.
- Code style mirrors the exam: Allman braces (`{` on its own line), `PascalCase` methods, descriptive-but-short names;
  "mystery" functions get exam-style names (`Foo`, `Mmm`, `What`, `Sod`).
- Diagrams must match the **exam's drawing conventions** (verified from real papers): linked list left→right with a named
  reference arrow (`lst`) and `null` at the end; queue with *Head* at left, *Tail* at right; stack with *Top* marked.
- Use **Arabic terms from `terminology-ar.md`**; English in brackets on first use.
- Color/emphasis: `callout` (blue) = note, `.ok` = result/correct, `.warn` = careful, `.bad` = mistake. Don't invent new styles; extend `slides.css` if truly needed, for all lessons.
- No external images required. Draw with the macros/CSS/inline SVG. (Keeps repo small and GitHub Pages simple.)

## 4. Exam-style questions
- Write **original** questions "in the style of" the Bagrut — don't paste the Ministry text wholesale and **never copy the
  third-party solution PDFs** (`Pitaron*`, authored by Hila Kadman; © the author). Paraphrase/adapt, cite the source:
  `<div class="src">على نمط: نموذج 899271، صيف 2025، سؤال 2</div>` (year/question only).
- Cover the Bagrut question *verbs*: «تتبّعوا», «ماذا تعمل العملية؟ (هدف العملية)», «اكتبوا عملية…», «أكملوا…», «ما هو تعقيد زمن التشغيل للعملية؟ علّلوا».
- For "what does it do?" questions teach the 3-step method: (1) trace small input, (2) guess the purpose, (3) test an edge case.
- Solutions must be what a student could write under exam conditions: complete, using only allowed constructs.

## 5. Quality bar before you say "done"
- [ ] Every claimed output/trace verified by running code.
- [ ] No slide overflow (`?check` reports `none`); screenshots of ≥4 representative slides looked at.
- [ ] Terminology matches the glossary; first-use English present; "حلقة"/"مؤشر" traps respected.
- [ ] ≥3 worked examples per concept block, ≥2 exam-style questions with solutions, recap + homework present.
- [ ] Nothing outside the teacher's scope (`curriculum.md` guard-rails).
- [ ] `python tools/build_index.py` run; lesson shows on `site/index.html`.
- [ ] Keyboard: ← next / → back works, steps reveal in the intended order.
