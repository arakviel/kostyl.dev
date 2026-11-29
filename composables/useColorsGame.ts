import { PAPER_BASE, type QuestLevel } from './useCssQuestEngine'

const CHECKER_STAGE_CSS = `
  ${PAPER_BASE}
  body {
    background-color: #f8fafc;
    background-image:
      linear-gradient(45deg, #e2e8f0 25%, transparent 25%),
      linear-gradient(-45deg, #e2e8f0 25%, transparent 25%),
      linear-gradient(45deg, transparent 75%, #e2e8f0 75%),
      linear-gradient(-45deg, transparent 75%, #e2e8f0 75%);
    background-size: 20px 20px;
    background-position: 0 0, 0 10px, 10px -10px, -10px 0;
  }
`

const HERO_SVG_BG = `url("data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' width='600' height='360' viewBox='0 0 600 360'%3E%3Cdefs%3E%3ClinearGradient id='g' x1='0' y1='0' x2='1' y2='1'%3E%3Cstop offset='0%25' stop-color='%23f43f5e'/%3E%3Cstop offset='50%25' stop-color='%23f59e0b'/%3E%3Cstop offset='100%25' stop-color='%23ec4899'/%3E%3C/linearGradient%3E%3C/defs%3E%3Crect width='600' height='360' fill='url(%23g)'/%3E%3Ccircle cx='140' cy='110' r='90' fill='rgba(255,255,255,0.22)'/%3E%3Ccircle cx='470' cy='250' r='130' fill='rgba(255,255,255,0.18)'/%3E%3Cpath d='M0 280 Q150 210 300 260 T600 230 L600 360 L0 360 Z' fill='rgba(255,255,255,0.25)'/%3E%3C/svg%3E")`

