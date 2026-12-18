import { escapeHtml, type CheckCriterion, type QuestGameMeta } from './useCssQuestEngine'

export interface HtmlCheckContext {
  rawHtml: string
  doc: Document | null
  parsedDoc: Document | null
}

export interface HtmlQuestLevel {
  id: number
  slug: string
  title: string
  category: string
  difficulty: 'Базовий' | 'Середній' | 'Просунутий'
  story: string
  task: string
  initialCode: string
  solution: string
  hints: string[]
  /** Додатковий CSS для красивого рендера сцени */
  stageCss?: string
  /** Спеціальний режим прев'ю: звичайний HTML або SEO (Google + Telegram картка) */
  previewMode?: 'html' | 'seo'
  check: (ctx: HtmlCheckContext) => CheckCriterion[]
}

export const HTML_QUEST_GAMES: QuestGameMeta[] = [
  {
    id: 'markup',
    icon: 'i-lucide-code-xml',
    name: 'MarkupForge',
    subtitle: 'Структура та форматування HTML',
    route: '/games/html-markup',
    lessonRoute: '/html-css/intro-html-structure',
    storageKey: 'kostyl-html-markup-v1',
    accent: '#ea580c',
    totalLevels: 16,
  },
  {
    id: 'tables',
    icon: 'i-lucide-table',
    name: 'TableLink Lab',
    subtitle: 'Посилання, медіа, списки й таблиці',
    route: '/games/html-tables',
    lessonRoute: '/html-css/html-links-images',
    storageKey: 'kostyl-html-tables-v1',
    accent: '#0284c7',
    totalLevels: 16,
  },
  {
    id: 'html-forms',
    icon: 'i-lucide-square-check',
    name: 'FormBuilder',
    subtitle: 'HTML-форми та нативна валідація',
    route: '/games/html-forms',
    lessonRoute: '/html-css/html-forms',
    storageKey: 'kostyl-html-forms-v1',
    accent: '#7c3aed',
    totalLevels: 16,
  },
  {
    id: 'semantic',
    icon: 'i-lucide-section',
    name: 'SemanticRescue',
    subtitle: 'Семантика HTML5 та мультимедіа',
    route: '/games/html-semantic',
    lessonRoute: '/html-css/html-semantic-elements',
    storageKey: 'kostyl-html-semantic-v1',
    accent: '#059669',
    totalLevels: 16,
  },
  {
    id: 'seo',
    icon: 'i-lucide-file-search',
    name: 'SeoBot Lab',
    subtitle: 'Meta, Open Graph, Microdata, JSON-LD',
    route: '/games/html-seo',
    lessonRoute: '/html-css/html-microdata-seo',
    storageKey: 'kostyl-html-seo-v1',
    accent: '#d97706',
    totalLevels: 14,
  },
]

export const HTML_STAGE_BASE = `
  *, *::before, *::after { box-sizing: border-box; }
  body {
    margin: 0;
    padding: 24px;
    font-family: system-ui, -apple-system, 'Segoe UI', Roboto, sans-serif;
    color: #1c1917;
    background: #faf8f5;
    line-height: 1.6;
  }
  a { color: #2563eb; }
  img { max-width: 100%; height: auto; border-radius: 6px; }
  blockquote {
    margin: 12px 0;
    padding: 12px 16px;
    border-left: 4px solid #ea580c;
    background: #fff7ed;
    border-radius: 0 8px 8px 0;
  }
  pre {
    background: #1c1917;
    color: #f5f5f4;
    padding: 12px 14px;
    border-radius: 8px;
    overflow-x: auto;
  }
  code {
    font-family: ui-monospace, SFMono-Regular, Menlo, monospace;
    background: rgba(15, 23, 42, 0.08);
    padding: 2px 5px;
    border-radius: 4px;
    font-size: 0.9em;
  }
  pre code { background: transparent; padding: 0; }
  table { border-collapse: collapse; width: 100%; background: #fff; }
  th, td { border: 1px solid #cbd5e1; padding: 8px 12px; text-align: left; }
  th { background: #f1f5f9; font-weight: 700; }
  caption { caption-side: top; font-weight: 700; margin-bottom: 8px; text-align: left; color: #334155; }
  form { display: flex; flex-direction: column; gap: 10px; max-width: 440px; }
  fieldset { border: 1px solid #cbd5e1; border-radius: 8px; padding: 14px; }
  legend { font-weight: 700; padding: 0 6px; }
  input:not([type="checkbox"]):not([type="radio"]):not([type="range"]):not([type="color"]), select, textarea {
    padding: 8px 12px;
    border: 1px solid #cbd5e1;
    border-radius: 6px;
    font-size: 0.92rem;
    font-family: inherit;
  }
  button {
    padding: 9px 16px;
    border-radius: 8px;
    border: none;
    background: #1c1917;
    color: #fff;
    font-weight: 700;
    cursor: pointer;
    align-self: flex-start;
  }
  header, nav, main, article, section, aside, footer {
    padding: 10px 14px;
    border-radius: 8px;
    margin-bottom: 8px;
    border: 1px dashed rgba(15, 23, 42, 0.2);
  }
  header { background: #eff6ff; border-color: #93c5fd; }
  nav { background: #f0fdf4; border-color: #86efac; }
  main { background: #ffffff; border-color: #cbd5e1; }
  article { background: #fefce8; border-color: #fde047; }
  aside { background: #fdf2f8; border-color: #f9a8d4; }
  footer { background: #f1f5f9; border-color: #94a3b8; }
  details { padding: 10px 14px; background: #fff; border: 1px solid #cbd5e1; border-radius: 8px; }
  summary { font-weight: 700; cursor: pointer; }
  mark { background: #fef08a; padding: 1px 4px; border-radius: 3px; }
`

