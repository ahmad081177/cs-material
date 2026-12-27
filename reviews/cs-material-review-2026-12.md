# C# Material Digital Book: Teaching and Content Review

**Scope:** all 52 HTML decks under `site/lessons` (25 basics lessons, 16 data-structures lessons, 9 exercise banks), the index page, and the build rules in `.claude/skills/build-lesson`. These were compared against the Ministry syllabus (`CS_1-2-4_ver_2-63.pdf`), the Bagrut papers 899371/899271 for 2024–2026, and the school exams in `docs/exams_samples`.
**Date:** 27 Dec 2026
**Note:** lesson codes in this report use the numbering **before** the renumbering done the same day (see the table in `README.md`). For example, "B17 nested loops" here is now B16, and "D03B" is now D05.
**Method:** each deck was read in full, every output and trace in a sample was re-checked by hand, and every exam question was mapped to the lesson that prepares for it. Bugs marked ✔ were confirmed a second time directly in the source.

---

## 1. Summary

This is a strong initiative. The C# is correct almost everywhere, the Arabic terminology follows the Bagrut glossary, every lesson has exam-style questions with solutions, and the basics track covers essentially every question type on paper 899371. The teachers' feeling that it's "בלגאן" comes from **how the material is packaged**, not from bad content:

1. **Every lesson is 1.5–2.5 periods long.** Decks have 30–54 slides, while the project's own rule (`pedagogy.md`) is 16–26 slides for one 45-minute period. Advanced side topics sit inside the main flow, so a teacher can't tell what is core.
2. **There are already 555 exercises, but teachers can't use them as homework.** The banks are slide decks of up to 186 slides. Almost half the items are hard or challenge level, and 104 solutions are shown **open** next to the question. Teachers are asking for more questions because the ones that exist are hard to find, hard to print, and pitched above the exam.
3. **Some lessons are in the wrong place.** Nested loops come after arrays even though earlier lessons already use them. Switch sits between sorting and 2D arrays. Monte Carlo sits in the "exam review" unit. Recursion has no bank of its own.
4. **The same examples are taught again and again.** For example: leap year 6×, reverse-a-number 4×, FizzBuzz 4×, reference semantics about 12×, and linked-list Reverse/RemoveLast 3–4× each.
5. **There are real gaps against the exam.** The largest: **Chapter 2 of paper 899271 (50 of 100 points) is not covered at all.** Others: queues/stacks of *objects*, string algorithms and `string[]`, and full timed mock exams.

Most of this can be fixed without rewriting lessons: move material into an enrichment section, split solutions from questions, and add a teacher guide. Section 9 has a prioritised plan.

---

## 2. What works well (keep it)

- **Consistent lesson shape:** hook, goals, concept blocks, common mistakes, exam-style questions, quiz, recap, homework.
- **Correctness:** about 100 outputs and traces were re-computed across all slices, and nearly all were right. Code follows the exam's C# style (Allman braces, PascalCase, `Foo/Goo/Sod` mystery functions).
- **Exam alignment for 899371:** every question in the 2024, 2025 and 2026 papers maps to at least one lesson.
- **Unit4 API** (`Push/Pop/Top`, `Insert/Remove/Head`, `GetNext/SetNext`, `GetLeft/GetRight`) is used correctly everywhere, and the queue has no `Size`, as on the exam.
- **Fixes from the previous review are done:** the queue marker/rotation trick, one tree-height convention (counting nodes), root at level 0, the O(1) statement for Push/Pop, and the rule that helper methods must be implemented.
- **Good engine features:** step-by-step code walks, trace tables revealed row by row, quizzes, and `?print`.

---

## 3. Finding 1: Lessons are too long and too deep

### 3.1 Size versus the project's own rule (16–26 slides, 45 minutes)

