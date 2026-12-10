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

Lessons are grouped into units on the index page: each lesson declares
`<meta name="lesson:unit" content="…">`, and the unit list lives in
`UNITS` inside `tools/build_index.py`.

## Tasks for later

- [x] Group related lessons by topic in the navigation: track → unit → lessons
  (e.g. recursion D01–D03B, Node and linked lists D09–D12, trees D13–D15).
  Note: the reorder renamed some files, so old lesson URLs changed.
- [x] Stack/queue implementations (old D11) split into
  [D08](site/lessons/ds/d08-stack-queue-arrays.html) (arrays, before Node) and
  [D12](site/lessons/ds/d12-stack-queue-nodes.html) (nodes, after linked lists).
- [ ] Improve introductions and prerequisite order:
  - [x] Introduce Node from scratch in [D09](site/lessons/ds/d09-node.html):
    data structures, chain of nodes, building `IntNode`, then `Node<T>`.
  - [x] Nested loops moved before sorting and 2D arrays
    ([B17](site/lessons/basics/b17-nested-loops.html)).
  - [ ] Review the first introductions of `Stack<T>`, `Queue<T>`, and
    `BinNode<T>` in [D05](site/lessons/ds/d05-stack.html),
    [D06](site/lessons/ds/d06-queue.html), and
    [D13](site/lessons/ds/d13-binary-trees-1.html). Clarify the supplied
    classes/library and how to use them; D13 already introduces tree-node
    structure and operations.
  - [ ] Revisit the advanced loop examples in
    [B05](site/lessons/basics/b05-strings.html): they preview `if` and `for`
    before their dedicated lessons (B07 and B09). They are labelled as previews.
  - [x] Scan all lessons for references to later lessons; remaining ones are
    explicitly marked as previews («نظرة مسبقة» / «سنتعلّمه لاحقًا»).