# DS-track supplement (paper 899271, Chapter 1 — data structures) — read after `batch-brief.md`

## Scope (decided)
Track `ds`, lessons **D01–D16** in units (see `curriculum.md` → Units; BST is out of scope). Only what `docs/material.MD` lists: recursion, `Stack<T>`, `Queue<T>`, `Node<T>` (linked lists), `BinNode<T>` (binary trees), DFS/BFS (on **trees**), Big-O (intuitive). Chapter 2 of the real paper is a student-chosen specialization (graphs / inheritance-OOP / computational models) — **not built, do not teach**, but D16 may mention its existence in one slide so students know the paper structure.
Prerequisite: the whole `basics` track (methods, arrays, classes, constructors, `foreach`, object references) — build on it; **refer back by lesson ID** («كما رأينا في B13»).

## What the real Chapter 1 asks (observed in 2024–2026 papers — render pages to confirm yourself)
- **Chapter 1 = 50 pts: answer 2 of 3 questions × 25 pts** (sittings with a "B"/alternate session may differ — verify the one you cite).
- **Lists:** implement an operation on a chain given its interface and a before/after diagram, e.g. 2025 Q1 `Store`/`Game`: `Remove(int n, int pr)` — delete the first *n* nodes with price *pr* (return how many were removed), then `RemoveCheap(num)` reusing part (a) («אפשר להשתמש בפעולה שבסעיף א»). Diagram: variable name box (`lst`) with an arrow to the first node, nodes left→right, `null` at the end.
- **Queues:** trace a mystery `Mmm(Queue<int> q, int z)` that loops `while (q.Head() > 0)` rotating with `q.Insert(q.Remove())` using a trace table (columns: queue contents, num, y, conditions…) → *what does it return/do* → *time complexity* (2025 Q2). The queue is drawn with **Head on the left, Tail on the right**.
- **Trees (recursion!):** given `static int Foo(BinNode<int> tree)` with several `if`s and recursive calls: (1) **trace** it on a drawn tree and write what it returns "showing the trace", (2) **design a tree** with *k* nodes that makes it return the maximum / minimum possible value, (3) say what it returns for an arbitrary tree; or write a recursive method (e.g. `IsLeftK(BinNode<int> root, int k)` — "every root-to-leaf path has at most K left edges"); draw/design trees obeying a property (2025 Q3, 2026 Q3). Trees are drawn with arrows from parent to child and a pointer name (`tree`) above the root.
- Rules printed on the paper: you may use the methods of `Queue`, `Stack`, `BinNode`/`Node` without implementing them; **any other helper method must be implemented**. Java and C# versions of each question are printed (use the C# column).
- Style: `Foo/Goo/Mmm/What/Sod`-style mystery methods; (a)(b)(c) parts that reuse each other; "explain what it does in one sentence" (מטרת הפעולה); complexity as `O(n)`/`O(1)`/`O(n²)` with a short justification.

## Unit4 conventions (exact — see `docs/material.MD` and `tools/verify/Unit4.cs`)
`using Unit4.CollectionsLib;` in verification code (on slides show just the code). API names verbatim:
- `Stack<T>`: `Stack()`, `IsEmpty()`, `Push(v)`, `Pop()`, `Top()`, `ToString()` — `Top`/`Pop` on empty **throw**.
- `Queue<T>`: `Queue()`, `IsEmpty()`, `Insert(v)`, `Remove()`, `Head()`, `ToString()` — `Head`/`Remove` on empty **throw**.
- `Node<T>`: `Node(v)`, `Node(v, next)`, `GetValue()`, `GetNext()`, `SetValue(v)`, `SetNext(n)`, `HasNext()`, `ToString()`.
- `BinNode<T>`: `BinNode(v)`, `BinNode(left, v, right)`, `GetValue()`, `SetValue(v)`, `GetLeft()`, `GetRight()`, `SetLeft(n)`, `SetRight(n)`, `HasLeft()`, `HasRight()`, `ToString()`.
- **Not allowed in solutions:** `System.Collections` types, `List<T>`, arrays-as-stack shortcuts when the question says use Stack/Queue, LINQ. Generics: explain `Stack<int>` vs `Stack<string>` (syllabus ch.3 «גנריות»).
- The `ToString()` of Stack/Queue/Node chain in `tools/verify/Unit4.cs` is *our* format — don't claim it is the Ministry's; on slides draw structures with the macros instead of printing `ToString()`.

## Visual language (use consistently; macros in `components.md`)
- Stack: `data-stack` bottom→top with `Top ▼`. Queue: `data-queue` head first. List: `data-list` with `data-name="lst"` and **`data-tags="1:p,0:prev"`** pointer labels under nodes (index == length → under `null`). Tree: `data-tree` with `data-tags="8:tree"` (pointer above-left), `data-order="pre|in|post"` for visit order, `data-hl`.
- **Show change as a sequence of slides** (state 0, 1, 2 …) — one diagram per state; for pointer-manipulation lessons (insert/delete in a list) draw *every* intermediate state including the dangerous one (lost reference).
- **Recursion:** a call-stack picture (`.callstack` + `.frame`, newest on top) *and* a trace in the syllabus's own notation `f(n)` → `f(n-1)` (a table with columns: call, condition, action, returns). Show the "going down / coming back" phases for forward-backward («הלוך-חזור») recursion with two output columns.
- Also teach for every structure: the **empty** and **one-element** cases and the typical **exception/NullReference** (Pop on empty, `GetNext()` on last node → null, `GetValue()` of null).

## Content musts per topic (beyond the common bar)
- Every method/algorithm: **write it, run it, trace it, state its complexity** (Big-O with a one-line reason).
- Recursion lessons: each recursive example also shown iteratively when natural (digits, array sum, list traversal); base case first; what happens with a missing base case (verify `StackOverflowException` behaviour carefully — it kills the process; show it as a *described* result, do not run it unguarded).
- List lessons: iterative **and** recursive versions of traversal/search/count/sum; add at head/tail/after a node; delete first / middle / by value / by condition (the 2025 Q1 style); build from array; copy; reverse (tagged متقدّم); common bugs (losing the head, `null` dereference, off-by-one `p.GetNext().GetNext()`).
- Tree lessons: build by hand with `new BinNode<int>(left, v, right)` and by `SetLeft/SetRight`; recursion templates (`if (root == null) return …;`) vs the exam's `HasLeft/HasRight` style (leaf test) — teach both; count nodes/leaves/height/sum/max/search/level-count/path-exists/is-leaf/mirror-equal; the 2026-style `Foo` with four `if`s traced on several trees; DFS (pre/in/post) recursive; **BFS with a Queue** and iterative DFS with a Stack (traces with the queue/stack drawn at each step).
- Big-O (D04): counting basic steps; best/worst/average for linear vs binary search, loops, nested loops, recursion (fact O(n), fib naive exponential — intuition), `Queue` loop of the 2025 Q2 style: derive its complexity.
- Exam workshop (D16): paper structure incl. the track layout (Ch.1 vs Ch.2) and the allowed-methods rule; time budget; 4 full ORIGINAL mock questions (list, queue, tree-trace, tree-write) with (a)(b)(c) parts and model solutions, all compiled/run.