| Track | Lesson | Slides | Claimed minutes | Realistic | | Lesson | Slides | Claimed minutes | Realistic |
|---|---|---|---|---|---|---|---|---|---|
| Basics | B01 | 38 | 55 | 2 periods | | B14 | 36 | 60 | 2 |
| | B02 | 34 | 55 | 1.5–2 | | B15 | 41 | 60 | 2+ |
| | B03 | 34 | 55 | 1.5–2 | | B16 | 39 | 60 | 2 |
| | B04 | 37 | 55 | 2 | | B17 | 35 | 60 | 1.5–2 |
| | B05 | 41 | 50 | 2+ | | B18 | 40 | 60 | 2+ (16 slides "advanced") |
| | B06 | 36 | 50 | 1.5–2 | | B19 | 33 | 45 | 1.5 |
| | B07 | 37 | 60 | 2 | | B20 | 40 | 60 | 2 |
| | B08 | 37 | 55 | 2 | | B21 | 35 | 60 | 1.5–2 |
| | B09 | 36 | 60 | 2 | | B22 | 36 | 60 | 1.5–2 |
| | B10 | 38 | 65 | 2 | | B23 | 36 | 55 | 2 |
| | B11 | 38 | 65 | 2 | | B24 | 32 | 50 | 1.5 |
| | B12 | 38 | 65 | 2 | | B25 | 39 | 60 | 3 |
| DS | D01 | 45 | 60 | 2 | | D09 | 52 | 60 | 2 |
| | D02 | 36 | 60 | 1.5 | | D10 | 48 | 60 | 2 |
| | D03 | 30 | 50 | 1.2 | | D11 | 48 | 60 | 2 |
| | D03B | 47 | 90 | 2+ | | D12 | 33 | 60 | 1.5 |
| | D04 | 40 | 60 | 1.5 | | D13 | 44 | 60 | 2 |
| | D05 | 46 | 60 | 2 | | D14 | 52 | 60 | 2.5 |
| | D06 | 45 | 60 | 2 | | D15 | 54 | 60 | 2.5 |
| | D07 | 45 | 60 | 2 | | D16 | 49 | 60 | 2 |
| | D08 | 34 | 60 | 1.5 | | | | | |

**No lesson fits one period.** The two rule files also disagree: `curriculum.md` says 14–24 slides and `pedagogy.md` says 16–26. The root cause is the original brief ("very detailed, lots of examples"). It produced complete material, but a teacher can't see the core lesson inside it.

### 3.2 Material to move into an enrichment section (not delete)

| Lesson | Slides that go beyond the 10th–11th grade / Bagrut need |
|---|---|
| B01, B02, B05, B06, B07, B09 | Compiler error codes on slides (CS1002, CS0103, CS0029, CS0019, CS0642, CS0121, CS0165 …). Keep the idea of "compile error vs logic error" and drop the codes. |
| B02 | Overflow, `int.MinValue/MaxValue`, `0.1+0.2` |
| B05 | Character arithmetic (`'a'=97`, letter ordering). It is not in `material.MD`, but the school's June grade-10 exam uses char range checks, so keep **one** slide. |
| B06 | Banker's rounding, CS0121 overload ambiguity, .NET version trivia about Random |
| B07 | Short-circuit evaluation, De Morgan's laws, dangling-else (slide and quiz); 10 slides of pure Boolean logic come before the first `if` |
| B10 | `do…while` (2 slides and a quiz). The slide itself says the syllabus doesn't require it. Collatz trivia. |
| B15–B18 | Step counting, O(n²), "quadratic". `curriculum.md` assigns Big-O to D04. 16 of the 40 slides in B18 are advanced. |
| B21 | `ToString` with `override`, an inheritance keyword the guard-rails exclude |
| B23 | Shallow vs deep copy (keep one slide) |
| B24 | √n error, birthday paradox, Buffon's needle |
| D02 | Tail recursion block, fast power |
| D03B | About 20 of 47 slides: nature and the human body, golden ratio, Binet's formula, `double` failing at n=71, memoisation, Ackermann growth and stack depth. The exam-relevant `Fib` code only appears at slide 20. |
| D07 | Card game, adding long numbers, SqrQueue |
| D08 | Teacher's `MyStack<T>` growth, amortised "add fixed vs double", queue built from two stacks |
| D10 | "Node-Utils" map of 20+ method names at slide 5 |
| D11 | Recursive merge of sorted lists (3 slides), the dummy-node version of RemoveAll |
| D14 | Expression trees (9 slides), iterative DFS with a stack (4 slides) |
| D15 | RemoveNode (7 slides) |

