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
| basics-1 | B01–B04 البداية: البرنامج والمتغيّرات والعمليات | ds-1 | D01–D03 الاستدعاء الذاتي (Recursion) |
| basics-2 | B05–B06 النصوص والدوال الرياضية | ds-2 | D04, D05, D05X الكفاءة (Big-O) وتطبيقها: فيبوناتشي وأكرمان |
| basics-3 | B07, B08, B08X الشروط (if) | ds-3 | D06–D09, D09X الراصة والدور (incl. array implementation) |
| basics-4 | B09–B12, B12X الحلقات وجدول التتبّع | ds-4 | D10–D13, D13X سلسلة الحلقات Node (incl. chain implementation of Stack/Queue) |
| basics-5 | B13, B14 العمليات الخارجية (static methods) وتطبيقها: مونتي كارلو | ds-5 | D14–D16, D16X الأشجار البينارية |
| basics-6 | B15–B19, B19X المصفوفات: الحلقات المتداخلة، الخوارزميات، التصنيف والبحث | ds-6 | D17 التحضير للامتحان |
| basics-7 | B20–B22 الفئات والكائنات | ds-7 | D18–D24 المسار: البرمجة الموجّهة كائنات (الفصل الثاني) |
| basics-8 | B23, B24, B24X مواضيع متقدّمة: switch والمصفوفات الثنائية | | |
| basics-9 | B25, B25X, B26 التحضير للامتحان (+ خوارزميات على النصوص) | | |

**Renumbering of 2026-12-27** (old → new; older reviews and commits use the old codes):
B24→B14 (Monte Carlo), B14→B15, B17→B16 (nested loops), B15→B17, B16→B18, B18/B18X→B19/B19X, B21–B23→B20–B22,
B19→B23 (switch), B20/B20X→B24/B24X. D03B→D05, D04X→D05X, D05…D16→D06…D17. New lessons: B26, D18–D24 (OOP track).
(Earlier renumbering of 2026-12-09 is superseded by this one.)

## Track `basics` (paper 899371) — lesson IDs `B01…`

Each lesson ≈ 45 min ≈ 14–24 slides (**hard limit 26 slides per deck**). Order matters: later lessons assume earlier ones.
`★` = high exam frequency, give extra examples + exam-style slides. Items marked `?` are in the *syllabus* but NOT in `material.MD` — **ask the teacher before including**.
Every lesson has a homework sheet `site/homework/<code>-homework.html`; bank decks (`…X`) have none.

