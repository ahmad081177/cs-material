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

Lessons were reordered and their codes renumbered so the index reads in teaching order.
**File names were NOT changed** (old links keep working), so a file name may not match its code:

| New code | File | Old code |
|---|---|---|
| B14 Monte Carlo | b14-monte-carlo-pi.html | B24 |
| B15 1D arrays | b15-arrays-1d.html | B14 |
| B16 nested loops | b16-nested-loops.html | B17 |
| B17 array algorithms | b17-array-algorithms.html | B15 |
| B18 counting arrays | b18-index-arrays.html | B16 |
| B19 / B19X sorting + bank | b18-…, b18x-… | B18 / B18X |
| B20–B22 classes | b21-…, b22-…, b23-… | B21–B23 |
| B23 switch | b23-switch.html | B19 |
| B24 / B24X 2D arrays + bank | b20-…, b20x-… | B20 / B20X |
| D05 Fibonacci & Ackermann | d05-fibonacci-ackermann.html | D03B |
| D05X recursion + Big-O bank | d05x-bank-recursion-bigo.html | D04X |
| D06 … D17 | d05-… … d16-… | D05 … D16 (each +1) |

B01–B13, B25, B25X, D01–D04 are unchanged. Renaming the files to match (with `git mv`) is a later task.
The notes in `.claude/skills/build-lesson/references/curriculum.md` still use the old codes.

## Tasks for later

- [ ] Rename lesson files to match the new codes (`git mv`), then update links.
- [ ] Update `curriculum.md` in the build-lesson skill to the new codes and order.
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