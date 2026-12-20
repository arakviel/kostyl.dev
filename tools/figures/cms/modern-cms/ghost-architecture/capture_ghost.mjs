import fs from 'node:fs';
import path from 'node:path';
import { createRequire } from 'node:module';

const require = createRequire(import.meta.url);
const { chromium } = require('/Users/arakviel/.local/share/npm-global/lib/node_modules/playwright');

const GHOST_URL = 'http://localhost:2368';
const MAILPIT_URL = 'http://localhost:8025';
const RAW_DIR = '/Users/arakviel/Work/kostyl.dev/tools/figures/cms/_raw/modern-cms/ghost-architecture';
fs.mkdirSync(RAW_DIR, { recursive: true });

async function wait(ms) {
  return new Promise((r) => setTimeout(r, ms));
}

const browser = await chromium.launch({ headless: true });
const context = await browser.newContext({
  viewport: { width: 1440, height: 870 },
  deviceScaleFactor: 2,
});
const page = await context.newPage();

// 1. Open Ghost Admin (already set up -> sign in if needed)
console.log('1. Opening Ghost Admin...');
await page.goto(`${GHOST_URL}/ghost/#/signin`, { waitUntil: 'networkidle' });
await wait(1200);
console.log('Current URL:', page.url());

if (page.url().includes('/signin')) {
  await page.fill('input[name="identification"]', 'admin@devpulse.local');
  await page.fill('input[name="password"]', 'DevPulse2026!Secure');
  await page.click('button[type="submit"]');
  await page.waitForURL((u) => !u.toString().includes('/signin'), { timeout: 20000 });
  await wait(2000);
}
console.log('Signed in URL:', page.url());

// Helper to call Ghost Admin API inside authenticated browser session
async function adminApi(endpoint, method = 'GET', body = null) {
  return await page.evaluate(async ({ endpoint, method, body }) => {
    const res = await fetch(`/ghost/api/admin/${endpoint}`, {
      method,
      headers: {
        'Content-Type': 'application/json',
        'X-Ghost-Version': 'v6.0',
      },
      body: body ? JSON.stringify(body) : undefined,
    });
    const text = await res.text();
    let json = null;
    try { json = JSON.parse(text); } catch {}
    return { status: res.status, json, text: text.slice(0, 300) };
  }, { endpoint, method, body });
}

// 2. Seed rich Ukrainian site metadata, tags, posts, members, staff invites
console.log('2. Seeding DevPulse Ukrainian content via Admin API...');

// Update site description & locale
await adminApi('settings/', 'PUT', {
  settings: [
    { key: 'title', value: 'DevPulse' },
    { key: 'description', value: 'Незалежне українське медіа про архітектуру вебу, сучасні CMS, Node.js та DevOps' },
    { key: 'locale', value: 'uk' },
    { key: 'accent_color', value: '#2563EB' },
  ],
});

// Create Public & Internal tags
const tagSpecs = [
  { name: 'Архітектура', slug: 'architecture', description: 'Гібридні та Headless CMS, системний дизайн і патерни вебу.' },
  { name: 'Node.js', slug: 'nodejs', description: 'Серверний JavaScript, Express, TypeScript і продуктивність runtime.' },
  { name: 'DevOps', slug: 'devops', description: 'Docker Compose, CI/CD, Nginx, Caddy та моніторинг інфраструктури.' },
  { name: 'Безпека', slug: 'security', description: 'RBAC, JWT, вебхуки, TLS 1.3 та захист сучасних вебзастосунків.' },
  { name: '#featured-hero', slug: 'hash-featured-hero', description: 'Внутрішній тег для виведення статті у головному банері теми.' },
  { name: '#newsletter-digest', slug: 'hash-newsletter-digest', description: 'Внутрішній тег для щотижневого дайджесту підписників.' },
];
for (const t of tagSpecs) {
  await adminApi('tags/', 'POST', { tags: [t] });
}

