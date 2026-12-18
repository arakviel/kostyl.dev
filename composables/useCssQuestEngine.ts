export interface CheckCriterion {
  label: string
  passed: boolean
}

export interface CheckContext {
  rawCss: string
  doc: Document | null
  win: Window | null
  getProp: (selector: string | null, prop: string) => string | null
  getAllProps: (prop: string) => string[]
}

export type QuestControlType =
  | 'root-font-size'
  | 'viewport-width'
  | 'box-xray'
  | 'container-width'
  | 'mobile-bar'
  | 'color-scheme'
  | 'compare-curtain'
  | 'device-presets'

export interface QuestLevel {
  id: number
  slug: string
  title: string
  category: string
  difficulty: 'Базовий' | 'Середній' | 'Просунутий'
  story: string
  task: string
  /** Режим редагування декларацій всередині одного селектора */
  selectorMode?: {
    before: string
    after: string
    targetSelector: string
  }
  /** Режим DOM-снайпера: студент вводить лише CSS-селектор */
  selectorOnlyMode?: {
    /** Текст-приклад або підказка формату селектора */
    placeholder?: string
    /** Селектор, який позначає цільові елементи на сцені (для пульсації) */
    targetMatchSelector: string
    /** Декларація, що застосовується до вибраних студентом елементів */
    highlightDeclaration?: string
  }
  /** Опціональний компактний HTML-снипет, щоб бачити класи/теги прямо в консолі */
  htmlPreviewCode?: string
  /** Початковий код у редакторі */
  initialCode: string
  /** Еталонне рішення */
  solution: string
  /** Покрокові підказки */
  hints: string[]
  /** HTML-розмітка сцени */
  html: string
  /** Базові стилі сцени (ізольовані в iframe) */
  baseCss: string
  /** Спеціальний інтерактивний контролер на прев'ю */
  control?: QuestControlType
  /** Текст для живого індикатора (опціонально) */
  liveMetric?: (doc: Document, win: Window) => string
  /** Перевірка рішення */
  check: (ctx: CheckContext) => CheckCriterion[]
}

export interface QuestGameMeta {
  id: string
  icon: string
  name: string
  subtitle: string
  route: string
  lessonRoute: string
  storageKey: string
  accent: string
  totalLevels: number
}

export const CSS_QUEST_GAMES: QuestGameMeta[] = [
  {
    id: 'selectors',
    icon: 'i-lucide-crosshair',
    name: 'SelectorQuest',
    subtitle: 'Селектори та специфічність',
    route: '/games/css-selectors',
    lessonRoute: '/html-css/css-intro-selectors',
    storageKey: 'kostyl-selectorquest-v1',
    accent: '#8b5cf6',
    totalLevels: 20,
  },
  {
    id: 'box-model',
    icon: 'i-lucide-box',
    name: 'BoxQuest',
    subtitle: 'Блокова модель та Box Sizing',
    route: '/games/css-box-model',
    lessonRoute: '/html-css/css-box-model',
    storageKey: 'kostyl-boxquest-v1',
    accent: '#0ea5e9',
    totalLevels: 18,
  },
  {
    id: 'sizing',
    icon: 'i-lucide-ruler',
    name: 'SizeQuest',
    subtitle: 'Одиниці та функції розмірів',
    route: '/games/css-sizing',
    lessonRoute: '/html-css/10a.css-sizing',
    storageKey: 'kostyl-sizequest-v1',
    accent: '#10b981',
    totalLevels: 18,
  },
  {
    id: 'typography',
    icon: 'i-lucide-type',
    name: 'TypoQuest',
    subtitle: 'CSS Типографіка',
    route: '/games/css-typography',
    lessonRoute: '/html-css/css-typography',
    storageKey: 'kostyl-typoquest-v1',
    accent: '#d97706',
    totalLevels: 16,
  },
  {
    id: 'colors',
    icon: 'i-lucide-palette',
    name: 'ColorQuest',
    subtitle: 'Кольори, градієнти та фони',
    route: '/games/css-colors',
    lessonRoute: '/html-css/css-colors-backgrounds',
    storageKey: 'kostyl-colorquest-v1',
    accent: '#ec4899',
    totalLevels: 18,
  },
  {
    id: 'shadows',
    icon: 'i-lucide-layers-2',
    name: 'ShadowLab',
    subtitle: 'Тіні, фільтри та Glassmorphism',
    route: '/games/css-shadows',
    lessonRoute: '/html-css/12b.css-shadows-filters',
    storageKey: 'kostyl-shadowlab-v1',
    accent: '#6366f1',
    totalLevels: 18,
  },
  {
    id: 'flexbox',
    icon: 'i-lucide-bot',
    name: 'FlexBots',
    subtitle: 'Flexbox — роботи на платформах',
    route: '/games/css-flexbox',
    lessonRoute: '/html-css/css-flexbox-fundamentals',
    storageKey: 'kostyl-flexbots-v1',
    accent: '#14b8a6',
    totalLevels: 20,
  },
  {
    id: 'grid',
    icon: 'i-lucide-grid-3x3',
    name: 'GridCity',
    subtitle: 'CSS Grid — 2D-будівництво',
    route: '/games/css-grid',
    lessonRoute: '/html-css/css-layout-grid',
    storageKey: 'kostyl-gridcity-v1',
    accent: '#84cc16',
    totalLevels: 20,
  },
  {
    id: 'positioning',
    icon: 'i-lucide-search',
    name: 'PosDetective',
    subtitle: 'Позиціонування та z-index',
    route: '/games/css-positioning',
    lessonRoute: '/html-css/css-positioning',
    storageKey: 'kostyl-posdetective-v1',
    accent: '#ef4444',
    totalLevels: 18,
  },
  {
    id: 'motion',
    icon: 'i-lucide-play',
    name: 'MotionStudio',
    subtitle: 'Анімації, transform та transition',
    route: '/games/css-motion',
    lessonRoute: '/html-css/css-animations-transitions',
    storageKey: 'kostyl-motionstudio-v1',
    accent: '#f97316',
    totalLevels: 18,
  },
  {
    id: 'responsive',
    icon: 'i-lucide-smartphone',
    name: 'ResponsiveLab',
    subtitle: 'Media & Container Queries',
    route: '/games/css-responsive',
    lessonRoute: '/html-css/css-responsive-media-queries',
    storageKey: 'kostyl-responsivelab-v1',
    accent: '#06b6d4',
    totalLevels: 18,
  },
  {
    id: 'modern',
    icon: 'i-lucide-zap',
    name: 'ModernCSS',
    subtitle: 'Nesting, :has(), @layer, @scope',
    route: '/games/css-modern',
    lessonRoute: '/html-css/css-modern-features',
    storageKey: 'kostyl-moderncss-v1',
    accent: '#3b82f6',
    totalLevels: 18,
  },
  {
    id: 'forms',
    icon: 'i-lucide-accessibility',
    name: 'FormClinic',
    subtitle: 'Форми, стани та A11y',
    route: '/games/css-forms',
    lessonRoute: '/html-css/css-forms-interactive-states',
    storageKey: 'kostyl-formclinic-v1',
    accent: '#eab308',
    totalLevels: 18,
  },
]