### 3.3 Scope conflict with the Ministry syllabus ✔

The syllabus appendix (around p. 13) says: *"the following control structures are not included in the program: do/while, switch, break, continue."* The book teaches switch (B19 plus 15 bank items), do-while (B10) and break (B10). Switch and break are in the teacher's `material.MD`, so this is **a decision for the teacher**, not an error. It matters, though: those periods could go to the string and `string[]` gaps in Section 6, which *are* tested.

---

## 4. Finding 2: Order and sequence

### 4.1 Between lessons

| Issue | Evidence | Suggestion |
|---|---|---|
| **Nested loops (B17) come too late** | B10's homework solution, B11 (Armstrong for any number of digits, primes up to 100), about 18 B12X items and B16's histogram all use nested loops before B17 | Move the core of B17 into the loops unit (after B11 or B12); keep the array-pairs slides with B15/B18 |
| **Switch (B19) sits between sorting and 2D arrays** | It needs only `if`, strings and methods | Make it enrichment (see 3.3) or place it after B13 |
| **Monte Carlo (B24) sits in "exam review"** | It uses only Random, loops and `if`; B23 points forward to it | Move it after B11/B12 as an application of loops and Random |
| **Classes come late** | The school's June grade-10 exam already tests a simple class; B21 comes after switch and 2D arrays | Order: B18 → B21–B23 → B20 (2D, advanced) |
| **Static methods (B13) have no bank** | Its exercises are mixed into B18X | Give it its own short bank, or a clearly labelled section |
| **Recursion has no bank** | 50 of D04X's 66 items are recursion, but D04X sits in the Big-O unit | Split D04X into a recursion bank and a Big-O bank |
| **D03B asks for complexity before D04 teaches it** | D03B exam question 5 and homework ask for O(n) and "exponential" | Teach a short D04 before D03B, or remove those questions from D03B |
| **D12 (stack/queue built from nodes)** | Its bank D12X has 0 exercises on it | Mark it optional and cut it to about 20 slides |
| **D13 and D15 overlap** | D13 already teaches NumOfNodes, Leaves, Sum, Height and a Foo trace; D14 holds algorithms (Clone, SumPaths) | D13 = terms and building, D14 = traversals, D15 = all algorithms |

### 4.2 Inside lessons, and forward references

- **B01:** the "what kind of error?" quiz and exam question come before the slide that defines error types. `Write` is used before B04 teaches it.
- **B05:** `Substring` is used before its section; `&&`, `for` and `if` are used before B07 and B09.
- **B04, B08, B08X, B12X:** use `Math.Round(x, 2)` "from B06", but **B06 never teaches the 2-argument form** ✔ (10 uses, 0 in B06).
- **B09** never loops over a string (`s[i]`), although B05 promises it. No lesson from B09 to B12 has a `.Length; i++` loop over a string.
- **B22:** the Book copy constructor is shown before Book is designed, and the "returns a new object" slide refers to a `Move` method that is never defined.
- **D06:** the marker trick comes at about slide 34, after 10 slides that rely on `Size`.
- **D09:** "تدريب 1" asks for insertion before "إدخال حلقة" teaches it, 8 slides later.
- **D11:** easy review drills (AddLast/RemoveFirst/RemoveLast) come *after* a level-4 question, so difficulty goes backwards.
- **D12:** the "extra exercises" section comes after the homework solutions.
- **D04, D05:** forward references to stacks and queues with no «نظرة مسبقة» marker, although the project rule requires one.

---

## 5. Finding 3: Duplication (part of the "messy" feeling)

