import { PAPER_BASE, type QuestLevel } from './useCssQuestEngine'

export const BOX_MODEL_LEVELS: QuestLevel[] = [
  // 1. Padding
  {
    id: 1,
    slug: 'padding-breathing',
    title: 'Внутрішній відступ (padding)',
    category: 'padding',
    difficulty: 'Базовий',
    story:
      'Текст кнопки впирається прямо в її краї — натискати на неї незручно. Внутрішній простір між контентом і рамкою створює padding. Спробуйте увімкнути «Рентген DevTools» на прев’ю!',
    task: 'Задайте для .btn внутрішні відступи: не менше 10px зверху й знизу та не менше 20px зліва й справа.',
    selectorMode: { before: '.btn {', after: '}', targetSelector: '.btn' },
    initialCode: '  padding: 0;',
    solution: '  padding: 12px 24px;',
    hints: [
      'Скорочений запис: padding: <зверху/знизу> <зліва/справа>;',
      'Наприклад: padding: 12px 24px;',
    ],
    control: 'box-xray',
    liveMetric: (doc, win) => {
      const el = doc.querySelector('.btn') as HTMLElement | null
      if (!el) return ''
      const st = win.getComputedStyle(el)
      return `padding: ${st.paddingTop} ${st.paddingRight}`
    },
    html: `
      <div class="sheet" style="text-align:center;">
        <span class="label">Кнопка без повітря</span>
        <button class="btn" type="button">Замовити зараз</button>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .btn {
        background: #0284c7;
        color: #fff;
        border: none;
        border-radius: 8px;
        font-size: 0.95rem;
        font-weight: 600;
        cursor: pointer;
        padding: 0;
      }
    `,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.btn')
      const st = el && win ? win.getComputedStyle(el) : null
      const pt = st ? parseFloat(st.paddingTop) : 0
      const pb = st ? parseFloat(st.paddingBottom) : 0
      const pl = st ? parseFloat(st.paddingLeft) : 0
      const pr = st ? parseFloat(st.paddingRight) : 0
      return [
        { label: 'Внутрішній відступ зверху й знизу ≥ 10px', passed: pt >= 10 && pb >= 10 },
        { label: 'Внутрішній відступ зліва й справа ≥ 20px', passed: pl >= 20 && pr >= 20 },
      ]
    },
  },

  // 2. Border
  {
    id: 2,
    slug: 'border-accent',
    title: 'Рамка та акцент (border)',
    category: 'border',
    difficulty: 'Базовий',
    story:
      'Блок попередження зливається з фоном. Додамо йому тонку рамку навколо та товстий акцентний border-left.',
    task: 'Додайте для .callout видиму рамку навколо блоку (товщиною від 1px) та зробіть ліву межу акцентною — товщиною не менше 4px.',
    selectorMode: { before: '.callout {', after: '}', targetSelector: '.callout' },
    initialCode: '  ',
    solution: '  border: 1px solid #cbd5e1;\n  border-left: 4px solid #0ea5e9;',
    hints: [
      'Синтаксис border: <товщина> <стиль> <колір>; — наприклад 1px solid #cbd5e1;',
      'Окрему сторону перекрийте через border-left: 4px solid #0ea5e9;',
    ],
    control: 'box-xray',
    html: `
      <div class="sheet">
        <span class="label">Інформаційний блок</span>
        <div class="callout">
          <strong>Порада:</strong> Рамка (border) завжди знаходиться між padding та margin.
        </div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .callout {
        padding: 16px 18px;
        background: #f8fafc;
        border-radius: 6px;
        line-height: 1.55;
      }
    `,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.callout')
      const st = el && win ? win.getComputedStyle(el) : null
      const bt = st ? parseFloat(st.borderTopWidth) : 0
      const bl = st ? parseFloat(st.borderLeftWidth) : 0
      return [
        { label: 'Навколо блоку є видима рамка від 1px', passed: bt >= 1 && st?.borderTopStyle !== 'none' },
        { label: 'Ліва межа блоку акцентна (від 4px)', passed: bl >= 4 && st?.borderLeftStyle !== 'none' },
      ]
    },
  },

  // 3. Border-radius
  {
    id: 3,
    slug: 'border-radius-shapes',
    title: 'Коло та пілюля (border-radius)',
    category: 'border-radius',
    difficulty: 'Базовий',
    story:
      'Квадратний аватар і гострий бейдж виглядають грубо. За допомогою border-radius у % та великих px можна створити ідеальне коло й пілюлю.',
    task: 'Заокругліть .avatar до ідеального кола (у відсотках), а .pill перетворіть на кнопку-пілюлю із заокругленням у пікселях (не менше 20px, без відсотків).',
    initialCode: `.avatar {\n  \n}\n\n.pill {\n  \n}`,
    solution: `.avatar {\n  border-radius: 50%;\n}\n\n.pill {\n  border-radius: 9999px;\n}`,
    hints: [
      'Для квадратного елемента border-radius: 50% робить ідеальне коло.',
      'Для прямокутної пілюлі використовуйте border-radius: 9999px; (не 50%, бо 50% зробить овал!).',
    ],
    control: 'box-xray',
    html: `
      <div class="sheet" style="display:flex;align-items:center;gap:18px;">
        <div class="avatar">AK</div>
        <div>
          <div style="font-weight:700;margin-bottom:6px;">Андрій Коваль</div>
          <span class="pill">Frontend Mentor</span>
        </div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .avatar {
        width: 64px;
        height: 64px;
        background: #0284c7;
        color: #fff;
        font-weight: 700;
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 1.2rem;
      }
      .pill {
        display: inline-block;
        padding: 6px 16px;
        background: #e0f2fe;
        color: #0369a1;
        font-size: 0.85rem;
        font-weight: 600;
      }
    `,
    check: ({ getProp, doc, win }) => {
      const avRaw = (getProp('.avatar', 'border-radius') || '').trim()
      const pEl = doc?.querySelector('.pill')
      const pRad = pEl && win ? parseFloat(win.getComputedStyle(pEl).borderTopLeftRadius) : 0
      const pRaw = (getProp('.pill', 'border-radius') || '').trim()

      return [
        { label: 'Аватар заокруглено до ідеального кола', passed: avRaw === '50%' },
        {
          label: 'Бейдж має форму пілюлі (від 20px, не у %)',
          passed: !pRaw.includes('%') && pRad >= 20,
        },
      ]
    },
  },

  // 4. Margin
  {
    id: 4,
    slug: 'margin-spacing',
    title: 'Зовнішні відступи (margin)',
    category: 'margin',
    difficulty: 'Базовий',
    story:
      'Три повідомлення у стрічці злиплися впритул одне до одного. Зовнішній простір між сусідніми блоками створює margin.',
    task: 'Додайте зовнішній відступ знизу для елементів .item у межах від 12px до 24px, щоб розділити повідомлення.',
    selectorMode: { before: '.item {', after: '}', targetSelector: '.item' },
    initialCode: '  ',
    solution: '  margin-bottom: 16px;',
    hints: [
      'Використовуйте margin-bottom: 16px; (або shorthand margin: 0 0 16px;).',
    ],
    control: 'box-xray',
    html: `
      <div class="sheet">
        <span class="label">Стрічка повідомлень</span>
        <div class="item">Повідомлення #1 — Новий коміт у main</div>
        <div class="item">Повідомлення #2 — Деплой завершено</div>
        <div class="item">Повідомлення #3 — Усі тести зелені</div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .item {
        padding: 12px 16px;
        background: #f8fafc;
        border: 1px solid #cbd5e1;
        border-radius: 8px;
        font-size: 0.92rem;
      }
    `,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.item')
      const mb = el && win ? parseFloat(win.getComputedStyle(el).marginBottom) : 0
      return [
        { label: 'Зовнішній відступ знизу в межах 12–24px', passed: mb >= 12 && mb <= 24 },
      ]
    },
  },

  // 5. Центрування margin: auto
  {
    id: 5,
    slug: 'margin-auto-center',
    title: 'Центрування через margin: auto',
    category: 'margin: auto',
    difficulty: 'Базовий',
    story:
      'Класичний прийом центрування блокового елемента з обмеженою шириною — автоматичні горизонтальні марджини.',
    task: 'Відцентруйте блок .card горизонтально всередині контейнера за допомогою автоматичних бокових зовнішніх відступів.',
    selectorMode: { before: '.card {', after: '}', targetSelector: '.card' },
    initialCode: '  width: 300px;\n  ',
    solution: '  width: 300px;\n  margin: 0 auto;',
    hints: [
      'Горизонтальне центрування блоку: margin: 0 auto; або margin-inline: auto;',
    ],
    control: 'box-xray',
    html: `
      <div class="sheet">
        <span class="label">Контейнер (620px)</span>
        <div class="card">
          <strong>Центрована картка</strong><br />
          width: 300px
        </div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .card {
        width: 300px;
        padding: 20px;
        background: #f0f9ff;
        border: 1px solid #7dd3fc;
        border-radius: 10px;
        text-align: center;
      }
    `,
    check: ({ getProp, doc }) => {
      const m = (getProp('.card', 'margin') || '').toLowerCase()
      const mi = (getProp('.card', 'margin-inline') || '').toLowerCase()
      const ml = (getProp('.card', 'margin-left') || '').toLowerCase()
      const mr = (getProp('.card', 'margin-right') || '').toLowerCase()
      const hasAuto =
        m.includes('auto') || mi.includes('auto') || (ml === 'auto' && mr === 'auto')

      const el = doc?.querySelector('.card') as HTMLElement | null
      const parent = el?.parentElement
      let centered = false
      if (el && parent) {
        const er = el.getBoundingClientRect()
        const pr = parent.getBoundingClientRect()
        const leftGap = er.left - pr.left
        const rightGap = pr.right - er.right
        centered = Math.abs(leftGap - rightGap) < 4 && leftGap > 10
      }

      return [
        { label: 'Бокові зовнішні відступи обчислюються автоматично', passed: hasAuto },
        { label: 'Блок візуально відцентровано всередині контейнера', passed: centered },
      ]
    },
  },

  // 6. Box-sizing: border-box
  {
    id: 6,
    slug: 'box-sizing-trap',
    title: 'Пастка 240px (box-sizing)',
    category: 'box-sizing',
    difficulty: 'Базовий',
    story:
      'Дві колонки мають width: 50% плюс padding: 20px і border: 4px. Через стандартний content-box кожна колонка виходить ширшою за половину — і друга злітає вниз!',
    task: 'Змініть модель підрахунку розмірів для .col так, щоб padding і border входили в задані 50% ширини, і обидві колонки стали в один рядок.',
    selectorMode: { before: '.col {', after: '}', targetSelector: '.col' },
    initialCode: '  width: 50%;\n  padding: 20px;\n  border: 4px solid #0284c7;\n  ',
    solution: '  width: 50%;\n  padding: 20px;\n  border: 4px solid #0284c7;\n  box-sizing: border-box;',
    hints: [
      'За замовчуванням у цьому рівні стоїть box-sizing: content-box (50% + 40px + 8px > 50%).',
      'Додайте рядок: box-sizing: border-box;',
    ],
    control: 'box-xray',
    liveMetric: (doc) => {
      const cols = doc.querySelectorAll('.col') as NodeListOf<HTMLElement>
      if (cols.length < 2) return ''
      const sameRow = Math.abs(cols[0].getBoundingClientRect().top - cols[1].getBoundingClientRect().top) < 2
      return sameRow ? '✓ В одному рядку' : '✗ Злетіла вниз!'
    },
    html: `
      <div class="sheet">
        <span class="label">Рядок із двох колонок по 50%</span>
        <div class="row">
          <div class="col">Колонка 1 (50%)</div><div class="col">Колонка 2 (50%)</div>
        </div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .col {
        box-sizing: content-box;
        display: inline-block;
        vertical-align: top;
        width: 50%;
        padding: 20px;
        border: 4px solid #0284c7;
        background: #f0f9ff;
        font-weight: 600;
        text-align: center;
      }
    `,
    check: ({ doc, win }) => {
      const cols = doc?.querySelectorAll('.col')
      const st = cols?.[0] && win ? win.getComputedStyle(cols[0]) : null
      let sameRow = false
      if (cols && cols.length === 2) {
        sameRow =
          Math.abs(
            cols[0].getBoundingClientRect().top - cols[1].getBoundingClientRect().top,
          ) < 2
      }
      return [
        { label: 'Padding і border входять у задану ширину', passed: st?.boxSizing === 'border-box' },
        { label: 'Обидві колонки стали в один рядок', passed: sameRow },
      ]
    },
  },

  // 7. Margin Collapse
  {
    id: 7,
    slug: 'margin-collapse',
    title: 'Колапс марджинів',
    category: 'Margin Collapse',
    difficulty: 'Середній',
    story:
      'Верхня картка має margin-bottom: 30px, а нижня margin-top: 20px. Через колапс вертикальних марджинів реальна відстань між ними лише 30px, а не 50px!',
    task: 'Зробіть так, щоб реальний проміжок між .box-a та .box-b становив рівно 50px, враховуючи колапс вертикальних зовнішніх відступів.',
    selectorMode: { before: '.box-a {', after: '}', targetSelector: '.box-a' },
    initialCode: '  margin-bottom: 30px;',
    solution: '  margin-bottom: 50px;',
    hints: [
      'При колапсі двох сусідніх вертикальних марджинів виграє БІЛЬШИЙ із них: max(30px, 20px) = 30px.',
      'Щоб відстань стала 50px, збільште margin-bottom у .box-a до 50px.',
    ],
    control: 'box-xray',
    liveMetric: (doc) => {
      const a = doc.querySelector('.box-a')
      const b = doc.querySelector('.box-b')
      if (!a || !b) return ''
      const gap = Math.round(b.getBoundingClientRect().top - a.getBoundingClientRect().bottom)
      return `Проміжок: ${gap}px`
    },
    html: `
      <div class="sheet">
        <span class="label">Сусідні блоки (ціль: проміжок 50px)</span>
        <div class="box-a">Блок A (margin-bottom)</div>
        <div class="box-b">Блок B (margin-top: 20px)</div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .box-a, .box-b {
        padding: 14px 18px;
        border-radius: 8px;
        font-weight: 600;
      }
      .box-a { background: #e0f2fe; border: 1px solid #38bdf8; margin-bottom: 30px; }
      .box-b { background: #fef3c7; border: 1px solid #f59e0b; margin-top: 20px; }
    `,
    check: ({ doc }) => {
      const a = doc?.querySelector('.box-a')
      const b = doc?.querySelector('.box-b')
      const gap = a && b ? Math.round(b.getBoundingClientRect().top - a.getBoundingClientRect().bottom) : 0
      return [
        { label: 'Реальний проміжок між Блоком A і Блоком B дорівнює 50px', passed: Math.abs(gap - 50) <= 1 },
      ]
    },
  },

  // 8. display: inline-block
  {
    id: 8,
    slug: 'display-inline-block',
    title: 'Впертий <span> (inline-block)',
    category: 'display: inline-block',
    difficulty: 'Середній',
    story:
      'Тег <span> за замовчуванням є inline — тому він ігнорує width: 140px і height: 44px! Щоб бейджі залишалися в одному рядку, але слухалися розмірів, потрібен inline-block.',
    task: 'Змініть тип відображення .badge так, щоб бейджі залишалися в одному рядку, але водночас підпорядковувалися заданим ширині 140px і висоті 44px.',
    selectorMode: { before: '.badge {', after: '}', targetSelector: '.badge' },
    initialCode: '  width: 140px;\n  height: 44px;\n  ',
    solution: '  width: 140px;\n  height: 44px;\n  display: inline-block;',
    hints: [
      'Inline-елементи ігнорують width і height. Блокові переносяться на новий рядок.',
      'Гібрид — display: inline-block;',
    ],
    control: 'box-xray',
    liveMetric: (doc) => {
      const el = doc.querySelector('.badge') as HTMLElement | null
      if (!el) return ''
      return `${Math.round(el.getBoundingClientRect().width)} × ${Math.round(el.getBoundingClientRect().height)}px`
    },
    html: `
      <div class="sheet">
        <span class="label">Два <span>-бейджі в рядку</span>
        <span class="badge">HTML5</span>
        <span class="badge">CSS3</span>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .badge {
        background: #0f172a;
        color: #f8fafc;
        border-radius: 8px;
        text-align: center;
        line-height: 44px;
        font-weight: 700;
        margin-right: 10px;
      }
    `,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.badge')
      const st = el && win ? win.getComputedStyle(el) : null
      const rect = el?.getBoundingClientRect()
      return [
        { label: 'Бейджі стоять в один рядок і приймають розміри', passed: st?.display === 'inline-block' },
        {
          label: 'Бейдж реально має ширину 140px і висоту 44px',
          passed: Boolean(rect && Math.abs(rect.width - 140) < 2 && Math.abs(rect.height - 44) < 2),
        },
      ]
    },
  },

  // 9. display: block
  {
    id: 9,
    slug: 'display-block-nav',
    title: 'Вертикальне меню (display: block)',
    category: 'display: block',
    difficulty: 'Середній',
    story:
      'Посилання <a> є рядковими (inline) і туляться в один рядок. Для бічного меню вони мають ставати одне під одним на всю ширину.',
    task: 'Перетворіть посилання .side-link на блокові елементи, щоб кожне займало окремий рядок, і додайте між ними нижній зовнішній відступ не менше 6px.',
    selectorMode: { before: '.side-link {', after: '}', targetSelector: '.side-link' },
    initialCode: '  ',
    solution: '  display: block;\n  margin-bottom: 8px;',
    hints: [
      'display: block змушує кожне посилання зайняти весь рядок шириною 100%.',
      'Додайте також margin-bottom: 8px;',
    ],
    control: 'box-xray',
    html: `
      <div class="sheet" style="max-width:340px;">
        <span class="label">Бічна навігація</span>
        <nav>
          <a href="#" class="side-link" onclick="return false;">Профіль</a>
          <a href="#" class="side-link" onclick="return false;">Налаштування</a>
          <a href="#" class="side-link" onclick="return false;">Безпека</a>
        </nav>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .side-link {
        padding: 10px 14px;
        background: #f1f5f9;
        color: #0f172a;
        text-decoration: none;
        border-radius: 6px;
        font-weight: 600;
      }
    `,
    check: ({ doc, win }) => {
      const links = doc?.querySelectorAll('.side-link')
      const st = links?.[0] && win ? win.getComputedStyle(links[0]) : null
      const mb = st ? parseFloat(st.marginBottom) : 0
      return [
        { label: 'Кожне посилання займає окремий рядок', passed: st?.display === 'block' },
        { label: 'Між пунктами меню є проміжок від 6px', passed: mb >= 6 },
      ]
    },
  },

  // 10. Overflow
  {
    id: 10,
    slug: 'overflow-control',
    title: 'Контроль переповнення (overflow)',
    category: 'overflow',
    difficulty: 'Середній',
    story:
      'Вміст обох контейнерів виліз за їхні межі! У вікні логів має з’явитися прокрутка, а на картці-банері зайве має бути акуратно обрізане.',
    task: 'Увімкніть прокрутку для вмісту, що виходить за межі .log-box, а в .banner-clip приховайте все, що виступає за краї картки.',
    initialCode: `.log-box {\n  \n}\n\n.banner-clip {\n  \n}`,
    solution: `.log-box {\n  overflow: auto;\n}\n\n.banner-clip {\n  overflow: hidden;\n}`,
    hints: [
      'overflow: auto додає скролбар лише тоді, коли текст не вміщується.',
      'overflow: hidden обрізає все, що виходить за межі блоку (включно з гострими кутами).',
    ],
    control: 'box-xray',
    html: `
      <div class="sheet" style="display:grid;gap:20px;">
        <div>
          <span class="label">Вікно логів (height: 90px)</span>
          <div class="log-box">
            [INFO] Server started on :3000<br/>
            [INFO] Connected to database<br/>
            [WARN] Cache miss for /api/users<br/>
            [INFO] Compiled 42 modules in 180ms<br/>
            [INFO] Ready for incoming requests
          </div>
        </div>
        <div>
          <span class="label">Картка із заокругленням</span>
          <div class="banner-clip">
            <div class="banner-ribbon">НОВИЙ РЕЛІЗ 2.0 — CSS BOX MODEL</div>
          </div>
        </div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .log-box {
        height: 84px;
        padding: 10px 12px;
        background: #0f172a;
        color: #38bdf8;
        font-family: ui-monospace, monospace;
        font-size: 0.8rem;
        line-height: 1.6;
        border-radius: 8px;
      }
      .banner-clip {
        height: 54px;
        border-radius: 14px;
        border: 2px solid #0284c7;
        background: #f0f9ff;
        position: relative;
      }
      .banner-ribbon {
        background: #0284c7;
        color: #fff;
        font-weight: 700;
        font-size: 0.8rem;
        padding: 18px 20px;
        width: 120%;
        margin-left: -10%;
      }
    `,
    check: ({ doc, win }) => {
      const log = doc?.querySelector('.log-box')
      const clip = doc?.querySelector('.banner-clip')
      const logOv = log && win ? win.getComputedStyle(log).overflowY : ''
      const clipOv = clip && win ? win.getComputedStyle(clip).overflow : ''
      return [
        { label: 'У вікні логів з’являється прокрутка', passed: logOv === 'auto' || logOv === 'scroll' },
        { label: 'Зайвий вміст картки акуратно обрізано', passed: clipOv === 'hidden' },
      ]
    },
  },

  // 11. visibility: hidden vs display: none
  {
    id: 11,
    slug: 'visibility-vs-display',
    title: 'Невидимка без зсуву',
    category: 'visibility vs display',
    difficulty: 'Просунутий',
    story:
      'У сітці з 3 кроків потрібно тимчасово сховати Крок 2 так, щоб Крок 3 залишився на своєму місці (не зсунувся вліво). display: none тут зламає позицію!',
    task: 'Зробіть .step-2 невидимим, але так, щоб він залишився в потоці документа і Крок 3 не зсунувся на його місце.',
    selectorMode: { before: '.step-2 {', after: '}', targetSelector: '.step-2' },
    initialCode: '  display: none;',
    solution: '  visibility: hidden;',
    hints: [
      'display: none повністю видаляє елемент із потоку — сусід зсувається на його місце.',
      'Замініть display: none на visibility: hidden;',
    ],
    control: 'box-xray',
    html: `
      <div class="sheet">
        <span class="label">Кроки оформлення (Крок 3 не має зсунутись)</span>
        <div style="display:flex;gap:12px;">
          <div class="step">Крок 1</div>
          <div class="step step-2">Крок 2</div>
          <div class="step step-3">Крок 3</div>
        </div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .step {
        width: 110px;
        padding: 16px;
        border-radius: 8px;
        background: #f0f9ff;
        border: 1px solid #38bdf8;
        text-align: center;
        font-weight: 700;
      }
    `,
    check: ({ doc, win }) => {
      const s2 = doc?.querySelector('.step-2')
      const st = s2 && win ? win.getComputedStyle(s2) : null
      return [
        { label: 'Прихований крок зберігає своє місце в потоці', passed: st?.display !== 'none' },
        { label: 'Крок 2 візуально приховано', passed: st?.visibility === 'hidden' },
      ]
    },
  },

  // 12. Фінальний бос: outline vs border
  {
    id: 12,
    slug: 'outline-focus',
    title: 'Фінальний бос: outline без стрибка',
    category: 'outline / outline-offset',
    difficulty: 'Просунутий',
    story:
      'Якщо додавати фокусній кнопці товстий border, сусідні елементи «підстрибують»! Властивість outline малюється поверх макета і не займає місця в блокові моделі.',
    task: 'Додайте для .focus-btn зовнішній контур товщиною не менше 2px, який не зсуває макет, і відсуньте його від краю кнопки щонайменше на 3px.',
    selectorMode: { before: '.focus-btn {', after: '}', targetSelector: '.focus-btn' },
    initialCode: '  ',
    solution: '  outline: 3px solid #0ea5e9;\n  outline-offset: 4px;',
    hints: [
      'Синтаксис outline такий самий, як у border: outline: 3px solid #0ea5e9;',
      'Щоб контур не прилипав до кнопки, додайте outline-offset: 4px;',
    ],
    control: 'box-xray',
    html: `
      <div class="sheet" style="display:flex;gap:14px;justify-content:center;align-items:center;">
        <button class="plain-btn" type="button">Скасувати</button>
        <button class="focus-btn" type="button">Підтвердити (Focus)</button>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .plain-btn, .focus-btn {
        padding: 12px 22px;
        border-radius: 8px;
        border: none;
        font-size: 0.92rem;
        font-weight: 600;
        cursor: pointer;
      }
      .plain-btn { background: #e7e5e4; color: #292524; }
      .focus-btn { background: #1c1917; color: #faf8f5; }
    `,
    check: ({ doc, win }) => {
      const btn = doc?.querySelector('.focus-btn')
      const st = btn && win ? win.getComputedStyle(btn) : null
      const ow = st ? parseFloat(st.outlineWidth) : 0
      const oo = st ? parseFloat(st.outlineOffset) : 0
      return [
        { label: 'Додано зовнішній контур від 2px без зсуву', passed: ow >= 2 && st?.outlineStyle !== 'none' },
        { label: 'Контур відсунуто від краю кнопки (≥ 3px)', passed: oo >= 3 },
      ]
    },
  },

  // 13. Асиметричний border-radius (чат-бабл)
  {
    id: 13,
    slug: 'asymmetric-radius',
    title: 'Чат-бабл (4 кути)',
    category: 'border-radius (4 values)',
    difficulty: 'Базовий',
    story:
      'border-radius приймає 4 окремі значення за годинниковою стрілкою: верхній-лівий, верхній-правий, нижній-правий, нижній-лівий.',
    task: 'Оформіть .bubble як повідомлення месенджера: три кути округлі (16px–20px), а нижній-лівий гострий (2px–4px).',
    selectorMode: { before: '.bubble {', after: '}', targetSelector: '.bubble' },
    initialCode: '  ',
    solution: '  border-radius: 18px 18px 18px 4px;',
    hints: [
      'Порядок: top-left, top-right, bottom-right, bottom-left.',
      'Наприклад: border-radius: 18px 18px 18px 4px;',
    ],
    control: 'box-xray',
    html: `
      <div class="sheet">
        <span class="label">Повідомлення у чаті</span>
        <div class="bubble">Привіт! Подивись на мій нижній лівий кутик.</div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .bubble {
        display: inline-block;
        padding: 14px 18px;
        background: #0284c7;
        color: #ffffff;
        font-weight: 500;
      }
    `,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.bubble')
      const st = el && win ? win.getComputedStyle(el) : null
      const tl = st ? parseFloat(st.borderTopLeftRadius) : 0
      const tr = st ? parseFloat(st.borderTopRightRadius) : 0
      const br = st ? parseFloat(st.borderBottomRightRadius) : 0
      const bl = st ? parseFloat(st.borderBottomLeftRadius) : 0
      return [
        { label: 'Три кути заокруглені (≥ 14px)', passed: tl >= 14 && tr >= 14 && br >= 14 },
        { label: 'Нижній-лівий кут гострий (≤ 6px)', passed: bl <= 6 },
      ]
    },
  },

  // 14. Еліптичні кути через /
  {
    id: 14,
    slug: 'elliptical-radius',
    title: 'Органічна форма (/)',
    category: 'border-radius /',
    difficulty: 'Середній',
    story:
      'Символ «/» у border-radius розділяє горизонтальні та вертикальні радіуси, дозволяючи створювати органічні «blob»-форми.',
    task: 'Надайте блоку .blob органічної форми за допомогою еліптичного заокруглення кутів, розділивши горизонтальні й вертикальні радіуси слешем «/».',
    selectorMode: { before: '.blob {', after: '}', targetSelector: '.blob' },
    initialCode: '  ',
    solution: '  border-radius: 60% 40% 55% 45% / 45% 60% 40% 55%;',
    hints: [
      'Синтаксис: border-radius: <горизонтальні> / <вертикальні>;',
      'Наприклад: border-radius: 60% 40% 55% 45% / 45% 60% 40% 55%;',
    ],
    control: 'box-xray',
    html: `
      <div class="sheet" style="display:flex;justify-content:center;">
        <div class="blob">Blob</div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .blob {
        width: 150px;
        height: 150px;
        background: linear-gradient(135deg, #0ea5e9, #6366f1);
        color: #fff;
        display: flex;
        align-items: center;
        justify-content: center;
        font-weight: 800;
      }
    `,
    check: ({ getProp }) => {
      const raw = (getProp('.blob', 'border-radius') || '').trim()
      return [
        { label: 'Горизонтальні й вертикальні радіуси задано окремо', passed: raw.includes('/') && raw.split('/').length === 2 },
      ]
    },
  },

  // 15. min-width та max-width
  {
    id: 15,
    slug: 'min-max-width',
    title: 'Коридор ширини (min/max)',
    category: 'min-width / max-width',
    difficulty: 'Базовий',
    story:
      'Модальне вікно має розтягуватися на 80% екрана, але ніколи не ставати вужчим за 280px і ширшим за 480px.',
    task: 'Обмежте ширину .modal-box так, щоб вона займала 80% контейнера, але ніколи не ставала вужчою за 280px і ширшою за 480px.',
    selectorMode: { before: '.modal-box {', after: '}', targetSelector: '.modal-box' },
    initialCode: '  width: 80%;\n  ',
    solution: '  width: 80%;\n  min-width: 280px;\n  max-width: 480px;',
    hints: [
      'Додайте min-width: 280px; та max-width: 480px;',
    ],
    control: 'box-xray',
    html: `
      <div class="sheet">
        <span class="label">Модальне вікно</span>
        <div class="modal-box">Безпечна ширина від 280px до 480px</div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .modal-box {
        margin: 0 auto;
        padding: 20px;
        background: #f0f9ff;
        border: 2px solid #0284c7;
        border-radius: 10px;
        text-align: center;
        font-weight: 600;
      }
    `,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.modal-box')
      const st = el && win ? win.getComputedStyle(el) : null
      return [
        { label: 'Мінімальна ширина обмежена 280px', passed: st?.minWidth === '280px' },
        { label: 'Максимальна ширина обмежена 480px', passed: st?.maxWidth === '480px' },
      ]
    },
  },

  // 16. Пастка фіксованої висоти (height vs min-height)
  {
    id: 16,
    slug: 'min-height-fix',
    title: 'Пастка фіксованого height',
    category: 'min-height',
    difficulty: 'Середній',
    story:
      'Картці задали жорстку висоту height: 70px — і коли тексту стало більше, він вивалився за межі рамки! Замініть height на min-height.',
    task: 'Приберіть жорстко зафіксовану висоту в .safe-card і задайте мінімальну висоту (від 70px), щоб блок вільно розтягувався під увесь текст.',
    selectorMode: { before: '.safe-card {', after: '}', targetSelector: '.safe-card' },
    initialCode: '  height: 70px;',
    solution: '  min-height: 70px;',
    hints: [
      'Видаліть фіксований height і напишіть min-height: 70px;',
    ],
    control: 'box-xray',
    html: `
      <div class="sheet">
        <span class="label">Картка з довгим текстом</span>
        <div class="safe-card">
          Фіксована висота у пікселях майже завжди ламається, коли контент стає довшим або змінюється шрифт. Використовуйте min-height, щоб блок міг рости!
        </div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .safe-card {
        padding: 16px;
        background: #f0f9ff;
        border: 2px solid #0284c7;
        border-radius: 10px;
        line-height: 1.55;
      }
    `,
    check: ({ getProp, doc }) => {
      const noFixedH = !getProp('.safe-card', 'height') || getProp('.safe-card', 'height') === 'auto'
      const hasMinH = Boolean(getProp('.safe-card', 'min-height'))
      const el = doc?.querySelector('.safe-card') as HTMLElement | null
      const noOverflow = el ? el.scrollHeight <= el.clientHeight + 2 : false
      return [
        { label: 'Замість фіксованої висоти задано мінімальну', passed: noFixedH && hasMinH },
        { label: 'Текст повністю вміщується всередині картки', passed: noOverflow },
      ]
    },
  },

  // 17. Негативний margin (перекриття)
  {
    id: 17,
    slug: 'negative-margin',
    title: 'Негативний margin',
    category: 'negative margin',
    difficulty: 'Середній',
    story:
      'На відміну від padding, margin може бути від’ємним! Це популярний прийом для накладання аватарів або підняття картки поверх банера.',
    task: 'Підніміть .overlap-card поверх синього банера за допомогою від’ємного верхнього зовнішнього відступу в межах від -20px до -50px.',
    selectorMode: { before: '.overlap-card {', after: '}', targetSelector: '.overlap-card' },
    initialCode: '  ',
    solution: '  margin-top: -32px;',
    hints: [
      'Використайте від’ємне значення, наприклад margin-top: -32px;',
    ],
    control: 'box-xray',
    html: `
      <div class="sheet" style="padding:0;overflow:hidden;">
        <div class="hero-strip">Банер профілю</div>
        <div class="overlap-card">Картка, що перекриває банер</div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .hero-strip {
        height: 110px;
        background: linear-gradient(135deg, #0284c7, #1d4ed8);
        color: #fff;
        padding: 20px;
        font-weight: 700;
      }
      .overlap-card {
        margin: 0 24px 24px;
        padding: 20px;
        background: #ffffff;
        border: 1px solid #cbd5e1;
        border-radius: 10px;
        box-shadow: 0 10px 25px rgba(15, 23, 42, 0.12);
        font-weight: 600;
        position: relative;
      }
    `,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.overlap-card')
      const mt = el && win ? parseFloat(win.getComputedStyle(el).marginTop) : 0
      return [
        { label: 'Картка піднята поверх банера (на 20–50px)', passed: mt <= -20 && mt >= -50 },
      ]
    },
  },

  // 18. Колапс марджинів «батько-дитина»
  {
    id: 18,
    slug: 'parent-child-collapse',
    title: 'Колапс батько-дитина',
    category: 'Margin Collapse',
    difficulty: 'Просунутий',
    story:
      'У дочірнього <h3> стоїть margin-top: 32px, але замість того щоб відсунутись усередині сірої коробки .wrapper, він «виштовхує» всю коробку вниз!',
    task: 'Зупиніть колапс вертикальних відступів на контейнері .wrapper так, щоб заголовок відступав усередині синього блоку, а сам блок прилягав до верхнього краю.',
    selectorMode: { before: '.wrapper {', after: '}', targetSelector: '.wrapper' },
    initialCode: '  background: #e0f2fe;\n  ',
    solution: '  background: #e0f2fe;\n  display: flow-root;',
    hints: [
      'Колапс батько-дитина зникає, якщо у батька є padding, border, overflow: hidden або сучасний display: flow-root;',
    ],
    control: 'box-xray',
    html: `
      <div class="sheet" style="padding:0;background:#f8fafc;">
        <div class="wrapper">
          <h3 style="margin:32px 0 16px;padding:0 16px;">Я маю відступати ВСЕРЕДИНІ синього блоку</h3>
        </div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .wrapper {
        background: #e0f2fe;
      }
    `,
    check: ({ doc }) => {
      const sheet = doc?.querySelector('.sheet')
      const wrap = doc?.querySelector('.wrapper')
      const noLeak =
        sheet && wrap
          ? Math.abs(wrap.getBoundingClientRect().top - sheet.getBoundingClientRect().top) < 3
          : false
      return [
        { label: 'Синій .wrapper прилягає до верхнього краю (колапс зупинено)', passed: noLeak },
      ]
    },
  },
]