| ID | Topic (AR title) | Scope (from material.MD unless marked) | Notes |
|---|---|---|---|
| B01 | مقدّمة: الخوارزميات وأول برنامج | algorithm in words, program, `class`/`Main`, compile/run, `Console.WriteLine`, syntax/runtime/logic errors | keep light & motivating (syllabus ch.1) |
| B02 | المتغيّرات وأنماط المعطيات | `int double char string bool`, declaration, assignment, ranges, int↔double conversion, integer division trap | |
| B03 | العمليات الحسابية والعوامل | `+ - * / %`, `++ -- += -= *= /=`, precedence & parentheses, `%` and `/` uses (even/odd, last digit, remove last digit) | |
| B04 | الإدخال والإخراج | `Write`, `WriteLine`, `ReadLine`, parsing (`int.Parse`/`Convert`), string concat and `$"…"` interpolation | |
| B05 | السلاسل النصية (string) | `Length`, `s[i]`, `IndexOf`, `LastIndexOf`, `Contains`, loop over a string; **`Substring` in scope (advanced part of the lesson)**; **`ToLower()` / `ToUpper()` in scope** (case-insensitive compare, normalising input, capitalise first letter with `Substring`+`ToUpper`, counting letters ignoring case) | decided by teacher 2026-12-08: `ToLower/ToUpper` IN; `Split`, `Math.Floor/Ceiling` OUT. Reused in B13 (`SameWord`, `Capitalize`, `IsPalindrome`), B18 (letter frequency, case-insensitive anagram), B23 (`switch (cmd.ToLower())`), B25, B26 |
| B06 | الدوال الرياضية و Random | `Math.PI Max Min Abs Pow Sqrt Round`; `Random.Next(n)`, `Next(a,b)`, `NextDouble` | |
| B07 | الشروط: bool و if ★ | bool, relational/logical ops (`&& \|\| !`), `if`, `if/else`, `else if`, nesting, truth tables, `==` with double pitfall | |
| B08 | مسائل رياضية بالشروط | Pythagoras, `ax²+bx+c` (discriminant), leap year, triangle types … | "during if/else and Math" |
| B08X | بنك تمارين (B01–B08) | variables, operations, strings, conditions | closes basics-3 |
| B09 | حلقة التكرار for ★ | forward/backward, step `+=2/+=3`, double-step, nested counting | |
| B10 | حلقة while و break ★ | sentinel/input loops, `break`, infinite-loop danger, loop-until-valid | |
| B11 | خوارزميات كلاسيكية بالحلقات ★ | counter, accumulator, min/max, **digit extraction**, Fibonacci (loop), Armstrong, prime, perfect, GCD, reverse number | |
| B12 | جدول التتبّع ★★ | building a trace table for loops/arrays/digits. **Cross-cutting: every lesson from B09 on uses trace tables.** Dedicated lesson = technique + 6–8 exam-style traces | appears in nearly every exam Q1 |
| B12X | بنك تمارين: الحلقات وخوارزميات الأرقام | | closes basics-4 |
| B13 | العمليات الخارجية (static methods) ★ | 4 kinds: `void` no-params / `void` params / return no-params / return params; call-by-value; helper methods | |
| B14 | طريقة مونتي كارلو: حساب π والمساحات | history story, area of irregular shape by random points, circle-in-square → π, code with `Random` | story must be told well; an application of static methods + loops + `Random` (was B24) |
| B15 | المصفوفات أحادية البعد ★ | `int[] double[] string[] char[] bool[]`, create/init, `Length`, traversal with `for` **and `foreach`**, input/print | `foreach` in scope (basic & DS) |
| B16 | حلقة تكرار داخل حلقة تكرار ★ | nested loops: patterns, multiplication table, pairs, counting executions, trace of nested loops, `break` in the inner loop, pairs in a 1D array | right after 1D arrays, **before** array algorithms, sorting and 2D (they need it). 2D-array/bubble slides in it are marked «نظرة مسبقة» |
| B17 | خوارزميات على المصفوفات ★ | sum/avg, max/min (+index), **linear search (in scope)**, count-if, reverse, copy, shift, compare, "is sorted?", "Distinct" | manual loops only — no `Array.*` helpers |
| B18 | مصفوفة العدّ (مصفوفة المؤشّرات) ★ | array whose *indices are the values* of another array: grades histogram, frequency, mode | material.MD calls it "indices arrays" |
| B19 | التصنيف والبحث: تصنيف الفقاعات | **Bubble sort (core)**. *Advanced section:* **binary search, insertion sort, merge** (mark these slides with `tag` «متقدّم») | decided by teacher |
| B19X | بنك تمارين: العمليات والمصفوفات والتصنيف والبحث | | closes basics-6 |
| B20 | الفئات I: كائنات وصفات | class, private fields, `get/set` as methods (`GetX()` / `SetX(int)`), `new`, object diagrams | **no inheritance** in the basics track |
| B21 | الفئات II: العمليات البنائية | ctors: default, with params, **copy ctor**, ctor calling another (`this(...)`), private vs public methods | |
| B22 | فئات مركّبة ★ | array of objects; class holding an array; class holding another class; static methods taking array of objects | the "complex" exam question |
| B23 | تعليمة switch (متقدّم) | `switch/case/break/default` | advanced-but-in-basics; uses loops + static methods, so it stays after them (was B19) |
| B24 | المصفوفات ثنائية البعد | `int[,] double[,] bool[,] string[,] char[,]`, `GetLength(0/1)`, row/col/diagonal ops | builds on nested loops (B16) (was B20) |
| B24X | بنك تمارين: switch والمصفوفات الثنائية والحلقات المتداخلة | | closes basics-8 |
| B25 | ورشة امتحان: نموذج 899371 | full past papers walkthrough: how to read, what to write, how points are given | |
| B25X | بنك تمارين: الفئات والعمليات البنائية والمحاكاة وأسئلة بنمط الامتحان | | |
| B26 | خوارزميات على النصوص ومصفوفات النصوص | string algorithms and arrays of strings (reuses B05, B15, B17) | added 2026-12-27 |

## Track `ds` (paper 899271) — lesson IDs `D01…`

Prerequisite: all of `basics` (incl. classes & arrays). Unit4 API (`Stack<T> Queue<T> Node<T> BinNode<T>`) is in `docs/material.MD`;
`tools/verify/Unit4.cs` implements it so examples can be run.

