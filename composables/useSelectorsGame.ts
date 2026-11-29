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
        label: 'Використано групування через кому (,)',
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
    task: 'Виберіть тільки інпут із типом email (type="email").',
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
        label: 'Використано селектор атрибутів [...]',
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
        label: 'Використано дочірній комбінатор >',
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
        label: 'Використано сусідній комбінатор +',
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
    task: 'Виберіть усі парні елементи <li> у списку .rows за допомогою :nth-child(even) або :nth-child(2n).',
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
        label: 'Використано псевдоклас :nth-child()',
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
        label: 'Використано псевдоклас :not()',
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
    task: 'Для .ext-link::before задайте content (наприклад, "↗ ") та колір color: #d97706 (або інший акцентний).',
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
          label: 'Задано непорожній content у ::before',
          passed: hasContent,
        },
        {
          label: 'Задано колір для псевдоелемента (color)',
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
    task: 'Для .dropcap::first-letter збільште розмір шрифту (font-size ≥ 2rem), зробіть її жирною (font-weight: 700) і задайте акцентний колір.',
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
        { label: 'Збільшено font-size (≥ 1.8rem або 28px)', passed: fsOk },
        { label: 'Задано жирність (font-weight ≥ 600 / bold)', passed: fwOk },
        { label: 'Задано колір (color)', passed: Boolean(col) },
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
          label: 'Ваше правило перемогло .toolbar .btn (фон більше не червоний)',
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
          label: 'Використано ID у селекторі для ваги ≥ (1,1,0)',
          passed: rawCss.includes('#promo-banner'),
        },
        {
          label: 'Фон банера успішно перебито',
          passed: noImportant && changed,
        },
      ]
    },
  },

  // 12. Фінальний бос: Каскад та Спадкування
  {
    id: 12,
    slug: 'cascade-inheritance',
    title: 'Фінальний бос: Спадкування',
    category: 'Inheritance',
    difficulty: 'Просунутий',
    story:
      'Властивості тексту (color, font-family) спадкуються дітьми, але посилання <a> та кнопки <button> у браузері мають власні дефолтні стилі й НЕ наслідують color автоматично.',
    task: 'Задайте для .theme-card колір тексту #f5f2eb (фон вже темний), а для .theme-card a явно вкажіть color: inherit;, щоб посилання успадкувало колір картки.',
    initialCode: `.theme-card {\n  \n}\n\n.theme-card a {\n  \n}`,
    solution: `.theme-card {\n  color: #f5f2eb;\n}\n\n.theme-card a {\n  color: inherit;\n}`,
    hints: [
      'Для .theme-card задайте світлий колір тексту, наприклад color: #f5f2eb;',
      'Для .theme-card a напишіть color: inherit; — це змусить посилання взяти колір від батька.',
    ],
    html: `
      <div class="sheet">
        <span class="label">Темна картка та спадкування</span>
        <div class="theme-card">
          <h3>Каскад під контролем</h3>
          <p>Звичайний текст автоматично спадкує color від батька, а от <a href="#" onclick="return false;">це посилання</a> потребує inherit.</p>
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
          label: 'Задано новий світлий color для .theme-card',
          passed: Boolean(getProp('.theme-card', 'color')) && cardColor !== 'rgb(41, 37, 36)',
        },
        {
          label: 'Для .theme-card a використано color: inherit',
          passed: rawInherit,
        },
        {
          label: 'Посилання має той самий колір, що й картка',
          passed: Boolean(cardColor) && cardColor === linkColor,
        },
      ]
    },
  },
]
