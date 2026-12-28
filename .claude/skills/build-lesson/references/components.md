# Slide engine reference (`site/assets/slides.css` + `slides.js`)

No dependencies, no build step, works from `file://` and GitHub Pages. A lesson is **one HTML file** containing
`<section class="slide …">` elements; the engine wraps them in a 1280×720 stage scaled to the window.
Copy `assets/lesson-template.html` (it demonstrates everything) to `site/lessons/<track>/<id>-<slug>.html`
(`<track>` = `basics` | `ds`; `<id>` like `b07`, `d05`; file names start lowercase, ASCII, no spaces; `_*.html` is ignored by the index).

Paths inside a lesson (depth 2): `../../assets/slides.css`, `../../assets/manifest.js`, `../../assets/slides.js`. Keep **relative** paths — GitHub Pages serves project sites under `/<repo>/`.
The shared stylesheet keeps lesson decks fixed to the viewport, while the index and `?print` pages scroll normally.

## Controls (RTL deck: "forward" is LEFT)
`←` / Space / PageDown / Enter / click left half = next step or slide · `→` / Backspace / PageUp / click right half = back ·
`O` overview grid (red = overflow) · `F` fullscreen · `D` dark theme · `Home/End` · touch swipe · `#N` in URL = slide N.
The bottom bar's «الرئيسية» link returns to the lesson index, including from the overview.
URL flags: `?print` all slides stacked → browser Print → PDF/handout · `?check` runs the overflow check
(`console` line `OVERFLOW slides: …`, `window.__overflow` array).

## Slide kinds (class on `<section>`)
`slide` (default) · `slide title` (h1, `.sub`, `.meta .pill`) · `slide section` (`.num`, h2) · `slide exam` (amber, for Bagrut-style) · `slide recap` (green).
First element of a normal slide: `<h2>` title.

## Layout helpers
`.cols` (2 equal) · `.cols.c3` · `.cols.wide-l` / `.wide-r` (1.4 : 1 / 1 : 1.4 — in RTL the **first** child sits on the right) ·
`.center` (stacked, centered) · `.small .tiny .big .muted` · `.ltr` (isolate LTR text) · `.en` (inline English inside Arabic).

## Text components
- Term: `<span class="term">راصة<span class="en">Stack</span></span>`
- Inline code: `<code class="i">arr[i]</code>`
- Callouts: `<div class="callout [warn|bad|ok]"><b class="h">عنوان</b>نص</div>`
- Tag/pill: `<span class="tag">بجروت</span>` · source line: `<div class="src">…</div>`
- Output box: `<div class="out">8</div>` (shows an "Output ▸" label; use `white-space:pre` newlines for multi-line)
- Escape `<`, `>`, `&` in code and tables as `&lt; &gt; &amp;`.

