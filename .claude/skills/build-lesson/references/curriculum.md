# Curriculum map — lesson IDs, order, scope

Source of truth for *what is taught*: `docs/material.MD` (teacher's own scope list — wins on conflict) →
`docs/CS_1-2-4_ver_2-63.pdf` (Ministry syllabus v2.63; pp. 1–27 = basics, pp. 28–end = data structures) →
past exams in `docs/899371`, `docs/899271`, `docs/899381`.

Exam papers ("نموذج" / שאלון):
| Paper | Content | Status |
|---|---|---|
| **899371** | Basics (syllabus pp. 1–27). 2 chapters: Ch.1 = 40 pts (answer 2 of Q1–3, 20 each), Ch.2 = 60 pts (2 × 30) | current |
| **899271** | Data structures (syllabus pp. 28–end). 2 chapters, 50 pts each (answer 2 of 3 per chapter, 25 each) | current |
| **899381** | Old combined paper 2016–2023 (+2024). Ch.1 (Q1–2/3) = basics C#/Java, Ch.2 (Q4–6) = data structures | legacy — **use as an extra question bank** |

Exams allow **C# or Java**. This course is **C#** (decided by the teacher). Exam texts show both versions side by side;
use the C# column. Exams use `foo/goo/what/mmm/sod` style names for "what does this code do?" questions — imitate that style.

## Units (topic hierarchy) — `<meta name="lesson:unit">`

Lessons are grouped track → **unit** → lesson. Unit ids/titles live in `UNITS` in `tools/build_index.py`; every lesson must
carry `<meta name="lesson:unit" content="…">`, and a unit's lessons must be **contiguous** in `lesson:order` (build_index warns
otherwise). Bank decks (`…X`) close their unit and share the `order` of the unit's last lesson (file name sorts after it).
**Rule: a lesson may only rely on lessons with a smaller ID.** If a slide needs a later topic, mark it «نظرة مسبقة» and name the later lesson.

| Unit | basics (899371) | Unit | ds (899271) |
|---|---|---|---|
| basics-1 | B01–B04 البداية: البرنامج والمتغيّرات والعمليات | ds-1 | D01, D02, D03, D03B الاستدعاء الذاتي |
| basics-2 | B05–B06 النصوص والدوال الرياضية | ds-2 | D04, D04X الكفاءة (Big-O) |
| basics-3 | B07, B08, B08X الشروط | ds-3 | D05–D08, D08X الراصة والدور (incl. array implementation) |
| basics-4 | B09–B12, B12X الحلقات وجدول التتبّع | ds-4 | D09–D12, D12X سلسلة الحلقات Node (incl. chain implementation of Stack/Queue) |
| basics-5 | B13 العمليات الخارجية | ds-5 | D13–D15, D15X الأشجار البينارية |
| basics-6 | B14–B18, B18X المصفوفات، الحلقات المتداخلة، التصنيف والبحث | ds-6 | D16 التحضير للامتحان |
| basics-7 | B19, B20, B20X switch والمصفوفات الثنائية | | |
| basics-8 | B21–B23 الفئات والكائنات | | |
| basics-9 | B24, B25, B25X تطبيق ومراجعة للامتحان | | |

Renumbering of 2026-12-09 (old → new): B20→B17, B17→B18, B18→B19, B19→B20, B17X→B18X; D07X→D08X, D08→D09, D09→D10,
D10→D11, D10X→D12X, D12→D13, D13→D14, D14→D15, D14X→D15X; old D11 split into D08 (array) + D12 (chain).

## Track `basics` (paper 899371) — lesson IDs `B01…`

Each lesson ≈ 45 min ≈ 14–24 slides. Order matters: later lessons assume earlier ones. `★` = high exam frequency, give extra
examples + exam-style slides. Items marked `?` are in the *syllabus* but NOT in `material.MD` — **ask the teacher before including**.