| Repeated item | Where |
|---|---|
| Leap year | B07 slide 22 and homework 5; B08 example 6, exam question 3, quiz and homework 5 (6 times) |
| Reverse a number (`rev = rev*10 + d`) | B10 ×2, B11, B12 |
| FizzBuzz / divisible by 3 and 5 | B07, B08, B08X, B12X |
| Integer-division average trap | B02, B03 ×2, B08 |
| `0.1+0.2` float trap | B02, B07, B08 |
| Circle area with r = 7 | B04 exam question 5 = B04 homework 2 = B06 homework 2 |
| Digit loops (count / sum / reverse 4729) | B10 slides 17–20, then all of B11 again |
| Reference semantics / aliasing / `==` on objects | B14 ×6, B21 ×2, B22 ×2, B23 ×4 (about 12 times) |
| Distinct (no repeats) | B15, B16, B20, B18X |
| Copy / Max / Reverse / Palindrome on a stack or queue | D05, D06, then D07 again (CopyStack alone has 4 slides) |
| "Passed by reference" slide | D05, D06, D07 |
| Binary search | D03, then D04 |
| Linked-list Reverse | D09, D10 homework, D11 homework, D12 |
| RemoveLast / remove first occurrence / InsertSorted | D10, D11 (2–3 times each), D16 |

**Questions that repeat code shown on an earlier slide (no new practice):**
- B07 exam question 1 uses the same code and inputs as the "nested if" slide, which already prints the answers.
- B16 exam questions 1, 3 and 4 repeat Mode, PrintMostFrequent and HasDuplicates.
- B14's extra `ReverseNew` is the same as B14 exam question 2.
- D16 "تدريب 2" asks students to trace the `Sod` function shown in full on "أسلوب (1)".
- Homework in B05 copies class material: homework 2 = exam 28b, homework 4 = slide 24 (result included), homework 7 = exam 28c.

---

## 6. Finding 4: Missing content (coverage against real exams)

### 6.1 Paper 899271 (data structures)
| Gap | Exam evidence | Weight |
|---|---|---|
| **Chapter 2 specialisation: graphs / computational models / OOP-inheritance is not built** | 2025 and 2026 main papers: Ch.2 = 50 points. 271B 2026: Ch.1 alone can give at most 81 points. A school exam (grade 11, May 2024, questions 8–9) already tests PDA/DFA, which suggests **computational models** is the track taught. | **50 points** |
| Queue/Stack of objects; a class wrapping a queue | 271/2026 Q1 (`Queue<Order>`), 271/2024 Q2 (PriorQueue of Patient), 271B/2026 Q2 (`Queue<Cube>`), school 271 exam (`Queue<Student>`). D05–D07 use only `int`; only D16 has an example. | high |
| List questions that also use a queue or stack; tree of objects (`BinNode<T>` with a class) | No lesson and no bank covers them (D12X has 2 stack items and 0 queue items) | medium |
| Introduction to the Unit4 library: how it is supplied, `using Unit4.CollectionsLib`, ToString output, and **"any helper you use must be written"** | Only one line in D05; D10 even calls Node-Utils «العمليات الجاهزة», which contradicts D11/D16 | medium (README item still open) |
| Recursion on strings and on 2D arrays | Syllabus DS Ch.1 objective 3; only bank D04X | low–medium |
| O(n log n) is used (D04 exam question 4, D04X ex54) but never defined | | low |

### 6.2 Paper 899371 (basics)
| Gap | Exam evidence |
|---|---|
| String algorithms: comparing two strings, palindrome-style rules, counting characters | 371/2026 Q3 (Bulls/hits), 371B/2026 Q6 (IsPalindrom/IsZebra). B05's string loop is only the "advanced" part. |
| `string[]` / `char[]` processing and methods returning `string[]` | 371B/2026 Q4b; school grade-10 June exam Q1. B14 only declares them. |
| Char range checks (`c >= 'a' && c <= 'z'`) | School grade-10 exam; only appear in the banks |
| Efficiency awareness in basics (a loop up to 999,999; counting iterations) | 371/2025 Q6b, 371/2024 Q6a(2) |
| Deleting from an array (B15 shows only the result) | 371/2024 Q2 |
| Multi-part (א)(ב)(ג) class question in B21; class designed from a story text | Every 371 Chapter 2 |