// Helper for Lexical document with rich Koenig cards
function makeRichLexical() {
  return JSON.stringify({
    root: {
      children: [
        {
          children: [
            {
              detail: 0, format: 0, mode: 'normal', style: '',
              text: 'Сучасні медіапортали все частіше відмовляються від важких монолітів із десятками конфліктних плагінів на користь спеціалізованих видавничих систем. Ghost 6 поєднує швидкий серверний рендеринг Handlebars і повноцінний Headless Content API поверх одного ядра Node.js.',
              type: 'extended-text', version: 1,
            },
          ],
          direction: 'ltr', format: '', indent: 0, type: 'paragraph', version: 1,
        },
        {
          type: 'callout',
          version: 1,
          calloutText: 'Головна перевага гібридної моделі: редакція починає публікацію на готовій темі за 5 хвилин, а команда розробників може будь-коли підключити фронтенд на Astro чи Next.js через Content API.',
          calloutEmoji: '',
          backgroundColor: 'blue',
        },
        {
          children: [
            { detail: 0, format: 0, mode: 'normal', style: '', text: 'Приклад запиту до Content API з Node.js', type: 'extended-text', version: 1 },
          ],
          direction: 'ltr', format: '', indent: 0, type: 'heading', tag: 'h2', version: 1,
        },
        {
          type: 'codeblock',
          version: 1,
          code: `const res = await fetch(\n  'http://localhost:2368/ghost/api/content/posts/?key=CONTENT_KEY&include=tags,authors'\n);\nconst { posts } = await res.json();\nconsole.log(posts.map(p => p.title));`,
          language: 'javascript',
          caption: 'Читання опублікованих статей через read-only Content API',
        },
        {
          children: [
            {
              detail: 0, format: 0, mode: 'normal', style: '',
              text: 'Завдяки нормалізованій базі MySQL 8 та редактору Koenig на базі Meta Lexical кожен елемент статті зберігається як структурований JSON-граф.',
              type: 'extended-text', version: 1,
            },
          ],
          direction: 'ltr', format: '', indent: 0, type: 'paragraph', version: 1,
        },
      ],
      direction: 'ltr', format: '', indent: 0, type: 'root', version: 1,
    },
  });
}

function makeSimpleLexical(text) {
  return JSON.stringify({
    root: {
      children: [
        {
          children: [{ detail: 0, format: 0, mode: 'normal', style: '', text, type: 'extended-text', version: 1 }],
          direction: 'ltr', format: '', indent: 0, type: 'paragraph', version: 1,
        },
      ],
      direction: 'ltr', format: '', indent: 0, type: 'root', version: 1,
    },
  });
}

// Delete default "Coming soon" post if present
const existingPosts = await adminApi('posts/?limit=all');
for (const p of existingPosts.json?.posts || []) {
  if (p.slug === 'coming-soon') {
    await adminApi(`posts/${p.id}/`, 'DELETE');
  }
}

const mainPostRes = await adminApi('posts/', 'POST', {
  posts: [{
    title: 'Архітектура гібридних CMS у 2026 році: як працює Ghost 6',
    slug: 'arhitektura-gibrydnyh-cms-ghost-6',
    lexical: makeRichLexical(),
    custom_excerpt: 'Розбираємо внутрішню будову Ghost 6.85 на Node.js + MySQL 8, редактор Koenig і два режими доставки контенту.',
    status: 'published',
    featured: true,
    visibility: 'public',
    tags: [{ slug: 'architecture' }, { slug: 'nodejs' }, { slug: 'hash-featured-hero' }],
    meta_title: 'Архітектура Ghost 6: гібридна CMS на Node.js | DevPulse',
    meta_description: 'Практичний розбір архітектури Ghost 6.85: Handlebars SSR, Headless Content API, MySQL 8, Koenig та ActivityPub.',
  }],
});
const mainPostId = mainPostRes.json?.posts?.[0]?.id;
console.log('Created main post:', mainPostId, mainPostRes.status);

await adminApi('posts/', 'POST', {
  posts: [{
    title: 'Docker Compose для порталу: Ghost 6 + MySQL 8 + Mailpit',
    slug: 'docker-compose-ghost-mysql-mailpit',
    lexical: makeSimpleLexical('Покрокове розгортання локального середовища розробки з перехопленням SMTP-листів у Mailpit.'),
    custom_excerpt: 'Як підняти повний локальний стек Ghost 6 із базою MySQL 8.4 та локальним поштовим сервером за одну команду.',
    status: 'published',
    visibility: 'public',
    tags: [{ slug: 'devops' }, { slug: 'hash-newsletter-digest' }],
  }],
});

