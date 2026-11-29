import { type HtmlQuestLevel } from './useHtmlQuestEngine'

export const HTML_SEO_LEVELS: HtmlQuestLevel[] = [
  {
    id: 1,
    slug: 'seo-title',
    title: 'Заголовок у Google (<title>)',
    category: '<title>',
    difficulty: 'Базовий',
    story: 'Подивіться праворуч — це живий симулятор сніпета Google! Перше, що бачить користувач у видачі — це тег <title> (оптимально 30–60 символів).',
    task: 'Заповніть заголовок сторінки для пошукової видачі назвою статті довжиною від 15 до 65 символів.',
    previewMode: 'seo',
    initialCode: `<title></title>`,
    solution: `<title>Гід по HTML5 та SEO-оптимізації | kostyl.dev</title>`,
    hints: ['<title>Гід по HTML5 та SEO-оптимізації | kostyl.dev</title>'],
    check: ({ parsedDoc }) => {
      const len = parsedDoc?.querySelector('title')?.textContent?.trim().length ?? 0
      return [{ label: 'Заголовок сторінки має оптимальну довжину (15–65 символів)', passed: len >= 15 && len <= 65 }]
    },
  },
  {
    id: 2,
    slug: 'meta-description',
    title: 'Опис сніпета (meta description)',
    category: 'meta[name="description"]',
    difficulty: 'Базовий',
    story: 'Опис під заголовком у Google береться з <meta name="description"> (оптимально 50–160 символів) і напряму впливає на клікабельність (CTR).',
    task: 'Додайте мета-опис сторінки для пошукових систем довжиною від 40 до 165 символів.',
    previewMode: 'seo',
    initialCode: `<title>Курс HTML та CSS — kostyl.dev</title>\n`,
    solution: `<title>Курс HTML та CSS — kostyl.dev</title>\n<meta name="description" content="Практичний інженерний курс із сучасного HTML5, CSS Grid, Flexbox, доступності та SEO з інтерактивними іграми." />`,
    hints: ['<meta name="description" content="Детальний опис сторінки від 40 до 160 символів..." />'],
    check: ({ parsedDoc }) => {
      const len = parsedDoc?.querySelector('meta[name="description"]')?.getAttribute('content')?.trim().length ?? 0
      return [{ label: 'Додано мета-опис сторінки (40–165 символів)', passed: len >= 40 && len <= 165 }]
    },
  },
  {
    id: 3,
    slug: 'meta-viewport',
    title: 'Мобільний viewport',
    category: 'meta[name="viewport"]',
    difficulty: 'Базовий',
    story: 'Без <meta name="viewport"> Google вважає сторінку недружньою для смартфонів і знижує її в пошуку!',
    task: 'Додайте мета-тег налаштування області перегляду (viewport), щоб ширина відповідала ширині пристрою з початковим масштабом 1.',
    previewMode: 'seo',
    initialCode: ``,
    solution: `<meta name="viewport" content="width=device-width, initial-scale=1.0" />`,
    hints: ['<meta name="viewport" content="width=device-width, initial-scale=1.0" />'],
    check: ({ parsedDoc }) => {
      const c = (parsedDoc?.querySelector('meta[name="viewport"]')?.getAttribute('content') || '').toLowerCase()
      return [{ label: 'Налаштовано адаптивну ширину та початковий масштаб', passed: c.includes('width=device-width') && c.includes('initial-scale=1') }]
    },
  },
  {
    id: 4,
    slug: 'canonical-link',
    title: 'Захист від дублів (canonical)',
    category: 'link[rel="canonical"]',
    difficulty: 'Базовий',
    story: 'Якщо сторінка доступна з UTM-мітками (?utm_source=tg), тег <link rel="canonical"> вказує Google єдиний головний URL!',
    task: 'Вкажіть канонічне посилання на головну адресу сторінки (абсолютний HTTPS URL), щоб уникнути дублів у пошуку.',
    previewMode: 'seo',
    initialCode: `<title>SEO та Мікророзмітка</title>\n`,
    solution: `<title>SEO та Мікророзмітка</title>\n<link rel="canonical" href="https://kostyl.dev/html-css/html-microdata-seo" />`,
    hints: ['<link rel="canonical" href="https://kostyl.dev/..." />'],
    check: ({ parsedDoc }) => {
      const href = parsedDoc?.querySelector('link[rel="canonical"]')?.getAttribute('href') || ''
      return [{ label: 'Вказано канонічне посилання з абсолютним HTTPS-адресом', passed: href.startsWith('https://') }]
    },
  },
  {
    id: 5,
    slug: 'meta-robots',
    title: 'Сховати адмінку від Google (robots)',
    category: 'meta[name="robots"]',
    difficulty: 'Базовий',
    story: 'Сторінки адмін-панелі чи кошика не мають потрапляти в індекс Google.',
    task: 'Додайте мета-директиву для пошукових роботів із забороною індексації сторінки та переходу за посиланнями на ній.',
    previewMode: 'seo',
    initialCode: `<title>Адмін-панель</title>\n`,
    solution: `<title>Адмін-панель</title>\n<meta name="robots" content="noindex, nofollow" />`,
    hints: ['<meta name="robots" content="noindex, nofollow" />'],
    check: ({ parsedDoc }) => {
      const c = (parsedDoc?.querySelector('meta[name="robots"]')?.getAttribute('content') || '').toLowerCase()
      return [{ label: 'Заборонено індексацію сторінки та перехід за посиланнями', passed: c.includes('noindex') && c.includes('nofollow') }]
    },
  },
  {
    id: 6,
    slug: 'og-title-desc',
    title: 'Красиве прев’ю в Telegram (Open Graph)',
    category: 'og:title / og:description',
    difficulty: 'Середній',
    story: 'Подивіться на другу картку праворуч (Telegram Preview)! Месенджери та соцмережі читають мета-теги Open Graph із атрибутом property="og:...".',
    task: 'Додайте Open Graph мета-теги для заголовка (og:title) та опису (og:description), щоб налаштувати прев’ю у соцмережах і месенджерах.',
    previewMode: 'seo',
    initialCode: ``,
    solution: `<meta property="og:title" content="Інтерактивні ігри з HTML та CSS" />\n<meta property="og:description" content="Пройдіть 300+ рівнів прямо у браузері на kostyl.dev!" />`,
    hints: ['Зверніть увагу: в Open Graph використовується property="og:title", а не name!'],
    check: ({ parsedDoc }) => [
      { label: 'Задано заголовок превʼю для соцмереж', passed: Boolean(parsedDoc?.querySelector('meta[property="og:title"]')?.getAttribute('content')?.trim()) },
      { label: 'Задано опис превʼю для соцмереж', passed: Boolean(parsedDoc?.querySelector('meta[property="og:description"]')?.getAttribute('content')?.trim()) },
    ],
  },
  {
    id: 7,
    slug: 'og-image-type',
    title: 'Обкладинка для соцмереж (og:image)',
    category: 'og:image / og:type',
    difficulty: 'Середній',
    story: 'Картинка прев’ю (1200×630) задається через og:image, а тип контенту — через og:type="article" або "website".',
    task: 'Додайте Open Graph мета-теги для типу контенту (og:type) та обкладинки (og:image з абсолютним HTTPS-посиланням).',
    previewMode: 'seo',
    initialCode: `<meta property="og:title" content="Нова лекція" />\n`,
    solution: `<meta property="og:title" content="Нова лекція" />\n<meta property="og:type" content="article" />\n<meta property="og:image" content="https://kostyl.dev/og.png" />`,
    hints: ['property="og:type" content="article" та property="og:image" content="https://..."'],
    check: ({ parsedDoc }) => [
      { label: 'Вказано тип контенту для соцмереж', passed: Boolean(parsedDoc?.querySelector('meta[property="og:type"]')?.getAttribute('content')?.trim()) },
      { label: 'Додано обкладинку превʼю за HTTPS-посиланням', passed: (parsedDoc?.querySelector('meta[property="og:image"]')?.getAttribute('content') || '').startsWith('https://') },
    ],
  },
  {
    id: 8,
    slug: 'twitter-card',
    title: 'Велика картка X / Twitter',
    category: 'twitter:card',
    difficulty: 'Базовий',
    story: 'Щоб у X (Twitter) та Discord показувалась велика горизонтальна обкладинка, потрібен тег twitter:card.',
    task: 'Налаштуйте мета-тег twitter:card так, щоб у X (Twitter) та Discord відображалася велика картка із зображенням (summary_large_image).',
    previewMode: 'seo',
    initialCode: ``,
    solution: `<meta name="twitter:card" content="summary_large_image" />`,
    hints: ['<meta name="twitter:card" content="summary_large_image" />'],
    check: ({ parsedDoc }) => [
      { label: 'Увімкнено формат великої картки з обкладинкою', passed: parsedDoc?.querySelector('meta[name="twitter:card"]')?.getAttribute('content') === 'summary_large_image' },
    ],
  },
  {
    id: 9,
    slug: 'microdata-itemscope',
    title: 'Microdata: обгортка Schema.org',
    category: 'itemscope / itemtype',
    difficulty: 'Середній',
    story: 'Microdata додає структуровані дані прямо в HTML-атрибути через itemscope та itemtype="https://schema.org/...".',
    task: 'Позначте статтю як об’єкт мікророзмітки Schema.org типу Article за допомогою відповідних атрибутів.',
    previewMode: 'seo',
    initialCode: `<article>\n  <h1>Що таке Schema.org?</h1>\n</article>`,
    solution: `<article itemscope itemtype="https://schema.org/Article">\n  <h1 itemprop="headline">Що таке Schema.org?</h1>\n</article>`,
    hints: ['<article itemscope itemtype="https://schema.org/Article">'],
    check: ({ parsedDoc }) => {
      const a = parsedDoc?.querySelector('article[itemscope]')
      return [
        { label: 'Статтю позначено як обʼєкт Schema.org типу Article', passed: Boolean(a && a.getAttribute('itemtype')?.includes('schema.org/Article')) },
      ]
    },
  },
  {
    id: 10,
    slug: 'microdata-itemprop',
    title: 'Microdata: властивості (itemprop)',
    category: 'itemprop',
    difficulty: 'Середній',
    story: 'Позначте конкретні поля всередині об’єкта Microdata за допомогою itemprop (headline, author).',
    task: 'Позначте заголовок статті та ім’я автора як відповідні властивості мікророзмітки (headline та author).',
    previewMode: 'seo',
    initialCode: `<article itemscope itemtype="https://schema.org/Article">\n  <h1>Гід по SEO</h1>\n  <span>Олександр</span>\n</article>`,
    solution: `<article itemscope itemtype="https://schema.org/Article">\n  <h1 itemprop="headline">Гід по SEO</h1>\n  <span itemprop="author">Олександр</span>\n</article>`,
    hints: ['itemprop="headline" на h1 та itemprop="author" на span.'],
    check: ({ parsedDoc }) => [
      { label: 'Позначено властивість заголовка у мікророзмітці', passed: Boolean(parsedDoc?.querySelector('[itemprop="headline"]')) },
      { label: 'Позначено властивість автора у мікророзмітці', passed: Boolean(parsedDoc?.querySelector('[itemprop="author"]')) },
    ],
  },
  {
    id: 11,
    slug: 'jsonld-article',
    title: 'JSON-LD для статті (Рекомендовано Google)',
    category: 'application/ld+json',
    difficulty: 'Середній',
    story: 'Google рекомендує JSON-LD — окремий блок <script type="application/ld+json"> із валідним JSON за словником Schema.org!',
    task: 'Доповніть блок JSON-LD до валідного опису статті Schema.org, вказавши тип Article та заголовок (headline).',
    previewMode: 'seo',
    initialCode: `<script type="application/ld+json">\n{\n  "@context": "https://schema.org",\n  \n}\n</script>`,
    solution: `<script type="application/ld+json">\n{\n  "@context": "https://schema.org",\n  "@type": "Article",\n  "headline": "Сучасний HTML5 та SEO"\n}\n</script>`,
    hints: ['Додайте "@type": "Article", "headline": "Назва статті" (у подвійних лапках, без коми після останнього поля!).'],
    check: ({ parsedDoc }) => {
      const txt = parsedDoc?.querySelector('script[type="application/ld+json"]')?.textContent || ''
      try {
        const j = JSON.parse(txt)
        return [
          { label: 'Блок структурованих даних містить валідний JSON', passed: true },
          { label: 'Описано статтю Schema.org із заголовком', passed: String(j['@context']).includes('schema.org') && j['@type'] === 'Article' && Boolean(j.headline) },
        ]
      } catch {
        return [
          { label: 'Блок структурованих даних містить валідний JSON', passed: false },
          { label: 'Описано статтю Schema.org із заголовком', passed: false },
        ]
      }
    },
  },
  {
    id: 12,
    slug: 'jsonld-product',
    title: 'Rich Snippet товару (Product + Offer)',
    category: 'JSON-LD Product',
    difficulty: 'Просунутий',
    story: 'Щоб Google показував ціну товару прямо у пошуковій видачі, опишіть Product із вкладеним offers (price, priceCurrency).',
    task: 'Доповніть JSON-LD товару вкладеним об’єктом пропозиції (offers) із ціною (price) та валютою (priceCurrency).',
    previewMode: 'seo',
    initialCode: `<script type="application/ld+json">\n{\n  "@context": "https://schema.org",\n  "@type": "Product",\n  "name": "Курс Frontend"\n}\n</script>`,
    solution: `<script type="application/ld+json">\n{\n  "@context": "https://schema.org",\n  "@type": "Product",\n  "name": "Курс Frontend",\n  "offers": {\n    "@type": "Offer",\n    "price": "1990",\n    "priceCurrency": "UAH"\n  }\n}\n</script>`,
    hints: ['Додайте поле "offers": { "@type": "Offer", "price": "1990", "priceCurrency": "UAH" }'],
    check: ({ parsedDoc }) => {
      try {
        const j = JSON.parse(parsedDoc?.querySelector('script[type="application/ld+json"]')?.textContent || '')
        return [
          { label: 'Описано товар Schema.org із назвою', passed: j['@type'] === 'Product' && Boolean(j.name) },
          { label: 'Додано пропозицію з ціною та валютою', passed: Boolean(j.offers?.price && j.offers?.priceCurrency) },
        ]
      } catch {
        return [{ label: 'Блок структурованих даних товару має валідний JSON', passed: false }]
      }
    },
  },
  {
    id: 13,
    slug: 'jsonld-faq',
    title: 'Розширений сніпет FAQ (FAQPage)',
    category: 'JSON-LD FAQPage',
    difficulty: 'Просунутий',
    story: 'Схема FAQPage описує питання й відповіді у масиві mainEntity.',
    task: 'Додайте у масив mainEntity схеми FAQPage щонайменше одне питання типу Question із текстом відповіді в acceptedAnswer.',
    previewMode: 'seo',
    initialCode: `<script type="application/ld+json">\n{\n  "@context": "https://schema.org",\n  "@type": "FAQPage",\n  "mainEntity": []\n}\n</script>`,
    solution: `<script type="application/ld+json">\n{\n  "@context": "https://schema.org",\n  "@type": "FAQPage",\n  "mainEntity": [\n    {\n      "@type": "Question",\n      "name": "Чи безкоштовний курс?",\n      "acceptedAnswer": {\n        "@type": "Answer",\n        "text": "Так, усі матеріали відкриті."\n      }\n    }\n  ]\n}\n</script>`,
    hints: ['Додайте у mainEntity об’єкт із "@type": "Question", "name" та "acceptedAnswer": { "@type": "Answer", "text": "..." }.'],
    check: ({ parsedDoc }) => {
      try {
        const j = JSON.parse(parsedDoc?.querySelector('script[type="application/ld+json"]')?.textContent || '')
        const q = j.mainEntity?.[0]
        return [
          { label: 'Описано сторінку FAQ із питанням і відповіддю', passed: j['@type'] === 'FAQPage' && q?.['@type'] === 'Question' && Boolean(q?.acceptedAnswer?.text) },
        ]
      } catch {
        return [{ label: 'Блок структурованих даних FAQ має валідний JSON', passed: false }]
      }
    },
  },
  {
    id: 14,
    slug: 'seo-boss',
    title: 'Фінальний бос: Повний SEO-пакет',
    category: 'Full SEO Boss',
    difficulty: 'Просунутий',
    story: 'Зберіть ідеальний <head> для запуску статті: Google-сніпет + Canonical + Telegram Open Graph + JSON-LD!',
    task: 'Зберіть повний SEO-пакет: заголовок сторінки, мета-опис, канонічне посилання, Open Graph заголовок і обкладинку (og:title, og:image) та валідний блок JSON-LD.',
    previewMode: 'seo',
    initialCode: ``,
    solution: `<title>Повний гід по HTML5 | kostyl.dev</title>\n<meta name="description" content="Вивчайте HTML5, семантику, форми та SEO на реальних інтерактивних іграх." />\n<link rel="canonical" href="https://kostyl.dev/html-css/html-microdata-seo" />\n<meta property="og:title" content="Повний гід по HTML5" />\n<meta property="og:image" content="https://kostyl.dev/og-html.png" />\n<script type="application/ld+json">\n{\n  "@context": "https://schema.org",\n  "@type": "Article",\n  "headline": "Повний гід по HTML5"\n}\n</script>`,
    hints: ['Потрібні 6 елементів: title, meta description, canonical, og:title, og:image та JSON-LD.'],
    check: ({ parsedDoc }) => {
      let ldOk = false
      try {
        const j = JSON.parse(parsedDoc?.querySelector('script[type="application/ld+json"]')?.textContent || '')
        ldOk = Boolean(j['@type'])
      } catch {}
      return [
        { label: 'Додано заголовок, мета-опис і канонічне посилання', passed: Boolean(parsedDoc?.querySelector('title')?.textContent?.trim() && parsedDoc?.querySelector('meta[name="description"]')?.getAttribute('content') && parsedDoc?.querySelector('link[rel="canonical"]')?.getAttribute('href')) },
        { label: 'Налаштовано заголовок і обкладинку для соцмереж', passed: Boolean(parsedDoc?.querySelector('meta[property="og:title"]')?.getAttribute('content') && parsedDoc?.querySelector('meta[property="og:image"]')?.getAttribute('content')) },
        { label: 'Валідний JSON-LD блок', passed: ldOk },
      ]
    },
  },
]
