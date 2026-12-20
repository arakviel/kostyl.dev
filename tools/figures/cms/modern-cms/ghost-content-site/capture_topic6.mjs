import fs from 'node:fs';
import path from 'node:path';
import crypto from 'node:crypto';
import { createRequire } from 'node:module';

const require = createRequire(import.meta.url);
const { chromium } = require('/Users/arakviel/.local/share/npm-global/lib/node_modules/playwright');

const GHOST_URL = 'http://localhost:2368';
const SAMPLE_DIR = '/Users/arakviel/Work/kostyl.dev/samples/cms/ghost';
const RAW_DIR = '/Users/arakviel/Work/kostyl.dev/tools/figures/cms/_raw/modern-cms/ghost-content-site';
fs.mkdirSync(RAW_DIR, { recursive: true });

const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const browser = await chromium.launch({ headless: true });
const context = await browser.newContext({
  viewport: { width: 1440, height: 870 },
  deviceScaleFactor: 2,
});
const page = await context.newPage();

// 1. Sign in
console.log('1. Signing in to Ghost 6.85...');
await page.goto(`${GHOST_URL}/ghost/#/signin`, { waitUntil: 'networkidle' });
await wait(1000);
if (page.url().includes('/signin')) {
  await page.fill('input[name="identification"]', 'admin@devpulse.local');
  await page.fill('input[name="password"]', 'DevPulse2026!Secure');
  await page.click('button[type="submit"]');
  await page.waitForURL((u) => !u.toString().includes('/signin'), { timeout: 20000 });
  await wait(1800);
}

// Helper for authenticated JSON Admin API
async function adminJson(endpoint, method = 'GET', body = null) {
  return await page.evaluate(async ({ endpoint, method, body }) => {
    const res = await fetch(`/ghost/api/admin/${endpoint}`, {
      method,
      headers: { 'Content-Type': 'application/json', 'X-Ghost-Version': 'v6.0' },
      body: body ? JSON.stringify(body) : undefined,
    });
    const text = await res.text();
    let json = null;
    try { json = JSON.parse(text); } catch {}
    return { status: res.status, json, text: text.slice(0, 300) };
  }, { endpoint, method, body });
}

// Helper for multipart file upload via browser FormData
async function adminUpload(endpoint, fieldName, filePath, mimeType) {
  const b64 = fs.readFileSync(filePath).toString('base64');
  const fileName = path.basename(filePath);
  return await page.evaluate(async ({ endpoint, fieldName, b64, fileName, mimeType }) => {
    const bin = Uint8Array.from(atob(b64), (c) => c.charCodeAt(0));
    const blob = new Blob([bin], { type: mimeType });
    const fd = new FormData();
    fd.append(fieldName, blob, fileName);
    const res = await fetch(`/ghost/api/admin/${endpoint}`, {
      method: 'POST',
      headers: { 'X-Ghost-Version': 'v6.0' },
      body: fd,
    });
    const text = await res.text();
    let json = null;
    try { json = JSON.parse(text); } catch {}
    return { status: res.status, json, text: text.slice(0, 300) };
  }, { endpoint, fieldName, b64, fileName, mimeType });
}

// 2. Seed navigation + About page + extra post for rich 3-column grid
console.log('2. Updating navigation and seeding About page...');
await adminJson('settings/', 'PUT', {
  settings: [
    {
      key: 'navigation',
      value: JSON.stringify([
        { label: 'Головна', url: '/' },
        { label: 'DevOps', url: '/devops/' },
        { label: 'Архітектура', url: '/tag/architecture/' },
        { label: 'Про портал', url: '/about/' },
      ]),
    },
    {
      key: 'secondary_navigation',
      value: JSON.stringify([
        { label: 'RSS-стрічка', url: '/rss/' },
        { label: 'Підписатися', url: '#/portal/signup' },
      ]),
    },
  ],
});

