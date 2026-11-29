import { PAPER_BASE, type QuestLevel } from './useCssQuestEngine'

export const SIZING_LEVELS: QuestLevel[] = [
  // 1. Відсотки проти фіксованих px
  {
    id: 1,
    slug: 'percent-vs-px',
    title: 'Гнучка ширина (%)',
    category: '% vs px',
    difficulty: 'Базовий',
    story:
      'Картка має фіксовану ширину 620px — на вузькому екрані вона виходить за межі контейнера. Потягніть повзунок ширини екрана праворуч, щоб побачити проблему!',
    task: 'Замініть фіксовану ширину .box на гнучку у відсотках від батьківського контейнера (у межах 50%–100%).',
    selectorMode: { before: '.box {', after: '}', targetSelector: '.box' },
    initialCode: '  width: 620px;',
    solution: '  width: 85%;',
    hints: [
      'Відсотки рахуються від ширини батьківського контейнера.',
      'Напишіть width: 85%; (будь-яке значення від 60% до 100%).',
    ],
    control: 'viewport-width',
    liveMetric: (doc) => {
      const el = doc.querySelector('.box')
      return el ? `.box = ${Math.round(el.getBoundingClientRect().width)}px` : ''
    },
    html: `
      <div class="sheet">
        <span class="label">Адаптивна картка</span>
        <div class="box">Гнучкий блок, що підлаштовується під батька</div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .box {
        padding: 18px;
        background: #ecfdf5;
        border: 2px solid #10b981;
        border-radius: 10px;
        font-weight: 600;
        color: #065f46;
      }
    `,
    check: ({ getProp }) => {
      const val = (getProp('.box', 'width') || '').trim()
      const isPct = /^\d+(\.\d+)?%$/.test(val)
      const num = parseFloat(val)
      return [
        { label: 'Ширина задана у відсотках від батька', passed: isPct },
        { label: 'Значення у діапазоні 50% – 100%', passed: isPct && num >= 50 && num <= 100 },
      ]
    },
  },

  // 2. Еластичні відступи в em
  {
    id: 2,
    slug: 'em-button-padding',
    title: 'Еластичні відступи (em)',
    category: 'em',
    difficulty: 'Базовий',
    story:
      'У нас є маленька і велика кнопка. Якщо задати padding в em, відступи автоматично масштабуватимуться разом із font-size кожної кнопки!',
    task: 'Задайте для .btn внутрішні відступи в одиницях em, щоб вони пропорційно масштабувалися від розміру шрифту кожної кнопки.',
    selectorMode: { before: '.btn {', after: '}', targetSelector: '.btn' },
    initialCode: '  padding: 6px 10px;',
    solution: '  padding: 0.6em 1.2em;',
    hints: [
      'Для padding та margin всередині компонента одиниця em береться від font-size самого елемента.',
      'Наприклад: padding: 0.6em 1.2em;',
    ],
    html: `
      <div class="sheet" style="display:flex;align-items:center;gap:14px;flex-wrap:wrap;">
        <button class="btn sm" type="button">Мала (12px)</button>
        <button class="btn md" type="button">Звичайна (16px)</button>
        <button class="btn lg" type="button">Велика (24px)</button>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .btn {
        background: #1c1917;
        color: #faf8f5;
        border: none;
        border-radius: 0.5em;
        font-weight: 600;
        cursor: pointer;
      }
      .sm { font-size: 12px; }
      .md { font-size: 16px; }
      .lg { font-size: 24px; }
    `,
    check: ({ getProp }) => {
      const val = (getProp('.btn', 'padding') || '').trim()
      const hasEm = /\d*\.?\d+em\b/i.test(val) && !/rem/i.test(val) && !/px/i.test(val)
      return [
        { label: 'Відступи масштабуються від розміру шрифту кнопки', passed: hasEm },
      ]
    },
  },

  // 3. ch та lh
  {
    id: 3,
    slug: 'ch-and-lh',
    title: 'Символи (ch) та рядки (lh)',
    category: 'ch / lh',
    difficulty: 'Базовий',
    story:
      'Одиниця ch дорівнює ширині символу «0», а сучасна одиниця lh дорівнює висоті одного рядка тексту (line-height). Разом вони створюють ідеальний ритм статті.',
    task: 'Для .note-p обмежте максимальну ширину в межах 45–75 символів (одиниця ch) та задайте нижній зовнішній відступ в одиницях висоти рядка (lh).',
    selectorMode: { before: '.note-p {', after: '}', targetSelector: '.note-p' },
    initialCode: '  ',
    solution: '  max-width: 60ch;\n  margin-bottom: 1lh;',
    hints: [
      'max-width: 60ch; обмежує довжину рядка ~60 символами.',
      'margin-bottom: 1lh; створює відступ рівно в один рядок тексту.',
    ],
    html: `
      <div class="sheet">
        <span class="label">Ритм у ch та lh</span>
        <p class="note-p">Перший абзац тексту, ширина якого має бути комфортною для читання, а відступ знизу дорівнювати висоті одного рядка.</p>
        <p class="note-p">Другий абзац автоматично підтримує вертикальний ритм сторінки.</p>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .note-p {
        margin: 0;
        font-size: 1rem;
        line-height: 1.6;
        color: #292524;
      }
    `,
    check: ({ getProp }) => {
      const mw = (getProp('.note-p', 'max-width') || '').trim()
      const mb = (getProp('.note-p', 'margin-bottom') || '').trim()
      const mwOk = /^\d+(\.\d+)?ch$/i.test(mw) && parseFloat(mw) >= 45 && parseFloat(mw) <= 75
      const mbOk = /^\d*\.?\d+r?lh$/i.test(mb)
      return [
        { label: 'Максимальна ширина колонки — 45–75 символів', passed: mwOk },
        { label: 'Нижній відступ прив’язаний до висоти рядка', passed: mbOk },
      ]
    },
  },

  // 4. dvh vs vh (Мобільний адрес-бар)
  {
    id: 4,
    slug: 'dvh-mobile',
    title: 'Мобільний адрес-бар (dvh)',
    category: 'dvh / svh',
    difficulty: 'Середній',
    story:
      'На смартфонах 100vh ігнорує висоту адресного рядка браузера, тому нижня кнопка «Почати» ховається за краєм екрана! Поклікайте кнопку «Адрес-бар» на прев’ю.',
    task: 'Замініть застарілу одиницю висоти екрана в .mobile-hero на сучасну динамічну або малу висоту viewport (100dvh чи 100svh), щоб секція не ховалася за мобільним адрес-баром.',
    selectorMode: { before: '.mobile-hero {', after: '}', targetSelector: '.mobile-hero' },
    initialCode: '  min-height: 100vh;',
    solution: '  min-height: 100dvh;',
    hints: [
      'dvh (Dynamic Viewport Height) динамічно враховує появу/зникнення адрес-бару.',
      'Напишіть min-height: 100dvh; (або 100svh).',
    ],
    control: 'mobile-bar',
    html: `
      <div class="phone-frame">
        <div class="sim-mobile-bar">kostyl.dev/app</div>
        <div class="phone-viewport">
          <div class="mobile-hero">
            <div style="font-weight:800;font-size:1.25rem;">Мобільний Hero</div>
            <div class="hero-cta">Кнопка внизу екрана</div>
          </div>
        </div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .phone-frame {
        width: 280px;
        height: 420px;
        border: 8px solid #1c1917;
        border-radius: 28px;
        overflow: hidden;
        background: #fff;
        display: flex;
        flex-direction: column;
      }
      .sim-mobile-bar {
        background: #292524;
        color: #d6d3d1;
        font-size: 12px;
        display: flex;
        align-items: center;
        justify-content: center;
        flex-shrink: 0;
        overflow: hidden;
        transition: height 0.25s ease, opacity 0.2s ease;
      }
      .phone-viewport {
        flex: 1;
        overflow: hidden;
        position: relative;
      }
      .mobile-hero {
        padding: 20px;
        background: linear-gradient(135deg, #ecfdf5, #d1fae5);
        display: flex;
        flex-direction: column;
        justify-content: space-between;
        height: var(--sim-vh-height, 420px);
      }
      .hero-cta {
        background: #059669;
        color: #fff;
        padding: 10px;
        border-radius: 8px;
        text-align: center;
        font-weight: 700;
        font-size: 0.85rem;
      }
    `,
    check: ({ getProp, doc }) => {
      const val = (getProp('.mobile-hero', 'min-height') || getProp('.mobile-hero', 'height') || '').trim().toLowerCase()
      const usesModern = val === '100dvh' || val === '100svh'
      // Візуальна синхронізація висоти у симуляторі
      const hero = doc?.querySelector('.mobile-hero') as HTMLElement | null
      if (hero) {
        hero.style.height = usesModern ? 'var(--sim-dvh-height, 352px)' : 'var(--sim-vh-height, 420px)'
      }
      return [
        { label: 'Висота враховує мобільний адресний рядок', passed: usesModern },
      ]
    },
  },

  // 5. min-content
  {
    id: 5,
    slug: 'min-content',
    title: 'Мінімум без втрат (min-content)',
    category: 'min-content',
    difficulty: 'Середній',
    story:
      'Підпис до фотографії має стиснутися до ширини найдовшого слова, не обрізаючи жодної літери.',
    task: 'Стисніть ширину .caption до мінімального розміру його вмісту (ширини найдовшого слова) за допомогою відповідного ключового слова.',
    selectorMode: { before: '.caption {', after: '}', targetSelector: '.caption' },
    initialCode: '  ',
    solution: '  width: min-content;',
    hints: [
      'Ключове слово min-content стискає блок до ширини найширшого неподільного елемента (слова).',
      'Напишіть: width: min-content;',
    ],
    html: `
      <div class="sheet">
        <span class="label">Підпис із min-content</span>
        <div class="caption">Архітектура сучасного веб-інтерфейсу</div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .caption {
        padding: 14px 16px;
        background: #ecfdf5;
        border: 2px solid #10b981;
        border-radius: 8px;
        font-weight: 600;
        line-height: 1.45;
      }
    `,
    check: ({ getProp }) => [
      {
        label: 'Блок стиснуто до ширини найдовшого слова',
        passed: (getProp('.caption', 'width') || '').trim().toLowerCase() === 'min-content',
      },
    ],
  },

  // 6. max-content
  {
    id: 6,
    slug: 'max-content',
    title: 'Без переносів (max-content)',
    category: 'max-content',
    difficulty: 'Середній',
    story:
      'У вузькій бічній колонці бейдж статусу розірвало на два рядки. Ключове слово max-content розгорне його рівно по всій довжині тексту без переносів.',
    task: 'Розгорніть ширину .status-tag рівно по всій довжині його тексту без переносів рядків, використавши ключове слово максимального вмісту.',
    selectorMode: { before: '.status-tag {', after: '}', targetSelector: '.status-tag' },
    initialCode: '  ',
    solution: '  width: max-content;',
    hints: ['Напишіть: width: max-content;'],
    html: `
      <div class="sheet" style="max-width:220px;">
        <span class="label">Вузький контейнер</span>
        <div class="status-tag">● Онлайн зараз</div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .status-tag {
        padding: 6px 12px;
        background: #065f46;
        color: #ecfdf5;
        border-radius: 99px;
        font-size: 0.85rem;
        font-weight: 600;
      }
    `,
    check: ({ getProp }) => [
      {
        label: 'Ширина розгорнута по всій довжині тексту',
        passed: (getProp('.status-tag', 'width') || '').trim().toLowerCase() === 'max-content',
      },
    ],
  },

  // 7. fit-content
  {
    id: 7,
    slug: 'fit-content',
    title: 'Розумна обгортка (fit-content)',
    category: 'fit-content',
    difficulty: 'Середній',
    story:
      'Блоковий елемент <div> розтягнувся на 100% ширини, хоча тексту в ньому зовсім мало. fit-content облягає короткий текст, але чемно переносить довгий, якщо не вистачає місця.',
    task: 'Задайте для .chat-bubble адаптивну ширину по вмісту так, щоб коротке повідомлення стискалося під текст, а довге коректно переносилося в межах контейнера.',
    selectorMode: { before: '.chat-bubble {', after: '}', targetSelector: '.chat-bubble' },
    initialCode: '  ',
    solution: '  width: fit-content;',
    hints: ['Використовуйте width: fit-content;'],
    html: `
      <div class="sheet" style="display:flex;flex-direction:column;gap:10px;">
        <span class="label">Повідомлення чату</span>
        <div class="chat-bubble">Привіт!</div>
        <div class="chat-bubble">Як справи з CSS-розмірами? Сьогодні розбираємо fit-content та intrinsic sizing.</div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .chat-bubble {
        padding: 10px 14px;
        background: #d1fae5;
        color: #064e3b;
        border-radius: 12px;
        font-size: 0.92rem;
        line-height: 1.5;
      }
    `,
    check: ({ getProp }) => {
      const w = (getProp('.chat-bubble', 'width') || '').trim().toLowerCase()
      return [
        { label: 'Ширина облягає короткий текст і переносить довгий', passed: w.startsWith('fit-content') },
      ]
    },
  },

  // 8. calc()
  {
    id: 8,
    slug: 'calc-layout',
    title: 'Арифметика одиниць (calc)',
    category: 'calc()',
    difficulty: 'Середній',
    story:
      'Сайдбар має фіксовану ширину 160px, а основна панель має займати рівно всю решту ширини контейнера, незалежно від розміру екрана.',
    task: 'Зробіть так, щоб ширина .content динамічно обчислювалась як уся ширина контейнера (100%) мінус 160px сайдбару.',
    selectorMode: { before: '.content {', after: '}', targetSelector: '.content' },
    initialCode: '  width: 300px;',
    solution: '  width: calc(100% - 160px);',
    hints: [
      'У calc() навколо знаків + і - обов’язково мають бути пробіли!',
      'Напишіть: width: calc(100% - 160px);',
    ],
    control: 'viewport-width',
    html: `
      <div class="sheet" style="padding:16px;">
        <span class="label">Макет: sidebar (160px) + content</span>
        <div style="display:flex;">
          <aside class="sidebar">Sidebar<br/>160px</aside>
          <div class="content">Основний контент</div>
        </div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .sidebar {
        width: 160px;
        flex-shrink: 0;
        padding: 18px;
        background: #1c1917;
        color: #faf8f5;
        border-radius: 8px 0 0 8px;
        font-weight: 600;
      }
      .content {
        padding: 18px;
        background: #ecfdf5;
        border: 1px solid #10b981;
        border-radius: 0 8px 8px 0;
        font-weight: 600;
      }
    `,
    check: ({ getProp }) => {
      const val = (getProp('.content', 'width') || '').trim().toLowerCase()
      const ok = /^calc\(\s*100%\s+-\s+160px\s*\)$/.test(val)
      return [
        { label: 'Ширина динамічно віднімає 160px від контейнера', passed: ok },
      ]
    },
  },

  // 9. min() — Fluid Container
  {
    id: 9,
    slug: 'min-fluid-container',
    title: 'Fluid-контейнер через min()',
    category: 'min()',
    difficulty: 'Просунутий',
    story:
      'Замість двох рядків width: 90%; max-width: 560px; сучасний CSS дозволяє записати це однією функцією min().',
    task: 'Замініть пару width і max-width у .container на одну математичну CSS-функцію, яка обере менше значення між відсотками (наприклад, 90%) та фіксованим лімітом у пікселях, і приберіть зайвий max-width.',
    selectorMode: { before: '.container {', after: '}', targetSelector: '.container' },
    initialCode: '  width: 90%;\n  max-width: 560px;\n  margin: 0 auto;',
    solution: '  width: min(90%, 560px);\n  margin-inline: auto;',
    hints: [
      'min(90%, 560px) бере менше з двох значень: на вузькому екрані 90%, на широкому — не більше 560px.',
      'Замініть width і max-width на один рядок: width: min(90%, 560px);',
    ],
    control: 'viewport-width',
    liveMetric: (doc) => {
      const el = doc.querySelector('.container')
      return el ? `.container = ${Math.round(el.getBoundingClientRect().width)}px` : ''
    },
    html: `
      <div class="sheet" style="padding:18px;">
        <span class="label">Сучасний контейнер в 1 рядок</span>
        <div class="container">Fluid Container — потягніть повзунок ширини екрана!</div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .container {
        padding: 20px;
        background: #ecfdf5;
        border: 2px solid #059669;
        border-radius: 10px;
        text-align: center;
        font-weight: 600;
      }
    `,
    check: ({ getProp }) => {
      const w = (getProp('.container', 'width') || '').trim().toLowerCase()
      const hasMin = /^min\(\s*\d+%\s*,\s*\d+px\s*\)$/.test(w) || /^min\(\s*\d+px\s*,\s*\d+%\s*\)$/.test(w)
      const noMaxW = !getProp('.container', 'max-width')
      return [
        { label: 'Ширина обмежена однією функцією (%, px)', passed: hasMin },
        { label: 'Прибрано зайве окреме обмеження ширини', passed: noMaxW },
      ]
    },
  },

  // 10. aspect-ratio
  {
    id: 10,
    slug: 'aspect-ratio',
    title: 'Ідеальні пропорції (aspect-ratio)',
    category: 'aspect-ratio',
    difficulty: 'Середній',
    story:
      'Раніше для відеоплеєра 16:9 доводилося використовувати хак із padding-bottom: 56.25%. Тепер достатньо однієї властивості aspect-ratio.',
    task: 'Задайте для .video-box співвідношення 16 / 9, а для .thumb — ідеальний квадрат 1 / 1.',
    initialCode: `.video-box {\n  \n}\n\n.thumb {\n  \n}`,
    solution: `.video-box {\n  aspect-ratio: 16 / 9;\n}\n\n.thumb {\n  aspect-ratio: 1 / 1;\n}`,
    hints: [
      'Синтаксис: aspect-ratio: 16 / 9; та aspect-ratio: 1 / 1; (або просто 1).',
    ],
    html: `
      <div class="sheet" style="display:flex;gap:16px;align-items:flex-start;">
        <div class="video-box">▶ Відео 16:9</div>
        <div class="thumb">1:1</div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .video-box {
        width: 240px;
        background: #0f172a;
        color: #f8fafc;
        border-radius: 10px;
        display: flex;
        align-items: center;
        justify-content: center;
        font-weight: 700;
      }
      .thumb {
        width: 110px;
        background: #10b981;
        color: #052e16;
        border-radius: 10px;
        display: flex;
        align-items: center;
        justify-content: center;
        font-weight: 800;
      }
    `,
    check: ({ doc }) => {
      const v = doc?.querySelector('.video-box')?.getBoundingClientRect()
      const t = doc?.querySelector('.thumb')?.getBoundingClientRect()
      const vOk = Boolean(v && v.height > 0 && Math.abs(v.width / v.height - 16 / 9) < 0.08)
      const tOk = Boolean(t && t.height > 0 && Math.abs(t.width / t.height - 1) < 0.05)
      return [
        { label: '.video-box має пропорцію 16 / 9', passed: vOk },
        { label: '.thumb має пропорцію 1 / 1 (квадрат)', passed: tOk },
      ]
    },
  },

  // 11. Container Query Units (cqw)
  {
    id: 11,
    slug: 'container-units-cqw',
    title: 'Контейнерні одиниці (cqw)',
    category: 'container-type / cqw',
    difficulty: 'Просунутий',
    story:
      'Одиниця vw залежить від ширини всього вікна. Але якщо картка стоїть у вузькому сайдбарі, її заголовок має масштабуватися від ширини САМОЇ картки — через cqw! Потягніть повзунок ширини картки праворуч.',
    task: 'Зробіть .sim-resizable-container контейнером для відстеження ширини (inline-size), а розмір шрифту .cq-title задайте в контейнерних одиницях (cqw або cqi).',
    initialCode: `.sim-resizable-container {\n  \n}\n\n.cq-title {\n  \n}`,
    solution: `.sim-resizable-container {\n  container-type: inline-size;\n}\n\n.cq-title {\n  font-size: clamp(1.1rem, 6cqw, 2.2rem);\n}`,
    hints: [
      'Без container-type: inline-size на батькові одиниця cqw не знатиме, від чого рахуватися.',
      'Для .cq-title використайте 6cqw або clamp(1.1rem, 6cqw, 2.2rem).',
    ],
    control: 'container-width',
    liveMetric: (doc, win) => {
      const h = doc.querySelector('.cq-title')
      return h ? `title = ${Math.round(parseFloat(win.getComputedStyle(h).fontSize))}px` : ''
    },
    html: `
      <div class="sim-resizable-container sheet">
        <span class="label">Компонент-контейнер</span>
        <h2 class="cq-title">Адаптуюсь до картки</h2>
        <p style="margin:0;color:#57534e;line-height:1.5;">Змінюйте повзунок ширини картки — заголовок реагує саме на розмір контейнера.</p>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .sim-resizable-container {
        max-width: 100%;
      }
      .cq-title {
        margin: 0 0 8px;
        font-family: Georgia, serif;
        line-height: 1.2;
      }
    `,
    check: ({ getProp }) => {
      const ct = (getProp('.sim-resizable-container', 'container-type') || '').trim().toLowerCase()
      const fs = (getProp('.cq-title', 'font-size') || '').trim().toLowerCase()
      return [
        { label: 'Картка відстежує власну ширину як контейнер', passed: ct === 'inline-size' },
        { label: 'Шрифт заголовка масштабується від ширини картки', passed: /cq[wi]/i.test(fs) },
      ]
    },
  },

  // 12. Фінальний бос: Логічні властивості + fr
  {
    id: 12,
    slug: 'logical-and-fr',
    title: 'Фінальний бос: Логічні властивості + fr',
    category: 'inline-size / fr',
    difficulty: 'Просунутий',
    story:
      'Сучасна інтернаціональна верстка використовує логічні властивості (inline-size, margin-inline) замість width/margin-left, а CSS Grid ділить простір на дробові частини fr.',
    task: 'Для .grid-card задайте ширину через логічну властивість уздовж рядка, відцентруйте блок логічними боковими відступами та поділіть колонки сітки у пропорції 1 до 2 (в одиницях fr).',
    selectorMode: { before: '.grid-card {', after: '}', targetSelector: '.grid-card' },
    initialCode: '  display: grid;\n  gap: 16px;\n  ',
    solution:
      '  display: grid;\n  gap: 16px;\n  inline-size: min(100%, 560px);\n  margin-inline: auto;\n  grid-template-columns: 1fr 2fr;',
    hints: [
      'inline-size — це логічний аналог width, margin-inline: auto центрує блок по осі рядка.',
      'grid-template-columns: 1fr 2fr; ділить сітку у співвідношенні 1 до 2.',
    ],
    control: 'viewport-width',
    html: `
      <div class="sheet" style="padding:18px;">
        <span class="label">Логічна Grid-картка</span>
        <div class="grid-card">
          <div class="pane pane-1">1fr<br/>Меню</div>
          <div class="pane pane-2">2fr<br/>Основна область контенту</div>
        </div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .pane {
        padding: 18px;
        border-radius: 8px;
        font-weight: 600;
      }
      .pane-1 { background: #1c1917; color: #faf8f5; }
      .pane-2 { background: #ecfdf5; border: 1px solid #10b981; color: #064e3b; }
    `,
    check: ({ getProp }) => {
      const is = (getProp('.grid-card', 'inline-size') || '').trim()
      const mi = (getProp('.grid-card', 'margin-inline') || '').trim().toLowerCase()
      const cols = (getProp('.grid-card', 'grid-template-columns') || '').trim().toLowerCase()
      return [
        { label: 'Ширину задано логічною властивістю уздовж рядка', passed: Boolean(is) },
        { label: 'Блок відцентровано логічними боковими відступами', passed: mi === 'auto' },
        { label: 'Колонки сітки поділено у пропорції 1 до 2', passed: /\b1fr\s+2fr\b/.test(cols) },
      ]
    },
  },

  // 13. max() — мінімальний поріг ширини
  {
    id: 13,
    slug: 'max-function',
    title: 'Нижній поріг через max()',
    category: 'max()',
    difficulty: 'Середній',
    story:
      'На відміну від min(), функція max() обирає БІЛЬШЕ значення — тобто гарантує, що елемент ніколи не стане меншим за певний поріг.',
    task: 'Задайте для .cta-box ширину за допомогою математичної функції, яка обирає більше значення між відсотками (наприклад, 50%) та мінімальним порогом у пікселях (наприклад, 260px).',
    selectorMode: { before: '.cta-box {', after: '}', targetSelector: '.cta-box' },
    initialCode: '  width: 50%;',
    solution: '  width: max(50%, 260px);',
    hints: [
      'Синтаксис: width: max(50%, 260px);',
    ],
    control: 'viewport-width',
    liveMetric: (doc) => {
      const el = doc.querySelector('.cta-box')
      return el ? `width = ${Math.round(el.getBoundingClientRect().width)}px` : ''
    },
    html: `
      <div class="sheet">
        <span class="label">Захист від надмірного стискання</span>
        <div class="cta-box">Кнопка max(50%, 260px)</div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .cta-box {
        margin: 0 auto;
        padding: 14px 18px;
        background: #065f46;
        color: #ecfdf5;
        border-radius: 6px;
        text-align: center;
        font-weight: 700;
      }
    `,
    check: ({ getProp }) => {
      const w = (getProp('.cta-box', 'width') || '').trim().toLowerCase()
      return [
        { label: 'Ширина має нижній поріг однією функцією', passed: /^max\(\s*(\d+%\s*,\s*\d+px|\d+px\s*,\s*\d+%)\s*\)$/.test(w) },
      ]
    },
  },

  // 14. clamp() для адаптивного padding
  {
    id: 14,
    slug: 'clamp-padding',
    title: 'Адаптивний padding через clamp()',
    category: 'clamp()',
    difficulty: 'Середній',
    story:
      'clamp() працює не лише для font-size! Її чудово застосовувати для внутрішніх відступів секцій, щоб на телефоні поля були компактні, а на десктопі — просторі.',
    task: 'Задайте для .section-card адаптивні внутрішні відступи за допомогою функції обмеження діапазону з гнучким середнім значенням у vw.',
    selectorMode: { before: '.section-card {', after: '}', targetSelector: '.section-card' },
    initialCode: '  padding: 16px;',
    solution: '  padding: clamp(1rem, 5vw, 3rem);',
    hints: [
      'Синтаксис: padding: clamp(1rem, 5vw, 3rem);',
    ],
    control: 'viewport-width',
    liveMetric: (doc, win) => {
      const el = doc.querySelector('.section-card')
      return el ? `padding = ${win.getComputedStyle(el).paddingTop}` : ''
    },
    html: `
      <div class="section-card">
        <h3 style="margin:0 0 8px;">Адаптивна секція</h3>
        <p style="margin:0;color:#475569;">Потягніть повзунок екрана — відступи змінюються плавно без @media.</p>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .section-card {
        width: 100%;
        background: #ffffff;
        border: 2px solid #10b981;
        border-radius: 8px;
      }
    `,
    check: ({ getProp }) => {
      const p = (getProp('.section-card', 'padding') || '').trim().toLowerCase()
      return [
        { label: 'Відступи плавно змінюються в заданих межах', passed: /^clamp\(.*vw.*\)$/.test(p) },
      ]
    },
  },

  // 15. Функція fit-content(value)
  {
    id: 15,
    slug: 'fit-content-fn',
    title: 'Обмежений fit-content(260px)',
    category: 'fit-content()',
    difficulty: 'Просунутий',
    story:
      'Окрім ключового слова fit-content, у CSS існує функція fit-content(ліміт), яка дозволяє задати максимальну межу прямо всередині дужок.',
    task: 'Поділіть сітку .tag-grid на дві колонки: перша має стискатися по вмісту з максимальним лімітом у пікселях (наприклад, 220px) через функцію fit-content(), а друга займати всю решту простору (1fr).',
    selectorMode: { before: '.tag-grid {', after: '}', targetSelector: '.tag-grid' },
    initialCode: '  display: grid;\n  gap: 12px;\n  ',
    solution: '  display: grid;\n  gap: 12px;\n  grid-template-columns: fit-content(220px) 1fr;',
    hints: [
      'Напишіть: grid-template-columns: fit-content(220px) 1fr;',
    ],
    html: `
      <div class="sheet">
        <span class="label">Grid із fit-content()</span>
        <div class="tag-grid">
          <div class="col-a">Фільтр категорій</div>
          <div class="col-b">Основний список результатів (1fr)</div>
        </div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .col-a { padding: 14px; background: #1c1917; color: #fff; border-radius: 6px; font-weight: 600; }
      .col-b { padding: 14px; background: #ecfdf5; border: 1px solid #10b981; border-radius: 6px; font-weight: 600; }
    `,
    check: ({ getProp }) => {
      const cols = (getProp('.tag-grid', 'grid-template-columns') || '').trim().toLowerCase()
      return [
        { label: 'Перша колонка обмежена по вмісту, друга — решта', passed: /fit-content\(\s*\d+px\s*\)/.test(cols) && cols.includes('1fr') },
      ]
    },
  },

  // 16. Viewport width (vw)
  {
    id: 16,
    slug: 'viewport-vw',
    title: 'Ширина від екрана (vw)',
    category: 'vw',
    difficulty: 'Базовий',
    story:
      '1vw дорівнює 1% ширини вікна браузера (viewport). На відміну від %, vw не залежить від батьківського контейнера.',
    task: 'Задайте ширину .vw-bar відносно ширини вікна браузера (в одиницях vw) у межах від 50vw до 90vw.',
    selectorMode: { before: '.vw-bar {', after: '}', targetSelector: '.vw-bar' },
    initialCode: '  ',
    solution: '  width: 70vw;',
    hints: [
      'Напишіть width: 70vw; і потягніть повзунок ширини екрана праворуч.',
    ],
    control: 'viewport-width',
    liveMetric: (doc) => {
      const el = doc.querySelector('.vw-bar')
      return el ? `.vw-bar = ${Math.round(el.getBoundingClientRect().width)}px` : ''
    },
    html: `
      <div class="vw-bar">Ширина у vw</div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .vw-bar {
        padding: 18px;
        background: #059669;
        color: #ffffff;
        border-radius: 8px;
        text-align: center;
        font-weight: 700;
      }
    `,
    check: ({ getProp }) => {
      const w = (getProp('.vw-bar', 'width') || '').trim().toLowerCase()
      const num = parseFloat(w)
      return [
        { label: 'Ширина становить 50–90% від вікна браузера', passed: /^\d+(\.\d+)?vw$/.test(w) && num >= 50 && num <= 90 },
      ]
    },
  },

  // 17. Пастка height: 100%
  {
    id: 17,
    slug: 'height-percent-trap',
    title: 'Чому height: 100% не працює?',
    category: 'height: 100%',
    difficulty: 'Середній',
    story:
      'У .child вже стоїть height: 100%, але блок лишився низьким! Бо height у відсотках працює ТІЛЬКИ тоді, коли батьківський .parent має явно задану висоту.',
    task: 'Задайте для батьківського контейнера .parent явну висоту (від 200px), щоб дочірній .child зміг розтягнутися на 100% його висоти.',
    initialCode: `.parent {\n  /* Задайте явну висоту */\n  \n}\n\n.child {\n  height: 100%;\n}`,
    solution: `.parent {\n  height: 220px;\n}\n\n.child {\n  height: 100%;\n}`,
    hints: [
      'Додайте height: 220px; у правило .parent.',
    ],
    html: `
      <div class="sheet">
        <span class="label">Батько + дитина (height: 100%)</span>
        <div class="parent">
          <div class="child">Тепер я займаю 100% висоти батька!</div>
        </div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .parent {
        border: 2px dashed #94a3b8;
        border-radius: 8px;
        padding: 10px;
      }
      .child {
        background: #d1fae5;
        border: 2px solid #10b981;
        border-radius: 6px;
        display: flex;
        align-items: center;
        justify-content: center;
        font-weight: 700;
        color: #065f46;
        padding: 12px;
      }
    `,
    check: ({ doc }) => {
      const ch = doc?.querySelector('.child')
      const h = ch ? ch.getBoundingClientRect().height : 0
      return [
        { label: '.child розтягнувся на висоту ≥ 160px', passed: h >= 160 },
      ]
    },
  },

  // 18. Логічні відступи padding-inline / padding-block
  {
    id: 18,
    slug: 'logical-padding',
    title: 'Логічні відступи (inline / block)',
    category: 'padding-inline / block',
    difficulty: 'Просунутий',
    story:
      'Замість padding-left/right і padding-top/bottom сучасний CSS пропонує логічні padding-inline (вздовж рядка) та padding-block (поперек рядка).',
    task: 'Задайте для .pill-btn логічні внутрішні відступи: уздовж рядка не менше 20px та поперек рядка не менше 10px.',
    selectorMode: { before: '.pill-btn {', after: '}', targetSelector: '.pill-btn' },
    initialCode: '  ',
    solution: '  padding-inline: 28px;\n  padding-block: 14px;',
    hints: [
      'padding-inline відповідає за горизонтальні відступи (у LTR/RTL), padding-block — за вертикальні.',
      'Наприклад: padding-inline: 28px; padding-block: 14px;',
    ],
    html: `
      <div class="sheet" style="text-align:center;">
        <button class="pill-btn" type="button">Логічна кнопка</button>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .pill-btn {
        background: #059669;
        color: #ffffff;
        border: none;
        border-radius: 8px;
        font-weight: 700;
        font-size: 0.95rem;
        cursor: pointer;
      }
    `,
    check: ({ getProp, doc, win }) => {
      const hasInline = Boolean(getProp('.pill-btn', 'padding-inline'))
      const hasBlock = Boolean(getProp('.pill-btn', 'padding-block'))
      const el = doc?.querySelector('.pill-btn')
      const st = el && win ? win.getComputedStyle(el) : null
      const pl = st ? parseFloat(st.paddingLeft) : 0
      const pt = st ? parseFloat(st.paddingTop) : 0
      return [
        { label: 'Логічний відступ уздовж рядка ≥ 20px', passed: hasInline && pl >= 20 },
        { label: 'Логічний відступ поперек рядка ≥ 10px', passed: hasBlock && pt >= 10 },
      ]
    },
  },
]
