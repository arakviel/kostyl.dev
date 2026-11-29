import { PAPER_BASE, type QuestLevel } from './useCssQuestEngine'

const MODERN_BASE = `
  ${PAPER_BASE}
  body { background: #eef2ff; }
  .m-card { padding: 22px; border-radius: 12px; background: #fff; border: 2px solid #c7d2fe; width: 100%; max-width: 460px; }
`

export const MODERN_CSS_LEVELS: QuestLevel[] = [
  // 1. var() з фолбеком
  {
    id: 1,
    slug: 'var-fallback',
    title: 'Фолбек у var(--x, fallback)',
    category: 'var() fallback',
    difficulty: 'Базовий',
    story: 'Змінна --brand-color ще не оголошена у :root, але функція var() дозволяє передати запасне значення другим аргументом!',
    task: 'Задайте фон кнопки .btn через CSS-змінну --brand-color із запасним кольором #2563eb на випадок, якщо змінна не визначена.',
    selectorMode: { before: '.btn {', after: '}', targetSelector: '.btn' },
    initialCode: '  ',
    solution: '  background-color: var(--brand-color, #2563eb);',
    hints: ['Другий аргумент var() спрацює, якщо змінна не визначена: var(--brand-color, #2563eb);'],
    html: `<div class="sheet" style="text-align:center;"><button class="btn" type="button">Fallback Button</button></div>`,
    baseCss: `${MODERN_BASE}\n.btn { padding: 12px 24px; border: none; border-radius: 8px; color: #fff; font-weight: 700; background: #94a3b8; }`,
    check: ({ getProp }) => {
      const v = (getProp('.btn', 'background-color') || getProp('.btn', 'background') || '').trim()
      return [{ label: 'Задано змінну із запасним значенням', passed: /var\(\s*--[\w-]+\s*,\s*[^)]+\)/.test(v) }]
    },
  },

  // 2. Локальне перевизначення змінної в компоненті
  {
    id: 2,
    slug: 'scoped-custom-prop',
    title: 'Локальні токени компонента',
    category: 'Scoped Custom Properties',
    difficulty: 'Базовий',
    story: 'Кнопка .btn використовує var(--btn-bg). Замість переписування background-color просто перевизначте змінну --btn-bg у модифікаторі .btn--danger!',
    task: 'Перевизначте локальну змінну --btn-bg у модифікаторі .btn--danger на червоний колір #dc2626.',
    selectorMode: { before: '.btn--danger {', after: '}', targetSelector: '.btn--danger' },
    initialCode: '  ',
    solution: '  --btn-bg: #dc2626;',
    hints: ['Напишіть: --btn-bg: #dc2626;'],
    html: `<div class="sheet" style="display:flex;gap:12px;justify-content:center;"><button class="btn" type="button">Default</button><button class="btn btn--danger" type="button">Danger</button></div>`,
    baseCss: `${MODERN_BASE}\n.btn { --btn-bg: #2563eb; background: var(--btn-bg); color: #fff; border: none; padding: 10px 20px; border-radius: 8px; font-weight: 700; }`,
    check: ({ getProp }) => [
      { label: 'Перевизначено локальну змінну кольору в .btn--danger', passed: Boolean(getProp('.btn--danger', '--btn-bg')) },
    ],
  },

  // 3. Нативний CSS Nesting (вкладений селектор)
  {
    id: 3,
    slug: 'native-nesting',
    title: 'Нативний CSS Nesting',
    category: 'CSS Nesting',
    difficulty: 'Базовий',
    story: 'Більше не потрібен Sass/SCSS для вкладеності! У сучасному CSS можна писати дочірні селектори прямо всередині батьківського правила.',
    task: 'Використайте нативну вкладеність усередині .m-card, щоб змінити колір заголовка h3 на #2563eb.',
    initialCode: `.m-card {\n  padding: 22px;\n  /* Вкладіть правило для h3 тут */\n  \n}`,
    solution: `.m-card {\n  padding: 22px;\n  h3 {\n    color: #2563eb;\n  }\n}`,
    hints: ['Всередині .m-card { ... } додайте h3 { color: #2563eb; } (або & h3 { ... }).'],
    html: `<div class="m-card"><h3 style="margin:0 0 6px;">Вкладений заголовок</h3><p style="margin:0;color:#64748b;">Без жодного препроцесора!</p></div>`,
    baseCss: MODERN_BASE,
    check: ({ rawCss, doc, win }) => {
      const nested = /\.m-card\s*\{[\s\S]*h3\s*\{[\s\S]*color\s*:/i.test(rawCss)
      const h3 = doc?.querySelector('.m-card h3')
      const col = h3 && win ? win.getComputedStyle(h3).color : ''
      return [
        { label: 'Використано нативну вкладеність h3 всередині .m-card', passed: nested },
        { label: 'Колір h3 змінився', passed: col !== '' && col !== 'rgb(28, 25, 23)' },
      ]
    },
  },

  // 4. Nesting із амперсандом (&:hover)
  {
    id: 4,
    slug: 'nesting-ampersand',
    title: 'Амперсанд у Nesting (&:hover)',
    category: 'Nesting (&)',
    difficulty: 'Базовий',
    story: 'Символ & посилається на батьківський селектор — ідеально для псевдокласів (&:hover, &:focus) всередині одного блоку.',
    task: 'Додайте вкладений стан наведення через символ & усередині .pill, щоб при hover фон ставав #2563eb, а текст — білим.',
    initialCode: `.pill {\n  transition: 0.2s;\n  \n}`,
    solution: `.pill {\n  transition: 0.2s;\n  &:hover {\n    background: #2563eb;\n    color: #fff;\n  }\n}`,
    hints: ['Напишіть &:hover { background: #2563eb; color: #fff; } всередині .pill { ... }'],
    html: `<div class="sheet" style="text-align:center;"><button class="pill" type="button">Наведи курсор</button></div>`,
    baseCss: `${MODERN_BASE}\n.pill { padding: 12px 24px; border-radius: 99px; border: 2px solid #2563eb; background: #fff; color: #2563eb; font-weight: 700; cursor: pointer; }`,
    check: ({ rawCss }) => [
      { label: 'Стан наведення вкладено всередині .pill', passed: /&:hover\s*\{/.test(rawCss) },
    ],
  },

  // 5. Батьківський селектор :has(img)
  {
    id: 5,
    slug: 'has-image',
    title: 'Батьківський селектор :has()',
    category: ':has()',
    difficulty: 'Середній',
    story: '20 років у CSS не можна було вибрати батька за наявністю дитини. Тепер :has() робить це в один рядок! Підсвітіть ТІЛЬКИ ту картку, всередині якої є <img>.',
    task: 'Виберіть за допомогою :has() лише ту картку .card, усередині якої є тег img, і змініть їй колір рамки (#2563eb) та фон (#eff6ff).',
    initialCode: ``,
    solution: `.card:has(img) {\n  border-color: #2563eb;\n  background: #eff6ff;\n}`,
    hints: ['.card:has(img) { border-color: #2563eb; background: #eff6ff; }'],
    html: `<div class="sheet" style="display:grid;grid-template-columns:1fr 1fr;gap:12px;"><div class="card">Тільки текст</div><div class="card"><img src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' width='60' height='36'%3E%3Crect width='60' height='36' rx='6' fill='%232563eb'/%3E%3C/svg%3E" alt="" /><div>З картинкою</div></div></div>`,
    baseCss: `${MODERN_BASE}\n.card { padding: 16px; border-radius: 10px; border: 2px solid #cbd5e1; text-align: center; font-weight: 700; }`,
    check: ({ rawCss, doc, win }) => {
      const cards = doc?.querySelectorAll('.card')
      const c0 = cards?.[0] && win ? win.getComputedStyle(cards[0]).borderColor : ''
      const c1 = cards?.[1] && win ? win.getComputedStyle(cards[1]).borderColor : ''
      return [
        { label: 'Картка вибирається за наявністю зображення всередині', passed: /:has\(\s*img\s*\)/i.test(rawCss) },
        { label: 'Стиль застосовано тільки до картки з картинкою', passed: Boolean(c0 && c1) && c0 !== c1 },
      ]
    },
  },

  // 6. Інтерактивна картка без JS: :has(input:checked)
  {
    id: 6,
    slug: 'has-checked',
    title: 'Тариф без JS (:has(:checked))',
    category: ':has(:checked)',
    difficulty: 'Середній',
    story: 'Клікніть по чекбоксу на прев’ю! За допомогою :has(input:checked) можна підсвітити всю картку тарифу, коли чекбокс усередині увімкнений — без жодного рядка JavaScript!',
    task: 'За допомогою :has() підсвітіть картку .plan (рамка #2563eb, фон #dbeafe), коли її внутрішній чекбокс має стан :checked.',
    initialCode: ``,
    solution: `.plan:has(input:checked) {\n  border-color: #2563eb;\n  background: #dbeafe;\n}`,
    hints: ['.plan:has(input:checked) { border-color: #2563eb; background: #dbeafe; }'],
    html: `<div class="sheet" style="display:grid;gap:10px;"><label class="plan"><input type="checkbox" checked /> Pro Plan (клікни мене)</label><label class="plan"><input type="checkbox" /> Starter Plan</label></div>`,
    baseCss: `${MODERN_BASE}\n.plan { display: flex; align-items: center; gap: 10px; padding: 14px 16px; border: 2px solid #cbd5e1; border-radius: 10px; font-weight: 700; cursor: pointer; }`,
    check: ({ rawCss, doc, win }) => {
      const plans = doc?.querySelectorAll('.plan')
      const b0 = plans?.[0] && win ? win.getComputedStyle(plans[0]).backgroundColor : ''
      const b1 = plans?.[1] && win ? win.getComputedStyle(plans[1]).backgroundColor : ''
      return [
        { label: 'Картка реагує на відмічений чекбокс усередині', passed: /:has\([^)]*:checked[^)]*\)/i.test(rawCss) },
        { label: 'Вибрана картка відрізняється фоном', passed: Boolean(b0 && b1) && b0 !== b1 },
      ]
    },
  },

  // 7. Нульова специфічність :where()
  {
    id: 7,
    slug: 'where-zero-specificity',
    title: 'Нульова специфічність (:where)',
    category: ':where()',
    difficulty: 'Середній',
    story: 'На відміну від :is(), псевдоклас :where() має специфічність (0,0,0) — його ідеально використовувати для базових стилів, які легко перебити одним класом!',
    task: 'Задайте базовий колір тексту #64748b для заголовків h2 та h3 усередині .doc за допомогою псевдокласу :where() із нульовою специфічністю.',
    initialCode: ``,
    solution: `:where(.doc h2, .doc h3) {\n  color: #64748b;\n}`,
    hints: ['Напишіть: :where(.doc h2, .doc h3) { color: #64748b; }'],
    html: `<div class="sheet doc"><h2 style="margin:0 0 6px;">Заголовок H2</h2><h3 class="accent" style="margin:0;">Заголовок H3 (.accent)</h3></div>`,
    baseCss: `${MODERN_BASE}\n.accent { color: #2563eb; }`,
    check: ({ rawCss }) => [
      { label: 'Стиль заголовків має нульову специфічність', passed: /:where\(/i.test(rawCss) && rawCss.includes('color') },
    ],
  },

  // 8. Каскадні шари (@layer)
  {
    id: 8,
    slug: 'cascade-layers',
    title: 'Каскадні шари (@layer)',
    category: '@layer',
    difficulty: 'Просунутий',
    story: 'У @layer перемагає не специфічність, а ПОРЯДОК шарів! Навіть #hero .btn у шарі base програє простому .btn у шарі utilities!',
    task: 'Помістіть правило для .btn із зеленим фоном #10b981 у каскадний шар utilities, щоб перекрити #hero .btn із шару base без !important.',
    initialCode: `@layer base, utilities;\n\n@layer base {\n  #hero .btn { background: #ef4444; }\n}\n\n`,
    solution: `@layer base, utilities;\n\n@layer base {\n  #hero .btn { background: #ef4444; }\n}\n\n@layer utilities {\n  .btn { background: #10b981; }\n}`,
    hints: ['Додайте @layer utilities { .btn { background: #10b981; } } — шар utilities йде пізніше, тому він сильніший за ID у base!'],
    html: `<div class="sheet" id="hero" style="text-align:center;"><button class="btn" type="button">Layer Victory</button></div>`,
    baseCss: `${MODERN_BASE}\n.btn { padding: 12px 24px; border: none; border-radius: 8px; color: #fff; font-weight: 800; }`,
    check: ({ rawCss, doc, win }) => {
      const noImp = !/!important/i.test(rawCss)
      const el = doc?.querySelector('.btn')
      const bg = el && win ? win.getComputedStyle(el).backgroundColor : ''
      return [
        { label: 'Правило в шарі utilities без підвищення пріоритету', passed: noImp && /@layer\s+utilities/i.test(rawCss) },
        { label: 'Кнопка більше не червона (utilities переміг base)', passed: noImp && bg !== 'rgb(239, 68, 68)' && bg !== '' },
      ]
    },
  },

  // 9. Обмеження стилів (@scope)
  {
    id: 9,
    slug: 'css-scope',
    title: 'Пончиковий скоуп (@scope)',
    category: '@scope',
    difficulty: 'Просунутий',
    story: '@scope (.card) to (.nested) застосовує стилі всередині .card, але ЗУПИНЯЄТЬСЯ на межі .nested (donut scope), не протікаючи у вкладені віджети!',
    task: 'Обмежте область дії стилів через @scope від .card до .nested, щоб перефарбувати абзаци p у #2563eb лише в зовнішній картці.',
    initialCode: ``,
    solution: `@scope (.card) to (.nested) {\n  p {\n    color: #2563eb;\n  }\n}`,
    hints: ['@scope (.card) to (.nested) { p { color: #2563eb; } }'],
    html: `<div class="sheet card"><p style="margin:0 0 10px;font-weight:700;">Текст зовнішньої картки (має стати синім)</p><div class="nested" style="padding:12px;background:#f1f5f9;border-radius:8px;"><p style="margin:0;">Вкладений віджет (залишається темним!)</p></div></div>`,
    baseCss: MODERN_BASE,
    check: ({ rawCss }) => [
      { label: 'Дія стилів обмежена між .card та .nested', passed: /@scope\s*\(\s*\.card\s*\)\s*to\s*\(\s*\.nested\s*\)/i.test(rawCss) },
    ],
  },

  // 10. Змішування кольорів у CSS (color-mix)
  {
    id: 10,
    slug: 'color-mix',
    title: 'Алхімія кольорів (color-mix)',
    category: 'color-mix()',
    difficulty: 'Середній',
    story: 'Функція color-mix(in oklch, #2563eb 25%, white) дозволяє прямо в CSS змішувати будь-які кольори та створювати світлі/темні відтінки!',
    task: 'Створіть колір фону для .mixed-box за допомогою функції color-mix(), змішавши 25% #2563eb із білим у просторі oklch або srgb.',
    selectorMode: { before: '.mixed-box {', after: '}', targetSelector: '.mixed-box' },
    initialCode: '  ',
    solution: '  background-color: color-mix(in oklch, #2563eb 25%, white);',
    hints: ['Приклад: background-color: color-mix(in oklch, #2563eb 25%, white);'],
    html: `<div class="sheet"><div class="mixed-box">Змішаний колір у CSS</div></div>`,
    baseCss: `${MODERN_BASE}\n.mixed-box { padding: 24px; border-radius: 10px; border: 2px solid #2563eb; font-weight: 700; text-align: center; }`,
    check: ({ getProp }) => [
      { label: 'Фон отримано змішуванням кольорів у CSS', passed: /color-mix\(\s*in\s+(oklch|srgb|hsl|lab)/i.test(getProp('.mixed-box', 'background-color') || getProp('.mixed-box', 'background') || '') },
    ],
  },

  // 11. Функція light-dark()
  {
    id: 11,
    slug: 'light-dark-fn',
    title: 'Дві теми в 1 рядок (light-dark)',
    category: 'light-dark()',
    difficulty: 'Просунутий',
    story: 'Нова функція light-dark(світлий, темний) автоматично обирає колір залежно від color-scheme елемента!',
    task: 'Увімкніть підтримку обох колірних схем для .adaptive та задайте фон (#ffffff / #0f172a) і текст (#0f172a / #f8fafc) через функцію light-dark().',
    selectorMode: { before: '.adaptive {', after: '}', targetSelector: '.adaptive' },
    initialCode: '  ',
    solution: '  color-scheme: light dark;\n  background: light-dark(#ffffff, #0f172a);\n  color: light-dark(#0f172a, #f8fafc);',
    hints: ['light-dark() працює тільки разом із color-scheme: light dark;'],
    html: `<div class="sheet adaptive"><strong>light-dark()</strong> — дві теми без @media!</div>`,
    baseCss: MODERN_BASE,
    check: ({ getProp }) => {
      const cs = (getProp('.adaptive', 'color-scheme') || '').toLowerCase()
      const bg = (getProp('.adaptive', 'background') || getProp('.adaptive', 'background-color') || '').toLowerCase()
      return [
        { label: 'Увімкнено підтримку світлої та темної схем', passed: cs.includes('light') && cs.includes('dark') },
        { label: 'Кольори задані для обох тем одночасно', passed: bg.includes('light-dark(') },
      ]
    },
  },

  // 12. Типізована змінна (@property)
  {
    id: 12,
    slug: 'at-property',
    title: 'Типізована змінна (@property)',
    category: '@property',
    difficulty: 'Просунутий',
    story: 'Директива @property реєструє тип CSS-змінної (напр. <angle> або <color>), завдяки чому браузер може плавно її анімувати!',
    task: 'Завершіть реєстрацію @property --angle: вкажіть тип <angle>, вимкніть успадкування та задайте початкове значення 0deg.',
    initialCode: `@property --angle {\n  \n}`,
    solution: `@property --angle {\n  syntax: "<angle>";\n  inherits: false;\n  initial-value: 0deg;\n}`,
    hints: ['Три обов’язкові поля: syntax: "<angle>"; inherits: false; initial-value: 0deg;'],
    html: `<div class="sheet" style="text-align:center;"><div class="ring">Typed @property</div></div>`,
    baseCss: `${MODERN_BASE}\n.ring { display: inline-block; padding: 20px 28px; border-radius: 12px; background: conic-gradient(from var(--angle, 0deg), #2563eb, #a3e635, #2563eb); color: #fff; font-weight: 800; }`,
    check: ({ rawCss }) => {
      const n = rawCss.toLowerCase()
      return [
        { label: 'Вказано кутовий тип для змінної', passed: n.includes('syntax') && n.includes('<angle>') },
        { label: 'Налаштовано успадкування та початкове значення', passed: n.includes('inherits') && n.includes('initial-value') },
      ]
    },
  },

  // 13. Балансування рядків заголовка (text-wrap: balance)
  {
    id: 13,
    slug: 'text-wrap-balance',
    title: 'Баланс заголовка (text-wrap: balance)',
    category: 'text-wrap',
    difficulty: 'Базовий',
    story: 'Негарне «сирітське» слово в останньому рядку заголовка виправляється однією сучасною властивістю — text-wrap: balance!',
    task: 'Увімкніть автоматичне балансування рядків тексту для заголовка .headline.',
    selectorMode: { before: '.headline {', after: '}', targetSelector: '.headline' },
    initialCode: '  ',
    solution: '  text-wrap: balance;',
    hints: ['Напишіть: text-wrap: balance;'],
    html: `<div class="sheet" style="max-width:340px;"><h2 class="headline" style="margin:0;text-align:center;">Сучасний CSS автоматично балансує рядки заголовка</h2></div>`,
    baseCss: MODERN_BASE,
    check: ({ getProp }) => [
      { label: 'Увімкнено балансування рядків заголовка', passed: (getProp('.headline', 'text-wrap') || '').toLowerCase() === 'balance' },
    ],
  },

  // 14. :has() + комбінатор сусіда
  {
    id: 14,
    slug: 'has-sibling',
    title: 'Попередній сусід через :has(+)',
    category: ':has(+ ...)',
    difficulty: 'Просунутий',
    story: 'CSS-комбінатор + вибирає НАСТУПНОГО сусіда, а :has(+ ...) дозволяє вибрати ПОПЕРЕДНЬОГО сусіда!',
    task: 'Виберіть заголовок h2, після якого одразу йде сусідній елемент .subtitle (через :has() і комбінатор +), та зменшіть його нижній відступ до 4px.',
    initialCode: ``,
    solution: `h2:has(+ .subtitle) {\n  margin-bottom: 4px;\n}`,
    hints: ['h2:has(+ .subtitle) { margin-bottom: 4px; }'],
    html: `<div class="sheet"><h2 style="margin:0 0 24px;">Заголовок із підзаголовком</h2><p class="subtitle" style="margin:0;color:#2563eb;font-weight:600;">Підзаголовок (.subtitle)</p></div>`,
    baseCss: MODERN_BASE,
    check: ({ rawCss }) => [
      { label: 'Вибрано заголовок, після якого йде підзаголовок', passed: /h2:has\(\s*\+\s*\.subtitle\s*\)/i.test(rawCss) },
    ],
  },

  // 15. Nesting із вкладеним @media
  {
    id: 15,
    slug: 'nesting-media',
    title: 'Вкладений @media всередині селектора',
    category: 'Nesting + @media',
    difficulty: 'Середній',
    story: 'У нативному CSS Nesting можна писати @media прямо всередині селектора, щоб не дублювати назву класу!',
    task: 'Додайте вкладений медіа-запит усередині .box для ширини від 500px, щоб змінити фон на #2563eb, а текст — на білий.',
    initialCode: `.box {\n  padding: 20px;\n  border-radius: 10px;\n  background: #e2e8f0;\n  /* Додайте вкладений @media тут */\n  \n}`,
    solution: `.box {\n  padding: 20px;\n  border-radius: 10px;\n  background: #e2e8f0;\n  @media (min-width: 500px) {\n    background: #2563eb;\n    color: #fff;\n  }\n}`,
    hints: ['Просто напишіть @media (min-width: 500px) { background: #2563eb; color: #fff; } усередині .box { ... }!'],
    html: `<div class="sheet"><div class="box">Nested @media</div></div>`,
    baseCss: MODERN_BASE,
    check: ({ rawCss }) => [
      { label: 'Адаптивне правило вкладено всередині .box', passed: /\.box\s*\{[\s\S]*@media\s*\(/i.test(rawCss) },
    ],
  },

  // 16. @starting-style (анімація появи)
  {
    id: 16,
    slug: 'starting-style',
    title: 'Початковий кадр (@starting-style)',
    category: '@starting-style',
    difficulty: 'Просунутий',
    story: 'Нова директива @starting-style задає початковий стан для transition у момент першої появи елемента (наприклад, для <dialog> чи popover).',
    task: 'Додайте всередині .modal блок @starting-style, який задає початкову прозорість 0 та легке зменшення масштабу (0.95) перед появою.',
    initialCode: `.modal {\n  opacity: 1;\n  transition: opacity 0.3s, transform 0.3s;\n  \n}`,
    solution: `.modal {\n  opacity: 1;\n  transition: opacity 0.3s, transform 0.3s;\n  @starting-style {\n    opacity: 0;\n    transform: scale(0.95);\n  }\n}`,
    hints: ['@starting-style { opacity: 0; transform: scale(0.95); }'],
    html: `<div class="sheet"><div class="modal" style="padding:20px;background:#eff6ff;border-radius:10px;font-weight:700;">Smooth Entry Modal</div></div>`,
    baseCss: MODERN_BASE,
    check: ({ rawCss }) => [
      { label: 'Задано початкову прозорість перед появою елемента', passed: /@starting-style\s*\{[\s\S]*opacity\s*:\s*0/i.test(rawCss) },
    ],
  },

  // 17. accent-color + color-scheme
  {
    id: 17,
    slug: 'accent-color-modern',
    title: 'Фірмовий колір контролів (accent-color)',
    category: 'accent-color',
    difficulty: 'Базовий',
    story: 'Раніше перефарбування чекбоксів і радіокнопок вимагало 50 рядків хаків. Тепер достатньо 1 рядка — accent-color!',
    task: 'Змініть фірмовий акцентний колір контролів форми всередині .controls (наприклад, на #2563eb).',
    selectorMode: { before: '.controls {', after: '}', targetSelector: '.controls' },
    initialCode: '  ',
    solution: '  accent-color: #2563eb;',
    hints: ['Напишіть: accent-color: #2563eb;'],
    html: `<div class="sheet controls" style="display:flex;gap:18px;align-items:center;justify-content:center;"><label><input type="checkbox" checked /> Чекбокс</label><label><input type="radio" checked /> Радіо</label><input type="range" value="70" /></div>`,
    baseCss: MODERN_BASE,
    check: ({ getProp }) => [
      { label: 'Задано фірмовий акцентний колір контролів', passed: Boolean(getProp('.controls', 'accent-color')) },
    ],
  },

  // 18. Фінальний бос: Modern CSS Combo
  {
    id: 18,
    slug: 'modern-boss',
    title: 'Фінальний бос: Картка 2026',
    category: 'Modern CSS Boss',
    difficulty: 'Просунутий',
    story: 'Поєднайте три суперсили сучасного CSS в одному блоці: Nesting, :has(input:checked) та color-mix()!',
    task: 'Всередині .smart-card додайте вкладений стан через & та :has() для відміченого чекбокса: задайте рамку #2563eb і фон через color-mix() (15% #2563eb із білим).',
    initialCode: `.smart-card {\n  border: 2px solid #cbd5e1;\n  padding: 18px;\n  border-radius: 12px;\n  \n}`,
    solution: `.smart-card {\n  border: 2px solid #cbd5e1;\n  padding: 18px;\n  border-radius: 12px;\n  &:has(input:checked) {\n    background: color-mix(in oklch, #2563eb 15%, white);\n    border-color: #2563eb;\n  }\n}`,
    hints: ['Всередині .smart-card напишіть &:has(input:checked) { background: color-mix(in oklch, #2563eb 15%, white); border-color: #2563eb; }'],
    html: `<label class="sheet smart-card" style="display:flex;gap:10px;align-items:center;font-weight:700;cursor:pointer;"><input type="checkbox" checked /> Сучасна CSS-картка 2026</label>`,
    baseCss: MODERN_BASE,
    check: ({ rawCss }) => [
      { label: 'Додано вкладений стан для відміченого чекбокса', passed: /&:has\([^)]*:checked[^)]*\)/i.test(rawCss) },
      { label: 'Фон створено змішуванням кольорів у CSS', passed: /color-mix\(/i.test(rawCss) },
    ],
  },
]
