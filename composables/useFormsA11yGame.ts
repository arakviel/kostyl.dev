import { PAPER_BASE, type QuestLevel } from './useCssQuestEngine'

const CLINIC_BASE = `
  ${PAPER_BASE}
  body { background: #f8fafc; }
  .field { width: 100%; padding: 10px 14px; border: 2px solid #cbd5e1; border-radius: 8px; font-size: 0.95rem; }
`

export const FORMS_A11Y_LEVELS: QuestLevel[] = [
  // 1. Злочин outline: none → :focus-visible
  {
    id: 1,
    slug: 'focus-visible-fix',
    title: 'Клініка #01: Поверніть фокус (:focus-visible)',
    category: ':focus-visible',
    difficulty: 'Базовий',
    story: 'Хтось написав outline: none — користувачі клавіатури (Tab) тепер взагалі не бачать, на якій кнопці вони знаходяться! Використовуйте :focus-visible.',
    task: 'Для стану фокусу з клавіатури на кнопці .btn замініть вимкнений контур на помітну зовнішню обводку та додайте відступ між нею і кнопкою.',
    selectorMode: { before: '.btn:focus-visible {', after: '}', targetSelector: '.btn:focus-visible' },
    initialCode: '  outline: none;',
    solution: '  outline: 3px solid #eab308;\n  outline-offset: 3px;',
    hints: ['Замініть outline: none на outline: 3px solid #eab308; outline-offset: 3px;'],
    html: `<div class="sheet" style="text-align:center;"><button class="btn" type="button">Натисни Tab для фокусу</button></div>`,
    baseCss: `${CLINIC_BASE}\n.btn { padding: 12px 24px; border: none; border-radius: 8px; background: #0f172a; color: #fff; font-weight: 700; cursor: pointer; }`,
    check: ({ getProp }) => {
      const o = (getProp('.btn:focus-visible', 'outline') || '').toLowerCase()
      const oo = getProp('.btn:focus-visible', 'outline-offset')
      return [
        { label: 'Помітний індикатор клавіатурного фокусу', passed: Boolean(o) && !o.includes('none') },
        { label: 'Додано відступ між кнопкою та обводкою', passed: Boolean(oo) },
      ]
    },
  },

  // 2. Touch Target ≥ 44×44px (WCAG)
  {
    id: 2,
    slug: 'touch-target-44',
    title: 'Клініка #02: Замала кнопка (44×44px)',
    category: 'WCAG Touch Target',
    difficulty: 'Базовий',
    story: 'Кнопка закриття «✕» має розмір 18×18px — по ній неможливо влучити пальцем! Стандарт WCAG вимагає мінімум 44×44px.',
    task: 'Збільште мінімальні ширину та висоту кнопки .icon-btn щонайменше до 44 пікселів, щоб вона відповідала стандарту WCAG.',
    selectorMode: { before: '.icon-btn {', after: '}', targetSelector: '.icon-btn' },
    initialCode: '  width: 18px;\n  height: 18px;',
    solution: '  min-width: 44px;\n  min-height: 44px;',
    hints: ['Приберіть 18px і задайте min-width: 44px; min-height: 44px;'],
    html: `<div class="sheet" style="text-align:center;"><button class="icon-btn" type="button" aria-label="Закрити">✕</button></div>`,
    baseCss: `${CLINIC_BASE}\n.icon-btn { border: 2px solid #0f172a; border-radius: 8px; background: #fef08a; color: #0f172a; font-weight: 900; cursor: pointer; }`,
    check: ({ doc }) => {
      const r = doc?.querySelector('.icon-btn')?.getBoundingClientRect()
      return [{ label: 'Розмір кнопки ≥ 44×44px', passed: Boolean(r && r.width >= 44 && r.height >= 44) }]
    },
  },

  // 3. accent-color для форми
  {
    id: 3,
    slug: 'form-accent-color',
    title: 'Клініка #03: Бренд-колір інпутів',
    category: 'accent-color',
    difficulty: 'Базовий',
    story: 'Чекбокси та радіокнопки мають стандартний синій колір ОС. Підлаштуйте їх під бренд одним рядком.',
    task: 'Задайте для форми фірмовий акцентний колір, щоб стилізувати стандартні чекбокси й радіокнопки.',
    selectorMode: { before: 'form {', after: '}', targetSelector: 'form' },
    initialCode: '  ',
    solution: '  accent-color: #eab308;',
    hints: ['Напишіть: accent-color: #eab308;'],
    html: `<form class="sheet" onsubmit="return false;" style="display:flex;gap:16px;justify-content:center;"><label><input type="checkbox" checked /> Погоджуюсь</label><label><input type="radio" checked /> Варіант А</label></form>`,
    baseCss: CLINIC_BASE,
    check: ({ getProp }) => [{ label: 'Налаштовано фірмовий акцентний колір контролів', passed: Boolean(getProp('form', 'accent-color')) }],
  },

  // 4. Колір курсора вводу (caret-color)
  {
    id: 4,
    slug: 'caret-color',
    title: 'Клініка #04: Колір каретки (caret-color)',
    category: 'caret-color',
    difficulty: 'Базовий',
    story: 'У темному полі вводу чорний курсор (каретка) погано видно! Зробимо його яскраво-жовтим.',
    task: 'Змініть колір текстової каретки у темному полі .dark-input на контрастний (наприклад, яскраво-жовтий).',
    selectorMode: { before: '.dark-input {', after: '}', targetSelector: '.dark-input' },
    initialCode: '  ',
    solution: '  caret-color: #facc15;',
    hints: ['Напишіть: caret-color: #facc15;'],
    html: `<div class="sheet"><input class="field dark-input" type="text" value="Клікніть сюди, щоб побачити каретку" /></div>`,
    baseCss: `${CLINIC_BASE}\n.dark-input { background: #0f172a; color: #f8fafc; border-color: #334155; }`,
    check: ({ getProp }) => [{ label: 'Змінено колір текстової каретки у полі', passed: Boolean(getProp('.dark-input', 'caret-color')) }],
  },

  // 5. Стан :disabled + cursor: not-allowed
  {
    id: 5,
    slug: 'disabled-state',
    title: 'Клініка #05: Неактивна кнопка (:disabled)',
    category: ':disabled',
    difficulty: 'Базовий',
    story: 'Заблокована кнопка виглядає як активна і вводить користувача в оману. Покажіть її стан візуально.',
    task: 'Для неактивного стану кнопки .submit-btn зменште непрозорість (до 0.65 або нижче) та встановіть курсор заборони дії.',
    selectorMode: { before: '.submit-btn:disabled {', after: '}', targetSelector: '.submit-btn:disabled' },
    initialCode: '  ',
    solution: '  opacity: 0.5;\n  cursor: not-allowed;',
    hints: ['Напишіть: opacity: 0.5; cursor: not-allowed;'],
    html: `<div class="sheet" style="text-align:center;"><button class="submit-btn" type="button" disabled>Надіслати (вимкнено)</button></div>`,
    baseCss: `${CLINIC_BASE}\n.submit-btn { padding: 12px 24px; border: none; border-radius: 8px; background: #0f172a; color: #fff; font-weight: 700; }`,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.submit-btn')
      const st = el && win ? win.getComputedStyle(el) : null
      return [
        { label: 'Неактивна кнопка візуально приглушена', passed: parseFloat(st?.opacity || '1') <= 0.65 },
        { label: 'Показано курсор заборони дії', passed: st?.cursor === 'not-allowed' },
      ]
    },
  },

  // 6. Валідація без JS (:valid та :invalid)
  {
    id: 6,
    slug: 'valid-invalid-css',
    title: 'Клініка #06: Валідація без JS',
    category: ':valid / :invalid',
    difficulty: 'Середній',
    story: 'HTML5-валідація автоматично перемикає псевдокласи :valid та :invalid — підсвітіть правильний і хибний email рамкою!',
    task: 'Задайте різні кольори рамки для валідного (зелений) та невалідного (червоний) станів поля вводу.',
    initialCode: `input:valid {\n  \n}\n\ninput:invalid {\n  \n}`,
    solution: `input:valid {\n  border-color: #10b981;\n}\n\ninput:invalid {\n  border-color: #ef4444;\n}`,
    hints: ['input:valid { border-color: #10b981; } та input:invalid { border-color: #ef4444; }'],
    html: `<div class="sheet" style="display:grid;gap:10px;"><input class="field" type="email" value="dev@kostyl.dev" required /><input class="field" type="email" value="not-an-email" required /></div>`,
    baseCss: CLINIC_BASE,
    check: ({ doc, win }) => {
      const ins = doc?.querySelectorAll('input')
      const c0 = ins?.[0] && win ? win.getComputedStyle(ins[0]).borderColor : ''
      const c1 = ins?.[1] && win ? win.getComputedStyle(ins[1]).borderColor : ''
      return [
        { label: 'Валідний та невалідний інпути мають різні кольори рамки', passed: Boolean(c0 && c1) && c0 !== c1 },
      ]
    },
  },

  // 7. :focus-within (підсвітка всієї групи форми)
  {
    id: 7,
    slug: 'focus-within-group',
    title: 'Клініка #07: Підсвітка групи (:focus-within)',
    category: ':focus-within',
    difficulty: 'Середній',
    story: 'Псевдоклас :focus-within спрацьовує на батьківському блоці, щойно користувач клікне в будь-яке поле всередині!',
    task: 'Налаштуйте підсвітку контейнера .search-box, коли фокус знаходиться всередині нього: змініть колір рамки та додайте зовнішню тінь.',
    selectorMode: { before: '.search-box:focus-within {', after: '}', targetSelector: '.search-box:focus-within' },
    initialCode: '  ',
    solution: '  border-color: #eab308;\n  box-shadow: 0 0 0 3px rgba(234, 179, 8, 0.3);',
    hints: ['border-color: #eab308; box-shadow: 0 0 0 3px rgba(234, 179, 8, 0.3);'],
    html: `<div class="sheet"><div class="search-box"><span>🔍</span><input type="text" placeholder="Клікніть сюди..." /></div></div>`,
    baseCss: `${CLINIC_BASE}\n.search-box { display: flex; align-items: center; gap: 8px; padding: 8px 12px; border: 2px solid #cbd5e1; border-radius: 10px; }\n.search-box input { border: none; outline: none; flex: 1; font-size: 0.95rem; }`,
    check: ({ getProp }) => [
      { label: 'Змінюється колір рамки при фокусі всередині', passed: Boolean(getProp('.search-box:focus-within', 'border-color')) },
      { label: 'Додано зовнішню тінь при фокусі всередині', passed: Boolean(getProp('.search-box:focus-within', 'box-shadow')) },
    ],
  },

  // 8. Стилізація ::placeholder
  {
    id: 8,
    slug: 'placeholder-style',
    title: 'Клініка #08: Псевдоелемент ::placeholder',
    category: '::placeholder',
    difficulty: 'Базовий',
    story: 'Текст підказки в інпуті занадто блідий і нечитабельний. Стилізуйте його через ::placeholder.',
    task: 'Стилізуйте текст-підказку в полі .field: задайте читабельний колір тексту та курсивне накреслення.',
    selectorMode: { before: '.field::placeholder {', after: '}', targetSelector: '.field::placeholder' },
    initialCode: '  ',
    solution: '  color: #64748b;\n  font-style: italic;',
    hints: ['Напишіть: color: #64748b; font-style: italic;'],
    html: `<div class="sheet"><input class="field" type="text" placeholder="Введіть ваш email..." /></div>`,
    baseCss: CLINIC_BASE,
    check: ({ getProp }) => [
      { label: 'Змінено колір тексту-підказки у полі', passed: Boolean(getProp('.field::placeholder', 'color')) },
      { label: 'Текст-підказка оформлений курсивом', passed: (getProp('.field::placeholder', 'font-style') || '').toLowerCase() === 'italic' },
    ],
  },

  // 9. Закреслення виконаної задачі (:checked + label)
  {
    id: 9,
    slug: 'checked-todo',
    title: 'Клініка #09: Todo-лист без JS',
    category: ':checked + label',
    difficulty: 'Середній',
    story: 'Клікніть по чекбоксу: коли задача виконана, її текст <label> має автоматично закреслюватись і ставати сірим!',
    task: 'Для підпису поруч із відміченим чекбоксом додайте закреслення тексту та приглушений сірий колір.',
    selectorMode: { before: 'input:checked + label {', after: '}', targetSelector: 'input:checked + label' },
    initialCode: '  ',
    solution: '  text-decoration: line-through;\n  color: #94a3b8;',
    hints: ['text-decoration: line-through; color: #94a3b8;'],
    html: `<div class="sheet" style="display:grid;gap:10px;"><div><input id="t1" type="checkbox" checked /> <label for="t1">Пройти FormClinic</label></div><div><input id="t2" type="checkbox" /> <label for="t2">Перевірити контраст</label></div></div>`,
    baseCss: CLINIC_BASE,
    check: ({ doc, win }) => {
      const l1 = doc?.querySelector('label[for="t1"]')
      const st = l1 && win ? win.getComputedStyle(l1) : null
      return [
        { label: 'Текст виконаної задачі закреслений', passed: st?.textDecorationLine.includes('line-through') ?? false },
      ]
    },
  },

  // 10. Обмеження розтягування textarea (resize: vertical)
  {
    id: 10,
    slug: 'textarea-resize',
    title: 'Клініка #10: Приборкати <textarea>',
    category: 'resize: vertical',
    difficulty: 'Базовий',
    story: 'Користувач може розтягнути <textarea> вправо і зламати всю сітку сторінки! Дозвольте зміну розміру лише по вертикалі.',
    task: 'Обмежте зміну розміру текстового поля лише вертикальним напрямком та задайте мінімальну висоту не менше 80px.',
    selectorMode: { before: 'textarea {', after: '}', targetSelector: 'textarea' },
    initialCode: '  ',
    solution: '  resize: vertical;\n  min-height: 90px;',
    hints: ['Напишіть: resize: vertical; min-height: 90px;'],
    html: `<div class="sheet"><textarea class="field" placeholder="Ваш коментар..."></textarea></div>`,
    baseCss: CLINIC_BASE,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('textarea')
      const st = el && win ? win.getComputedStyle(el) : null
      return [
        { label: 'Зміну розміру обмежено вертикальним напрямком', passed: st?.resize === 'vertical' },
        { label: 'Мінімальна висота поля щонайменше 80px', passed: parseFloat(st?.minHeight || '0') >= 80 },
      ]
    },
  },

  // 11. Патерн .sr-only (Visually Hidden для скрінрідерів)
  {
    id: 11,
    slug: 'sr-only-pattern',
    title: 'Клініка #11: Текст для скрінрідерів (.sr-only)',
    category: 'sr-only (A11y)',
    difficulty: 'Просунутий',
    story: 'display: none ховає підпис і від очей, і від програм читання з екрана (Screen Readers)! Патерн .sr-only ховає текст візуально, але залишає його доступним для незрячих.',
    task: 'Приберіть повне приховування для .sr-only і налаштуйте патерн візуального приховування: абсолютне позиціювання, розмір 1×1px, обрізання переповнення та невидиму область обтинання.',
    selectorMode: { before: '.sr-only {', after: '}', targetSelector: '.sr-only' },
    initialCode: '  display: none;',
    solution: '  position: absolute;\n  width: 1px;\n  height: 1px;\n  overflow: hidden;\n  clip-path: inset(50%);',
    hints: ['Приберіть display: none! Задайте position: absolute; width: 1px; height: 1px; overflow: hidden; clip-path: inset(50%);'],
    html: `<div class="sheet" style="text-align:center;"><button class="field" style="width:auto;background:#0f172a;color:#fff;" type="button">🔍 <span class="sr-only">Шукати на сайті</span></button></div>`,
    baseCss: CLINIC_BASE,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.sr-only')
      const st = el && win ? win.getComputedStyle(el) : null
      return [
        { label: 'Елемент не виключено з дерева доступності', passed: st?.display !== 'none' },
        { label: 'Текст приховано візуально зі збереженням для скрінрідерів', passed: st?.position === 'absolute' && st?.width === '1px' && st?.height === '1px' && st?.overflow === 'hidden' },
      ]
    },
  },

  // 12. Виділення невалідної форми через :has(:invalid)
  {
    id: 12,
    slug: 'form-has-invalid',
    title: 'Клініка #12: Червона тривога форми',
    category: 'form:has(:invalid)',
    difficulty: 'Просунутий',
    story: 'Якщо хоча б одне поле всередині форми заповнено з помилкою, вся картка форми має отримати червону рамку!',
    task: 'Напишіть правило для форми, яка містить невалідне поле (використайте псевдоклас :has()), і змініть колір її рамки на червоний (#ef4444).',
    initialCode: ``,
    solution: `form:has(:invalid) {\n  border-color: #ef4444;\n}`,
    hints: ['form:has(:invalid) { border-color: #ef4444; }'],
    html: `<form class="sheet" onsubmit="return false;"><input class="field" type="email" value="bad-email" required /></form>`,
    baseCss: `${CLINIC_BASE}\n.sheet { border: 2px solid #cbd5e1; }`,
    check: ({ rawCss, doc, win }) => {
      const f = doc?.querySelector('form')
      const bc = f && win ? win.getComputedStyle(f).borderColor : ''
      return [
        { label: 'Форма реагує на наявність невалідного поля', passed: /form:has\(\s*:invalid\s*\)/i.test(rawCss) },
        { label: 'Рамка форми змінилася на червону', passed: bc === 'rgb(239, 68, 68)' },
      ]
    },
  },

  // 13. Скидання системного вигляду (appearance: none)
  {
    id: 13,
    slug: 'appearance-none',
    title: 'Клініка #13: Кастомний чекбокс (appearance)',
    category: 'appearance: none',
    difficulty: 'Середній',
    story: 'Щоб повністю перемалювати <input type="checkbox"> або <select> під власний дизайн, спочатку знімають системні стилі через appearance: none;',
    task: 'Вимкніть стандартне системне оформлення для .custom-check, задайте розмір щонайменше 20×20px, рамку та заокруглення кутів.',
    selectorMode: { before: '.custom-check {', after: '}', targetSelector: '.custom-check' },
    initialCode: '  ',
    solution: '  appearance: none;\n  width: 22px;\n  height: 22px;\n  border: 2px solid #0f172a;\n  border-radius: 6px;',
    hints: ['appearance: none; width: 22px; height: 22px; border: 2px solid #0f172a; border-radius: 6px;'],
    html: `<div class="sheet" style="text-align:center;"><input class="custom-check" type="checkbox" checked /></div>`,
    baseCss: `${CLINIC_BASE}\n.custom-check:checked { background: #eab308; }`,
    check: ({ getProp, doc }) => {
      const r = doc?.querySelector('.custom-check')?.getBoundingClientRect()
      return [
        { label: 'Скинуто стандартне системне оформлення чекбокса', passed: (getProp('.custom-check', 'appearance') || '').toLowerCase() === 'none' },
        { label: 'Розмір ≥ 20×20px', passed: Boolean(r && r.width >= 20 && r.height >= 20) },
      ]
    },
  },

  // 14. Заборона виділення тексту на кнопках (user-select: none)
  {
    id: 14,
    slug: 'user-select-none',
    title: 'Клініка #14: Клік без виділення тексту',
    category: 'user-select',
    difficulty: 'Базовий',
    story: 'При швидкому подвійному кліку по кастомній кнопці-лічильнику текст випадково виділяється синім. Виправте це!',
    task: 'Забороніть виділення тексту при кліках по кнопці .counter-btn.',
    selectorMode: { before: '.counter-btn {', after: '}', targetSelector: '.counter-btn' },
    initialCode: '  ',
    solution: '  user-select: none;',
    hints: ['Напишіть: user-select: none;'],
    html: `<div class="sheet" style="text-align:center;"><div class="counter-btn">+1 Лайк (клікни двічі)</div></div>`,
    baseCss: `${CLINIC_BASE}\n.counter-btn { display: inline-block; padding: 12px 24px; background: #0f172a; color: #facc15; border-radius: 8px; font-weight: 800; cursor: pointer; }`,
    check: ({ getProp }) => [
      { label: 'Заборонено випадкове виділення тексту кнопки', passed: (getProp('.counter-btn', 'user-select') || '').toLowerCase() === 'none' },
    ],
  },

  // 15. Прозорий для кліків оверлей (pointer-events: none)
  {
    id: 15,
    slug: 'pointer-events-none',
    title: 'Клініка #15: Іконка блокує клік!',
    category: 'pointer-events',
    difficulty: 'Середній',
    story: 'Іконка лупи лежить поверх поля вводу через position: absolute і перехоплює кліки миші! Зробіть її «прозорою» для кліків.',
    task: 'Зробіть іконку .input-icon прозорою для подій миші, щоб вона не перехоплювала кліки по полю вводу.',
    selectorMode: { before: '.input-icon {', after: '}', targetSelector: '.input-icon' },
    initialCode: '  ',
    solution: '  pointer-events: none;',
    hints: ['Напишіть: pointer-events: none;'],
    html: `<div class="sheet"><div style="position:relative;"><input class="field" style="padding-left:38px;" placeholder="Пошук..." /><span class="input-icon">🔍</span></div></div>`,
    baseCss: `${CLINIC_BASE}\n.input-icon { position: absolute; left: 12px; top: 50%; transform: translateY(-50%); }`,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.input-icon')
      return [{ label: 'Іконка не перехоплює кліки миші', passed: (el && win ? win.getComputedStyle(el).pointerEvents : '') === 'none' }]
    },
  },

  // 16. Плавний якірний скрол (scroll-behavior: smooth)
  {
    id: 16,
    slug: 'scroll-smooth',
    title: 'Клініка #16: Плавний скрол',
    category: 'scroll-behavior',
    difficulty: 'Базовий',
    story: 'При кліку по навігаційному посиланню «Нагору» сторінка різко стрибає. Зробіть перехід плавним!',
    task: 'Увімкніть плавну поведінку прокручування для кореневого елемента сторінки.',
    selectorMode: { before: 'html {', after: '}', targetSelector: 'html' },
    initialCode: '  ',
    solution: '  scroll-behavior: smooth;',
    hints: ['Напишіть: scroll-behavior: smooth;'],
    html: `<div class="sheet" style="text-align:center;"><strong>scroll-behavior: smooth</strong> робить навігацію по якорях м’якою.</div>`,
    baseCss: CLINIC_BASE,
    check: ({ doc, win }) => [
      { label: 'Увімкнено плавну прокрутку сторінки', passed: (doc && win ? win.getComputedStyle(doc.documentElement).scrollBehavior : '') === 'smooth' },
    ],
  },

  // 17. Режим високого контрасту Windows (forced-colors)
  {
    id: 17,
    slug: 'forced-colors',
    title: 'Клініка #17: Високий контраст (forced-colors)',
    category: '@media (forced-colors)',
    difficulty: 'Просунутий',
    story: 'У режимі високого контрасту ОС фони кнопок зникають — тому кнопці без рамки потрібна прозора або системна рамка у @media (forced-colors: active).',
    task: 'У медіа-запиті для активного режиму високого контрасту додайте видиму рамку для .btn (наприклад, із системним кольором ButtonText).',
    initialCode: `@media (forced-colors: active) {\n  \n}`,
    solution: `@media (forced-colors: active) {\n  .btn {\n    border: 2px solid ButtonText;\n  }\n}`,
    hints: ['@media (forced-colors: active) { .btn { border: 2px solid ButtonText; } }'],
    html: `<div class="sheet" style="text-align:center;"><button class="btn" type="button">High Contrast Safe</button></div>`,
    baseCss: `${CLINIC_BASE}\n.btn { padding: 12px 24px; border: none; border-radius: 8px; background: #0f172a; color: #fff; font-weight: 700; }`,
    check: ({ rawCss }) => {
      const n = rawCss.toLowerCase()
      return [{ label: 'Додано видиму рамку для режиму високого контрасту', passed: /@media\s*\(\s*forced-colors\s*:\s*active\s*\)/.test(n) && n.includes('border') }]
    },
  },

  // 18. Фінальний бос: Доступна кнопка-ідеал
  {
    id: 18,
    slug: 'a11y-boss',
    title: 'Фінальний бос: Кнопка WCAG AAA',
    category: 'A11y Boss',
    difficulty: 'Просунутий',
    story: 'Зберіть еталонно доступну кнопку: мінімальний тач-таргет 44×44px, заборона виділення тексту, видимий :focus-visible з offset та курсор not-allowed для :disabled!',
    task: 'Налаштуйте .a11y-btn, .a11y-btn:focus-visible та .a11y-btn:disabled.',
    initialCode: `.a11y-btn {\n  \n}\n\n.a11y-btn:focus-visible {\n  \n}\n\n.a11y-btn:disabled {\n  \n}`,
    solution: `.a11y-btn {\n  min-width: 44px;\n  min-height: 44px;\n  user-select: none;\n}\n\n.a11y-btn:focus-visible {\n  outline: 3px solid #eab308;\n  outline-offset: 3px;\n}\n\n.a11y-btn:disabled {\n  opacity: 0.5;\n  cursor: not-allowed;\n}`,
    hints: [
      '.a11y-btn: min-width: 44px; min-height: 44px; user-select: none;',
      ':focus-visible: outline: 3px solid #eab308; outline-offset: 3px; :disabled: opacity: 0.5; cursor: not-allowed;',
    ],
    html: `<div class="sheet" style="display:flex;gap:14px;justify-content:center;"><button class="a11y-btn" type="button">Зберегти</button><button class="a11y-btn" type="button" disabled>Неактивна</button></div>`,
    baseCss: `${CLINIC_BASE}\n.a11y-btn { padding: 0 20px; border: none; border-radius: 8px; background: #0f172a; color: #fff; font-weight: 800; cursor: pointer; }`,
    check: ({ getProp, doc }) => {
      const r = doc?.querySelector('.a11y-btn')?.getBoundingClientRect()
      return [
        { label: 'Зручний розмір кнопки без виділення тексту', passed: Boolean(r && r.height >= 44) && (getProp('.a11y-btn', 'user-select') || '').toLowerCase() === 'none' },
        { label: 'Помітний індикатор клавіатурного фокусу', passed: Boolean(getProp('.a11y-btn:focus-visible', 'outline')) },
        { label: 'Неактивна кнопка показує курсор заборони', passed: (getProp('.a11y-btn:disabled', 'cursor') || '').toLowerCase() === 'not-allowed' },
      ]
    },
  },
]
