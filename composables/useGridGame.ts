import { type QuestLevel } from './useCssQuestEngine'

const CITY_BASE = `
  *, *::before, *::after { box-sizing: border-box; }
  body {
    margin: 0;
    padding: 20px;
    min-height: 100vh;
    background: #edf3e4;
    font-family: ui-monospace, SFMono-Regular, Menlo, monospace;
    display: flex;
    align-items: center;
    justify-content: center;
    color: #1a2e05;
  }
  .city-board {
    width: 100%;
    max-width: 540px;
    min-height: 320px;
    background: #ffffff;
    border: 2px solid #84cc16;
    border-radius: 12px;
    padding: 14px;
    box-shadow: 0 12px 28px rgba(101, 163, 13, 0.14);
  }
  .city {
    width: 100%;
    height: 290px;
    background:
      linear-gradient(rgba(132, 204, 22, 0.14) 1px, transparent 1px),
      linear-gradient(90deg, rgba(132, 204, 22, 0.14) 1px, transparent 1px);
    background-size: 40px 40px;
    border: 1px dashed #a3e635;
    border-radius: 8px;
    padding: 8px;
  }
  .bldg {
    border-radius: 8px;
    padding: 10px;
    font-weight: 800;
    font-size: 0.82rem;
    display: flex;
    align-items: center;
    justify-content: center;
    text-align: center;
    border: 2px solid rgba(0,0,0,0.08);
  }
  .park { background: #bbf7d0; color: #14532d; }
  .tower { background: #bae6fd; color: #0c4a6e; }
  .station { background: #fde68a; color: #78350f; }
  .hq { background: #fecdd3; color: #881337; }
  .road { background: #e2e8f0; color: #334155; }
`

