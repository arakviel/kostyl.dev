import { PAPER_BASE, type QuestLevel } from './useCssQuestEngine'

const DETECTIVE_BASE = `
  ${PAPER_BASE}
  body { background: #f5efe6; }
  .case-box {
    width: 100%;
    max-width: 520px;
    background: #ffffff;
    border: 2px solid #d6c7b2;
    border-radius: 10px;
    padding: 22px;
    box-shadow: 0 10px 26px rgba(127, 29, 29, 0.08);
  }
  .case-tag {
    display: inline-block;
    font-family: ui-monospace, monospace;
    font-size: 10px;
    font-weight: 800;
    letter-spacing: 0.08em;
    text-transform: uppercase;
    color: #991b1b;
    background: #fee2e2;
    padding: 2px 7px;
    border-radius: 4px;
    margin-bottom: 12px;
  }
`

export const POSITIONING_LEVELS: QuestLevel[] = [
  // 1. position: relative (зсув без виходу з потоку)
  {
    id: 1,
    slug: 'pos-relative',
    title: 'Справа #01: Зсув на місці (relative)',
    category: 'position: relative',
    difficulty: 'Базовий',
    story: 'Доказ .clue потрібно трохи підняти вгору (-10px) і зсунути праворуч (14px), НЕ змінюючи позицію сусідніх елементів.',
    task: 'Зсуньте .clue на 10px угору (-10px) і на 14px праворуч відносно його звичайного місця, не вилучаючи з потоку.',
    selectorMode: { before: '.clue {', after: '}', targetSelector: '.clue' },
    initialCode: '  ',
    solution: '  position: relative;\n  top: -10px;\n  left: 14px;',
    hints: ['top і left не працюють на position: static! Спочатку додайте position: relative;'],
    html: `<div class="case-box"><span class="case-tag">Case #01</span><div style="display:flex;gap:10px;"><div class="box">A</div><div class="box clue">Доказ B</div><div class="box">C</div></div></div>`,
    baseCss: `${DETECTIVE_BASE}\n.box { padding: 14px 18px; border-radius: 8px; background: #f1f5f9; border: 1px solid #cbd5e1; font-weight: 700; }\n.clue { background: #fef3c7; border-color: #f59e0b; }`,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.clue')
      const st = el && win ? win.getComputedStyle(el) : null
      return [
        { label: 'Елемент позиціонується відносно свого місця', passed: st?.position === 'relative' },
        { label: 'Зсунуто на 10px угору і 14px праворуч', passed: st?.top === '-10px' && st?.left === '14px' },
      ]
    },
  },

  // 2. Класична пастка: absolute без relative-батька!
  {
    id: 2,
    slug: 'absolute-parent-bug',
    title: 'Справа #02: Бейдж утік із картки!',
    category: 'relative + absolute',
    difficulty: 'Базовий',
    story: 'Червоний бейдж «LIVE» має position: absolute; top: 10px; right: 10px;, але він полетів у кут усього вікна замість картки .card! Чому?',
    task: 'Зробіть .card контекстом позиціонування, щоб абсолютний бейдж прив’язався до неї, а не до вікна.',
    selectorMode: { before: '.card {', after: '}', targetSelector: '.card' },
    initialCode: '  ',
    solution: '  position: relative;',
    hints: ['absolute шукає найближчого предка з position !== static. Додайте position: relative; на .card!'],
    html: `<div class="case-box"><span class="case-tag">Case #02 · BUG</span><div class="card"><strong>Прямий ефір</strong><p style="margin:6px 0 0;color:#64748b;">Бейдж має сидіти в куті цієї картки</p><span class="live-badge">LIVE</span></div></div>`,
    baseCss: `${DETECTIVE_BASE}\n.card { padding: 20px; background: #f8fafc; border: 2px solid #cbd5e1; border-radius: 10px; }\n.live-badge { position: absolute; top: 10px; right: 10px; background: #dc2626; color: #fff; font-size: 11px; font-weight: 800; padding: 3px 8px; border-radius: 99px; }`,
    check: ({ doc, win }) => {
      const card = doc?.querySelector('.card')
      const st = card && win ? win.getComputedStyle(card) : null
      return [{ label: 'Картка .card стала контекстом позиціонування', passed: st?.position === 'relative' }]
    },
  },

  // 3. Посадити бейдж-лічильник у кут іконки
  {
    id: 3,
    slug: 'notification-counter',
    title: 'Справа #03: Лічильник сповіщень',
    category: 'position: absolute',
    difficulty: 'Базовий',
    story: 'Посадіть червоне коло з цифрою «5» у правий верхній кут кнопки так, щоб воно трохи виступало назовні.',
    task: 'Абсолютно спозиціонуйте .dot у правому верхньому куті кнопки так, щоб коло виступало назовні (наприклад, на -8px зверху й праворуч).',
    selectorMode: { before: '.dot {', after: '}', targetSelector: '.dot' },
    initialCode: '  ',
    solution: '  position: absolute;\n  top: -8px;\n  right: -8px;',
    hints: ['Напишіть: position: absolute; top: -8px; right: -8px;'],
    html: `<div class="case-box" style="text-align:center;"><span class="case-tag">Case #03</span><div><button class="bell-btn" type="button">🔔 Повідомлення<span class="dot">5</span></button></div></div>`,
    baseCss: `${DETECTIVE_BASE}\n.bell-btn { position: relative; padding: 12px 22px; border-radius: 10px; border: 1px solid #cbd5e1; background: #fff; font-weight: 700; }\n.dot { width: 22px; height: 22px; border-radius: 50%; background: #dc2626; color: #fff; font-size: 11px; display: inline-flex; align-items: center; justify-content: center; }`,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.dot')
      const st = el && win ? win.getComputedStyle(el) : null
      return [
        { label: 'Лічильник спозиціонований відносно кнопки', passed: st?.position === 'absolute' },
        { label: 'Коло виступає за правий верхній кут', passed: parseFloat(st?.top || '0') < 0 && parseFloat(st?.right || '0') < 0 },
      ]
    },
  },

  // 4. Покриття оверлеєм через inset: 0
  {
    id: 4,
    slug: 'inset-overlay',
    title: 'Справа #04: Повне перекриття (inset: 0)',
    category: 'inset',
    difficulty: 'Базовий',
    story: 'Замість чотирьох рядків top: 0; right: 0; bottom: 0; left: 0; сучасний CSS дає одне слово — inset: 0;',
    task: 'Розтягніть .veil абсолютно поверх усієї картки, використавши скорочену властивість inset із нульовим відступом.',
    selectorMode: { before: '.veil {', after: '}', targetSelector: '.veil' },
    initialCode: '  ',
    solution: '  position: absolute;\n  inset: 0;',
    hints: ['Напишіть: position: absolute; inset: 0;'],
    html: `<div class="case-box"><span class="case-tag">Case #04</span><div class="photo"><div class="veil">🔒 ЗАСЕКРЕЧЕНО</div></div></div>`,
    baseCss: `${DETECTIVE_BASE}\n.photo { position: relative; height: 150px; border-radius: 10px; overflow: hidden; background: linear-gradient(135deg, #f59e0b, #dc2626); }\n.veil { background: rgba(15, 23, 42, 0.72); color: #fff; font-weight: 800; display: flex; align-items: center; justify-content: center; }`,
    check: ({ getProp, doc, win }) => {
      const el = doc?.querySelector('.veil')
      const st = el && win ? win.getComputedStyle(el) : null
      const hasInset = Boolean(getProp('.veil', 'inset'))
      return [
        { label: 'Оверлей накладено поверх фото', passed: st?.position === 'absolute' },
        { label: 'Шар повністю покриває всі 4 сторони', passed: hasInset && st?.top === '0px' && st?.bottom === '0px' && st?.left === '0px' && st?.right === '0px' },
      ]
    },
  },

  // 5. Класичне центрування absolute + transform
  {
    id: 5,
    slug: 'absolute-center',
    title: 'Справа #05: Приціл у центр',
    category: 'top: 50% + transform',
    difficulty: 'Середній',
    story: 'Якщо задати лише top: 50%; left: 50%;, у центр потрапить лівий верхній кут елемента, а не його середина!',
    task: 'Завершіть центрування .target точно по середині .board, змістивши елемент на половину його власної ширини й висоти.',
    selectorMode: { before: '.target {', after: '}', targetSelector: '.target' },
    initialCode: '  position: absolute;\n  top: 50%;\n  left: 50%;\n  ',
    solution: '  position: absolute;\n  top: 50%;\n  left: 50%;\n  transform: translate(-50%, -50%);',
    hints: ['Додайте transform: translate(-50%, -50%);'],
    html: `<div class="case-box"><span class="case-tag">Case #05</span><div class="board"><div class="target">🎯 ЦІЛЬ</div></div></div>`,
    baseCss: `${DETECTIVE_BASE}\n.board { position: relative; height: 170px; background: #fef2f2; border: 2px dashed #fca5a5; border-radius: 10px; }\n.target { padding: 10px 18px; background: #dc2626; color: #fff; border-radius: 8px; font-weight: 800; }`,
    check: ({ doc }) => {
      const b = doc?.querySelector('.board')?.getBoundingClientRect()
      const t = doc?.querySelector('.target')?.getBoundingClientRect()
      const cxOk = Boolean(b && t && Math.abs((b.left + b.width / 2) - (t.left + t.width / 2)) < 3)
      const cyOk = Boolean(b && t && Math.abs((b.top + b.height / 2) - (t.top + t.height / 2)) < 3)
      return [{ label: '.target ідеально в центрі по X та Y', passed: cxOk && cyOk }]
    },
  },

  // 6. Баг z-index на position: static!
  {
    id: 6,
    slug: 'zindex-static-bug',
    title: 'Справа #06: Чому z-index: 9999 мовчить?',
    category: 'z-index Bug',
    difficulty: 'Середній',
    story: 'Класичний детектив: на червоній картці .card-red вже стоїть z-index: 9999, але синя картка все одно її перекриває! Чому?!',
    task: 'Виправте позиціонування .card-red, щоб її z-index почав діяти й підняв картку над синьою.',
    selectorMode: { before: '.card-red {', after: '}', targetSelector: '.card-red' },
    initialCode: '  z-index: 9999;\n  ',
    solution: '  z-index: 9999;\n  position: relative;',
    hints: ['z-index НЕ працює на елементах із position: static! Додайте position: relative;'],
    html: `<div class="case-box"><span class="case-tag">Case #06 · BUG</span><div style="position:relative;height:140px;"><div class="card-red">Червона (z-index: 9999)</div><div class="card-blue">Синя (z-index: 1)</div></div></div>`,
    baseCss: `${DETECTIVE_BASE}\n.card-red { width: 210px; padding: 18px; border-radius: 10px; background: #dc2626; color: #fff; font-weight: 800; }\n.card-blue { position: absolute; top: 24px; left: 50px; z-index: 1; width: 210px; padding: 18px; border-radius: 10px; background: #2563eb; color: #fff; font-weight: 800; }`,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.card-red')
      const st = el && win ? win.getComputedStyle(el) : null
      return [
        { label: 'Картка .card-red бере участь у позиціонуванні', passed: st?.position !== 'static' },
        { label: 'Червона картка перекриває синю за шарами', passed: parseInt(st?.zIndex || '0', 10) > 1 },
      ]
    },
  },

  // 7. Порядок шарів (z-index 1, 2, 3)
  {
    id: 7,
    slug: 'zindex-layers',
    title: 'Справа #07: Три шари доказів',
    category: 'z-index',
    difficulty: 'Базовий',
    story: 'Три перекриті картки переплутались. Виведіть .layer-top на самий верх, а .layer-mid посередину.',
    task: 'Налаштуйте порядок накладання шарів так, щоб .layer-top був найвище, .layer-mid — посередині, а .layer-bot (зі значенням 1) — знизу.',
    initialCode: `.layer-mid {\n  \n}\n\n.layer-top {\n  \n}`,
    solution: `.layer-mid {\n  z-index: 2;\n}\n\n.layer-top {\n  z-index: 3;\n}`,
    hints: ['Задайте z-index: 2; для .layer-mid та z-index: 3; для .layer-top.'],
    html: `<div class="case-box"><span class="case-tag">Case #07</span><div style="position:relative;height:150px;"><div class="l layer-top">TOP</div><div class="l layer-mid">MID</div><div class="l layer-bot">BOT (z:1)</div></div></div>`,
    baseCss: `${DETECTIVE_BASE}\n.l { position: absolute; width: 150px; padding: 16px; border-radius: 10px; color: #fff; font-weight: 800; }\n.layer-top { top: 0; left: 0; background: #dc2626; }\n.layer-mid { top: 28px; left: 45px; background: #d97706; }\n.layer-bot { top: 56px; left: 90px; background: #1e293b; z-index: 1; }`,
    check: ({ doc, win }) => {
      const m = parseInt(win?.getComputedStyle(doc!.querySelector('.layer-mid')!).zIndex || '0', 10)
      const t = parseInt(win?.getComputedStyle(doc!.querySelector('.layer-top')!).zIndex || '0', 10)
      return [
        { label: 'Середній шар перекриває нижній шар', passed: m > 1 },
        { label: '.layer-top вище за .layer-mid', passed: t > m },
      ]
    },
  },

  // 8. position: fixed (плаваюча кнопка FAB)
  {
    id: 8,
    slug: 'fixed-fab',
    title: 'Справа #08: Плаваюча кнопка (fixed)',
    category: 'position: fixed',
    difficulty: 'Базовий',
    story: 'Кнопка чату підтримки має завжди залишатися у правому нижньому куті вікна, навіть коли користувач скролить сторінку.',
    task: 'Зафіксуйте кнопку .fab відносно вікна браузера з відступом 20px від нижнього і правого країв.',
    selectorMode: { before: '.fab {', after: '}', targetSelector: '.fab' },
    initialCode: '  ',
    solution: '  position: fixed;\n  bottom: 20px;\n  right: 20px;',
    hints: ['Напишіть: position: fixed; bottom: 20px; right: 20px;'],
    html: `<div class="case-box"><span class="case-tag">Case #08</span><p style="margin:0;">Скрольте сторінку — кнопка .fab має бути прибита до правого нижнього кута вікна.</p><button class="fab" type="button">💬 Чат</button></div>`,
    baseCss: `${DETECTIVE_BASE}\n.fab { padding: 12px 18px; border-radius: 99px; border: none; background: #dc2626; color: #fff; font-weight: 800; box-shadow: 0 8px 20px rgba(220,38,38,0.35); }`,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.fab')
      const st = el && win ? win.getComputedStyle(el) : null
      return [
        { label: 'Кнопка зафіксована відносно вікна браузера', passed: st?.position === 'fixed' },
        { label: 'Відступи по 20px знизу та праворуч', passed: st?.bottom === '20px' && st?.right === '20px' },
      ]
    },
  },

  // 9. position: sticky + top: 0
  {
    id: 9,
    slug: 'sticky-header',
    title: 'Справа #09: Липкий заголовок (sticky)',
    category: 'position: sticky',
    difficulty: 'Базовий',
    story: 'Прокрутіть список всередині картки: заголовок секції має «прилипати» до верхнього краю під час скролу!',
    task: 'Зробіть так, щоб .sticky-head прилипав до самого верхнього краю (0px) під час прокручування списку.',
    selectorMode: { before: '.sticky-head {', after: '}', targetSelector: '.sticky-head' },
    initialCode: '  ',
    solution: '  position: sticky;\n  top: 0;',
    hints: ['sticky не працює без порога (наприклад, top: 0;)!'],
    html: `<div class="case-box"><span class="case-tag">Case #09</span><div class="scroll-list"><div class="sticky-head">📌 Розділ A (скрольте вниз)</div><p>Запис 1</p><p>Запис 2</p><p>Запис 3</p><p>Запис 4</p><p>Запис 5</p><p>Запис 6</p></div></div>`,
    baseCss: `${DETECTIVE_BASE}\n.scroll-list { height: 150px; overflow-y: auto; border: 1px solid #cbd5e1; border-radius: 8px; }\n.sticky-head { padding: 10px 14px; background: #1e293b; color: #fff; font-weight: 700; }\n.scroll-list p { margin: 0; padding: 10px 14px; border-bottom: 1px solid #f1f5f9; }`,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.sticky-head')
      const st = el && win ? win.getComputedStyle(el) : null
      return [
        { label: 'Заголовок прилипає під час прокручування', passed: st?.position === 'sticky' },
        { label: 'Поріг прилипання біля верхнього краю (0px)', passed: st?.top === '0px' },
      ]
    },
  },

  // 10. Баг #2: sticky зламано через overflow: hidden на батькові!
  {
    id: 10,
    slug: 'sticky-overflow-bug',
    title: 'Справа #10: Хто вбив sticky?!',
    category: 'Sticky + Overflow Bug',
    difficulty: 'Просунутий',
    story: 'Найпідступніший баг CSS: у .sticky-bar вже стоїть position: sticky; top: 0;, але він НЕ прилипає! Винуватець — overflow: hidden на батьківському .inner-wrap.',
    task: 'Змініть поведінку переповнення в .inner-wrap так, щоб контейнер не блокував липке позиціонування .sticky-bar.',
    selectorMode: { before: '.inner-wrap {', after: '}', targetSelector: '.inner-wrap' },
    initialCode: '  overflow: hidden;',
    solution: '  overflow: clip;',
    hints: [
      'Будь-який overflow: hidden / auto / scroll на предку блокує sticky відносно зовнішнього скролу.',
      'Сучасне рішення — overflow: clip; (обрізає, але НЕ створює scroll-контейнер і не ламає sticky) або overflow: visible;',
    ],
    html: `<div class="case-box"><span class="case-tag">Case #10 · BUG</span><div class="outer-scroll"><div class="inner-wrap"><div class="sticky-bar">📌 Я маю липнути при скролі!</div><div style="height:260px;padding:14px;">Довгий вміст справи... Прокрутіть!</div></div></div></div>`,
    baseCss: `${DETECTIVE_BASE}\n.outer-scroll { height: 150px; overflow-y: auto; border: 1px solid #cbd5e1; border-radius: 8px; }\n.sticky-bar { position: sticky; top: 0; padding: 10px 14px; background: #dc2626; color: #fff; font-weight: 700; }`,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.inner-wrap')
      const ov = el && win ? win.getComputedStyle(el).overflow : ''
      return [{ label: 'Контейнер .inner-wrap не блокує липке позиціонування', passed: ov === 'clip' || ov === 'visible' }]
    },
  },

  // 11. Баг #3: Stacking Context (пастка z-index батька!)
  {
    id: 11,
    slug: 'stacking-context-bug',
    title: 'Справа #11: Пастка Stacking Context',
    category: 'Stacking Context',
    difficulty: 'Просунутий',
    story: 'У випадаючого меню .dropdown стоїть z-index: 9999, але воно все одно під .banner (z-index: 10)! Бо батько .header-box створив власний Stacking Context із z-index: 1!',
    task: 'Підніміть рівень накладання батьківського .header-box вище 10, щоб випадаюче меню перекрило банер.',
    selectorMode: { before: '.header-box {', after: '}', targetSelector: '.header-box' },
    initialCode: '  position: relative;\n  z-index: 1;',
    solution: '  position: relative;\n  z-index: 20;',
    hints: ['Жоден z-index дитини не може вистрибнути вище за z-index свого Stacking Context. Підніміть z-index у .header-box вище 10!'],
    html: `<div class="case-box"><span class="case-tag">Case #11 · BUG</span><div class="header-box">Шапка<div class="dropdown">Меню (z: 9999)</div></div><div class="banner">Банер (z: 10)</div></div>`,
    baseCss: `${DETECTIVE_BASE}\n.header-box { padding: 12px 16px; background: #1e293b; color: #fff; border-radius: 8px; font-weight: 700; }\n.dropdown { position: absolute; top: 38px; left: 16px; z-index: 9999; padding: 12px 18px; background: #10b981; color: #052e16; border-radius: 8px; font-weight: 800; box-shadow: 0 8px 20px rgba(0,0,0,0.2); }\n.banner { position: relative; z-index: 10; margin-top: 10px; padding: 26px 16px; background: #dc2626; color: #fff; border-radius: 8px; font-weight: 800; }`,
    check: ({ doc, win }) => {
      const h = doc?.querySelector('.header-box')
      const z = h && win ? parseInt(win.getComputedStyle(h).zIndex, 10) : 0
      return [{ label: 'Рівень накладання .header-box вищий за банер', passed: z > 10 }]
    },
  },

  // 12. isolation: isolate
  {
    id: 12,
    slug: 'isolation-isolate',
    title: 'Справа #12: Ізоляція контексту',
    category: 'isolation: isolate',
    difficulty: 'Просунутий',
    story: 'Декоративний фон .bg-shape має z-index: -1 і провалюється аж за білу картку! Щоб затримати z-index: -1 всередині .card-iso, ізолюйте її.',
    task: 'Ізолюйте контекст накладання для .card-iso, щоб декоративний фон із від’ємним z-index не провалювався за картку.',
    selectorMode: { before: '.card-iso {', after: '}', targetSelector: '.card-iso' },
    initialCode: '  ',
    solution: '  isolation: isolate;',
    hints: ['isolation: isolate; створює новий Stacking Context без жодного z-index!'],
    html: `<div class="case-box"><span class="case-tag">Case #12</span><div class="card-iso"><div class="bg-shape"></div><strong>Текст поверх декору</strong></div></div>`,
    baseCss: `${DETECTIVE_BASE}\n.card-iso { position: relative; padding: 28px; border-radius: 10px; border: 2px solid #cbd5e1; overflow: hidden; }\n.bg-shape { position: absolute; inset: 0; z-index: -1; background: linear-gradient(135deg, #fef08a, #fca5a5); }`,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.card-iso')
      return [{ label: 'Контекст накладання картки .card-iso ізольовано', passed: (el && win ? win.getComputedStyle(el).isolation : '') === 'isolate' }]
    },
  },

  // 13. Нижній підпис поверх фото (bottom + left + right)
  {
    id: 13,
    slug: 'bottom-caption',
    title: 'Справа #13: Підпис унизу фото',
    category: 'bottom / left / right',
    difficulty: 'Базовий',
    story: 'Прикріпіть темну плашку підпису точно вздовж нижнього краю фотографії.',
    task: 'Абсолютно прикріпіть .caption уздовж нижнього краю рамки на всю її ширину (0px знизу, зліва та справа).',
    selectorMode: { before: '.caption {', after: '}', targetSelector: '.caption' },
    initialCode: '  ',
    solution: '  position: absolute;\n  bottom: 0;\n  left: 0;\n  right: 0;',
    hints: ['position: absolute; bottom: 0; left: 0; right: 0;'],
    html: `<div class="case-box"><span class="case-tag">Case #13</span><div class="frame"><div class="caption">Фото місця події · 22:15</div></div></div>`,
    baseCss: `${DETECTIVE_BASE}\n.frame { position: relative; height: 150px; border-radius: 10px; overflow: hidden; background: linear-gradient(135deg, #334155, #64748b); }\n.caption { padding: 10px 14px; background: rgba(0,0,0,0.65); color: #fff; font-size: 0.85rem; font-weight: 600; }`,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.caption')
      const st = el && win ? win.getComputedStyle(el) : null
      return [
        { label: 'Підпис накладено поверх фотографії', passed: st?.position === 'absolute' },
        { label: 'Плашка притиснута донизу на всю ширину', passed: st?.bottom === '0px' && st?.left === '0px' && st?.right === '0px' },
      ]
    },
  },

  // 14. Підказка-тултіп над кнопкою (bottom: 100%)
  {
    id: 14,
    slug: 'tooltip-above',
    title: 'Справа #14: Тултіп над кнопкою',
    category: 'bottom: 100%',
    difficulty: 'Середній',
    story: 'Щоб тултіп завжди з’являвся прямо НАД кнопкою незалежно від її висоти, використайте bottom: 100% (плюс margin-bottom).',
    task: 'Абсолютно розташуйте підказку .tip точно над кнопкою та відцентруйте її по горизонталі.',
    selectorMode: { before: '.tip {', after: '}', targetSelector: '.tip' },
    initialCode: '  ',
    solution: '  position: absolute;\n  bottom: 100%;\n  left: 50%;\n  transform: translateX(-50%);',
    hints: ['bottom: 100% ставить нижній край тултіпа точно на верхній край кнопки!'],
    html: `<div class="case-box" style="padding-top:52px;text-align:center;"><span class="case-tag">Case #14</span><div><span class="wrap"><button class="btn" type="button">Наведи</button><span class="tip">Підказка зверху</span></span></div></div>`,
    baseCss: `${DETECTIVE_BASE}\n.wrap { position: relative; display: inline-block; }\n.btn { padding: 10px 20px; border-radius: 8px; border: 1px solid #cbd5e1; background: #fff; font-weight: 700; }\n.tip { white-space: nowrap; margin-bottom: 8px; padding: 5px 10px; border-radius: 6px; background: #0f172a; color: #fff; font-size: 12px; }`,
    check: ({ doc }) => {
      const btn = doc?.querySelector('.btn')?.getBoundingClientRect()
      const tip = doc?.querySelector('.tip')?.getBoundingClientRect()
      return [{ label: 'Тултіп знаходиться прямо НАД кнопкою', passed: Boolean(btn && tip && tip.bottom <= btn.top + 2) }]
    },
  },

  // 15. Липкий футер таблиці (sticky bottom: 0)
  {
    id: 15,
    slug: 'sticky-bottom',
    title: 'Справа #15: Липкий підсумок унизу',
    category: 'sticky bottom',
    difficulty: 'Середній',
    story: 'sticky працює не тільки зверху! Рядок «Разом: 4 200 ₴» може прилипати до нижнього краю списку.',
    task: 'Зробіть так, щоб рядок .sticky-foot прилипав до нижнього краю (0px) під час прокручування списку.',
    selectorMode: { before: '.sticky-foot {', after: '}', targetSelector: '.sticky-foot' },
    initialCode: '  ',
    solution: '  position: sticky;\n  bottom: 0;',
    hints: ['Напишіть: position: sticky; bottom: 0;'],
    html: `<div class="case-box"><span class="case-tag">Case #15</span><div class="list"><p>Товар 1 — 800 ₴</p><p>Товар 2 — 1 200 ₴</p><p>Товар 3 — 900 ₴</p><p>Товар 4 — 1 300 ₴</p><div class="sticky-foot">Разом: 4 200 ₴</div></div></div>`,
    baseCss: `${DETECTIVE_BASE}\n.list { height: 130px; overflow-y: auto; border: 1px solid #cbd5e1; border-radius: 8px; }\n.list p { margin: 0; padding: 10px 14px; border-bottom: 1px solid #f1f5f9; }\n.sticky-foot { padding: 10px 14px; background: #dc2626; color: #fff; font-weight: 800; }`,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.sticky-foot')
      const st = el && win ? win.getComputedStyle(el) : null
      return [
        { label: 'Рядок підсумку прилипає при прокрутці', passed: st?.position === 'sticky' },
        { label: 'Поріг прилипання біля нижнього краю (0px)', passed: st?.bottom === '0px' },
      ]
    },
  },

  // 16. Відступ всередині через inset: 16px
  {
    id: 16,
    slug: 'inset-frame',
    title: 'Справа #16: Внутрішня рамка (inset)',
    category: 'inset: 16px',
    difficulty: 'Базовий',
    story: 'inset приймає будь-які значення: inset: 16px відсуне абсолютний шар рівно на 16px від усіх чотирьох країв!',
    task: 'Абсолютно розмістіть .inner-frame усередині постера з відступом 16px від усіх чотирьох країв.',
    selectorMode: { before: '.inner-frame {', after: '}', targetSelector: '.inner-frame' },
    initialCode: '  ',
    solution: '  position: absolute;\n  inset: 16px;',
    hints: ['Напишіть: position: absolute; inset: 16px;'],
    html: `<div class="case-box"><span class="case-tag">Case #16</span><div class="poster"><div class="inner-frame">Рамка 16px</div></div></div>`,
    baseCss: `${DETECTIVE_BASE}\n.poster { position: relative; height: 160px; background: #1e293b; border-radius: 10px; }\n.inner-frame { border: 2px dashed #f87171; border-radius: 6px; color: #fecaca; font-weight: 700; display: flex; align-items: center; justify-content: center; }`,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.inner-frame')
      const st = el && win ? win.getComputedStyle(el) : null
      return [
        { label: 'Внутрішня рамка накладена поверх постера', passed: st?.position === 'absolute' },
        { label: 'Усі 4 сторони по 16px', passed: st?.top === '16px' && st?.bottom === '16px' && st?.left === '16px' && st?.right === '16px' },
      ]
    },
  },

  // 17. Липка ліва колонка у горизонтальному скролі (sticky left: 0)
  {
    id: 17,
    slug: 'sticky-left-col',
    title: 'Справа #17: Липка колонка (left: 0)',
    category: 'sticky left',
    difficulty: 'Середній',
    story: 'У широкій таблиці перша колонка з назвами може прилипати до лівого краю при горизонтальному скролі.',
    task: 'Зробіть так, щоб колонка .first-col прилипала до лівого краю (0px) під час горизонтального прокручування.',
    selectorMode: { before: '.first-col {', after: '}', targetSelector: '.first-col' },
    initialCode: '  ',
    solution: '  position: sticky;\n  left: 0;',
    hints: ['Напишіть: position: sticky; left: 0;'],
    html: `<div class="case-box"><span class="case-tag">Case #17</span><div class="h-scroll"><div class="row"><div class="cell first-col">Ім’я</div><div class="cell">Січ</div><div class="cell">Лют</div><div class="cell">Бер</div><div class="cell">Кві</div><div class="cell">Тра</div></div></div></div>`,
    baseCss: `${DETECTIVE_BASE}\n.h-scroll { overflow-x: auto; border: 1px solid #cbd5e1; border-radius: 8px; }\n.row { display: flex; width: 640px; }\n.cell { flex: 0 0 110px; padding: 12px; border-right: 1px solid #e2e8f0; background: #fff; }\n.first-col { background: #fee2e2; font-weight: 800; color: #991b1b; }`,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.first-col')
      const st = el && win ? win.getComputedStyle(el) : null
      return [
        { label: 'Перша колонка прилипає при прокрутці', passed: st?.position === 'sticky' },
        { label: 'Поріг прилипання біля лівого краю (0px)', passed: st?.left === '0px' },
      ]
    },
  },

  // 18. Фінальний бос: Модальне вікно з оверлеєм та кнопкою закриття
  {
    id: 18,
    slug: 'modal-boss',
    title: 'Справа #18 (Бос): Ідеальна модалка',
    category: 'Positioning Boss',
    difficulty: 'Просунутий',
    story: 'Закрийте останню справу: розтягніть темний фон .backdrop на всю сцену (absolute + inset: 0), зробіть .dialog базою (relative), а кнопку .close-btn посадіть у правий верхній кут (top: 10px; right: 10px).',
    task: 'Налаштуйте .backdrop, .dialog та .close-btn.',
    initialCode: `.backdrop {\n  \n}\n\n.dialog {\n  \n}\n\n.close-btn {\n  \n}`,
    solution: `.backdrop {\n  position: absolute;\n  inset: 0;\n}\n\n.dialog {\n  position: relative;\n}\n\n.close-btn {\n  position: absolute;\n  top: 10px;\n  right: 10px;\n}`,
    hints: [
      '.backdrop: position: absolute; inset: 0;',
      '.dialog: position: relative;',
      '.close-btn: position: absolute; top: 10px; right: 10px;',
    ],
    html: `<div class="case-box" style="position:relative;height:210px;overflow:hidden;"><div class="backdrop"><div class="dialog"><strong>Справу закрито!</strong><p style="margin:6px 0 0;font-size:0.85rem;color:#64748b;">Модальне вікно зібрано правильно</p><button class="close-btn" type="button">✕</button></div></div></div>`,
    baseCss: `${DETECTIVE_BASE}\n.backdrop { background: rgba(15,23,42,0.7); display: flex; align-items: center; justify-content: center; }\n.dialog { width: 270px; padding: 22px; background: #fff; border-radius: 12px; }\n.close-btn { border: none; background: #fee2e2; color: #991b1b; width: 26px; height: 26px; border-radius: 6px; font-weight: 800; }`,
    check: ({ doc, win }) => {
      const b = doc?.querySelector('.backdrop')
      const d = doc?.querySelector('.dialog')
      const c = doc?.querySelector('.close-btn')
      const sb = b && win ? win.getComputedStyle(b) : null
      const sd = d && win ? win.getComputedStyle(d) : null
      const sc = c && win ? win.getComputedStyle(c) : null
      return [
        { label: 'Фон .backdrop повністю перекриває сцену', passed: sb?.position === 'absolute' && sb?.top === '0px' && sb?.bottom === '0px' },
        { label: 'Вікно .dialog слугує базою для кнопки', passed: sd?.position === 'relative' },
        { label: 'Кнопка закриття у правому верхньому куті (10px)', passed: sc?.position === 'absolute' && sc?.top === '10px' && sc?.right === '10px' },
      ]
    },
  },
]