| ID | Topic (AR title suggestion) | Scope (from material.MD unless marked) | Notes |
|---|---|---|---|
| B01 | مقدمة: ما هو البرنامج؟ | algorithm in words, program, `class`/`Main`, compile/run, `Console.WriteLine`, syntax/runtime/logic errors | keep light & motivating (syllabus ch.1) |
| B02 | المتغيّرات وأنواع المعطيات | `int double char string bool`, declaration, assignment, ranges, int↔double conversion, integer division trap | |
| B03 | العمليات الحسابية | `+ - * / %`, `++ -- += -= *= /=`, precedence & parentheses, `%` and `/` uses (even/odd, last digit, remove last digit) | |
| B04 | الإدخال والإخراج | `Write`, `WriteLine`, `ReadLine`, parsing (`int.Parse`/`Convert`), string concat and `$"…"` interpolation | |
| B05 | السلاسل النصية (string) | `Length`, `s[i]`, `IndexOf`, `LastIndexOf`, `Contains`, loop over a string; **`Substring` in scope (advanced part of the lesson)**; **`ToLower()` / `ToUpper()` in scope** (case-insensitive compare, normalising input, capitalise first letter with `Substring`+`ToUpper`, counting letters ignoring case) | decided by teacher 2026-12-08: `ToLower/ToUpper` IN; `Split`, `Math.Floor/Ceiling` OUT. Reused in B13 (`SameWord`, `Capitalize`, `IsPalindrome`), B16 (letter frequency, case-insensitive anagram), B19 (`switch (cmd.ToLower())`), B25 |
| B06 | الدوال الرياضية و Random | `Math.PI Max Min Abs Pow Sqrt Round`; `Random.Next(n)`, `Next(a,b)`, `NextDouble` | |
| B07 | الشروط ★ | bool, relational/logical ops (`&& \|\| !`), `if`, `if/else`, `else if`, nesting, truth tables, `==` with double pitfall | |
| B08 | مسائل رياضية بالشروط | Pythagoras, `ax²+bx+c` (discriminant), leap year, triangle types … | "during if/else and Math" |
| B09 | حلقة for ★ | forward/backward, step `+=2/+=3`, double-step, nested counting | |
| B10 | حلقة while و break ★ | sentinel/input loops, `break`, infinite-loop danger, loop-until-valid | |
| B11 | خوارزميات كلاسيكية بالحلقات ★ | counter, accumulator, min/max, **digit extraction**, Fibonacci (loop), Armstrong, prime, perfect, GCD, reverse number | |
| B12 | جدول التتبّع ★★ | building a trace table for loops/arrays/digits. **Cross-cutting: every lesson from B09 on uses trace tables.** Dedicated lesson = technique + 6–8 exam-style traces | appears in nearly every exam Q1 |
| B13 | الدوال الخارجية (static methods) ★ | 4 kinds: `void` no-params / `void` params / return no-params / return params; call-by-value; helper methods | |
| B14 | مصفوفات أحادية البعد ★ | `int[] double[] string[] char[] bool[]`, create/init, `Length`, traversal with `for` **and `foreach`**, input/print | `foreach` in scope (basic & DS) |
| B15 | خوارزميات على المصفوفات ★ | sum/avg, max/min (+index), **linear search (in scope)**, count-if, reverse, copy, shift, compare, "is sorted?" | manual loops only — no `Array.*` helpers. Optional B18X extension: split an array into two contiguous halves, based on "יסודות" lesson 24 |
| B16 | مصفوفة العدّ (index array) ★ | array whose *indices are the values* of another array: grades histogram, frequency, mode | material.MD calls it "indices arrays" |
| B17 | حلقة داخل حلقة ★ | nested loops: patterns, multiplication table, pairs, counting executions, trace of nested loops, `break` in the inner loop, pairs in a 1D array | **moved before sorting & 2D (2026-12-09)**: bubble sort (B18) and 2D arrays (B20) both need it. 2D-array/bubble slides in it are marked «نظرة مسبقة» |
| B18 | الفرز والبحث | **Bubble sort (core)**. *Advanced section:* **binary search, insertion sort, merge** (mark these slides with `tag` «متقدّم») | decided by teacher |
| B19 | switch (متقدّم) | `switch/case/break/default` | advanced-but-in-basics; uses loops + static methods, so it stays after them |
| B20 | مصفوفات ثنائية البعد | `int[,] double[,] bool[,] string[,] char[,]`, `GetLength(0/1)`, row/col/diagonal ops | builds on nested loops (B17) |
| B21 | الفئات I: كائنات وصفات | class, private fields, `get/set` as methods (`GetX()` / `SetX(int)`), `new`, object diagrams | **no inheritance** |
| B22 | الفئات II: العمليات البنائية | ctors: default, with params, **copy ctor**, ctor calling another (`this(...)`), private vs public methods | |
| B23 | فئات مركّبة ★ | array of objects; class holding an array; class holding another class; static methods taking array of objects | the "complex" exam question |
| B24 | مونتي كارلو لحساب π | history story, area of irregular shape by random points, circle-in-square → π, code with `Random` | story must be told well |
| B25 | ورشة امتحان: نموذج 899371 | full past papers walkthrough: how to read, what to write, how points are given | |