export const COLORS_LEVELS: QuestLevel[] = [
  // 1. HEX та контраст
  {
    id: 1,
    slug: 'hex-contrast',
    title: 'HEX та контрастність',
    category: 'HEX / color',
    difficulty: 'Базовий',
    story:
      'Сірий текст на світло-сірому фоні порушує вимоги доступності WCAG (контраст менше 4.5:1). Виправимо картку за допомогою HEX-кольорів.',
    task: 'Задайте для .badge контрастну пару кольорів у форматі HEX: темний фон і світлий текст.',
    selectorMode: { before: '.badge {', after: '}', targetSelector: '.badge' },
    initialCode: '  background-color: #e2e8f0;\n  color: #cbd5e1;',
    solution: '  background-color: #0f172a;\n  color: #f8fafc;',
    hints: [
      'HEX-колір починається з # і містить 3 або 6 шістнадцяткових символів (0–9, a–f).',
      'Наприклад: background-color: #0f172a; color: #ffffff;',
    ],
    html: `
      <div class="sheet" style="text-align:center;">
        <span class="label">Перевірка контрасту</span>
        <div class="badge">WCAG AA · Читабельний бейдж</div>
      </div>
    `,
    baseCss: `
      ${CHECKER_STAGE_CSS}
      .badge {
        display: inline-block;
        padding: 14px 24px;
        border-radius: 10px;
        font-weight: 700;
        font-size: 1rem;
      }
    `,
    check: ({ getProp, doc, win }) => {
      const bgRaw = (getProp('.badge', 'background-color') || getProp('.badge', 'background') || '').trim()
      const colRaw = (getProp('.badge', 'color') || '').trim()
      const isHex = (v: string) => /^#([0-9a-f]{3}|[0-9a-f]{6})$/i.test(v)
      const el = doc?.querySelector('.badge')
      const st = el && win ? win.getComputedStyle(el) : null
      const changed =
        st &&
        st.backgroundColor !== 'rgb(226, 232, 240)' &&
        st.color !== 'rgb(203, 213, 225)' &&
        st.backgroundColor !== st.color

      return [
        { label: 'background-color задано у HEX (#...)', passed: isHex(bgRaw) },
        { label: 'color задано у HEX (#...)', passed: isHex(colRaw) },
        { label: 'Колір тексту відрізняється від фону', passed: Boolean(changed) },
      ]
    },
  },

  // 2. currentColor
  {
    id: 2,
    slug: 'current-color',
    title: 'Магія currentColor',
    category: 'currentColor',
    difficulty: 'Базовий',
    story:
      'У нас є дві контурні кнопки різних кольорів (.primary та .danger). Замість того щоб дублювати колір у border-color для кожної, використайте ключове слово currentColor!',
    task: 'Налаштуйте рамку .outline-btn так, щоб вона автоматично брала поточний колір тексту самої кнопки без дублювання кольорів.',
    selectorMode: { before: '.outline-btn {', after: '}', targetSelector: '.outline-btn' },
    initialCode: '  border: 2px solid #94a3b8;',
    solution: '  border: 2px solid currentColor;',
    hints: [
      'Ключове слово currentColor бере поточне значення властивості color того ж елемента.',
      'Напишіть: border: 2px solid currentColor; або border-color: currentColor;',
    ],
    html: `
      <div class="sheet" style="display:flex;gap:14px;justify-content:center;flex-wrap:wrap;">
        <button class="outline-btn primary" type="button">Зберегти</button>
        <button class="outline-btn danger" type="button">Видалити</button>
      </div>
    `,
    baseCss: `
      ${CHECKER_STAGE_CSS}
      .outline-btn {
        padding: 10px 20px;
        border-radius: 8px;
        background: transparent;
        font-weight: 700;
        font-size: 0.95rem;
        cursor: pointer;
      }
      .primary { color: #db2777; }
      .danger { color: #dc2626; }
    `,
    check: ({ getProp, doc, win }) => {
      const b = (getProp('.outline-btn', 'border') || '').toLowerCase()
      const bc = (getProp('.outline-btn', 'border-color') || '').toLowerCase()
      const usesCurrent = b.includes('currentcolor') || bc.includes('currentcolor')
      const btn = doc?.querySelector('.primary')
      const st = btn && win ? win.getComputedStyle(btn) : null
      const matched = st ? st.borderTopColor === st.color : false

      return [
        { label: 'Використано ключове слово currentColor', passed: usesCurrent },
        { label: 'Колір рамки автоматично збігається з кольором тексту', passed: matched },
      ]
    },
  },

  // 3. RGB / RGBA напівпрозорий оверлей
  {
    id: 3,
    slug: 'rgba-overlay',
    title: 'Напівпрозорий оверлей (rgba)',
    category: 'rgba() / rgb()',
    difficulty: 'Базовий',
    story:
      'Білий текст лежить просто на яскравому фоні і погано читається. Додамо напівпрозору темну підкладку через rgba() або сучасний синтаксис rgb(0 0 0 / 0.6).',
    task: 'Задайте для .overlay напівпрозорий темний фон у форматі RGB з альфа-каналом у діапазоні від 0.35 до 0.85.',
    selectorMode: { before: '.overlay {', after: '}', targetSelector: '.overlay' },
    initialCode: '  ',
    solution: '  background-color: rgba(15, 23, 42, 0.7);',
    hints: [
      'Синтаксис rgba(R, G, B, alpha) або сучасний rgb(15 23 42 / 0.7).',
      'Наприклад: background-color: rgba(0, 0, 0, 0.65);',
    ],
    html: `
      <div class="banner">
        <div class="overlay">
          <h3>Фестиваль веб-дизайну</h3>
          <p>Тепер текст на банері легко читається</p>
        </div>
      </div>
    `,
    baseCss: `
      ${CHECKER_STAGE_CSS}
      .banner {
        width: 100%;
        max-width: 520px;
        border-radius: 14px;
        overflow: hidden;
        background-image: ${HERO_SVG_BG};
        background-size: cover;
        padding: 28px;
      }
      .overlay {
        padding: 20px 24px;
        border-radius: 10px;
        color: #ffffff;
      }
      .overlay h3 { margin: 0 0 6px; font-size: 1.3rem; }
      .overlay p { margin: 0; font-size: 0.95rem; }
    `,
    check: ({ getProp, doc, win }) => {
      const raw = (getProp('.overlay', 'background-color') || getProp('.overlay', 'background') || '').trim().toLowerCase()
      const usesRgb = /rgba?\(/.test(raw)
      const el = doc?.querySelector('.overlay')
      const bg = el && win ? win.getComputedStyle(el).backgroundColor : ''
      const alphaMatch = bg.match(/rgba\([^,]+,[^,]+,[^,]+,\s*([\d.]+)\)/)
      const alpha = alphaMatch ? parseFloat(alphaMatch[1]) : 1

      return [
        { label: 'Використано rgb() або rgba() з альфа-каналом', passed: usesRgb },
        { label: 'Прозорість у діапазоні 0.35 – 0.85', passed: alpha >= 0.35 && alpha <= 0.85 },
      ]
    },
  },

  // 4. HSL — кольори для людей
  {
    id: 4,
    slug: 'hsl-palette',
    title: 'Кольори для людей (hsl)',
    category: 'hsl()',
    difficulty: 'Базовий',
    story:
      'У HSL легко створювати відтінки одного кольору: достатньо залишити однаковий Hue (тон) і змінити лише Lightness (світлість).',
    task: 'Задайте фон у форматі HSL для обох карток: для .card-light — світлий відтінок (висока світлість), а для .card-accent — насичений акцентний колір.',
    initialCode: `.card-light {\n  \n}\n\n.card-accent {\n  \n}`,
    solution: `.card-light {\n  background-color: hsl(330, 85%, 94%);\n}\n\n.card-accent {\n  background-color: hsl(330, 80%, 50%);\n}`,
    hints: [
      'Синтаксис: hsl(тон, насиченість%, світлість%) або hsl(330 80% 50%).',
      'Для .card-light оберіть світлість 90%–96%, для .card-accent — 45%–55%.',
    ],
    html: `
      <div class="sheet" style="display:grid;gap:12px;">
        <span class="label">Гармонійна пара у HSL</span>
        <div class="card-light">Світлий фон картки (HSL high L)</div>
        <div class="card-accent">Насичений акцентний блок (HSL mid L)</div>
      </div>
    `,
    baseCss: `
      ${CHECKER_STAGE_CSS}
      .card-light {
        padding: 16px;
        border-radius: 8px;
        color: #1e293b;
        font-weight: 600;
        border: 1px solid #e2e8f0;
      }
      .card-accent {
        padding: 16px;
        border-radius: 8px;
        color: #ffffff;
        font-weight: 700;
      }
    `,
    check: ({ getProp }) => {
      const lRaw = (getProp('.card-light', 'background-color') || getProp('.card-light', 'background') || '').toLowerCase()
      const aRaw = (getProp('.card-accent', 'background-color') || getProp('.card-accent', 'background') || '').toLowerCase()
      return [
        { label: '.card-light використовує hsl() / hsla()', passed: /hsla?\(/.test(lRaw) },
        { label: '.card-accent використовує hsl() / hsla()', passed: /hsla?\(/.test(aRaw) },
      ]
    },
  },

  // 5. OKLCH
  {
    id: 5,
    slug: 'oklch-modern',
    title: 'Сучасний стандарт: oklch()',
    category: 'oklch()',
    difficulty: 'Середній',
    story:
      'На відміну від HSL, колірна модель OKLCH є перцептивно рівномірною: однаковий параметр Lightness (L) дає однакову видиму яскравість для жовтого, синього й рожевого.',
    task: 'Задайте для .chroma-pill яскравий фон у сучасній перцептивній колірній моделі OKLCH.',
    selectorMode: { before: '.chroma-pill {', after: '}', targetSelector: '.chroma-pill' },
    initialCode: '  ',
    solution: '  background-color: oklch(0.62 0.24 345);',
    hints: [
      'Перший параметр L — яскравість (0–1 або 0%–100%), другий C — насиченість (0–0.37), третій H — кут тону (0–360).',
      'Наприклад: background-color: oklch(0.62 0.24 345);',
    ],
    html: `
      <div class="sheet" style="text-align:center;">
        <span class="label">Wide-gamut OKLCH</span>
        <div class="chroma-pill">OKLCH Accent Badge</div>
      </div>
    `,
    baseCss: `
      ${CHECKER_STAGE_CSS}
      .chroma-pill {
        display: inline-block;
        padding: 14px 28px;
        border-radius: 999px;
        color: #ffffff;
        font-weight: 700;
        background-color: #94a3b8;
      }
    `,
    check: ({ getProp }) => {
      const raw = (getProp('.chroma-pill', 'background-color') || getProp('.chroma-pill', 'background') || '').trim().toLowerCase()
      const ok = /^oklch\(\s*[\d.]+%?\s+[\d.]+\s+[\d.]+(?:deg)?(?:\s*\/\s*[\d.]+%?)?\s*\)$/.test(raw)
      return [
        { label: 'Задано валідний колір у форматі oklch(L C H)', passed: ok },
      ]
    },
  },

  // 6. opacity vs rgba
  {
    id: 6,
    slug: 'opacity-vs-rgba',
    title: 'Пастка opacity vs rgba()',
    category: 'opacity vs rgba',
    difficulty: 'Середній',
    story:
      'Розробник хотів зробити фон картки напівпрозорим і написав opacity: 0.3. Але opacity робить прозорим УЕСЬ елемент разом із текстом!',
    task: 'Поверніть .glass-card повну непрозорість для тексту, а напівпрозорим (альфа 0.25–0.9) зробіть лише її фон.',
    selectorMode: { before: '.glass-card {', after: '}', targetSelector: '.glass-card' },
    initialCode: '  background-color: #ffffff;\n  opacity: 0.3;',
    solution: '  background-color: rgba(255, 255, 255, 0.78);\n  opacity: 1;',
    hints: [
      'opacity впливає на всіх нащадків елемента.',
      'Встановіть opacity: 1 (або видаліть рядок) і задайте background-color: rgba(255, 255, 255, 0.75);',
    ],
    html: `
      <div class="glass-card">
        <h3>Чіткий текст на прозорому фоні</h3>
        <p>Фон просвічує шахівницю, але текст залишається максимально контрастним!</p>
      </div>
    `,
    baseCss: `
      ${CHECKER_STAGE_CSS}
      .glass-card {
        max-width: 460px;
        padding: 24px;
        border-radius: 14px;
        border: 1px solid rgba(15, 23, 42, 0.15);
        color: #0f172a;
      }
      .glass-card h3 { margin: 0 0 8px; }
      .glass-card p { margin: 0; line-height: 1.55; }
    `,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.glass-card')
      const st = el && win ? win.getComputedStyle(el) : null
      const op = st ? parseFloat(st.opacity) : 0
      const bg = st?.backgroundColor || ''
      const alphaMatch = bg.match(/rgba\([^,]+,[^,]+,[^,]+,\s*([\d.]+)\)/)
      const alpha = alphaMatch ? parseFloat(alphaMatch[1]) : 1

      return [
        { label: 'Текст не прозорий (opacity: 1)', passed: op >= 0.99 },
        { label: 'Фон напівпрозорий (alpha від 0.25 до 0.9)', passed: alpha >= 0.25 && alpha <= 0.9 },
      ]
    },
  },

  // 7. linear-gradient
  {
    id: 7,
    slug: 'linear-gradient',
    title: 'Лінійний градієнт',
    category: 'linear-gradient()',
    difficulty: 'Базовий',
    story:
      'Градієнти в CSS — це фактично згенеровані браузером зображення (background-image). Оформимо hero-картку діагональним градієнтом.',
    task: 'Оформіть фон .grad-hero лінійним градієнтом щонайменше з двох кольорів, явно вказавши кут у градусах або напрямок переходу.',
    selectorMode: { before: '.grad-hero {', after: '}', targetSelector: '.grad-hero' },
    initialCode: '  ',
    solution: '  background: linear-gradient(135deg, #ec4899, #8b5cf6);',
    hints: [
      'Синтаксис: background: linear-gradient(135deg, #ec4899, #8b5cf6);',
      'Кут може бути в deg (напр. 135deg) або напрямком (to right, to bottom right).',
    ],
    html: `
      <div class="grad-hero">
        <h2>Лінійний градієнт</h2>
        <p>Плавний перехід кольорів без жодного PNG-файлу</p>
      </div>
    `,
    baseCss: `
      ${CHECKER_STAGE_CSS}
      .grad-hero {
        width: 100%;
        max-width: 520px;
        padding: 36px 28px;
        border-radius: 16px;
        color: #ffffff;
        background: #334155;
      }
      .grad-hero h2 { margin: 0 0 8px; font-size: 1.6rem; }
      .grad-hero p { margin: 0; opacity: 0.9; }
    `,
    check: ({ getProp, doc, win }) => {
      const raw = (getProp('.grad-hero', 'background') || getProp('.grad-hero', 'background-image') || '').toLowerCase()
      const el = doc?.querySelector('.grad-hero')
      const bgImg = el && win ? win.getComputedStyle(el).backgroundImage : ''
      const hasAngleOrDir = /deg|to\s+(right|left|top|bottom)/.test(raw)
      return [
        { label: 'Застосовано linear-gradient()', passed: bgImg.includes('linear-gradient') },
        { label: 'Вказано кут або напрямок (наприклад, 135deg або to right)', passed: hasAngleOrDir },
      ]
    },
  },

  // 8. radial-gradient
  {
    id: 8,
    slug: 'radial-gradient',
    title: 'Ефект сяйва (radial-gradient)',
    category: 'radial-gradient()',
    difficulty: 'Середній',
    story:
      'Радіальний градієнт розходиться від центру назовні — ідеально для світлових плям і glow-ефектів на темних сторінках.',
    task: 'Створіть на .spotlight ефект світлової плями за допомогою радіального градієнта від яскравого центру до темного краю.',
    selectorMode: { before: '.spotlight {', after: '}', targetSelector: '.spotlight' },
    initialCode: '  ',
    solution: '  background: radial-gradient(circle at center, #ec4899 0%, #1e1b4b 75%);',
    hints: [
      'Синтаксис: background: radial-gradient(circle, #ec4899, #0f172a);',
    ],
    html: `
      <div class="spotlight">
        <span>Radial Glow</span>
      </div>
    `,
    baseCss: `
      ${CHECKER_STAGE_CSS}
      .spotlight {
        width: 100%;
        max-width: 460px;
        height: 220px;
        border-radius: 16px;
        background: #0f172a;
        color: #ffffff;
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 1.35rem;
        font-weight: 800;
        letter-spacing: 0.04em;
      }
    `,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.spotlight')
      const bgImg = el && win ? win.getComputedStyle(el).backgroundImage : ''
      return [
        { label: 'Застосовано radial-gradient()', passed: bgImg.includes('radial-gradient') },
      ]
    },
  },

  // 9. conic-gradient
  {
    id: 9,
    slug: 'conic-gradient',
    title: 'Кругова діаграма (conic-gradient)',
    category: 'conic-gradient()',
    difficulty: 'Середній',
    story:
      'Конічний градієнт обертає кольори навколо центральної точки — за 1 рядок CSS можна створити кругову діаграму прогресу без SVG чи Canvas!',
    task: 'Перетворіть коло .pie на кругову діаграму прогресу за допомогою конічного градієнта з різкою межею між секторами на позначці 70% (або 252deg).',
    selectorMode: { before: '.pie {', after: '}', targetSelector: '.pie' },
    initialCode: '  ',
    solution: '  background: conic-gradient(#ec4899 0% 70%, #e2e8f0 70% 100%);',
    hints: [
      'Щоб межа між секторами була чіткою, обидва кольори зупиняються на 70%.',
      'Наприклад: background: conic-gradient(#ec4899 0% 70%, #e2e8f0 70% 100%);',
    ],
    html: `
      <div class="sheet" style="display:flex;align-items:center;justify-content:center;gap:20px;">
        <div class="pie"></div>
        <div>
          <div style="font-size:1.4rem;font-weight:800;">70%</div>
          <div style="color:#64748b;font-size:0.88rem;">Виконання курсу</div>
        </div>
      </div>
    `,
    baseCss: `
      ${CHECKER_STAGE_CSS}
      .pie {
        width: 130px;
        height: 130px;
        border-radius: 50%;
        background: #e2e8f0;
      }
    `,
    check: ({ getProp, doc, win }) => {
      const raw = (getProp('.pie', 'background') || getProp('.pie', 'background-image') || '').toLowerCase()
      const el = doc?.querySelector('.pie')
      const bgImg = el && win ? win.getComputedStyle(el).backgroundImage : ''
      return [
        { label: 'Застосовано conic-gradient()', passed: bgImg.includes('conic-gradient') },
        { label: 'Вказано зупинку на 70% (або 252deg)', passed: raw.includes('70%') || raw.includes('252deg') },
      ]
    },
  },

  // 10. background-size / position / repeat
  {
    id: 10,
    slug: 'background-cover',
    title: 'Керування фоновим фото',
    category: 'background-size / position',
    difficulty: 'Базовий',
    story:
      'Фонове зображення за замовчуванням повторюється плиткою і не заповнює картку пропорційно. Налаштуємо класичну трійку для hero-фону.',
    task: 'Налаштуйте фонове зображення для .cover-card так, щоб воно пропорційно заповнювало всю площу картки, було вирівняне по центру та не повторювалося плиткою.',
    selectorMode: { before: '.cover-card {', after: '}', targetSelector: '.cover-card' },
    initialCode: '  background-size: 160px;\n  background-repeat: repeat;',
    solution: '  background-size: cover;\n  background-position: center;\n  background-repeat: no-repeat;',
    hints: [
      'Класична зв’язка для фонових фото: background-size: cover; background-position: center; background-repeat: no-repeat;',
    ],
    html: `
      <div class="cover-card">
        <span>Hero Cover</span>
      </div>
    `,
    baseCss: `
      ${CHECKER_STAGE_CSS}
      .cover-card {
        width: 100%;
        max-width: 500px;
        height: 220px;
        border-radius: 14px;
        background-image: ${HERO_SVG_BG};
        color: #ffffff;
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 1.4rem;
        font-weight: 800;
        text-shadow: 0 2px 10px rgba(0,0,0,0.35);
      }
    `,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.cover-card')
      const st = el && win ? win.getComputedStyle(el) : null
      return [
        { label: 'background-size: cover', passed: st?.backgroundSize === 'cover' },
        { label: 'background-position: center (50% 50%)', passed: st?.backgroundPosition === '50% 50%' },
        { label: 'background-repeat: no-repeat', passed: st?.backgroundRepeat === 'no-repeat' },
      ]
    },
  },

  // 11. Множинні фони (Multiple Backgrounds)
  {
    id: 11,
    slug: 'multiple-backgrounds',
    title: 'Множинні фони (шари)',
    category: 'Multiple Backgrounds',
    difficulty: 'Просунутий',
    story:
      'У CSS background-image приймає кілька шарів через кому — перший у списку лежить ЗВЕРХУ! Так можна затемнити фонове фото градієнтом без додаткового HTML-елемента.',
    task: 'Накладіть у .layered-hero два фонові шари через кому: зверху — напівпрозорий темний лінійний градієнт для контрасту тексту, а під ним залиште зображення var(--hero-img).',
    selectorMode: { before: '.layered-hero {', after: '}', targetSelector: '.layered-hero' },
    initialCode: '  background-image: var(--hero-img);',
    solution:
      '  background-image:\n    linear-gradient(rgba(15, 23, 42, 0.55), rgba(15, 23, 42, 0.75)),\n    var(--hero-img);',
    hints: [
      'Перший шар у списку перекриває другий: background-image: linear-gradient(rgba(0,0,0,0.5), rgba(0,0,0,0.7)), var(--hero-img);',
    ],
    html: `
      <div class="layered-hero">
        <h2>Заголовок поверх затемненого фото</h2>
        <p>Без жодного зайвого &lt;div class="overlay"&gt;!</p>
      </div>
    `,
    baseCss: `
      ${CHECKER_STAGE_CSS}
      :root {
        --hero-img: ${HERO_SVG_BG};
      }
      .layered-hero {
        width: 100%;
        max-width: 520px;
        padding: 40px 28px;
        border-radius: 16px;
        background-size: cover;
        background-position: center;
        color: #ffffff;
      }
      .layered-hero h2 { margin: 0 0 8px; }
      .layered-hero p { margin: 0; opacity: 0.92; }
    `,
    check: ({ getProp, doc, win }) => {
      const raw = (getProp('.layered-hero', 'background-image') || getProp('.layered-hero', 'background') || '').toLowerCase()
      const el = doc?.querySelector('.layered-hero')
      const bgImg = el && win ? win.getComputedStyle(el).backgroundImage : ''
      const hasGrad = bgImg.includes('linear-gradient')
      const hasImg = raw.includes('var(--hero-img)')
      const gradBeforeImg = raw.indexOf('linear-gradient') !== -1 && raw.indexOf('linear-gradient') < raw.indexOf('var(--hero-img)')
      return [
        { label: 'Першим шаром задано linear-gradient(...)', passed: hasGrad && gradBeforeImg },
        { label: 'Другим шаром збережено var(--hero-img)', passed: hasImg },
      ]
    },
  },

  // 12. Фінальний бос: Темна тема на CSS-змінних
  {
    id: 12,
    slug: 'dark-theme-tokens',
    title: 'Фінальний бос: Світла й Темна тема',
    category: 'Theme Tokens',
    difficulty: 'Просунутий',
    story:
      'Побудуйте перемикання теми на CSS-змінних! Поклікайте тумблер «☀️ Світла / 🌙 Темна» у верхній панелі прев’ю — він додає клас .dark до контейнера.',
    task: 'У правилі .theme-surface.dark перевизначте змінні --surface-bg (темний фон) та --surface-text (світлий текст), зберігши їхнє підключення в .theme-surface.',
    initialCode: `.theme-surface {\n  --surface-bg: #ffffff;\n  --surface-text: #0f172a;\n  background-color: var(--surface-bg);\n  color: var(--surface-text);\n}\n\n.theme-surface.dark {\n  /* Перевизначте змінні для темної теми */\n  \n}`,
    solution: `.theme-surface {\n  --surface-bg: #ffffff;\n  --surface-text: #0f172a;\n  background-color: var(--surface-bg);\n  color: var(--surface-text);\n}\n\n.theme-surface.dark {\n  --surface-bg: #0f172a;\n  --surface-text: #f8fafc;\n}`,
    hints: [
      'У блоці .theme-surface.dark достатньо перевизначити змінні --surface-bg та --surface-text.',
      'Приклад: --surface-bg: #0f172a; --surface-text: #f8fafc;',
    ],
    control: 'color-scheme',
    html: `
      <div class="theme-surface sim-theme-target">
        <span class="label" style="color:inherit;opacity:0.6;">Адаптивна тема</span>
        <h3 style="margin:0 0 8px;">Змінні для дизайн-системи</h3>
        <p style="margin:0;line-height:1.6;opacity:0.85;">
          Перемкніть тумблер теми праворуч вгорі — кольори мають миттєво інвертуватись через CSS Custom Properties.
        </p>
      </div>
    `,
    baseCss: `
      ${CHECKER_STAGE_CSS}
      .theme-surface {
        width: 100%;
        max-width: 500px;
        padding: 28px;
        border-radius: 14px;
        border: 1px solid rgba(148, 163, 184, 0.35);
        transition: background-color 0.25s ease, color 0.25s ease;
      }
    `,
    check: ({ getProp }) => {
      const darkBg = (getProp('.theme-surface.dark', '--surface-bg') || '').trim()
      const darkText = (getProp('.theme-surface.dark', '--surface-text') || '').trim()
      const usesBgVar = (getProp('.theme-surface', 'background-color') || '').includes('var(--surface-bg)')
      const usesTextVar = (getProp('.theme-surface', 'color') || '').includes('var(--surface-text)')

      return [
        { label: '.theme-surface використовує var(--surface-bg) і var(--surface-text)', passed: usesBgVar && usesTextVar },
        { label: 'У .theme-surface.dark перевизначено --surface-bg', passed: Boolean(darkBg) && darkBg !== '#ffffff' },
        { label: 'У .theme-surface.dark перевизначено --surface-text', passed: Boolean(darkText) && darkText !== '#0f172a' },
      ]
    },
  },

  // 13. HSLA прозорість
  {
    id: 13,
    slug: 'hsla-tint',
    title: 'Напівпрозорий бейдж (hsla)',
    category: 'hsla()',
    difficulty: 'Базовий',
    story:
      'У сучасних UI-бібліотеках кольорові теги роблять так: яскравий текст і той самий відтінок на фоні з прозорістю 15% через hsla() або hsl(... / 0.15).',
    task: 'Задайте для .soft-tag м’який напівпрозорий фон у форматі HSL з альфа-каналом у діапазоні 0.08–0.3.',
    selectorMode: { before: '.soft-tag {', after: '}', targetSelector: '.soft-tag' },
    initialCode: '  ',
    solution: '  background-color: hsla(330, 85%, 55%, 0.15);',
    hints: [
      'Синтаксис: hsla(330, 85%, 55%, 0.15) або hsl(330 85% 55% / 0.15).',
    ],
    html: `
      <div class="sheet" style="text-align:center;">
        <span class="soft-tag">● Design Tokens</span>
      </div>
    `,
    baseCss: `
      ${CHECKER_STAGE_CSS}
      .soft-tag {
        display: inline-block;
        padding: 8px 16px;
        border-radius: 99px;
        color: #be185d;
        font-weight: 700;
        font-size: 0.9rem;
      }
    `,
    check: ({ getProp, doc, win }) => {
      const raw = (getProp('.soft-tag', 'background-color') || getProp('.soft-tag', 'background') || '').toLowerCase()
      const el = doc?.querySelector('.soft-tag')
      const bg = el && win ? win.getComputedStyle(el).backgroundColor : ''
      const m = bg.match(/rgba\([^,]+,[^,]+,[^,]+,\s*([\d.]+)\)/)
      const alpha = m ? parseFloat(m[1]) : 1
      return [
        { label: 'Використано hsl() / hsla()', passed: /hsla?\(/.test(raw) },
        { label: 'М’яка прозорість (0.08 – 0.3)', passed: alpha >= 0.08 && alpha <= 0.3 },
      ]
    },
  },

  // 14. repeating-linear-gradient (смугастий прогрес-бар)
  {
    id: 14,
    slug: 'repeating-stripes',
    title: 'Смугастий прогрес-бар',
    category: 'repeating-linear-gradient()',
    difficulty: 'Середній',
    story:
      'За допомогою repeating-linear-gradient() можна створити діагональні смужки для індикатора завантаження без жодного зображення.',
    task: 'Створіть діагональний смугастий візерунок на фоні .progress-fill за допомогою повторюваного лінійного градієнта.',
    selectorMode: { before: '.progress-fill {', after: '}', targetSelector: '.progress-fill' },
    initialCode: '  ',
    solution: '  background: repeating-linear-gradient(45deg, #ec4899 0 10px, #db2777 10px 20px);',
    hints: [
      'Приклад: background: repeating-linear-gradient(45deg, #ec4899 0 10px, #db2777 10px 20px);',
    ],
    html: `
      <div class="sheet">
        <span class="label">Завантаження (68%)</span>
        <div class="progress-track">
          <div class="progress-fill"></div>
        </div>
      </div>
    `,
    baseCss: `
      ${CHECKER_STAGE_CSS}
      .progress-track {
        height: 24px;
        background: #e2e8f0;
        border-radius: 99px;
        overflow: hidden;
      }
      .progress-fill {
        width: 68%;
        height: 100%;
        background: #ec4899;
      }
    `,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.progress-fill')
      const bgImg = el && win ? win.getComputedStyle(el).backgroundImage : ''
      return [
        { label: 'Застосовано repeating-linear-gradient()', passed: bgImg.includes('repeating-linear-gradient') },
      ]
    },
  },

  // 15. Градієнтний текст (background-clip: text)
  {
    id: 15,
    slug: 'gradient-text',
    title: 'Градієнтний текст',
    category: 'background-clip: text',
    difficulty: 'Просунутий',
    story:
      'Улюблений ефект сучасних лендінгів: градієнт обрізається по контуру літер через background-clip: text, а колір тексту робиться прозорим!',
    task: 'Зробіть заголовок .grad-title градієнтним: обріжте фон за контуром тексту та зробіть самі літери прозорими.',
    selectorMode: { before: '.grad-title {', after: '}', targetSelector: '.grad-title' },
    initialCode: '  background-image: linear-gradient(90deg, #ec4899, #8b5cf6, #06b6d4);\n  ',
    solution:
      '  background-image: linear-gradient(90deg, #ec4899, #8b5cf6, #06b6d4);\n  -webkit-background-clip: text;\n  background-clip: text;\n  color: transparent;',
    hints: [
      'Потрібно дві речі: обрізати фон по тексту (background-clip: text; -webkit-background-clip: text;) та приховати суцільний колір тексту (color: transparent;).',
    ],
    html: `
      <div class="sheet" style="text-align:center;">
        <h1 class="grad-title">CSS Gradient Typography</h1>
      </div>
    `,
    baseCss: `
      ${CHECKER_STAGE_CSS}
      .grad-title {
        margin: 0;
        font-size: 2.2rem;
        font-weight: 900;
        display: inline-block;
      }
    `,
    check: ({ getProp, doc, win }) => {
      const clip = (getProp('.grad-title', 'background-clip') || getProp('.grad-title', '-webkit-background-clip') || '').toLowerCase()
      const el = doc?.querySelector('.grad-title')
      const col = el && win ? win.getComputedStyle(el).color : ''
      return [
        { label: 'background-clip: text', passed: clip === 'text' },
        { label: 'color: transparent (прозорі літери)', passed: col === 'rgba(0, 0, 0, 0)' },
      ]
    },
  },

  // 16. background-size: contain
  {
    id: 16,
    slug: 'background-contain',
    title: 'Повний логотип (contain)',
    category: 'background-size: contain',
    difficulty: 'Базовий',
    story:
      'cover обрізає краї зображення, щоб заповнити контейнер. Для логотипів чи діаграм, які не можна обрізати, використовуйте contain!',
    task: 'Налаштуйте фон .logo-box так, щоб зображення повністю вміщувалося в контейнер без обрізання, було по центру та не повторювалося.',
    selectorMode: { before: '.logo-box {', after: '}', targetSelector: '.logo-box' },
    initialCode: '  background-size: cover;',
    solution: '  background-size: contain;\n  background-repeat: no-repeat;\n  background-position: center;',
    hints: [
      'Напишіть background-size: contain; background-repeat: no-repeat; background-position: center;',
    ],
    html: `
      <div class="sheet" style="display:flex;justify-content:center;">
        <div class="logo-box"></div>
      </div>
    `,
    baseCss: `
      ${CHECKER_STAGE_CSS}
      .logo-box {
        width: 320px;
        height: 110px;
        border: 2px dashed #cbd5e1;
        border-radius: 10px;
        background-image: ${HERO_SVG_BG};
      }
    `,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.logo-box')
      const st = el && win ? win.getComputedStyle(el) : null
      return [
        { label: 'background-size: contain', passed: st?.backgroundSize === 'contain' },
        { label: 'background-repeat: no-repeat', passed: st?.backgroundRepeat === 'no-repeat' },
        { label: 'background-position: center', passed: st?.backgroundPosition === '50% 50%' },
      ]
    },
  },

  // 17. Правило 60-30-10
  {
    id: 17,
    slug: 'rule-60-30-10',
    title: 'Баланс палітри (60-30-10)',
    category: '60-30-10',
    difficulty: 'Середній',
    story:
      'Дизайн-правило 60-30-10: 60% нейтрального фону, 30% вторинного кольору (поверхня картки), 10% яскравого акценту (CTA-кнопка).',
    task: 'Задайте три різні кольори фону за правилом 60-30-10: нейтральний для .page-bg, контрастний вторинний для .panel та яскравий акцентний для кнопки .cta.',
    initialCode: `.page-bg {\n  background-color: #ec4899;\n}\n\n.panel {\n  background-color: #ec4899;\n}\n\n.cta {\n  background-color: #ec4899;\n}`,
    solution: `.page-bg {\n  background-color: #f8fafc;\n}\n\n.panel {\n  background-color: #1e293b;\n}\n\n.cta {\n  background-color: #ec4899;\n}`,
    hints: [
      'Зробіть усі три фони різними: наприклад #f8fafc (60%), #1e293b (30%) та #ec4899 (10%).',
    ],
    html: `
      <div class="page-bg">
        <div class="panel">
          <div style="font-weight:700;margin-bottom:10px;">Вторинна панель (30%)</div>
          <button class="cta" type="button">Акцентна дія (10%)</button>
        </div>
      </div>
    `,
    baseCss: `
      ${CHECKER_STAGE_CSS}
      .page-bg {
        width: 100%;
        max-width: 480px;
        padding: 28px;
        border-radius: 14px;
        border: 1px solid #cbd5e1;
      }
      .panel {
        padding: 20px;
        border-radius: 10px;
        color: #f8fafc;
      }
      .cta {
        padding: 10px 18px;
        border: none;
        border-radius: 8px;
        color: #ffffff;
        font-weight: 700;
        cursor: pointer;
      }
    `,
    check: ({ doc, win }) => {
      const bg1 = doc?.querySelector('.page-bg')
      const bg2 = doc?.querySelector('.panel')
      const bg3 = doc?.querySelector('.cta')
      const c1 = bg1 && win ? win.getComputedStyle(bg1).backgroundColor : ''
      const c2 = bg2 && win ? win.getComputedStyle(bg2).backgroundColor : ''
      const c3 = bg3 && win ? win.getComputedStyle(bg3).backgroundColor : ''
      const allDistinct = Boolean(c1 && c2 && c3) && c1 !== c2 && c2 !== c3 && c1 !== c3
      return [
        { label: 'Усі 3 ролі (.page-bg, .panel, .cta) мають різні кольори фону', passed: allDistinct },
      ]
    },
  },

  // 18. Скорочення background (shorthand)
  {
    id: 18,
    slug: 'background-shorthand',
    title: 'Скорочення background в 1 рядок',
    category: 'background (shorthand)',
    difficulty: 'Просунутий',
    story:
      'Усі фонові властивості (колір, зображення, позицію / розмір, повторення) можна записати одним компактним правилом background.',
    task: 'Запишіть усі фонові параметри .mini-banner одним скороченим правилом background: темний колір фону, зображення var(--hero-img), позицію по центру й розмір cover через слеш «/» та без повторення.',
    selectorMode: { before: '.mini-banner {', after: '}', targetSelector: '.mini-banner' },
    initialCode: '  ',
    solution: '  background: #0f172a var(--hero-img) center / cover no-repeat;',
    hints: [
      'У shorthand-записі розмір (cover) пишеться після позиції (center) через слеш «/»: center / cover.',
      'Напишіть: background: #0f172a var(--hero-img) center / cover no-repeat;',
    ],
    html: `
      <div class="mini-banner">Shorthand Background</div>
    `,
    baseCss: `
      ${CHECKER_STAGE_CSS}
      :root { --hero-img: ${HERO_SVG_BG}; }
      .mini-banner {
        width: 100%;
        max-width: 480px;
        height: 180px;
        border-radius: 14px;
        color: #ffffff;
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 1.3rem;
        font-weight: 800;
      }
    `,
    check: ({ getProp, doc, win }) => {
      const raw = (getProp('.mini-banner', 'background') || '').toLowerCase()
      const el = doc?.querySelector('.mini-banner')
      const st = el && win ? win.getComputedStyle(el) : null
      return [
        { label: 'Використано скорочену властивість background:', passed: Boolean(raw) && raw.includes('/') },
        { label: 'background-size: cover та background-repeat: no-repeat', passed: st?.backgroundSize === 'cover' && st?.backgroundRepeat === 'no-repeat' },
      ]
    },
  },
]