export function highlightHtml(code: string): string {
  const tokenRegex =
    /(<!--[\s\S]*?-->)|(<\/?[a-zA-Z!][a-zA-Z0-9-]*)|(\s+[a-zA-Z_:][-a-zA-Z0-9_:.]*)(=)("[^"]*"|'[^']*')|(\s+[a-zA-Z_:][-a-zA-Z0-9_:.]*(?=[\s/>]))|(\/?>)|(&[a-zA-Z0-9#]+;)/g

  let out = ''
  let lastIdx = 0
  let m: RegExpExecArray | null

  while ((m = tokenRegex.exec(code)) !== null) {
    if (m.index > lastIdx) {
      out += escapeHtml(code.slice(lastIdx, m.index))
    }
    const [full, comment, tagStart, attrName, eq, attrVal, boolAttr, tagEnd, entity] = m
    if (comment) {
      out += `<span class="hl-comment">${escapeHtml(full)}</span>`
    } else if (tagStart) {
      out += `<span class="hl-tag">${escapeHtml(tagStart)}</span>`
    } else if (attrName && eq && attrVal) {
      out += `<span class="hl-attr">${escapeHtml(attrName)}</span><span class="hl-punct">${escapeHtml(eq)}</span><span class="hl-str">${escapeHtml(attrVal)}</span>`
    } else if (boolAttr) {
      out += `<span class="hl-attr">${escapeHtml(boolAttr)}</span>`
    } else if (tagEnd) {
      out += `<span class="hl-tag">${escapeHtml(tagEnd)}</span>`
    } else if (entity) {
      out += `<span class="hl-num">${escapeHtml(entity)}</span>`
    }
    lastIdx = m.index + full.length
  }

  if (lastIdx < code.length) {
    out += escapeHtml(code.slice(lastIdx))
  }
  return code.endsWith('\n') ? `${out} ` : out
}

export function buildDomTreeText(doc: Document | null): string {
  if (!doc?.body) return ''
  const lines: string[] = []

  function walk(el: Element, depth: number) {
    const indent = '  '.repeat(depth)
    const tag = el.tagName.toLowerCase()
    const attrs = Array.from(el.attributes)
      .slice(0, 3)
      .map((a) => `${a.name}="${a.value}"`)
      .join(' ')
    const attrStr = attrs ? ` ${attrs}` : ''
    lines.push(`${indent}<${tag}${attrStr}>`)
    for (const child of Array.from(el.children)) {
      walk(child, depth + 1)
    }
  }

  for (const child of Array.from(doc.body.children)) {
    walk(child, 0)
  }
  return lines.join('\n') || '(порожньо)'
}

