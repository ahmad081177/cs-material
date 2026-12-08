# Review brief — auditing and improving already-built lessons (parallel reviewers)

You are one of several **independent reviewers**, each owning a *disjoint set of lessons*. You did not write them; read them with fresh, critical eyes
and **fix what you find** (the teacher pre-approved changes: "see if something is missing, something to add, more examples… then do it").

## Read first
`.claude/skills/build-lesson/references/batch-brief.md` (rules, content bar, tools — still applies, incl. parallel-safety), `curriculum.md`, `terminology-ar.md`,
`pedagogy.md`, `components.md` (it documents engine features added after the first batch: auto-fit code, `.cols>*{min-width:0}`, `data-grid`, `.out .in`, `table.trace.sm/xs`, `pre.code.xxs`), `docs/material.MD`.
You may edit **only your own lessons**. If a fix is needed in another reviewer's lesson, put it in your report (don't touch it). Never edit shared files / commit / start servers / use the Playwright MCP.

## Audit dimensions (do all, in this order)
1. **Technical correctness.** Re-run code: for each lesson, extract/re-create every program and tricky snippet and run it (`tools/verify/run.ps1`), compare against what the slides print and every trace-table value/compiler-error text. Check every factual claim (language rules, exception names/messages, numbers such as overflow values, iteration counts, complexity statements). **Fix every discrepancy.** Anything you cannot verify → soften or remove the claim.
2. **Arabic quality & terminology.** Dump each lesson's visible text (e.g. strip tags with a small script) and proofread: typos, nonsense/garbled words, grammar, inconsistent terms across the lesson, wrong glossary terms (`terminology-ar.md` §A is authoritative; spelling is **بولياني**, not بوليني; «حلقة» = Node only in `ds`; «مؤشر» = index, «توجيهة» = reference; field/اشتقاق terms flagged as coined should be consistent across lessons — use the exact coined terms already used in the other lessons you see). Check **bidi**: screenshots of slides with tables/trace/inline code mixed with Arabic (`node tools/check_lessons.mjs --shots 4,9,15 <lesson.html>`; slide NUMBERS only) — scrambled `8 - 3 = 5`-style text must be wrapped in `<code class="i">`/`<span class="en">`.
3. **Prerequisites & order.** List the constructs each lesson uses; flag anything not taught in an earlier lesson (see `curriculum.md` order; B01–B25 / D01–). Fix by rewording to avoid the construct, or mark it clearly as a preview («سنتعلّمه لاحقًا»).
4. **Coverage vs the real exams and syllabus.** For your lessons' topics, open the real papers (`docs/899371/T*`, `docs/899381/t381_*` Ch.1, `docs/899271/T*` for ds; render pages with `tools/pdf_page.py`, Read the PNGs) and the syllabus «מטרות ביצועיות» (`.scratch/txt/CS_1-2-4_ver_2-63.pdf.txt`). Write a short gap list: question *types/skills* asked in 2024–2026 papers (and older ones) that the lesson does not train. **Then add them** (new worked examples, exam-style slides with solutions, "common mistakes" slides, quizzes) — **the teacher wants "lots of examples"**: any lesson with fewer than ~14 worked examples or fewer than 3 exam-style questions, or without a quiz / common-mistakes slide, must be enriched. A lesson may grow up to **~38 slides**; keep ≥ the readability limits (≤12 code lines; ≤6 prose lines), progressive reveal, trace tables row-by-row.
5. **Pedagogical flow.** Each lesson: recap/hook → goals → concept blocks (idea→smallest example→trace→variation→more→mistake) → mistakes → exam-style → quiz → recap → homework. Fix gaps in flow (e.g. a concept shown only as a final program with no trace; goals not matched by content; recap missing a goal).
6. **Cleanliness.** Replace inline `style=` hacks with documented classes where possible (`table.trace.sm/xs`, `.out .in`, `pre.code.xxs`). Fix wrong "section comment" numbering only if trivial. Ensure the `<title>`, `lesson:*` meta tags (order/id/summary/minutes) are right.
7. **Homework answers.** The teacher will want answer keys. For every homework item that has a definite answer, append the answer as a `<details class="sol">` block to the homework slide — or to a new "حلّ الواجب" slide right after it — verified by running code. (Open-ended items: give a sample answer.)

## Cross-cutting items already known (apply those that fall in your lessons)
- B02/B03 print `a + " " + b` / concatenation before B04 teaches `+` on strings → reword to separate `Console.WriteLine` calls or add a clear preview note.
- B04 must teach composite formatting **`{x:F2}`** (and `Math.Round(x,2)`) because B08 uses it — add it; add a short note "the prompt does not echo the typed input" and convert its inline coloured span to `<span class="in">…</span>`.
- B06: an unverified claim "creating many `Random` objects quickly may give similar numbers (older .NET)" → verify on this runtime or soften; add `Math.Round(10/4)` ambiguity (CS0121) example.
- B07 contains the wrong spelling «بوليني»; B23 coins «بوليني» too — fix to **بولياني**.
- B08 uses `char.Parse`, `:F2` — make sure they're introduced/previewed; B09/B10/B12: encourage the "row per iteration" trace habit early; B12 should add «القيم الحدّية» recap and name the patterns *Collatz* and *rev = rev*10 + d*.
- B13: add the note that `static` is for these standalone methods, while class methods in B21/B22 are *not* static; B14/B15: mention `foreach` assignment error CS1656 (if not yet), the flag-loop ("is everybody…?") pattern before B17; B15 `SecondMax` on `{5,5}` edge case.
- B18 slide ~12 `default` variant code was never run — run and fix.
- B21/B22: introduce the `Print()`/`SetGrade` conventions used later in B23.
- B24: confirm the quoted sample outputs reproduce with the stated seeds (or relabel clearly as «مثال لناتج ممكن»). B25: its exam-format claims (2.5 h, 40+60 vs 4×25 in some sittings) must be checked against the actual 2024/2025/2026 papers visually.
- B01 is the thinnest lesson (25 slides, ~5 worked examples): enrich it (more "predict the output" examples, printing shapes/lines, escape-free text layouts, more algorithm-in-words examples incl. an "algorithm with a mistake" exercise, a second quiz, homework solutions).

## Final checks (required)
`node tools/check_lessons.mjs --shots <changed slide numbers> <your lessons>` → ✅ for every lesson, Read the screenshots of **every slide you added or changed**.

## Report (≤30 lines, plain text) — per lesson: what you found/fixed (counts: errors fixed, slides added, examples added), anything left open; then
**(a)** problems found in *other* reviewers' lessons or in shared files (engine/docs/brief), **(b)** terms you coined/changed, **(c)** gaps you could not fill, **(d)** ideas for the DS track.
