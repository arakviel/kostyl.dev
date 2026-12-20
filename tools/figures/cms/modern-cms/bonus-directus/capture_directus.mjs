import { createRequire } from 'node:module';
const require = createRequire(import.meta.url);
const { chromium } = require('playwright');
import fs from 'node:fs';
import path from 'node:path';

const BASE = 'http://127.0.0.1:8055';
const OUT = '/Users/arakviel/Work/kostyl.dev/tools/figures/cms/_raw/modern-cms/bonus-directus';
fs.mkdirSync(OUT, { recursive: true });

async function api(method, endpoint, body, token) {
  const res = await fetch(`${BASE}${endpoint}`, {
    method,
    headers: {
      'Content-Type': 'application/json',
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
    },
    body: body ? JSON.stringify(body) : undefined,
  });
  const text = await res.text();
  return { status: res.status, data: text ? JSON.parse(text) : null };
}

async function prepViaApi() {
  const login = await api('POST', '/auth/login', {
    email: 'admin@techevents.ua',
    password: 'Directus2026!',
  });
  const token = login.data.data.access_token;

  // 1. Clean tabular preset for events collection
  const existing = await api('GET', '/presets?filter[collection][_eq]=events', null, token);
  const presetPayload = {
    collection: 'events',
    layout: 'tabular',
    layout_query: {
      tabular: {
        fields: ['title', 'status', 'city', 'event_date', 'price_uah'],
        sort: ['event_date'],
        limit: 25,
        page: 1,
      },
    },
    layout_options: {
      tabular: {
        widths: {
          title: 265,
          status: 85,
          city: 145,
          event_date: 155,
          price_uah: 85,
        },
      },
    },
  };
  if (existing.data?.data?.length) {
    await api('PATCH', `/presets/${existing.data.data[0].id}`, presetPayload, token);
  } else {
    await api('POST', '/presets', presetPayload, token);
  }

  // 2. Shorten panel name slightly so it doesn't truncate with "..."
  const panels = await api('GET', '/panels?filter[dashboard][_eq]=5b65c911-0c9c-4efb-95ad-a232c707041c', null, token);
  for (const p of panels.data?.data || []) {
    if (p.name && p.name.includes('Середня ціна')) {
      await api('PATCH', `/panels/${p.id}`, { name: 'Середня ціна (грн)' }, token);
    }
  }

  // 3. Get event ID (first event) and policy ID and flow ID
  const events = await api('GET', '/items/events?sort=event_date&limit=1', null, token);
  const firstEventId = events.data.data[0].id;
  const policies = await api('GET', '/policies?filter[name][_eq]=Політика редактора подій', null, token);
  const policyId = policies.data.data[0].id;
  const flows = await api('GET', '/flows?limit=1', null, token);
  const flowId = flows.data.data[0].id;

  return { firstEventId, policyId, flowId };
}

async function dismissLicenseModal(page) {
  await page.waitForTimeout(500);
  for (let i = 0; i < 4; i++) {
    const btn = page.locator('button', { hasText: /^(Skip|Remind Later)$/i }).first();
    if (await btn.isVisible().catch(() => false)) {
      await btn.click({ force: true, timeout: 3000 }).catch(() => {});
      await page.waitForTimeout(500);
    } else {
      break;
    }
  }
}

async function main() {
  const { firstEventId, policyId, flowId } = await prepViaApi();

  const browser = await chromium.launch({ headless: true });
  const context = await browser.newContext({
    viewport: { width: 1440, height: 870 },
    deviceScaleFactor: 2,
    locale: 'uk-UA',
  });
  const page = await context.newPage();

  // Login
  await page.goto(`${BASE}/admin/login`, { waitUntil: 'networkidle' });
  await page.fill('input[type="email"], input[autocomplete="username"]', 'admin@techevents.ua');
  await page.fill('input[type="password"]', 'Directus2026!');
  await page.click('button[type="submit"]');
  await page.waitForURL((u) => !u.pathname.includes('/login'), { timeout: 15000 });
  await page.waitForLoadState('networkidle');
  await dismissLicenseModal(page);

  const shot = async (url, filename, afterNav) => {
    await page.goto(`${BASE}${url}`, { waitUntil: 'networkidle' });
    await page.waitForTimeout(1400);
    await dismissLicenseModal(page);
    if (afterNav) await afterNav();
    await page.waitForTimeout(400);
    await page.screenshot({ path: path.join(OUT, filename) });
    console.log(`Captured ${filename}`);
  };

  // 01: Content -> Events table
  await shot('/admin/content/events', '01-directus-content-events.png');

  // 02: Insights Dashboard
  await shot('/admin/insights/5b65c911-0c9c-4efb-95ad-a232c707041c', '02-directus-insights-dashboard.png');

  // 03: Data Model (all collections)
  await shot('/admin/settings/data-model', '03-directus-data-model.png');

  // 04: Data Model -> events fields
  await shot('/admin/settings/data-model/events', '04-directus-data-model-events-fields.png');

  // 05: Event Editor form (with Versions/Comments sidebar and real cover preview)
  await shot(`/admin/content/events/${firstEventId}`, '05-directus-event-editor-form.png');

  // 06: Access Policy (granular permissions table)
  await shot(`/admin/settings/policies/${policyId}`, '06-directus-access-policy.png');

  // 07: Visual Flow Graph (collapse right sidebar so all 4 cards fit completely!)
  await shot(`/admin/settings/flows/${flowId}`, '07-directus-flows-visual-graph.png', async () => {
    await page.mouse.click(1412, 32);
    await page.waitForTimeout(500);
  });

  // 08: File Library
  await shot('/admin/files', '08-directus-file-library.png');

  // 09: AI & MCP Settings (Directus 12 signature feature!)
  await shot('/admin/settings/ai', '09-directus-settings-ai-mcp.png');

  await browser.close();
  console.log('ALL 9 DIRECTUS 12 SCREENSHOTS CAPTURED CLEANLY!');
}

main().catch((err) => {
  console.error(err);
  process.exit(1);
});