await adminApi('posts/', 'POST', {
  posts: [{
    title: 'Чому ActivityPub та Fediverse змінюють незалежні медіа',
    slug: 'activitypub-fediverse-ghost-6',
    lexical: makeSimpleLexical('Матеріал доступний для зареєстрованих підписників DevPulse: федеративні профілі та відкритий соціальний граф.'),
    custom_excerpt: 'Як Ghost 6 перетворює звичайний вебсайт на повноцінний вузол відкритої соціальної мережі.',
    status: 'published',
    visibility: 'members',
    tags: [{ slug: 'architecture' }],
  }],
});

// Draft post (we'll also use this one to open Publish Flow modal!)
const draftRes = await adminApi('posts/', 'POST', {
  posts: [{
    title: 'Огляд шаблонізатора Handlebars для власних тем Ghost 6',
    slug: 'ohlyad-handlebars-ghost-6',
    lexical: makeSimpleLexical('У цьому випуску розсилки розбираємо структуру default.hbs, хелпери #foreach і маршрутизацію routes.yaml.'),
    custom_excerpt: 'Практичний гід зі створення власної легкої теми для Ghost 6 без зайвих залежностей.',
    status: 'draft',
    visibility: 'public',
    tags: [{ slug: 'nodejs' }, { slug: 'hash-newsletter-digest' }],
  }],
});
const draftPostId = draftRes.json?.posts?.[0]?.id;
console.log('Created draft post:', draftPostId, draftRes.status);

// Seed Members
const memberSpecs = [
  { name: 'Олена Савченко', email: 'olena.savchenko@example.ua', note: 'Викладачка вебтехнологій', labels: [{ name: 'Коледж' }] },
  { name: 'Дмитро Гриценко', email: 'dmytro.hrytsenko@example.ua', note: 'Backend-розробник Node.js', labels: [{ name: 'Node.js' }] },
  { name: 'Наталія Кравчук', email: 'natalia.kravchuk@example.ua', note: 'Технічна редакторка', labels: [{ name: 'Редакція' }] },
  { name: 'Андрій Поліщук', email: 'andrii.polishchuk@example.ua', note: 'DevOps-інженер', labels: [{ name: 'DevOps' }] },
  { name: 'Вікторія Шевченко', email: 'viktoriia.shevchenko@example.ua', note: 'Студентка 3 курсу, ОПП РПЗ', labels: [{ name: 'Коледж' }] },
];
for (const m of memberSpecs) {
  await adminApi('members/', 'POST', { members: [m] });
}

// Get role IDs and send real Staff invites (goes straight into Mailpit!)
const rolesRes = await adminApi('roles/?limit=all');
const roleMap = {};
for (const r of rolesRes.json?.roles || []) roleMap[r.name] = r.id;
console.log('Roles:', roleMap);

const inviteSpecs = [
  { email: 'iryna.editor@devpulse.local', role_id: roleMap['Editor'] },
  { email: 'maksym.author@devpulse.local', role_id: roleMap['Author'] },
  { email: 'sofiia.contrib@devpulse.local', role_id: roleMap['Contributor'] },
];
for (const inv of inviteSpecs) {
  if (inv.role_id) {
    const ir = await adminApi('invites/', 'POST', { invites: [inv] });
    console.log('Invite:', inv.email, ir.status);
  }
}

// Trigger a real Member Magic-Link email via Portal public endpoint -> intercepted by Mailpit!
const magicRes = await page.evaluate(async () => {
  const res = await fetch('/members/api/send-magic-link/', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      email: 'student.reader@devpulse.local',
      name: 'Тарас Мельник',
      emailType: 'signup',
      autoRedirect: true,
    }),
  });
  return { status: res.status, text: await res.text() };
});
console.log('Magic link response:', magicRes);

// Check Mailpit inbox count
const mpRes = await fetch(`${MAILPIT_URL}/api/v1/messages`).then((r) => r.json());
console.log('Mailpit messages count:', mpRes.total, mpRes.messages?.map((m) => m.Subject));

// 3. Capture all Ghost Admin & Mailpit raw screenshots!
console.log('3. Capturing Ghost 6 Admin screenshots...');