export const PAPER_BASE = `
  *, *::before, *::after { box-sizing: border-box; }
  html { font-size: var(--sim-root-size, 16px); }
  body {
    margin: 0;
    padding: 28px;
    font-family: system-ui, -apple-system, 'Segoe UI', Roboto, sans-serif;
    color: #1c1917;
    background: #faf8f5;
    min-height: 100vh;
    display: flex;
    align-items: center;
    justify-content: center;
    transition: font-size 0.2s ease;
  }
  .sheet {
    width: 100%;
    max-width: 680px;
    background: #ffffff;
    border: 1px solid #e7e2da;
    border-radius: 12px;
    padding: 28px;
    box-shadow: 0 10px 30px rgba(28, 25, 23, 0.06);
  }
  .label {
    font-family: ui-monospace, SFMono-Regular, Menlo, monospace;
    font-size: 11px;
    text-transform: uppercase;
    letter-spacing: 0.08em;
    color: #a8a29e;
    margin-bottom: 12px;
    display: block;
  }
`

export function stripCssComments(css: string): string {
  return css.replace(/\/\*[\s\S]*?\*\//g, '')
}

export function createCssInspector(rawCss: string, targetSelector?: string) {
  const clean = stripCssComments(rawCss)
  const fullCss = targetSelector ? `${targetSelector} {\n${clean}\n}` : clean

  const blocks: Array<{ selector: string; props: Map<string, string> }> = []
  const blockRegex = /([^{}]+)\{([^{}]*)\}/g
  let match: RegExpExecArray | null

  while ((match = blockRegex.exec(fullCss)) !== null) {
    const selector = match[1].trim().replace(/\s+/g, ' ')
    const body = match[2]
    const props = new Map<string, string>()

    for (const decl of body.split(';')) {
      const colonIdx = decl.indexOf(':')
      if (colonIdx === -1) continue
      const key = decl.slice(0, colonIdx).trim().toLowerCase()
      const val = decl.slice(colonIdx + 1).trim().replace(/!important/gi, '').trim()
      if (key && val) {
        props.set(key, val)
      }
    }
    blocks.push({ selector, props })
  }

  function getProp(selector: string | null, prop: string): string | null {
    const p = prop.toLowerCase()
    if (!selector) {
      for (let i = blocks.length - 1; i >= 0; i--) {
        if (blocks[i].props.has(p)) {
          return blocks[i].props.get(p) ?? null
        }
      }
      return null
    }
    const normTarget = selector.trim().replace(/\s+/g, ' ')
    for (let i = blocks.length - 1; i >= 0; i--) {
      const sels = blocks[i].selector.split(',').map((s) => s.trim())
      if (sels.includes(normTarget) && blocks[i].props.has(p)) {
        return blocks[i].props.get(p) ?? null
      }
    }
    return null
  }

  function getAllProps(prop: string): string[] {
    const p = prop.toLowerCase()
    const res: string[] = []
    for (const b of blocks) {
      const v = b.props.get(p)
      if (v) res.push(v)
    }
    return res
  }

  return { getProp, getAllProps }
}

export function escapeHtml(str: string): string {
  return str.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;')
}

function highlightCssValue(val: string): string {
  const tokenRegex =
    /('(?:\\.|[^'\\])*'|"(?:\\.|[^"\\])*")|(\b(?:var|clamp|calc|min|max|fit-content|minmax|repeat|rgb|rgba|hsl|hsla|oklch|linear-gradient|radial-gradient|conic-gradient|repeating-linear-gradient|blur|brightness|contrast|grayscale|hue-rotate|drop-shadow|sepia|saturate|invert|translate|translateX|translateY|rotate|rotateX|rotateY|scale|skew|skewX|perspective|cubic-bezier|steps|color-mix|light-dark|url)\b(?=\())|(#[0-9a-fA-F]{3,8}\b)|(--[a-zA-Z0-9_-]+)|(-?\d*\.?\d+(?:rem|em|px|ch|lh|rlh|vw|vh|dvh|svh|lvh|cqw|cqh|cqi|fr|%|deg|turn|s|ms)?\b)|([(),/])/g

  let out = ''
  let lastIdx = 0
  let m: RegExpExecArray | null

  while ((m = tokenRegex.exec(val)) !== null) {
    if (m.index > lastIdx) {
      out += `<span class="hl-val">${escapeHtml(val.slice(lastIdx, m.index))}</span>`
    }
    const [full, strTok, fnTok, hexTok, varTok, numTok, punctTok] = m
    if (strTok) out += `<span class="hl-str">${escapeHtml(full)}</span>`
    else if (fnTok) out += `<span class="hl-fn">${escapeHtml(full)}</span>`
    else if (hexTok) out += `<span class="hl-hex">${escapeHtml(full)}</span>`
    else if (varTok) out += `<span class="hl-var">${escapeHtml(full)}</span>`
    else if (numTok) out += `<span class="hl-num">${escapeHtml(full)}</span>`
    else if (punctTok) out += `<span class="hl-punct">${escapeHtml(full)}</span>`
    lastIdx = m.index + full.length
  }

  if (lastIdx < val.length) {
    out += `<span class="hl-val">${escapeHtml(val.slice(lastIdx))}</span>`
  }
  return out
}

