import { type CheckCriterion, type QuestLevel } from './useCssQuestEngine'

const BOT_SVG = (color: string, label: string) => `
  <div class="bot-inner" style="--bot-c:${color}">
    <div class="bot-ant"></div>
    <div class="bot-head"><span></span><span></span></div>
    <div class="bot-id">${label}</div>
  </div>
`

const HANGAR_BASE = `
  *, *::before, *::after { box-sizing: border-box; }
  body {
    margin: 0;
    padding: 20px;
    min-height: 100vh;
    background: #071311;
    font-family: ui-monospace, SFMono-Regular, Menlo, monospace;
    display: flex;
    align-items: center;
    justify-content: center;
  }
  .arena {
    position: relative;
    width: 100%;
    max-width: 560px;
    height: 360px;
    background: #0d1f1c;
    border: 2px solid #1e423c;
    border-radius: 14px;
    overflow: hidden;
    box-shadow: inset 0 0 40px rgba(0, 0, 0, 0.45);
  }
  .pads, .hangar {
    position: absolute;
    inset: 0;
    padding: 16px;
    display: flex;
  }
  .pads { pointer-events: none; z-index: 1; }
  .hangar { z-index: 2; }
  .pad {
    width: 68px;
    height: 68px;
    border-radius: 12px;
    border: 2px dashed rgba(45, 212, 191, 0.65);
    background: rgba(20, 184, 166, 0.1);
    display: flex;
    align-items: center;
    justify-content: center;
    color: rgba(94, 234, 212, 0.55);
    font-size: 11px;
    font-weight: 700;
    flex-shrink: 0;
  }
  .pad.p-amber { border-color: rgba(251, 191, 36, 0.7); background: rgba(245, 158, 11, 0.1); color: rgba(252, 211, 77, 0.7); }
  .pad.p-pink { border-color: rgba(244, 114, 182, 0.7); background: rgba(236, 72, 153, 0.1); color: rgba(249, 168, 212, 0.7); }
  .bot {
    width: 68px;
    height: 68px;
    padding: 5px;
    flex-shrink: 0;
    transition: all 0.25s ease;
  }
  .bot-inner {
    width: 100%;
    height: 100%;
    border-radius: 10px;
    background: var(--bot-c, #14b8a6);
    color: #042f2e;
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
    position: relative;
    box-shadow: 0 6px 14px rgba(0, 0, 0, 0.35);
  }
  .bot-ant {
    width: 3px;
    height: 7px;
    background: rgba(255,255,255,0.8);
    border-radius: 2px;
    margin-bottom: 2px;
  }
  .bot-head {
    display: flex;
    gap: 8px;
    margin-bottom: 3px;
  }
  .bot-head span {
    width: 7px;
    height: 7px;
    border-radius: 50%;
    background: #042f2e;
  }
  .bot-id {
    font-size: 10px;
    font-weight: 900;
    letter-spacing: 0.04em;
  }
`

function checkBotsDocked(doc: Document | null, tolerance = 14): CheckCriterion {
  if (!doc) return { label: 'Усі роботи сіли на свої зарядні платформи', passed: false }
  const bots = Array.from(doc.querySelectorAll('.bot'))
  const pads = Array.from(doc.querySelectorAll('.pad'))
  if (bots.length === 0 || bots.length !== pads.length) {
    return { label: 'Усі роботи сіли на свої зарядні платформи', passed: false }
  }
  const allDocked = bots.every((bot, idx) => {
    const pad = pads[idx]
    const br = bot.getBoundingClientRect()
    const pr = pad.getBoundingClientRect()
    return (
      Math.abs(br.left - pr.left) <= tolerance &&
      Math.abs(br.top - pr.top) <= tolerance &&
      Math.abs(br.width - pr.width) <= tolerance
    )
  })
  return {
    label: `Усі роботи (${bots.length}/${bots.length}) точно на своїх платформах`,
    passed: allDocked,
  }
}

function makeArena(padCss: string, botsHtml: string, padsHtml: string) {
  return {
    html: `<div class="arena"><div class="pads">${padsHtml}</div><div class="hangar">${botsHtml}</div></div>`,
    baseCss: `${HANGAR_BASE}\n.pads { ${padCss} }`,
  }
}

