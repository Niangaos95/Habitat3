const { chromium } = require('playwright-core');
const assert = require('node:assert/strict');
const path = require('node:path');
const fs = require('node:fs');
const { pathToFileURL } = require('node:url');

async function test() {
  const output = path.join(__dirname, 'test-results');
  fs.mkdirSync(output, { recursive: true });
  const browser = await chromium.launch({
    channel: process.env.BROWSER_CHANNEL || 'chrome',
    headless: true,
    args: ['--enable-unsafe-swiftshader']
  });
  try {
    const page = await browser.newPage({ offline: true, viewport: { width: 1340, height: 800 } });
    page.setDefaultTimeout(15000);
    const errors = [], requests = [];
    page.on('pageerror', error => errors.push(error.message));
    page.on('request', request => {
      if (/^https?:/.test(request.url())) requests.push(request.url());
    });
    page.on('dialog', dialog => dialog.accept());
    await page.goto(pathToFileURL(path.join(__dirname, 'index.html')).href);
    await page.waitForFunction(() => typeof P !== 'undefined' && P.rooms.length && models.length);
    assert(await page.evaluate(() => validate(P)));
    await page.screenshot({ path: path.join(output, 'preview.png') });
    await page.click('#go');
    assert(await page.evaluate(() => walk));
    await page.keyboard.press('Tab');
    await page.keyboard.press('f');
    assert(await page.evaluate(() => !walk));

    await page.click('#clear');
    await page.mouse.move(280, 190);
    await page.mouse.down();
    await page.mouse.move(730, 555, { steps: 4 });
    await page.mouse.up();
    assert(await page.evaluate(() => P.rooms.length === 1));
    await page.click('#shelf button');
    await page.mouse.move(500, 355);
    await page.keyboard.press('r');
    await page.mouse.click(500, 355);
    assert(await page.evaluate(() => P.items[0].t === 1));
    await page.click('#save');
    await page.click('#undo');
    assert(await page.evaluate(() => P.items.length === 0));
    await page.click('#load');
    assert(await page.evaluate(() => P.items.length === 1));

    const file = path.join(output, 'design.json');
    const download = page.waitForEvent('download');
    await page.click('#export');
    await (await download).saveAs(file);
    await page.click('#demo');
    await page.setInputFiles('#file', file);
    await page.waitForFunction(() => P.items.length === 1);
    await page.reload();
    assert(await page.evaluate(() => P.items.length === 1 && P.items[0].t === 1));
    assert.deepEqual(errors, []);
    assert.deepEqual(requests, []);
    console.log('PASS: offline preview, walkthrough, building, rotation, undo, save, load, export, import and reload');
  } finally {
    await browser.close();
  }
}
test().catch(error => { console.error(error); process.exitCode = 1; });
