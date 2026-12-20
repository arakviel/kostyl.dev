import { createRequire } from 'node:module';
const require = createRequire(import.meta.url);
const { chromium } = require('playwright');
import fs from 'node:fs';
import path from 'node:path';

const BASE = 'http://127.0.0.1:1337';
const OUT = '/Users/arakviel/Work/kostyl.dev/tools/figures/cms/_raw/modern-cms/bonus-strapi';
fs.mkdirSync(OUT, { recursive: true });

async function getMeta() {
  const login = await fetch(`${BASE}/admin/login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ email: 'admin@technoblog.ua', password: 'Strapi2026!' }),
  }).then((r) => r.json());
  const token = login.data.token;

  const arts = await fetch(`${BASE}/api/articles?locale=uk`).then((r) => r.json());
  const leadDocId = arts.data[0].documentId;

  const rolesRes = await fetch(`${BASE}/users-permissions/roles`, {
    headers: { Authorization: `Bearer ${token}` },
  }).then((r) => r.json());
  const publicRole = rolesRes.roles.find((r) => r.type === 'public');

  return { token, leadDocId, publicRoleId: publicRole.id };
}

async function dismissPopups(page) {
  await page.waitForTimeout(500);
  // Close Strapi onboarding tour / guidance popups if present
  for (let i = 0; i < 3; i++) {
    const closeBtn = page.locator('button[aria-label*="Close" i], button:has-text("Skip"), button:has-text("Пропустити")').first();
    if (await closeBtn.isVisible().catch(() => false)) {
      await closeBtn.click({ force: true, timeout: 2000 }).catch(() => {});
      await page.waitForTimeout(400);
    } else {
      break;
    }
  }
}

async function main() {
  const { leadDocId, publicRoleId } = await getMeta();

  const browser = await chromium.launch({ headless: true });
  const context = await browser.newContext({
    viewport: { width: 1440, height: 870 },
    deviceScaleFactor: 2,
    locale: 'uk-UA',
  });
  const page = await context.newPage();

  // Set Ukrainian UI locale in localStorage before loading admin!
  await page.goto(`${BASE}/admin/auth/login`, { waitUntil: 'networkidle' });
  await page.evaluate(() => {
    localStorage.setItem('strapi-admin-language', 'uk');
  });
  await page.reload({ waitUntil: 'networkidle' });
  await page.waitForTimeout(800);

  await page.fill('input[name="email"]', 'admin@technoblog.ua');
  await page.fill('input[name="password"]', 'Strapi2026!');
  await page.click('button[type="submit"]');
  await page.waitForURL((u) => !u.pathname.includes('/auth/login'), { timeout: 20000 });
  await page.waitForLoadState('networkidle');
  await page.waitForTimeout(1500);

  // Switch user profile preferred language to Ukrainian if needed via localStorage + reload
  await page.evaluate(() => {
    localStorage.setItem('strapi-admin-language', 'uk');
  });
  await page.reload({ waitUntil: 'networkidle' });
  await page.waitForTimeout(1500);
  await dismissPopups(page);

  const shot = async (url, filename, afterNav) => {
    await page.goto(`${BASE}${url}`, { waitUntil: 'networkidle' });
    await page.waitForTimeout(1500);
    await dismissPopups(page);
    if (afterNav) await afterNav();
    await page.waitForTimeout(500);
    await page.screenshot({ path: path.join(OUT, filename) });
    console.log(`Captured ${filename}`);
  };

  // 01: Admin Home Dashboard (Ukrainian UI)
  await shot('/admin', '01-strapi-admin-home.png');

  // 02: Content-Type Builder -> Article (with Blocks + Dynamic Zone)
  await shot(
    '/admin/plugins/content-type-builder/content-types/api::article.article',
    '02-strapi-ctb-article-dynamic-zone.png'
  );

  // 03: Content Manager -> Articles list (Draft & Published + i18n locale uk)
  await shot(
    '/admin/content-manager/collection-types/api::article.article?plugins[i18n][locale]=uk',
    '03-strapi-content-manager-articles.png'
  );

  // 04: Article Editor (Blocks Editor + Draft/Published tabs + Locale switcher)
  await shot(
    `/admin/content-manager/collection-types/api::article.article/${leadDocId}?plugins[i18n][locale]=uk`,
    '04-strapi-article-editor-blocks-dz.png'
  );

  // 05: Same Article Editor scrolled down to Dynamic Zone components
  await shot(
    `/admin/content-manager/collection-types/api::article.article/${leadDocId}?plugins[i18n][locale]=uk`,
    '05-strapi-article-dynamic-zone-open.png',
    async () => {
      await page.evaluate(() => {
        window.scrollTo(0, 720);
        const main = document.querySelector('main');
        if (main) main.scrollTop = 720;
      });
      await page.waitForTimeout(500);
      // Expand first Dynamic Zone item if collapsed
      const dzAccordion = page.locator('button:has-text("Hero-банер"), button:has-text("Блок коду")').first();
      if (await dzAccordion.isVisible().catch(() => false)) {
        await dzAccordion.click({ timeout: 2000 }).catch(() => {});
        await page.waitForTimeout(400);
      }
    }
  );

  // 06: Media Library
  await shot('/admin/plugins/upload', '06-strapi-media-library.png');

  // 07: Settings -> API Tokens
  await shot('/admin/settings/api-tokens', '07-strapi-api-tokens.png');

  // 08: Settings -> Users & Permissions -> Public Role (expand Article permissions)
  await shot(
    `/admin/settings/users-permissions/roles/${publicRoleId}`,
    '08-strapi-users-permissions-public.png',
    async () => {
      const articleAcc = page.locator('button:has-text("Article")').first();
      if (await articleAcc.isVisible().catch(() => false)) {
        await articleAcc.click({ timeout: 2000 }).catch(() => {});
        await page.waitForTimeout(500);
      }
    }
  );

  await browser.close();
  console.log('ALL 8 STRAPI 5 SCREENSHOTS CAPTURED!');
}

main().catch((err) => {
  console.error(err);
  process.exit(1);
});
