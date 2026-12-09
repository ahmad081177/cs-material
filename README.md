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

## Tasks for later

- [ ] Group related lessons by topic in the navigation (or folders), for example
  recursion (D01–D03B), nodes and linked lists (D08–D10), and trees (D12–D14).
  Preserve existing lesson URLs if possible.
- [ ] Review where [D11](site/lessons/ds/d11-implementations.html) appears
  alongside the stack and queue lessons (D05–D07). It covers their
  implementations and uses linked-list concepts from D08–D10; make that
  dependency clear when grouping or reordering.
- [ ] Improve introductions and prerequisite order:
  - [ ] Introduce the `Node<T>` class in [D08](site/lessons/ds/d08-node.html)
    before using it: explain its fields, constructors, operations, and where the
    class comes from, with a simple example.
  - [ ] Review the first introductions of `Stack<T>`, `Queue<T>`, and
    `BinNode<T>` in [D05](site/lessons/ds/d05-stack.html),
    [D06](site/lessons/ds/d06-queue.html), and
    [D12](site/lessons/ds/d12-binary-trees-1.html). Clarify the supplied
    classes/library and how to use them; D12 already introduces tree-node
    structure and operations.
  - [ ] Revisit the advanced loop examples in
    [B05](site/lessons/basics/b05-strings.html): they preview `if` and `for`
    before their dedicated lessons (B07 and B09).
  - [ ] Check the remaining lessons for concepts used before they are introduced
    and add introductory material or make prerequisites explicit.