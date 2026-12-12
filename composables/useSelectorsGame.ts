import { PAPER_BASE, type CheckCriterion, type QuestLevel } from './useCssQuestEngine'

function checkSelectorExact(
  doc: Document | null,
  rawSelector: string,
  targetSelector: string,
  extraCheck?: { label: string; test: (sel: string) => boolean },
): CheckCriterion[] {
  const sel = rawSelector.trim()
  if (!doc || !sel) {
    const base: CheckCriterion[] = [
      { label: 'Валідний CSS-селектор', passed: false },
      { label: 'Вибрано точно всі цільові елементи (без зайвих)', passed: false },
    ]
    if (extraCheck) base.push({ label: extraCheck.label, passed: false })
    return base
  }

  let matched: Element[] = []
  let valid = true
  try {
    matched = Array.from(doc.querySelectorAll(sel))
  } catch {
    valid = false
  }

  const targets = Array.from(doc.querySelectorAll(targetSelector))
  const exact =
    valid &&
    matched.length === targets.length &&
    targets.every((t) => matched.includes(t))

  const res: CheckCriterion[] = [
    { label: 'Валідний CSS-селектор', passed: valid },
    {
      label: `Вибрано точно всі цільові елементи (${targets.length} шт., без зайвих)`,
      passed: exact,
    },
  ]
  if (extraCheck) {
    res.push({ label: extraCheck.label, passed: valid && extraCheck.test(sel) })
  }
  return res
}

const SELECTOR_STAGE_CSS = `
  ${PAPER_BASE}
  .demo-list { display: flex; flex-direction: column; gap: 8px; }
  .chip-row { display: flex; flex-wrap: wrap; gap: 8px; }
  .pill, .item, li, a, button, input, p, span.tag {
    transition: outline 0.15s, background-color 0.15s;
  }
  .pill {
    padding: 8px 14px;
    border-radius: 8px;
    border: 1px solid #d6d3d1;
    background: #fafaf9;
    font-size: 0.9rem;
    color: #292524;
  }
`