export const GRID_LEVELS: QuestLevel[] = [
  // 1. display: grid + 2 колонки
  {
    id: 1,
    slug: 'grid-two-cols',
    title: 'Два квартали (grid-template-columns)',
    category: 'grid-template-columns',
    difficulty: 'Базовий',
    story: 'Будівлі зараз стоять вертикально одна під одною. Увімкніть CSS Grid і поділіть місто на 2 рівні колонки!',
    task: 'Перетворіть .city на сітку та поділіть її на 2 однакові колонки.',
    selectorMode: { before: '.city {', after: '}', targetSelector: '.city' },
    initialCode: '  ',
    solution: '  display: grid;\n  grid-template-columns: 1fr 1fr;',
    hints: ['display: grid; grid-template-columns: 1fr 1fr; (або repeat(2, 1fr))'],
    html: `<div class="city-board"><div class="city"><div class="bldg park">🌳 Парк</div><div class="bldg tower">🏢 Башта</div></div></div>`,
    baseCss: CITY_BASE,
    check: ({ doc, win }) => {
      const c = doc?.querySelector('.city')
      const st = c && win ? win.getComputedStyle(c) : null
      const cols = st?.gridTemplateColumns.trim().split(/\s+/).length ?? 0
      return [
        { label: 'Контейнер працює як сітка', passed: st?.display === 'grid' },
        { label: 'Створено рівно 2 колонки', passed: cols === 2 },
      ]
    },
  },

  // 2. repeat(3, 1fr)
  {
    id: 2,
    slug: 'grid-repeat-3',
    title: 'Три рівні проспекти (repeat)',
    category: 'repeat()',
    difficulty: 'Базовий',
    story: 'Функція repeat(N, 1fr) створює N однакових колонок без повторення.',
    task: 'Поділіть .city на 3 однакові колонки, використавши функцію repeat().',
    selectorMode: { before: '.city {\n  display: grid;', after: '}', targetSelector: '.city' },
    initialCode: '  ',
    solution: '  grid-template-columns: repeat(3, 1fr);',
    hints: ['Напишіть: grid-template-columns: repeat(3, 1fr);'],
    html: `<div class="city-board"><div class="city"><div class="bldg park">1</div><div class="bldg tower">2</div><div class="bldg station">3</div></div></div>`,
    baseCss: `${CITY_BASE}\n.city { display: grid; }`,
    check: ({ getProp, doc, win }) => {
      const raw = (getProp('.city', 'grid-template-columns') || '').toLowerCase()
      const c = doc?.querySelector('.city')
      const cols = c && win ? win.getComputedStyle(c).gridTemplateColumns.trim().split(/\s+/).length : 0
      return [
        { label: 'Колонки задані через функцію повторення', passed: raw.includes('repeat(') },
        { label: 'У сітці рівно 3 колонки', passed: cols === 3 },
      ]
    },
  },

  // 3. Асиметричні пропорції (1fr 2fr 1fr)
  {
    id: 3,
    slug: 'grid-asymmetric',
    title: 'Центральний бульвар (1fr 2fr 1fr)',
    category: 'fr units',
    difficulty: 'Базовий',
    story: 'Центральний квартал має бути вдвічі ширшим за бічні райони.',
    task: 'Поділіть .city на 3 колонки у пропорції 1fr, 2fr та 1fr.',
    selectorMode: { before: '.city {\n  display: grid;\n  gap: 8px;', after: '}', targetSelector: '.city' },
    initialCode: '  ',
    solution: '  grid-template-columns: 1fr 2fr 1fr;',
    hints: ['Напишіть: grid-template-columns: 1fr 2fr 1fr;'],
    html: `<div class="city-board"><div class="city"><div class="bldg park">1fr</div><div class="bldg tower">2fr Центр</div><div class="bldg station">1fr</div></div></div>`,
    baseCss: `${CITY_BASE}\n.city { display: grid; gap: 8px; }`,
    check: ({ getProp }) => [
      { label: 'Три колонки у пропорції 1 : 2 : 1', passed: /\b1fr\s+2fr\s+1fr\b/.test((getProp('.city', 'grid-template-columns') || '').toLowerCase()) },
    ],
  },

  // 4. grid-template-rows
  {
    id: 4,
    slug: 'grid-rows',
    title: 'Поверхи міста (grid-template-rows)',
    category: 'grid-template-rows',
    difficulty: 'Базовий',
    story: 'Окрім колонок, Grid керує й висотою рядків! Верхня шапка має бути 60px, середина 1fr, а підвал 50px.',
    task: 'Налаштуйте висоту 3 рядків у .city: верхній 60px, середній 1fr і нижній 50px.',
    selectorMode: { before: '.city {\n  display: grid;\n  gap: 8px;', after: '}', targetSelector: '.city' },
    initialCode: '  ',
    solution: '  grid-template-rows: 60px 1fr 50px;',
    hints: ['Напишіть: grid-template-rows: 60px 1fr 50px;'],
    html: `<div class="city-board"><div class="city"><div class="bldg station">Header (60px)</div><div class="bldg park">Main (1fr)</div><div class="bldg road">Footer (50px)</div></div></div>`,
    baseCss: `${CITY_BASE}\n.city { display: grid; gap: 8px; }`,
    check: ({ getProp }) => [
      { label: 'Три рядки висотою 60px, гнучкий та 50px', passed: /\b60px\s+1fr\s+50px\b/.test((getProp('.city', 'grid-template-rows') || '').toLowerCase()) },
    ],
  },

  // 5. gap (row-gap та column-gap)
  {
    id: 5,
    slug: 'grid-gaps',
    title: 'Вулиці та провулки (gap)',
    category: 'gap',
    difficulty: 'Базовий',
    story: 'Будівлі злиплися. Прокладемо широкі горизонтальні проспекти (row-gap: 20px) і вужчі вертикальні провулки (column-gap: 10px).',
    task: 'Встановіть у .city проміжок 20px між рядками та 10px між колонками.',
    selectorMode: { before: '.city {\n  display: grid;\n  grid-template-columns: repeat(2, 1fr);', after: '}', targetSelector: '.city' },
    initialCode: '  ',
    solution: '  gap: 20px 10px;',
    hints: ['Скорочення gap: <row-gap> <column-gap>; — тобто gap: 20px 10px;'],
    html: `<div class="city-board"><div class="city"><div class="bldg park">A</div><div class="bldg tower">B</div><div class="bldg station">C</div><div class="bldg hq">D</div></div></div>`,
    baseCss: `${CITY_BASE}\n.city { display: grid; grid-template-columns: repeat(2, 1fr); }`,
    check: ({ doc, win }) => {
      const c = doc?.querySelector('.city')
      const st = c && win ? win.getComputedStyle(c) : null
      return [
        { label: 'Проміжок між рядками становить 20px', passed: st?.rowGap === '20px' },
        { label: 'Проміжок між колонками становить 10px', passed: st?.columnGap === '10px' },
      ]
    },
  },

  // 6. grid-column: 1 / 3 (розтягнення на 2 колонки)
  {
    id: 6,
    slug: 'grid-col-lines',
    title: 'Широка ратуша (grid-column)',
    category: 'grid-column',
    difficulty: 'Базовий',
    story: 'У 3-колонковій сітці лінії нумеруються від 1 до 4. Розтягніть .hq від лінії 1 до лінії 3!',
    task: 'Розтягніть .hq по горизонталі на 2 перші колонки сітки.',
    selectorMode: { before: '.hq {', after: '}', targetSelector: '.hq' },
    initialCode: '  ',
    solution: '  grid-column: 1 / 3;',
    hints: ['Напишіть: grid-column: 1 / 3;'],
    html: `<div class="city-board"><div class="city"><div class="bldg hq">🏛 Ратуша (1 / 3)</div><div class="bldg park">🌳</div><div class="bldg tower">🏢</div><div class="bldg station">🚉</div><div class="bldg road">🛣</div></div></div>`,
    baseCss: `${CITY_BASE}\n.city { display: grid; grid-template-columns: repeat(3, 1fr); gap: 8px; }`,
    check: ({ doc }) => {
      const hq = doc?.querySelector('.hq')?.getBoundingClientRect()
      const pk = doc?.querySelector('.park')?.getBoundingClientRect()
      return [{ label: '.hq займає ширину рівно 2 колонок', passed: Boolean(hq && pk && hq.width > pk.width * 1.8) }]
    },
  },

  // 7. grid-column: 1 / -1 (на всю ширину!)
  {
    id: 7,
    slug: 'grid-full-span',
    title: 'Міст через усе місто (1 / -1)',
    category: '1 / -1',
    difficulty: 'Середній',
    story: 'Лінія -1 — це завжди ОСТАННЯ вертикальна лінія сітки, скільки б колонок у ній не було!',
    task: 'Розтягніть .road на всю ширину сітки від першої до останньої (-1) вертикальної лінії.',
    selectorMode: { before: '.road {', after: '}', targetSelector: '.road' },
    initialCode: '  ',
    solution: '  grid-column: 1 / -1;',
    hints: ['Використайте grid-column: 1 / -1;'],
    html: `<div class="city-board"><div class="city"><div class="bldg road">🌉 Міст (1 / -1)</div><div class="bldg park">1</div><div class="bldg tower">2</div><div class="bldg station">3</div><div class="bldg hq">4</div></div></div>`,
    baseCss: `${CITY_BASE}\n.city { display: grid; grid-template-columns: repeat(4, 1fr); gap: 8px; }`,
    check: ({ getProp }) => [
      { label: 'Міст розтягнутий від першої до останньої колонки', passed: /1\s*\/\s*-1/.test(getProp('.road', 'grid-column') || '') },
    ],
  },

  // 8. grid-column: span 2
  {
    id: 8,
    slug: 'grid-span',
    title: 'Ключове слово span',
    category: 'span N',
    difficulty: 'Базовий',
    story: 'Якщо не хочеться рахувати номери ліній, можна просто сказати «займи 2 клітинки» через span 2!',
    task: 'Зробіть так, щоб .tower займав 2 колонки по ширині за допомогою ключового слова span.',
    selectorMode: { before: '.tower {', after: '}', targetSelector: '.tower' },
    initialCode: '  ',
    solution: '  grid-column: span 2;',
    hints: ['Напишіть: grid-column: span 2;'],
    html: `<div class="city-board"><div class="city"><div class="bldg park">🌳</div><div class="bldg tower">🏢 Бізнес-центр (span 2)</div><div class="bldg station">🚉</div><div class="bldg hq">🏛</div><div class="bldg road">🛣</div></div></div>`,
    baseCss: `${CITY_BASE}\n.city { display: grid; grid-template-columns: repeat(3, 1fr); gap: 8px; }`,
    check: ({ getProp }) => [
      { label: 'Вежа охоплює 2 колонки по ширині', passed: /span\s+2/.test((getProp('.tower', 'grid-column') || '').toLowerCase()) },
    ],
  },

  // 9. grid-row: 1 / 3 (високий хмарочос)
  {
    id: 9,
    slug: 'grid-row-span',
    title: 'Хмарочос на 2 поверхи (grid-row)',
    category: 'grid-row',
    difficulty: 'Середній',
    story: 'Хмарочос .tower має зайняти обидва рядки по висоті!',
    task: 'Розтягніть .tower по вертикалі на обидва рядки сітки.',
    selectorMode: { before: '.tower {', after: '}', targetSelector: '.tower' },
    initialCode: '  ',
    solution: '  grid-row: span 2;',
    hints: ['Напишіть: grid-row: span 2; або grid-row: 1 / 3;'],
    html: `<div class="city-board"><div class="city"><div class="bldg tower">🏙 Хмарочос</div><div class="bldg park">🌳</div><div class="bldg station">🚉</div></div></div>`,
    baseCss: `${CITY_BASE}\n.city { display: grid; grid-template-columns: 1fr 1fr; grid-template-rows: 1fr 1fr; gap: 8px; }`,
    check: ({ doc }) => {
      const t = doc?.querySelector('.tower')?.getBoundingClientRect()
      const p = doc?.querySelector('.park')?.getBoundingClientRect()
      return [{ label: '.tower займає висоту 2 рядків', passed: Boolean(t && p && t.height > p.height * 1.8) }]
    },
  },

  // 10. 2D-позиція (grid-column + grid-row)
  {
    id: 10,
    slug: 'grid-2d-placement',
    title: 'Точні координати (2D)',
    category: 'grid-column + grid-row',
    difficulty: 'Середній',
    story: 'Поставте штаб .hq точно у правий нижній кут сітки 3×3!',
    task: 'Розмістіть .hq точно в 3-й колонці та 3-му рядку сітки.',
    selectorMode: { before: '.hq {', after: '}', targetSelector: '.hq' },
    initialCode: '  ',
    solution: '  grid-column: 3;\n  grid-row: 3;',
    hints: ['Напишіть: grid-column: 3; grid-row: 3;'],
    html: `<div class="city-board"><div class="city"><div class="bldg hq">🏛 HQ (3, 3)</div></div></div>`,
    baseCss: `${CITY_BASE}\n.city { display: grid; grid-template-columns: repeat(3, 1fr); grid-template-rows: repeat(3, 1fr); gap: 8px; }`,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.hq')
      const st = el && win ? win.getComputedStyle(el) : null
      return [
        { label: 'Штаб розташований у 3-й колонці', passed: st?.gridColumnStart === '3' },
        { label: 'Штаб розташований у 3-му рядку', passed: st?.gridRowStart === '3' },
      ]
    },
  },

  // 11. place-items: center
  {
    id: 11,
    slug: 'place-items-center',
    title: 'Центрування в 1 рядок (place-items)',
    category: 'place-items',
    difficulty: 'Базовий',
    story: 'Найкоротший спосіб відцентрувати елемент у CSS — display: grid; place-items: center;',
    task: 'Відцентруйте елемент усередині .city по горизонталі й вертикалі однією скороченою властивістю.',
    selectorMode: { before: '.city {\n  display: grid;', after: '}', targetSelector: '.city' },
    initialCode: '  ',
    solution: '  place-items: center;',
    hints: ['Напишіть: place-items: center;'],
    html: `<div class="city-board"><div class="city"><div class="bldg hq" style="width:140px;height:80px;">🗽 Монумент</div></div></div>`,
    baseCss: `${CITY_BASE}\n.city { display: grid; }`,
    check: ({ doc, win }) => {
      const c = doc?.querySelector('.city')
      const st = c && win ? win.getComputedStyle(c) : null
      return [{ label: 'Елемент відцентрований по горизонталі й вертикалі', passed: st?.alignItems === 'center' && st?.justifyItems === 'center' }]
    },
  },

  // 12. grid-template-areas (візуальна карта макета!)
  {
    id: 12,
    slug: 'grid-areas',
    title: 'Візуальна карта (grid-template-areas)',
    category: 'grid-template-areas',
    difficulty: 'Середній',
    story: 'grid-template-areas дозволяє буквально «намалювати» макет міста словами! Зони вже названі: header, nav, main.',
    task: 'Опишіть карту іменованих зон у .city: верхній рядок — двічі header, нижній — nav та main.',
    selectorMode: { before: '.city {\n  display: grid;\n  grid-template-columns: 140px 1fr;\n  grid-template-rows: 60px 1fr;\n  gap: 8px;', after: '}', targetSelector: '.city' },
    initialCode: '  ',
    solution: '  grid-template-areas:\n    "header header"\n    "nav main";',
    hints: ['Напишіть: grid-template-areas: "header header" "nav main";'],
    html: `<div class="city-board"><div class="city"><div class="bldg station" style="grid-area:header;">Header</div><div class="bldg road" style="grid-area:nav;">Nav</div><div class="bldg park" style="grid-area:main;">Main</div></div></div>`,
    baseCss: `${CITY_BASE}\n.city { display: grid; grid-template-columns: 140px 1fr; grid-template-rows: 60px 1fr; gap: 8px; }`,
    check: ({ getProp }) => {
      const raw = (getProp('.city', 'grid-template-areas') || '').toLowerCase()
      return [
        { label: 'Верхній рядок карти зайнятий зоною header', passed: /["']header\s+header["']/.test(raw) },
        { label: 'Нижній рядок карти поділений на nav і main', passed: /["']nav\s+main["']/.test(raw) },
      ]
    },
  },

  // 13. minmax() для сайдбара
  {
    id: 13,
    slug: 'grid-minmax',
    title: 'Еластичний сайдбар (minmax)',
    category: 'minmax()',
    difficulty: 'Середній',
    story: 'Сайдбар не має бути вужчим за 120px, але й не ширшим за 200px, а решту забирає 1fr.',
    task: 'Налаштуйте 2 колонки у .city: перша гнучка від 120px до 200px через minmax(), а друга займає решту (1fr).',
    selectorMode: { before: '.city {\n  display: grid;\n  gap: 8px;', after: '}', targetSelector: '.city' },
    initialCode: '  ',
    solution: '  grid-template-columns: minmax(120px, 200px) 1fr;',
    hints: ['Напишіть: grid-template-columns: minmax(120px, 200px) 1fr;'],
    control: 'viewport-width',
    html: `<div class="city-board"><div class="city"><div class="bldg road">Sidebar<br/>120–200px</div><div class="bldg park">Main (1fr)</div></div></div>`,
    baseCss: `${CITY_BASE}\n.city { display: grid; gap: 8px; }`,
    check: ({ getProp }) => {
      const raw = (getProp('.city', 'grid-template-columns') || '').toLowerCase()
      return [{ label: 'Перша колонка 120–200px, друга займає решту', passed: /minmax\(\s*120px\s*,\s*200px\s*\)\s+1fr/.test(raw) }]
    },
  },

  // 14. Адаптивна сітка без @media: repeat(auto-fit, minmax(140px, 1fr))
  {
    id: 14,
    slug: 'grid-auto-fit',
    title: 'Магія RAM (auto-fit + minmax)',
    category: 'auto-fit',
    difficulty: 'Просунутий',
    story: 'Найпотужніший рядок CSS Grid: repeat(auto-fit, minmax(140px, 1fr)) автоматично змінює кількість колонок без жодного @media-запиту! Потягніть повзунок екрана!',
    task: 'Створіть у .city адаптивні колонки через repeat() з auto-fit та minmax(), де мінімальна ширина 140px, а максимальна — 1fr.',
    selectorMode: { before: '.city {\n  display: grid;\n  gap: 8px;', after: '}', targetSelector: '.city' },
    initialCode: '  ',
    solution: '  grid-template-columns: repeat(auto-fit, minmax(140px, 1fr));',
    hints: ['Напишіть: grid-template-columns: repeat(auto-fit, minmax(140px, 1fr));'],
    control: 'viewport-width',
    html: `<div class="city-board"><div class="city" style="height:auto;"><div class="bldg park">1</div><div class="bldg tower">2</div><div class="bldg station">3</div><div class="bldg hq">4</div></div></div>`,
    baseCss: `${CITY_BASE}\n.city { display: grid; gap: 8px; }`,
    check: ({ getProp }) => {
      const raw = (getProp('.city', 'grid-template-columns') || '').toLowerCase()
      return [
        { label: 'Колонки автоматично підлаштовуються під ширину', passed: raw.includes('auto-fit') && raw.includes('minmax(') && raw.includes('1fr') },
      ]
    },
  },

  // 15. justify-self та align-self
  {
    id: 15,
    slug: 'grid-self-align',
    title: 'Позиція всередині клітинки',
    category: 'justify-self / align-self',
    difficulty: 'Середній',
    story: 'Окремий об’єкт усередині своєї клітинки можна притиснути до будь-якого кута через justify-self та align-self.',
    task: 'Притисніть .station до правого нижнього кута всередині її клітинки сітки.',
    selectorMode: { before: '.station {', after: '}', targetSelector: '.station' },
    initialCode: '  ',
    solution: '  justify-self: end;\n  align-self: end;',
    hints: ['Напишіть: justify-self: end; align-self: end; (або place-self: end;).'],
    html: `<div class="city-board"><div class="city"><div class="bldg station" style="width:110px;height:60px;">🚉 Кіоск</div></div></div>`,
    baseCss: `${CITY_BASE}\n.city { display: grid; }`,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.station')
      const st = el && win ? win.getComputedStyle(el) : null
      return [
        { label: 'Об’єкт притиснутий до правого краю клітинки', passed: st?.justifySelf === 'end' || st?.justifySelf === 'flex-end' },
        { label: 'Об’єкт притиснутий до нижнього краю клітинки', passed: st?.alignSelf === 'end' || st?.alignSelf === 'flex-end' },
      ]
    },
  },

  // 16. grid-auto-rows
  {
    id: 16,
    slug: 'grid-auto-rows',
    title: 'Автоматичні рядки (grid-auto-rows)',
    category: 'grid-auto-rows',
    difficulty: 'Середній',
    story: 'Коли в сітку приходять нові елементи з бази даних, їхню висоту контролює grid-auto-rows.',
    task: 'Встановіть автоматичну висоту 70px для всіх неявних рядків у .city.',
    selectorMode: { before: '.city {\n  display: grid;\n  grid-template-columns: repeat(2, 1fr);\n  gap: 8px;', after: '}', targetSelector: '.city' },
    initialCode: '  ',
    solution: '  grid-auto-rows: 70px;',
    hints: ['Напишіть: grid-auto-rows: 70px;'],
    html: `<div class="city-board"><div class="city" style="height:auto;"><div class="bldg park">1</div><div class="bldg tower">2</div><div class="bldg station">3</div><div class="bldg hq">4</div></div></div>`,
    baseCss: `${CITY_BASE}\n.city { display: grid; grid-template-columns: repeat(2, 1fr); gap: 8px; }`,
    check: ({ doc, win }) => {
      const c = doc?.querySelector('.city')
      return [{ label: 'Неявні рядки мають фіксовану висоту 70px', passed: (c && win ? win.getComputedStyle(c).gridAutoRows : '') === '70px' }]
    },
  },

  // 17. grid-auto-flow: dense (заповнення дірок!)
  {
    id: 17,
    slug: 'grid-dense',
    title: 'Заповнення пустот (dense)',
    category: 'grid-auto-flow: dense',
    difficulty: 'Просунутий',
    story: 'Через широкий блок span 2 у першому рядку утворилась пуста дірка! Режим dense автоматично переставить менший блок у вільне місце.',
    task: 'Увімкніть щільне автозаповнення (dense) у .city, щоб менші блоки заповнювали порожні клітинки.',
    selectorMode: { before: '.city {\n  display: grid;\n  grid-template-columns: repeat(3, 1fr);\n  gap: 8px;', after: '}', targetSelector: '.city' },
    initialCode: '  ',
    solution: '  grid-auto-flow: dense;',
    hints: ['Напишіть: grid-auto-flow: dense;'],
    html: `<div class="city-board"><div class="city"><div class="bldg park">1</div><div class="bldg tower" style="grid-column:span 2;">2 (span 2)</div><div class="bldg station" style="grid-column:span 2;">3 (span 2)</div><div class="bldg hq">4 (малий)</div></div></div>`,
    baseCss: `${CITY_BASE}\n.city { display: grid; grid-template-columns: repeat(3, 1fr); gap: 8px; }`,
    check: ({ doc, win }) => {
      const c = doc?.querySelector('.city')
      return [{ label: 'Увімкнено щільне заповнення порожніх клітинок', passed: (c && win ? win.getComputedStyle(c).gridAutoFlow : '').includes('dense') }]
    },
  },

  // 18. grid-area (скорочення 4 координат)
  {
    id: 18,
    slug: 'grid-area-shorthand',
    title: 'Координати через grid-area',
    category: 'grid-area',
    difficulty: 'Просунутий',
    story: 'grid-area приймає 4 лінії: row-start / col-start / row-end / col-end.',
    task: 'Розмістіть .park у центральному квадраті від 2-ї до 4-ї лінії по рядках і колонках.',
    selectorMode: { before: '.park {', after: '}', targetSelector: '.park' },
    initialCode: '  ',
    solution: '  grid-area: 2 / 2 / 4 / 4;',
    hints: ['Порядок: row-start / col-start / row-end / col-end → 2 / 2 / 4 / 4;'],
    html: `<div class="city-board"><div class="city"><div class="bldg park">🌳 Центральний парк</div></div></div>`,
    baseCss: `${CITY_BASE}\n.city { display: grid; grid-template-columns: repeat(4, 1fr); grid-template-rows: repeat(4, 1fr); gap: 6px; }`,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.park')
      const st = el && win ? win.getComputedStyle(el) : null
      return [
        { label: 'Парк займає лінії 2–4 по рядках і колонках', passed: st?.gridRowStart === '2' && st?.gridRowEnd === '4' && st?.gridColumnStart === '2' && st?.gridColumnEnd === '4' },
      ]
    },
  },

  // 19. Накладання шарів у Grid (без position: absolute!)
  {
    id: 19,
    slug: 'grid-overlap',
    title: 'Накладання в одній клітинці',
    category: 'Grid Overlap',
    difficulty: 'Просунутий',
    story: 'У CSS Grid два елементи можуть жити в ОДНІЙ клітинці (grid-area: 1 / 1) і накладатися без position: absolute!',
    task: 'Помістіть .bg-layer та .fg-badge в одну й ту саму клітинку (1-й рядок, 1-ша колонка), а .fg-badge притисніть до правого нижнього кута.',
    initialCode: `.bg-layer {\n  \n}\n\n.fg-badge {\n  \n}`,
    solution: `.bg-layer {\n  grid-area: 1 / 1;\n}\n\n.fg-badge {\n  grid-area: 1 / 1;\n  align-self: end;\n  justify-self: end;\n}`,
    hints: ['Задайте grid-area: 1 / 1; обом, і align-self: end; justify-self: end; для .fg-badge.'],
    html: `<div class="city-board"><div class="city"><div class="bldg tower bg-layer">Фото кварталу</div><div class="bldg hq fg-badge" style="margin:12px;width:110px;height:42px;">★ TOP</div></div></div>`,
    baseCss: `${CITY_BASE}\n.city { display: grid; }`,
    check: ({ doc, win }) => {
      const a = doc?.querySelector('.bg-layer')
      const b = doc?.querySelector('.fg-badge')
      const sa = a && win ? win.getComputedStyle(a) : null
      const sb = b && win ? win.getComputedStyle(b) : null
      return [
        { label: 'Обидва шари накладені в першій клітинці', passed: sa?.gridRowStart === '1' && sb?.gridRowStart === '1' && sa?.gridColumnStart === '1' && sb?.gridColumnStart === '1' },
        { label: '.fg-badge притиснутий до правого нижнього кута', passed: sb?.alignSelf === 'end' && sb?.justifySelf === 'end' },
      ]
    },
  },

  // 20. Фінальний бос: Holy Grail Layout
  {
    id: 20,
    slug: 'grid-holy-grail',
    title: 'Фінальний бос: Holy Grail City',
    category: 'Holy Grail',
    difficulty: 'Просунутий',
    story: 'Класичний «Святий Грааль» веб-верстки: шапка на всю ширину, під нею 3 колонки (nav, main, ads), і футер на всю ширину внизу!',
    task: 'Налаштуйте .city на 3 колонки (110px, 1fr, 110px), 3 рядки (50px, 1fr, 44px) та карту зон: header на всю ширину зверху, nav / main / ads посередині й footer на всю ширину знизу.',
    selectorMode: { before: '.city {\n  display: grid;\n  gap: 8px;', after: '}', targetSelector: '.city' },
    initialCode: '  ',
    solution:
      '  grid-template-columns: 110px 1fr 110px;\n  grid-template-rows: 50px 1fr 44px;\n  grid-template-areas:\n    "header header header"\n    "nav main ads"\n    "footer footer footer";',
    hints: [
      '3 рядки в grid-template-areas: "header header header", "nav main ads", "footer footer footer".',
    ],
    html: `<div class="city-board"><div class="city"><div class="bldg station" style="grid-area:header;">Header</div><div class="bldg road" style="grid-area:nav;">Nav</div><div class="bldg park" style="grid-area:main;">Main</div><div class="bldg tower" style="grid-area:ads;">Ads</div><div class="bldg hq" style="grid-area:footer;">Footer</div></div></div>`,
    baseCss: `${CITY_BASE}\n.city { display: grid; gap: 8px; }`,
    check: ({ getProp }) => {
      const areas = (getProp('.city', 'grid-template-areas') || '').toLowerCase()
      return [
        { label: 'Рядок header на 3 колонки', passed: /header\s+header\s+header/.test(areas) },
        { label: 'Середній рядок nav main ads', passed: /nav\s+main\s+ads/.test(areas) },
        { label: 'Рядок footer на 3 колонки', passed: /footer\s+footer\s+footer/.test(areas) },
      ]
    },
  },
]