| ID | Topic | Scope | Notes |
|---|---|---|---|
| D01 | الاستدعاء الذاتي (recursion) I | idea, base case, recursive call, call-stack diagram, **tracing** `f(n)` → `f(n-1)` | |
| D02 | الاستدعاء الذاتي II ★ | num of digits, sum of digits, `power(m,n)`, factorial, forward/backward ("הלוך-חזור") order, tail recursion, void vs returning | trace-heavy |
| D03 | الاستدعاء الذاتي III ★ | on arrays: sum, max, search, count, sorted, palindrome (two indices), binary search; **mutual** recursion (`Foo`↔`Goo`); Foo recursive + Goo calls it; recursion with conditions/loops/arrays | double recursion moved to D05 |
| D04 | مقدّمة في الكفاءة (Big-O) | best/worst case, input size, O(1) O(log n) O(n) O(n²), intuitive only; exams ask "סיבוכיות זמן ריצה" | **Big-O is in scope** |
| D05 | فيبوناتشي وأكرمان (narrative lesson, was D03B) | Fibonacci story (Liber Abaci, rabbits table), nature/human body (with accuracy caveats), golden ratio + Binet closed form and where `double` fails (n=71), recursive `Fib`, call trees Fib(4)/Fib(5)/Fib(10)=177 calls, repeated work, 2·Fib(n+1)−1 calls, memo/iterative (متقدّم), then Ackermann (values, growth, no simple formula, call counts, stack depth, Ack(1,2)/Ack(2,2) traces); 5 exam Qs. Teacher's flow; interactive ref: ahmad081177.github.io/recursion/visualize/fibonacci | ~90 min, can be split in two sessions; applies D01–D04 |
| D05X | بنك تمارين: التراجع والتعقيد (Big-O) | recursion + Big-O (was D04X) | closes ds-2 |
| D06 | الراصة Stack ★ | LIFO, API, `IsEmpty/Push/Pop/Top`, exception on empty, copy/reverse/palindrome/brackets | |
| D07 | الدور Queue ★ | FIFO, API, `IsEmpty/Insert/Remove/Head`, exception on empty, rotate trick (`q.Insert(q.Remove())`), tracing queue loops (cf. exam 271/2025 Q2 `mmm`) | |
| D08 | الراصة والدور معًا ★ | moving between them, reversing, merging, "what does it do?" | |
| D09 | تنفيذ الراصة والدور بمصفوفة | interface (ADT) vs implementation; `ArrayStack`, teacher's `MyStack<T>` with growth; naive vs circular `ArrayQueue`; queue from two stacks; efficiency | syllabus ch.6, **array part only** (no Node) — closes the Stack/Queue unit |
| D09X | بنك تمارين: الراصة والدور | stack, queue, both, array/two-stack implementations | chain-based implementation exercises live in D13 |
| D10 | الحلقة Node والتوجيهات | **starts from zero**: what is a data structure → chain idea (drawings, no code) → build `IntNode` by hand (fields, ctors, Get/Set/HasNext) → references/`null`/two names (with IntNode) → `IntNode` vs `Node<T>` → Unit4 API → building chains by hand | syllabus ch.5; follows the teacher's `docs/mine/6-…Node.pdf` order |
| D11 | القائمة المترابطة I ★ | traverse, search, count, sum, last node, add at head/tail/after, remove | iterative **and** recursive |
| D12 | القائمة المترابطة II: حذف وإدراج (بأسلوب الامتحان) ★★ | exam-style: remove by value/count, insert sorted, split, merge, `Store/Game` style (271/2025 Q1) | diagrams with `lst →` arrow & `null` |
| D13 | تطبيق: الراصة والدور بسلسلة حلقات | recap D09 + Node; `ListStack` (top = head), `ListQueue` (head + tail), full efficiency comparison array vs chain | syllabus ch.6, **chain part** — an application of Node, not a return to the Stack/Queue unit |
| D13X | بنك تمارين: القوائم المترابطة | | closes ds-4 |
| D14 | الأشجار البينارية I: المصطلحات والبناء | terminology (root, leaf, level, path, sub-tree, left/right child…), `BinNode<T>` API, building a tree by hand | glossary terms essential |
| D15 | الأشجار البينارية II ★ | Pre/In/Post-order (recursive), DFS vs BFS (BFS = queue, iterative DFS = stack), expression tree | |
| D16 | خوارزميات على الأشجار ★★ | count nodes/leaves, sum, height, max, search, is-leaf, count at level, path existence | recursive thinking |
| D16X | بنك تمارين: الأشجار البينارية (D14–D16) | | closes ds-5 |
| — | ~~شجرة البحث البينارية (BST)~~ | **OUT OF SCOPE** (teacher: only Big-O from that group). Do not build; mention BST only if an exam question needs it | decided by teacher |
| D17 | ورشة امتحان: نموذج 899271 | full past papers: Ch.1 (recursion/lists/trees?) and Ch.2 patterns | closes ds-6 |
| D18–D24 | المسار: البرمجة الموجّهة كائنات (unit `ds-7`) | see the table below and `reviews/oop-track-brief.md` | decided by teacher 2026-12-27 |

> Exam chapter layout of 899271 is **not** “recursion / stack&queue / lists / trees” fixed per question — questions mix
> (e.g. a list question that uses a queue). Verify per paper by looking at it (see `exam-mining.md`).

