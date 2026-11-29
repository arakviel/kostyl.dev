export interface CheckCriterion {
  label: string
  passed: boolean
}

export interface CheckContext {
  rawCss: string
  doc: Document | null
  win: Window | null
  getProp: (selector: string | null, prop: string) => string | null
  getAllProps: (prop: string) => string[]
}

export interface TypographyLevel {
  id: number
  slug: string
  title: string
  category: string
  difficulty: 'Базовий' | 'Середній' | 'Просунутий'
  story: string
  task: string
  /** Якщо задано — студент редагує декларації всередині одного селектора */
  selectorMode?: {
    before: string
    after: string
    targetSelector: string
  }
  /** Початковий код у редакторі */
  initialCode: string
  /** Еталонне рішення (для прев'ю еталону та підказки) */
  solution: string
  /** Покрокові підказки */
  hints: string[]
  /** HTML-розмітка сцени */
  html: string
  /** Базові стилі сцени (ізольовані в iframe) */
  baseCss: string
  /** Спеціальний інтерактивний контролер на прев'ю */
  control?: 'root-font-size' | 'viewport-width'
  /** Перевірка рішення */
  check: (ctx: CheckContext) => CheckCriterion[]
}

/**
 * Видаляє CSS-коментарі для чистого парсингу
 */