## Track `ds` (paper 899271) — lesson IDs `D01…`

Prerequisite: all of `basics` (incl. classes & arrays). Unit4 API (`Stack<T> Queue<T> Node<T> BinNode<T>`) is in `docs/material.MD`;
`tools/verify/Unit4.cs` implements it so examples can be run.

| ID | Topic | Scope | Notes |
|---|---|---|---|
| D01 | الاستدعاء الذاتي (recursion) I | idea, base case, recursive call, call-stack diagram, **tracing** `f(n)` → `f(n-1)` | |
| D02 | الاستدعاء الذاتي II ★ | num of digits, sum of digits, `power(m,n)`, factorial, forward/backward ("הלוך-חזור") order, tail recursion, void vs returning | trace-heavy |
| D03 | الاستدعاء الذاتي III ★ | on arrays: sum, max, search, count, sorted, palindrome (two indices), binary search; **mutual** recursion (`Foo`↔`Goo`); Foo recursive + Goo calls it; recursion with conditions/loops/arrays | double recursion moved to D03B |
| D03B | فيبوناتشي وأكرمان (narrative lesson, **after D03**, `lesson:order` 3 = same as D03; file `d03b-…` sorts right after `d03-…` in `build_index.py`) | Fibonacci story (Liber Abaci, rabbits table), nature/human body (with accuracy caveats), golden ratio + Binet closed form and where `double` fails (n=71), recursive `Fib`, call trees Fib(4)/Fib(5)/Fib(10)=177 calls, repeated work, 2·Fib(n+1)−1 calls, memo/iterative (متقدّم), then Ackermann (values, growth, no simple formula, call counts, stack depth, Ack(1,2)/Ack(2,2) traces); 5 exam Qs. Teacher's flow; interactive ref: ahmad081177.github.io/recursion/visualize/fibonacci | ~90 min, can be split in two sessions |
| D04 | مقدّمة في الكفاءة (Big-O) | best/worst case, input size, O(1) O(log n) O(n) O(n²), intuitive only; exams ask "סיבוכיות זמן ריצה" | **Big-O is in scope** |
| D05 | الراصة Stack ★ | LIFO, API, `IsEmpty/Push/Pop/Top`, exception on empty, copy/reverse/palindrome/brackets | |
| D06 | الدور Queue ★ | FIFO, API, `IsEmpty/Insert/Remove/Head`, exception on empty, rotate trick (`q.Insert(q.Remove())`), tracing queue loops (cf. exam 271/2025 Q2 `mmm`) | |
| D07 | الراصة والدور معًا ★ | moving between them, reversing, merging, "what does it do?" | |
| D08 | تنفيذ الراصة والدور بمصفوفة | interface (ADT) vs implementation; `ArrayStack`, teacher's `MyStack<T>` with growth; naive vs circular `ArrayQueue`; queue from two stacks; efficiency | syllabus ch.6, **array part only** (no Node) — closes the Stack/Queue unit |
| D08X | بنك تمارين: الراصة والدور | stack, queue, both, array/two-stack implementations | chain-based implementation exercises live in D12 |
| D09 | الحلقة Node والتوجيهات | **starts from zero**: what is a data structure → chain idea (drawings, no code) → build `IntNode` by hand (fields, ctors, Get/Set/HasNext) → references/`null`/two names (with IntNode) → `IntNode` vs `Node<T>` → Unit4 API → building chains by hand | syllabus ch.5; follows the teacher's `docs/mine/6-…Node.pdf` order |
| D10 | القائمة المترابطة I ★ | traverse, search, count, sum, last node, add at head/tail/after, remove | iterative **and** recursive |
| D11 | القائمة المترابطة II ★★ | exam-style: remove by value/count, insert sorted, split, merge, `Store/Game` style (271/2025 Q1) | diagrams with `lst →` arrow & `null` |
| D12 | تطبيق: الراصة والدور بسلسلة حلقات | recap D08 + Node; `ListStack` (top = head), `ListQueue` (head + tail), full efficiency comparison array vs chain | syllabus ch.6, **chain part** — an application of Node, not a return to the Stack/Queue unit |
| D12X | بنك تمارين: القوائم المترابطة | | |
| D13 | الأشجار البينارية I | terminology (root, leaf, level, path, sub-tree, left/right child…), `BinNode<T>` API, building a tree by hand | glossary terms essential |
| D14 | الأشجار البينارية II ★ | Pre/In/Post-order (recursive), DFS vs BFS (BFS = queue, iterative DFS = stack), expression tree | |
| D15 | خوارزميات على الأشجار ★★ | count nodes/leaves, sum, height, max, search, is-leaf, count at level, path existence | recursive thinking |
| D15X | بنك تمارين: الأشجار البينارية | | |
| — | ~~شجرة البحث البينارية (BST)~~ | **OUT OF SCOPE** (teacher: only Big-O from that group). Do not build; mention BST only if an exam question needs it | decided by teacher |
| D16 | ورشة امتحان: نموذج 899271 | full past papers: Ch.1 (recursion/lists/trees?) and Ch.2 patterns | |