export const SELECTORS_LEVELS: QuestLevel[] = [
  // 1. Класи та теги
  {
    id: 1,
    slug: 'class-selector',
    title: 'Клас проти тегу',
    category: '.class',
    difficulty: 'Базовий',
    story:
      'На панелі навігації є кілька посилань, але нам потрібно підсвітити лише активний пункт із класом .active.',
    task: 'Напишіть CSS-селектор, який вибере тільки елемент із класом active.',
    selectorOnlyMode: {
      placeholder: 'Введіть CSS-селектор...',
      targetMatchSelector: '.active',
    },
    htmlPreviewCode: `<nav class="nav">\n  <a class="link">Головна</a>\n  <a class="link active">Курси</a>\n  <a class="link">Про проєкт</a>\n</nav>`,
    initialCode: '',
    solution: '.active',
    hints: [
      'Селектор класу починається з крапки.',
      'Напишіть .active (або a.active).',
    ],
    html: `
      <div class="sheet">
        <span class="label">Навігація (пульсує ціль)</span>
        <nav class="chip-row nav">
          <a class="pill link">Головна</a>
          <a class="pill link active">Курси</a>
          <a class="pill link">Про проєкт</a>
        </nav>
      </div>
    `,
    baseCss: SELECTOR_STAGE_CSS,
    check: ({ doc, rawCss }) => checkSelectorExact(doc, rawCss, '.active'),
  },

  // 2. Групування селекторів (,)
  {
    id: 2,
    slug: 'grouping',
    title: 'Групування селекторів',
    category: 'A, B',
    difficulty: 'Базовий',
    story:
      'Замість дублювання однакових стилів для двох різних елементів CSS дозволяє перелічити селектори через кому.',
    task: 'Виберіть одночасно всі теги h2 та елементи з класом .lead одним селектором через кому.',
    selectorOnlyMode: {
      placeholder: 'Введіть CSS-селектор...',
      targetMatchSelector: 'h2, .lead',
    },
    htmlPreviewCode: `<article>\n  <h2>Заголовок секції</h2>\n  <p class="lead">Вступний абзац</p>\n  <p>Звичайний текст статті</p>\n</article>`,
    initialCode: '',
    solution: 'h2, .lead',
    hints: [
      'Кома об’єднує кілька селекторів в одне правило.',
      'Напишіть: h2, .lead',
    ],
    html: `
      <div class="sheet">
        <span class="label">Стаття</span>
        <article class="demo-list">
          <h2 class="pill" style="margin:0;font-size:1.15rem;">Заголовок секції</h2>
          <p class="pill lead" style="margin:0;">Вступний абзац (.lead)</p>
          <p class="pill" style="margin:0;color:#78716c;">Звичайний текст статті</p>
        </article>
      </div>
    `,
    baseCss: SELECTOR_STAGE_CSS,
    check: ({ doc, rawCss }) =>
      checkSelectorExact(doc, rawCss, 'h2, .lead', {
        label: 'Обидва елементи вибрано одним згрупованим правилом',
        test: (s) => s.includes(','),
      }),
  },

  // 3. Селектор атрибутів
  {
    id: 3,
    slug: 'attribute-selector',
    title: 'Селектор атрибутів',
    category: '[attr="val"]',
    difficulty: 'Базовий',
    story:
      'У формі є поля різних типів, але класів на них немає. Вибрати потрібні поля можна прямо за HTML-атрибутом.',
    task: 'Виберіть тільки поле введення, у якого атрибут type має значення email.',
    selectorOnlyMode: {
      placeholder: 'Введіть CSS-селектор...',
      targetMatchSelector: 'input[type="email"]',
    },
    htmlPreviewCode: `<form>\n  <input type="text" placeholder="Ім'я" />\n  <input type="email" placeholder="Email" />\n  <input type="password" placeholder="Пароль" />\n</form>`,
    initialCode: '',
    solution: 'input[type="email"]',
    hints: [
      'Атрибутні селектори пишуться у квадратних дужках: [атрибут="значення"].',
      'Напишіть input[type="email"] або [type="email"].',
    ],
    html: `
      <div class="sheet">
        <span class="label">Форма реєстрації</span>
        <form class="demo-list" onsubmit="return false;">
          <input class="pill" type="text" value="Ім'я (type=text)" readonly />
          <input class="pill" type="email" value="dev@kostyl.dev (type=email)" readonly />
          <input class="pill" type="password" value="••••••••" readonly />
        </form>
      </div>
    `,
    baseCss: SELECTOR_STAGE_CSS,
    check: ({ doc, rawCss }) =>
      checkSelectorExact(doc, rawCss, 'input[type="email"]', {
        label: 'Поле вибрано за значенням HTML-атрибута',
        test: (s) => s.includes('[') && s.includes(']'),
      }),
  },

  // 4. Прямий нащадок (>)
  {
    id: 4,
    slug: 'child-combinator',
    title: 'Тільки прямі діти (>)',
    category: 'A > B',
    difficulty: 'Базовий',
    story:
      'У багаторівневому меню пробіл (.menu li) зачепить і вкладені підпункти. Щоб вибрати лише верхній рівень, потрібен дочірній комбінатор.',
    task: 'Виберіть лише прямих дочірніх <li> всередині ul.menu (не зачіпаючи вкладений список).',
    selectorOnlyMode: {
      placeholder: 'Введіть CSS-селектор...',
      targetMatchSelector: '.menu > li',
    },
    htmlPreviewCode: `<ul class="menu">\n  <li>Курси\n    <ul>\n      <li>HTML & CSS</li>\n    </ul>\n  </li>\n  <li>Практика</li>\n</ul>`,
    initialCode: '',
    solution: '.menu > li',
    hints: [
      'Комбінатор > обирає лише безпосередніх дітей, не онуків.',
      'Напишіть .menu > li (або ul.menu > li).',
    ],
    html: `
      <div class="sheet">
        <span class="label">Багаторівневе меню</span>
        <ul class="menu demo-list" style="list-style:none;padding:0;margin:0;">
          <li class="pill">
            <strong>Курси</strong> (прямий li)
            <ul style="list-style:none;padding:8px 0 0 16px;margin:0;">
              <li class="pill" style="background:#f5f5f4;">HTML & CSS (вкладений li)</li>
            </ul>
          </li>
          <li class="pill"><strong>Практика</strong> (прямий li)</li>
        </ul>
      </div>
    `,
    baseCss: SELECTOR_STAGE_CSS,
    check: ({ doc, rawCss }) =>
      checkSelectorExact(doc, rawCss, '.menu > li', {
        label: 'Вибрано лише прямих дочірніх елементів',
        test: (s) => s.includes('>'),
      }),
  },

  // 5. Сусідній комбінатор (+)
  {
    id: 5,
    slug: 'adjacent-sibling',
    title: 'Найближчий сусід (+)',
    category: 'A + B',
    difficulty: 'Середній',
    story:
      'У журнальній верстці перший абзац одразу після заголовка <h2> часто виділяють більшим розміром, а решту абзаців залишають звичайними.',
    task: 'Виберіть тільки перший абзац <p>, який іде безпосередньо після <h2>.',
    selectorOnlyMode: {
      placeholder: 'Введіть CSS-селектор...',
      targetMatchSelector: 'h2 + p',
    },
    htmlPreviewCode: `<section>\n  <h2>Новини верстки</h2>\n  <p>Перший абзац одразу після h2</p>\n  <p>Другий абзац (не сусід h2)</p>\n</section>`,
    initialCode: '',
    solution: 'h2 + p',
    hints: [
      'Сусідній комбінатор + вибирає елемент, який стоїть одразу після попереднього на тому ж рівні.',
      'Напишіть: h2 + p',
    ],
    html: `
      <div class="sheet">
        <span class="label">Журнальна секція</span>
        <section class="demo-list">
          <h2 class="pill" style="margin:0;font-size:1.1rem;background:#f5f5f4;">Новини верстки (h2)</h2>
          <p class="pill" style="margin:0;">Перший абзац одразу після h2</p>
          <p class="pill" style="margin:0;">Другий абзац (далі по тексту)</p>
        </section>
      </div>
    `,
    baseCss: SELECTOR_STAGE_CSS,
    check: ({ doc, rawCss }) =>
      checkSelectorExact(doc, rawCss, 'h2 + p', {
        label: 'Вибрано лише найближчого сусіда після заголовка',
        test: (s) => s.includes('+'),
      }),
  },

  // 6. Структурні псевдокласи (:nth-child)
  {
    id: 6,
    slug: 'nth-child',
    title: 'Зебра в таблиці (:nth-child)',
    category: ':nth-child()',
    difficulty: 'Середній',
    story:
      'Щоб рядки довгого списку було легше сканувати очима, парні елементи часто підсвічують іншим фоном.',
    task: 'Виберіть усі парні елементи <li> у списку .rows за допомогою структурного псевдокласу порядку дочірніх елементів.',
    selectorOnlyMode: {
      placeholder: 'Введіть CSS-селектор...',
      targetMatchSelector: '.rows li:nth-child(even)',
    },
    htmlPreviewCode: `<ul class="rows">\n  <li>1. HTML</li>\n  <li>2. CSS</li>\n  <li>3. JavaScript</li>\n  <li>4. TypeScript</li>\n</ul>`,
    initialCode: '',
    solution: '.rows li:nth-child(even)',
    hints: [
      'Псевдоклас :nth-child() приймає ключові слова even (парні), odd (непарні) або формулу 2n.',
      'Напишіть .rows li:nth-child(even) або li:nth-child(2n).',
    ],
    html: `
      <div class="sheet">
        <span class="label">Список модулів</span>
        <ul class="rows demo-list" style="list-style:none;padding:0;margin:0;">
          <li class="pill">1. HTML (непарний)</li>
          <li class="pill">2. CSS (парний)</li>
          <li class="pill">3. JavaScript (непарний)</li>
          <li class="pill">4. TypeScript (парний)</li>
        </ul>
      </div>
    `,
    baseCss: SELECTOR_STAGE_CSS,
    check: ({ doc, rawCss }) =>
      checkSelectorExact(doc, rawCss, '.rows li:nth-child(even)', {
        label: 'Парні елементи вибрано за порядковим номером',
        test: (s) => s.includes(':nth-child'),
      }),
  },

  // 7. Виключення (:not)
  {
    id: 7,
    slug: 'not-pseudo',
    title: 'Виключення (:not)',
    category: ':not()',
    difficulty: 'Середній',
    story:
      'У панелі дій є кілька кнопок, і одна з них неактивна (.disabled). Потрібно стилізувати всі активні кнопки, окрім вимкненої.',
    task: 'Виберіть усі кнопки <button>, які НЕ мають класу .disabled.',
    selectorOnlyMode: {
      placeholder: 'Введіть CSS-селектор...',
      targetMatchSelector: 'button:not(.disabled)',
    },
    htmlPreviewCode: `<div class="actions">\n  <button>Зберегти</button>\n  <button class="disabled">Архівувати</button>\n  <button>Поділитись</button>\n</div>`,
    initialCode: '',
    solution: 'button:not(.disabled)',
    hints: [
      'Псевдоклас :not(селектор) виключає елементи, що відповідають умові в дужках.',
      'Напишіть: button:not(.disabled)',
    ],
    html: `
      <div class="sheet">
        <span class="label">Панель кнопок</span>
        <div class="chip-row actions">
          <button class="pill" type="button">Зберегти</button>
          <button class="pill disabled" type="button" style="opacity:0.5;">Архівувати (.disabled)</button>
          <button class="pill" type="button">Поділитись</button>
        </div>
      </div>
    `,
    baseCss: SELECTOR_STAGE_CSS,
    check: ({ doc, rawCss }) =>
      checkSelectorExact(doc, rawCss, 'button:not(.disabled)', {
        label: 'Неактивну кнопку виключено з вибірки',
        test: (s) => s.includes(':not('),
      }),
  },

  // 8. Псевдоелемент ::before
  {
    id: 8,
    slug: 'pseudo-before',
    title: 'Декор через ::before',
    category: '::before',
    difficulty: 'Середній',
    story:
      'Потрібно додати декоративну стрілку або маркер перед зовнішнім посиланням, не засмічуючи HTML зайвими <span>.',
    task: 'Для псевдоелемента .ext-link::before додайте декоративний текстовий символ (наприклад, стрілку) та задайте йому акцентний колір.',
    selectorMode: {
      before: '.ext-link::before {',
      after: '}',
      targetSelector: '.ext-link::before',
    },
    initialCode: '  ',
    solution: '  content: "↗ ";\n  color: #d97706;\n  font-weight: 700;',
    hints: [
      'Псевдоелемент ::before НЕ з’явиться на сторінці без властивості content!',
      'Додайте content: "↗ "; (у лапках) та color: #d97706;',
    ],
    html: `
      <div class="sheet">
        <span class="label">Зовнішнє посилання</span>
        <a href="#" class="ext-link" onclick="return false;">Документація MDN Web Docs</a>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .ext-link {
        font-size: 1.15rem;
        font-weight: 600;
        color: #1c1917;
        text-decoration: none;
        border-bottom: 2px solid #e7e2da;
        padding-bottom: 2px;
      }
    `,
    check: ({ getProp, doc, win }) => {
      const el = doc?.querySelector('.ext-link')
      const beforeStyle = el && win ? win.getComputedStyle(el, '::before') : null
      const contentRaw = getProp('.ext-link::before', 'content')
      const computedContent = beforeStyle?.content || 'none'
      const hasContent =
        Boolean(contentRaw) && computedContent !== 'none' && computedContent !== '""'

      return [
        {
          label: 'Перед посиланням відображається декоративний символ',
          passed: hasContent,
        },
        {
          label: 'Декоративному символу задано окремий колір',
          passed: Boolean(getProp('.ext-link::before', 'color')),
        },
      ]
    },
  },

  // 9. Псевдоелемент ::first-letter (Буквиця)
  {
    id: 9,
    slug: 'first-letter',
    title: 'Журнальна буквиця (::first-letter)',
    category: '::first-letter',
    difficulty: 'Середній',
    story:
      'У книжках та журналах першу літеру вступного абзацу роблять великою й виразною. CSS має для цього псевдоелемент ::first-letter.',
    task: 'Для першої літери абзацу (.dropcap::first-letter) збільште розмір шрифту щонайменше до 2rem (або 28px), зробіть її жирною та задайте акцентний колір.',
    selectorMode: {
      before: '.dropcap::first-letter {',
      after: '}',
      targetSelector: '.dropcap::first-letter',
    },
    initialCode: '  ',
    solution: '  font-size: 2.5rem;\n  font-weight: 700;\n  color: #b45309;',
    hints: [
      'Задайте font-size: 2.5rem; (або від 32px), font-weight: 700; та color: #b45309;',
    ],
    html: `
      <div class="sheet">
        <span class="label">Книжковий абзац</span>
        <p class="dropcap">
          Кожна велика дизайн-система починається з уваги до дрібниць. Псевдоелементи дозволяють стилізувати частини тексту без жодного зайвого тегу в HTML.
        </p>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .dropcap {
        margin: 0;
        font-family: Georgia, serif;
        font-size: 1.1rem;
        line-height: 1.65;
        color: #292524;
      }
    `,
    check: ({ getProp }) => {
      const fs = getProp('.dropcap::first-letter', 'font-size') || ''
      const fw = getProp('.dropcap::first-letter', 'font-weight') || ''
      const col = getProp('.dropcap::first-letter', 'color') || ''
      const num = parseFloat(fs)
      const fsOk =
        (/rem|em/i.test(fs) && num >= 1.8) || (/px/i.test(fs) && num >= 28)
      const fwOk = fw === 'bold' || parseInt(fw, 10) >= 600

      return [
        { label: 'Перша літера збільшена (≥ 1.8rem або 28px)', passed: fsOk },
        { label: 'Перша літера виділена жирним накресленням', passed: fwOk },
        { label: 'Першій літері задано акцентний колір', passed: Boolean(col) },
      ]
    },
  },

  // 10. Дуель специфічності #1: Клас проти Тегу + Клас
  {
    id: 10,
    slug: 'specificity-duel-1',
    title: 'Дуель специфічності #1',
    category: 'Специфічність (0,2,0)',
    difficulty: 'Просунутий',
    story:
      'Стороння бібліотека вже задала кнопці червоний фон через правило .toolbar .btn (специфічність 0,2,0), яке підключене ПІСЛЯ або має вищу вагу за просте .btn.',
    task: 'Зробіть фон кнопки зеленим (#10b981 або green), перебивши специфічність (0,2,0) — БЕЗ використання !important!',
    htmlPreviewCode: `<div id="app" class="toolbar">\n  <button class="btn primary">Опублікувати</button>\n</div>\n<!-- Чуже правило: .toolbar .btn { background: #ef4444; } -->`,
    initialCode: `.btn {\n  background-color: #10b981;\n}`,
    solution: `.toolbar .btn.primary {\n  background-color: #10b981;\n}`,
    hints: [
      'Зараз .btn має специфічність (0,1,0), а чуже .toolbar .btn має (0,2,0) — тому виграє червоний.',
      'Підвищіть специфічність до (0,3,0) або використайте #app: наприклад .toolbar .btn.primary або #app .btn.',
      'Не використовуйте !important — завдання перевіряє його відсутність.',
    ],
    html: `
      <div class="sheet" style="text-align:center;">
        <span class="label">Дуель: перебий .toolbar .btn (0,2,0)</span>
        <div id="app" class="toolbar">
          <button class="btn primary" type="button">Опублікувати</button>
        </div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .btn {
        padding: 12px 24px;
        border: none;
        border-radius: 8px;
        color: #fff;
        font-size: 0.95rem;
        font-weight: 600;
        cursor: pointer;
      }
      .toolbar .btn {
        background-color: #ef4444;
      }
    `,
    check: ({ rawCss, doc, win }) => {
      const noImportant = !/!important/i.test(rawCss)
      const btn = doc?.querySelector('.btn')
      const bg = btn && win ? win.getComputedStyle(btn).backgroundColor : ''
      const notRed = bg !== 'rgb(239, 68, 68)' && bg !== '' && bg !== 'rgba(0, 0, 0, 0)'

      return [
        { label: 'Без використання !important', passed: noImportant },
        {
          label: 'Фон кнопки перекрив стиль бібліотеки',
          passed: noImportant && notRed,
        },
      ]
    },
  },

  // 11. Дуель специфічності #2: ID проти 10 класів
  {
    id: 11,
    slug: 'specificity-duel-2',
    title: 'Дуель: ID проти класів',
    category: 'Специфічність (1,1,0)',
    difficulty: 'Просунутий',
    story:
      'Навіть 10 класів (0,10,0) програють одному ID (1,0,0)! У цьому макеті банер зафарбовано сірим через правило #promo-banner (1,0,0).',
    task: 'Перефарбуйте фон банера у темний або акцентний колір (наприклад, #1c1917 або #7c3aed), перебивши #promo-banner без !important.',
    htmlPreviewCode: `<div id="promo-banner" class="banner featured">\n  Спеціальна пропозиція\n</div>\n<!-- Чуже правило: #promo-banner { background: #94a3b8; } -->`,
    initialCode: `.banner.featured {\n  background-color: #7c3aed;\n}`,
    solution: `#promo-banner.featured {\n  background-color: #7c3aed;\n}`,
    hints: [
      'Класи .banner.featured дають (0,2,0), а #promo-banner дає (1,0,0) — ID завжди сильніший.',
      'Скомбінуйте ID та клас: #promo-banner.featured дасть (1,1,0) і переможе!',
    ],
    html: `
      <div class="sheet">
        <span class="label">Дуель: перебий #promo-banner (1,0,0)</span>
        <div id="promo-banner" class="banner featured">
          Спеціальна пропозиція для студентів
        </div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      #promo-banner {
        padding: 20px;
        border-radius: 10px;
        background-color: #94a3b8;
        color: #ffffff;
        font-weight: 700;
        text-align: center;
      }
    `,
    check: ({ rawCss, doc, win }) => {
      const noImportant = !/!important/i.test(rawCss)
      const el = doc?.querySelector('#promo-banner')
      const bg = el && win ? win.getComputedStyle(el).backgroundColor : ''
      const changed = bg !== 'rgb(148, 163, 184)' && bg !== '' && bg !== 'rgba(0, 0, 0, 0)'

      return [
        { label: 'Без використання !important', passed: noImportant },
        {
          label: 'Специфічність селектора перевищує вагу одного ID',
          passed: rawCss.includes('#promo-banner'),
        },
        {
          label: 'Фон банера успішно перебито',
          passed: noImportant && changed,
        },
      ]
    },
  },

  // 12. Фінальний бос: Каскад та Наслідування
  {
    id: 12,
    slug: 'cascade-inheritance',
    title: 'Фінальний бос: Наслідування',
    category: 'Inheritance',
    difficulty: 'Просунутий',
    story:
      'Властивості тексту (color, font-family) наслідуються дітьми, але посилання <a> та кнопки <button> у браузері мають власні дефолтні стилі й НЕ наслідують color автоматично.',
    task: 'Задайте для .theme-card світлий колір тексту (наприклад, #f5f2eb), а посилання всередині (.theme-card a) змусьте явно наслідувати колір тексту від батьківської картки.',
    initialCode: `.theme-card {\n  \n}\n\n.theme-card a {\n  \n}`,
    solution: `.theme-card {\n  color: #f5f2eb;\n}\n\n.theme-card a {\n  color: inherit;\n}`,
    hints: [
      'Для .theme-card задайте світлий колір тексту, наприклад color: #f5f2eb;',
      'Для .theme-card a напишіть color: inherit; — це змусить посилання взяти колір від батька.',
    ],
    html: `
      <div class="sheet">
        <span class="label">Темна картка та наслідування</span>
        <div class="theme-card">
          <h3>Каскад під контролем</h3>
          <p>Звичайний текст автоматично наслідує color від батька, а от <a href="#" onclick="return false;">це посилання</a> потребує inherit.</p>
        </div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .theme-card {
        background: #1c1917;
        color: #292524;
        padding: 22px;
        border-radius: 10px;
      }
      .theme-card h3 { margin: 0 0 8px; }
      .theme-card p { margin: 0; line-height: 1.6; }
      .theme-card a { color: #1d4ed8; font-weight: 600; }
    `,
    check: ({ getProp, doc, win }) => {
      const card = doc?.querySelector('.theme-card')
      const link = doc?.querySelector('.theme-card a')
      const cardColor = card && win ? win.getComputedStyle(card).color : ''
      const linkColor = link && win ? win.getComputedStyle(link).color : ''
      const rawInherit = (getProp('.theme-card a', 'color') || '').toLowerCase() === 'inherit'

      return [
        {
          label: 'Картці задано новий світлий колір тексту',
          passed: Boolean(getProp('.theme-card', 'color')) && cardColor !== 'rgb(41, 37, 36)',
        },
        {
          label: 'Посилання явно наслідує колір від батька',
          passed: rawInherit,
        },
        {
          label: 'Посилання має той самий колір, що й картка',
          passed: Boolean(cardColor) && cardColor === linkColor,
        },
      ]
    },
  },

  // 13. Загальний сусід (~)
  {
    id: 13,
    slug: 'general-sibling',
    title: 'Усі наступні сусіди (~)',
    category: 'A ~ B',
    difficulty: 'Середній',
    story:
      'Комбінатор + вибирає лише ОДНОГО найближчого сусіда, а тильда (~) — УСІХ наступних сусідів того ж рівня після вказаного елемента.',
    task: 'Виберіть усі теги <p>, які йдуть ПІСЛЯ заголовка <h3> (на тому ж рівні), не зачіпаючи <p> перед ним.',
    selectorOnlyMode: {
      placeholder: 'Введіть CSS-селектор...',
      targetMatchSelector: 'h3 ~ p',
    },
    htmlPreviewCode: `<div class="box">\n  <p>До заголовка</p>\n  <h3>Розділ 2</h3>\n  <p>Абзац А після h3</p>\n  <p>Абзац Б після h3</p>\n</div>`,
    initialCode: '',
    solution: 'h3 ~ p',
    hints: [
      'Загальний сусідній комбінатор позначається символом ~ (тильда).',
      'Напишіть: h3 ~ p',
    ],
    html: `
      <div class="sheet">
        <span class="label">Сусіди після h3</span>
        <div class="box demo-list">
          <p class="pill" style="margin:0;color:#78716c;">До заголовка (p)</p>
          <h3 class="pill" style="margin:0;background:#f5f5f4;">Розділ 2 (h3)</h3>
          <p class="pill" style="margin:0;">Абзац А після h3</p>
          <p class="pill" style="margin:0;">Абзац Б після h3</p>
        </div>
      </div>
    `,
    baseCss: SELECTOR_STAGE_CSS,
    check: ({ doc, rawCss }) =>
      checkSelectorExact(doc, rawCss, 'h3 ~ p', {
        label: 'Вибрано всі наступні сусідні абзаци після заголовка',
        test: (s) => s.includes('~'),
      }),
  },

  // 14. Атрибутний селектор початку (^=)
  {
    id: 14,
    slug: 'attr-starts-with',
    title: 'Посилання за префіксом (^=)',
    category: '[attr^="..."]',
    difficulty: 'Середній',
    story:
      'Потрібно візуально позначити всі зовнішні захищені посилання, чий атрибут href починається з "https://".',
    task: 'Виберіть усі посилання <a>, у яких href починається з "https://".',
    selectorOnlyMode: {
      placeholder: 'Введіть CSS-селектор...',
      targetMatchSelector: 'a[href^="https://"]',
    },
    htmlPreviewCode: `<nav>\n  <a href="/about">Про нас</a>\n  <a href="https://mdn.io">MDN</a>\n  <a href="https://w3.org">W3C</a>\n</nav>`,
    initialCode: '',
    solution: 'a[href^="https://"]',
    hints: [
      'Оператор ^= в атрибутному селекторі означає «починається з».',
      'Напишіть: a[href^="https://"]',
    ],
    html: `
      <div class="sheet">
        <span class="label">Зовнішні HTTPS-посилання</span>
        <nav class="chip-row">
          <a class="pill" href="/about" onclick="return false;">/about</a>
          <a class="pill" href="https://mdn.io" onclick="return false;">https://mdn.io</a>
          <a class="pill" href="https://w3.org" onclick="return false;">https://w3.org</a>
        </nav>
      </div>
    `,
    baseCss: SELECTOR_STAGE_CSS,
    check: ({ doc, rawCss }) =>
      checkSelectorExact(doc, rawCss, 'a[href^="https://"]', {
        label: 'Посилання відфільтровано за початком адреси',
        test: (s) => s.includes('^='),
      }),
  },

  // 15. Атрибутний селектор закінчення ($=)
  {
    id: 15,
    slug: 'attr-ends-with',
    title: 'Файли за розширенням ($=)',
    category: '[attr$="..."]',
    difficulty: 'Середній',
    story:
      'У списку завантажень потрібно виділити лише PDF-документи за закінченням атрибута href.',
    task: 'Виберіть усі посилання <a>, чий href закінчується на ".pdf".',
    selectorOnlyMode: {
      placeholder: 'Введіть CSS-селектор...',
      targetMatchSelector: 'a[href$=".pdf"]',
    },
    htmlPreviewCode: `<div class="files">\n  <a href="guide.pdf">guide.pdf</a>\n  <a href="archive.zip">archive.zip</a>\n  <a href="cheatsheet.pdf">cheatsheet.pdf</a>\n</div>`,
    initialCode: '',
    solution: 'a[href$=".pdf"]',
    hints: [
      'Оператор $= в атрибутному селекторі перевіряє закінчення значення.',
      'Напишіть: a[href$=".pdf"]',
    ],
    html: `
      <div class="sheet">
        <span class="label">Файли для завантаження</span>
        <div class="chip-row files">
          <a class="pill" href="guide.pdf" onclick="return false;">guide.pdf</a>
          <a class="pill" href="archive.zip" onclick="return false;">archive.zip</a>
          <a class="pill" href="cheatsheet.pdf" onclick="return false;">cheatsheet.pdf</a>
        </div>
      </div>
    `,
    baseCss: SELECTOR_STAGE_CSS,
    check: ({ doc, rawCss }) =>
      checkSelectorExact(doc, rawCss, 'a[href$=".pdf"]', {
        label: 'Файли відфільтровано за розширенням у кінці адреси',
        test: (s) => s.includes('$='),
      }),
  },

  // 16. :first-child та :last-child
  {
    id: 16,
    slug: 'first-and-last-child',
    title: 'Перший та останній елемент',
    category: ':first-child / :last-child',
    difficulty: 'Базовий',
    story:
      'У «хлібних крихтах» (breadcrumbs) часто треба окремо підсвітити крайні пункти — перший і останній у списку.',
    task: 'Одним селектором (через кому) виберіть перший і останній <li> у списку .crumbs.',
    selectorOnlyMode: {
      placeholder: 'Введіть CSS-селектор...',
      targetMatchSelector: '.crumbs li:first-child, .crumbs li:last-child',
    },
    htmlPreviewCode: `<ol class="crumbs">\n  <li>Головна</li>\n  <li>HTML/CSS</li>\n  <li>Селектори</li>\n</ol>`,
    initialCode: '',
    solution: '.crumbs li:first-child, .crumbs li:last-child',
    hints: [
      'Використайте :first-child та :last-child, об’єднавши їх комою.',
      'Напишіть: .crumbs li:first-child, .crumbs li:last-child',
    ],
    html: `
      <div class="sheet">
        <span class="label">Breadcrumbs</span>
        <ol class="crumbs chip-row" style="list-style:none;padding:0;margin:0;">
          <li class="pill">Головна</li>
          <li class="pill">HTML/CSS</li>
          <li class="pill">Селектори</li>
        </ol>
      </div>
    `,
    baseCss: SELECTOR_STAGE_CSS,
    check: ({ doc, rawCss }) =>
      checkSelectorExact(doc, rawCss, '.crumbs li:first-child, .crumbs li:last-child', {
        label: 'Вибрано перший і останній пункти списку',
        test: (s) => s.includes(':first-child') && s.includes(':last-child'),
      }),
  },

  // 17. :nth-child(3n) — кожен третій
  {
    id: 17,
    slug: 'nth-child-formula',
    title: 'Формула :nth-child(3n)',
    category: ':nth-child(An+B)',
    difficulty: 'Середній',
    story:
      'У 3-колонковій сітці потрібно прибрати правий відступ у кожного 3-го елемента (3-й та 6-й).',
    task: 'Виберіть кожен третій елемент .tile всередині .grid за допомогою формули кратності в структурному псевдокласі.',
    selectorOnlyMode: {
      placeholder: 'Введіть CSS-селектор...',
      targetMatchSelector: '.grid .tile:nth-child(3n)',
    },
    htmlPreviewCode: `<div class="grid">\n  <div class="tile">1</div> ... <div class="tile">6</div>\n</div>`,
    initialCode: '',
    solution: '.grid .tile:nth-child(3n)',
    hints: [
      'Формула 3n вибирає 3-й, 6-й, 9-й елемент.',
      'Напишіть: .tile:nth-child(3n)',
    ],
    html: `
      <div class="sheet">
        <span class="label">Сітка 3×2</span>
        <div class="grid" style="display:grid;grid-template-columns:repeat(3,1fr);gap:10px;">
          <div class="pill tile" style="text-align:center;">1</div>
          <div class="pill tile" style="text-align:center;">2</div>
          <div class="pill tile" style="text-align:center;">3</div>
          <div class="pill tile" style="text-align:center;">4</div>
          <div class="pill tile" style="text-align:center;">5</div>
          <div class="pill tile" style="text-align:center;">6</div>
        </div>
      </div>
    `,
    baseCss: SELECTOR_STAGE_CSS,
    check: ({ doc, rawCss }) =>
      checkSelectorExact(doc, rawCss, '.grid .tile:nth-child(3n)', {
        label: 'Вибрано кожен третій елемент за формулою кратності',
        test: (s) => /nth-child\(\s*3n\s*\)/i.test(s),
      }),
  },

  // 18. Псевдоелемент ::after (бейдж «NEW»)
  {
    id: 18,
    slug: 'pseudo-after',
    title: 'Мітка через ::after',
    category: '::after',
    difficulty: 'Середній',
    story:
      'Навчіться додавати декоративний бейдж у кінці елемента за допомогою ::after без редагування HTML.',
    task: 'Для псевдоелемента .new-item::after додайте текстову мітку (наприклад, "NEW"), контрастний колір фону та колір тексту.',
    selectorMode: {
      before: '.new-item::after {',
      after: '}',
      targetSelector: '.new-item::after',
    },
    initialCode: '  margin-left: 8px;\n  padding: 2px 7px;\n  border-radius: 4px;\n  font-size: 0.72rem;\n  ',
    solution:
      '  margin-left: 8px;\n  padding: 2px 7px;\n  border-radius: 4px;\n  font-size: 0.72rem;\n  content: "NEW";\n  background-color: #8b5cf6;\n  color: #ffffff;',
    hints: [
      'Обов’язково додайте content: "NEW";, інакше псевдоелемент не з’явиться.',
      'Додайте background-color та color.',
    ],
    html: `
      <div class="sheet">
        <span class="label">Пункт меню з ::after</span>
        <div class="new-item" style="font-weight:700;font-size:1.1rem;">CSS Container Queries</div>
      </div>
    `,
    baseCss: SELECTOR_STAGE_CSS,
    check: ({ getProp, doc, win }) => {
      const el = doc?.querySelector('.new-item')
      const st = el && win ? win.getComputedStyle(el, '::after') : null
      const hasContent = Boolean(getProp('.new-item::after', 'content')) && st?.content !== 'none' && st?.content !== '""'
      const hasBg = Boolean(getProp('.new-item::after', 'background-color') || getProp('.new-item::after', 'background'))
      return [
        { label: 'Після заголовка відображається текстова мітка', passed: hasContent },
        { label: 'Мітці задано контрастний колір фону', passed: hasBg },
        { label: 'Мітці задано колір тексту', passed: Boolean(getProp('.new-item::after', 'color')) },
      ]
    },
  },

  // 19. Сучасний :is()
  {
    id: 19,
    slug: 'is-pseudo',
    title: 'Компактний :is()',
    category: ':is()',
    difficulty: 'Просунутий',
    story:
      'Замість довгого переліку .card h1, .card h2, .card h3 сучасний CSS дозволяє згрупувати їх через :is().',
    task: 'Виберіть усі заголовки h1, h2, h3 всередині .card одним селектором із використанням :is().',
    selectorOnlyMode: {
      placeholder: 'Введіть CSS-селектор...',
      targetMatchSelector: '.card :is(h1, h2, h3)',
    },
    htmlPreviewCode: `<article class="card">\n  <h1>Заголовок H1</h1>\n  <h2>Підзаголовок H2</h2>\n  <h3>Секція H3</h3>\n  <p>Звичайний абзац</p>\n</article>`,
    initialCode: '',
    solution: '.card :is(h1, h2, h3)',
    hints: [
      'Синтаксис: .card :is(h1, h2, h3)',
    ],
    html: `
      <div class="sheet">
        <span class="label">Групування через :is()</span>
        <article class="card demo-list">
          <h1 class="pill" style="margin:0;font-size:1.15rem;">H1</h1>
          <h2 class="pill" style="margin:0;font-size:1.05rem;">H2</h2>
          <h3 class="pill" style="margin:0;font-size:0.95rem;">H3</h3>
          <p class="pill" style="margin:0;color:#78716c;">Звичайний абзац (p)</p>
        </article>
      </div>
    `,
    baseCss: SELECTOR_STAGE_CSS,
    check: ({ doc, rawCss }) =>
      checkSelectorExact(doc, rawCss, '.card :is(h1, h2, h3)', {
        label: 'Заголовки згруповано компактним сучасним псевдокласом',
        test: (s) => s.includes(':is('),
      }),
  },

  // 20. Мега-бос: Комбінація атрибутів, комбінаторів і :not()
  {
    id: 20,
    slug: 'selector-mega-boss',
    title: 'Мега-бос: Хірургічний селектор',
    category: 'Комбінований селектор',
    difficulty: 'Просунутий',
    story:
      'У реальних проєктах доводиться комбінувати все одразу: прямий нащадок, атрибут і виключення.',
    task: 'Виберіть усі прямі дочірні кнопки <button> всередині .panel, у яких атрибут data-role має значення "action", за винятком тих, що мають клас .muted.',
    selectorOnlyMode: {
      placeholder: 'Введіть CSS-селектор...',
      targetMatchSelector: '.panel > button[data-role="action"]:not(.muted)',
    },
    htmlPreviewCode: `<div class="panel">\n  <button data-role="action">Запустити</button>\n  <button data-role="action" class="muted">Пауза</button>\n  <button data-role="info">Інфо</button>\n  <div class="nested"><button data-role="action">Вкладена</button></div>\n</div>`,
    initialCode: '',
    solution: '.panel > button[data-role="action"]:not(.muted)',
    hints: [
      'Почніть із прямого нащадка: .panel > button',
      'Додайте фільтр атрибута [data-role="action"] та виключення :not(.muted).',
    ],
    html: `
      <div class="sheet">
        <span class="label">Хірургічний вибір</span>
        <div class="panel chip-row">
          <button class="pill" data-role="action" type="button">Запустити</button>
          <button class="pill muted" data-role="action" type="button" style="opacity:0.5;">Пауза (.muted)</button>
          <button class="pill" data-role="info" type="button">Інфо</button>
          <div class="nested" style="padding:6px;border:1px dashed #cbd5e1;border-radius:8px;">
            <button class="pill" data-role="action" type="button">Вкладена</button>
          </div>
        </div>
      </div>
    `,
    baseCss: SELECTOR_STAGE_CSS,
    check: ({ doc, rawCss }) =>
      checkSelectorExact(doc, rawCss, '.panel > button[data-role="action"]:not(.muted)', {
        label: 'Поєднано прямого нащадка, атрибут і виключення',
        test: (s) => s.includes('>') && s.includes('[') && s.includes(':not('),
      }),
  },
]
