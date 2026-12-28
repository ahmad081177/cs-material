// Headless lesson checker — safe to run in parallel (own static server on a random port, own browser).
//
//   node tools/check_lessons.mjs site/lessons/basics/b02-variables.html [more.html ...]   # overflow + console errors
//   node tools/check_lessons.mjs --shots 3,7,12 site/lessons/basics/b02-variables.html    # also screenshots of slides 3,7,12
//   node tools/check_lessons.mjs --all-he   (Hebrew lessons under site/he/lessons; or pass site/he/lessons/... paths)
//   node tools/check_lessons.mjs --all                                                      # every lesson under site/lessons
//
// Reports per lesson: slide count, overflowing slides (measured with ALL steps revealed and ALL <details> open),
// JS console errors, 404s. Exit code 1 if any problem. Screenshots go to .scratch/shots/<lesson>_sN.png — Read them!
// Screenshots show the slide with every step revealed and solutions open (what the teacher ends up showing).
import { chromium } from 'playwright-core';
import http from 'node:http';
import fs from 'node:fs';
import path from 'node:path';
import os from 'node:os';
import { fileURLToPath } from 'node:url';

const ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const SITE = path.join(ROOT, 'site');
const MIME = { '.html': 'text/html; charset=utf-8', '.css': 'text/css', '.js': 'text/javascript', '.png': 'image/png' };

let args = process.argv.slice(2), shots = [];
const si = args.indexOf('--shots');
if (si >= 0) {
  shots = String(args[si + 1] || '').split(',').map(Number);
  if (!shots.length || shots.some(n => !Number.isInteger(n) || n < 1)) { console.error('--shots needs slide NUMBERS, e.g. --shots 3,9,15 <lesson.html>  (got: ' + args[si + 1] + ')'); process.exit(2); }
  args.splice(si, 2);
}
let files = args.filter(a => !a.startsWith('--'));
if (args.includes('--all') || args.includes('--all-he')) {
  const sub = args.includes('--all-he') ? path.join('he', 'lessons') : 'lessons';   // --all-he = the generated Hebrew lessons
  const walk = d => fs.readdirSync(d, { withFileTypes: true }).flatMap(e => e.isDirectory() ? walk(path.join(d, e.name)) : [path.join(d, e.name)]);
  files = walk(path.join(SITE, sub)).filter(f => f.endsWith('.html') && !path.basename(f).startsWith('_'));
}
if (!files.length) { console.error('no lesson files given'); process.exit(2); }

const server = http.createServer((req, res) => {
  const p = path.join(SITE, decodeURIComponent(req.url.split('?')[0]));
  if (!p.startsWith(SITE) || !fs.existsSync(p) || fs.statSync(p).isDirectory()) { res.writeHead(404); return res.end(); }
  res.writeHead(200, { 'content-type': MIME[path.extname(p)] || 'application/octet-stream' });
  fs.createReadStream(p).pipe(res);
});
await new Promise(r => server.listen(0, '127.0.0.1', r));
const base = `http://127.0.0.1:${server.address().port}`;

const pwDir = path.join(os.homedir(), 'AppData', 'Local', 'ms-playwright');
const chromeDir = fs.existsSync(pwDir) ? fs.readdirSync(pwDir).filter(d => d.startsWith('chromium-')).sort().pop() : null;
let exe;
if (chromeDir) { const c = path.join(pwDir, chromeDir, 'chrome-win64', 'chrome.exe'); if (fs.existsSync(c)) exe = c; else { const c2 = path.join(pwDir, chromeDir, 'chrome-win', 'chrome.exe'); if (fs.existsSync(c2)) exe = c2; } }
const browser = await chromium.launch(exe ? { executablePath: exe } : {});
let bad = 0;
for (const f of files) {
  const rel = path.relative(SITE, path.resolve(f)).split(path.sep).join('/');
  const page = await browser.newPage({ viewport: { width: 1280, height: 746 } });
  const errors = [];
  page.on('pageerror', e => errors.push('JS: ' + e.message));
  page.on('console', m => { if (m.type() === 'error' && !/fonts\.g|favicon/.test(m.text() + m.location().url)) errors.push('console: ' + m.text().slice(0, 160)); });
  page.on('response', r => { if (r.status() >= 400 && !/fonts\.g|favicon/.test(r.url())) errors.push(`HTTP ${r.status()} ${r.url().replace(base, '')}`); });
  await page.goto(`${base}/${rel}?check`, { waitUntil: 'load' });
  await page.waitForTimeout(500);
  const info = await page.evaluate(() => ({ n: window.Deck ? Deck.count() : 0, overflow: window.__overflow || null, why: window.__why || {} }));
  const name = path.basename(f, '.html');
  let line = `${rel}: ${info.n} slides`;
  if (!info.n) { line += '  ❌ engine did not start'; bad++; }
  else if (info.overflow === null) { line += '  ❌ check did not run'; bad++; }
  else if (info.overflow.length) { line += `  ❌ OVERFLOW on slides ${info.overflow.join(',')}` + info.overflow.map(n => `\n     s${n}: ` + (info.why[n] || []).join(' | ')).join(''); bad++; }
  else line += '  ✅ no overflow';
  if (errors.length) { line += '\n   ' + [...new Set(errors)].join('\n   '); bad++; }
  console.log(line);
  if (shots.length && info.n) {
    fs.mkdirSync(path.join(ROOT, '.scratch', 'shots'), { recursive: true });
    for (const n of shots) {
      if (n < 1 || n > info.n) continue;
      await page.evaluate(n => {
        Deck.show(n - 1);
        const s = document.querySelector('.slide.active');
        s.querySelectorAll('.fragment').forEach(e => e.classList.add('shown'));
        s.querySelectorAll('table.trace tr.fragment').forEach(e => e.classList.add('shown'));
        s.querySelectorAll('details').forEach(d => d.open = true);
        // fast-forward code walks to the last group
        s.querySelectorAll('[data-walk]').forEach(p => { const g = p.dataset.walk.split('|').pop(); const nums = []; g.split(',').forEach(x => { const a = x.split('-').map(Number); for (let i = a[0]; i <= (a[1] || a[0]); i++) nums.push(i); }); p.querySelectorAll('.ln').forEach((l, i) => l.classList.toggle('hl', nums.includes(i + 1))); p.classList.add('dim'); });
      }, n);
      await page.waitForTimeout(450);
      const out = path.join(ROOT, '.scratch', 'shots', `${name}_s${n}.png`);
      await page.screenshot({ path: out });
      console.log('   shot ' + path.relative(ROOT, out));
    }
  }
  await page.close();
}
await browser.close(); server.close();
process.exit(bad ? 1 : 0);