const existingPages = await adminJson('pages/?limit=all');
if (!(existingPages.json?.pages || []).some((p) => p.slug === 'about')) {
  await adminJson('pages/', 'POST', {
    pages: [{
      title: 'Про портал DevPulse',
      slug: 'about',
      status: 'published',
      custom_excerpt: 'Навчальний технічний портал про сучасні CMS, Node.js, Docker та архітектуру вебу.',
      lexical: JSON.stringify({
        root: {
          children: [{
            children: [{
              detail: 0, format: 0, mode: 'normal', style: '',
              text: 'DevPulse створено як живий інженерний стенд для курсу «Системи управління контентом». Тут ми досліджуємо власні теми Handlebars, динамічну маршрутизацію routes.yaml, Content/Admin API та вебхуки.',
              type: 'extended-text', version: 1,
            }],
            direction: 'ltr', format: '', indent: 0, type: 'paragraph', version: 1,
          }],
          direction: 'ltr', format: '', indent: 0, type: 'root', version: 1,
        },
      }),
    }],
  });
}

// 3. Upload & activate devpulse-theme.zip
console.log('3. Uploading & activating devpulse-theme.zip...');
const upTheme = await adminUpload('themes/upload/', 'file', path.join(SAMPLE_DIR, 'devpulse-theme.zip'), 'application/zip');
console.log('Theme upload:', upTheme.status, upTheme.json?.themes?.[0]?.name || upTheme.text);
const actTheme = await adminJson('themes/devpulse-theme/activate/', 'PUT');
console.log('Theme activate:', actTheme.status, actTheme.json?.themes?.[0]?.active);

// 4. Upload routes.yaml & redirects.yaml
console.log('4. Uploading routes.yaml & redirects.yaml...');
const upRoutes = await adminUpload('settings/routes/yaml/', 'routes', path.join(SAMPLE_DIR, 'routes.yaml'), 'text/yaml');
console.log('Routes upload:', upRoutes.status, upRoutes.text);
const upRedirects = await adminUpload('redirects/upload/', 'redirects', path.join(SAMPLE_DIR, 'redirects.yaml'), 'text/yaml');
console.log('Redirects upload:', upRedirects.status, upRedirects.text);

// Verify live 301 redirect and /devops/ collection!
const redirCheck = await fetch(`${GHOST_URL}/old-ghost-guide/`, { redirect: 'manual' });
console.log('Redirect check /old-ghost-guide/ ->', redirCheck.status, redirCheck.headers.get('location'));
const devopsCheck = await fetch(`${GHOST_URL}/devops/`);
console.log('Collection check /devops/ ->', devopsCheck.status);

// 5. Create Custom Integration + Webhook & test REAL Content API + Admin API JWT!
console.log('5. Creating Custom Integration & testing Content/Admin API...');
const existingInt = await adminJson('integrations/?include=api_keys,webhooks&limit=all');
let integration = (existingInt.json?.integrations || []).find((i) => i.name === 'Astro Headless Frontend');
if (!integration) {
  const crInt = await adminJson('integrations/?include=api_keys,webhooks', 'POST', {
    integrations: [{
      name: 'Astro Headless Frontend',
      description: 'Автоматична перезбірка статичного фронтенду Astro 7 при публікації статей у DevPulse',
    }],
  });
  integration = crInt.json?.integrations?.[0];
  console.log('Created integration:', integration?.id, crInt.status);
  if (integration?.id) {
    const crWh = await adminJson('webhooks/', 'POST', {
      webhooks: [{
        event: 'post.published',
        target_url: 'https://api.cloudflare.com/client/v4/pages/webhooks/deploy_hooks/devpulse-demo',
        name: 'Rebuild Astro on Cloudflare Pages',
        integration_id: integration.id,
      }],
    });
    console.log('Created webhook:', crWh.status);
    const refInt = await adminJson(`integrations/${integration.id}/?include=api_keys,webhooks`);
    integration = refInt.json?.integrations?.[0] || integration;
  }
}

const contentKey = integration?.api_keys?.find((k) => k.type === 'content')?.secret;
const adminKey = integration?.api_keys?.find((k) => k.type === 'admin')?.secret;
console.log('Content key prefix:', contentKey?.slice(0, 12), '| Admin key prefix:', adminKey?.slice(0, 12));