export function stripCssComments(css: string): string {
  return css.replace(/\/\*[\s\S]*?\*\//g, '')
}

/**
 * Парсить декларації з простого CSS (або всередині конкретного селектора)
 */
export function createCssInspector(rawCss: string, targetSelector?: string) {
  const clean = stripCssComments(rawCss)

  // Якщо selectorMode — обгортаємо у блок
  const fullCss = targetSelector ? `${targetSelector} {\n${clean}\n}` : clean

  const blocks: Array<{ selector: string; props: Map<string, string> }> = []
  const blockRegex = /([^{}]+)\{([^{}]*)\}/g
  let match: RegExpExecArray | null

  while ((match = blockRegex.exec(fullCss)) !== null) {
    const selector = match[1].trim().replace(/\s+/g, ' ')
    const body = match[2]
    const props = new Map<string, string>()

    for (const decl of body.split(';')) {
      const colonIdx = decl.indexOf(':')
      if (colonIdx === -1) continue
      const key = decl.slice(0, colonIdx).trim().toLowerCase()
      const val = decl.slice(colonIdx + 1).trim().replace(/!important/gi, '').trim()
      if (key && val) {
        props.set(key, val)
      }
    }
    blocks.push({ selector, props })
  }

  function getProp(selector: string | null, prop: string): string | null {
    const p = prop.toLowerCase()
    if (!selector) {
      // Повертаємо останнє входження властивості у будь-якому блоці
      for (let i = blocks.length - 1; i >= 0; i--) {
        if (blocks[i].props.has(p)) {
          return blocks[i].props.get(p) ?? null
        }
      }
      return null
    }
    const normTarget = selector.trim().replace(/\s+/g, ' ')
    for (let i = blocks.length - 1; i >= 0; i--) {
      const sels = blocks[i].selector.split(',').map((s) => s.trim())
      if (sels.includes(normTarget) && blocks[i].props.has(p)) {
        return blocks[i].props.get(p) ?? null
      }
    }
    return null
  }

  function getAllProps(prop: string): string[] {
    const p = prop.toLowerCase()
    const res: string[] = []
    for (const b of blocks) {
      const v = b.props.get(p)
      if (v) res.push(v)
    }
    return res
  }

  return { getProp, getAllProps }
}

const PAPER_BASE = `
  *, *::before, *::after { box-sizing: border-box; }
  html { font-size: var(--sim-root-size, 16px); }
  body {
    margin: 0;
    padding: 28px;
    font-family: system-ui, -apple-system, 'Segoe UI', Roboto, sans-serif;
    color: #1c1917;
    background: #faf8f5;
    min-height: 100vh;
    display: flex;
    align-items: center;
    justify-content: center;
    transition: font-size 0.2s ease;
  }
  .sheet {
    width: 100%;
    max-width: 680px;
    background: #ffffff;
    border: 1px solid #e7e2da;
    border-radius: 12px;
    padding: 32px;
    box-shadow: 0 10px 30px rgba(28, 25, 23, 0.06);
  }
  .label {
    font-family: ui-monospace, SFMono-Regular, Menlo, monospace;
    font-size: 11px;
    text-transform: uppercase;
    letter-spacing: 0.08em;
    color: #a8a29e;
    margin-bottom: 12px;
    display: block;
  }
`

export const TYPOGRAPHY_LEVELS: TypographyLevel[] = [
  // =========================================================================
  // РІВЕНЬ 1: font-family (Стек шрифтів)
  // =========================================================================
  {
    id: 1,
    slug: 'font-stack',
    title: 'Стек шрифтів',
    category: 'font-family',
    difficulty: 'Базовий',
    story:
      'У редакційній статті цитата та фрагмент коду зараз виглядають однаково — стандартним шрифтом без засічок. Хороша типографіка розділяє ролі тексту через гарнітури.',
    task:
      'Для .quote задайте стек шрифтів із засічками (мінімум один конкретний шрифт і родове сімейство serif у кінці), а для .snippet — моноширинний стек із родовим сімейством monospace у кінці.',
    initialCode: `.quote {\n  /* Задайте шрифт із засічками (serif) */\n  \n}\n\n.snippet {\n  /* Задайте моноширинний шрифт (monospace) */\n  \n}`,
    solution: `.quote {\n  font-family: Georgia, 'Times New Roman', serif;\n}\n\n.snippet {\n  font-family: 'Fira Code', Consolas, monospace;\n}`,
    hints: [
      'Використовуйте властивість font-family: перелічіть 1–2 конкретні шрифти через кому, а останнім вкажіть родове сімейство.',
      'Для цитати родове сімейство — serif, для коду — monospace.',
      "Приклад: font-family: Georgia, serif; та font-family: Consolas, monospace;",
    ],
    html: `
      <div class="sheet">
        <span class="label">Редакційна картка</span>
        <blockquote class="quote">
          «Типографіка — це голос тексту. Вона визначає, чи захоче читач залишитись на сторінці довше 10 секунд.»
        </blockquote>
        <div class="snippet">const leading = 1.6; // вертикальний ритм</div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .quote {
        margin: 0 0 20px;
        padding: 16px 20px;
        border-left: 3px solid #d97706;
        background: #fffbeb;
        font-size: 1.2rem;
        line-height: 1.55;
        color: #292524;
      }
      .snippet {
        padding: 12px 16px;
        background: #1c1917;
        color: #f5f5f4;
        border-radius: 8px;
        font-size: 0.95rem;
      }
    `,
    check: ({ getProp }) => {
      const qFont = getProp('.quote', 'font-family') || ''
      const sFont = getProp('.snippet', 'font-family') || ''
      const qParts = qFont.split(',').map((s) => s.trim().toLowerCase()).filter(Boolean)
      const sParts = sFont.split(',').map((s) => s.trim().toLowerCase()).filter(Boolean)

      return [
        {
          label: '.quote має стек із родовим сімейством serif у кінці',
          passed: qParts.length >= 2 && qParts[qParts.length - 1] === 'serif',
        },
        {
          label: '.snippet має стек із родовим сімейством monospace у кінці',
          passed: sParts.length >= 2 && sParts[sParts.length - 1] === 'monospace',
        },
      ]
    },
  },

  // =========================================================================
  // РІВЕНЬ 2: font-weight & font-style
  // =========================================================================
  {
    id: 2,
    slug: 'weight-and-style',
    title: 'Вага та курсив',
    category: 'font-weight / font-style',
    difficulty: 'Базовий',
    story:
      'Заголовок картки зливається з основним текстом, бо має звичайну вагу 400, а підпис автора не виділяється курсивом.',
    task:
      'Зробіть заголовок .headline жирним (вага від 700), а підпис автора .author оформіть курсивом.',
    initialCode: `.headline {\n  \n}\n\n.author {\n  \n}`,
    solution: `.headline {\n  font-weight: 700;\n}\n\n.author {\n  font-style: italic;\n}`,
    hints: [
      'Для жирності використовуйте font-weight (700, 800 або bold).',
      'Для курсиву використовуйте font-style: italic.',
    ],
    html: `
      <div class="sheet">
        <span class="label">Анонс матеріалу</span>
        <div class="headline">Чому 95% веб-дизайну — це типографіка</div>
        <p class="excerpt">
          Навіть найсильніший зміст втрачає переконливість, якщо візуальна ієрархія не підказує оку, з чого почати читання.
        </p>
        <div class="author">— Олена Коваленко, арт-директорка</div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .headline {
        font-size: 1.65rem;
        font-weight: 400;
        line-height: 1.25;
        margin-bottom: 12px;
        color: #1c1917;
      }
      .excerpt {
        margin: 0 0 16px;
        font-size: 1rem;
        line-height: 1.6;
        color: #57534e;
      }
      .author {
        font-size: 0.95rem;
        color: #78716c;
      }
    `,
    check: ({ getProp, doc, win }) => {
      const hEl = doc?.querySelector('.headline')
      const aEl = doc?.querySelector('.author')
      const hWeight = hEl && win ? parseInt(win.getComputedStyle(hEl).fontWeight, 10) : 0
      const aStyle = aEl && win ? win.getComputedStyle(aEl).fontStyle : ''
      const rawWeight = getProp('.headline', 'font-weight')

      return [
        {
          label: '.headline має жирну вагу (≥ 700 або bold)',
          passed: Boolean(rawWeight) && hWeight >= 700,
        },
        {
          label: '.author має курсив (font-style: italic)',
          passed: aStyle === 'italic',
        },
      ]
    },
  },

  // =========================================================================
  // РІВЕНЬ 3: Пастка em → rem
  // =========================================================================
  {
    id: 3,
    slug: 'rem-vs-em',
    title: 'Пастка каскаду em → rem',
    category: 'font-size (rem)',
    difficulty: 'Базовий',
    story:
      'Розробник задав вкладеним рівням коментарів font-size: 1.35em. Через каскадування третій рівень роздуло до гігантських розмірів! Спробуйте також перемкнути базовий шрифт браузера на прев’ю (16px / 20px), щоб побачити, чому px тут теж не підійде.',
    task:
      'Переведіть розмір шрифту .comment-level у відносні одиниці від кореневого елемента (у діапазоні 0.875–1.25), щоб усі рівні вкладеності мали однаковий розмір і масштабувалися з налаштуваннями браузера.',
    selectorMode: {
      before: '.comment-level {',
      after: '}',
      targetSelector: '.comment-level',
    },
    initialCode: '  font-size: 1.35em;',
    solution: '  font-size: 1rem;',
    hints: [
      'em множиться на розмір батька на кожному рівні вкладеності (1.35 × 1.35 × 1.35).',
      'rem завжди рахується від кореневого <html>, тому не каскадується і поважає налаштування доступності користувача.',
      'Замініть значення на font-size: 1rem; (або 1.125rem).',
    ],
    control: 'root-font-size',
    html: `
      <div class="sheet">
        <span class="label">Вкладені коментарі</span>
        <div class="comment-level">
          Рівень 1: Зручна дискусія
          <div class="comment-level">
            Рівень 2: Відповідь на коментар
            <div class="comment-level">
              Рівень 3: Чому я такий величезний?!
            </div>
          </div>
        </div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .comment-level {
        padding: 10px 14px;
        margin-top: 8px;
        border-left: 3px solid #d97706;
        background: rgba(217, 119, 6, 0.06);
        border-radius: 0 8px 8px 0;
        line-height: 1.4;
      }
    `,
    check: ({ getProp, doc, win }) => {
      const val = (getProp('.comment-level', 'font-size') || '').trim()
      const isRem = /^\d*\.?\d+rem$/i.test(val)
      const num = parseFloat(val)
      const levels = doc?.querySelectorAll('.comment-level')
      let sameSize = false
      if (levels && levels.length === 3 && win) {
        const s0 = parseFloat(win.getComputedStyle(levels[0]).fontSize)
        const s2 = parseFloat(win.getComputedStyle(levels[2]).fontSize)
        sameSize = Math.abs(s0 - s2) < 0.5
      }

      return [
        {
          label: 'Використано відносну одиницю rem (не px і не em)',
          passed: isRem,
        },
        {
          label: 'Розмір у комфортному діапазоні (0.875rem – 1.25rem)',
          passed: isRem && num >= 0.875 && num <= 1.25,
        },
        {
          label: 'Усі 3 рівні вкладеності мають однаковий обчислений розмір',
          passed: sameSize,
        },
      ]
    },
  },

  // =========================================================================
  // РІВЕНЬ 4: Вертикальний ритм (line-height)
  // =========================================================================
  {
    id: 4,
    slug: 'line-height',
    title: 'Вертикальний ритм',
    category: 'line-height',
    difficulty: 'Базовий',
    story:
      'Рядки цього абзацу злиплися через line-height: 1 — око губиться при переході на наступний рядок. У сучасному CSS міжрядковий інтервал задають безрозмірним числом, щоб він коректно наслідувався.',
    task:
      'Задайте для .article-text безрозмірний міжрядковий інтервал (число без одиниць виміру) у комфортному діапазоні від 1.5 до 1.75.',
    selectorMode: {
      before: '.article-text {',
      after: '}',
      targetSelector: '.article-text',
    },
    initialCode: '  line-height: 1;',
    solution: '  line-height: 1.6;',
    hints: [
      'Оптимальний міжрядковий інтервал для основного тексту на екрані — 1.5–1.7.',
      'Не пишіть px, em чи % — використовуйте чисте число, наприклад line-height: 1.6;',
    ],
    html: `
      <div class="sheet">
        <span class="label">Основний текст статті</span>
        <p class="article-text">
          Коли ми читаємо абзац тексту, наше око має легко перескакувати з кінця одного рядка на початок наступного. Якщо інтервал занадто тісний — рядки зливаються у суцільну пляму, і ми губимося. Правильний вертикальний ритм дає тексту «повітря» та знімає напругу з очей навіть під час довгого читання.
        </p>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .article-text {
        margin: 0;
        font-size: 1.05rem;
        color: #292524;
        line-height: 1;
      }
    `,
    check: ({ getProp }) => {
      const val = (getProp('.article-text', 'line-height') || '').trim()
      const isUnitless = /^\d+(\.\d+)?$/.test(val)
      const num = parseFloat(val)

      return [
        {
          label: 'Задано безрозмірне число (без px, em, %)',
          passed: isUnitless,
        },
        {
          label: 'Значення у комфортному діапазоні 1.5 – 1.75',
          passed: isUnitless && num >= 1.5 && num <= 1.75,
        },
      ]
    },
  },

  // =========================================================================
  // РІВЕНЬ 5: Оптимальна довжина рядка (ch)
  // =========================================================================
  {
    id: 5,
    slug: 'measure-ch',
    title: 'Довжина рядка у ch',
    category: 'Одиниця ch',
    difficulty: 'Базовий',
    story:
      'Занадто довгий рядок змушує читача водити очима з краю в край. Типографічний стандарт для веб-статей — 50–75 символів у рядку, і CSS має для цього спеціальну одиницю ch (ширина символу «0»).',
    task:
      'Обмежте максимальну ширину текстової колонки .prose в одиницях ширини символу (ch) у межах від 50 до 75.',
    selectorMode: {
      before: '.prose {',
      after: '}',
      targetSelector: '.prose',
    },
    initialCode: '  ',
    solution: '  max-width: 65ch;',
    hints: [
      'Використовуйте властивість max-width замість фіксованого width, щоб блок лишався адаптивним.',
      'Одиниця ch вимірює ширину в символах. Приклад: max-width: 65ch;',
    ],
    html: `
      <div class="sheet wide-sheet">
        <span class="label">Широкий контейнер (820px)</span>
        <p class="prose">
          Дослідження читабельності доводять, що людське око найкраще сприймає текстові колонки шириною від п’ятдесяти до сімдесяти п’яти символів. Коли рядок тягнеться на всю ширину великого монітора, читач втрачає фокус і часто перечитує той самий рядок двічі.
        </p>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .wide-sheet {
        max-width: 820px;
      }
      .prose {
        margin: 0;
        font-size: 1rem;
        line-height: 1.65;
        color: #292524;
        padding: 16px;
        background: #fafaf9;
        border: 1px dashed #d6d3d1;
        border-radius: 8px;
      }
    `,
    check: ({ getProp }) => {
      const val = (getProp('.prose', 'max-width') || '').trim()
      const isCh = /^\d+(\.\d+)?ch$/i.test(val)
      const num = parseFloat(val)

      return [
        {
          label: 'Використано max-width в одиницях ch',
          passed: isCh,
        },
        {
          label: 'Оптимальна ширина колонки (50ch – 75ch)',
          passed: isCh && num >= 50 && num <= 75,
        },
      ]
    },
  },

  // =========================================================================
  // РІВЕНЬ 6: Вирівнювання тексту (text-align)
  // =========================================================================
  {
    id: 6,
    slug: 'text-align',
    title: 'Композиція та вирівнювання',
    category: 'text-align',
    difficulty: 'Базовий',
    story:
      'У картці події заголовок загубився біля лівого краю, а дата внизу має бути акуратно притиснута до правого краю.',
    task:
      'Вирівняйте .hero-title по центру, а .event-date — по правому краю.',
    initialCode: `.hero-title {\n  \n}\n\n.event-date {\n  \n}`,
    solution: `.hero-title {\n  text-align: center;\n}\n\n.event-date {\n  text-align: right;\n}`,
    hints: [
      'Властивість text-align керує горизонтальним вирівнюванням тексту всередині блоку.',
      'Для .hero-title вкажіть text-align: center;, а для .event-date — text-align: right; (або end).',
    ],
    html: `
      <div class="sheet">
        <span class="label">Афіша події</span>
        <h2 class="hero-title">Тиждень Веб-Типографіки</h2>
        <p class="hero-desc">Практичний воркшоп із верстки читабельних інтерфейсів, шкал шрифтів та сучасного CSS.</p>
        <div class="event-date">Київ · 14 листопада, 18:30</div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .hero-title {
        margin: 0 0 12px;
        font-size: 1.75rem;
        font-weight: 800;
        color: #1c1917;
      }
      .hero-desc {
        margin: 0 0 24px;
        line-height: 1.6;
        color: #57534e;
      }
      .event-date {
        padding-top: 12px;
        border-top: 1px solid #e7e2da;
        font-size: 0.9rem;
        font-weight: 600;
        color: #b45309;
      }
    `,
    check: ({ doc, win }) => {
      const hEl = doc?.querySelector('.hero-title')
      const dEl = doc?.querySelector('.event-date')
      const hAlign = hEl && win ? win.getComputedStyle(hEl).textAlign : ''
      const dAlign = dEl && win ? win.getComputedStyle(dEl).textAlign : ''

      return [
        {
          label: '.hero-title вирівняно по центру (center)',
          passed: hAlign === 'center',
        },
        {
          label: '.event-date вирівняно по правому краю (right / end)',
          passed: dAlign === 'right' || dAlign === 'end',
        },
      ]
    },
  },

  // =========================================================================
  // РІВЕНЬ 7: Мікротипографіка КАПСУ (text-transform + letter-spacing)
  // =========================================================================
  {
    id: 7,
    slug: 'uppercase-tracking',
    title: 'Мікротипографіка КАПСУ',
    category: 'text-transform / letter-spacing',
    difficulty: 'Середній',
    story:
      'Золоте правило мікротипографіки: ніколи не пишіть КАПСОМ в HTML (це шкодить скрінрідерам), робіть це через CSS. І великим літерам завжди потрібен додатковий трекінг (letter-spacing), щоб вертикальні штрихи не зливались.',
    task:
      'Переведіть текст кнопки .cta-btn у верхній регістр через CSS та додайте додатний міжлітерний інтервал (від ~0.8px або 0.05em).',
    selectorMode: {
      before: '.cta-btn {',
      after: '}',
      targetSelector: '.cta-btn',
    },
    initialCode: '  ',
    solution: '  text-transform: uppercase;\n  letter-spacing: 0.08em;',
    hints: [
      'Для перетворення регістру використовуйте text-transform: uppercase;',
      'Для розрідження літер додайте додатне значення letter-spacing, наприклад 0.08em (або від 0.05em до 0.2em / 1px–3px).',
    ],
    html: `
      <div class="sheet" style="text-align: center;">
        <span class="label">Компонент кнопки</span>
        <button class="cta-btn" type="button">Читати далі</button>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .cta-btn {
        background: #1c1917;
        color: #faf8f5;
        border: none;
        padding: 14px 28px;
        border-radius: 8px;
        font-size: 0.9rem;
        font-weight: 600;
        cursor: pointer;
      }
    `,
    check: ({ doc, win }) => {
      const btn = doc?.querySelector('.cta-btn')
      if (!btn || !win) {
        return [
          { label: 'text-transform: uppercase', passed: false },
          { label: 'Додатний letter-spacing (≥ 0.8px)', passed: false },
        ]
      }
      const st = win.getComputedStyle(btn)
      const lsPx = st.letterSpacing === 'normal' ? 0 : parseFloat(st.letterSpacing)

      return [
        {
          label: 'Текст переведено у верхній регістр (text-transform: uppercase)',
          passed: st.textTransform === 'uppercase',
        },
        {
          label: 'Додано додатний трекінг (letter-spacing ≥ 0.05em / ~0.8px)',
          passed: !Number.isNaN(lsPx) && lsPx >= 0.7 && lsPx <= 6,
        },
      ]
    },
  },

  // =========================================================================
  // РІВЕНЬ 8: Сучасне підкреслення (text-decoration + offset)
  // =========================================================================
  {
    id: 8,
    slug: 'modern-underline',
    title: 'Ідеальне посилання',
    category: 'text-decoration',
    difficulty: 'Середній',
    story:
      'Стандартне браузерне підкреслення прилипає впритул до літер і перекреслює нижні виносні елементи («р», «у», «д»). Сучасний CSS дозволяє зробити його охайним і виразним.',
    task:
      'Для посилання .fancy-link зробіть лінію підкреслення товстішою (від 2px), відсуньте її вниз від тексту (від 3px) та задайте окремий колір підкреслення.',
    selectorMode: {
      before: '.fancy-link {',
      after: '}',
      targetSelector: '.fancy-link',
    },
    initialCode: '  text-decoration: underline;\n  ',
    solution:
      '  text-decoration: underline;\n  text-decoration-color: #d97706;\n  text-decoration-thickness: 2px;\n  text-underline-offset: 4px;',
    hints: [
      'Використовуйте три властивості: text-decoration-color, text-decoration-thickness та text-underline-offset.',
      'Наприклад: text-decoration-color: #d97706; text-decoration-thickness: 2px; text-underline-offset: 4px;',
    ],
    html: `
      <div class="sheet">
        <span class="label">Редакційне посилання</span>
        <p class="p-text">
          Детальніше про правила верстки читайте у
          <a href="#" class="fancy-link" onclick="return false;">посібнику з веб-типографіки</a>
          для розробників.
        </p>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .p-text {
        margin: 0;
        font-size: 1.2rem;
        line-height: 1.7;
        color: #292524;
      }
      .fancy-link {
        color: #1c1917;
        font-weight: 600;
        text-decoration: underline;
      }
    `,
    check: ({ getProp, doc, win }) => {
      const a = doc?.querySelector('.fancy-link')
      const st = a && win ? win.getComputedStyle(a) : null
      const offsetVal = st ? parseFloat(st.textUnderlineOffset) : 0
      const thickVal = st ? parseFloat(st.textDecorationThickness) : 0
      const hasColor = Boolean(
        getProp('.fancy-link', 'text-decoration-color') ||
          (getProp('.fancy-link', 'text-decoration') || '').match(/#|rgb|hsl|[a-z]{3,}/i)?.[0] !== 'underline',
      )
      const colorChanged =
        Boolean(getProp('.fancy-link', 'text-decoration-color')) ||
        (st ? st.textDecorationColor !== st.color : false)

      return [
        {
          label: 'Задано товщину лінії (text-decoration-thickness ≥ 2px)',
          passed: !Number.isNaN(thickVal) && thickVal >= 2,
        },
        {
          label: 'Лінію відсунуто від тексту (text-underline-offset ≥ 3px)',
          passed: !Number.isNaN(offsetVal) && offsetVal >= 3,
        },
        {
          label: 'Задано окремий колір підкреслення (text-decoration-color)',
          passed: hasColor && colorChanged,
        },
      ]
    },
  },

  // =========================================================================
  // РІВЕНЬ 9: Однорядкова трикрапка (text-overflow: ellipsis)
  // =========================================================================
  {
    id: 9,
    slug: 'single-line-ellipsis',
    title: 'Однорядкова трикрапка',
    category: 'text-overflow',
    difficulty: 'Середній',
    story:
      'Заголовок картки товару занадто довгий і розтягує її по висоті. Щоб обрізати текст в один рядок із трикрапкою «…», три CSS-властивості мають спрацювати разом — без будь-якої з них трюк не запрацює.',
    task:
      'Додайте три обов’язкові властивості для .card-title: забороніть перенос рядка, сховайте переповнення та увімкніть трикрапку.',
    selectorMode: {
      before: '.card-title {',
      after: '}',
      targetSelector: '.card-title',
    },
    initialCode: '  ',
    solution: '  white-space: nowrap;\n  overflow: hidden;\n  text-overflow: ellipsis;',
    hints: [
      'Потрібна зв’язка з трьох властивостей: white-space, overflow та text-overflow.',
      'Значення: white-space: nowrap; overflow: hidden; text-overflow: ellipsis;',
    ],
    html: `
      <div class="sheet" style="max-width: 380px;">
        <span class="label">Картка товару (320px)</span>
        <div class="product-card">
          <div class="card-title">Механічна клавіатура з гарячою заміною перемикачів та підсвіткою RGB</div>
          <div class="card-price">3 490 ₴</div>
        </div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .product-card {
        width: 300px;
        padding: 16px;
        border: 1px solid #e7e2da;
        border-radius: 10px;
        background: #fafaf9;
      }
      .card-title {
        font-size: 1.05rem;
        font-weight: 700;
        color: #1c1917;
        margin-bottom: 8px;
      }
      .card-price {
        font-size: 0.95rem;
        font-weight: 600;
        color: #b45309;
      }
    `,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.card-title')
      const st = el && win ? win.getComputedStyle(el) : null
      return [
        {
          label: 'Заборонено перенос рядка (white-space: nowrap)',
          passed: st?.whiteSpace === 'nowrap',
        },
        {
          label: 'Приховано переповнення (overflow: hidden)',
          passed: st?.overflow === 'hidden' || st?.overflowX === 'hidden',
        },
        {
          label: 'Увімкнено трикрапку (text-overflow: ellipsis)',
          passed: st?.textOverflow === 'ellipsis',
        },
      ]
    },
  },

  // =========================================================================
  // РІВЕНЬ 10: Багаторядкова трикрапка (-webkit-line-clamp)
  // =========================================================================
  {
    id: 10,
    slug: 'multi-line-clamp',
    title: 'Багаторядкова трикрапка',
    category: '-webkit-line-clamp',
    difficulty: 'Середній',
    story:
      'Опис новини в картці займає аж 6 рядків і руйнує сітку. Нам потрібно акуратно обрізати абзац рівно після 3-го рядка з трикрапкою.',
    task:
      'Обмежте текст абзацу .card-excerpt рівно 3 рядками з трикрапкою в кінці, використавши класичну комбінацію властивостей для багаторядкового обрізання.',
    selectorMode: {
      before: '.card-excerpt {',
      after: '}',
      targetSelector: '.card-excerpt',
    },
    initialCode: '  ',
    solution:
      '  display: -webkit-box;\n  -webkit-line-clamp: 3;\n  -webkit-box-orient: vertical;\n  overflow: hidden;',
    hints: [
      'Для багаторядкового обрізання потрібні 4 властивості: display: -webkit-box, -webkit-box-orient: vertical, -webkit-line-clamp: 3 та overflow: hidden.',
      'Перевірте, що вказано саме число 3 для -webkit-line-clamp.',
    ],
    html: `
      <div class="sheet" style="max-width: 400px;">
        <span class="label">Картка новини</span>
        <article class="news-card">
          <h3 class="news-title">Новий стандарт веб-шрифтів</h3>
          <p class="card-excerpt">
            Сучасні варіативні шрифти дозволяють замінити шість окремих файлів на один компактний woff2, зберігаючи плавне керування жирністю, шириною та оптичним розміром літер. Це суттєво прискорює завантаження сторінок і відкриває нові можливості для адаптивної типографіки на будь-яких екранах.
          </p>
        </article>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .news-card {
        width: 310px;
        padding: 18px;
        border: 1px solid #e7e2da;
        border-radius: 10px;
        background: #fafaf9;
      }
      .news-title {
        margin: 0 0 8px;
        font-size: 1.1rem;
        font-weight: 700;
      }
      .card-excerpt {
        margin: 0;
        font-size: 0.92rem;
        line-height: 1.55;
        color: #57534e;
      }
    `,
    check: ({ getProp, doc, win }) => {
      const el = doc?.querySelector('.card-excerpt')
      const st = el && win ? win.getComputedStyle(el) : null
      const displayVal = (getProp('.card-excerpt', 'display') || '').toLowerCase()
      const clampVal = (
        getProp('.card-excerpt', '-webkit-line-clamp') ||
        getProp('.card-excerpt', 'line-clamp') ||
        ''
      ).trim()
      const orientVal = (getProp('.card-excerpt', '-webkit-box-orient') || '').toLowerCase()

      return [
        {
          label: 'display: -webkit-box',
          passed: displayVal === '-webkit-box',
        },
        {
          label: '-webkit-line-clamp: 3',
          passed: clampVal === '3',
        },
        {
          label: '-webkit-box-orient: vertical',
          passed: orientVal === 'vertical',
        },
        {
          label: 'overflow: hidden',
          passed: st?.overflow === 'hidden',
        },
      ]
    },
  },

  // =========================================================================
  // РІВЕНЬ 11: Система типографіки (CSS Custom Properties)
  // =========================================================================
  {
    id: 11,
    slug: 'typography-tokens',
    title: 'Система CSS-змінних',
    category: 'Custom Properties',
    difficulty: 'Просунутий',
    story:
      'У :root вже оголошені токени дизайн-системи: --font-serif, --font-size-3xl, --leading-tight та --leading-normal. Але заголовок і абзац досі не використовують змінні.',
    task:
      'Застосуйте готові CSS-змінні з :root: для .doc-title підключіть гарнітуру (--font-serif), розмір (--font-size-3xl) і міжрядковий інтервал (--leading-tight), а для .doc-body — базовий міжрядковий інтервал (--leading-normal).',
    initialCode: `/* Доступні токени у :root:\n   --font-serif, --font-size-3xl,\n   --leading-tight, --leading-normal */\n\n.doc-title {\n  \n}\n\n.doc-body {\n  \n}`,
    solution: `.doc-title {\n  font-family: var(--font-serif);\n  font-size: var(--font-size-3xl);\n  line-height: var(--leading-tight);\n}\n\n.doc-body {\n  line-height: var(--leading-normal);\n}`,
    hints: [
      'CSS-змінні підставляються через функцію var(--імя-змінної).',
      'Для .doc-title: font-family: var(--font-serif); font-size: var(--font-size-3xl); line-height: var(--leading-tight);',
      'Для .doc-body: line-height: var(--leading-normal);',
    ],
    html: `
      <div class="sheet">
        <span class="label">Дизайн-система (:root токени)</span>
        <h1 class="doc-title">Узгоджена типографіка</h1>
        <p class="doc-body">
          Коли розміри, гарнітури та інтервали винесені в CSS Custom Properties, зміна одного токена в :root миттєво оновлює весь інтерфейс без пошуку «магічних» чисел.
        </p>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      :root {
        --font-serif: Georgia, 'Times New Roman', serif;
        --font-size-3xl: 2.15rem;
        --leading-tight: 1.2;
        --leading-normal: 1.65;
      }
      .doc-title {
        margin: 0 0 14px;
        font-size: 1rem;
        line-height: 2;
        color: #1c1917;
      }
      .doc-body {
        margin: 0;
        font-size: 1rem;
        line-height: 1.05;
        color: #44403c;
      }
    `,
    check: ({ getProp }) => {
      const norm = (v: string | null) => (v || '').replace(/\s+/g, '')
      return [
        {
          label: '.doc-title використовує font-family: var(--font-serif)',
          passed: norm(getProp('.doc-title', 'font-family')).includes('var(--font-serif)'),
        },
        {
          label: '.doc-title використовує font-size: var(--font-size-3xl)',
          passed: norm(getProp('.doc-title', 'font-size')).includes('var(--font-size-3xl)'),
        },
        {
          label: '.doc-title використовує line-height: var(--leading-tight)',
          passed: norm(getProp('.doc-title', 'line-height')).includes('var(--leading-tight)'),
        },
        {
          label: '.doc-body використовує line-height: var(--leading-normal)',
          passed: norm(getProp('.doc-body', 'line-height')).includes('var(--leading-normal)'),
        },
      ]
    },
  },

  // =========================================================================
  // РІВЕНЬ 12: Фінальний бос — Fluid Typography (clamp)
  // =========================================================================
  {
    id: 12,
    slug: 'fluid-clamp',
    title: 'Фінальний бос: Fluid Typography',
    category: 'clamp()',
    difficulty: 'Просунутий',
    story:
      'Замість трьох @media-запитів для мобільного, планшета й десктопа сучасний CSS дає один рядок із clamp(мін, ідеал, макс). Покрутіть повзунок ширини прев’ю праворуч, щоб побачити плавне масштабування!',
    task:
      'Задайте для .fluid-hero плавно масштабований розмір шрифту через функцію clamp(): мінімум у межах 1.25rem–2.25rem, гнучке середнє значення у vw та максимум у межах 2.75rem–4.5rem.',
    selectorMode: {
      before: '.fluid-hero {',
      after: '}',
      targetSelector: '.fluid-hero',
    },
    initialCode: '  font-size: 3.5rem;',
    solution: '  font-size: clamp(1.5rem, 5vw, 3.5rem);',
    hints: [
      'Синтаксис: font-size: clamp(мінімум, ідеальне, максимум);',
      'Середнє значення має залежати від ширини екрана (vw), наприклад 5vw або 1rem + 3vw.',
      'Приклад: font-size: clamp(1.5rem, 5vw, 3.5rem);',
    ],
    control: 'viewport-width',
    liveMetric: (doc, win) => {
      const hero = doc.querySelector('.fluid-hero')
      return hero ? `h1 = ${Math.round(parseFloat(win.getComputedStyle(hero).fontSize))}px` : ''
    },
    html: `
      <div class="sheet">
        <span class="label">Адаптивний Hero-заголовок</span>
        <h1 class="fluid-hero">Типографіка, що дихає разом з екраном</h1>
        <p class="fluid-sub">
          На 360px заголовок компактний і не ламає верстку, а на 900px розкривається на повну силу — без жодного @media-запиту.
        </p>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .fluid-hero {
        margin: 0 0 14px;
        font-family: Georgia, serif;
        font-weight: 700;
        line-height: 1.15;
        color: #1c1917;
      }
      .fluid-sub {
        margin: 0;
        font-size: 1rem;
        line-height: 1.6;
        color: #57534e;
        max-width: 60ch;
      }
    `,
    check: ({ getProp }) => {
      const val = (getProp('.fluid-hero', 'font-size') || '').trim()
      const clampMatch = val.match(/^clamp\(\s*([^,]+),\s*([^,]+),\s*([^)]+)\)$/i)
      const hasClamp = Boolean(clampMatch)
      const minArg = clampMatch?.[1]?.trim() || ''
      const midArg = clampMatch?.[2]?.trim() || ''
      const maxArg = clampMatch?.[3]?.trim() || ''

      const minRem = /^(\d*\.?\d+)rem$/i.exec(minArg)
      const maxRem = /^(\d*\.?\d+)rem$/i.exec(maxArg)
      const minOk = Boolean(minRem && parseFloat(minRem[1]) >= 1.25 && parseFloat(minRem[1]) <= 2.25)
      const midOk = /vw/i.test(midArg)
      const maxOk = Boolean(maxRem && parseFloat(maxRem[1]) >= 2.75 && parseFloat(maxRem[1]) <= 4.5)

      return [
        {
          label: 'Використано функцію clamp(min, preferred, max)',
          passed: hasClamp,
        },
        {
          label: 'Мінімум у rem (1.25rem – 2.25rem) та максимум у rem (2.75rem – 4.5rem)',
          passed: minOk && maxOk,
        },
        {
          label: 'Середнє значення залежить від ширини екрана (vw)',
          passed: midOk,
        },
      ]
    },
  },

  // =========================================================================
  // РІВЕНЬ 13: Капітель (font-variant: small-caps)
  // =========================================================================
  {
    id: 13,
    slug: 'small-caps',
    title: 'Книжкова капітель (small-caps)',
    category: 'font-variant',
    difficulty: 'Базовий',
    story:
      'Для підзаголовків розділів і колонтитулів у книжковій верстці використовують капітель — великі літери розміром із малі.',
    task: 'Оформіть підзаголовок .chapter-label капітеллю (великими літерами розміром із малі) та додайте легке розрідження між літерами.',
    selectorMode: { before: '.chapter-label {', after: '}', targetSelector: '.chapter-label' },
    initialCode: '  ',
    solution: '  font-variant: small-caps;\n  letter-spacing: 0.06em;',
    hints: [
      'Використайте font-variant: small-caps; і додайте додатний letter-spacing.',
    ],
    html: `
      <div class="sheet">
        <div class="chapter-label">Розділ Четвертий · Основи Типографіки</div>
        <h2 style="margin:8px 0 0;font-family:Georgia,serif;">Мистецтво набору тексту</h2>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .chapter-label {
        font-family: Georgia, serif;
        font-size: 1.15rem;
        color: #b45309;
        font-weight: 600;
      }
    `,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.chapter-label')
      const st = el && win ? win.getComputedStyle(el) : null
      const ls = st && st.letterSpacing !== 'normal' ? parseFloat(st.letterSpacing) : 0
      return [
        { label: 'font-variant: small-caps', passed: st?.fontVariant === 'small-caps' || st?.fontVariantCaps === 'small-caps' },
        { label: 'Додано додатний letter-spacing', passed: ls > 0.3 },
      ]
    },
  },

  // =========================================================================
  // РІВЕНЬ 14: Інтервал між словами (word-spacing)
  // =========================================================================
  {
    id: 14,
    slug: 'word-spacing',
    title: 'Інтервал між словами',
    category: 'word-spacing',
    difficulty: 'Базовий',
    story:
      'У цьому декоративному заголовку слова налипли одне на одне через word-spacing: -6px. Повернемо словам комфортний простір.',
    task: 'Замініть від’ємний інтервал між словами в .spaced-words на додатний (не менше 3px), щоб слова перестали налипати одне на одне.',
    selectorMode: { before: '.spaced-words {', after: '}', targetSelector: '.spaced-words' },
    initialCode: '  word-spacing: -6px;',
    solution: '  word-spacing: 0.25em;',
    hints: [
      'Замініть від’ємне значення на додатне, наприклад word-spacing: 0.25em; або 6px;',
    ],
    html: `
      <div class="sheet" style="text-align:center;">
        <span class="label">Заголовок афіші</span>
        <div class="spaced-words">Шрифт Простір Ритм Баланс</div>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .spaced-words {
        font-family: Georgia, serif;
        font-size: 1.5rem;
        font-weight: 700;
        color: #1c1917;
      }
    `,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.spaced-words')
      const ws = el && win ? parseFloat(win.getComputedStyle(el).wordSpacing) : 0
      return [
        { label: 'word-spacing додатний (≥ 3px)', passed: !Number.isNaN(ws) && ws >= 3 },
      ]
    },
  },

  // =========================================================================
  // РІВЕНЬ 15: Хвилясте підкреслення (wavy)
  // =========================================================================
  {
    id: 15,
    slug: 'wavy-typo',
    title: 'Позначка помилки (wavy)',
    category: 'text-decoration-style',
    difficulty: 'Середній',
    story:
      'Як у редакторі коду чи Word: орфографічну помилку можна підсвітити червоною хвилястою лінією одним рядком CSS.',
    task: 'Підсвітіть помилку в .typo-word за допомогою хвилястого червоного підкреслення.',
    selectorMode: { before: '.typo-word {', after: '}', targetSelector: '.typo-word' },
    initialCode: '  ',
    solution: '  text-decoration: underline wavy #ef4444 2px;',
    hints: [
      'Синтаксис: text-decoration: underline wavy #ef4444 2px;',
    ],
    html: `
      <div class="sheet">
        <span class="label">Перевірка правопису</span>
        <p style="margin:0;font-size:1.15rem;line-height:1.6;">
          У слові <span class="typo-word">типографіяя</span> є зайва літера.
        </p>
      </div>
    `,
    baseCss: PAPER_BASE,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.typo-word')
      const st = el && win ? win.getComputedStyle(el) : null
      return [
        { label: 'text-decoration-line: underline', passed: st?.textDecorationLine.includes('underline') ?? false },
        { label: 'text-decoration-style: wavy', passed: st?.textDecorationStyle === 'wavy' },
      ]
    },
  },

  // =========================================================================
  // РІВЕНЬ 16: Скорочення font (shorthand)
  // =========================================================================
  {
    id: 16,
    slug: 'font-shorthand',
    title: 'Скорочення font в один рядок',
    category: 'font (shorthand)',
    difficulty: 'Просунутий',
    story:
      'Властивість font дозволяє задати style, weight, size/line-height та family одним рядком, але порядок суворо фіксований.',
    task: 'Оформіть .editorial-quote за допомогою скороченої властивості font в один рядок: курсив, жирність від 700, розмір із міжрядковим інтервалом та гарнітуру із засічками (serif).',
    selectorMode: { before: '.editorial-quote {', after: '}', targetSelector: '.editorial-quote' },
    initialCode: '  ',
    solution: '  font: italic 700 1.35rem/1.5 Georgia, serif;',
    hints: [
      'Порядок: font: [style] [weight] size[/line-height] family;',
      'Приклад: font: italic 700 1.35rem/1.5 Georgia, serif;',
    ],
    html: `
      <div class="sheet">
        <span class="label">Скорочення font</span>
        <blockquote class="editorial-quote">
          «Менше коду — більше виразності, коли знаєш точний синтаксис shorthand-властивостей.»
        </blockquote>
      </div>
    `,
    baseCss: `
      ${PAPER_BASE}
      .editorial-quote {
        margin: 0;
        padding-left: 18px;
        border-left: 3px solid #d97706;
        color: #292524;
      }
    `,
    check: ({ getProp, doc, win }) => {
      const rawFont = getProp('.editorial-quote', 'font')
      const el = doc?.querySelector('.editorial-quote')
      const st = el && win ? win.getComputedStyle(el) : null
      const fw = st ? parseInt(st.fontWeight, 10) : 0
      return [
        { label: 'Використано скорочену властивість font:', passed: Boolean(rawFont) },
        { label: 'Застосовано курсив (italic) та жирність (≥ 700)', passed: st?.fontStyle === 'italic' && fw >= 700 },
        { label: 'Застосовано serif-гарнітуру', passed: (st?.fontFamily || '').toLowerCase().includes('georgia') || (rawFont || '').toLowerCase().includes('serif') },
      ]
    },
  },
]
