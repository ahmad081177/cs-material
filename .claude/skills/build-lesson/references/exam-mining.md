# Mining past exams for examples (and what the files are)

## The files
| Folder | Files | Notes |
|---|---|---|
| `docs/899371/` | `T371_2026.pdf`, `T371B_2026`, `t371_2025`, `מדעי המחשב 371 - 2024` = **question papers**; `Pitaron371_*` = solutions | basics, 2024→2026 |
| `docs/899271/` | `T271_2024/2025/2025B/2026`, `T271B_2026`, `exam_899271_2024` = **question papers**; `Pitaron271*` = solutions | data structures, 2024→2026 |
| `docs/899381/` | `t381_16`, `t381_2016b`, `t381_2017`…`t381_2023`, `T381_2024` = question papers; `pitaron_*` = solutions | legacy combined paper 2016–2024 (`b`/`B` = מועד ב). **`t381_2018.pdf` and `t381_2019.pdf` are scanned images (no text layer)** |

Naming: `T…`/`t…` = questions (Ministry). `Pitaron…`/`pitaron…` = solutions written by a third party (Hila Kadman,
kadman11.wordpress.com) — **use only to *check your own solution*; never reproduce them on slides.** Some `Pitaron` files are
image-only too.

## Tools (the Read tool cannot open PDFs on this machine — no poppler)
```bash
python -I tools/extract_pdfs.py                       # all PDFs → .scratch/txt/*.txt  (text; fast; lossy for Hebrew/Arabic)
python -I tools/pdf_page.py docs/899271/T271_2025.pdf 2 4   # → .scratch/pages/*.png ; then Read the PNG (exact, incl. diagrams)
```
Which to use:
- **Code, identifiers, structure** (`Queue<`, `Node<`, `BinNode<`, `foo`, point values): text is reliable → grep `.scratch/txt/`.
- **Hebrew wording**: text is often in reversed/visual order, so *keyword greps for Hebrew words are unreliable*
  (recursion questions in the papers usually don't contain the word «רקורסיה» at all — they just show a `foo`/`goo` function that
  calls itself). Detect recursion by **self-calling function bodies**, not keywords.
- **Diagrams (lists, trees, queues, trace-table layouts), Arabic terms, scanned exams**: render the page and look at it.

## Workflow to find examples for lesson X
1. Decide the pattern(s) the lesson teaches (e.g. "remove from linked list by condition").
2. `python -I tools/extract_pdfs.py` (once). Grep for code markers of the topic in `.scratch/txt/899271__T*` and `899381__t*`:
   - lists: `Node<`  · trees: `BinNode<` · queue/stack: `Queue<`, `Stack<`, `.Insert(`, `.Push(`
   - recursion: look for a function whose body calls itself · 2D: `[,]` · trace: `טבלת מעקב` / `עקבו`
3. Render the 2–3 best hits with `pdf_page.py`, **read the question and diagrams visually**, note: year, paper, question number,
   points, what the student must do.
4. Write an **original** question with the same skill and difficulty (new names/values; change the twist), solve it yourself,
   **run it** with `tools/verify/run.ps1`, then put it on an `exam` slide with a `details.sol` solution. Cite only
   «على نمط: نموذج 899271، صيف 2025، سؤال 1».
5. Optionally compare with the Pitaron file to catch a wrong understanding of the question.

## Exam facts worth teaching explicitly (verified from the papers)
- Paper header rules: *every* programming answer in **one** language (C# or Java); upper/lower-case slips in code are not penalised;
  no need to validate input; Java solvers get `Scanner scan = new Scanner(System.in);`.
- Data-structure papers (271) explicitly allow using the **Stack/Queue/Node/BinNode** methods without implementing them;
  if you use *additional* methods, you must implement them.
- Typical Q1 (basics): «עקבו בעזרת טבלת מעקב… וכתבו מה הקטע מדפיס» then «מצאו קלט שעבורו הקטע מדפיס X» (reverse reasoning).
- Typical 271 queue question: trace a `while (q.Head() > 0)` loop with `q.Insert(q.Remove())` rotation → explain **purpose** → give
  **time complexity**. Typical list question: implement `Remove(n, pr)`-style operation on a chain with a diagram before/after.
- Question items are commonly split (א)(ב): part ב may reuse part א ("אפשר להשתמש בפעולה שבסעיף א") — teach this habit.

## Suggested follow-up (not done yet)
A per-paper **index** (`references/exam-index.md`: paper, year, question, topic, pattern, points, difficulty) would speed up
every future lesson. Build it as its own pass by rendering each paper's question pages and classifying by reading — do not
auto-classify from keywords (see above).