// 02: Dashboard / Analytics home
await page.goto(`${GHOST_URL}/ghost/#/analytics`, { waitUntil: 'networkidle' });
await wait(1500);
console.log('Analytics/Home URL:', page.url());
await page.screenshot({ path: path.join(RAW_DIR, '02-ghost-dashboard.png') });

// Also capture Posts list just in case
await page.goto(`${GHOST_URL}/ghost/#/posts`, { waitUntil: 'networkidle' });
await wait(1200);
await page.screenshot({ path: path.join(RAW_DIR, '02b-ghost-posts.png') });

// 03: Settings overview
await page.goto(`${GHOST_URL}/ghost/#/settings`, { waitUntil: 'networkidle' });
await wait(1500);
await page.screenshot({ path: path.join(RAW_DIR, '03-ghost-settings.png') });

// 04: Koenig editor with cards + "/" card menu open
await page.goto(`${GHOST_URL}/ghost/#/editor/post/${mainPostId}`, { waitUntil: 'networkidle' });
await wait(1800);
// Click at end of editor content and type "/" to open slash card menu
const editorBody = page.locator('[data-kg="editor"] [contenteditable="true"]').first();
if (await editorBody.isVisible().catch(() => false)) {
  await editorBody.click();
  await page.keyboard.press('Meta+ArrowDown');
  await page.keyboard.press('Enter');
  await page.keyboard.type('/');
  await wait(800);
}
await page.screenshot({ path: path.join(RAW_DIR, '04-koenig-editor-cards.png') });
// Clean up the "/" character so post stays clean
await page.keyboard.press('Escape');
await page.keyboard.press('Backspace');
await wait(400);

// 05: Post Settings sidebar open on main post
const settingsBtn = page.locator('button[data-test-psm-trigger], button[title="Settings"], button[aria-label="Settings"]').first();
if (await settingsBtn.isVisible().catch(() => false)) {
  await settingsBtn.click();
  await wait(1000);
}
await page.screenshot({ path: path.join(RAW_DIR, '05-post-settings-panel.png') });

// 06: Tags (Public tags view)
await page.goto(`${GHOST_URL}/ghost/#/tags`, { waitUntil: 'networkidle' });
await wait(1200);
await page.screenshot({ path: path.join(RAW_DIR, '06-ghost-tags-public.png') });

// 06b: Internal tags view
await page.goto(`${GHOST_URL}/ghost/#/tags?type=internal`, { waitUntil: 'networkidle' });
await wait(1200);
await page.screenshot({ path: path.join(RAW_DIR, '06b-ghost-tags-internal.png') });

// 07: Settings -> Staff (with Owner + 3 invited roles)
await page.goto(`${GHOST_URL}/ghost/#/settings/staff`, { waitUntil: 'networkidle' });
await wait(1500);
// Scroll slightly or click Invited tab if visible
await page.screenshot({ path: path.join(RAW_DIR, '07-ghost-staff-roles.png') });

// 08: Members list
await page.goto(`${GHOST_URL}/ghost/#/members`, { waitUntil: 'networkidle' });
await wait(1500);
await page.screenshot({ path: path.join(RAW_DIR, '08-ghost-members.png') });

// 09: Publish Flow modal on draft post
await page.goto(`${GHOST_URL}/ghost/#/editor/post/${draftPostId}`, { waitUntil: 'networkidle' });
await wait(1500);
const pubBtn = page.locator('button[data-test-button="publish-flow"], button:has-text("Publish")').first();
if (await pubBtn.isVisible().catch(() => false)) {
  await pubBtn.click();
  await wait(1200);
}
await page.screenshot({ path: path.join(RAW_DIR, '09-ghost-publish-flow.png') });

// 10: Mailpit UI showing intercepted Magic-Link signup email + Staff invites
await page.goto(MAILPIT_URL, { waitUntil: 'networkidle' });
await wait(1200);
// Click the magic link signup message (topmost or matching DevPulse)
const msgRow = page.locator('a.message').first();
if (await msgRow.isVisible().catch(() => false)) {
  await msgRow.click();
  await wait(1200);
}
await page.screenshot({ path: path.join(RAW_DIR, '10-mailpit-magic-link.png') });

await browser.close();
console.log('ALL DONE! Raw screenshots saved to:', RAW_DIR);