## Code blocks
```html
<pre class="code [sm|xs] [lnum]" data-walk="1|2-3|5" data-caps="شرح الخطوة 1|شرح 2|شرح 3">
int a = 5;
...
</pre>
```
Auto syntax highlighting (C#/Java keywords, strings, numbers, comments, known types), auto-dedent.
- `lnum` shows line numbers (use when slides refer to "السطر 4").
- `data-walk="1|2-3|5"` = each **Next** highlights those lines (others dim). `data-caps` = a caption per step (same count, `|`-separated; optional).
- A plain `class="code"` with no `data-walk` is static.
- Highlight a line permanently: not supported — use `data-walk`.

## Trace tables
```html
<table class="trace">
  <tr><th>n</th><th>n &gt; 0</th><th>s</th></tr>      <!-- header row: has <th>, never a step -->
  <tr><td>123</td><td>true</td><td class="chg">3</td></tr>   <!-- each other <tr> = one Next press; .chg marks the changed cell -->
</table>
```
- Rows reveal one per step, current row highlighted. Add `data-static` to show everything (for fill-in tables).
- Fill-in worksheet for students: `<table class="trace fill" data-static>` with `<td class="blank"></td>` cells, then a `<details class="sol">`.
- Put code on one side (`.cols.wide-r`) and the table on the other.

## Data-structure macros (all rendered LTR, like the exam)
| Markup | Result |
|---|---|
| `<div data-array="5,3,8,1" data-name="arr" data-hl="2" data-dim="3" data-tags="0:i,2:j"></div>` | array with indices; `data-hl` highlight cells; `data-tags` labels above (`index:label`) |
| `<div data-stack="4,7,9" data-name="st" data-hl="2"></div>` | list **bottom → top**; `Top ▼` label |
| `<div data-queue="1,3,1,2" data-name="q" data-hl="0"></div>` | list **head first**; `Head`/`Tail` labels |
| `<div data-list="3>5>7" data-name="lst" data-hl="1"></div>` | linked list, named reference `lst`, ends with `null` |
| `<div data-tree="8(3(1,6),10(,14))" data-hl="6" data-order="pre"></div>` | binary tree: `v(left,right)`, empty child = nothing (`10(,14)` = only right child). `data-order="pre\|in\|post"` numbers the visit order. Values must be unique for `data-hl`. |
| `<div class="center"><div class="box"><small>age</small>16</div></div>` | memory box (variable) |
| `<div class="frame cur">f(3)</div>` inside `.callstack` | call-stack frames (newest on top) for recursion |
Macros are static pictures. To show a structure *changing* (push/pop, node removal, tree insert), use **one slide per
state**: duplicate the slide and change the `data-*` values. That is also how exam solutions draw them, and it avoids layout jumps.

## Flow diagram (process / pipeline)
```html
<div class="flow">
  <div class="st">الشيفرة المصدرية<small>Source code</small></div><div class="ar">←</div>
  <div class="st cur">المترجم<small>Compiler</small></div><div class="ar">←</div>
  <div class="st">برنامج تنفيذي</div>
</div>
```
RTL: first `.st` is on the right, arrows point left (reading direction). `.cur` highlights the current step. Add `fragment` to a `.st`/`.ar` pair to reveal progressively.

## Call-flow diagram (recursion: calls down, returns up)
```html
<div class="cflow">
  <div class="cn fragment">Sum(2)<small>n = 2</small></div>
  <div class="cg"><span class="fw fragment">يستدعي</span></div>
  <div class="cn fragment">Sum(1)<small>n = 1</small></div>
  <div class="cg"><span class="fw fragment">يستدعي</span></div>
  <div class="cn cur fragment">Sum(0)<small>return 0</small></div>
</div>
<div class="cflow">
  <div class="cn gh"></div><div class="cg"><span class="bw fragment">يعود 0</span></div>
  <div class="cn gh"></div><div class="cg"><span class="bw fragment">يعود 1</span></div>
  <div class="cn gh"></div>
</div>
```
Blue `.fw` gaps are the calls (arrow points down the stack). Orange `.bw` gaps are the returns (arrow points back up). The return row is a copy of the blocks, with each block replaced by an empty `.cn.gh` spacer, so each `.bw` label sits under its gap. `.cur` marks the base case. Keep it to about 5 blocks per row. Put the diagram on its own slide if it overflows a trace slide. See `d01-recursion-1.html` (Countdown) for a working example.

## Steps (progressive reveal)
`class="fragment"` on any element (`li`, `p`, `div`, `span`, `tr`, `.callout`, `.out`) → hidden until Next, space is reserved
(so layout doesn't jump). Order = document order. Walk steps and fragments interleave in document order.

## Quiz
```html
<div class="quiz" data-correct="2">
  <div class="q">ما قيمة <code class="i">10 % 3</code> ؟</div>
  <button class="opt">3</button><button class="opt">1</button><button class="opt">0</button>
  <div class="why callout ok">الشرح…</div>
</div>
```
Click marks right/wrong and reveals `.why`. Add `ltr` to a `button.opt` for code options.

## Solutions
`<details class="sol"><summary>الحل</summary> … </details>` (clicks don't advance the slide).

## Lesson metadata (required in `<head>`)
```html
<title>عنوان الدرس بالعربية</title>
<meta name="lesson:track" content="basics">   <!-- basics | ds -->
<meta name="lesson:order" content="7">
<meta name="lesson:id" content="B07">
<meta name="lesson:unit" content="basics-3">   <!-- unit id from UNITS in tools/build_index.py (track → unit → lesson) -->
<meta name="lesson:summary" content="جملة واحدة">
<meta name="lesson:minutes" content="45">
```
Then run `python tools/build_index.py` (rewrites `site/assets/manifest.js` with `window.UNITS` + `window.LESSONS`; the index page
groups lessons by unit (collapsible `<details class="unit">`, anchor `#unit-<id>`), and prev/next links follow `order`; the HUD's
☰ link returns to the lesson's unit). It warns if `lesson:unit` is missing/unknown or a unit's lessons are not contiguous.

## Adding a new reusable component
Edit `slides.css` / `slides.js` **once** (never per-lesson CSS/JS), document it here, and run the template + `?check` again.

## Layout lessons learned (from B01)
- `?check` opens every `<details>` before measuring, so a lesson passes only if it fits **with solutions expanded**. For exam slides put the
  question and the solution side by side: `<div class="cols"><pre class="code sm">…</pre><details class="sol">…</details></div>`.
- Slide children never shrink (`.slide>* {flex-shrink:0}`): an overfull slide overflows (flagged) instead of silently clipping code.
- Bidi: wrap **every** bare `C#`, expression, or identifier inside Arabic text in `<span class="en">` or `<code class="i">` — otherwise
  `C#` renders as `#C` and `8 - 3 = 5` is scrambled.
- Take screenshots **after ~500 ms** (fragments fade in over 250 ms).

## Engine additions after batch 1 (all lessons can use them)
- **Code never clips silently:** at runtime every `pre.code` shrinks its font until its longest line fits (min 14px). `?check`/`check_lessons.mjs`
  flags a slide only if it *still* clips, and now says **why** (`slide too tall by Npx`, `clipped sideways by Npx: code "…"`). Fix by giving the code
  the wider column (`.cols.wide-l` = first child wider, `.cols.wide-r` = second child wider; in RTL the first child is on the right), or splitting.
- **`.cols>*{min-width:0}`**: grid cells can shrink; a long line in one cell no longer squeezes the neighbouring cell to a sliver.
- **`.out` wraps** long lines (compiler errors) and keeps explicit newlines. Typed user input inside an output box: `<span class="in">5</span>`.
- **`data-walk` code inside `.cols`** is auto-wrapped so its caption does not become a third grid cell.
- **Sizes:** `pre.code` + `sm` (21px) / `xs` (18px) / `xxs` (16px). Trace tables: `table.trace.sm` (18px) / `.xs` (15px) — use these instead of inline `style=`.
- **Wide arrays:** `data-array` with >12 cells auto-shrinks (`.wide`), >20 cells more (`.xwide`).
- **Compact arrays/grids:** add `data-size="sm"` to `data-array` or `data-grid` when a traced slide is tight on height (smaller cells, same content).
- **2D grid macro:** `<div data-grid="1,2,3;4,5,6" data-hl="0:1,1:2" data-name="m"></div>` — rows separated by `;`, cells by `,`; `data-hl` = `row:col` pairs; row/column indices shown.
- Avoid inline `style=` in lessons; if you need a style twice, add a class to `slides.css` and document it here.
- **Pointer labels on linked lists / trees** (for traversal & manipulation states): `<div data-list="3>5>7" data-name="lst" data-tags="1:p,0:prev,3:p"></div>` — `data-tags="index:varName,…"`, shown as `↑ p` under that node; index == number of nodes puts the tag under `null`. Several tags on one node are joined (`p,q`).
  Trees: `<div data-tree="8(3(1,6),10(,14))" data-tags="8:tree,3:p"></div>` (tag keyed by the node *value*, values unique; drawn above-left of the node with ↘, like the exam's `tree` pointer) — e.g. the exam's root pointer `tree`.
- **Bidi gotcha:** `span.en` is fine for a single English word/identifier, but a *sequence of numbers or an expression* (`2 5 8`, `3 == 5`, `8 - 3 = 5`) inside Arabic text can render reversed — put those in `<code class="i">…</code>`. Avoid Arabic comments inside code blocks (write comments in English).

- **Difficulty badge (every exercise / exam-style / homework item title):** `<h2>… <span class="lvl l1">سهل</span></h2>`; classes `l1` سهل (easy), `l2` متوسط (medium), `l3` صعب (hard), `l4` تحدٍّ (very hard / challenge ★). For homework lists put the badge at the start of each item: `<li><span class="lvl l2">متوسط</span> …</li>`. Rating = how a typical Bagrut student fares: l1 = direct application of one idea from this lesson; l2 = two ideas or a trace of ~10 steps; l3 = exam-level (design + edge cases); l4 = beyond a typical exam / needs insight.

## Hebrew version (read before editing an existing lesson)
Every Arabic page in `site/` has a Hebrew twin in `site/he/` that is **generated** from it (never edit `site/he/` by hand).
After you change a page's Arabic text: `python tools/he/hei18n.py status` lists the segments that became pending; translate them
(see `i18n/he/README.md`) and run `python tools/he/hei18n.py build <page>`. New pages must load `assets/langmap.js` + `assets/lang.js`
in `<head>` (the template has them; `python tools/he/add_lang_tags.py` adds them to hand-made pages) — that is what powers the language switch.
Slide titles: a *solution* slide title starts with bare «حل…»; teaching slides use «الحل…» (the Hebrew twin relies on the same distinction: «פתרון» vs «הפתרון»).
