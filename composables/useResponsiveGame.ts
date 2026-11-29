import { PAPER_BASE, type QuestLevel } from './useCssQuestEngine'

const RESP_BASE = `
  ${PAPER_BASE}
  body { background: #e6f4f8; padding: 18px; }
  .card { padding: 16px; border-radius: 10px; background: #ecfeff; border: 2px solid #06b6d4; font-weight: 700; text-align: center; color: #164e63; }
`

export const RESPONSIVE_LEVELS: QuestLevel[] = [
  // 1. Адаптивне зображення (max-width: 100%)
  {
    id: 1,
    slug: 'responsive-img',
    title: 'Картинка без горизонтального скролу',
    category: 'max-width: 100%',
    difficulty: 'Базовий',
    story: 'Перемкніть пресет на 📱 375px вгорі прев’ю! Картинка шириною 600px вилізла за екран телефона. Зробіть її гумовою!',
    task: 'Обмежте максимальну ширину .pic до 100% контейнера та зробіть висоту автоматичною для збереження пропорцій.',
    selectorMode: { before: '.pic {', after: '}', targetSelector: '.pic' },
    initialCode: '  ',
    solution: '  max-width: 100%;\n  height: auto;',
    hints: ['Класичне правило для всіх <img>: max-width: 100%; height: auto;'],
    control: 'device-presets',
    html: `<div class="sheet"><div class="pic">600px Media Block</div></div>`,
    baseCss: `${RESP_BASE}\n.pic { width: 600px; height: 140px; background: linear-gradient(135deg, #0891b2, #22d3ee); color: #fff; border-radius: 10px; display: flex; align-items: center; justify-content: center; font-weight: 800; }`,
    check: ({ getProp }) => [
      { label: 'Ширина обмежена межами контейнера (100%)', passed: (getProp('.pic', 'max-width') || '').trim() === '100%' },
      { label: 'Висота підлаштовується автоматично', passed: (getProp('.pic', 'height') || '').trim() === 'auto' },
    ],
  },

  // 2. object-fit: cover
  {
    id: 2,
    slug: 'object-fit-cover',
    title: 'Фото без розтягування (object-fit)',
    category: 'object-fit',
    difficulty: 'Базовий',
    story: 'Коли у <img> задані і width, і height, зображення спотворюється. Властивість object-fit: cover зберігає пропорції!',
    task: 'Налаштуйте вписування .avatar-img так, щоб зображення заповнювало блок без спотворення пропорцій із фокусом по центру.',
    selectorMode: { before: '.avatar-img {', after: '}', targetSelector: '.avatar-img' },
    initialCode: '  ',
    solution: '  object-fit: cover;\n  object-position: center;',
    hints: ['Напишіть: object-fit: cover; object-position: center;'],
    control: 'device-presets',
    html: `<div class="sheet" style="text-align:center;"><img class="avatar-img" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' width='300' height='120'%3E%3Crect width='300' height='120' fill='%230891b2'/%3E%3Ccircle cx='150' cy='60' r='45' fill='%23fde047'/%3E%3C/svg%3E" alt="demo" /></div>`,
    baseCss: `${RESP_BASE}\n.avatar-img { width: 120px; height: 120px; border-radius: 50%; border: 3px solid #0891b2; }`,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.avatar-img')
      const st = el && win ? win.getComputedStyle(el) : null
      return [{ label: 'Зображення заповнює блок без спотворень', passed: st?.objectFit === 'cover' }]
    },
  },

  // 3. Перший Mobile-first @media (min-width: 600px)
  {
    id: 3,
    slug: 'mobile-first-grid',
    title: 'Mobile-first: 1 → 2 колонки',
    category: '@media (min-width)',
    difficulty: 'Базовий',
    story: 'У Mobile-first спочатку пишемо стилі для телефона (1 колонка), а в @media (min-width: 600px) розширюємо до 2 колонок! Поклікайте 📱 375 і 📟 640 вгорі.',
    task: 'Додайте медіа-запит для екранів від 600px (через min-width), щоб .grid перебудовувався у 2 однакові колонки.',
    initialCode: `.grid {\n  display: grid;\n  grid-template-columns: 1fr;\n  gap: 12px;\n}\n\n/* Додайте @media для ≥ 600px */\n`,
    solution: `.grid {\n  display: grid;\n  grid-template-columns: 1fr;\n  gap: 12px;\n}\n\n@media (min-width: 600px) {\n  .grid {\n    grid-template-columns: repeat(2, 1fr);\n  }\n}`,
    hints: ['@media (min-width: 600px) { .grid { grid-template-columns: repeat(2, 1fr); } }'],
    control: 'device-presets',
    html: `<div class="sheet"><div class="grid"><div class="card">Картка 1</div><div class="card">Картка 2</div></div></div>`,
    baseCss: RESP_BASE,
    check: ({ rawCss }) => {
      const n = rawCss.replace(/\s+/g, ' ').toLowerCase()
      return [
        { label: 'Адаптивне правило спрацьовує від 600px', passed: /@media\s*\(\s*min-width\s*:\s*600px\s*\)/.test(n) },
        { label: 'У медіа-запиті задано 2 колонки', passed: n.includes('repeat(2, 1fr)') || n.includes('1fr 1fr') },
      ]
    },
  },

  // 4. Сучасний синтаксис діапазонів (width >= 600px)
  {
    id: 4,
    slug: 'media-range-syntax',
    title: 'Сучасний @media (width >= 600px)',
    category: 'Media Queries Level 4',
    difficulty: 'Середній',
    story: 'Сучасні браузери підтримують математичний запис @media (width >= 600px) замість громіздкого min-width!',
    task: 'Використайте сучасний синтаксис діапазону (width >= 600px) у медіа-запиті, щоб змінити фон .banner на #0891b2.',
    initialCode: `.banner {\n  background: #64748b;\n}\n\n`,
    solution: `.banner {\n  background: #64748b;\n}\n\n@media (width >= 600px) {\n  .banner {\n    background: #0891b2;\n  }\n}`,
    hints: ['@media (width >= 600px) { .banner { background: #0891b2; } }'],
    control: 'device-presets',
    html: `<div class="sheet"><div class="banner">Змінюю колір на ≥ 600px</div></div>`,
    baseCss: `${RESP_BASE}\n.banner { padding: 24px; border-radius: 10px; color: #fff; font-weight: 800; text-align: center; }`,
    check: ({ rawCss }) => [
      { label: 'Умова екрана записана через оператор порівняння', passed: /@media\s*\(\s*width\s*>=\s*600px\s*\)/i.test(rawCss) },
    ],
  },

  // 5. 3-етапна сітка (1 → 2 → 3 колонки)
  {
    id: 5,
    slug: 'three-breakpoints',
    title: '3 брейкпойнти (1 → 2 → 3)',
    category: 'Breakpoints',
    difficulty: 'Середній',
    story: 'На телефоні 1 колонка, на планшеті (≥ 560px) — 2, на десктопі (≥ 800px) — 3! Потестуйте всі три пресети 📱 📟 💻.',
    task: 'Додайте два @media-запити: від 560px (2 колонки) та від 800px (3 колонки).',
    initialCode: `.grid {\n  display: grid;\n  grid-template-columns: 1fr;\n  gap: 10px;\n}\n\n`,
    solution: `.grid {\n  display: grid;\n  grid-template-columns: 1fr;\n  gap: 10px;\n}\n@media (min-width: 560px) {\n  .grid { grid-template-columns: repeat(2, 1fr); }\n}\n@media (min-width: 800px) {\n  .grid { grid-template-columns: repeat(3, 1fr); }\n}`,
    hints: ['Додайте @media (min-width: 560px) для 2 колонок і @media (min-width: 800px) для 3 колонок.'],
    control: 'device-presets',
    html: `<div class="sheet"><div class="grid"><div class="card">1</div><div class="card">2</div><div class="card">3</div></div></div>`,
    baseCss: RESP_BASE,
    check: ({ rawCss }) => {
      const n = rawCss.toLowerCase()
      return [
        { label: 'Є брейкпойнт ~560px на 2 колонки', passed: n.includes('560px') && (n.includes('repeat(2') || n.includes('1fr 1fr')) },
        { label: 'Є брейкпойнт ~800px на 3 колонки', passed: n.includes('800px') && (n.includes('repeat(3') || n.includes('1fr 1fr 1fr')) },
      ]
    },
  },

  // 6. Приховати сайдбар на мобільному
  {
    id: 6,
    slug: 'hide-mobile-sidebar',
    title: 'Сайдбар тільки на десктопі',
    category: 'Mobile-first visibility',
    difficulty: 'Базовий',
    story: 'У Mobile-first бічну панель ховають за замовчуванням (display: none) і показують лише на широких екранах (≥ 600px).',
    task: 'Приховайте .sidebar за замовчуванням на малих екранах і показуйте його як блочний елемент на ширині від 600px.',
    initialCode: `.sidebar {\n  \n}\n\n`,
    solution: `.sidebar {\n  display: none;\n}\n\n@media (min-width: 600px) {\n  .sidebar {\n    display: block;\n  }\n}`,
    hints: ['.sidebar { display: none; } і в @media (min-width: 600px) { .sidebar { display: block; } }'],
    control: 'device-presets',
    html: `<div class="sheet" style="display:flex;gap:12px;"><aside class="card sidebar" style="width:140px;">Sidebar</aside><main class="card" style="flex:1;">Main Content</main></div>`,
    baseCss: RESP_BASE,
    check: ({ rawCss }) => {
      const n = rawCss.replace(/\s+/g, ' ').toLowerCase()
      return [
        { label: 'Сайдбар прихований за замовчуванням', passed: n.includes('display: none') || n.includes('display:none') },
        { label: 'Сайдбар стає видимим на широких екранах', passed: n.includes('@media') && (n.includes('display: block') || n.includes('display:block')) },
      ]
    },
  },

  // 7. Flex column → row на планшеті
  {
    id: 7,
    slug: 'responsive-flex-dir',
    title: 'Навігація: колонка → рядок',
    category: 'flex-direction + @media',
    difficulty: 'Базовий',
    story: 'На телефоні пункти меню йдуть стовпчиком, а від 600px — вишиковуються в горизонтальний рядок.',
    task: 'Зробіть так, щоб .nav залишалася вертикальною колонкою на телефонах, а на екранах від 600px вишиковувалася в горизонтальний рядок.',
    initialCode: `.nav {\n  display: flex;\n  gap: 8px;\n  flex-direction: column;\n}\n\n`,
    solution: `.nav {\n  display: flex;\n  gap: 8px;\n  flex-direction: column;\n}\n\n@media (min-width: 600px) {\n  .nav {\n    flex-direction: row;\n  }\n}`,
    hints: ['@media (min-width: 600px) { .nav { flex-direction: row; } }'],
    control: 'device-presets',
    html: `<div class="sheet"><nav class="nav"><div class="card" style="flex:1;">Головна</div><div class="card" style="flex:1;">Курси</div><div class="card" style="flex:1;">Контакти</div></nav></div>`,
    baseCss: RESP_BASE,
    check: ({ rawCss }) => {
      const n = rawCss.toLowerCase()
      return [
        { label: 'Меню стає горизонтальним на широких екранах', passed: n.includes('@media') && /flex-direction\s*:\s*row/.test(n) },
      ]
    },
  },

  // 8. @media (hover: hover) — захист від «залипання» на тачскрінах
  {
    id: 8,
    slug: 'media-hover',
    title: 'Hover тільки для миші (hover: hover)',
    category: '@media (hover: hover)',
    difficulty: 'Середній',
    story: 'На смартфонах :hover «залипає» після тапу. Хороша практика — обгортати hover-ефекти в @media (hover: hover).',
    task: 'У медіа-запиті для пристроїв із підтримкою наведення курсора змініть фон .btn при :hover на #0e7490.',
    initialCode: `@media (hover: hover) {\n  \n}`,
    solution: `@media (hover: hover) {\n  .btn:hover {\n    background: #0e7490;\n  }\n}`,
    hints: ['Всередині @media (hover: hover) напишіть .btn:hover { background: #0e7490; }'],
    control: 'device-presets',
    html: `<div class="sheet" style="text-align:center;"><button class="btn" type="button">Touch-safe Button</button></div>`,
    baseCss: `${RESP_BASE}\n.btn { padding: 12px 24px; border: none; border-radius: 8px; background: #06b6d4; color: #fff; font-weight: 700; cursor: pointer; }`,
    check: ({ rawCss }) => {
      const n = rawCss.toLowerCase()
      return [
        { label: 'Умова спрацьовує лише для пристроїв із курсором', passed: /@media\s*\(\s*hover\s*:\s*hover\s*\)/.test(n) },
        { label: 'Додано ефект наведення для кнопки', passed: n.includes('.btn:hover') },
      ]
    },
  },

  // 9. @media (orientation: landscape)
  {
    id: 9,
    slug: 'media-orientation',
    title: 'Альбомна орієнтація (landscape)',
    category: 'orientation',
    difficulty: 'Базовий',
    story: 'Коли екран ширший за висоту (landscape), відеоплеєр може займати горизонтальний формат.',
    task: 'У медіа-запиті для альбомної орієнтації екрана задайте для .status-box фон #0891b2 та білий колір тексту.',
    initialCode: `@media (orientation: landscape) {\n  \n}`,
    solution: `@media (orientation: landscape) {\n  .status-box {\n    background: #0891b2;\n    color: #fff;\n  }\n}`,
    hints: ['Додайте всередину .status-box { background: #0891b2; color: #fff; }'],
    control: 'device-presets',
    html: `<div class="sheet"><div class="card status-box">Перевірте орієнтацію</div></div>`,
    baseCss: RESP_BASE,
    check: ({ rawCss }) => {
      const n = rawCss.toLowerCase()
      return [
        { label: 'Стиль для .status-box спрацьовує в альбомній орієнтації', passed: /@media\s*\(\s*orientation\s*:\s*landscape\s*\)/.test(n) && n.includes('.status-box') },
      ]
    },
  },

  // 10. @media print
  {
    id: 10,
    slug: 'media-print',
    title: 'Версія для друку (@media print)',
    category: '@media print',
    difficulty: 'Базовий',
    story: 'При друці сторінки на принтері або в PDF рекламні банери й навігацію потрібно ховати.',
    task: 'У медіа-запиті для друку повністю приховайте елемент .no-print.',
    initialCode: `@media print {\n  \n}`,
    solution: `@media print {\n  .no-print {\n    display: none;\n  }\n}`,
    hints: ['@media print { .no-print { display: none; } }'],
    control: 'device-presets',
    html: `<div class="sheet"><div class="card no-print" style="margin-bottom:10px;background:#fee2e2;border-color:#ef4444;color:#991b1b;">Реклама (.no-print)</div><div class="card">Корисний зміст для друку</div></div>`,
    baseCss: RESP_BASE,
    check: ({ rawCss }) => {
      const n = rawCss.toLowerCase()
      return [{ label: 'Елемент .no-print приховується під час друку', passed: /@media\s+print/.test(n) && n.includes('.no-print') && n.includes('none') }]
    },
  },

  // 11. Container Query: container-type + @container
  {
    id: 11,
    slug: 'container-query-basic',
    title: 'Перший @container query!',
    category: '@container',
    difficulty: 'Середній',
    story: 'Media Queries дивляться на екран, а Container Queries — на розмір БАТЬКІВСЬКОЇ картки! Потягніть повзунок ширини картки вгорі прев’ю!',
    task: 'Зробіть .sim-resizable-container контейнером для запитів за шириною (inline-size) та додайте @container-запит від 420px, який вишикує .product у горизонтальний рядок.',
    initialCode: `.sim-resizable-container {\n  /* Зробіть контейнером */\n  \n}\n\n.product {\n  display: flex;\n  flex-direction: column;\n  gap: 12px;\n}\n\n`,
    solution: `.sim-resizable-container {\n  container-type: inline-size;\n}\n\n.product {\n  display: flex;\n  flex-direction: column;\n  gap: 12px;\n}\n\n@container (min-width: 420px) {\n  .product {\n    flex-direction: row;\n  }\n}`,
    hints: ['container-type: inline-size; на батькові + @container (min-width: 420px) { .product { flex-direction: row; } }'],
    control: 'container-width',
    html: `<div class="sim-resizable-container sheet"><div class="product"><div class="card" style="min-width:110px;">Фото</div><div class="card" style="flex:1;">Опис товару</div></div></div>`,
    baseCss: RESP_BASE,
    check: ({ rawCss, getProp }) => {
      const n = rawCss.toLowerCase()
      return [
        { label: 'Обгортка відстежує власну ширину як контейнер', passed: (getProp('.sim-resizable-container', 'container-type') || '').toLowerCase() === 'inline-size' },
        { label: 'Картка стає горизонтальною при ширшому контейнері', passed: /@container\s*\(/.test(n) && n.includes('row') },
      ]
    },
  },

  // 12. Іменований контейнер (container-name)
  {
    id: 12,
    slug: 'named-container',
    title: 'Іменований контейнер',
    category: 'container-name',
    difficulty: 'Просунутий',
    story: 'Коли контейнери вкладені один в одного, їм дають імена через container-name (або shorthand container: card / inline-size).',
    task: 'Назвіть .sim-resizable-container як контейнер widget із типом inline-size і додайте іменований @container-запит від 400px, що змінює колір .title на #0891b2.',
    initialCode: `.sim-resizable-container {\n  \n}\n\n`,
    solution: `.sim-resizable-container {\n  container-name: widget;\n  container-type: inline-size;\n}\n\n@container widget (min-width: 400px) {\n  .title {\n    color: #0891b2;\n  }\n}`,
    hints: ['Напишіть container-name: widget; container-type: inline-size; та @container widget (min-width: 400px) { ... }'],
    control: 'container-width',
    html: `<div class="sim-resizable-container sheet"><h3 class="title" style="margin:0;">Іменований віджет</h3></div>`,
    baseCss: RESP_BASE,
    check: ({ rawCss }) => {
      const n = rawCss.toLowerCase()
      return [
        { label: 'Задано ім’я контейнера widget', passed: n.includes('widget') && (n.includes('container-name') || n.includes('container:')) },
        { label: 'Запит прив’язано до іменованого контейнера widget', passed: /@container\s+widget\s*\(/.test(n) },
      ]
    },
  },

  // 13. Комбінований діапазон (480px <= width <= 768px)
  {
    id: 13,
    slug: 'media-between',
    title: 'Тільки планшет (між 480px і 768px)',
    category: '@media range',
    difficulty: 'Середній',
    story: 'Потрібно застосувати стиль лише для діапазону планшетів (від 480px до 768px).',
    task: 'Напишіть медіа-запит для діапазону ширини від 480px до 768px включно, щоб підсвітити картку .tablet-only.',
    initialCode: ``,
    solution: `@media (min-width: 480px) and (max-width: 768px) {\n  .tablet-only {\n    background: #0891b2;\n    color: #fff;\n  }\n}`,
    hints: ['@media (min-width: 480px) and (max-width: 768px) { .tablet-only { background: #0891b2; color: #fff; } }'],
    control: 'device-presets',
    html: `<div class="sheet"><div class="card tablet-only">Підсвічуюсь тільки на 📟 640px!</div></div>`,
    baseCss: RESP_BASE,
    check: ({ rawCss }) => {
      const n = rawCss.toLowerCase()
      const ok = (n.includes('min-width') && n.includes('max-width')) || /480px\s*<=\s*width\s*<=\s*768px/.test(n)
      return [{ label: 'Задано двосторонній діапазон 480px – 768px', passed: n.includes('@media') && ok }]
    },
  },

  // 14. Адаптивна галерея без @media (flex-wrap + flex-basis)
  {
    id: 14,
    slug: 'intrinsic-flex-wrap',
    title: 'Адаптивність без @media (flex)',
    category: 'flex: 1 1 180px',
    difficulty: 'Середній',
    story: 'Flexbox сам переносить картки без медіа-запитів, якщо задати flex-wrap: wrap і flex: 1 1 180px!',
    task: 'Дозвольте перенесення рядків у .wrap-list, а для .item налаштуйте гнучке розтягування з базовою шириною 180px.',
    initialCode: `.wrap-list {\n  display: flex;\n  gap: 10px;\n  \n}\n\n.item {\n  \n}`,
    solution: `.wrap-list {\n  display: flex;\n  gap: 10px;\n  flex-wrap: wrap;\n}\n\n.item {\n  flex: 1 1 180px;\n}`,
    hints: ['.wrap-list: flex-wrap: wrap; .item: flex: 1 1 180px;'],
    control: 'device-presets',
    html: `<div class="sheet"><div class="wrap-list"><div class="card item">A</div><div class="card item">B</div><div class="card item">C</div></div></div>`,
    baseCss: RESP_BASE,
    check: ({ doc, win }) => {
      const l = doc?.querySelector('.wrap-list')
      const it = doc?.querySelector('.item')
      return [
        { label: 'Список переносить картки на новий рядок', passed: (l && win ? win.getComputedStyle(l).flexWrap : '') === 'wrap' },
        { label: 'Картки гнучко розтягуються від базової ширини', passed: parseFloat(win?.getComputedStyle(it!).flexGrow || '0') >= 1 && parseFloat(win?.getComputedStyle(it!).flexBasis || '0') >= 150 },
      ]
    },
  },

  // 15. Адаптивний gap через clamp()
  {
    id: 15,
    slug: 'fluid-gap',
    title: 'Плавний gap через clamp()',
    category: 'Fluid gap',
    difficulty: 'Середній',
    story: 'На телефоні великі відступи з’їдають екран. Зробимо gap плавним через clamp(8px, 3vw, 28px)!',
    task: 'Зробіть проміжок між елементами в .row плавним через функцію clamp() з мінімумом 8px, бажаним 3vw та максимумом 28px.',
    selectorMode: { before: '.row {\n  display: flex;', after: '}', targetSelector: '.row' },
    initialCode: '  gap: 32px;',
    solution: '  gap: clamp(8px, 3vw, 28px);',
    hints: ['Напишіть: gap: clamp(8px, 3vw, 28px);'],
    control: 'device-presets',
    html: `<div class="sheet"><div class="row"><div class="card" style="flex:1;">1</div><div class="card" style="flex:1;">2</div><div class="card" style="flex:1;">3</div></div></div>`,
    baseCss: `${RESP_BASE}\n.row { display: flex; }`,
    check: ({ getProp }) => [
      { label: 'Проміжок плавно змінюється залежно від ширини', passed: /clamp\(.*vw.*\)/i.test(getProp('.row', 'gap') || '') },
    ],
  },

  // 16. @media (pointer: coarse) — збільшення кнопок для пальців
  {
    id: 16,
    slug: 'pointer-coarse',
    title: 'Кнопки для пальців (pointer: coarse)',
    category: 'pointer: coarse',
    difficulty: 'Просунутий',
    story: 'Медіа-функція (pointer: coarse) визначає сенсорні екрани (палець менш точний за курсор миші) і дозволяє збільшити кнопки.',
    task: 'У медіа-запиті для сенсорних екранів (pointer: coarse) встановіть мінімальну висоту 48px для кнопки .tap-btn.',
    initialCode: `@media (pointer: coarse) {\n  \n}`,
    solution: `@media (pointer: coarse) {\n  .tap-btn {\n    min-height: 48px;\n  }\n}`,
    hints: ['@media (pointer: coarse) { .tap-btn { min-height: 48px; } }'],
    control: 'device-presets',
    html: `<div class="sheet" style="text-align:center;"><button class="card tap-btn" type="button">Сенсорна кнопка</button></div>`,
    baseCss: RESP_BASE,
    check: ({ rawCss }) => {
      const n = rawCss.toLowerCase()
      return [{ label: 'Кнопка збільшується по висоті на сенсорних екранах', passed: /@media\s*\(\s*pointer\s*:\s*coarse\s*\)/.test(n) && n.includes('min-height') }]
    },
  },

  // 17. @media (prefers-color-scheme: dark)
  {
    id: 17,
    slug: 'media-dark-scheme',
    title: 'Системна темна тема',
    category: 'prefers-color-scheme',
    difficulty: 'Середній',
    story: 'Запит @media (prefers-color-scheme: dark) автоматично підхоплює темну тему Windows, macOS, iOS чи Android.',
    task: 'У медіа-запиті для системної темної теми задайте для .card темний фон #0f172a та світлий текст #f8fafc.',
    initialCode: `@media (prefers-color-scheme: dark) {\n  \n}`,
    solution: `@media (prefers-color-scheme: dark) {\n  .card {\n    background: #0f172a;\n    color: #f8fafc;\n  }\n}`,
    hints: ['@media (prefers-color-scheme: dark) { .card { background: #0f172a; color: #f8fafc; } }'],
    control: 'device-presets',
    html: `<div class="sheet"><div class="card">Підтримує системну тему ОС</div></div>`,
    baseCss: RESP_BASE,
    check: ({ rawCss }) => {
      const n = rawCss.toLowerCase()
      return [{ label: 'Картка адаптується до системної темної теми', passed: /@media\s*\(\s*prefers-color-scheme\s*:\s*dark\s*\)/.test(n) && n.includes('.card') }]
    },
  },

  // 18. Фінальний бос: Mobile-first + Container Query
  {
    id: 18,
    slug: 'responsive-boss',
    title: 'Фінальний бос: Дворівнева адаптивність',
    category: 'Responsive Boss',
    difficulty: 'Просунутий',
    story: 'Поєднайте адаптивну сітку (repeat(auto-fit, minmax(220px, 1fr))) із плавним заголовком через clamp()!',
    task: 'Налаштуйте в .catalog адаптивну сітку через repeat(), auto-fit і minmax() від 200px до 1fr, а для заголовка .hero-h задайте плавний розмір шрифту через clamp() від 1.25rem до 2.25rem.',
    initialCode: `.catalog {\n  display: grid;\n  gap: 12px;\n  \n}\n\n.hero-h {\n  \n}`,
    solution: `.catalog {\n  display: grid;\n  gap: 12px;\n  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));\n}\n\n.hero-h {\n  font-size: clamp(1.25rem, 4vw, 2.25rem);\n}`,
    hints: ['.catalog: grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); .hero-h: font-size: clamp(1.25rem, 4vw, 2.25rem);'],
    control: 'device-presets',
    html: `<div class="sheet"><h2 class="hero-h" style="margin:0 0 12px;">Адаптивний каталог</h2><div class="catalog"><div class="card">Товар 1</div><div class="card">Товар 2</div><div class="card">Товар 3</div></div></div>`,
    baseCss: RESP_BASE,
    check: ({ getProp }) => {
      const cols = (getProp('.catalog', 'grid-template-columns') || '').toLowerCase()
      const fs = (getProp('.hero-h', 'font-size') || '').toLowerCase()
      return [
        { label: 'Каталог автоматично адаптує кількість колонок', passed: cols.includes('auto-fit') && cols.includes('minmax(') },
        { label: 'Заголовок плавно масштабує розмір шрифту', passed: fs.includes('clamp(') },
      ]
    },
  },
]