> Exam chapter layout of 899271 is **not** “recursion / stack&queue / lists / trees” fixed per question — questions mix
> (e.g. a list question that uses a queue). Verify per paper by looking at it (see `exam-mining.md`).

## ⚠ Paper 899271 is a *track* paper (found in the 2026 paper, cover page; same layout in 2024/2025)
Cover page: "המסלול הוא אחד משלושת המסלולים האלה: **אלגוריתמים, מודלים חישוביים, תכנות מונחה עצמים**".
- **Chapter 1 (50 pts, 2 of 3 questions × 25)** = *data structures*, common to all tracks: recursion, Queue/Stack, linked lists (`Node<T>`), binary trees (`BinNode<T>`). **This is what the `ds` track covers** (it matches `docs/material.MD`).
- **Chapter 2 (50 pts)** = the student's chosen *specialization*. Seen in the papers: **graphs** (algorithms track, e.g. 2026 Q5 bipartite graph, `Path(G,L)` with queue/visited/parent arrays), **inheritance/OOP** (class hierarchies with `extends`/`override`/`virtual`/`base(`, UML-style arrows, e.g. 2026 Q10 Instrum/Bow/Wind/Perc/Musician/Orchestra), and a computational-models track.
- `docs/material.MD` does **not** list graphs, inheritance, or computational models, and says "no inheritance" for the basics ⇒ **Chapter-2 tracks are NOT built.** Open question for the teacher: which track(s) do the students take? (Would add lessons `D17+` for graphs/BFS-DFS-on-graphs and/or inheritance.) The "DFS and BFS" item in material.MD is treated as DFS/BFS on **binary trees** (D14).

## Scope guard-rails
- `material.MD` is the teacher's scope. A syllabus topic not in it ⇒ ask, don't silently add. (`?` rows.)
- **Allowed:** `foreach` (basic and DS tracks), `Substring`, **`string.ToLower()` / `ToUpper()`** (from B05 on), linear search; advanced: binary search, insertion/merge sort, `switch`, 2D arrays.
- **Not in scope:** `string.Split`, `Math.Floor/Ceiling` (teacher's decision); also not taught: `char.ToUpper(c)`-style static char helpers (use `Substring(0,1).ToUpper()` or `ToLower()` on the whole string instead). The ternary `? :` is not taught: write `if/else`.
- **Teacher's own material:** `docs/mine/Arrays-Advanced.pdf` ("Distinct": return a new array without repeats; three solutions: helper data structure (Queue), helper array, no helper; then compute the running time of each). Mirrored in B15 (helper-array and no-helper versions + step counts), B16 (counting-array version), B20 (`Flatten`/`ToGrid`/row duplicates), B17 (`CountDistinct` with a backward inner loop, `MinDiff`, `CountEqualPairs`). The Queue version belongs to D06/D07. Terminology used there: «عملية»، «مصفوفة مساعدة»، «مبنى معطيات»، «زمن التشغيل»، «بدون تكرار».
- **Note on the teacher's Solution 2 (helper array):** it calls `Contains(distinctArray, num)` over the whole helper array, whose unused cells are `0` — so a real `0` in the input is wrongly treated as already present and dropped (the sample array `{-8,13,2,0,5,-8,2,10,0}` loses its `0`). The lessons pass the used `size` to `Contains` instead.
- **Forbidden (teacher's decision): `List<T>` and the C# `Array` class helpers (`Array.Sort`, `Array.Reverse`, `Array.Copy`, …)** — students write the loops themselves. Also no inheritance/interfaces/LINQ.
- Language is **C#** only. A Java toggle is deferred (needs every example duplicated); build only if the teacher asks again.
- Naming: C# examples use `PascalCase` methods (`GetX`, `SetX`, `Remove`) like the C# column of the exams.