const B1 = `<div class="bot b1">${BOT_SVG('#2dd4bf', 'B-1')}</div>`
const B2 = `<div class="bot b2">${BOT_SVG('#fbbf24', 'B-2')}</div>`
const B3 = `<div class="bot b3">${BOT_SVG('#f472b6', 'B-3')}</div>`
const P1 = `<div class="pad">B-1</div>`
const P2 = `<div class="pad p-amber">B-2</div>`
const P3 = `<div class="pad p-pink">B-3</div>`

export const FLEXBOX_LEVELS: QuestLevel[] = [
  // 1. justify-content: flex-end
  {
    id: 1,
    slug: 'flex-end',
    title: 'Док праворуч (justify-content)',
    category: 'justify-content',
    difficulty: 'Базовий',
    story: 'Зарядна станція знаходиться біля правого краю ангара. Переженіть робота B-1 праворуч по головній осі!',
    task: 'Притисніть робота в .hangar до правого краю по головній осі.',
    selectorMode: { before: '.hangar {\n  display: flex;', after: '}', targetSelector: '.hangar' },
    initialCode: '  ',
    solution: '  justify-content: flex-end;',
    hints: ['justify-content вирівнює елементи вздовж головної осі (горизонтально). Використайте flex-end.'],
    ...makeArena('justify-content: flex-end;', B1, P1),
    check: ({ doc }) => [checkBotsDocked(doc)],
  },

  // 2. justify-content: center
  {
    id: 2,
    slug: 'flex-center-x',
    title: 'Станція по центру',
    category: 'justify-content',
    difficulty: 'Базовий',
    story: 'Дві зарядні станції стоять посередині верхнього ряду. Відцентруйте роботів по горизонталі.',
    task: 'Відцентруйте роботів у .hangar по горизонталі.',
    selectorMode: { before: '.hangar {\n  display: flex;', after: '}', targetSelector: '.hangar' },
    initialCode: '  ',
    solution: '  justify-content: center;',
    hints: ['Напишіть: justify-content: center;'],
    ...makeArena('justify-content: center;', B1 + B2, P1 + P2),
    check: ({ doc }) => [checkBotsDocked(doc)],
  },

  // 3. justify-content: space-between
  {
    id: 3,
    slug: 'space-between',
    title: 'По краях ангара (space-between)',
    category: 'justify-content',
    difficulty: 'Базовий',
    story: 'Три станції розставлені рівномірно від лівого до правого краю без зовнішніх відступів.',
    task: 'Розведіть роботів у .hangar по краях контейнера з рівними проміжками між ними без зовнішніх відступів.',
    selectorMode: { before: '.hangar {\n  display: flex;', after: '}', targetSelector: '.hangar' },
    initialCode: '  ',
    solution: '  justify-content: space-between;',
    hints: ['space-between притискає крайніх до стінок, а простір ділить порівну між ними.'],
    ...makeArena('justify-content: space-between;', B1 + B2 + B3, P1 + P2 + P3),
    check: ({ doc }) => [checkBotsDocked(doc)],
  },

  // 4. justify-content: space-around
  {
    id: 4,
    slug: 'space-around',
    title: 'Зона безпеки (space-around)',
    category: 'justify-content',
    difficulty: 'Базовий',
    story: 'Кожен робот потребує однакового вільного простору з обох боків.',
    task: 'Розподіліть роботів у .hangar так, щоб кожен мав однакові проміжки з обох боків.',
    selectorMode: { before: '.hangar {\n  display: flex;', after: '}', targetSelector: '.hangar' },
    initialCode: '  ',
    solution: '  justify-content: space-around;',
    hints: ['Використайте justify-content: space-around;'],
    ...makeArena('justify-content: space-around;', B1 + B2 + B3, P1 + P2 + P3),
    check: ({ doc }) => [checkBotsDocked(doc)],
  },

  // 5. justify-content: space-evenly
  {
    id: 5,
    slug: 'space-evenly',
    title: 'Ідеальна симетрія (space-evenly)',
    category: 'justify-content',
    difficulty: 'Базовий',
    story: 'Тепер відступи між роботами І від стінок ангара абсолютно однакові.',
    task: 'Розставте роботів у .hangar так, щоб усі проміжки між ними та від країв контейнера були абсолютно однаковими.',
    selectorMode: { before: '.hangar {\n  display: flex;', after: '}', targetSelector: '.hangar' },
    initialCode: '  ',
    solution: '  justify-content: space-evenly;',
    hints: ['Використайте justify-content: space-evenly;'],
    ...makeArena('justify-content: space-evenly;', B1 + B2 + B3, P1 + P2 + P3),
    check: ({ doc }) => [checkBotsDocked(doc)],
  },

  // 6. align-items: flex-end
  {
    id: 6,
    slug: 'align-bottom',
    title: 'Нижня палуба (align-items)',
    category: 'align-items',
    difficulty: 'Базовий',
    story: 'Платформи опустились до нижнього краю. За поперечну вісь (вертикаль) відповідає align-items.',
    task: 'Опустіть роботів у .hangar до нижнього краю по поперечній осі.',
    selectorMode: { before: '.hangar {\n  display: flex;', after: '}', targetSelector: '.hangar' },
    initialCode: '  ',
    solution: '  align-items: flex-end;',
    hints: ['align-items: flex-end; притискає елементи до нижнього краю.'],
    ...makeArena('align-items: flex-end;', B1 + B2, P1 + P2),
    check: ({ doc }) => [checkBotsDocked(doc)],
  },

  // 7. Ідеальне центрування (justify-content + align-items)
  {
    id: 7,
    slug: 'perfect-center',
    title: 'Ядро ангара (центр по X та Y)',
    category: 'justify + align',
    difficulty: 'Базовий',
    story: 'Найпопулярніший патерн у вебі — посадити робота точно в центр контейнера по обох осях.',
    task: 'Розташуйте робота в .hangar точно по центру як по горизонталі, так і по вертикалі.',
    selectorMode: { before: '.hangar {\n  display: flex;', after: '}', targetSelector: '.hangar' },
    initialCode: '  ',
    solution: '  justify-content: center;\n  align-items: center;',
    hints: ['Поєднайте justify-content: center; та align-items: center;'],
    ...makeArena('justify-content: center; align-items: center;', B1, P1),
    check: ({ doc }) => [checkBotsDocked(doc)],
  },

  // 8. Комбінація: space-between + flex-end
  {
    id: 8,
    slug: 'bottom-corners',
    title: 'Нижні кути',
    category: 'justify + align',
    difficulty: 'Базовий',
    story: 'Два роботи мають зайняти лівий нижній і правий нижній кути ангара.',
    task: 'Розведіть роботів у .hangar по крайніх боках та притисніть їх до нижнього краю.',
    selectorMode: { before: '.hangar {\n  display: flex;', after: '}', targetSelector: '.hangar' },
    initialCode: '  ',
    solution: '  justify-content: space-between;\n  align-items: flex-end;',
    hints: ['justify-content: space-between; align-items: flex-end;'],
    ...makeArena('justify-content: space-between; align-items: flex-end;', B1 + B2, P1 + P2),
    check: ({ doc }) => [checkBotsDocked(doc)],
  },

  // 9. flex-direction: row-reverse
  {
    id: 9,
    slug: 'row-reverse',
    title: 'Дзеркальний стрій (row-reverse)',
    category: 'flex-direction',
    difficulty: 'Базовий',
    story: 'Станції розгорнуті у зворотному порядку справа наліво (B-1 праворуч, B-3 лівіше)!',
    task: 'Вишикуйте роботів у .hangar горизонтально у зворотному порядку — справа наліво.',
    selectorMode: { before: '.hangar {\n  display: flex;', after: '}', targetSelector: '.hangar' },
    initialCode: '  ',
    solution: '  flex-direction: row-reverse;',
    hints: ['Використайте flex-direction: row-reverse;'],
    ...makeArena('flex-direction: row-reverse;', B1 + B2 + B3, P1 + P2 + P3),
    check: ({ doc }) => [checkBotsDocked(doc)],
  },

  // 10. flex-direction: column
  {
    id: 10,
    slug: 'column-stack',
    title: 'Вертикальна шахта (column)',
    category: 'flex-direction',
    difficulty: 'Базовий',
    story: 'Платформи вишикувалися вертикально в одну колонку.',
    task: 'Вишикуйте роботів у .hangar вертикально в одну колонку зверху вниз.',
    selectorMode: { before: '.hangar {\n  display: flex;', after: '}', targetSelector: '.hangar' },
    initialCode: '  ',
    solution: '  flex-direction: column;',
    hints: ['Використайте flex-direction: column;'],
    ...makeArena('flex-direction: column;', B1 + B2 + B3, P1 + P2 + P3),
    check: ({ doc }) => [checkBotsDocked(doc)],
  },

  // 11. column + переплутані осі!
  {
    id: 11,
    slug: 'column-axes-swap',
    title: 'Пастка осей у column',
    category: 'column + align',
    difficulty: 'Середній',
    story:
      'Увага! Коли flex-direction: column, головна вісь стає ВЕРТИКАЛЬНОЮ (justify-content рухає вгору/вниз), а поперечна — ГОРИЗОНТАЛЬНОЮ (align-items рухає вліво/вправо)!',
    task: 'Вишикуйте роботів у .hangar вертикально в колонку, притисніть до правого краю та рівномірно розведіть від верху до низу.',
    selectorMode: { before: '.hangar {\n  display: flex;', after: '}', targetSelector: '.hangar' },
    initialCode: '  ',
    solution: '  flex-direction: column;\n  justify-content: space-between;\n  align-items: flex-end;',
    hints: [
      'flex-direction: column; justify-content: space-between; align-items: flex-end;',
    ],
    ...makeArena('flex-direction: column; justify-content: space-between; align-items: flex-end;', B1 + B2 + B3, P1 + P2 + P3),
    check: ({ doc }) => [checkBotsDocked(doc)],
  },

  // 12. flex-direction: column-reverse
  {
    id: 12,
    slug: 'column-reverse',
    title: 'Зворотний ліфт (column-reverse)',
    category: 'flex-direction',
    difficulty: 'Середній',
    story: 'Робот B-1 має стояти знизу, B-2 вище, B-3 ще вище — і всі по центру горизонтально.',
    task: 'Вишикуйте роботів у .hangar у вертикальну колонку знизу вгору та відцентруйте їх по горизонталі.',
    selectorMode: { before: '.hangar {\n  display: flex;', after: '}', targetSelector: '.hangar' },
    initialCode: '  ',
    solution: '  flex-direction: column-reverse;\n  align-items: center;',
    hints: ['flex-direction: column-reverse; align-items: center;'],
    ...makeArena('flex-direction: column-reverse; align-items: center;', B1 + B2 + B3, P1 + P2 + P3),
    check: ({ doc }) => [checkBotsDocked(doc)],
  },

  // 13. gap
  {
    id: 13,
    slug: 'flex-gap',
    title: 'Дистанція між роботами (gap)',
    category: 'gap',
    difficulty: 'Базовий',
    story: 'Роботи стоять по центру, але між ними має бути рівно 24px вільного простору.',
    task: 'Відцентруйте роботів у .hangar по обох осях і встановіть проміжок 24px між ними.',
    selectorMode: { before: '.hangar {\n  display: flex;', after: '}', targetSelector: '.hangar' },
    initialCode: '  justify-content: center;\n  align-items: center;\n  ',
    solution: '  justify-content: center;\n  align-items: center;\n  gap: 24px;',
    hints: ['Додайте gap: 24px;'],
    ...makeArena('justify-content: center; align-items: center; gap: 24px;', B1 + B2 + B3, P1 + P2 + P3),
    check: ({ doc }) => [checkBotsDocked(doc)],
  },

  // 14. flex-wrap: wrap
  {
    id: 14,
    slug: 'flex-wrap',
    title: 'Перенос на новий ряд (flex-wrap)',
    category: 'flex-wrap',
    difficulty: 'Середній',
    story: '8 роботів не вміщуються в один ряд і вилазять за край ангара! Дозвольте їм переноситись на наступний рядок.',
    task: 'Дозвольте роботам у .hangar переноситися на новий рядок, коли вони не вміщуються в один.',
    selectorMode: { before: '.hangar {\n  display: flex;\n  gap: 10px;', after: '}', targetSelector: '.hangar' },
    initialCode: '  ',
    solution: '  flex-wrap: wrap;',
    hints: ['За замовчуванням flex-wrap: nowrap. Задайте flex-wrap: wrap;'],
    ...makeArena(
      'gap: 10px; flex-wrap: wrap; align-content: flex-start;',
      B1 + B2 + B3 + B1 + B2 + B3 + B1 + B2,
      P1 + P2 + P3 + P1 + P2 + P3 + P1 + P2,
    ),
    baseCss: `${HANGAR_BASE}\n.pads { gap: 10px; flex-wrap: wrap; align-content: flex-start; }\n.hangar { align-content: flex-start; }`,
    check: ({ doc, win }) => {
      const h = doc?.querySelector('.hangar')
      const wrap = h && win ? win.getComputedStyle(h).flexWrap : ''
      return [
        { label: 'Елементи переносяться на наступний рядок', passed: wrap === 'wrap' },
        checkBotsDocked(doc),
      ]
    },
  },

  // 15. align-content
  {
    id: 15,
    slug: 'align-content',
    title: 'Управління рядами (align-content)',
    category: 'align-content',
    difficulty: 'Середній',
    story: 'Коли є кілька рядів (flex-wrap: wrap), простір між рядами контролює align-content, а не align-items!',
    task: 'Притисніть обидва ряди роботів у .hangar до нижнього краю контейнера.',
    selectorMode: { before: '.hangar {\n  display: flex;\n  flex-wrap: wrap;\n  gap: 10px;', after: '}', targetSelector: '.hangar' },
    initialCode: '  ',
    solution: '  align-content: flex-end;',
    hints: ['Напишіть: align-content: flex-end;'],
    ...makeArena(
      'flex-wrap: wrap; gap: 10px; align-content: flex-end;',
      B1 + B2 + B3 + B1 + B2 + B3 + B1 + B2,
      P1 + P2 + P3 + P1 + P2 + P3 + P1 + P2,
    ),
    check: ({ doc }) => [checkBotsDocked(doc)],
  },

  // 16. align-self (індивідуальна команда одному роботу)
  {
    id: 16,
    slug: 'align-self',
    title: 'Сольна місія (align-self)',
    category: 'align-self',
    difficulty: 'Середній',
    story: 'Роботи B-1 та B-3 стоять зверху, але жовтий робот B-2 має спуститись сам донизу!',
    task: 'Опустіть індивідуально робота .b2 до нижнього краю, не змінюючи позицію інших.',
    selectorMode: { before: '.b2 {', after: '}', targetSelector: '.b2' },
    initialCode: '  ',
    solution: '  align-self: flex-end;',
    hints: ['align-self перекриває align-items для одного конкретного flex-елемента.'],
    html: `<div class="arena"><div class="pads">${P1}<div class="pad p-amber" style="align-self:flex-end;">B-2</div>${P3}</div><div class="hangar">${B1}${B2}${B3}</div></div>`,
    baseCss: `${HANGAR_BASE}\n.pads, .hangar { justify-content: space-around; align-items: flex-start; }`,
    check: ({ doc }) => [checkBotsDocked(doc)],
  },

  // 17. order (зміна порядку без редагування HTML)
  {
    id: 17,
    slug: 'flex-order',
    title: 'Перешикування (order)',
    category: 'order',
    difficulty: 'Середній',
    story: 'Жовтий робот B-2 стоїть посередині, але його станція — перша зліва! За замовчуванням у всіх order: 0.',
    task: 'Змініть візуальний порядок робота .b2 на від’ємне значення, щоб він став першим зліва.',
    selectorMode: { before: '.b2 {', after: '}', targetSelector: '.b2' },
    initialCode: '  ',
    solution: '  order: -1;',
    hints: ['Оскільки у B-1 та B-3 order дорівнює 0, значення order: -1 поставить B-2 найпершим!'],
    html: `<div class="arena"><div class="pads">${P2}${P1}${P3}</div><div class="hangar">${B1}${B2}${B3}</div></div>`,
    baseCss: `${HANGAR_BASE}\n.pads, .hangar { gap: 16px; align-items: center; justify-content: center; }`,
    check: ({ doc, win }) => {
      const b2 = doc?.querySelector('.b2')
      const ord = b2 && win ? parseInt(win.getComputedStyle(b2).order, 10) : 0
      const p2 = doc?.querySelector('.p-amber')
      const docked = b2 && p2 ? Math.abs(b2.getBoundingClientRect().left - p2.getBoundingClientRect().left) < 12 : false
      return [
        { label: 'Візуальний порядок .b2 менший за базовий', passed: ord < 0 },
        { label: 'Жовтий робот B-2 сів на свою жовту платформу', passed: docked },
      ]
    },
  },

  // 18. flex-grow (розтягнути центрального робота)
  {
    id: 18,
    slug: 'flex-grow',
    title: 'Режим щита (flex-grow)',
    category: 'flex-grow',
    difficulty: 'Середній',
    story: 'Центральний робот B-2 має розтягнутись на весь вільний простір між B-1 та B-3, перекривши пролом!',
    task: 'Змусьте робота .b2 розтягнутися на весь вільний простір між сусідами.',
    selectorMode: { before: '.b2 {', after: '}', targetSelector: '.b2' },
    initialCode: '  ',
    solution: '  flex-grow: 1;',
    hints: ['flex-grow: 1 дозволяє елементу забрати весь вільний простір у рядку.'],
    html: `<div class="arena"><div class="pads">${P1}<div class="pad p-amber" style="flex-grow:1;">B-2 SHIELD</div>${P3}</div><div class="hangar">${B1}${B2}${B3}</div></div>`,
    baseCss: `${HANGAR_BASE}\n.pads, .hangar { gap: 12px; align-items: center; }`,
    check: ({ doc, win }) => {
      const b2 = doc?.querySelector('.b2')
      const fg = b2 && win ? parseFloat(win.getComputedStyle(b2).flexGrow) : 0
      return [
        { label: 'Робот .b2 розтягується на вільний простір', passed: fg >= 1 },
        checkBotsDocked(doc),
      ]
    },
  },

  // 19. margin-left: auto у Flexbox (притиснути останнього праворуч)
  {
    id: 19,
    slug: 'flex-auto-margin',
    title: 'Авто-марджин у навігації',
    category: 'margin-left: auto',
    difficulty: 'Просунутий',
    story: 'Класичний трюк для навбару: B-1 і B-2 стоять зліва, а B-3 має відштовхнутись аж до правого краю!',
    task: 'Відштовхніть робота .b3 до самого правого краю ангара за допомогою автоматичного лівого відступу.',
    selectorMode: { before: '.b3 {', after: '}', targetSelector: '.b3' },
    initialCode: '  ',
    solution: '  margin-left: auto;',
    hints: ['У flex-контейнері margin-left: auto забирає весь вільний простір зліва від елемента.'],
    html: `<div class="arena"><div class="pads">${P1}${P2}<div class="pad p-pink" style="margin-left:auto;">B-3</div></div><div class="hangar">${B1}${B2}${B3}</div></div>`,
    baseCss: `${HANGAR_BASE}\n.pads, .hangar { gap: 12px; align-items: center; }`,
    check: ({ doc }) => [checkBotsDocked(doc)],
  },

  // 20. Фінальний бос FlexBots
  {
    id: 20,
    slug: 'flexbots-boss',
    title: 'Фінальний бос: Повна синхронізація',
    category: 'Flexbox Boss',
    difficulty: 'Просунутий',
    story: 'Ангар в аварійному режимі: роботів треба вирівняти в ряд із проміжками space-between, відцентрувати вертикально, перекинути .b3 на перше місце (order: -1), а .b2 посадити вниз (align-self: flex-end)!',
    task: 'Налаштуйте .hangar, .b3 та .b2, щоб усі троє сіли точно на свої платформи.',
    initialCode: `.hangar {\n  display: flex;\n  \n}\n\n.b3 {\n  \n}\n\n.b2 {\n  \n}`,
    solution: `.hangar {\n  display: flex;\n  justify-content: space-between;\n  align-items: center;\n}\n\n.b3 {\n  order: -1;\n}\n\n.b2 {\n  align-self: flex-end;\n}`,
    hints: [
      '.hangar: justify-content: space-between; align-items: center;',
      '.b3: order: -1; та .b2: align-self: flex-end;',
    ],
    html: `<div class="arena"><div class="pads">${P3}${P1}<div class="pad p-amber" style="align-self:flex-end;">B-2</div></div><div class="hangar">${B1}${B2}${B3}</div></div>`,
    baseCss: `${HANGAR_BASE}\n.pads { justify-content: space-between; align-items: center; }`,
    check: ({ doc }) => {
      if (!doc) return [{ label: 'Усі 3 роботи на своїх платформах', passed: false }]
      const pairs = [
        ['.b1', '.pad:not(.p-amber):not(.p-pink)'],
        ['.b2', '.p-amber'],
        ['.b3', '.p-pink'],
      ]
      const ok = pairs.every(([bs, ps]) => {
        const b = doc.querySelector(bs)?.getBoundingClientRect()
        const p = doc.querySelector(ps)?.getBoundingClientRect()
        return Boolean(b && p && Math.abs(b.left - p.left) <= 14 && Math.abs(b.top - p.top) <= 14)
      })
      return [{ label: 'Усі 3 роботи точно на своїх кольорових платформах', passed: ok }]
    },
  },
]
