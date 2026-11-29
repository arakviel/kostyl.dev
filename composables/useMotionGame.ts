import { type QuestLevel } from './useCssQuestEngine'

const MOTION_BASE = `
  *, *::before, *::after { box-sizing: border-box; }
  body {
    margin: 0;
    padding: 24px;
    min-height: 100vh;
    background: #14111b;
    color: #fff7ed;
    font-family: system-ui, -apple-system, sans-serif;
    display: flex;
    align-items: center;
    justify-content: center;
  }
  .stage {
    width: 100%;
    max-width: 480px;
    min-height: 250px;
    background: #1d1827;
    border: 2px solid #352c44;
    border-radius: 14px;
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
    gap: 14px;
    padding: 24px;
    position: relative;
  }
  .actor {
    width: 92px;
    height: 92px;
    border-radius: 16px;
    background: linear-gradient(135deg, #f97316, #fb923c);
    color: #1c0a00;
    font-weight: 900;
    display: flex;
    align-items: center;
    justify-content: center;
    box-shadow: 0 12px 28px rgba(249, 115, 22, 0.35);
  }
  .hint-cap { font-size: 0.78rem; color: #fdba74; opacity: 0.8; }
`

export const MOTION_LEVELS: QuestLevel[] = [
  // 1. transform: translate()
  {
    id: 1,
    slug: 'transform-translate',
    title: 'Зсув на GPU (translate)',
    category: 'transform: translate()',
    difficulty: 'Базовий',
    story: 'Замість повільних top/left для руху завжди використовуйте transform: translate() — це працює на відеокарті без перерахунку layout!',
    task: 'Зсуньте .actor за допомогою трансформації переміщення на 60px праворуч і на 20px угору (-20px).',
    selectorMode: { before: '.actor {', after: '}', targetSelector: '.actor' },
    initialCode: '  ',
    solution: '  transform: translate(60px, -20px);',
    hints: ['Напишіть: transform: translate(60px, -20px);'],
    html: `<div class="stage"><div class="actor">MOVE</div></div>`,
    baseCss: MOTION_BASE,
    check: ({ getProp, doc, win }) => {
      const raw = (getProp('.actor', 'transform') || '').toLowerCase()
      const el = doc?.querySelector('.actor')
      const tf = el && win ? win.getComputedStyle(el).transform : 'none'
      return [{ label: 'Блок зміщено через трансформацію переміщення', passed: raw.includes('translate') && tf !== 'none' }]
    },
  },

  // 2. transform: rotate()
  {
    id: 2,
    slug: 'transform-rotate',
    title: 'Обертання (rotate)',
    category: 'transform: rotate()',
    difficulty: 'Базовий',
    story: 'Поверніть блок на 45 градусів, щоб перетворити квадрат на ромб!',
    task: 'Поверніть .actor на 45 градусів за допомогою трансформації обертання.',
    selectorMode: { before: '.actor {', after: '}', targetSelector: '.actor' },
    initialCode: '  ',
    solution: '  transform: rotate(45deg);',
    hints: ['Напишіть: transform: rotate(45deg);'],
    html: `<div class="stage"><div class="actor">45°</div></div>`,
    baseCss: MOTION_BASE,
    check: ({ getProp, doc, win }) => {
      const raw = (getProp('.actor', 'transform') || '').toLowerCase()
      const el = doc?.querySelector('.actor')
      return [{ label: 'Блок повернуто на заданий кут', passed: raw.includes('rotate') && (el && win ? win.getComputedStyle(el).transform : 'none') !== 'none' }]
    },
  },

  // 3. transform: scale()
  {
    id: 3,
    slug: 'transform-scale',
    title: 'Масштабування (scale)',
    category: 'transform: scale()',
    difficulty: 'Базовий',
    story: 'scale(1.25) плавно збільшує елемент на 25% без зсуву сусідніх елементів.',
    task: 'Масштабуйте .actor, збільшивши його у 1.3 раза (в діапазоні від 1.2 до 1.5).',
    selectorMode: { before: '.actor {', after: '}', targetSelector: '.actor' },
    initialCode: '  ',
    solution: '  transform: scale(1.3);',
    hints: ['Напишіть: transform: scale(1.3);'],
    html: `<div class="stage"><div class="actor">ZOOM</div></div>`,
    baseCss: MOTION_BASE,
    check: ({ getProp, doc, win }) => {
      const raw = (getProp('.actor', 'transform') || '').toLowerCase()
      const el = doc?.querySelector('.actor')
      return [{ label: 'Блок збільшено за допомогою масштабування', passed: raw.includes('scale(') && (el && win ? win.getComputedStyle(el).transform : 'none') !== 'none' }]
    },
  },

  // 4. transform: skew()
  {
    id: 4,
    slug: 'transform-skew',
    title: 'Спортивний нахил (skewX)',
    category: 'transform: skewX()',
    difficulty: 'Базовий',
    story: 'Нахиліть кнопку-бейдж для динамічного спортивного стилю через skewX().',
    task: 'Нахиліть .actor по горизонталі на -12 градусів за допомогою трансформації нахилу.',
    selectorMode: { before: '.actor {', after: '}', targetSelector: '.actor' },
    initialCode: '  ',
    solution: '  transform: skewX(-12deg);',
    hints: ['Напишіть: transform: skewX(-12deg);'],
    html: `<div class="stage"><div class="actor" style="width:160px;height:56px;">TURBO</div></div>`,
    baseCss: MOTION_BASE,
    check: ({ getProp }) => [
      { label: 'Застосовано горизонтальний нахил елемента', passed: /skewx?\(/i.test(getProp('.actor', 'transform') || '') },
    ],
  },

  // 5. Комбінація трансформацій
  {
    id: 5,
    slug: 'transform-combo',
    title: 'Комбо: translate + rotate + scale',
    category: 'Multiple transforms',
    difficulty: 'Середній',
    story: 'У transform можна поєднувати кілька функцій через пробіл в одному рядку!',
    task: 'Поєднайте на .actor три трансформації в одному правилі: підйом угору на 12px, поворот на 10 градусів і збільшення в 1.1 раза.',
    selectorMode: { before: '.actor {', after: '}', targetSelector: '.actor' },
    initialCode: '  ',
    solution: '  transform: translateY(-12px) rotate(10deg) scale(1.1);',
    hints: ['Без ком — через пробіл: transform: translateY(-12px) rotate(10deg) scale(1.1);'],
    html: `<div class="stage"><div class="actor">COMBO</div></div>`,
    baseCss: MOTION_BASE,
    check: ({ getProp }) => {
      const raw = (getProp('.actor', 'transform') || '').toLowerCase()
      return [
        { label: 'Застосовано вертикальний зсув елемента', passed: raw.includes('translate') },
        { label: 'Застосовано обертання елемента', passed: raw.includes('rotate(') },
        { label: 'Застосовано масштабування елемента', passed: raw.includes('scale(') },
      ]
    },
  },

  // 6. transform-origin
  {
    id: 6,
    slug: 'transform-origin',
    title: 'Точка опори (transform-origin)',
    category: 'transform-origin',
    difficulty: 'Середній',
    story: 'За замовчуванням обертання йде навколо центру (center). Щоб стрілка чи двері крутилися навколо лівого краю, змініть transform-origin!',
    task: 'Перенесіть точку опори обертання .arm до лівого краю по центру, щоб стрілка крутилася навколо нього.',
    selectorMode: { before: '.arm {', after: '}', targetSelector: '.arm' },
    initialCode: '  transform: rotate(-25deg);\n  ',
    solution: '  transform: rotate(-25deg);\n  transform-origin: left center;',
    hints: ['Напишіть: transform-origin: left center; (або left).'],
    html: `<div class="stage"><div class="arm">Стрілка →</div></div>`,
    baseCss: `${MOTION_BASE}\n.arm { width: 160px; height: 34px; background: #f97316; color: #1c0a00; font-weight: 800; border-radius: 6px; display: flex; align-items: center; justify-content: center; }`,
    check: ({ getProp }) => {
      const orig = (getProp('.arm', 'transform-origin') || '').toLowerCase()
      return [{ label: 'Точку опори обертання зміщено до лівого краю', passed: orig.includes('left') || orig.startsWith('0') }]
    },
  },

  // 7. 3D-поворот (perspective + rotateY)
  {
    id: 7,
    slug: 'transform-3d',
    title: '3D-картка (perspective + rotateY)',
    category: '3D Transform',
    difficulty: 'Середній',
    story: 'Без perspective() поворот по осі Y виглядає плоским. Додамо глибину 600px та поворот на 25deg!',
    task: 'Задайте для .actor 3D-перспективу 600px та об’ємний поворот навколо осі Y на 25 градусів.',
    selectorMode: { before: '.actor {', after: '}', targetSelector: '.actor' },
    initialCode: '  ',
    solution: '  transform: perspective(600px) rotateY(25deg);',
    hints: ['Напишіть: transform: perspective(600px) rotateY(25deg);'],
    html: `<div class="stage"><div class="actor" style="width:150px;height:100px;">3D CARD</div></div>`,
    baseCss: MOTION_BASE,
    check: ({ getProp }) => {
      const raw = (getProp('.actor', 'transform') || '').toLowerCase()
      return [
        { label: 'Додано глибину 3D-перспективи', passed: raw.includes('perspective(') },
        { label: 'Застосовано 3D-поворот навколо осі', passed: /rotate[xy]\(/.test(raw) },
      ]
    },
  },

  // 8. Плавний перехід (transition)
  {
    id: 8,
    slug: 'basic-transition',
    title: 'Плавний Hover (transition)',
    category: 'transition',
    difficulty: 'Базовий',
    story: 'Наведіть мишкою на кнопку — зараз вона різко стрибає! Додамо плавний перехід на 0.3s.',
    task: 'Додайте для .hover-btn плавний перехід тривалістю 0.3s для зміни положення та кольору фону.',
    selectorMode: { before: '.hover-btn {', after: '}', targetSelector: '.hover-btn' },
    initialCode: '  ',
    solution: '  transition: transform 0.3s ease, background-color 0.3s ease;',
    hints: ['Синтаксис: transition: transform 0.3s ease; (наведіть курсор на кнопку праворуч!).'],
    html: `<div class="stage"><button class="hover-btn" type="button">Наведи курсор</button><span class="hint-cap">Наведіть мишею на кнопку</span></div>`,
    baseCss: `${MOTION_BASE}\n.hover-btn { padding: 14px 28px; border: none; border-radius: 10px; background: #f97316; color: #1c0a00; font-weight: 800; cursor: pointer; }\n.hover-btn:hover { transform: translateY(-6px) scale(1.05); background: #fbbf24; }`,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.hover-btn')
      const dur = el && win ? parseFloat(win.getComputedStyle(el).transitionDuration) : 0
      return [{ label: 'Кнопка змінює стан із плавним переходом', passed: dur >= 0.15 }]
    },
  },

  // 9. Пружинна крива (cubic-bezier)
  {
    id: 9,
    slug: 'cubic-bezier-bounce',
    title: 'Пружина (cubic-bezier)',
    category: 'cubic-bezier()',
    difficulty: 'Середній',
    story: 'Крива Безьє зі значенням Y > 1 (наприклад, cubic-bezier(0.34, 1.56, 0.64, 1)) створює приємний ефект пружного відскоку!',
    task: 'Замініть функцію плавності переходу для .hover-btn на власну криву cubic-bezier() із пружним відскоком.',
    selectorMode: { before: '.hover-btn {', after: '}', targetSelector: '.hover-btn' },
    initialCode: '  transition: transform 0.4s ease;',
    solution: '  transition: transform 0.4s cubic-bezier(0.34, 1.56, 0.64, 1);',
    hints: ['Замініть ease на cubic-bezier(0.34, 1.56, 0.64, 1).'],
    html: `<div class="stage"><button class="hover-btn" type="button">Пружний Hover</button><span class="hint-cap">Наведіть мишею для тесту</span></div>`,
    baseCss: `${MOTION_BASE}\n.hover-btn { padding: 14px 28px; border: none; border-radius: 10px; background: #f97316; color: #1c0a00; font-weight: 800; cursor: pointer; }\n.hover-btn:hover { transform: scale(1.18); }`,
    check: ({ getProp }) => {
      const t = (getProp('.hover-btn', 'transition') || '') + ' ' + (getProp('.hover-btn', 'transition-timing-function') || '')
      return [{ label: 'Задано власну криву плавності переходу', passed: /cubic-bezier\(/i.test(t) }]
    },
  },

  // 10. Затримка переходу (transition-delay)
  {
    id: 10,
    slug: 'transition-delay',
    title: 'Каскадна затримка (transition-delay)',
    category: 'transition-delay',
    difficulty: 'Базовий',
    story: 'Щоб елементи реагували хвилею один за одним, додають transition-delay.',
    task: 'Додайте каскадну затримку переходу: 0.15s для .d2 та 0.3s для .d3.',
    initialCode: `.d2 {\n  \n}\n\n.d3 {\n  \n}`,
    solution: `.d2 {\n  transition-delay: 0.15s;\n}\n\n.d3 {\n  transition-delay: 0.3s;\n}`,
    hints: ['Задайте transition-delay: 0.15s; та 0.3s;'],
    html: `<div class="stage"><div class="wave"><div class="dot d1">1</div><div class="dot d2">2</div><div class="dot d3">3</div></div><span class="hint-cap">Наведіть на будь-яку точку</span></div>`,
    baseCss: `${MOTION_BASE}\n.wave { display: flex; gap: 14px; }\n.dot { width: 52px; height: 52px; border-radius: 50%; background: #f97316; color: #1c0a00; font-weight: 900; display: flex; align-items: center; justify-content: center; transition: transform 0.3s ease; }\n.wave:hover .dot { transform: translateY(-20px); }`,
    check: ({ doc, win }) => {
      const d2 = parseFloat(win?.getComputedStyle(doc!.querySelector('.d2')!).transitionDelay || '0')
      const d3 = parseFloat(win?.getComputedStyle(doc!.querySelector('.d3')!).transitionDelay || '0')
      return [
        { label: '.d2 має затримку > 0s', passed: d2 > 0 },
        { label: '.d3 має більшу затримку, ніж .d2', passed: d3 > d2 },
      ]
    },
  },

  // 11. @keyframes — Спінер завантаження
  {
    id: 11,
    slug: 'keyframes-spinner',
    title: 'Спінер (@keyframes + infinite)',
    category: '@keyframes',
    difficulty: 'Середній',
    story: 'Ключові кадри @keyframes запускають нескінченну анімацію без наведення миші. Створимо класичний спінер!',
    task: 'Завершіть ключові кадри @keyframes spin повним обертом на 360 градусів і запустіть нескінченну лінійну анімацію тривалістю 1s на .spinner.',
    initialCode: `@keyframes spin {\n  from { transform: rotate(0deg); }\n  to { /* 360deg */ }\n}\n\n.spinner {\n  \n}`,
    solution: `@keyframes spin {\n  from { transform: rotate(0deg); }\n  to { transform: rotate(360deg); }\n}\n\n.spinner {\n  animation: spin 1s linear infinite;\n}`,
    hints: ['У to напишіть transform: rotate(360deg); а в .spinner — animation: spin 1s linear infinite;'],
    html: `<div class="stage"><div class="spinner"></div></div>`,
    baseCss: `${MOTION_BASE}\n.spinner { width: 56px; height: 56px; border-radius: 50%; border: 5px solid #352c44; border-top-color: #f97316; }`,
    check: ({ rawCss, doc, win }) => {
      const el = doc?.querySelector('.spinner')
      const st = el && win ? win.getComputedStyle(el) : null
      return [
        { label: 'Ключові кадри задають повний оберт на 360°', passed: /@keyframes/i.test(rawCss) && rawCss.includes('360deg') },
        { label: 'Спінер обертається нескінченно', passed: st?.animationIterationCount === 'infinite' && st?.animationName !== 'none' },
      ]
    },
  },

  // 12. Пульсація (animation-direction: alternate)
  {
    id: 12,
    slug: 'keyframes-pulse',
    title: 'Плавний пульс (alternate)',
    category: 'animation-direction',
    difficulty: 'Середній',
    story: 'Ключове слово alternate змушує анімацію грати туди-назад (0% → 100% → 0%) без різкого стрибка!',
    task: 'Запустіть на .pulse готову анімацію heartbeat тривалістю 0.8s, щоб вона повторювалася нескінченно з чергуванням напрямку туди-назад.',
    selectorMode: { before: '.pulse {', after: '}', targetSelector: '.pulse' },
    initialCode: '  ',
    solution: '  animation: heartbeat 0.8s ease-in-out infinite alternate;',
    hints: ['Напишіть: animation: heartbeat 0.8s ease-in-out infinite alternate;'],
    html: `<div class="stage"><div class="pulse">♥</div></div>`,
    baseCss: `${MOTION_BASE}\n@keyframes heartbeat { from { transform: scale(1); } to { transform: scale(1.25); } }\n.pulse { width: 76px; height: 76px; border-radius: 50%; background: #ef4444; color: #fff; font-size: 2rem; display: flex; align-items: center; justify-content: center; }`,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.pulse')
      const st = el && win ? win.getComputedStyle(el) : null
      return [
        { label: 'Анімація heartbeat запущена нескінченно', passed: st?.animationName === 'heartbeat' && st?.animationIterationCount === 'infinite' },
        { label: 'Анімація чергує напрямок туди й назад', passed: st?.animationDirection === 'alternate' },
      ]
    },
  },

  // 13. Фіксація фінального стану (forwards)
  {
    id: 13,
    slug: 'animation-forwards',
    title: 'Зупинитися в кінці (forwards)',
    category: 'animation-fill-mode',
    difficulty: 'Середній',
    story: 'Після завершення одноразової анімації елемент стрибає назад у початковий стан! Щоб він залишився у фінальній позиції, потрібен forwards.',
    task: 'Налаштуйте анімацію slideIn на .toast так, щоб після завершення елемент зберігав свій фінальний стан.',
    selectorMode: { before: '.toast {', after: '}', targetSelector: '.toast' },
    initialCode: '  animation: slideIn 0.6s ease;',
    solution: '  animation: slideIn 0.6s ease forwards;',
    hints: ['Додайте ключове слово forwards у кінець animation (або animation-fill-mode: forwards;).'],
    html: `<div class="stage"><div class="toast">✓ Збережено!</div></div>`,
    baseCss: `${MOTION_BASE}\n@keyframes slideIn { from { opacity: 0; transform: translateY(30px); } to { opacity: 1; transform: translateY(0); } }\n.toast { padding: 12px 22px; border-radius: 10px; background: #10b981; color: #052e16; font-weight: 800; opacity: 0; }`,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.toast')
      const st = el && win ? win.getComputedStyle(el) : null
      return [{ label: 'Елемент зберігає фінальний стан після анімації', passed: st?.animationFillMode === 'forwards' || st?.animationFillMode === 'both' }]
    },
  },

  // 14. Покадрова анімація (steps)
  {
    id: 14,
    slug: 'animation-steps',
    title: 'Ретро-мигання курсора (steps)',
    category: 'steps()',
    difficulty: 'Середній',
    story: 'Функція steps(2) робить анімацію різкою, покадровою — саме так блимає курсор у терміналі!',
    task: 'Запустіть на .cursor нескінченну покадрову анімацію blink тривалістю 1s, використавши функцію steps().',
    selectorMode: { before: '.cursor {', after: '}', targetSelector: '.cursor' },
    initialCode: '  ',
    solution: '  animation: blink 1s steps(2, start) infinite;',
    hints: ['Приклад: animation: blink 1s steps(2, start) infinite;'],
    html: `<div class="stage"><div style="font-family:monospace;font-size:1.4rem;">&gt; css_motion<span class="cursor">_</span></div></div>`,
    baseCss: `${MOTION_BASE}\n@keyframes blink { to { opacity: 0; } }\n.cursor { color: #f97316; font-weight: 900; }`,
    check: ({ getProp, doc, win }) => {
      const raw = (getProp('.cursor', 'animation') || '') + ' ' + (getProp('.cursor', 'animation-timing-function') || '')
      const el = doc?.querySelector('.cursor')
      const st = el && win ? win.getComputedStyle(el) : null
      return [
        { label: 'Анімація працює у покадровому режимі', passed: /steps\(/i.test(raw) },
        { label: 'Нескінченна анімація blink', passed: st?.animationName === 'blink' && st?.animationIterationCount === 'infinite' },
      ]
    },
  },

  // 15. Пауза при наведенні (animation-play-state)
  {
    id: 15,
    slug: 'animation-paused',
    title: 'Пауза по Hover (play-state)',
    category: 'animation-play-state',
    difficulty: 'Базовий',
    story: 'Коли користувач наводить курсор на рухомий об’єкт, анімацію часто ставлять на паузу.',
    task: 'Поставте анімацію .orb на паузу при наведенні курсора.',
    selectorMode: { before: '.orb:hover {', after: '}', targetSelector: '.orb:hover' },
    initialCode: '  ',
    solution: '  animation-play-state: paused;',
    hints: ['Напишіть: animation-play-state: paused;'],
    html: `<div class="stage"><div class="orb">STOP ME</div><span class="hint-cap">Наведіть курсор, щоб зупинити</span></div>`,
    baseCss: `${MOTION_BASE}\n@keyframes floatX { from { transform: translateX(-80px); } to { transform: translateX(80px); } }\n.orb { padding: 14px 20px; border-radius: 99px; background: #f97316; color: #1c0a00; font-weight: 900; animation: floatX 2s ease-in-out infinite alternate; cursor: pointer; }`,
    check: ({ getProp }) => [
      { label: 'Анімація ставиться на паузу при наведенні', passed: (getProp('.orb:hover', 'animation-play-state') || '').toLowerCase() === 'paused' },
    ],
  },

  // 16. Оптимізація GPU (will-change)
  {
    id: 16,
    slug: 'will-change-gpu',
    title: 'Підказка браузеру (will-change)',
    category: 'will-change',
    difficulty: 'Середній',
    story: 'Для складних анімацій властивість will-change: transform заздалегідь виносить елемент на окремий GPU-шар.',
    task: 'Підкажіть браузеру заздалегідь підготувати .gpu-card до трансформації та додайте плавний перехід 0.25s.',
    selectorMode: { before: '.gpu-card {', after: '}', targetSelector: '.gpu-card' },
    initialCode: '  ',
    solution: '  will-change: transform;\n  transition: transform 0.25s ease;',
    hints: ['Напишіть: will-change: transform; transition: transform 0.25s ease;'],
    html: `<div class="stage"><div class="gpu-card">60 FPS Layer</div></div>`,
    baseCss: `${MOTION_BASE}\n.gpu-card { padding: 20px 30px; border-radius: 12px; background: #f97316; color: #1c0a00; font-weight: 800; }\n.gpu-card:hover { transform: scale(1.08); }`,
    check: ({ doc, win }) => {
      const el = doc?.querySelector('.gpu-card')
      const st = el && win ? win.getComputedStyle(el) : null
      return [
        { label: 'Браузер попереджено про майбутню трансформацію', passed: (st?.willChange || '').includes('transform') },
        { label: 'Додано плавний перехід для картки', passed: parseFloat(st?.transitionDuration || '0') > 0 },
      ]
    },
  },

  // 17. Доступність анімацій (prefers-reduced-motion)
  {
    id: 17,
    slug: 'reduced-motion',
    title: 'Повага до вестибулярки',
    category: 'prefers-reduced-motion',
    difficulty: 'Просунутий',
    story: 'Частина користувачів має налаштування ОС «Зменшити рух». У @media (prefers-reduced-motion: reduce) потрібно вимикати інтенсивні анімації!',
    task: 'У медіа-запиті для користувачів із налаштуванням зменшення руху (prefers-reduced-motion) вимкніть анімацію для .bounce.',
    initialCode: `@media (prefers-reduced-motion: reduce) {\n  \n}`,
    solution: `@media (prefers-reduced-motion: reduce) {\n  .bounce {\n    animation: none;\n  }\n}`,
    hints: ['Всередині @media (prefers-reduced-motion: reduce) додайте .bounce { animation: none; }'],
    html: `<div class="stage"><div class="bounce">Safe Motion</div></div>`,
    baseCss: `${MOTION_BASE}\n@keyframes b { from { transform: translateY(0); } to { transform: translateY(-20px); } }\n.bounce { padding: 14px 24px; border-radius: 12px; background: #f97316; color: #1c0a00; font-weight: 800; animation: b 0.7s ease-in-out infinite alternate; }`,
    check: ({ rawCss }) => {
      const norm = rawCss.replace(/\s+/g, ' ').toLowerCase()
      return [
        { label: 'Додано умову для режиму зменшеного руху', passed: norm.includes('prefers-reduced-motion: reduce') || norm.includes('prefers-reduced-motion:reduce') },
        { label: 'Анімацію елемента вимкнено в цьому режимі', passed: norm.includes('animation: none') || norm.includes('animation:none') },
      ]
    },
  },

  // 18. Фінальний бос: Картка-перевертень (3D Flip)
  {
    id: 18,
    slug: 'motion-boss-flip',
    title: 'Фінальний бос: Левітуючий дрон',
    category: 'Keyframes Boss',
    difficulty: 'Просунутий',
    story: 'Створіть власну 3-етапну анімацію @keyframes levitate (0%, 50%, 100%) із плавним підйомом translateY(-18px) на 50% і запустіть її нескінченно!',
    task: 'Завершіть @keyframes levitate, піднявши елемент на 18px угору на позначці 50%, і запустіть цю анімацію на .actor нескінченно з тривалістю 2s.',
    initialCode: `@keyframes levitate {\n  0%, 100% { transform: translateY(0); }\n  50% { /* підніміть угору */ }\n}\n\n.actor {\n  \n}`,
    solution: `@keyframes levitate {\n  0%, 100% { transform: translateY(0); }\n  50% { transform: translateY(-18px); }\n}\n\n.actor {\n  animation: levitate 2s ease-in-out infinite;\n}`,
    hints: ['У 50% додайте transform: translateY(-18px); а в .actor — animation: levitate 2s ease-in-out infinite;'],
    html: `<div class="stage"><div class="actor">🛸 DRONE</div></div>`,
    baseCss: MOTION_BASE,
    check: ({ rawCss, doc, win }) => {
      const el = doc?.querySelector('.actor')
      const st = el && win ? win.getComputedStyle(el) : null
      return [
        { label: 'Ключові кадри levitate піднімають дрон угору', passed: /@keyframes\s+levitate/i.test(rawCss) && /translatey\(/i.test(rawCss) },
        { label: 'Запущено нескінченну анімацію levitate', passed: st?.animationName === 'levitate' && st?.animationIterationCount === 'infinite' },
      ]
    },
  },
]
