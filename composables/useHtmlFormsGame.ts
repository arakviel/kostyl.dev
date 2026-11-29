import { type HtmlQuestLevel } from './useHtmlQuestEngine'

export const HTML_FORMS_LEVELS: HtmlQuestLevel[] = [
  {
    id: 1,
    slug: 'form-basics',
    title: 'Каркас форми (<form>)',
    category: '<form>',
    difficulty: 'Базовий',
    story: 'Будь-яка форма починається з тегу <form>, який визначає куди (action) і яким HTTP-методом (method) відправляти дані.',
    task: 'Створіть <form action="/login" method="POST"> із кнопкою <button type="submit">Увійти</button>.',
    initialCode: ``,
    solution: `<form action="/login" method="POST">\n  <button type="submit">Увійти</button>\n</form>`,
    hints: ['<form action="/login" method="POST"><button type="submit">Увійти</button></form>'],
    check: ({ doc }) => {
      const f = doc?.querySelector('form')
      return [
        { label: '<form> має action та method="POST"', passed: Boolean(f?.getAttribute('action') && f?.getAttribute('method')?.toUpperCase() === 'POST') },
        { label: 'Є <button type="submit">', passed: Boolean(doc?.querySelector('form button[type="submit"]')) },
      ]
    },
  },
  {
    id: 2,
    slug: 'label-for-id',
    title: 'Зв’язка <label for> + id',
    category: '<label for>',
    difficulty: 'Базовий',
    story: 'Коли <label> зв’язаний із полем через for + id, клік по підпису автоматично ставить фокус у поле — це критично для доступності!',
    task: 'Зв’яжіть <label for="username"> із <input id="username" name="username" type="text">.',
    initialCode: `<label>Ім’я користувача</label>\n<input type="text" />`,
    solution: `<label for="username">Ім’я користувача</label>\n<input id="username" name="username" type="text" />`,
    hints: ['Додайте for="username" до <label> та id="username" name="username" до <input>.'],
    check: ({ doc }) => {
      const lbl = doc?.querySelector('label')
      const f = lbl?.getAttribute('for')
      const inp = f ? doc?.querySelector(`input#${CSS.escape(f)}`) : null
      return [
        { label: '<label for="..."> зв’язано з <input id="...">', passed: Boolean(f && inp) },
        { label: 'Інпут має атрибут name', passed: Boolean(inp?.getAttribute('name')) },
      ]
    },
  },
  {
    id: 3,
    slug: 'email-required',
    title: 'Нативна валідація Email',
    category: 'type="email" / required',
    difficulty: 'Базовий',
    story: 'type="email" + required змушує браузер самостійно перевіряти формат пошти й відкриває зручну клавіатуру з @ на смартфонах!',
    task: 'Створіть форму з <input type="email" name="email" required placeholder="dev@kostyl.dev"> та кнопкою submit.',
    initialCode: `<form>\n  <input type="text" />\n  <button type="submit">Підписатись</button>\n</form>`,
    solution: `<form>\n  <input type="email" name="email" required placeholder="dev@kostyl.dev" />\n  <button type="submit">Підписатись</button>\n</form>`,
    hints: ['Змініть type на email і додайте required та placeholder.'],
    check: ({ doc }) => {
      const inp = doc?.querySelector('input[type="email"]')
      return [
        { label: 'input type="email" із required', passed: Boolean(inp && inp.hasAttribute('required')) },
        { label: 'Додано placeholder', passed: Boolean(inp?.getAttribute('placeholder')) },
      ]
    },
  },
  {
    id: 4,
    slug: 'password-minlength',
    title: 'Пароль із мінімальною довжиною',
    category: 'type="password"',
    difficulty: 'Базовий',
    story: 'Для паролів потрібен type="password", обмеження minlength="8" та підказка браузерному менеджеру паролів autocomplete="new-password".',
    task: 'Створіть <input type="password" minlength="8" required autocomplete="new-password">.',
    initialCode: ``,
    solution: `<input type="password" name="pwd" minlength="8" required autocomplete="new-password" />`,
    hints: ['type="password" minlength="8" required autocomplete="new-password"'],
    check: ({ doc }) => {
      const inp = doc?.querySelector('input[type="password"]')
      return [
        { label: 'type="password" та minlength ≥ 8', passed: Boolean(inp && parseInt(inp.getAttribute('minlength') || '0', 10) >= 8) },
        { label: 'Задано autocomplete', passed: Boolean(inp?.getAttribute('autocomplete')) },
      ]
    },
  },
  {
    id: 5,
    slug: 'number-min-max',
    title: 'Число з межами (min / max / step)',
    category: 'type="number"',
    difficulty: 'Базовий',
    story: 'Поле кількості товару не повинно приймати від’ємні числа чи дроби.',
    task: 'Створіть <input type="number" min="1" max="10" step="1" value="1">.',
    initialCode: ``,
    solution: `<input type="number" name="qty" min="1" max="10" step="1" value="1" />`,
    hints: ['type="number" min="1" max="10" step="1" value="1"'],
    check: ({ doc }) => {
      const inp = doc?.querySelector('input[type="number"]')
      return [
        { label: 'type="number" із min="1" та max="10"', passed: inp?.getAttribute('min') === '1' && inp?.getAttribute('max') === '10' },
        { label: 'Задано step', passed: Boolean(inp?.getAttribute('step')) },
      ]
    },
  },
  {
    id: 6,
    slug: 'date-picker',
    title: 'Нативний календар (type="date")',
    category: 'type="date"',
    difficulty: 'Базовий',
    story: 'Не тягніть важку JS-бібліотеку для вибору дати — браузери мають вбудований календар!',
    task: 'Створіть <input type="date" name="birthday" required>.',
    initialCode: ``,
    solution: `<input type="date" name="birthday" required />`,
    hints: ['<input type="date" name="birthday" required />'],
    check: ({ doc }) => [
      { label: 'Є <input type="date" required>', passed: Boolean(doc?.querySelector('input[type="date"][required]')) },
    ],
  },
  {
    id: 7,
    slug: 'range-slider',
    title: 'Повзунок гучності (type="range")',
    category: 'type="range"',
    difficulty: 'Базовий',
    story: 'Створіть інтерактивний повзунок від 0 до 100 із кроком 5.',
    task: 'Додайте <input type="range" min="0" max="100" step="5" value="50">.',
    initialCode: ``,
    solution: `<input type="range" name="volume" min="0" max="100" step="5" value="50" />`,
    hints: ['type="range" min="0" max="100" step="5" value="50"'],
    check: ({ doc }) => {
      const el = doc?.querySelector('input[type="range"]')
      return [{ label: 'type="range" з min="0", max="100", step="5"', passed: el?.getAttribute('min') === '0' && el?.getAttribute('max') === '100' && el?.getAttribute('step') === '5' }]
    },
  },
  {
    id: 8,
    slug: 'radio-group',
    title: 'Радіокнопки: один вибір (name)',
    category: 'type="radio"',
    difficulty: 'Базовий',
    story: 'Щоб можна було вибрати ЛИШЕ ОДИН тариф із групи, усі радіокнопки повинні мати ОДНАКОВИЙ атрибут name!',
    task: 'Створіть 2 <input type="radio"> з однаковим name="plan" і різними value.',
    initialCode: `<label><input type="radio" name="p1" value="free" /> Free</label>\n<label><input type="radio" name="p2" value="pro" /> Pro</label>`,
    solution: `<label><input type="radio" name="plan" value="free" checked /> Free</label>\n<label><input type="radio" name="plan" value="pro" /> Pro</label>`,
    hints: ['Зробіть однаковий name="plan" в обох radio.'],
    check: ({ doc }) => {
      const radios = Array.from(doc?.querySelectorAll('input[type="radio"]') ?? [])
      const names = new Set(radios.map((r) => r.getAttribute('name')).filter(Boolean))
      return [
        { label: 'Мінімум 2 радіокнопки з однаковим name', passed: radios.length >= 2 && names.size === 1 },
      ]
    },
  },
  {
    id: 9,
    slug: 'checkbox-checked',
    title: 'Чекбокс за замовчуванням (checked)',
    category: 'type="checkbox"',
    difficulty: 'Базовий',
    story: 'Атрибут checked робить прапорець увімкненим одразу при завантаженні сторінки.',
    task: 'Створіть <label> із вкладеним <input type="checkbox" name="news" checked>.',
    initialCode: ``,
    solution: `<label><input type="checkbox" name="news" checked /> Отримувати новини</label>`,
    hints: ['<label><input type="checkbox" name="news" checked /> Текст</label>'],
    check: ({ doc }) => [
      { label: '<input type="checkbox" checked> всередині <label>', passed: Boolean(doc?.querySelector('label input[type="checkbox"][checked]')) },
    ],
  },
  {
    id: 10,
    slug: 'select-optgroup',
    title: 'Випадаючий список (<select> + <optgroup>)',
    category: '<select> / <optgroup>',
    difficulty: 'Середній',
    story: 'Коли варіантів багато, їх групують у категорії за допомогою <optgroup label="...">.',
    task: 'Створіть <select name="stack"> із двома <optgroup> (напр. Frontend і Backend) та <option> всередині.',
    initialCode: ``,
    solution: `<select name="stack">\n  <optgroup label="Frontend">\n    <option value="html">HTML/CSS</option>\n  </optgroup>\n  <optgroup label="Backend">\n    <option value="csharp">C# / .NET</option>\n  </optgroup>\n</select>`,
    hints: ['<select><optgroup label="..."><option value="...">...</option></optgroup></select>'],
    check: ({ doc }) => [
      { label: '<select> містить ≥ 2 <optgroup> з <option>', passed: (doc?.querySelectorAll('select optgroup').length ?? 0) >= 2 && (doc?.querySelectorAll('select option').length ?? 0) >= 2 },
    ],
  },
  {
    id: 11,
    slug: 'datalist-autocomplete',
    title: 'Автодоповнення без JS (<datalist>)',
    category: '<datalist>',
    difficulty: 'Середній',
    story: '<datalist> дає звичайному текстовому полю підказки при вводі — без жодного рядка JavaScript!',
    task: 'Зв’яжіть <input list="cities"> із <datalist id="cities">, що містить ≥ 3 теги <option>.',
    initialCode: ``,
    solution: `<input list="cities" placeholder="Оберіть місто" />\n<datalist id="cities">\n  <option value="Київ" />\n  <option value="Львів" />\n  <option value="Одеса" />\n</datalist>`,
    hints: ['Атрибут list="cities" на <input> має збігатися з id="cities" на <datalist>.'],
    check: ({ doc }) => {
      const inp = doc?.querySelector('input[list]')
      const id = inp?.getAttribute('list')
      const dl = id ? doc?.querySelector(`datalist#${CSS.escape(id)}`) : null
      return [
        { label: '<input list="..."> зв’язано з <datalist id="..."> (≥ 3 option)', passed: Boolean(dl && dl.querySelectorAll('option').length >= 3) },
      ]
    },
  },
  {
    id: 12,
    slug: 'textarea-rows',
    title: 'Багаторядковий коментар (<textarea>)',
    category: '<textarea>',
    difficulty: 'Базовий',
    story: 'Для довгих повідомлень використовують <textarea> з атрибутами rows, maxlength та placeholder.',
    task: 'Створіть <textarea name="msg" rows="4" maxlength="300" placeholder="Ваш відгук..."></textarea>.',
    initialCode: ``,
    solution: `<textarea name="msg" rows="4" maxlength="300" placeholder="Ваш відгук..."></textarea>`,
    hints: ['<textarea name="msg" rows="4" maxlength="300" placeholder="..."></textarea>'],
    check: ({ doc }) => {
      const ta = doc?.querySelector('textarea')
      return [
        { label: '<textarea> має rows та maxlength', passed: Boolean(ta?.getAttribute('rows') && ta?.getAttribute('maxlength')) },
      ]
    },
  },
  {
    id: 13,
    slug: 'fieldset-legend',
    title: 'Групування полів (<fieldset> + <legend>)',
    category: '<fieldset> / <legend>',
    difficulty: 'Середній',
    story: 'Логічно пов’язані поля форми (наприклад, «Адреса доставки») групують у <fieldset> із заголовком <legend>.',
    task: 'Обгорніть поля у <fieldset> і додайте <legend>Контактні дані</legend>.',
    initialCode: `<input type="text" placeholder="Ім’я" />\n<input type="tel" placeholder="Телефон" />`,
    solution: `<fieldset>\n  <legend>Контактні дані</legend>\n  <input type="text" placeholder="Ім’я" />\n  <input type="tel" placeholder="Телефон" />\n</fieldset>`,
    hints: ['<fieldset><legend>...</legend>...</fieldset>'],
    check: ({ doc }) => [
      { label: 'Є <fieldset> із <legend> та полями всередині', passed: Boolean(doc?.querySelector('fieldset > legend') && doc?.querySelector('fieldset input')) },
    ],
  },
  {
    id: 14,
    slug: 'pattern-regex',
    title: 'Валідація за регуляркою (pattern)',
    category: 'pattern',
    difficulty: 'Просунутий',
    story: 'Атрибут pattern дозволяє задати регулярний вираз прямо в HTML (наприклад, індекс із 5 цифр: [0-9]{5}).',
    task: 'Створіть <input type="text" pattern="[0-9]{5}" title="5 цифр" required placeholder="01001">.',
    initialCode: ``,
    solution: `<input type="text" name="zip" pattern="[0-9]{5}" title="Введіть 5 цифр" required placeholder="01001" />`,
    hints: ['pattern="[0-9]{5}" title="Введіть 5 цифр" required'],
    check: ({ doc }) => {
      const inp = doc?.querySelector('input[pattern]')
      return [
        { label: 'Задано pattern="[0-9]{5}" (або \\d{5}) та title', passed: Boolean(inp && inp.getAttribute('pattern')?.includes('{5}') && inp.getAttribute('title')) },
      ]
    },
  },
  {
    id: 15,
    slug: 'file-accept',
    title: 'Завантаження фото (type="file" accept)',
    category: 'type="file"',
    difficulty: 'Середній',
    story: 'Атрибут accept="image/*" обмежує діалог вибору файлів лише зображеннями.',
    task: 'Створіть <input type="file" name="avatar" accept="image/*">.',
    initialCode: ``,
    solution: `<input type="file" name="avatar" accept="image/*" />`,
    hints: ['<input type="file" name="avatar" accept="image/*" />'],
    check: ({ doc }) => [
      { label: 'type="file" із accept="image/*"', passed: Boolean(doc?.querySelector('input[type="file"][accept*="image"]')) },
    ],
  },
  {
    id: 16,
    slug: 'forms-boss',
    title: 'Фінальний бос: Форма реєстрації',
    category: 'HTML Forms Boss',
    difficulty: 'Просунутий',
    story: 'Зберіть повноцінну доступну форму реєстрації з <fieldset>, <legend>, зв’язаним <label for>, email, password та кнопкою submit!',
    task: 'Створіть <form method="POST"> з <fieldset><legend>, <label for> + email required, password minlength="8" і <button type="submit">.',
    initialCode: ``,
    solution: `<form action="/register" method="POST">\n  <fieldset>\n    <legend>Реєстрація</legend>\n    <label for="em">Email</label>\n    <input id="em" name="email" type="email" required />\n    <label for="pw">Пароль</label>\n    <input id="pw" name="password" type="password" minlength="8" required />\n    <button type="submit">Створити акаунт</button>\n  </fieldset>\n</form>`,
    hints: ['Поєднайте <form method="POST">, <fieldset><legend>, <label for>, input[type="email"][required], input[type="password"][minlength] та button[type="submit"].'],
    check: ({ doc }) => [
      { label: '<form method="POST"> з <fieldset> і <legend>', passed: Boolean(doc?.querySelector('form fieldset legend')) },
      { label: 'Є email required та password з minlength', passed: Boolean(doc?.querySelector('form input[type="email"][required]') && doc?.querySelector('form input[type="password"][minlength]')) },
      { label: 'Є <label for> та <button type="submit">', passed: Boolean(doc?.querySelector('form label[for]') && doc?.querySelector('form button[type="submit"]')) },
    ],
  },
]