// Test real Content API request
if (contentKey) {
  const cRes = await fetch(
    `${GHOST_URL}/ghost/api/content/posts/?key=${contentKey}&include=tags,authors&fields=id,title,slug,published_at&limit=3`
  );
  const cJson = await cRes.json();
  console.log('LIVE Content API:', cRes.status, JSON.stringify({
    count: cJson.posts?.length,
    first: cJson.posts?.[0],
    meta: cJson.meta,
  }, null, 2));
}

// Test real Admin API request with HS256 JWT
if (adminKey) {
  const [id, secret] = adminKey.split(':');
  const b64u = (obj) => Buffer.from(JSON.stringify(obj)).toString('base64url');
  const now = Math.floor(Date.now() / 1000);
  const header = b64u({ alg: 'HS256', typ: 'JWT', kid: id });
  const payload = b64u({ iat: now, exp: now + 300, aud: '/admin/' });
  const sig = crypto.createHmac('sha256', Buffer.from(secret, 'hex')).update(`${header}.${payload}`).digest('base64url');
  const token = `${header}.${payload}.${sig}`;
  const aRes = await fetch(`${GHOST_URL}/ghost/api/admin/site/`, {
    headers: { Authorization: `Ghost ${token}`, 'Accept-Version': 'v6.0' },
  });
  const aJson = await aRes.json();
  console.log('LIVE Admin API (JWT):', aRes.status, JSON.stringify(aJson.site));
}

// 6. Capture all 7 raw screenshots!
console.log('6. Capturing 7 Ghost 6 screenshots...');

// 01: Design & branding -> Theme tab (showing custom settings from package.json!)
await page.goto(`${GHOST_URL}/ghost/#/settings/design/edit`, { waitUntil: 'networkidle' });
await wait(2000);
// Click "Theme" tab inside the Design modal if visible (Brand / Site wide / Homepage / Post)
const homepageTab = page.locator('button:has-text("Homepage"), [role="tab"]:has-text("Homepage")').first();
if (await homepageTab.isVisible().catch(() => false)) {
  await homepageTab.click();
  await wait(800);
}
await page.screenshot({ path: path.join(RAW_DIR, '01-design-custom-settings.png') });

// 02: Settings -> Labs (Routes & Redirects)
await page.goto(`${GHOST_URL}/ghost/#/settings/labs`, { waitUntil: 'networkidle' });
await wait(1600);
// Click "Beta features" or keep main Labs view; let's check both
await page.screenshot({ path: path.join(RAW_DIR, '02-labs-routes-redirects.png') });

// 03: Settings -> Theme -> Change theme -> Installed
await page.goto(`${GHOST_URL}/ghost/#/settings/theme/installed`, { waitUntil: 'networkidle' });
await wait(1600);
const installedTab = page.locator('button:has-text("Installed"), [role="tab"]:has-text("Installed")').first();
if (await installedTab.isVisible().catch(() => false)) {
  await installedTab.click();
  await wait(800);
}
await page.screenshot({ path: path.join(RAW_DIR, '03-installed-themes.png') });

// 04: Live public homepage of DevPulse rendered with devpulse-theme!
await page.goto(`${GHOST_URL}/`, { waitUntil: 'networkidle' });
await wait(1200);
await page.screenshot({ path: path.join(RAW_DIR, '04-devpulse-live-home.png') });

// 05: Live public article page rendered with devpulse-theme!
await page.goto(`${GHOST_URL}/arhitektura-gibrydnyh-cms-ghost-6/`, { waitUntil: 'networkidle' });
await wait(1200);
await page.screenshot({ path: path.join(RAW_DIR, '05-devpulse-live-post.png') });

// 06: Custom Integration details (Content Key, Admin Key, API URL, Webhooks)
await page.goto(`${GHOST_URL}/ghost/#/settings/integrations/${integration.id}`, { waitUntil: 'networkidle' });
await wait(1600);
await page.screenshot({ path: path.join(RAW_DIR, '06-custom-integration-webhooks.png') });

// 07: Settings -> Import/Export (Migration)
await page.goto(`${GHOST_URL}/ghost/#/settings/migration`, { waitUntil: 'networkidle' });
await wait(1500);
await page.screenshot({ path: path.join(RAW_DIR, '07-migration-export-labs.png') });

await browser.close();
console.log('ALL 7 RAW SCREENSHOTS SAVED TO:', RAW_DIR);
