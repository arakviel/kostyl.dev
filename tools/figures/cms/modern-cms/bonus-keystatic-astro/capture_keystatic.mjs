import { createRequire } from 'module'
import fs from 'fs'
import path from 'path'

const require = createRequire(import.meta.url)
const { chromium } = require('playwright')

const DEV = 'http://localhost:4321'
const PREV = 'http://localhost:4322'
const RAW_DIR = '/Users/arakviel/Work/kostyl.dev/tools/figures/cms/_raw/modern-cms/bonus-keystatic-astro'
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
  })

  const page = await context.newPage()

  // 1. Keystatic Dashboard
  await page.goto(`${DEV}/keystatic`, { waitUntil: 'networkidle' })
  await page.waitForTimeout(1600)
  await shot(page, '01-keystatic-dashboard.png', 800)

  // 2. Keystatic Guides Collection List
  await page.goto(`${DEV}/keystatic/collection/guides`, { waitUntil: 'networkidle' })
  await page.waitForTimeout(1400)
  await shot(page, '02-keystatic-guides-list.png', 800)

  // 3. Keystatic Guide Editor (Top fields)
  await page.goto(`${DEV}/keystatic/collection/guides/item/git-first-content-architecture`, { waitUntil: 'networkidle' })
  await page.waitForTimeout(1800)
  await shot(page, '03-keystatic-markdoc-editor-top.png', 800)

  // 4. Keystatic Markdoc Visual Editor scrolled to custom Callout & CommandBox components
  // Keystatic uses an internal scrollable main container! Let's scroll the container holding the editor.
  await page.evaluate(() => {
    const candidates = Array.from(document.querySelectorAll('div, main, section'))
    for (const el of candidates) {
      if (el.scrollHeight > el.clientHeight + 200 && el.clientWidth > 700) {
        el.scrollTop = Math.min(el.scrollHeight, 820)
      }
    }
    window.scrollTo(0, 820)
  })
  await shot(page, '04-keystatic-markdoc-components.png', 900)

  // 5. Keystatic Singleton Site Settings
  await page.goto(`${DEV}/keystatic/singleton/siteSettings`, { waitUntil: 'networkidle' })
  await page.waitForTimeout(1400)
  await shot(page, '05-keystatic-singleton-settings.png', 800)

  // 6. Compiled Astro 7 Home Page (Static HTML + React Island)
  await page.goto(`${PREV}/`, { waitUntil: 'networkidle' })
  await page.waitForTimeout(1000)
  await shot(page, '06-astro-home-islands.png', 800)

  // 7. Compiled Astro 7 Guide Page (Zero JS + Markdoc Callout & CommandBox)
  await page.goto(`${PREV}/guides/git-first-content-architecture`, { waitUntil: 'networkidle' })
  await page.waitForTimeout(900)
  const jsReqCount = await page.evaluate(() => performance.getEntriesByType('resource').filter((r) => r.initiatorType === 'script').length)
  console.log('Guide page runtime script requests:', jsReqCount)
  await shot(page, '07-astro-guide-zero-js.png', 800)

  // 8. Compiled Astro 7 Home Page with React Island search/filter active
  await page.goto(`${PREV}/`, { waitUntil: 'networkidle' })
  await page.waitForTimeout(1000)
  await page.click('button:has-text("Astro та продуктивність")')
  await page.waitForTimeout(500)
  await shot(page, '08-astro-search-island-active.png', 700)

  await browser.close()
}

main().catch((err) => {
  console.error(err)
  process.exit(1)
})
