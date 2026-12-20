import path from 'node:path';
import { createRequire } from 'node:module';

const require = createRequire(import.meta.url);
const { chromium } = require('/Users/arakviel/.local/share/npm-global/lib/node_modules/playwright');

const GHOST_URL = 'http://localhost:2368';
const MAILPIT_URL = 'http://localhost:8025';
const RAW_DIR = '/Users/arakviel/Work/kostyl.dev/tools/figures/cms/_raw/modern-cms/ghost-architecture';

const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const browser = await chromium.launch({ headless: true });
const context = await browser.newContext({
  viewport: { width: 1440, height: 870 },
  deviceScaleFactor: 2,
});
const page = await context.newPage();

// Sign in
await page.goto(`${GHOST_URL}/ghost/#/signin`, { waitUntil: 'networkidle' });
await wait(1000);
if (page.url().includes('/signin')) {
  await page.fill('input[name="identification"]', 'admin@devpulse.local');
  await page.fill('input[name="password"]', 'DevPulse2026!Secure');
  await page.click('button[type="submit"]');
  await page.waitForURL((u) => !u.toString().includes('/signin'), { timeout: 20000 });
  await wait(2000);
}

// C. Koenig Editor with visible "/" card menu!
const postsRes = await page.evaluate(async () => {
  const r = await fetch('/ghost/api/admin/posts/?limit=10');
  return await r.json();
});
const mainPost = postsRes.posts.find((p) => p.slug === 'arhitektura-gibrydnyh-cms-ghost-6');
const draftPost = postsRes.posts.find((p) => p.status === 'draft');
console.log('Main post:', mainPost?.id, 'Draft post:', draftPost?.id);

await page.goto(`${GHOST_URL}/ghost/#/editor/post/${mainPost.id}`, { waitUntil: 'networkidle' });
await wait(2000);
// Click directly at end of first paragraph in viewport (x=720, y=385), press Enter, type "/"
await page.mouse.click(720, 385);
await wait(300);
await page.keyboard.press('End');
await page.keyboard.press('Enter');
await wait(400);
await page.keyboard.type('/');
await wait(1000);
await page.screenshot({ path: path.join(RAW_DIR, '04-koenig-editor-cards.png') });
await page.keyboard.press('Escape');
await page.keyboard.press('Backspace');
await page.keyboard.press('Backspace');
await wait(300);

// D. Staff -> click "Invited" tab so 3 Ukrainian invited roles are visible!
await page.goto(`${GHOST_URL}/ghost/#/settings/staff`, { waitUntil: 'networkidle' });
await wait(1500);
const invitedTab = page.locator('button:has-text("Invited")').first();
if (await invitedTab.isVisible().catch(() => false)) {
  await invitedTab.click();
  await wait(800);
}
await page.screenshot({ path: path.join(RAW_DIR, '07-ghost-staff-roles.png') });

// E. Publish Flow modal with "Publish" delivery options expanded
await page.goto(`${GHOST_URL}/ghost/#/editor/post/${draftPost.id}`, { waitUntil: 'networkidle' });
await wait(1500);
await page.locator('button[data-test-button="publish-flow"], button:has-text("Publish")').first().click();
await wait(1000);
// Click the delivery type row ("Publish") to expand Publish & email / Publish only / Email only
const pubTypeBtn = page.locator('[data-test-setting="publish-type"] button, button:has-text("Publish")').nth(1);
await page.locator('[data-test-setting="publish-type"]').first().click().catch(async () => {
  await pubTypeBtn.click().catch(() => {});
});
await wait(800);
await page.screenshot({ path: path.join(RAW_DIR, '09-ghost-publish-flow.png') });

// F. Trigger real Magic-Link email through Ghost Portal UI on frontend!
const readerPage = await context.newPage();
await readerPage.goto(`${GHOST_URL}/#/portal/signup`, { waitUntil: 'networkidle' });
await wait(2200);
const portalFrame = readerPage.frameLocator('iframe[title="portal-popup"]');
const nameInput = portalFrame.locator('input[name="name"], input[placeholder*="name" i], input[type="text"]').first();
const emailInput = portalFrame.locator('input[name="email"], input[type="email"]').first();
if (await emailInput.isVisible({ timeout: 5000 }).catch(() => false)) {
  if (await nameInput.isVisible().catch(() => false)) {
    await nameInput.fill('Тарас Мельник');
  }
  await emailInput.fill('taras.melnyk@devpulse.local');
  await portalFrame.locator('button[type="submit"]').first().click();
  await wait(2500);
  console.log('Portal signup submitted!');
} else {
  console.log('Portal iframe input not found');
}
await readerPage.close();

// G. Capture Mailpit showing the fresh Magic Link email + Staff Invites!
await page.goto(MAILPIT_URL, { waitUntil: 'networkidle' });
await wait(1200);
const mp = await fetch(`${MAILPIT_URL}/api/v1/messages`).then((r) => r.json());
console.log('Mailpit total:', mp.total, mp.messages?.map((m) => m.Subject));
const firstMsg = page.locator('a.message').first();
if (await firstMsg.isVisible().catch(() => false)) {
  await firstMsg.click();
  await wait(1200);
}
await page.screenshot({ path: path.join(RAW_DIR, '10-mailpit-magic-link.png') });

await browser.close();
console.log('POLISH DONE!');
