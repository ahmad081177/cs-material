const assert = require('node:assert/strict');
const fs = require('node:fs');
const os = require('node:os');
const path = require('node:path');
const { spawnSync } = require('node:child_process');
const test = require('node:test');
const vm = require('node:vm');

const root = path.resolve(__dirname, '../..');
const context = { window: {} };
vm.runInNewContext(fs.readFileSync(path.join(root, 'site/practice/questions.js'), 'utf8'), context);
const questions = context.window.BAGRUT_QUESTIONS;

test('question bank contains usable, unique questions in each track', () => {
  const ids = new Set();
  for (const q of questions) {
    assert.ok(q.id && q.title && q.topic && q.body);
    assert.ok(['basics', 'ds', 'oop'].includes(q.track));
    assert.ok(!ids.has(q.id), `duplicate question ${q.id}`);
    ids.add(q.id);
    assert.match(q.body, /<ol>/, `${q.id} needs multipart instructions`);
  }
  for (const track of ['basics', 'ds', 'oop'])
    assert.ok(questions.filter(q => q.track === track).length >= 20, `${track} needs a substantial bank`);
});

test('every question has a worked solution and exam-style multipart instructions', () => {
  for (const q of questions) {
    assert.ok(q.solution && q.solution.trim().length > 80, `${q.id} needs a worked solution`);
    assert.match(q.body, /<ol>/, `${q.id} needs multipart instructions`);
    assert.ok(!/توجيهة/.test(q.body + q.solution), `${q.id}: use the official term «توجيه»`);
  }
});

test('solution HTML is balanced', () => {
  for (const q of questions)
    for (const tag of ['pre', 'table', 'ol', 'ul', 'p', 'code'])
      for (const field of ['body', 'solution']) {
        const html = q[field] || '';
        const open = (html.match(new RegExp('<' + tag + '[ >]', 'g')) || []).length;
        const close = (html.match(new RegExp('</' + tag + '>', 'g')) || []).length;
        assert.equal(open, close, `${q.id}.${field}: unbalanced <${tag}>`);
      }
});

// Reference programs: the code shown in the questions/solutions and every value claimed in the traces were run for real.
// verified/oop/*x*.cs and *y.cs are the "this does not compile" claims: they must produce a compiler error.
const verifiedDir = path.join(__dirname, 'verified');
const programs = [
  ...['basics.cs', 'ds.cs'].map(f => path.join(verifiedDir, f)),
  ...fs.readdirSync(path.join(verifiedDir, 'oop')).map(f => path.join(verifiedDir, 'oop', f))
];
function run(file) {
  return new Promise(resolve => {
    const p = require('node:child_process').spawn('pwsh', ['-NoProfile', '-File', path.join(root, 'tools/verify/run.ps1'), file], { cwd: root });
    let out = '';
    p.stdout.on('data', d => out += d);
    p.stderr.on('data', d => out += d);
    p.on('close', () => resolve(out));
  });
}
test('reference programs compile and run; "does not compile" claims really fail', { timeout: 900000 }, async () => {
  const queue = programs.slice();
  const failures = [];
  await Promise.all(Array.from({ length: 4 }, async () => {
    for (let f; (f = queue.shift());) {
      const out = await run(f);
      const expectError = /oop[\\/].*(x\d?|y)\.cs$/i.test(f);
      const hasError = /error CS\d+/.test(out);
      if (expectError !== hasError) failures.push(`${path.basename(f)}: expected ${expectError ? 'a compile error' : 'a clean run'}\n${out.slice(0, 300)}`);
      if (!expectError && /Unhandled exception/i.test(out)) failures.push(`${path.basename(f)}: runtime exception\n${out.slice(0, 300)}`);
    }
  }));
  assert.deepEqual(failures, []);
});
