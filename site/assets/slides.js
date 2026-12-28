/* slides.js — dependency-free slide engine (RTL Arabic). See .claude/skills/build-lesson/references/components.md
   URL flags:  ?print  -> all slides stacked (Ctrl+P -> PDF)   ?check -> overflow check, result in console + window.__overflow
               ?core   -> core lesson only: skips slides whose <h2> has <span class="tag">متقدّم</span> or <section class="slide enrich">
               ?teacher-> all solutions (details.sol) start open; otherwise every solution is closed behind an «إظهار الحل» button
               Flags combine, e.g. ?core&print (core handout) or ?teacher&print (answer key). */
(function () {
  'use strict';
  var Q = new URLSearchParams(location.search);
  var $ = function (s, r) { return (r || document).querySelector(s); };
  var $$ = function (s, r) { return Array.prototype.slice.call((r || document).querySelectorAll(s)); };
  /* UI strings + the language-specific title patterns. Page language = <html lang>. Arabic is the default. */
  var LANG = document.documentElement.getAttribute('lang') === 'he' ? 'he' : 'ar';
  var T = {
    ar: { show: 'إظهار الحل ▾', hide: 'إخفاء الحل ▴', core: 'أساسي', coreT: 'الدرس الأساسي فقط (إخفاء الشرائح المتقدّمة)', tch: 'المعلّم', tchT: 'وضع المعلّم: كل الحلول مفتوحة',
          home: '☰ الرئيسية', homeAria: 'القائمة الرئيسية',
          adv: /متقد/, sol: /^\s*(حلول|حلّ?)(?![\u0621-\u0652])/, solOnly: /^\s*(ال)?حلّ?\s*:?\s*$/ },
    he: { show: 'הצג פתרון ▾', hide: 'הסתר פתרון ▴', core: 'בסיסי', coreT: 'השיעור הבסיסי בלבד (הסתרת שקופיות מתקדמות)', tch: 'מורה', tchT: 'מצב מורה: כל הפתרונות פתוחים',
          home: '☰ ראשי', homeAria: 'התפריט הראשי',
          adv: /מתקדם/, sol: /^\s*(?:פתרון|פתרונות)(?![\u05D0-\u05EA])/, solOnly: /^\s*(ה)?פתרון\s*:?\s*$/ }
  }[LANG];
  var esc = function (s) { return s.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;'); };
  var el = function (tag, cls, html) { var e = document.createElement(tag); if (cls) e.className = cls; if (html != null) e.innerHTML = html; return e; };

  /* ---------------- C# / Java syntax highlighting ---------------- */
  var KW = 'abstract as base bool break case catch char checked class const continue default delegate do double else enum event explicit extends extern false finally fixed float for foreach goto if implements implicit import in int interface internal is lock long namespace new null object operator out override package params private protected public readonly ref return sealed short sizeof static string struct super switch synchronized this throw true try typeof uint ulong unchecked unsafe ushort using var virtual void volatile while'.split(' ');
  var TY = 'Console Math Random String Stack Queue Node BinNode List Scanner System Integer Double Boolean Character Convert'.split(' ');
  var RE = /(\/\/[^\n]*|\/\*[\s\S]*?\*\/)|(\$?@?"(?:[^"\\\n]|\\.)*")|('(?:[^'\\\n]|\\.)')|(\b\d+(?:\.\d+)?[dDfFmM]?\b)|(\b[A-Za-z_]\w*\b)/g;
  function highlight(src) {
    var out = '', last = 0, m;
    function wrap(cls, text) {
      return text.split('\n').map(function (p) { return p ? '<span class="' + cls + '">' + esc(p) + '</span>' : ''; }).join('\n');
    }
    RE.lastIndex = 0;
    while ((m = RE.exec(src))) {
      out += esc(src.slice(last, m.index));
      var t = m[0];
      if (m[1]) out += wrap('c', t);
      else if (m[2] || m[3]) out += wrap('s', t);
      else if (m[4]) out += wrap('n', t);
      else if (KW.indexOf(t) >= 0) out += wrap('k', t);
      else if (TY.indexOf(t) >= 0 || /^[A-Z][a-z]+[A-Za-z]*$/.test(t) && src.charAt(m.index + t.length) !== '(') out += wrap('t', t);
      else out += esc(t);
      last = m.index + t.length;
    }
    return out + esc(src.slice(last));
  }
  function dedent(s) {
    var lines = s.replace(/\r/g, '').replace(/\t/g, '    ').split('\n');
    while (lines.length && !lines[0].trim()) lines.shift();
    while (lines.length && !lines[lines.length - 1].trim()) lines.pop();
    var ind = Math.min.apply(null, lines.filter(function (l) { return l.trim(); }).map(function (l) { return l.match(/^ */)[0].length; }));
    return lines.map(function (l) { return l.slice(isFinite(ind) ? ind : 0); });
  }
  function buildCode(pre) {
    var lines = dedent(pre.textContent);
    var html = highlight(lines.join('\n')).split('\n');
    pre.innerHTML = html.map(function (h, i) { return '<span class="ln" data-n="' + (i + 1) + '">' + (h || ' ') + '</span>'; }).join('');
  }
  function parseLines(spec) { // "1,3-5" -> [1,3,4,5]
    var r = [];
    spec.split(',').forEach(function (p) {
      var a = p.split('-').map(Number);
      if (a.length === 1 && a[0]) r.push(a[0]);
      else if (a.length === 2) for (var i = a[0]; i <= a[1]; i++) r.push(i);
    });
    return r;
  }
  function setHl(pre, nums) {
    $$('.ln', pre).forEach(function (l, i) { l.classList.toggle('hl', nums.indexOf(i + 1) >= 0); });
    pre.classList.toggle('dim', nums.length > 0);
  }

  /* ---------------- diagram macros ---------------- */
  var csv = function (s) { return s ? s.split(',').map(function (x) { return x.trim(); }) : []; };
  function macroArray(d) {
    var v = csv(d.dataset.array), hl = csv(d.dataset.hl), dim = csv(d.dataset.dim), tags = {};
    csv(d.dataset.tags).forEach(function (t) { var p = t.split(':'); tags[p[0]] = p[1]; });
    var h = d.dataset.name ? '<span class="name">' + esc(d.dataset.name) + '</span>' : '';
    h += '<div class="arr' + (v.length > 20 ? ' xwide' : v.length > 12 ? ' wide' : '') + '">' + v.map(function (x, i) {
      return '<div class="cell' + (hl.indexOf(String(i)) >= 0 ? ' hl' : '') + (dim.indexOf(String(i)) >= 0 ? ' dim' : '') + '"><div class="tg">' + (tags[i] || '') + '</div><div class="v">' + esc(x) + '</div><div class="i">' + i + '</div></div>';
    }).join('') + '</div>';
    d.classList.add('viz'); d.classList.toggle('sm', d.dataset.size === 'sm'); d.innerHTML = h;
  }
  function macroGrid(d) { // data-grid="1,2,3;4,5,6" data-hl="0:1,1:2" (row:col) data-name="m"
    var rows = d.dataset.grid.split(';').map(csv), hl = csv(d.dataset.hl), nc = Math.max.apply(null, rows.map(function (r) { return r.length; }));
    var h = d.dataset.name ? '<span class="name">' + esc(d.dataset.name) + '</span>' : '';
    h += '<table class="grid2d"><tr><th></th>' + rows[0].map(function (_, c) { return '<th>' + c + '</th>'; }).join('') + '</tr>' + rows.map(function (r, i) {
      return '<tr><th>' + i + '</th>' + r.map(function (x, c) { return '<td' + (hl.indexOf(i + ':' + c) >= 0 ? ' class="hl"' : '') + '>' + esc(x) + '</td>'; }).join('') + '</tr>';
    }).join('') + '</table>';
    d.classList.add('viz'); d.classList.toggle('sm', d.dataset.size === 'sm'); d.innerHTML = h; d.style.alignItems = 'center';
  }
  function macroStack(d) { // bottom -> top
    var v = csv(d.dataset.stack), hl = csv(d.dataset.hl);
    var h = d.dataset.name ? '<span class="name">' + esc(d.dataset.name) + '</span>' : '';
    h += '<div class="stk' + (v.length ? '' : ' empty') + '">' + v.map(function (x, i) {
      return '<div class="v"' + (hl.indexOf(String(i)) >= 0 ? ' style="background:var(--code-hl)"' : '') + '>' + esc(x) + '</div>';
    }).join('') + (v.length ? '<div class="lbl">Top ▼</div>' : '') + '</div>';
    d.classList.add('viz'); d.innerHTML = h;
  }
  function macroQueue(d) { // head first
    var v = csv(d.dataset.queue), hl = csv(d.dataset.hl);
    var h = d.dataset.name ? '<span class="name">' + esc(d.dataset.name) + '</span>' : '';
    h += '<div class="qwrap"><div class="qlbl">' + (v.length === 1 ? '<span style="margin:0 auto">Head = Tail</span>' : '<span>Head</span><span>Tail</span>') + '</div><div class="qrow arr">' + (v.length ? v.map(function (x, i) {
      return '<div class="cell' + (hl.indexOf(String(i)) >= 0 ? ' hl' : '') + '"><div class="v">' + esc(x) + '</div></div>';
    }).join('') : '<div class="cell"><div class="v muted">∅</div></div>') + '</div></div>';
    d.classList.add('viz'); d.innerHTML = h;
  }
  function macroList(d) { // "3>5>7"; data-tags="1:p,2:prev,3:p" tag = pointer variable pointing at node index (index == length -> under null)
    var v = d.dataset.list ? d.dataset.list.split('>').map(function (x) { return x.trim(); }) : [], hl = csv(d.dataset.hl), tags = {};
    csv(d.dataset.tags).forEach(function (t) { var q = t.split(':'); tags[q[0]] = (tags[q[0]] ? tags[q[0]] + ',' : '') + q[1]; });
    var h = '<div class="lref"><b>' + esc(d.dataset.name || 'lst') + '</b><span>●</span></div>';
    h += '<div class="lst">' + v.map(function (x, i) {
      return '<div class="lcol"><div class="lnode' + (hl.indexOf(String(i)) >= 0 ? ' hl' : '') + '"><div class="v">' + esc(x) + '</div><div class="p">●</div></div><div class="ltag">' + (tags[i] ? '↑ ' + esc(tags[i]) : '') + '</div></div><div class="larr">→</div>';
    }).join('') + '<div class="lcol"><span class="lnull">null</span><div class="ltag">' + (tags[v.length] ? '↑ ' + esc(tags[v.length]) : '') + '</div></div></div>';
    d.classList.add('viz'); d.innerHTML = h; d.style.alignItems = 'flex-start';
  }
  function macroTree(d) { // "8(3(1,6),10(,14))"
    var s = d.dataset.tree.replace(/\s/g, ''), p = 0;
    function node() {
      var st = p; while (p < s.length && '(),'.indexOf(s[p]) < 0) p++;
      var v = s.slice(st, p); if (!v) return null;
      var n = { v: v, l: null, r: null };
      if (s[p] === '(') { p++; n.l = node(); if (s[p] === ',') { p++; n.r = node(); } p++; }
      return n;
    }
    var root = node(), xs = 0, maxD = 0, nodes = [];
    (function lay(n, dep) { if (!n) return; lay(n.l, dep + 1); n.x = xs++; n.y = dep; maxD = Math.max(maxD, dep); nodes.push(n); lay(n.r, dep + 1); })(root, 0);
    var hl = csv(d.dataset.hl), order = d.dataset.order, seq = [], treeTags = {};
    csv(d.dataset.tags).forEach(function (t) { var q = t.split(':'); treeTags[q[0]] = q[1]; });
    if (order) (function walk(n) { if (!n) return; if (order === 'pre') seq.push(n); walk(n.l); if (order === 'in') seq.push(n); walk(n.r); if (order === 'post') seq.push(n); })(root);
    var W = 70, H = 84, w = xs * W, h = (maxD + 1) * H, svg = '';
    nodes.forEach(function (n) {
      [n.l, n.r].forEach(function (c) { if (c) svg += '<line class="ed" x1="' + (n.x * W + W / 2) + '" y1="' + (n.y * H + 30) + '" x2="' + (c.x * W + W / 2) + '" y2="' + (c.y * H + 30) + '"/>'; });
    });
    nodes.forEach(function (n) {
      var cx = n.x * W + W / 2, cy = n.y * H + 30, k = seq.indexOf(n);
      var tg = treeTags[n.v];
      svg += '<g class="nd' + (hl.indexOf(n.v) >= 0 ? ' hl' : '') + '"><circle cx="' + cx + '" cy="' + cy + '" r="26"/><text x="' + cx + '" y="' + cy + '">' + esc(n.v) + '</text>' + (k >= 0 ? '<text class="ord" x="' + (cx + 30) + '" y="' + (cy - 26) + '">' + (k + 1) + '</text>' : '') + (tg ? '<text class="ord tg" x="' + (cx - 34) + '" y="' + (cy - 30) + '">' + esc(tg) + ' ↘</text>' : '') + '</g>';
    });
    d.classList.add('treebox', 'viz');
    d.innerHTML = '<svg width="' + w + '" height="' + h + '" viewBox="0 0 ' + w + ' ' + h + '">' + svg + '</svg>';
  }

  /* ---------------- quiz ---------------- */
  function initQuiz(q) {
    var c = parseInt(q.dataset.correct, 10), opts = $$('button.opt', q);
    opts.forEach(function (b, i) {
      b.addEventListener('click', function () {
        if (q.classList.contains('done')) return;
        b.classList.add(i + 1 === c ? 'right' : 'wrong');
        if (i + 1 !== c) opts[c - 1].classList.add('right');
        q.classList.add('done');
      });
    });
  }

  /* ---------------- deck ---------------- */
  var slides = [], idx = 0, steps = [], si = 0, stage;
  function buildSteps(slide) {
    var list = [];
    $$('.fragment, [data-walk]', slide).forEach(function (n) {
      if (n.hasAttribute('data-walk')) {
        var groups = n.dataset.walk.split('|'), caps = (n.dataset.caps || '').split('|'), cap = null;
        if (n.dataset.caps) {
          if (n.parentNode.classList.contains('cols')) { var w = el('div'); n.parentNode.insertBefore(w, n); w.appendChild(n); }
          cap = el('div', 'walkcap', ''); n.insertAdjacentElement('afterend', cap);
        }
        groups.forEach(function (g, gi) {
          list.push({
            on: function () { setHl(n, parseLines(g)); if (cap) cap.textContent = caps[gi] || ''; },
            off: function () { setHl(n, gi ? parseLines(groups[gi - 1]) : []); if (cap) cap.textContent = gi ? (caps[gi - 1] || '') : ''; }
          });
        });
      } else {
        list.push({
          on: function () {
            n.classList.add('shown');
            if (n.tagName === 'TR') { $$('tr.cur', n.parentNode).forEach(function (r) { r.classList.remove('cur'); }); n.classList.add('cur'); }
          },
          off: function () {
            n.classList.remove('shown');
            if (n.tagName === 'TR') { n.classList.remove('cur'); var prev = $$('tr.fragment.shown', n.parentNode).pop(); if (prev) prev.classList.add('cur'); }
          }
        });
      }
    });
    return list;
  }
  function resetSteps() { for (var i = steps.length - 1; i >= 0; i--) steps[i].off(); si = 0; }
  function finishSteps() { resetSteps(); steps.forEach(function (s) { s.on(); }); si = steps.length; }
  function show(i, atEnd) {
    i = Math.max(0, Math.min(slides.length - 1, i));
    slides.forEach(function (s, k) { s.classList.toggle('active', k === i); });
    idx = i; steps = slides[i]._steps; atEnd ? finishSteps() : resetSteps();
    history.replaceState(null, '', '#' + (i + 1));
    var pct = slides.length > 1 ? i / (slides.length - 1) * 100 : 100;
    $('.hud .bar i').style.width = pct + '%';
    $('.hud .cnt').textContent = (i + 1) + ' / ' + slides.length;
    flagOverflow(slides[i]);
  }
  function next() { if (si < steps.length) steps[si++].on(); else if (idx < slides.length - 1) show(idx + 1); }
  function prev() { if (si > 0) steps[--si].off(); else if (idx > 0) show(idx - 1, true); }
  // Code/output boxes never clip: shrink the font until the longest line fits (min 14px). Needs the slide to be visible.
  function fitBlocks(s) {
    $$('pre.code,.out', s).forEach(function (e) {
      e.style.fontSize = '';
      var fs = parseFloat(getComputedStyle(e).fontSize);
      while (e.scrollWidth > e.clientWidth + 2 && fs > 14) { fs -= 1; e.style.fontSize = fs + 'px'; }
    });
  }
  function flagOverflow(s) {
    var was = s.classList.contains('active');
    if (!was) s.classList.add('active');
    fitBlocks(s);
    var why = [];
    if (s.scrollHeight > s.clientHeight + 2) why.push('slide too tall by ' + (s.scrollHeight - s.clientHeight) + 'px');
    if (s.scrollWidth > s.clientWidth + 2) why.push('slide too wide');
    $$('pre.code,.out', s).forEach(function (e) {
      if (e.scrollWidth > e.clientWidth + 2) why.push('clipped sideways by ' + (e.scrollWidth - e.clientWidth) + 'px: ' + (e.tagName === 'PRE' ? 'code' : 'output') + ' "' + e.textContent.trim().split('\n')[0].slice(0, 40) + '"');
    });
    s._why = why;
    s.classList.toggle('overflow', why.length > 0);
    if (!was) s.classList.remove('active');
    return why.length > 0;
  }
  function fit() {
    var sc = Math.min(innerWidth / 1280, (innerHeight - 26) / 720);
    document.documentElement.style.setProperty('--s', sc);
  }
  function overview(on) {
    var g = $('.grid');
    if (on === undefined) on = !document.body.classList.contains('overview');
    if (on) {
      g.innerHTML = '';
      slides.forEach(function (s, i) {
        var h = $('h1,h2', s), t = el('div', 'th' + (s.classList.contains('overflow') ? ' over' : ''), '<b>' + (i + 1) + '</b>' + (h ? esc(h.textContent) : '…'));
        t.onclick = function () { overview(false); show(i); };
        g.appendChild(t);
      });
    }
    document.body.classList.toggle('overview', on);
  }

  function lessonNav() {
    var L = window.LESSONS || [], file = location.pathname.split('/').slice(-2).join('/'), i = -1;
    L.forEach(function (l, k) { if (l.file.split('/').slice(-2).join('/') === file) i = k; });
    var base = location.pathname.indexOf('/lessons/') >= 0 ? '../../' : './';
    var mk = function (l, txt, cls) { return l ? '<a class="lesson-link ' + cls + '" href="' + base + l.file + '">' + txt + '</a>' : ''; };
    var same = L.filter(function (l) { return i >= 0 && l.track === L[i].track; }), j = i >= 0 ? same.indexOf(L[i]) : -1;
    return {
      prev: j > 0 ? mk(same[j - 1], '→ ' + esc(same[j - 1].title), 'previous') : '',
      next: j >= 0 && j < same.length - 1 ? mk(same[j + 1], esc(same[j + 1].title) + ' ←', 'next') : '',
      home: '<a class="home-link" href="' + base + 'index.html' + (i >= 0 && L[i].unit ? '#unit-' + L[i].unit : '') + '" aria-label="' + T.homeAria + '">' + T.home + '</a>'
    };
  }

  function init() {
    if (Q.has('print')) document.body.classList.add('print');
    var core = Q.has('core'), teacher = Q.has('teacher');
    var sects = $$('section.slide');
    if (core) sects = sects.filter(function (s) {
      var h = s.querySelector('h2'), tg = h && h.querySelector('.tag');
      var adv = s.classList.contains('enrich') || !!(tg && T.adv.test(h.textContent));
      if (adv) s.parentNode.removeChild(s);
      return !adv;
    });
    initSolutions(teacher);
    var deck = el('div', 'deck'); stage = el('div', 'stage');
    sects.forEach(function (s) { stage.appendChild(s); });
    deck.appendChild(stage); document.body.appendChild(deck);

    $$('pre.code').forEach(buildCode);
    $$('[data-array]').forEach(macroArray); $$('[data-grid]').forEach(macroGrid); $$('[data-stack]').forEach(macroStack);
    $$('[data-queue]').forEach(macroQueue); $$('[data-list]').forEach(macroList);
    $$('[data-tree]').forEach(macroTree); $$('.quiz').forEach(initQuiz);
    $$('table.trace').forEach(function (t) { // convenience: every body row after the header is a step
      if (t.dataset.static == null && !t.closest('details.sol.auto')) $$('tr', t).forEach(function (r) { if (!r.querySelector('th')) r.classList.add('fragment'); });
    });

    var nav = lessonNav();
    var hud = el('div', 'hud', nav.home + nav.prev + '<span class="ttl">' + esc(document.title) + '</span><div class="bar"><i></i></div><span class="cnt"></span>' + nav.next +
      '<a data-lang-switch class="mode lang"></a><button data-a="core" class="mode' + (core ? ' on' : '') + '" title="' + T.coreT + '">' + T.core + '</button>' +
      '<button data-a="tch" class="mode' + (teacher ? ' on' : '') + '" title="' + T.tchT + '">' + T.tch + '</button>' +
      '<button data-a="ov" title="O">▦</button><button data-a="fs" title="F">⛶</button><button data-a="th" title="D">◐</button>');
    document.body.appendChild(hud);
    if (window.LangSwitch) window.LangSwitch.wire(hud);
    document.body.appendChild(el('div', 'grid'));
    hud.addEventListener('click', function (e) {
      var a = e.target.dataset && e.target.dataset.a;
      if (a === 'ov') overview(); if (a === 'th') toggleTheme();
      if (a === 'core') toggleFlag('core'); if (a === 'tch') toggleFlag('teacher');
      if (a === 'fs') (document.fullscreenElement ? document.exitFullscreen() : document.documentElement.requestFullscreen());
    });

    slides = sects; slides.forEach(function (s) { s._steps = buildSteps(s); });
    fit(); addEventListener('resize', fit);

    var fromHash = parseInt(location.hash.slice(1), 10);
    show(fromHash ? fromHash - 1 : 0);
    if (Q.has('print')) slides.forEach(function (s) { s.classList.add('active'); s._steps.forEach(function (x) { x.on(); }); fitBlocks(s); });

    if (Q.has('check')) {
      window.__overflow = [];
      slides.forEach(function (s, i) {
        s.classList.add('active'); s._steps.forEach(function (x) { x.on(); });
        var dts = $$('details', s); dts.forEach(function (d) { d.open = true; }); // worst case: solutions expanded
        if (flagOverflow(s)) { window.__overflow.push(i + 1); (window.__why = window.__why || {})[i + 1] = s._why; }
        dts.forEach(function (d) { d.open = teacher && d.classList.contains('sol'); });
        s.classList.remove('active');
      });
      show(fromHash ? fromHash - 1 : 0);
      console[window.__overflow.length ? 'warn' : 'log']('OVERFLOW slides: ' + (window.__overflow.join(',') || 'none'));
    }
  }
  /* Solutions: closed by default (even if the HTML says <details open>), opened with a clear button.
     ?teacher opens them all. A summary that only says «الحل» is replaced by the button text. */
  function initSolutions(teacher) {
    // Solution slides (titles starting «حل» / «حلّ» / «حلول») whose content is not already inside details.sol:
    // wrap everything after the <h2> so it is hidden too. «حلقة»/«حلّلوا» do not match (no letter/diacritic may follow),
    // and «الحل…» titles are NOT matched on purpose: they are teaching slides («الحل: دور دائري», «الحل التراجعي»).
    $$('section.slide').forEach(function (s) {
      var h = s.querySelector(':scope > h2');
      if (!h || !T.sol.test(h.textContent) || s.querySelector('details.sol')) return;
      var d = el('details', 'sol auto'); d.appendChild(el('summary'));
      while (h.nextSibling) d.appendChild(h.nextSibling);
      $$('.fragment', d).forEach(function (f) { f.classList.remove('fragment'); }); // whole solution appears on click
      s.appendChild(d);
    });
    $$('details.sol').forEach(function (d) {
      d.open = teacher;
      var sm = d.querySelector(':scope > summary');
      if (!sm) { sm = el('summary'); d.insertBefore(sm, d.firstChild); }
      if (T.solOnly.test(sm.textContent)) sm.textContent = '';
      var b = el('span', 'sol-btn');
      sm.insertBefore(b, sm.firstChild);
      var label = function () { b.textContent = d.open ? T.hide : T.show; };
      label(); d.addEventListener('toggle', label);
    });
  }
  function toggleFlag(name) {
    var q = new URLSearchParams(location.search);
    if (q.has(name)) q.delete(name); else q.set(name, '');
    var s = q.toString().replace(/=(?=&|$)/g, '');
    location.href = location.pathname + (s ? '?' + s : ''); // drop #slide: numbering changes in core mode
  }
  function toggleTheme() {
    var d = document.documentElement; d.dataset.theme = d.dataset.theme === 'dark' ? '' : 'dark';
    try { localStorage.setItem('theme', d.dataset.theme); } catch (e) {}
  }
  try { var th = localStorage.getItem('theme'); if (th) document.documentElement.dataset.theme = th; } catch (e) {}

  addEventListener('keydown', function (e) {
    if (e.ctrlKey || e.metaKey || e.altKey) return;
    if (document.body.classList.contains('index')) return;
    var k = e.key;
    if ((k === 'Enter' || k === ' ') && e.target.closest('a,button,input,select,textarea,summary,[contenteditable="true"]')) return;
    // RTL deck: "forward" = ArrowLeft
    if (k === 'ArrowLeft' || k === 'PageDown' || k === ' ' || k === 'Enter') { e.preventDefault(); next(); }
    else if (k === 'ArrowRight' || k === 'PageUp' || k === 'Backspace') { e.preventDefault(); prev(); }
    else if (k === 'Home') show(0); else if (k === 'End') show(slides.length - 1, true);
    else if (k === 'o' || k === 'O' || k === 'Escape') overview(k === 'Escape' ? false : undefined);
    else if (k === 'f' || k === 'F') document.fullscreenElement ? document.exitFullscreen() : document.documentElement.requestFullscreen();
    else if (k === 'd' || k === 'D') toggleTheme();
  });
  var tx = null;
  addEventListener('touchstart', function (e) { tx = e.touches[0].clientX; }, { passive: true });
  addEventListener('touchend', function (e) {
    if (tx == null) return; var dx = e.changedTouches[0].clientX - tx; tx = null;
    if (Math.abs(dx) > 50) dx < 0 ? next() : prev();
  });
  addEventListener('click', function (e) {
    if (e.target.closest('a,button,.hud,.grid,.quiz,details,summary,pre,table')) return;
    if (document.body.classList.contains('index') || document.body.classList.contains('overview')) return;
    e.clientX < innerWidth / 2 ? next() : prev(); // left half = forward (RTL)
  });
  addEventListener('hashchange', function () { var n = parseInt(location.hash.slice(1), 10); if (n && n - 1 !== idx) show(n - 1); });

  window.Deck = { next: next, prev: prev, show: show, count: function () { return slides.length; } };
  if (!document.body.classList.contains('index')) {
    if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', init);
    else init();
  }
})();
