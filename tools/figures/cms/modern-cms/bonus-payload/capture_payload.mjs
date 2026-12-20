import { createRequire } from 'module'
import fs from 'fs'
import path from 'path'

const require = createRequire(import.meta.url)
const { chromium } = require('playwright')

const BASE = 'http://localhost:3015'
const RAW_DIR = '/Users/arakviel/Work/kostyl.dev/tools/figures/cms/_raw/modern-cms/bonus-payload'
fs.mkdirSync(RAW_DIR, { recursive: true })

async function shot(page, name, waitMs = 900) {
  await page.waitForTimeout(waitMs)
  const outPath = path.join(RAW_DIR, name)
  await page.screenshot({ path: outPath, fullPage: false })
  console.log('Captured:', name)
}

async function main() {
  const browser = await chromium.launch({ headless: true })
  const context = await browser.newContext({
    viewport: { width: 1440, height: 870 },
    deviceScaleFactor: 2,
    locale: 'uk-UA',
    colorScheme: 'light',
    extraHTTPHeaders: {
      'Accept-Language': 'uk-UA,uk;q=0.9,en;q=0.5',
    },
  })

  const page = await context.newPage()

  // 1. Login to Payload Admin
  await page.goto(`${BASE}/admin/login`, { waitUntil: 'networkidle' })
  await page.fill('input[name="email"]', 'admin@college.edu.ua')
  await page.fill('input[name="password"]', 'Admin1234!')
  await page.click('button[type="submit"]')
  await page.waitForURL((u) => !u.pathname.includes('/login'), { timeout: 20000 })
  await page.waitForLoadState('networkidle')
  await page.waitForTimeout(1400)

  // 01. Admin Dashboard
  await shot(page, '01-payload-admin-dashboard.png', 900)

  // 02. Courses List View
  await page.goto(`${BASE}/admin/collections/courses`, { waitUntil: 'networkidle' })
  await page.waitForTimeout(1000)
  await shot(page, '02-payload-courses-list.png', 800)

  // 03. Course Editor: Lexical + Inline Callout & CodeSnippet Blocks + Sidebar
  await page.goto(`${BASE}/admin/collections/courses/1`, { waitUntil: 'networkidle' })
  await page.waitForTimeout(1600)
  await page.evaluate(() => window.scrollTo(0, 445))
  await shot(page, '03-payload-editor-lexical-blocks.png', 900)

  // 04. Course Editor: Switch to "Конструктор секцій (Blocks)" tab
  await page.evaluate(() => window.scrollTo(0, 0))
  await page.waitForTimeout(300)
  const blocksTab = page.locator('button', { hasText: 'Конструктор секцій' }).first()
  if (await blocksTab.count()) {
    await blocksTab.click()
    await page.waitForTimeout(900)
    await page.evaluate(() => window.scrollTo(0, 220))
  }
  await shot(page, '04-payload-editor-layout-blocks.png', 900)

  // 05. Versions Timeline
  await page.goto(`${BASE}/admin/collections/courses/1/versions`, { waitUntil: 'networkidle' })
  await page.waitForTimeout(1200)
  await shot(page, '05-payload-versions-list.png', 800)

  // 06. Single Version Diff — click version ID=2 (row index 1) so it compares v2 against v1!
  const versionLinks = page.locator('table tbody tr a[href*="/versions/"]')
  const vCount = await versionLinks.count()
  console.log('Version links found:', vCount)
  if (vCount >= 2) {
    await versionLinks.nth(1).click()
    await page.waitForLoadState('networkidle')
    await page.waitForTimeout(1600)
  }
  await shot(page, '06-payload-versions-diff.png', 1000)

  // 07. Live Preview split-screen — open editor and click the Eye toggle button!
  await page.goto(`${BASE}/admin/collections/courses/1`, { waitUntil: 'networkidle' })
  await page.waitForTimeout(1500)
  // Find the eye / live preview toggle button in doc-controls
  const previewBtn = page.locator('button[aria-label*="перегляд" i], button[aria-label*="preview" i], button[title*="перегляд" i], button[title*="preview" i], .doc-controls button:has(svg)').first()
  const btnHtml = await page.evaluate(() => {
    const btns = Array.from(document.querySelectorAll('.doc-controls button, .doc-controls__controls button'))
    return btns.map((b, idx) => ({
      idx,
      aria: b.getAttribute('aria-label'),
      title: b.getAttribute('title'),
      cls: b.className,
      text: (b.textContent || '').trim(),
    }))
  })
  console.log('Doc control buttons:', JSON.stringify(btnHtml))
  // Click the eye button (typically has 'preview' in class or aria-label, or first icon button before Publish)
  const clicked = await page.evaluate(() => {
    const btns = Array.from(document.querySelectorAll('button'))
    const target = btns.find((b) => {
      const s = `${b.className} ${b.getAttribute('aria-label') || ''} ${b.getAttribute('title') || ''}`.toLowerCase()
      return s.includes('preview') || s.includes('перегляд') || s.includes('eye')
    })
    if (target) {
      target.click()
      return target.className
    }
    return null
  })
  console.log('Clicked preview button:', clicked)
  await page.waitForTimeout(3000)
  // Wait for iframe inside live preview to finish loading
  const iframeCount = await page.locator('iframe').count()
  console.log('Live preview iframes:', iframeCount)
  if (iframeCount > 0) {
    await page.waitForTimeout(2000)
  }
  await shot(page, '07-payload-live-preview.png', 1000)

  // 08. MCP API Key configuration screen
  await page.goto(`${BASE}/admin/collections/payload-mcp-api-keys/1`, { waitUntil: 'networkidle' })
  await page.waitForTimeout(1400)
  await shot(page, '08-payload-mcp-api-key.png', 800)

  // 09. Public Next.js 16 Frontend Catalog (powered by Local API)
  await page.goto(`${BASE}/`, { waitUntil: 'networkidle' })
  await page.waitForTimeout(1200)
  await shot(page, '09-nextjs-frontend-catalog.png', 800)

  await browser.close()
}

main().catch((err) => {
  console.error(err)
  process.exit(1)
})
