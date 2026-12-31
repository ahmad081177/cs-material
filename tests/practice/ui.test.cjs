const assert = require('node:assert/strict');
const fs = require('node:fs');
const http = require('node:http');
const os = require('node:os');
const path = require('node:path');
const test = require('node:test');
const { chromium } = require('../../tools/node_modules/playwright-core');

const site = path.resolve(__dirname, '../../site');

test('practice navigation, filters and layout work under a site subpath', async () => {
  const server = http.createServer((req, res) => {
    const url = new URL(req.url, 'http://localhost');
    if (!url.pathname.startsWith('/cs-material/')) {
      res.writeHead(404).end();
      return;
    }
    const file = path.resolve(site, '.' + decodeURIComponent(url.pathname.slice('/cs-material'.length)));
    if (!file.startsWith(site + path.sep) || !fs.existsSync(file) || !fs.statSync(file).isFile()) {
      res.writeHead(404).end();
      return;
    }
    const types = { '.html': 'text/html', '.js': 'application/javascript', '.css': 'text/css' };
    res.setHeader('content-type', types[path.extname(file)] || 'application/octet-stream');
    fs.createReadStream(file).pipe(res);
  });
  await new Promise(resolve => server.listen(0, '127.0.0.1', resolve));
  let browser;
  try {
    const pwDir = path.join(os.homedir(), 'AppData', 'Local', 'ms-playwright');
    const chromeDir = fs.existsSync(pwDir)
      ? fs.readdirSync(pwDir).filter(name => name.startsWith('chromium-')).sort().pop()
      : null;
    const candidates = chromeDir
      ? ['chrome-win64', 'chrome-win'].map(dir => path.join(pwDir, chromeDir, dir, 'chrome.exe'))
      : [];
    const executablePath = candidates.find(file => fs.existsSync(file));
    browser = await chromium.launch(executablePath ? { executablePath } : {});
    const page = await browser.newPage({ viewport: { width: 1280, height: 746 } });
    const errors = [];
    page.on('pageerror', error => errors.push(error.message));
    const base = `http://127.0.0.1:${server.address().port}/cs-material`;

    await page.goto(`${base}/index.html`);
    assert.equal(await page.locator('#practice').count(), 1);
    for (const track of ['basics', 'ds', 'oop']) {
      const href = await page.locator(`#practice a[href*="track=${track}"]`).getAttribute('href');
      await page.goto(new URL(href, `${base}/index.html`).href);
      assert.equal(await page.locator('#track-filter').inputValue(), track);
      assert.equal(await page.locator('.question-card').count(), 20);
      assert.match(await page.locator('#question-count').textContent(), /20.*60/);
      await page.goto(`${base}/index.html`);
    }

    await page.goto(`${base}/practice/index.html`);
    assert.equal(await page.locator('.question-card').count(), 60);
    await page.locator('#search-filter').fill('B16');
    assert.equal(await page.locator('.question-card').count(), 1);
    assert.equal(await page.locator('.question-card__id').textContent(), 'B16');
    await page.locator('#search-filter').fill('no-such-question-xyz');
    assert.equal(await page.locator('.question-card').count(), 0);
    assert.match(await page.locator('#questions').textContent(), /لا توجد/);
    await page.locator('#clear-filters').click();
    assert.equal(await page.locator('.question-card').count(), 60);
    await page.locator('#track-filter').selectOption('ds');
    const topic = await page.locator('#topic-filter option').nth(1).getAttribute('value');
    await page.locator('#topic-filter').selectOption(topic);
    const filtered = await page.locator('.question-card').count();
    assert.ok(filtered > 0 && filtered < 20);
    await page.setViewportSize({ width: 375, height: 800 });
    assert.ok(await page.evaluate(() => document.documentElement.scrollWidth <= window.innerWidth));
    await page.emulateMedia({ media: 'print' });
    assert.equal(await page.locator('.practice-controls').isVisible(), false);
    await page.emulateMedia({ media: 'screen' });

    await page.goto(`${base}/he/index.html`);
    const hebrewHref = await page.locator('#practice a[href*="track=oop"]').getAttribute('href');
    assert.match(await page.locator('#practice a[href*="track=oop"]').textContent(), /בערבית/);
    await page.goto(new URL(hebrewHref, `${base}/he/index.html`).href);
    assert.equal(await page.locator('#track-filter').inputValue(), 'oop');
    assert.equal(await page.locator('.question-card').count(), 20);
    assert.deepEqual(errors, []);
  } finally {
    if (browser) await browser.close();
    await new Promise(resolve => server.close(resolve));
  }
});