export function highlightCss(code: string, selectorOnly = false): string {
  if (selectorOnly) {
    const out = code
      .split('\n')
      .map((line) => `<span class="hl-sel">${escapeHtml(line)}</span>`)
      .join('\n')
    return code.endsWith('\n') ? `${out} ` : out
  }

  const commentRegex = /\/\*[\s\S]*?\*\//g
  let result = ''
  let lastIndex = 0
  let match: RegExpExecArray | null

  const highlightSegment = (seg: string): string => {
    return seg
      .split('\n')
      .map((line) => {
        const openBraceIdx = line.indexOf('{')
        if (openBraceIdx !== -1) {
          const before = line.slice(0, openBraceIdx)
          const after = line.slice(openBraceIdx + 1)
          return `<span class="hl-sel">${escapeHtml(before)}</span><span class="hl-punct">{</span>${escapeHtml(after)}`
        }
        if (line.trim() === '}') {
          return `<span class="hl-punct">${escapeHtml(line)}</span>`
        }

        const declMatch = line.match(/^(\s*)(--?[a-zA-Z-][a-zA-Z0-9-]*)(\s*:\s*)(.*?)(;?\s*)$/)
        if (declMatch) {
          const [, indent, prop, colon, val, semi] = declMatch
          const propClass = prop.startsWith('--') ? 'hl-var' : 'hl-prop'
          return (
            escapeHtml(indent) +
            `<span class="${propClass}">${escapeHtml(prop)}</span>` +
            `<span class="hl-punct">${escapeHtml(colon)}</span>` +
            highlightCssValue(val) +
            `<span class="hl-punct">${escapeHtml(semi)}</span>`
          )
        }

        return escapeHtml(line)
      })
      .join('\n')
  }

  while ((match = commentRegex.exec(code)) !== null) {
    if (match.index > lastIndex) {
      result += highlightSegment(code.slice(lastIndex, match.index))
    }
    result += `<span class="hl-comment">${escapeHtml(match[0])}</span>`
    lastIndex = match.index + match[0].length
  }

  if (lastIndex < code.length) {
    result += highlightSegment(code.slice(lastIndex))
  }

  return code.endsWith('\n') ? `${result} ` : result
}
