import fs from 'node:fs';
import path from 'node:path';
import { createRequire } from 'node:module';

const require = createRequire(import.meta.url);
const { chromium } = require('/Users/arakviel/.local/share/npm-global/lib/node_modules/playwright');

const BASE = 'http://127.0.0.1:8091';
const RAW = '/Users/arakviel/Work/kostyl.dev/tools/figures/cms/_raw/modern-cms/statamic-blueprints-templates';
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

// 1. Collection configuration: Courses (/cp/collections/courses/edit)
await page.goto(`${BASE}/cp/collections/courses/edit`, { waitUntil: 'networkidle' });
await wait(1500);
await page.screenshot({ path: path.join(RAW, '01-collection-courses-config.png') });
console.log('Saved 01-collection-courses-config.png');

// 2. Assets container (courses/) + open Focal Point editor on cms-cover.png!
await page.goto(`${BASE}/cp/assets/browse/assets/courses`, { waitUntil: 'networkidle' });
await wait(1500);
await page.screenshot({ path: path.join(RAW, '02a-assets-browser.png') });
// Click on cms-cover.png to open asset editor modal with Focal Point!
const imgItem = page.locator('text=cms-cover.png').first();
if (await imgItem.isVisible().catch(() => false)) {
  await imgItem.click();
  await wait(1400);
  // Click "Точка фокусування" / "Focal Point" button if present
  const fpBtn = page.locator('button:has-text("Фокус"), button:has-text("Focal"), button:has-text("фокус")').first();
  if (await fpBtn.isVisible().catch(() => false)) {
    await fpBtn.click();
    await wait(900);
  }
}
await page.screenshot({ path: path.join(RAW, '02-assets-focal-point.png') });
console.log('Saved 02-assets-focal-point.png');

// 3. Visual Blueprint Builder for Courses (/cp/collections/courses/blueprints/course)
await page.goto(`${BASE}/cp/collections/courses/blueprints/course`, { waitUntil: 'networkidle' });
await wait(1600);
await page.screenshot({ path: path.join(RAW, '03-blueprint-builder.png') });
console.log('Saved 03-blueprint-builder.png');

// 4. Fieldsets -> SEO (/cp/fieldsets/seo)
await page.goto(`${BASE}/cp/fieldsets/seo`, { waitUntil: 'networkidle' });
await wait(1500);
await page.screenshot({ path: path.join(RAW, '04-fieldsets-seo.png') });
console.log('Saved 04-fieldsets-seo.png');

// 5. Editing Course entry -> Curriculum (Bard) tab showing Callout & Code Block Sets!
await page.goto(`${BASE}/cp/collections/courses/entries/c0000001-0001-4001-8001-000000000001`, { waitUntil: 'networkidle' });
await wait(1600);
const bardTab = page.locator('button:has-text("Програма"), [role="tab"]:has-text("Програма")').first();
if (await bardTab.isVisible().catch(() => false)) {
  await bardTab.click();
  await wait(1000);
}
await page.screenshot({ path: path.join(RAW, '05-bard-editor-sets.png') });
console.log('Saved 05-bard-editor-sets.png');

// 6. Editing Home page -> Replicator Page Builder (Hero, Features, FAQ)!
await page.goto(`${BASE}/cp/collections/pages/entries/home`, { waitUntil: 'networkidle' });
await wait(1600);
await page.screenshot({ path: path.join(RAW, '06-replicator-landing.png') });
console.log('Saved 06-replicator-landing.png');

// 7. Live rendered Antlers catalog page (/courses) with Glide WebP images!
await page.goto(`${BASE}/courses`, { waitUntil: 'networkidle' });
await wait(1500);
await page.screenshot({ path: path.join(RAW, '07-live-courses-antlers.png') });
console.log('Saved 07-live-courses-antlers.png');

await browser.close();
console.log('ALL TOPIC 8 RAW SCREENSHOTS SAVED!');
