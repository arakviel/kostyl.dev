import fs from 'node:fs';
import path from 'node:path';
import { createRequire } from 'node:module';

const require = createRequire(import.meta.url);
const { chromium } = require('/Users/arakviel/.local/share/npm-global/lib/node_modules/playwright');

const BASE = 'http://127.0.0.1:8091';
const RAW_DIR = '/Users/arakviel/Work/kostyl.dev/tools/figures/cms/_raw/modern-cms/statamic-intro';
fs.mkdirSync(RAW_DIR, { recursive: true });
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

for (let i = 0; i < 20; i++) {
  try {
    const r = await fetch(`${BASE}/cp/auth/login`);
    if (r.ok) break;
  } catch {}
  await wait(500);
}

const browser = await chromium.launch({ headless: true });
const context = await browser.newContext({
  viewport: { width: 1440, height: 870 },
  deviceScaleFactor: 2,
});
const page = await context.newPage();

// 1. Login screen (Ukrainian CP!)
await page.goto(`${BASE}/cp/auth/login`, { waitUntil: 'networkidle' });
await wait(1200);
await page.fill('input[name="email"], input[type="email"]', 'admin@it-academy.local');
await page.fill('input[name="password"], input[type="password"]', 'Statamic2026!');
await wait(400);
await page.screenshot({ path: path.join(RAW_DIR, '01-cp-login.png') });
console.log('Saved 01-cp-login.png');

// Submit login
await page.click('button[type="submit"]');
await page.waitForURL((u) => !u.toString().includes('/auth/login'), { timeout: 20000 });
await wait(1800);
console.log('Logged in URL:', page.url());

// 2. Dashboard
await page.goto(`${BASE}/cp/dashboard`, { waitUntil: 'networkidle' });
await wait(1500);
await page.screenshot({ path: path.join(RAW_DIR, '02-cp-dashboard.png') });
console.log('Saved 02-cp-dashboard.png');

// 3. Command Palette (Meta+K / Control+K)
await page.keyboard.press('Meta+k');
await wait(900);
await page.screenshot({ path: path.join(RAW_DIR, '03-cp-command-palette.png') });
console.log('Saved 03-cp-command-palette.png');
await page.keyboard.press('Escape');
await wait(400);

// 4. Utilities
await page.goto(`${BASE}/cp/utilities`, { waitUntil: 'networkidle' });
await wait(1400);
await page.screenshot({ path: path.join(RAW_DIR, '04-cp-utilities.png') });
console.log('Saved 04-cp-utilities.png');

// 5. Pages Collection Tree
await page.goto(`${BASE}/cp/collections/pages`, { waitUntil: 'networkidle' });
await wait(1500);
await page.screenshot({ path: path.join(RAW_DIR, '05-cp-pages-tree.png') });
console.log('Saved 05-cp-pages-tree.png');

// 6. Globals (site_settings)
await page.goto(`${BASE}/cp/globals/site_settings`, { waitUntil: 'networkidle' });
await wait(1500);
await page.screenshot({ path: path.join(RAW_DIR, '06-cp-globals-site-settings.png') });
console.log('Saved 06-cp-globals-site-settings.png');

// 7. Navigation Tree (main_nav)
await page.goto(`${BASE}/cp/navigation/main_nav`, { waitUntil: 'networkidle' });
await wait(1500);
await page.screenshot({ path: path.join(RAW_DIR, '07-cp-navigation-tree.png') });
console.log('Saved 07-cp-navigation-tree.png');

await browser.close();
console.log('ALL 7 STATAMIC 6 RAW SCREENSHOTS SAVED!');