## Paper 899271 is a *track* paper (found in the 2026 paper, cover page; same layout in 2024/2025)
Cover page: "المسار هو أحد المسارات الثلاثة: **الخوارزميات، النماذج الحسابية، البرمجة الموجّهة كائنات**".
- **Chapter 1 (50 pts, 2 of 3 questions × 25)** = *data structures*, common to all tracks: recursion, Queue/Stack, linked lists (`Node<T>`), binary trees (`BinNode<T>`). This is **D01–D17** (it matches `docs/material.MD`).
- **Chapter 2 (50 pts)** = the student's chosen *specialization* (answer 2 of Q10–Q12, 25 each). Seen in the papers: **graphs** (algorithms track), **inheritance/OOP** (class hierarchies with `override`/`virtual`/`base(`), and a computational-models track.
- **Decided by the teacher on 2026-12-27:** the students take the **OOP track** ⇒ lessons **D18–D24** (unit `ds-7`). Graphs and computational models are **not built**. `docs/material.MD` still says "no inheritance" for the basics track — inheritance appears only here. The "DFS and BFS" item in material.MD is DFS/BFS on **binary trees** (D15).

### OOP track lessons (full plan, exam mapping and C# rules for traces: `reviews/oop-track-brief.md`)
| ID | Topic | Exam link |
|---|---|---|
| D18 | التوريث: فئة أساس وفئة وارثة (`: base(...)`, `protected`, is-a vs has-a, hierarchy diagrams) | Q10a, Q11a |
| D19 | إعادة التعريف: `virtual`/`override`, `base.Method()`, `override ToString()`, `static` counters | Q11a |
| D20 | نوع التوجيه ونوع الكائن: upcast/downcast, `is`, `InvalidCastException`, `Equals(object)` | Q11b |
| D21 | تتبّع تعدّد الأشكال: overload vs override, two-stage resolution rules | Q12 |
| D22 | تصميم هرمية من نصّ: container class with array of base references, `is` + cast | Q10 |
| D23 | من الفئة الوارثة إلى الأساس: infer base fields/headers/access modifiers; constructors + `ToString` for a given output | Q11a, Q11c |
| D24 | ورشة امتحان: الفصل الثاني (OOP) | all |

Constraints for D18–D24: no `abstract`, interfaces, `sealed`, method hiding (`new`), properties, LINQ, `List<T>`; fields `private`/`protected`; Get/Set as methods.
Verify every trace against the C# resolution rules in §4 of the brief; compile before teaching (`tools/verify/run.ps1`).

## Scope guard-rails
- `material.MD` is the teacher's scope. A syllabus topic not in it ⇒ ask, don't silently add. (`?` rows.)
- **Allowed:** `foreach` (basic and DS tracks), `Substring`, **`string.ToLower()` / `ToUpper()`** (from B05 on), linear search; advanced: binary search, insertion/merge sort, `switch`, 2D arrays.
- **Not in scope:** `string.Split`, `Math.Floor/Ceiling` (teacher's decision); also not taught: `char.ToUpper(c)`-style static char helpers (use `Substring(0,1).ToUpper()` or `ToLower()` on the whole string instead). The ternary `? :` is not taught: write `if/else`.
- **Teacher's own material:** `docs/mine/Arrays-Advanced.pdf` ("Distinct": return a new array without repeats; three solutions: helper data structure (Queue), helper array, no helper; then compute the running time of each). Mirrored in B17 (helper-array and no-helper versions + step counts), B18 (counting-array version), B24 (`Flatten`/`ToGrid`/row duplicates), B16 (`CountDistinct` with a backward inner loop, `MinDiff`, `CountEqualPairs`). The Queue version belongs to D07/D08. Terminology used there: «عملية»، «مصفوفة مساعدة»، «مبنى معطيات»، «زمن التشغيل»، «بدون تكرار».
- **Note on the teacher's Solution 2 (helper array):** it calls `Contains(distinctArray, num)` over the whole helper array, whose unused cells are `0` — so a real `0` in the input is wrongly treated as already present and dropped (the sample array `{-8,13,2,0,5,-8,2,10,0}` loses its `0`). The lessons pass the used `size` to `Contains` instead.
- **Forbidden (teacher's decision): `List<T>` and the C# `Array` class helpers (`Array.Sort`, `Array.Reverse`, `Array.Copy`, …)** — students write the loops themselves. Also no interfaces/LINQ; inheritance only in the OOP track (D18–D24).
- Language is **C#** only. A Java toggle is deferred (needs every example duplicated); build only if the teacher asks again.
- Naming: C# examples use `PascalCase` methods (`GetX`, `SetX`, `Remove`) like the C# column of the exams.
