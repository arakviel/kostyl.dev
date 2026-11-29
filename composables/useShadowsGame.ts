import { PAPER_BASE, type QuestLevel } from './useCssQuestEngine'

const STUDIO_DARK = `
  ${PAPER_BASE}
  body {
    background: radial-gradient(circle at 20% 20%, #312e81 0%, #0f172a 70%);
    color: #f8fafc;
  }
`

const STUDIO_LIGHT = `
  ${PAPER_BASE}
  body {
    background: #eef2f7;
    color: #0f172a;
  }
`

const STAR_SVG = `<svg width="96" height="96" viewBox="0 0 100 100" xmlns="http://www.w3.org/2000/svg"><polygon points="50,5 63,36 96,38 70,60 79,93 50,74 21,93 30,60 4,38 37,36" fill="#f59e0b"/></svg>`

export const SHADOWS_LEVELS: QuestLevel[] = [
  // 1. Базова тінь (box-shadow)
  {
    id: 1,
    slug: 'basic-box-shadow',
    title: 'Перша тінь (box-shadow)',
    category: 'box-shadow',
    difficulty: 'Базовий',
    story:
      'Картка виглядає плоскою. Увімкніть «◩ Шторку порівняння» вгорі прев’ю та підніміть картку над поверхнею за допомогою м’якої тіні.',
    task: 'Підніміть картку .card над поверхнею за допомогою м’якої тіні зі зміщенням униз, помітним розмиттям та напівпрозорим темним кольором.',
    selectorMode: { before: '.card {', after: '}', targetSelector: '.card' },
    initialCode: '  ',
    solution: '  box-shadow: 0 12px 28px rgba(15, 23, 42, 0.18);',
    hints: [
      'Синтаксис: box-shadow: offset-x offset-y blur-radius color;',
      'Наприклад: box-shadow: 0 12px 28px rgba(15, 23, 42, 0.18);',
    ],
    control: 'compare-curtain',
    html: `<div class="card"><h3>М’яка тінь</h3><p>Картка відірвалась від фону</p></div>`,
    baseCss: `
      ${STUDIO_LIGHT}
      .card { width: 320px; padding: 26px; background: #fff; border-radius: 14px; }
      .card h3 { margin: 0 0 6px; }
      .card p { margin: 0; color: #64748b; }
    `,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.card')
      const sh = el && win ? win.getComputedStyle(el).boxShadow : 'none'
      return [
        { label: 'Картка відкидає видиму м’яку тінь', passed: sh !== 'none' && sh !== '' },
      ]
    },
  },

  // 2. Жорстка бруталістська тінь (0 blur)
  {
    id: 2,
    slug: 'brutalist-shadow',
    title: 'Бруталістська тінь (0 blur)',
    category: 'box-shadow (hard)',
    difficulty: 'Базовий',
    story:
      'У нео-бруталізмі розмиття (blur) дорівнює 0, а колір тіні — суцільний чорний, що створює графічний «наліпковий» ефект.',
    task: 'Додайте для .brutal-btn жорстку бруталістську тінь зі зміщенням по X та Y (наприклад, 6px), нульовим розмиттям і суцільним темним кольором.',
    selectorMode: { before: '.brutal-btn {', after: '}', targetSelector: '.brutal-btn' },
    initialCode: '  ',
    solution: '  box-shadow: 6px 6px 0 #0f172a;',
    hints: ['Напишіть: box-shadow: 6px 6px 0 #0f172a;'],
    control: 'compare-curtain',
    html: `<button class="brutal-btn" type="button">NEO BRUTALISM</button>`,
    baseCss: `
      ${STUDIO_LIGHT}
      .brutal-btn { padding: 14px 28px; background: #facc15; color: #0f172a; border: 3px solid #0f172a; font-weight: 900; font-size: 1rem; cursor: pointer; }
    `,
    check: ({ getProp, doc, win }) => {
      const raw = (getProp('.brutal-btn', 'box-shadow') || '').trim()
      const el = doc?.querySelector('.brutal-btn')
      const sh = el && win ? win.getComputedStyle(el).boxShadow : 'none'
      return [
        { label: 'Додано жорстку тінь із нульовим розмиттям', passed: sh !== 'none' && /\b0(?:px)?\b/.test(raw) },
      ]
    },
  },

  // 3. Spread-radius (кільце-рамка без border)
  {
    id: 3,
    slug: 'spread-ring',
    title: 'Кільце через spread-radius',
    category: 'spread-radius',
    difficulty: 'Базовий',
    story:
      'Четверте число у box-shadow — spread-radius (розширення). Якщо зсуви й blur дорівнюють 0, можна намалювати ідеальне кільце фокусу без зміни розміру елемента!',
    task: 'Намалюйте навколо .ring-btn рівномірне кільце фокусу через тінь із нульовими зсувами й розмиттям, використавши 4-й параметр розширення (spread-radius у px).',
    selectorMode: { before: '.ring-btn {', after: '}', targetSelector: '.ring-btn' },
    initialCode: '  ',
    solution: '  box-shadow: 0 0 0 4px rgba(99, 102, 241, 0.45);',
    hints: ['Чотири числа: 0 0 0 4px + колір.'],
    control: 'compare-curtain',
    html: `<button class="ring-btn" type="button">Focus Ring</button>`,
    baseCss: `
      ${STUDIO_LIGHT}
      .ring-btn { padding: 12px 24px; background: #4f46e5; color: #fff; border: none; border-radius: 10px; font-weight: 700; }
    `,
    check: ({ getProp, doc, win }) => {
      const raw = (getProp('.ring-btn', 'box-shadow') || '').trim()
      const el = doc?.querySelector('.ring-btn')
      const sh = el && win ? win.getComputedStyle(el).boxShadow : 'none'
      const hasSpread = /0(?:px)?\s+0(?:px)?\s+0(?:px)?\s+\d+px/.test(raw)
      return [
        { label: 'Навколо кнопки є рівномірне кільце фокусу', passed: sh !== 'none' && hasSpread },
      ]
    },
  },

  // 4. Внутрішня тінь (inset)
  {
    id: 4,
    slug: 'inset-shadow',
    title: 'Втиснуте поле (inset)',
    category: 'box-shadow: inset',
    difficulty: 'Базовий',
    story:
      'Ключове слово inset перевертає тінь усередину елемента — створюючи ілюзію заглиблення, як у реальних інпутів чи натиснутих кнопок.',
    task: 'Створіть ефект заглибленого поля для .recessed-input за допомогою внутрішньої тіні.',
    selectorMode: { before: '.recessed-input {', after: '}', targetSelector: '.recessed-input' },
    initialCode: '  ',
    solution: '  box-shadow: inset 0 2px 6px rgba(15, 23, 42, 0.2);',
    hints: ['Приклад: box-shadow: inset 0 2px 6px rgba(15, 23, 42, 0.2);'],
    control: 'compare-curtain',
    html: `<input class="recessed-input" type="text" value="Пошук компонентів..." readonly />`,
    baseCss: `
      ${STUDIO_LIGHT}
      .recessed-input { width: 300px; padding: 12px 16px; border: 1px solid #cbd5e1; border-radius: 10px; background: #f8fafc; font-size: 0.95rem; color: #334155; outline: none; }
    `,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.recessed-input')
      const sh = el && win ? win.getComputedStyle(el).boxShadow : 'none'
      return [
        { label: 'Тінь спрямована всередину поля введення', passed: sh.includes('inset') },
      ]
    },
  },

  // 5. Неонове світіння (Colored Glow)
  {
    id: 5,
    slug: 'neon-glow',
    title: 'Неонове світіння (Glow)',
    category: 'box-shadow (glow)',
    difficulty: 'Базовий',
    story:
      'На темному фоні чорну тінь не видно — замість неї використовують кольорове світіння з нульовими зсувами та великим blur.',
    task: 'Створіть навколо .glow-btn яскраве кольорове світіння за допомогою тіні з нульовими зсувами та великим радіусом розмиття.',
    selectorMode: { before: '.glow-btn {', after: '}', targetSelector: '.glow-btn' },
    initialCode: '  ',
    solution: '  box-shadow: 0 0 28px rgba(99, 102, 241, 0.8);',
    hints: ['Приклад: box-shadow: 0 0 28px rgba(99, 102, 241, 0.8);'],
    control: 'compare-curtain',
    html: `<button class="glow-btn" type="button">ACTIVATE GLOW</button>`,
    baseCss: `
      ${STUDIO_DARK}
      .glow-btn { padding: 14px 30px; background: #6366f1; color: #fff; border: none; border-radius: 10px; font-weight: 800; letter-spacing: 0.06em; }
    `,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.glow-btn')
      const sh = el && win ? win.getComputedStyle(el).boxShadow : 'none'
      return [
        { label: 'Навколо кнопки є помітне кольорове світіння', passed: sh !== 'none' },
      ]
    },
  },

  // 6. Багатошарова тінь (Layered Shadows)
  {
    id: 6,
    slug: 'layered-shadows',
    title: 'Реалістична багатошарова тінь',
    category: 'Multiple box-shadow',
    difficulty: 'Середній',
    story:
      'Секрет преміальних інтерфейсів (Stripe, Linear, Apple) — накладати 2–3 тіні через кому: одну щільну близько до картки та одну широку м’яку.',
    task: 'Задайте для .elevated мінімум 2 шари box-shadow через кому.',
    selectorMode: { before: '.elevated {', after: '}', targetSelector: '.elevated' },
    initialCode: '  ',
    solution: '  box-shadow:\n    0 2px 4px rgba(15, 23, 42, 0.08),\n    0 16px 36px rgba(15, 23, 42, 0.16);',
    hints: [
      'Перелічіть дві тіні через кому: 0 2px 4px rgba(0,0,0,0.08), 0 16px 36px rgba(0,0,0,0.16);',
    ],
    control: 'compare-curtain',
    html: `<div class="elevated"><strong>Stripe-style Card</strong><p style="margin:6px 0 0;color:#64748b;">Два шари тіні виглядають природніше за один</p></div>`,
    baseCss: `
      ${STUDIO_LIGHT}
      .elevated { width: 320px; padding: 24px; background: #fff; border-radius: 14px; }
    `,
    check: ({ getProp, doc, win }) => {
      const raw = getProp('.elevated', 'box-shadow') || ''
      const el = doc?.querySelector('.elevated')
      const sh = el && win ? win.getComputedStyle(el).boxShadow : 'none'
      // Рахуємо коми поза дужками rgba()
      const outsideCommas = raw.replace(/\([^)]*\)/g, '').split(',').length - 1
      return [
        { label: 'Накладено щонайменше 2 шари тіні', passed: sh !== 'none' && outsideCommas >= 1 },
      ]
    },
  },

  // 7. Неоморфізм (2 протилежні тіні)
  {
    id: 7,
    slug: 'neumorphism',
    title: 'Неоморфізм (світла + темна тінь)',
    category: 'Neumorphism',
    difficulty: 'Середній',
    story:
      'Неоморфізм будується на двох тінях: темній знизу-праворуч (+x +y) та білій зверху-ліворуч (-x -y) на фоні того ж кольору.',
    task: 'Створіть неоморфний об’єм для .neu-tile двома тінями через кому: темною з додатними зсувами та світлою з від’ємними зсувами (у px).',
    selectorMode: { before: '.neu-tile {', after: '}', targetSelector: '.neu-tile' },
    initialCode: '  ',
    solution: '  box-shadow: 8px 8px 18px #cbd5e1, -8px -8px 18px #ffffff;',
    hints: ['Приклад: box-shadow: 8px 8px 18px #cbd5e1, -8px -8px 18px #ffffff;'],
    control: 'compare-curtain',
    html: `<div class="neu-tile">Soft UI</div>`,
    baseCss: `
      ${STUDIO_LIGHT}
      body { background: #e2e8f0; }
      .neu-tile { width: 170px; height: 110px; background: #e2e8f0; border-radius: 20px; display: flex; align-items: center; justify-content: center; font-weight: 800; color: #475569; }
    `,
    check: ({ getProp, doc, win }) => {
      const raw = getProp('.neu-tile', 'box-shadow') || ''
      const el = doc?.querySelector('.neu-tile')
      const sh = el && win ? win.getComputedStyle(el).boxShadow : 'none'
      const hasNeg = /-\d+px/.test(raw)
      const outsideCommas = raw.replace(/\([^)]*\)/g, '').split(',').length - 1
      return [
        { label: 'Задано 2 протилежні тіні (з додатними та від’ємними зсувами)', passed: sh !== 'none' && outsideCommas >= 1 && hasNeg },
      ]
    },
  },

  // 8. Тінь тексту (text-shadow)
  {
    id: 8,
    slug: 'text-shadow-basic',
    title: 'Читабельний текст (text-shadow)',
    category: 'text-shadow',
    difficulty: 'Базовий',
    story:
      'text-shadow не має spread-radius і inset — лише x, y, blur і колір. Додамо м’яку тінь заголовку поверх яскравого градієнта.',
    task: 'Додайте заголовку .hero-h1 м’яку тінь тексту, щоб покращити його читабельність поверх градієнта.',
    selectorMode: { before: '.hero-h1 {', after: '}', targetSelector: '.hero-h1' },
    initialCode: '  ',
    solution: '  text-shadow: 0 4px 14px rgba(0, 0, 0, 0.45);',
    hints: ['Приклад: text-shadow: 0 4px 14px rgba(0, 0, 0, 0.45);'],
    control: 'compare-curtain',
    html: `<div class="grad-card"><h1 class="hero-h1">SHADOW LAB</h1></div>`,
    baseCss: `
      ${STUDIO_DARK}
      .grad-card { padding: 44px 56px; border-radius: 16px; background: linear-gradient(135deg, #f59e0b, #ec4899); }
      .hero-h1 { margin: 0; color: #fff; font-size: 2.2rem; font-weight: 900; letter-spacing: 0.05em; }
    `,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.hero-h1')
      const ts = el && win ? win.getComputedStyle(el).textShadow : 'none'
      return [{ label: 'Заголовок має видиму тінь тексту', passed: ts !== 'none' && ts !== '' }]
    },
  },

  // 9. Неоновий текст (подвійний text-shadow)
  {
    id: 9,
    slug: 'neon-text',
    title: 'Неонова вивіска (text-shadow)',
    category: 'Multiple text-shadow',
    difficulty: 'Середній',
    story:
      'Накладаючи кілька шарів text-shadow різного радіуса розмиття, можна зробити ефект справжньої неонової вивіски.',
    task: 'Створіть ефект неонової вивіски для .neon-sign, наклавши щонайменше 2 шари тіні тексту різного розмиття через кому.',
    selectorMode: { before: '.neon-sign {', after: '}', targetSelector: '.neon-sign' },
    initialCode: '  ',
    solution: '  text-shadow: 0 0 8px #c4b5fd, 0 0 24px #6366f1;',
    hints: ['Перелічіть 2 тіні через кому: 0 0 8px #c4b5fd, 0 0 24px #6366f1;'],
    control: 'compare-curtain',
    html: `<div class="neon-sign">OPEN 24/7</div>`,
    baseCss: `
      ${STUDIO_DARK}
      .neon-sign { font-size: 2.6rem; font-weight: 900; color: #e0e7ff; letter-spacing: 0.1em; }
    `,
    check: ({ getProp, doc, win }) => {
      const raw = getProp('.neon-sign', 'text-shadow') || ''
      const el = doc?.querySelector('.neon-sign')
      const ts = el && win ? win.getComputedStyle(el).textShadow : 'none'
      const commas = raw.replace(/\([^)]*\)/g, '').split(',').length - 1
      return [{ label: 'Текст має щонайменше 2 шари світіння', passed: ts !== 'none' && commas >= 1 }]
    },
  },

  // 10. filter: grayscale()
  {
    id: 10,
    slug: 'filter-grayscale',
    title: 'Чорно-білий фільтр (grayscale)',
    category: 'filter: grayscale()',
    difficulty: 'Базовий',
    story:
      'Логотипи партнерів у футері часто роблять чорно-білими через CSS-фільтр grayscale(), щоб вони не перетягували увагу.',
    task: 'Знебарвіть картку .partner до чорно-білого вигляду за допомогою відповідного CSS-фільтра.',
    selectorMode: { before: '.partner {', after: '}', targetSelector: '.partner' },
    initialCode: '  ',
    solution: '  filter: grayscale(100%);',
    hints: ['Напишіть: filter: grayscale(100%); або filter: grayscale(1);'],
    control: 'compare-curtain',
    html: `<div class="partner">${STAR_SVG}<div style="font-weight:800;color:#6366f1;">PARTNER CO</div></div>`,
    baseCss: `
      ${STUDIO_LIGHT}
      .partner { padding: 24px 36px; background: #fff; border-radius: 14px; text-align: center; }
    `,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.partner')
      const f = el && win ? win.getComputedStyle(el).filter : 'none'
      return [{ label: 'Картку партнера повністю знебарвлено', passed: f.includes('grayscale') }]
    },
  },

  // 11. filter: blur()
  {
    id: 11,
    slug: 'filter-blur',
    title: 'Ефект спойлера (blur)',
    category: 'filter: blur()',
    difficulty: 'Базовий',
    story:
      'Потрібно приховати секретний промокод за розмиттям, поки користувач не натисне на нього.',
    task: 'Приховайте промокод .spoiler за допомогою фільтра розмиття із радіусом у межах від 4px до 12px.',
    selectorMode: { before: '.spoiler {', after: '}', targetSelector: '.spoiler' },
    initialCode: '  ',
    solution: '  filter: blur(6px);',
    hints: ['Напишіть: filter: blur(6px);'],
    control: 'compare-curtain',
    html: `<div class="sheet" style="text-align:center;"><span class="label">Секретний код</span><div class="spoiler">KOSTYL-2026</div></div>`,
    baseCss: `
      ${STUDIO_LIGHT}
      .spoiler { display: inline-block; font-family: ui-monospace, monospace; font-size: 1.6rem; font-weight: 900; color: #4f46e5; padding: 8px 16px; }
    `,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.spoiler')
      const f = el && win ? win.getComputedStyle(el).filter : 'none'
      const m = f.match(/blur\(([\d.]+)px\)/)
      const px = m ? parseFloat(m[1]) : 0
      return [{ label: 'Промокод розмито в межах 4–12px', passed: px >= 4 && px <= 12 }]
    },
  },

  // 12. filter: drop-shadow() vs box-shadow()
  {
    id: 12,
    slug: 'drop-shadow-svg',
    title: 'drop-shadow() проти box-shadow',
    category: 'filter: drop-shadow()',
    difficulty: 'Середній',
    story:
      'Подивіться на зірку: box-shadow малює потворну прямокутну тінь навколо прозорого SVG! А filter: drop-shadow() повторює точний контур самої зірки.',
    task: 'Приберіть прямокутну тінь у .star-icon та замініть її на контурну тінь через CSS-фільтр, щоб вона повторювала форму зірки.',
    selectorMode: { before: '.star-icon {', after: '}', targetSelector: '.star-icon' },
    initialCode: '  box-shadow: 0 10px 12px rgba(0, 0, 0, 0.35);',
    solution: '  filter: drop-shadow(0 10px 12px rgba(0, 0, 0, 0.35));',
    hints: [
      'Видаліть box-shadow і використайте filter: drop-shadow(0 10px 12px rgba(0, 0, 0, 0.35));',
    ],
    control: 'compare-curtain',
    html: `<div class="star-icon">${STAR_SVG}</div>`,
    baseCss: `
      ${STUDIO_LIGHT}
      .star-icon { display: inline-flex; }
    `,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.star-icon')
      const st = el && win ? win.getComputedStyle(el) : null
      return [
        { label: 'Прибрано прямокутну тінь навколо блоку', passed: st?.boxShadow === 'none' },
        { label: 'Тінь повторює контур прозорого силуету', passed: (st?.filter || '').includes('drop-shadow') },
      ]
    },
  },

  // 13. Комбінація фільтрів (brightness + contrast)
  {
    id: 13,
    slug: 'multi-filter',
    title: 'Корекція фото (2 фільтри)',
    category: 'brightness / contrast',
    difficulty: 'Середній',
    story:
      'Властивість filter приймає кілька функцій через пробіл (без ком!). Зробимо темну картку яскравішою та контрастнішою.',
    task: 'Застосуйте до .photo-tile два CSS-фільтри в одному правилі, щоб підвищити яскравість і контрастність зображення.',
    selectorMode: { before: '.photo-tile {', after: '}', targetSelector: '.photo-tile' },
    initialCode: '  ',
    solution: '  filter: brightness(1.15) contrast(1.2);',
    hints: ['Фільтри розділяються ПРОБІЛОМ, не комою: filter: brightness(1.15) contrast(1.2);'],
    control: 'compare-curtain',
    html: `<div class="photo-tile">${STAR_SVG}<div>Photo Grade</div></div>`,
    baseCss: `
      ${STUDIO_DARK}
      .photo-tile { padding: 24px 36px; border-radius: 16px; background: linear-gradient(135deg, #334155, #475569); text-align: center; font-weight: 700; }
    `,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.photo-tile')
      const f = el && win ? win.getComputedStyle(el).filter : 'none'
      return [
        { label: 'Підвищено яскравість зображення', passed: f.includes('brightness') },
        { label: 'Підвищено контрастність зображення', passed: f.includes('contrast') },
      ]
    },
  },

  // 14. hue-rotate()
  {
    id: 14,
    slug: 'hue-rotate',
    title: 'Зсув спектра (hue-rotate)',
    category: 'filter: hue-rotate()',
    difficulty: 'Базовий',
    story:
      'Функція hue-rotate() повертає всі кольори елемента по колірному колу на задану кількість градусів (deg).',
    task: 'Зсуньте колірну палітру сфери .orb по колірному колу на 90–270 градусів за допомогою відповідного CSS-фільтра.',
    selectorMode: { before: '.orb {', after: '}', targetSelector: '.orb' },
    initialCode: '  ',
    solution: '  filter: hue-rotate(180deg);',
    hints: ['Напишіть: filter: hue-rotate(180deg);'],
    control: 'compare-curtain',
    html: `<div class="orb">HUE SHIFT</div>`,
    baseCss: `
      ${STUDIO_DARK}
      .orb { width: 170px; height: 170px; border-radius: 50%; background: linear-gradient(135deg, #f43f5e, #f59e0b); display: flex; align-items: center; justify-content: center; font-weight: 900; color: #fff; }
    `,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.orb')
      const f = el && win ? win.getComputedStyle(el).filter : 'none'
      return [{ label: 'Кольори сфери зсунуто по колірному колу', passed: f.includes('hue-rotate') }]
    },
  },

  // 15. sepia() — вінтажний ефект
  {
    id: 15,
    slug: 'sepia-vintage',
    title: 'Вінтажне фото (sepia)',
    category: 'filter: sepia()',
    difficulty: 'Базовий',
    story:
      'Фільтр sepia() додає теплий ретро-відтінок старого фотопаперу.',
    task: 'Надайте картці .vintage-card теплого вінтажного відтінку старого фото за допомогою CSS-фільтра сепії.',
    selectorMode: { before: '.vintage-card {', after: '}', targetSelector: '.vintage-card' },
    initialCode: '  ',
    solution: '  filter: sepia(80%);',
    hints: ['Приклад: filter: sepia(80%); або filter: sepia(0.8);'],
    control: 'compare-curtain',
    html: `<div class="vintage-card">${STAR_SVG}<div style="font-family:Georgia,serif;font-weight:700;">1974 Archive</div></div>`,
    baseCss: `
      ${STUDIO_LIGHT}
      .vintage-card { padding: 24px 36px; background: #fff; border: 6px solid #fff; box-shadow: 0 8px 20px rgba(0,0,0,0.12); text-align: center; }
    `,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.vintage-card')
      const f = el && win ? win.getComputedStyle(el).filter : 'none'
      return [{ label: 'Картка має теплий вінтажний відтінок', passed: f.includes('sepia') }]
    },
  },

  // 16. Glassmorphism (backdrop-filter: blur)
  {
    id: 16,
    slug: 'glassmorphism-basic',
    title: 'Матове скло (backdrop-filter)',
    category: 'backdrop-filter',
    difficulty: 'Середній',
    story:
      'На відміну від filter, backdrop-filter розмиває НЕ сам елемент, а те, що знаходиться ЗА НИМ! Це основа ефекту Glassmorphism.',
    task: 'Оформіть .glass-panel як матове скло: задайте напівпрозорий фон (rgba) та розмиття простору позаду елемента.',
    selectorMode: { before: '.glass-panel {', after: '}', targetSelector: '.glass-panel' },
    initialCode: '  ',
    solution: '  background: rgba(255, 255, 255, 0.16);\n  backdrop-filter: blur(12px);',
    hints: [
      'Без напівпрозорого background ефект backdrop-filter не буде помітним!',
      'Напишіть: background: rgba(255, 255, 255, 0.16); backdrop-filter: blur(12px);',
    ],
    control: 'compare-curtain',
    html: `
      <div class="scene">
        <div class="blob b1"></div>
        <div class="blob b2"></div>
        <div class="glass-panel"><h3>Glassmorphism</h3><p>Фон позаду картки розмитий, а текст ідеально чіткий</p></div>
      </div>
    `,
    baseCss: `
      ${STUDIO_DARK}
      .scene { position: relative; width: 380px; height: 220px; display: flex; align-items: center; justify-content: center; }
      .blob { position: absolute; border-radius: 50%; }
      .b1 { width: 130px; height: 130px; background: #ec4899; top: 10px; left: 20px; }
      .b2 { width: 140px; height: 140px; background: #06b6d4; bottom: 10px; right: 20px; }
      .glass-panel { position: relative; z-index: 2; padding: 24px; border-radius: 16px; border: 1px solid rgba(255,255,255,0.25); color: #fff; width: 300px; }
      .glass-panel h3 { margin: 0 0 6px; }
      .glass-panel p { margin: 0; font-size: 0.9rem; opacity: 0.9; }
    `,
    check: ({ getProp, doc, win }) => {
      const bf = (getProp('.glass-panel', 'backdrop-filter') || getProp('.glass-panel', '-webkit-backdrop-filter') || '').toLowerCase()
      const el = doc?.querySelector('.glass-panel')
      const bg = el && win ? win.getComputedStyle(el).backgroundColor : ''
      const isTranslucent = bg.startsWith('rgba(') && !bg.endsWith(', 0)')
      return [
        { label: 'Панель має напівпрозорий фон', passed: isTranslucent },
        { label: 'Фон під панеллю розмитий (матове скло)', passed: bf.includes('blur(') },
      ]
    },
  },

  // 17. Apple-скло (blur + saturate)
  {
    id: 17,
    slug: 'apple-glass',
    title: 'Соковите скло (blur + saturate)',
    category: 'backdrop-filter',
    difficulty: 'Просунутий',
    story:
      'У macOS та iOS до розмиття скла завжди додають saturate(180%), щоб кольори за склом не ставали брудними й сірими.',
    task: 'Додайте для .ios-bar фоновий фільтр, який одночасно розмиває фон позаду панелі та підсилює його насиченість.',
    selectorMode: { before: '.ios-bar {', after: '}', targetSelector: '.ios-bar' },
    initialCode: '  background: rgba(255, 255, 255, 0.18);\n  ',
    solution: '  background: rgba(255, 255, 255, 0.18);\n  backdrop-filter: blur(14px) saturate(180%);',
    hints: ['Приклад: backdrop-filter: blur(14px) saturate(180%);'],
    control: 'compare-curtain',
    html: `
      <div class="scene">
        <div class="blob b1"></div>
        <div class="blob b2"></div>
        <div class="ios-bar">macOS Vibrant Dock</div>
      </div>
    `,
    baseCss: `
      ${STUDIO_DARK}
      .scene { position: relative; width: 380px; height: 200px; display: flex; align-items: center; justify-content: center; }
      .blob { position: absolute; border-radius: 50%; }
      .b1 { width: 140px; height: 140px; background: #f59e0b; top: 10px; left: 30px; }
      .b2 { width: 140px; height: 140px; background: #8b5cf6; bottom: 10px; right: 30px; }
      .ios-bar { position: relative; z-index: 2; padding: 18px 32px; border-radius: 18px; border: 1px solid rgba(255,255,255,0.3); font-weight: 800; color: #fff; }
    `,
    check: ({ getProp }) => {
      const bf = (getProp('.ios-bar', 'backdrop-filter') || '').toLowerCase()
      return [
        { label: 'Фон позаду панелі розмитий', passed: bf.includes('blur(') },
        { label: 'Насиченість кольорів за склом підсилена', passed: bf.includes('saturate(') },
      ]
    },
  },

  // 18. Фінальний бос: Преміальна скляна картка
  {
    id: 18,
    slug: 'shadow-final-boss',
    title: 'Фінальний бос: Скляна картка',
    category: 'Glass + Shadow',
    difficulty: 'Просунутий',
    story:
      'Зберіть усі техніки разом: матове скло (backdrop-filter), світлий внутрішній блік (inset) та глибоку зовнішню тінь!',
    task: 'Зберіть преміальну скляну картку .pro-glass: додайте напівпрозорий фон, розмиття заднього плану та комбіновану тінь із зовнішньою тінню й світлим внутрішнім бліком.',
    selectorMode: { before: '.pro-glass {', after: '}', targetSelector: '.pro-glass' },
    initialCode: '  ',
    solution:
      '  background: rgba(255, 255, 255, 0.14);\n  backdrop-filter: blur(12px);\n  box-shadow: 0 20px 40px rgba(0, 0, 0, 0.4), inset 0 1px 0 rgba(255, 255, 255, 0.35);',
    hints: [
      'Поєднайте background: rgba(...), backdrop-filter: blur(12px) та подвійний box-shadow з inset.',
    ],
    control: 'compare-curtain',
    html: `
      <div class="scene">
        <div class="blob b1"></div>
        <div class="blob b2"></div>
        <div class="pro-glass">
          <div style="font-size:0.75rem;opacity:0.7;letter-spacing:0.1em;">PRO CARD</div>
          <div style="font-size:1.3rem;font-weight:800;margin-top:6px;">ShadowLab Master</div>
        </div>
      </div>
    `,
    baseCss: `
      ${STUDIO_DARK}
      .scene { position: relative; width: 380px; height: 220px; display: flex; align-items: center; justify-content: center; }
      .blob { position: absolute; border-radius: 50%; }
      .b1 { width: 150px; height: 150px; background: #6366f1; top: 5px; left: 20px; }
      .b2 { width: 140px; height: 140px; background: #ec4899; bottom: 5px; right: 20px; }
      .pro-glass { position: relative; z-index: 2; padding: 26px 32px; border-radius: 18px; border: 1px solid rgba(255,255,255,0.22); color: #fff; width: 300px; }
    `,
    check: ({ getProp, doc, win }) => {
      const bf = (getProp('.pro-glass', 'backdrop-filter') || '').toLowerCase()
      const el = doc?.querySelector('.pro-glass')
      const st = el && win ? win.getComputedStyle(el) : null
      return [
        { label: 'Фон під карткою розмитий (матове скло)', passed: bf.includes('blur(') },
        { label: 'Картка має внутрішній світлий блік', passed: (st?.boxShadow || '').includes('inset') },
      ]
    },
  },
]