export function buildSeoPreviewHtml(rawHtml: string): string {
  const parser = new DOMParser()
  const parsed = parser.parseFromString(rawHtml, 'text/html')

  const title = parsed.querySelector('title')?.textContent?.trim() || 'Заголовок сторінки не задано'
  const desc =
    parsed.querySelector('meta[name="description"]')?.getAttribute('content')?.trim() ||
    'Мета-опис (meta description) відсутній...'
  const canonical =
    parsed.querySelector('link[rel="canonical"]')?.getAttribute('href')?.trim() ||
    'https://kostyl.dev/article'
  const robots = parsed.querySelector('meta[name="robots"]')?.getAttribute('content')?.trim() || ''

  const ogTitle =
    parsed.querySelector('meta[property="og:title"]')?.getAttribute('content')?.trim() || title
  const ogDesc =
    parsed.querySelector('meta[property="og:description"]')?.getAttribute('content')?.trim() || desc
  const ogImage =
    parsed.querySelector('meta[property="og:image"]')?.getAttribute('content')?.trim() || ''
  const ogType =
    parsed.querySelector('meta[property="og:type"]')?.getAttribute('content')?.trim() || ''

  const ldScript = parsed.querySelector('script[type="application/ld+json"]')?.textContent?.trim()
  let ldBadge = ''
  if (ldScript) {
    try {
      const json = JSON.parse(ldScript)
      const type = json['@type'] || 'Unknown'
      ldBadge = `<div class="ld-ok">✓ JSON-LD валідний · @type: <strong>${escapeHtml(String(type))}</strong></div>`
    } catch {
      ldBadge = `<div class="ld-err">✗ Помилка синтаксису JSON-LD</div>`
    }
  }

  const microItems = parsed.querySelectorAll('[itemscope]').length
  const microProps = parsed.querySelectorAll('[itemprop]').length
  const microBadge =
    microItems > 0
      ? `<div class="ld-ok">✓ Microdata знайдено · itemscope: ${microItems}, itemprop: ${microProps}</div>`
      : ''

  return `
    <div class="seo-wrap">
      <div class="seo-card">
        <div class="seo-eyebrow">GOOGLE SEARCH SNIPPET</div>
        <div class="g-url">${escapeHtml(canonical)}</div>
        <div class="g-title">${escapeHtml(title)}</div>
        <div class="g-desc">${escapeHtml(desc)}</div>
        ${robots ? `<div class="g-meta">robots: <code>${escapeHtml(robots)}</code></div>` : ''}
      </div>

      <div class="seo-card tg-card">
        <div class="seo-eyebrow">TELEGRAM / OPEN GRAPH PREVIEW</div>
        <div class="tg-box">
          <div class="tg-site">kostyl.dev ${ogType ? `· ${escapeHtml(ogType)}` : ''}</div>
          <div class="tg-title">${escapeHtml(ogTitle)}</div>
          <div class="tg-desc">${escapeHtml(ogDesc)}</div>
          ${ogImage ? `<div class="tg-img">og:image → ${escapeHtml(ogImage)}</div>` : ''}
        </div>
      </div>

      ${ldBadge}
      ${microBadge}
    </div>
  `
}

export const SEO_PREVIEW_CSS = `
  body { margin: 0; padding: 20px; background: #f8fafc; font-family: system-ui, -apple-system, sans-serif; color: #0f172a; }
  .seo-wrap { display: flex; flex-direction: column; gap: 14px; max-width: 560px; margin: 0 auto; }
  .seo-card { background: #fff; border: 1px solid #e2e8f0; border-radius: 12px; padding: 16px 18px; box-shadow: 0 4px 14px rgba(15,23,42,0.05); }
  .seo-eyebrow { font-size: 10px; font-weight: 800; letter-spacing: 0.08em; color: #94a3b8; margin-bottom: 8px; }
  .g-url { font-size: 12px; color: #166534; margin-bottom: 2px; word-break: break-all; }
  .g-title { font-size: 18px; color: #1d4ed8; font-weight: 600; margin-bottom: 4px; }
  .g-desc { font-size: 13px; color: #475569; line-height: 1.5; }
  .g-meta { margin-top: 8px; font-size: 12px; color: #64748b; }
  .tg-box { border-left: 3px solid #0284c7; padding-left: 12px; }
  .tg-site { font-size: 12px; font-weight: 700; color: #0284c7; }
  .tg-title { font-size: 14px; font-weight: 700; color: #0f172a; margin: 2px 0; }
  .tg-desc { font-size: 13px; color: #475569; }
  .tg-img { margin-top: 8px; padding: 8px 10px; border-radius: 6px; background: #e0f2fe; color: #0369a1; font-size: 12px; font-family: monospace; word-break: break-all; }
  .ld-ok { padding: 10px 14px; border-radius: 8px; background: #dcfce7; color: #166534; font-size: 13px; border: 1px solid #86efac; }
  .ld-err { padding: 10px 14px; border-radius: 8px; background: #fee2e2; color: #991b1b; font-size: 13px; border: 1px solid #fca5a5; }
`