### 6.3 Exam preparation
- **No full timed mock paper** for either exam: no "answer 2 of 3 in X minutes" with a marking guide.
- **B25** is supposed to walk through real past papers (`curriculum.md`) but uses only original questions.
- **D16** says "five questions" in its metadata, hook and goals, but has 8 questions plus 2 drills, and no full mock. It has no stack question and no tree+queue (BFS) question.
- **No map from past exam questions to lessons.** One was built during this review (Appendix B) and could be published as a page for teachers.

---

## 7. Finding 5: Question banks and homework (the teachers' main request)

### 7.1 What exists
| Bank | Exercises | Easy / Medium / Hard / Challenge | Hard + challenge | Thin areas |
|---|---|---|---|---|
| B08X basics B01–B08 | 59 | 9 / 25 / 19 / 6 | 42% | No B01 items; only 1 real trace table; input/output 5 items; conditions have no easy item |
| B12X loops | 71 | 11 / 20 / 28 / 12 | 56% | Only 4 string loops; only 3 easy/medium traces; about 18 need nested loops (taught later) |
| B18X methods + arrays | 59 | 7 / 27 / 18 / 7 | 42% | 0 nested-loop items; only 3 traces; title says «للطلاب الموهوبين» (for gifted students) |
| B20X switch / 2D / nested | 59 | 11 / 18 / 22 / 8 | 51% | 2D section is 15 of 25 hard (N-Queens, Sudoku, Game of Life) |
| B25X classes + Monte Carlo | 68 | 11 / 19 / 31 / 7 | 56% | 186 slides; Monte Carlo gets 16 items (Monty Hall, gambler's ruin …) for a low-weight topic |
| D04X recursion + Big-O | 66 | 11 / 24 / 23 / 8 | 47% | Only about 5 "what does it do" items |
| D08X stack / queue | 57 | 8 / 24 / 20 / 5 | 44% | Almost no trace or "what does it do" items; only 6 mixed stack+queue items (the most common exam style) |
| D12X lists | 62 | 12 / 23 / 19 / 8 | 44% | 0 on D12; 0 with a queue; 2 class-based; 3 complexity |
| D15X trees | 54 | 7 / 20 / 19 / 8 | 50% | No tree of objects; no tree to list; 2 easy BFS/DFS items |
| **Total** | **555** | **87 / 200 / 199 / 69** | **48%** | |

**The problem isn't quantity.** It is:

1. **Difficulty skew.** Only 16% are easy, and many items are competition-style rather than Bagrut-style: Kadane, Boyer–Moore, Luhn, Goldbach, Zeller, Cramer, N-Queens, Hanoi, Josephus, asteroid collision. What teachers need most is plenty of **medium, exam-shaped** drill: trace tables, "what does it do?", "write a method", and "state the complexity".
2. **Wrong mix of question types.** Trace and "what does it do" items, which are the core of every Ch.1 question, are the thinnest category in almost every bank.
3. **Format.** Banks are slide decks (94–186 slides). There are no one-page worksheets and no printable homework sets. **104 solutions are shown open by default** (`<details class="sol" open>` ✔: B12X 17, B18X 51, D04X 36), and D12X shows another 29 solutions on always-visible slides. In-lesson homework solutions are in the same deck students open.
4. **Copies of lesson examples** appear in the banks (for example, B08X ex 4, 8, 22, 23, 32, 33, 36, 48, 50, 52 all repeat lesson slides), so "extra" practice is partly not new.
5. **Labels.** Homework items called "تحدٍّ ★" carry the l3 (hard) badge in 18 lessons (14 basics, 4 DS) ✔. Solution headers carry one badge for mixed content. B25X puts the `exam` class on solution slides.

### 7.2 What a teacher-ready bank should look like (proposal)
- For every lesson: **one homework sheet** of 8–10 items. About 3 easy, 4 medium (exam-shaped), 2 hard and 1 challenge. At least 2 traces and 1 "what does it do". Original items only, no copies from the lesson.
- For every unit: a **quiz/test sheet** (20–30 minutes) with an answer key in a separate teacher file.
- Banks rebuilt as **filterable lists** (by lesson, level, and type: trace / purpose / write / complexity / design), printable as worksheets. Solutions only in teacher mode (for example `?teacher`).
- Keep the current hard and challenge items in an "Olympiad / gifted" section so nothing is lost.

---

## 8. Finding 6: Correctness bugs and inconsistencies

✔ = confirmed in the source during this review. Other rows were found by the reviewers and checked by reasoning.

| # | Where | Issue |
|---|---|---|
| 1 ✔ | B20 homework 5 solution `Winner` | Checks only columns and diagonals, so a board won by a full **row** returns `'-'`. It should also call `RowWins`. |
| 2 ✔ | D05 homework solutions 5–6 | `SumLongest` and `ChangeHalf` call `Length(...)`, which is never defined (homework 1 names it `Size`). `SumAll` calls the lesson's `Sum`, which empties the stacks. |
| 3 ✔ | D16 "أسلوب (4)" | Says Foo on 6 nodes has max 5 / min 1. D15 shows max +5 / min −5. |
| 4 | D16 challenge solution | Says "both O(n²)", but `Something` visits each node once, so it is O(n). |
| 5 | D15X exercise 16 | Answers 2 and 3 are swapped (true/false). |
| 6 | D14 "مسارات" | The question asks for `SumPaths(root)`, but the solution is `SumPaths(root, acc)` with no wrapper. |
| 7 | B22 "تتبّع ترتيب التنفيذ" | The trace uses a constructor `Chain(int a)` and output text that don't exist in the code shown. |
| 8 | D04 | "Fact makes n+1 calls" contradicts the slide showing 5 calls for n=5. The "x=50 is about the middle" example is at index 6 of 8. |
| 9 | B16 homework | Item 7 ("modify Anagram") comes before item 8, which defines it. |
| 10 | B07 exam 29b | Asks to test 7 values, but the table has 4 rows. |
| 11 | Out of scope per the guard-rails | `char.Parse` (B08, B08X); `do…while` (B13 homework solution); `override` (B21); `int.MinValue` (B15); `PadLeft` (B20X); a stack from an array in B20X ex 15 |
| 12 | Broken "slide N" references | D01 ("slide 20" is 24; "slide 21" is 26), D06 ("23" is 29), D07 ("30" is 37), D10, B14, B16, B15 |
| 13 | Numbering leftovers | B02 "تتبّع 1" then "تتبّع 3"; B11 "quiz (2)" with no quiz 1; B25 divider "4" with no 1–3; 5–13 empty lines before homework solutions in B07–B12 |
| 14 | Inconsistent between lessons | B23 homework `Book(title, price)` vs B22 `Book(title, pages)`; «عمليات ثابتة» vs «خارجية»; «الدالة» once in B24; «القمة» vs «القمّة» |
| 15 | Arabic term clashes | D09 says «لا نقول مؤشّر», but a D10 title is «مؤشّران على سلسلة». «حلقة الرأس» used for "head loop" reads as "head node". «ممتلئة» means two different tree shapes in D13 and D15. |
| 16 | Paper format | B23 and B25 describe a 4×25 format, while `curriculum.md` lists 2×20 + 2×30. Both appeared (2024 and B2026 were 4×25). The book should say so explicitly. |

---

## 9. Recommended fixes, by priority

### Priority 1: Quick wins (days, no new content)
1. **Fix bugs 1–10** in Section 8.
2. **Hide solutions:** remove `open` from all 104 `<details class="sol" open>` and put D12X's visible solutions inside `<details>`.
3. **Core vs enrichment switch in the engine.** Every slide already tagged `متقدّم` (plus the Section 3.2 list) gets a class such as `enrich`. A URL or button toggle ("core lesson only") skips them. Teachers get 20–26-slide core decks without anything being deleted.
4. **Teacher mode vs student mode:** solutions and homework answers show only with `?teacher`.
5. **Fix labels:** "تحدٍّ" → l4, wrong solution badges, D16 "five questions", slide-number references (replace with slide titles), numbering leftovers.

### Priority 2: Structure (weeks)
6. **Reorder** as in Section 4.1: B17 core into loops; B24 after loops; classes before 2D arrays; switch to enrichment or after B13; D04 before D03B; D12 optional; tidy D13/D15.
7. **Remove duplication** (Section 5). Each pattern gets one "home" lesson, and later lessons link back to it in one line.
8. **Split banks** so every unit has its own: B13 methods, B17 nested loops, classes (B21–B23) separate from Monte Carlo, recursion separate from Big-O.
9. **Add a teacher guide on the index page:**
   - a pacing calendar (grade 10 / grade 11, week by week, periods per lesson);
   - a map from past exam questions to lessons (Appendix B);
   - which homework sheet goes with which lesson.

### Priority 3: New content (by exam weight)
10. **Paper 899271 Chapter 2 track.** The teacher needs to decide which track first; the evidence points to computational models (automata/DFA/PDA). It is worth 50 points.
11. **Queues and stacks of objects**, classes wrapping a queue (PriorQueue-style), list+queue mixed questions, tree of objects.
12. **Strings:** a full lesson or section on string algorithms (comparing two strings, rules over characters, char range checks), plus `string[]`/`char[]` in B14/B15.
13. **Homework sheets** for every lesson and **unit tests** to the Section 7.2 standard, about 250 new medium, exam-shaped items. That is fewer than the 555 already there, but the right kind.
14. **Two full mock papers per exam** (timed, choose-2-of-3 format, marking guide), plus one walkthrough of a real past paper in B25 and D16.
15. A short **Unit4 introduction** slide set: what the library is, `using`, `ToString`, and "any helper you use must be written".

---

## 10. Decisions needed from the teacher

1. **Which 899271 Chapter 2 track** do the students take: graphs, computational models or OOP?
2. **Switch / do-while / break:** keep as enrichment, or drop, given the Ministry appendix excludes them?
3. **Target length:** confirm "one deck = one 45-minute period", so core decks have at most 26 slides.
4. **Banks:** keep the competition-level items as a separate "gifted" collection, or remove them?
5. Should `docs/` (Ministry exams and the third-party `Pitaron*` solutions) stay out of the public repo? This is still open in `SKILL.md`.

---

## Appendix A: Lesson-by-lesson notes

**B01:** error codes; the error-types quiz comes before the definition; homework not in easy-to-hard order; homework 5 refers to the wrong step.
**B02:** overflow and floats belong in enrichment; "تتبّع 2" missing.
**B03:** mostly well scoped; repeats B02's division trap; wrong badge on homework 5/7.
**B04:** `Math.Round(x,2)` never taught; exam question 5 = homework 2; repeats B03 (seconds, digit split).
**B05:** heaviest basics lesson (41 slides); Substring/if/for used early; 4 homework items copy class slides.
**B06:** banker's rounding and CS0121 to enrichment; the 3-4-5 triangle repeated in B08; add `Round(x,n)`.
**B07:** Boolean logic block too long before `if`; De Morgan and short-circuit to enrichment; exam question 1 already answered; exam 29b table incomplete.
**B08:** leap year again (4×); `char.Parse` out of scope; stale "we'll learn strings later" text.
**B09:** no loop over a string; exam question F tagged "what does it do" but has no purpose.
**B10:** do-while to enrichment; digit loops duplicated in B11; homework 7 needs nested loops.
**B11:** repeats B09 sums and B10 digits; quiz numbering; forward use of nested loops.
**B12 (★★ lesson):** Collatz traced twice; only 2–3 real homework traces; homework 4 and 6 are not exercises; no trace with printing or input.
**B13:** fine; no bank of its own; do-while in a homework solution.
**B14:** reference semantics depth; `string[]`/`char[]` only declared; extra exercise = exam question 2.
**B15:** Distinct ×3 with step counts to enrichment; Delete missing.
**B16:** exam questions 1, 3, 4 repeat slides; homework order bug; counting sort to enrichment.
**B17:** move core earlier; preview slides of B18/B20 can go.
**B18:** 40% advanced; Big-O before D04.
**B19:** OK as content; scope question (3.3).
**B20:** `Winner` bug; Flatten/ToGrid fine as advanced.
**B21:** `override` in ToString; no multi-part class question.
**B22:** Chain trace bug; `Move` missing; Book shown before it is designed.
**B23:** deep copy to enrichment; Book signature mismatch with B22; "players" text in the Classroom solution.
**B24:** move earlier; trim the probability extras.
**B25:** 6 good original questions but 3 periods long; no real-paper walkthrough or timed mock.
**D01:** 9 call-flow slides repeat the trace tables; wrong slide references.
**D02:** tail recursion and fast power to enrichment.
**D03:** good size; binary search repeated in D04.
**D03B:** core = rabbits, `Fib`, call trees, Ackermann definition and small traces. The rest is enrichment. Uses complexity before D04.
**D04:** Fact call count; "middle" example; O(n log n) undefined; unmarked previews.
**D05:** homework solution bug (`Length`, destructive `Sum`); no Unit4 introduction.
**D06:** marker trick placed late; otherwise good.
**D07:** heavy repetition of D05/D06; all exam questions medium.
**D08:** keep ArrayStack and circular queue; the rest to enrichment.
**D09:** IntNode build-up could shrink to about 3 slides; the "three ways" duplicated; exercise before insertion is taught.
**D10:** Node-Utils map at slide 5; "ready-made" wording; exercises 1–3 repeat code just shown.
**D11:** difficulty goes backwards; merge and dummy node to enrichment.
**D12:** optional; extras after the solutions.
**D13:** overlaps D15; «ممتلئة» definition.
**D14:** expression trees and iterative DFS trimmed; SumPaths signature; algorithms to D15.
**D15:** RemoveNode to enrichment; `Widest` named before it is introduced.
**D16:** Foo example wrong; "both O(n²)" wrong; "five questions" label; no full mock; no stack or BFS question; Chapter 2 only mentioned.

## Appendix B: Past exam questions mapped to lessons (⚠ = weak or no support)

**899371 summer 2026:** Q1 trace (B06/B10/B12) · Q2 array status (B13/B15) · Q3 Bulls/hits strings ⚠ (B05 partial) · Q4 Order + counting array (B22/B23/B16) · Q5 SameDate/Client (B22/B23) · Q6 Kaprekar (B11/B13)
**899371 B 2026:** Q1 parallel-array trace (B12/B14) · Q2 LongestIncrease (B15) · Q3 IsStep (B11/B13) · Q4 SmartDevice returning `string[]` ⚠ · Q5 Student/University (B23) · Q6 IsPalindrom/IsZebra ⚠
**899371 summer 2025:** Q1 Kadane-style trace (B12) · Q2 Arrange (B15) · Q3 IsNarc (B11) · Q4 Transport (B22/B23) · Q5 Mutual/ExactOne (B23) · Q6 perfect numbers up to 999,999 (B11; efficiency ⚠)
**899371 summer 2024:** Q1 digit trace (B12/B14) · Q2 GetPass insert (B15) · Q3 Shuffle (B06/B15) · Q4 TourPackage (B22/B23) · Q5 Lesson (B22/B23) · Q6 DeepSum (B11/B13)
**899271 summer 2026:** Q1 `Queue<Order>` ⚠ (D16 only) · Q2 parallel Node chains (D10/D11) · Q3 BinNode foo/goo (D13/D15) · **Q4–Q12 tracks ⚠ none**
**899271 B 2026:** Q1 sorted list of objects (D11) · Q2 `Queue<Cube>` → `Queue<Box>` ⚠ · Q3 tree sod (D15) · **tracks ⚠**
**899271 summer 2025:** Q1 Store.Remove (D11) · Q2 queue mmm + complexity (D06/D04) · Q3 IsLeftK (D13/D15) · **tracks ⚠**
**899271 B 2025:** Q1 union/intersection (D10) · Q2 IsMConnect queues (D06/D07) · Q3 tree sod/secret (D15) · **tracks ⚠**
**899271 summer 2024:** Q1 IsMagic queue (D06) · Q2 PriorQueue of Patient ⚠ · Q3 recursive list (D10/D04) · Q4 BusStation (B23/D10) · Q5 Width/Longest (D10/D11)
