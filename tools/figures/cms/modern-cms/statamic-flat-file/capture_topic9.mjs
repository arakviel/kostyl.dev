import fs from 'node:fs';
import path from 'node:path';
import { createRequire } from 'node:module';

const require = createRequire(import.meta.url);
const { chromium } = require('/Users/arakviel/.local/share/npm-global/lib/node_modules/playwright');

const BASE = 'http://127.0.0.1:8091';
const RAW = '/Users/arakviel/Work/kostyl.dev/tools/figures/cms/_raw/modern-cms/statamic-flat-file';
fs.mkdirSync(RAW, { recursive: true });
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

for (let i = 0; i < 20; i++) {
  try { const r = await fetch(`${BASE}/cp/auth/login`); if (r.ok) break; } catch {}
  await wait(400);
}

const browser = await chromium.launch({ headless: true });
const context = await browser.newContext({
  viewport: { width: 1440, height: 870 },
  deviceScaleFactor: 2,
});
const page = await context.newPage();

// Sign in
await page.goto(`${BASE}/cp/auth/login`, { waitUntil: 'networkidle' });
await wait(700);
await page.fill('input[name="email"]', 'admin@it-academy.local');
await page.fill('input[name="password"]', 'Statamic2026!');
await page.click('button[type="submit"]');
await page.waitForURL((u) => !u.toString().includes('/auth/login'), { timeout: 20000 });
await wait(1200);

// 1. Dated Articles collection list (/cp/collections/articles)
await page.goto(`${BASE}/cp/collections/articles`, { waitUntil: 'networkidle' });
await wait(1400);
await page.screenshot({ path: path.join(RAW, '01-cp-articles-dated-list.png') });
console.log('Saved 01-cp-articles-dated-list.png');

// 2. Cache Manager (/cp/utilities/cache) showing Stache stores, Static Cache, Glide, App Cache!
await page.goto(`${BASE}/cp/utilities/cache`, { waitUntil: 'networkidle' });
await wait(1400);
await page.screenshot({ path: path.join(RAW, '02-cp-cache-manager-stache.png') });
console.log('Saved 02-cp-cache-manager-stache.png');

// 3. Revisions History on modern-cms Course entry!
await page.goto(`${BASE}/cp/collections/courses/entries/c0000001-0001-4001-8001-000000000001`, { waitUntil: 'networkidle' });
await wait(1500);
// Click "Історія версій" / "Revisions" / "Історія" button in sidebar
const revBtn = page.locator('button:has-text("Ревізії"), button:has-text("Історія"), button:has-text("Revisions"), button:has-text("Revision")').first();
if (await revBtn.isVisible().catch(() => false)) {
  await revBtn.click();
  await wait(1200);
}
await page.screenshot({ path: path.join(RAW, '03-cp-revisions-history.png') });
console.log('Saved 03-cp-revisions-history.png');

// 4. Utilities -> Git (/cp/utilities/git)
await page.goto(`${BASE}/cp/utilities/git`, { waitUntil: 'networkidle' });
await wait(1500);
await page.screenshot({ path: path.join(RAW, '04-cp-utilities-git.png') });
console.log('Saved 04-cp-utilities-git.png');

// 5. Forms -> Enrollment config (/cp/forms/enrollment/edit)
await page.goto(`${BASE}/cp/forms/enrollment/edit`, { waitUntil: 'networkidle' });
await wait(1400);
await page.screenshot({ path: path.join(RAW, '05-cp-form-config.png') });
console.log('Saved 05-cp-form-config.png');

// 6. Forms -> Enrollment Submissions list (/cp/forms/enrollment)
await page.goto(`${BASE}/cp/forms/enrollment`, { waitUntil: 'networkidle' });
await wait(1500);
await page.screenshot({ path: path.join(RAW, '06-cp-form-submissions.png') });
console.log('Saved 06-cp-form-submissions.png');

// 7. Live frontend Enrollment Form (/enroll)
await page.goto(`${BASE}/enroll`, { waitUntil: 'networkidle' });
await wait(1200);
await page.screenshot({ path: path.join(RAW, '07-live-enroll-form.png') });
console.log('Saved 07-live-enroll-form.png');

// 8. Utilities -> Search (/cp/utilities/search)
await page.goto(`${BASE}/cp/utilities/search`, { waitUntil: 'networkidle' });
await wait(1400);
await page.screenshot({ path: path.join(RAW, '08-cp-utilities-search.png') });
console.log('Saved 08-cp-utilities-search.png');

// 9. Live frontend Search results (/search?q=Laravel)
await page.goto(`${BASE}/search?q=Laravel`, { waitUntil: 'networkidle' });
await wait(1200);
await page.screenshot({ path: path.join(RAW, '09-live-search-results.png') });
console.log('Saved 09-live-search-results.png');

await browser.close();
console.log('ALL 9 TOPIC 9 RAW SCREENSHOTS SAVED!');
