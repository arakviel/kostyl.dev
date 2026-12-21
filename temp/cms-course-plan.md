# План курсу: `content/23.cms` — Системи управління контентом

Статус: **затверджено (Частина 1 — `01.modern-cms`; стек Частини 2 — Payload CMS 3 + Next.js 16 + PostgreSQL)**. Дата оновлення версій: 2026-12-19.

## Перевірені актуальні версії стеків (станом на грудень 2026)

| Технологія | Актуальна версія | Ключові можливості актуальної версії |
|---|---|---|
| **Publii** | `0.48.3` (build `17587`) | Multi-window для кількох сайтів, вбудований локальний HTTP preview-сервер, конвертація **AVIF** і WebP, оновлений імпортер. |
| **Ghost** | `6.85.0` (Ghost 6) | **The Social Web (ActivityPub / Fediverse)** з коробки, вбудована нативна cookie-free аналітика (**Tinybird**), редактор Koenig (Lexical), Memberships і Newsletters. |
| **Statamic** | `6.45.0` (Laravel `13.48`, PHP `8.4`) + `eloquent-driver 5.14.1` | Переписана Control Panel на **Vue 3 + Pinia + Inertia.js**, Command Palette, **Tailwind CSS v4**, нативні **Passkeys** та **2FA**. |
| **Directus** | `12.7.0` (Directus 12) | **Native Draft & Publishing**, **AI-Assisted Translations** і AI-операції у Flows, JSON Filtering, Live Preview, OAuth 2.1 та **MCP**. |
| **Strapi** | `5.67.0` (Strapi 5) | Document Service API, **Content Releases** (групування й відкладена публікація пакетів змін), Blocks Editor, Draft & Publish, i18n. |
| **Payload CMS** | `3.97.0` + **Next.js `16.5.3`** | Єдиний процес із Next.js App Router, Local API без HTTP-оверхеду, Lexical, Live Preview, multi-tenancy, **MCP-сервер** для AI-воркфлоу. |
| **Keystatic + Astro** | `@keystatic/core 0.6.10`, `@keystatic/astro 6.0.0`, **Astro `7.5.2`** | Git-first CMS без БД, підтримка Astro `5/6/7`, Content Layer API, Vite `8.4.4`, локальний і GitHub PR режими. |
| **Фронтенд-інструменти** | **Vue `3.5.48`**, **Vite `8.4.4`**, **Next.js `16.5.3`** | Використовуються у темах Statamic + Vue, Keystatic + Astro, Payload + Next.js. |

## Рамки та архітектурні рішення

| Питання | Рішення |
|---|---|
| Розташування в репозиторії | `content/23.cms/` із двома семантичними підпапками: `01.modern-cms/` (програма 121 + 4 бонусні CMS) та `02.production-cms/` (програма F2 на сучасному стеку). |
| Гранулярність лекцій | Кожна тема курсу — окрема папка (`NN.slug/`) із `.navigation.yml` та **3–5 детальними `.md` файлами** (за зразком `content/18.web-development/` та `content/01.csharp/11.aspnet/`). |
| Стиль викладу | Скіл `.agents/skills/college-lectures/SKILL.md`: сухий інженерний виклад українською, перше згадування англійських термінів у дужках, без емодзі, без нумерації у заголовках `##`/`###`, без ASCII-графіки, без «води» та заповнювачів. |
| Реальні скріншоти CMS | **Обов'язковий стандарт.** Кожна CMS піднімається локально (Docker Compose, PHP 8.4 / Herd, Node 26 або нативний застосунок `Publii` через `agent-screen`), наповнюється реалістичним українським контентом (без Lorem Ipsum і «Hello World») і знімається у високій роздільності (2x DPI, світла тема, `1440×900`). |
| Рамки та номери на скріншотах | Спільний скрипт `tools/figures/cms/_annotate.py` (Python + Pillow + DejaVu Sans) малює кольорові рамки з палітри скілу (`#2563EB`, `#16A34A`, `#D97706`, `#DC2626`) і пронумеровані кружечки `1`, `2`, `3`… на основі реальних координат DOM-елементів (Playwright) або точних `bbox` (Publii). Безпосередньо під кожним скріншотом подається покроковий нумерований розбір усіх позначених зон. |
| Мова інтерфейсу CMS на скріншотах | **Українська скрізь, де є офіційна локалізація** (`Directus`, `Strapi v5`, `Payload CMS 3`, `Statamic`, `Publii` — за наявності пакету `uk`); **англійська** там, де офіційної української локалізації адмінки немає (`Ghost Admin`, `Keystatic`), але контент і назви полів — українською. |
| Візуалізація схем | **`[HTML]` (основний стандарт)** — HTML+CSS через `tools/figures-html/render.py` (2× Retina, спільний `tools/figures-html/cms/_cms.css`) для всіх структурних схем, ER-діаграм, дерев рішень, матриць і анатомії конфігів/коду; **`[MPL]`** — matplotlib лише там, де потрібні числові осі, графіки залежностей або 2D-карти координат; **`[NB]`** — концептуальні ізометричні ілюстрації через Nano Banana (`image-generator`) для наочних інженерних метафор; **`[UML]`** — PlantUML (`::plant-uml`) для послідовностей запитів; **`[SCR]`** — анотовані скріншоти реальних CMS. |
| Приклади та стенди | `samples/cms/<cms-name>/` — реальні `docker-compose.yml`, конфігурації тем, шаблони, плагіни/розширення, приклади API-запитів та фронтенд-інтеграцій. Усі `::terminal-preview` беруться з реального запуску. |
| Структура кожного файлу | Картки `::card-group` («Зміст», «Технологічний стек», за потреби «Поглиблено») → основний матеріал зі схемами, скріншотами й міні-завданнями «Спробуйте» (`::::accordion`) → «Питання для самоперевірки» → «Шпаргалка» → «Практичні завдання» (наприкінці ключових або фінальних файлів теми). |
| Локальне середовище (перевірено) | Docker `28.5.2` (активний), PHP `8.4.19` + Composer (Laravel Herd), Node `v26.14.0`, `pnpm`, `python3`, `uv`. `Publii` встановлюється через `brew install --cask publii`. |
| Перевірка | Після кожного модуля: запуск `pnpm dev` у `kostyl.dev`, візуальна перевірка відсутності сирих `::`, коректності завантаження всіх PNG, відкриття акордеонів і вкладок, перевірка відсутності емодзі та битих посилань. |

---

## Конвеєр зняття та анотації скріншотів (`tools/figures/cms/`)

Перед написанням перших практичних тем створюється єдиний інструментарій:

1. `tools/figures/cms/_capture.py` — обгортка над Playwright (`uv run --with playwright --with pillow`):
   - відкриває локальний стенд CMS у світлій темі (`1440×900`, `device_scale_factor=2`);
   - чекає стабілізації мережі та шрифтів, виконує потрібні кліки/заповнення форм;
   - зберігає чистий «сирий» PNG у `tools/figures/cms/_raw/<шлях>/` та JSON із реальними `bounding_box()` кожного цільового CSS-селектора.
2. `tools/figures/cms/_annotate.py` — детермінований генератор анотованих PNG у `public/images/cms/<шлях>/`:
   - читає сирий PNG і специфікацію зон (`x, y, w, h, label_num, color, badge_pos`);
   - малює рамку `3px` із легким скругленням і контрастний кружечок із білою цифрою (`1`, `2`, `3`…), перевіряючи, щоб бейджі не перекривали текст і не виходили за межі кадру;
   - додає тонку рамку `1px #CBD5E1` навколо всього скріншота, щоб білі інтерфейси CMS не зливалися з білим фоном сторінки `kostyl.dev`.
3. Для `Publii` (Electron desktop app): встановлення `brew install --cask publii`, запуск на віртуальному дисплеї (`agent-screen`), зняття чистих скріншотів вікна у `_raw/modern-cms/publii-*` та прогонка через той самий `_annotate.py`.

Формат вставки скріншота у лекцію:

```markdown
![Головна панель керування Statamic: навігація, колекції та швидкі дії](/images/cms/modern-cms/statamic-intro/01-cp-dashboard.png){.wide-img}

1. **Бокове меню навігації (Collections, Taxonomies, Assets)** — ...
2. **Панель швидкого пошуку (`Cmd+K` / `Ctrl+K`)** — ...
3. **Віджети огляду контенту** — ...
```

---

## Частина 1. Підпапка `content/23.cms/01.modern-cms/` (Програма 121 + Бонусні CMS)

Позначки: **[П]** — обов'язковий пункт програми 121, **[+]** — поглиблений матеріал (`:::::deep-dive`), **[SCR]** — реальний скріншот із рамками та номерами, **[MPL]** — matplotlib-схема, **[HTML]** — HTML+CSS-схема коду/конфігурації, **[UML]** — PlantUML-діаграма.

---

### Тема 1. Види CMS та сфери застосування. Статичні CMS — `01.cms-types-and-static/`

*Демо-контекст: оглядові порівняння, реальні інтерфейси кількох класів CMS для наочності.*

#### `01.what-is-cms.md` — Що таке CMS і яку задачу вона розв'язує
- [П] Проблема оновлення контенту в ручних HTML-сайтах: розрив між розробником і контент-менеджером.
- [П] Розділення контенту, структури даних, логіки та візуального представлення.
- [П] Базові підсистеми будь-якої CMS: сховище даних, адмін-панель (CMA — Content Management Application), механізм доставки контенту (CDA — Content Delivery Application), медіа-менеджер, контроль доступу.
- [П] Життєвий цикл матеріалу: чернетка (*draft*) → рев'ю → запланована публікація → опубліковано → архів.
- [MPL] Архітектура CMA vs CDA; [MPL] Життєвий цикл публікації контенту.

#### `02.cms-classification-architecture.md` — Класифікація CMS за архітектурою
- [П] Чотири базові архітектурні класи:
  1. Традиційні монолітні (coupled) CMS (БД + серверний рендеринг у єдиному застосунку).
  2. Flat-file CMS (YAML/Markdown у файловій системі + Git замість обов'язкової БД).
  3. Статичні генератори та Desktop/Git-driven static CMS (пререндеринг HTML під час build).
  4. Headless / API-first CMS (контент як JSON через REST/GraphQL/SDK для довільного фронтенду).
- [П] Зведення способів зберігання: реляційна БД, SQLite, файли YAML/Markdown, хмарний Content Lake.
- [+] Hybrid / Composable CMS (коли одна платформа дає і серверний рендеринг, і Headless API — міст до Ghost і Statamic).
- [MPL] Порівняльна матриця 4 класів CMS (шлях HTTP-запиту в кожному класі); [UML] Порівняння запиту до coupled CMS vs статичного сайту на CDN.

#### `03.static-cms-and-jamstack.md` — Статичні CMS та архітектура Jamstack
- [П] Поняття статичного вебсайту vs динамічної генерації на кожен запит.
- [П] Архітектура Jamstack (JavaScript, APIs, Markup): пререндеринг (*pre-rendering*), деплой на CDN, атомарні релізи, відсутність поверхні атак на серверну БД.
- [П] Підтипи статичних інструментів: CLI-генератори (Hugo, Eleventy, Astro), Git-based CMS (Keystatic, Decap), Desktop-driven static CMS (Publii).
- [П] Обмеження статики: форми, пошук, автентифікація, кошик, час збірки на десятках тисяч сторінок; як ці обмеження закривають зовнішніми API та serverless-функціями.
- [MPL] Порівняння TTFB та точок відмови: сервер + PHP + MySQL vs CDN зі статичним HTML; [UML] Конвеєр build-time генерації та атомарного деплою на CDN.

#### `04.choosing-a-cms.md` — Як обирати CMS під реальну задачу
- [П] Інженерна матриця вибору: тип сайту (лендінг, блог, медіапортал, корпоративний сайт, документація, e-commerce), команда, бюджет, вимоги до безпеки, SEO та частоти оновлень.
- [П] Коли CMS взагалі не потрібна (простий статичний лендінг або кастомний вебзастосунок на фреймворку).
- [П] Карта технологій цього курсу: навіщо вивчаємо послідовно Publii → Ghost → Statamic (+ бонусні Directus, Strapi, Payload, Keystatic).
- [MPL] Дерево рішень вибору типу CMS; [MPL] Карта курсу за рівнем складності та гнучкості.

---

### Тема 2. Desktop-driven static CMS — Publii — `02.publii-intro/`

*Локальний стенд: нативний `Publii 0.48.3` на macOS (`brew install --cask publii`), демо-сайт портфоліо/блогу ІТ-розробника «Код і Нотатки».*

#### `01.desktop-driven-concept.md` — Модель Desktop-driven static CMS
- [П] Чим desktop-driven CMS відрізняється від веб-адмінки та CLI-генераторів (Hugo/Astro).
- [П] Робота офлайн: редагування на ПК, локальний SQLite, генерація готового HTML/CSS/JS та синхронізація лише змінених файлів на хостинг.
- [П] Переваги безпеки (нульова адмінка на сервері, неможливість SQLi або злому пароля панелі на продакшені) та обмеження (складна одночасна робота великої редакції, прив'язка до локальних файлів або хмарної синхронізації папки `sites/`).
- [MPL] Схема «Локальний ПК (Publii + SQLite + теми) → Build (`output/`) → Синхронізація → Сервер/CDN».

#### `02.installation-and-workspace.md` — Встановлення Publii та анатомія робочого простору
- [П] Встановлення Publii на Windows, macOS, Linux (`::tabs`).
- [П] Створення першого сайту: майстер створення, вибір імені, іконки та кольору профілю.
- [П] Детальний розбір головного інтерфейсу Publii: бокова панель розділів, перемикач сайтів, кнопка Preview, кнопка Sync, налаштування застосунку (App Settings: мова інтерфейсу, розташування папки сайтів, бекапи).
- [SCR] Вікно створення першого сайту з рамками `1–4` (назва, автор, іконка, підтвердження);
- [SCR] Головний інтерфейс Publii (Dashboard / Posts) із рамками `1–7` (перемикач сайтів, меню розділів, список постів, фільтри, кнопка «Add new post», «Preview your changes», «Sync your website»);
- [SCR] App Settings із рамками `1–4` (папка зберігання сайтів, резервні копії, мова/тема, редактор за замовчуванням).

#### `03.project-structure-and-sqlite.md` — Внутрішня структура проєкту та локальна БД SQLite
- [П] Файлова структура папки сайту (`input/`, `output/`, `input/db.sqlite`, `input/config/`, `input/media/`, `input/themes/`).
- [П] Реальна інспекція `db.sqlite` (таблиці `posts`, `tags`, `posts_tags`, `authors`, `posts_additional_data`) — як Publii зберігає метадані та чернетки.
- [П] Резервне копіювання проєкту та командна робота через синхронізацію папки `sites/` (Dropbox / Google Drive / OneDrive / Git) і чому одночасне відкриття ламає SQLite.
- [SCR] Інтерфейс розділу Tools → Backups у Publii з рамками `1–3`;
- [MPL] Карта директорій `input/` vs `output/` та схема таблиць `db.sqlite`;
- [HTML] Структура `input/config/site.config.json` із підсвіткою ключових секцій.

#### `04.themes-and-customization.md` — Теми оформлення, Handlebars і Theme Settings
- [П] Встановлення безкоштовних і сторонніх тем (Marketplace / ZIP-імпорт у Themes).
- [П] Налаштування теми (Theme Settings): кольорова схема, типографіка, макет списку постів, хедер/футер, кастомний CSS (`Custom CSS` без правки файлів теми).
- [+] Анатомія теми Publii: `config.json`, `index.hbs`, `post.hbs`, `partials/`, `assets/` і механізм override-файлів (власні правки, які не затираються при оновленні теми).
- [SCR] Екран Themes (встановлені теми + імпорт) із рамками `1–4`;
- [SCR] Екран Theme Settings (розділи налаштувань і кастомні опції) із рамками `1–5`;
- [SCR] Вкладка Tools → Custom CSS із прикладом переозначення змінних.

---

### Тема 3. Повний цикл побудови статичного вебсайту — `03.publii-full-cycle/`

*Локальний стенд: Publii, повне наповнення сайту «Код і Нотатки» (статті, сторінки, теги, меню, зображення, SEO, локальний preview).*

#### `01.content-editors.md` — Три редактори Publii: Block Editor, WYSIWYG, Markdown
- [П] Порівняння трьох редакторів, коли обирати кожен і чому редактор фіксується за конкретним постом при створенні.
- [П] Block Editor (блоки тексту, заголовків, коду, галерей, цитат, розділювачів, вбудовування HTML).
- [П] WYSIWYG (TinyMCE) та Markdown Editor (швидкий набір технічних статей, сніпети коду).
- [SCR] Вибір редактора та вікно Block Editor із рамками `1–6` (додавання блоку, форматування, заголовок, статус чернетки, бічна панель параметрів, збереження/прев'ю);
- [SCR] Вікно Markdown Editor із живим прев'ю та рамками `1–4`.

#### `02.posts-pages-tags-authors.md` — Пости, сторінки, теги та автори
- [П] Різниця між Posts (хронологічна стрічка, теги, RSS) та Pages (ієрархічні статичні сторінки: «Про проєкт», «Контакти», батьківська/дочірня сторінка).
- [П] Статуси публікації: `Published`, `Draft`, `Featured`, `Hidden`, `Excluded from homepage`.
- [П] Організація таксономії через Tags (головний тег, опис тегу, зображення тегу, приховані теги для системної фільтрації) та профілі Authors.
- [SCR] Бічна панель Post Settings (Status, Tags, Featured image, Slug, Other options) із рамками `1–6`;
- [SCR] Екран Tags та форма редагування тегу з рамками `1–4`;
- [SCR] Екран Authors із рамками `1–3`.

#### `03.media-and-responsive-images.md` — Медіафайли, оптимізація зображень, WebP і AVIF
- [П] Завантаження та вставка зображень, галерей і локальних файлів (`File Manager` / `media/files/`).
- [П] Автоматична генерація responsive-варіантів (`srcset`, `sizes`), конвертація у **WebP** та **AVIF** (нове в Publii `0.48`), якість стиснення та `loading="lazy"`.
- [П] Типові помилки: завантаження 8-мегабайтних PNG, відсутність `alt`-тексту, роздування `output/media/`.
- [SCR] Розділ Site Settings → Website Speed / Responsive Images (формати WebP/AVIF) із рамками `1–4`;
- [MPL] Схема генерації набору розмірів `srcset` із одного вихідного зображення.

#### `04.menus-and-site-settings.md` — Навігація, меню та базові налаштування сайту
- [П] Конструктор меню (Menus): створення головного та футерного меню, вкладені підменю, типи посилань (Post, Page, Tag, External URL, Text separator), прив'язка до позицій теми (`Theme positions`).
- [П] Site Settings: назва сайту, мова/локаль, формат URL (`Pretty URLs`), пагінація, RSS/JSON Feed, GDPR Cookie Banner.
- [SCR] Екран Menus із вкладеною структурою пунктів та рамками `1–5`;
- [SCR] Екран Site Settings (Basic Settings + URLs + GDPR) із рамками `1–5`.

#### `05.seo-plugins-and-local-preview.md` — SEO, плагіни Publii та локальна перевірка збірки
- [П] Налаштування SEO у Publii: `meta title`, `meta description`, `canonical`, `robots`, `sitemap.xml`, Open Graph / Twitter Cards, мікророзмітка JSON-LD.
- [П] Плагіни Publii (`Tools → Plugins`): підсвітка синтаксису (Syntax Highlighter), пошук по статичному сайту (Static Search), оптимізація/інтеграції.
- [П] Локальна генерація сайту (`Preview your changes`) через вбудований локальний HTTP preview-сервер Publii `0.48`, робота з кількома вікнами (multi-window), інспекція згенерованого HTML у `output/` та перевірка якості в Chrome DevTools (Lighthouse: Performance, Accessibility, Best Practices, SEO).
- [SCR] Вкладка SEO у Site Settings та Post Settings із рамками `1–5`;
- [SCR] Згенерований сайт «Код і Нотатки» у браузері + панель DevTools Lighthouse із рамками `1–4`.

---

### Тема 4. Розгортання промислової версії на сервері — `04.static-deployment/`

*Локальний стенд + реальні конфіги деплою (`samples/cms/deploy/`): Publii Server settings, Nginx/Caddy у Docker для тестування заголовків кешування та HTTPS, GitHub Actions YAML.*

#### `01.hosting-models-for-static.md` — Моделі хостингу для статичних сайтів
- [П] Порівняння платформ: GitHub Pages, Netlify, Cloudflare Pages, Vercel, Amazon S3 + CloudFront, класичний хостинг / VPS (FTP/SFTP/Rsync).
- [П] Як працює CDN (Edge-вузли, Anycast, інвалідація кешу при деплої).
- [П] Критерії вибору: ліміти трафіку, підтримка кастомних доменів, швидкість білду, вартість, підтримка редиректів і заголовків безпеки.
- [MPL] Схема доставки статичного сайту через CDN (Origin → Edge POP → браузер користувача);
- [MPL] Порівняльна таблиця платформ деплою за лімітами та функціями.

#### `02.publii-sync-and-sftp.md` — Вбудована синхронізація Publii: GitHub Pages, Netlify, SFTP
- [П] Налаштування розділу **Server** у Publii для GitHub Pages (Personal Access Token / fine-grained token, гілка `gh-pages` / `main`), Netlify (Site ID + API Token), Cloudflare R2 / S3 та SFTP (SSH-ключі замість пароля).
- [П] Механізм інкрементальної синхронізації (`files.publii.json`): чому Publii завантажує лише змінені файли, як перевірити з'єднання (`Test connection`) та що робити при розсинхронізації.
- [SCR] Екран Server у Publii (вибір протоколу: GitHub Pages, Netlify, S3, SFTP, Manual) із рамками `1–5`;
- [SCR] Форма налаштування GitHub Pages / SFTP у Publii (поля токена/ключа, Test connection) із рамками `1–5`;
- [UML] Послідовність інкрементальної синхронізації Publii з віддаленим сервером.

#### `03.dns-https-and-headers.md` — Домени, DNS-записи, HTTPS та HTTP-заголовки
- [П] Прив'язка власного домену: `A`, `AAAA`, `CNAME`, `TXT`-записи, apex-домен vs `www`, перевірка через `dig` / `nslookup` (реальні виводи у `::terminal-preview`).
- [П] Автоматичний TLS/HTTPS (Let's Encrypt, ACME, примусовий редирект HTTP → HTTPS, HSTS).
- [П] Кешування (`Cache-Control: public, max-age=31536000, immutable` для версіонованих асетів vs `no-cache` / `max-age=0, must-revalidate` для HTML), заголовки безпеки (`CSP`, `X-Content-Type-Options`, `Referrer-Policy`) та редиректи (`_redirects`, `_headers` у Netlify / Cloudflare Pages).
- [HTML] Анатомія файлу `_headers` і `_redirects` із підсвіткою правил;
- [MPL] Діаграма резолвінгу DNS та встановлення HTTPS-з'єднання.

#### `04.cicd-and-production-audit.md` — Автоматизація деплою (CI/CD) та чеклист запуску
- [П] Ручний експорт (`Manual deployment` → ZIP/папка) + автоматизована публікація через GitHub Actions.
- [П] Локальна перевірка продакшен-збірки в Docker (`nginx` / `caddy` із реальними заголовками), перевірка битих посилань, перевірка `sitemap.xml`, `robots.txt` та Open Graph прев'ю.
- [+] Чеклист промислового релізу: моніторинг доступності, аналітика без cookies (Plausible / Umami), відкат релізу (*rollback*).
- [HTML] Анатомія workflow `.github/workflows/deploy.yml`;
- [UML] Конвеєр CI/CD: `git push` → перевірка посилань/HTML → публікація → інвалідація CDN.

---

### Тема 5. Website-driven static / headless CMS — Ghost — `05.ghost-architecture/`

*Локальний стенд: **Ghost 6 (`6.85.0`)** у Docker (`samples/cms/ghost/docker-compose.yml` із MySQL 8 + Mailpit для тестування листів), демо-медіапортал «DevPulse».*

#### `01.ghost-architecture-and-ecosystem.md` — Архітектура Ghost і місце серед сучасних CMS
- [П] Що таке Ghost: Node.js-платформа для видавничих сайтів, техноблогів, розсилок і платних підписок.
- [П] Гібридна природа Ghost: працює і як повноцінний сайт із Handlebars-темами (coupled), і як Headless CMS через Content API + Admin API + Webhooks (для Astro/Next/Nuxt/Vue).
- [П] Внутрішня будова: Express/Node.js ядро, ORM Bookshelf/Knex, SQLite (dev) / MySQL 8 (production), поштовий модуль (SMTP / Mailgun), інтеграція зі Stripe.
- [MPL] Архітектура Ghost: Admin Client (Ember/React) ↔ Core API ↔ DB + Frontend (Handlebars або Headless клієнт).

#### `02.docker-setup-and-admin-panel.md` — Локальний запуск у Docker та огляд Ghost Admin
- [П] Запуск Ghost локально двома способами (`::tabs`): Docker Compose (Ghost + MySQL 8 + Mailpit — рекомендовано) та `ghost-cli` (`ghost install local`).
- [П] Початкове налаштування (`/ghost/`): створення облікового запису власника (*Site Owner*), базова конфігурація, підключення локального Mailpit для перегляду системних листів.
- [П] Навігація в Ghost Admin: Dashboard, View site, Posts (Drafts / Scheduled / Published), Pages, Tags, Members, Settings.
- [SCR] Екран першого входу / онбордингу Ghost із рамками `1–4`;
- [SCR] Головний Dashboard Ghost Admin (статистика, бокове меню, швидке створення поста) із рамками `1–6`;
- [SCR] Розділ Settings (General, Design & branding, Navigation, Membership, Integrations) із рамками `1–6`.

#### `03.koenig-editor-and-content-modeling.md` — Редактор Koenig, картки та організація контенту
- [П] Редактор **Koenig** (на базі Lexical): робота з картками (`/image`, `/code`, `/callout`, `/bookmark`, `/toggle`, `/gallery`, `/html`, `/markdown`, `/button`, `/signup`).
- [П] Post Settings: URL slug, дата публікації (відкладена публікація), Tags (публічні vs внутрішні `#internal-tag` для керування логікою теми!), Excerpt, Authors, Post access (Public / Members only / Paid-members only), Code injection для конкретної статті, SEO/Social-картки.
- [SCR] Редактор Koenig із відкритим меню карток `/` та вставленими блоками (код, callout, зображення) — рамки `1–6`;
- [SCR] Бокова панель Post Settings (Slug, Publish date, Tags із `#internal`, Access, Meta data) — рамки `1–7`;
- [SCR] Сторінка Tags (Public tags vs Internal tags) із рамками `1–3`.

#### `04.roles-memberships-and-newsletters.md` — Ролі редакції, Members, розсилки, Native Analytics і Social Web (Ghost 6)
- [П] Матриця ролей у Ghost Staff: Owner, Administrator, Editor, Author, Contributor — що саме може кожна роль.
- [П] Вбудована система **Members** та **Tiers** (безкоштовні та платні підписки), Portal UI (реєстрація/вхід через magic link на email — демонструємо з реальним листом у Mailpit!).
- [П] Розсилки (Newsletters): перетворення публікації на email-лист прямо при натисканні Publish («Publish and email», «Publish only», «Email only»).
- [+] Ключові можливості **Ghost 6**: вбудована cookie-free веб-аналітика (на базі Tinybird, об'єднана з конверсіями розсилок і підписок) та **The Social Web (ActivityPub / Fediverse)** — публікація отримує власний federated-профіль (`@name@domain`), на який можна підписуватися з Mastodon, Bluesky, Threads.
- [SCR] Екран Settings → Staff (запрошення користувачів і матриця ролей) із рамками `1–4`;
- [SCR] Екран Members та Analytics у Ghost 6 із рамками `1–4`;
- [SCR] Модальне вікно Publish Flow (вибір веб + розсилка, аудиторія, відкладений час) + перехоплений лист у Mailpit — рамки `1–4`.

---

### Тема 6. Побудова сучасного контентного вебсайту на Ghost — `06.ghost-content-site/`

*Локальний стенд: Ghost у Docker + власна мінімальна навчальна тема у `samples/cms/ghost/devpulse-theme/` + скрипт перевірки `gscan` + клієнтські запити до Content API.*

#### `01.theme-anatomy-and-handlebars.md` — Структура теми Ghost і шаблонізатор Handlebars
- [П] Анатомія теми: `package.json`, `default.hbs`, `index.hbs`, `post.hbs`, `page.hbs`, `tag.hbs`, `author.hbs`, `partials/`, `assets/`.
- [П] Контексти шаблонів (`home`, `index`, `post`, `page`, `tag`, `author`) і базові хелпери Handlebars: `{{!< default}}`, `{{{body}}}`, `{{ghost_head}}`, `{{ghost_foot}}`, `{{#foreach posts}}`, `{{#if}}`, `{{img_url}}`, `{{date}}`, `{{tags}}`, `{{navigation}}`.
- [П] Налаштування кастомних опцій теми через `config.custom` у `package.json` (з'являються прямо в Ghost Admin → Design!).
- [HTML] Анатомія `post.hbs` та `package.json` (`config.custom`, `image_sizes`) із підсвіткою хелперів;
- [SCR] Панель Settings → Design & branding із власними налаштуваннями з `package.json` — рамки `1–4`.

#### `02.dynamic-routing-yaml.md` — Динамічна маршрутизація (`routes.yaml`)
- [П] Три секції `routes.yaml`: `routes` (статичні адреси з кастомним шаблоном), `collections` (розділення контенту на незалежні потоки, наприклад `/blog/` та `/news/` за фільтром `tag:news` без дублювання URL), `taxonomies` (структура URL для тегів і авторів).
- [П] Фільтрація через `filter` (NQL — Node Query Language: `tag:guides+featured:true`, `tag:-news`), кастомні дані `data:` у маршруті, завантаження та скачування `routes.yaml` через Ghost Admin → Labs.
- [HTML] Анатомія `routes.yaml` із підсвіткою `routes`, `collections`, `permalink`, `filter`, `template`;
- [SCR] Розділ Settings → Labs (завантаження `routes.yaml` та `redirects.yaml`) із рамками `1–3`;
- [MPL] Схема маршрутизації URL у Ghost (запит → `routes` → `collections` → `taxonomies` → вибір `.hbs`).

#### `03.theme-validation-and-assets.md` — Валідація тем (`gscan`), `get`-хелпер і продуктивність
- [П] Хелпер `{{#get "posts" filter="..." limit="3" include="tags,authors"}}` для виведення пов'язаних статей і блоків на головній.
- [П] Перевірка теми офіційним валідатором **`gscan`** (реальний вивід у `::terminal-preview`: помилки, попередження, сумісність із версією Ghost).
- [П] Збірка асетів, оптимізація зображень (`image_sizes` у `package.json`), завантаження ZIP-архіву теми в Admin Panel або автодеплой теми через GitHub Action (`TryGhost/action-deploy-theme`).
- [SCR] Екран Design → Change theme → Installed themes (завантаження та активація кастомної теми) із рамками `1–4`;
- [SCR] Публічний вигляд власної теми «DevPulse» у браузері (головна + сторінка статті) із рамками `1–5`.

#### `04.content-and-admin-api.md` — Headless-режим: Content API, Admin API та Webhooks
- [П] Створення Custom Integration у Ghost Admin: отримання `Content API Key`, `Admin API Key` та `API URL`.
- [П] Запити до Content API (`/ghost/api/content/posts/?key=...&include=tags,authors&filter=...`): пагінація, вибірка полів (`fields`), NQL-фільтри, офіційний SDK `@tryghost/content-api`.
- [П] Admin API (JWT-підпис ключем `id:secret`) для програмного створення/оновлення постів і міграцій.
- [П] Webhooks (події `post.published`, `post.updated`, `site.changed`): автоматичний запуск перебілду статичного фронтенду на Astro/Vue/Nuxt.
- [SCR] Екран Settings → Integrations → Add custom integration (ключі Content/Admin API + блок Webhooks) із рамками `1–5`;
- [UML] Послідовність Headless-оновлення: Редактор публікує пост у Ghost → Webhook `post.published` → CI/CD або фронтенд оновлює сторінку через Content API.

#### `05.ghost-production-and-migration.md` — Резервне копіювання, експорт/імпорт та міграція контенту
- [П] Експорт і імпорт контенту в JSON (`Settings → Labs` / `Migration`), перенесення зображень і редиректів (`redirects.yaml`).
- [П] Продакшен-конфігурація Ghost (`config.production.json`, reverse proxy Nginx/Caddy, MySQL 8, бекапи БД + `content/images/`).
- [SCR] Екран Settings → Migration / Labs (експорт JSON, імпорт, видалення контенту) із рамками `1–3`.

---

### Тема 7. CMS-система загального призначення — Statamic — `07.statamic-intro/`

*Локальний стенд: **Statamic 6 (`6.45.0`)** на **Laravel 13 + PHP 8.4** + Composer (Laravel Herd / `php artisan serve`) у `samples/cms/statamic-demo/`, українська локалізація CP (`uk`) + український демо-проєкт «ІТ-Академія / Портал курсів».*

#### `01.statamic-philosophy-and-laravel.md` — Філософія Statamic 6 і база Laravel 13
- [П] Що таке Statamic 6: сучасна CMS як Laravel-пакет (`statamic/cms 6.x`), яка зберігає контент у плоских файлах за замовчуванням і за потреби перемикається на реляційну БД.
- [П] Архітектурне оновлення **Statamic 6**: Control Panel переписано на **Vue 3 + Pinia + Inertia.js**, підтримка **Tailwind CSS v4**, вбудована **Command Palette** (`Cmd+K`), нативна безпека (**Passkeys / біометрія та 2FA**).
- [П] Модель ліцензування: **Solo** (безкоштовно для 1 користувача, 1 сайту, ідеально для навчання та портфоліо) vs **Pro** (команда, ролі, мультисайт, Git-автоматизація, ревізії).
- [П] Чому Statamic сильніший за класичні PHP-CMS: повноцінна архітектура Laravel (Service Container, Blade, Eloquent, Queues, Middleware, Artisan CLI), чистий Git-workflow, відсутність спагеті-глобалів.
- [MPL] Архітектура Statamic 6 поверх Laravel 13 (Request → Laravel Router → Statamic Routing/Stache → Antlers/Blade або API).

#### `02.installation-and-cli.md` — Встановлення, середовище PHP/Composer і CLI `php please`
- [П] Вимоги: PHP 8.3/8.4, Composer 2, Node.js (Vite). Локальне середовище на Windows (Laragon / Laravel Herd), macOS (Laravel Herd / Valet), Linux/універсально (Docker / Sail) (`::tabs`).
- [П] Створення проєкту (`composer create-project statamic/statamic` або `statamic new`), створення суперкористувача (`php please make:user`), огляд ключових команд `php please` (`list`, `stache:refresh`, `static:clear`, `support:details`).
- [П] Огляд структури директорій: `content/`, `resources/blueprints/`, `resources/views/`, `resources/users/`, `config/statamic/`, `public/assets/`.
- [MPL] Карта директорій Statamic-проєкту (де живуть дані, схеми, шаблони й конфігурація).

#### `03.control-panel-tour.md` — Знайомство з Control Panel (CP)
- [П] Вхід у `/cp`, перемикання мови інтерфейсу на українську (`uk`), структура панелі керування.
- [П] Основні розділи CP: Dashboard (віджети), Content (Collections, Navigations, Taxonomies, Assets, Globals), Fields (Blueprints, Fieldsets), Tools (Forms, Updates, Addons, Utilities: Cache, Search, Git), Users.
- [SCR] Екран входу та головний Dashboard Statamic CP із рамками `1–6`;
- [SCR] Бокова навігація CP (Content / Fields / Tools / Users) із рамками `1–5`;
- [SCR] Розділ Utilities (Cache Manager, Search, PHP Info) із рамками `1–4`.

#### `04.first-pages-and-globals.md` — Перші сторінки, дерева структури та Globals
- [П] Колекція `Pages` зі структурованим деревом (*Structure / Tree*), зміна порядку перетягуванням, вкладені URL (`/courses/web/cms`).
- [П] `Globals` (глобальні налаштування сайту: контакти, футер, соцмережі, логотип) та `Navigations` (окремі меню для хедера й футера).
- [SCR] Дерево колекції `Pages` у Statamic CP (перетягування, вкладеність, статуси) із рамками `1–5`;
- [SCR] Екран `Globals` та `Navigations` із рамками `1–4`.

---

### Тема 8. Ключові концепції Statamic: Blueprints, макети та шаблони — `08.statamic-blueprints-templates/`

*Локальний стенд: розширення `statamic-demo` колекціями `Courses`, `Articles`, таксономією `Categories`, асетами та шаблонами Antlers.*

#### `01.collections-taxonomies-assets.md` — Collections, Taxonomies та Assets
- [П] **Collections**: упорядковані (`orderable` — дерево сторінок), датовані (`dated` — новини/блог) та прості (каталог курсів, команда); шаблони маршрутів (`route: '/courses/{slug}'`).
- [П] **Taxonomies** і Terms: категорії, теги, рівні складності, прив'язка таксономій до однієї або кількох колекцій.
- [П] **Asset Containers**: локальний диск (`public/assets`) vs S3, фокусна точка (*Focal Point*) на зображенні, інтеграція з Glide для авторесайзу та WebP.
- [SCR] Конфігурація Collection (`Courses`: Route, Structure, Taxonomies, Publish behavior) із рамками `1–5`;
- [SCR] Екран Asset Container із завантаженими зображеннями та редактором Focal Point — рамки `1–4`.

#### `02.blueprints-and-fieldsets.md` — Blueprints і Fieldsets: моделювання контенту
- [П] Що таке **Blueprint**: декларативна схема полів у YAML (`resources/blueprints/collections/...`), вкладки (*Tabs*), секції, умовна видимість полів (`if` / `unless`), валідація Laravel (`required`, `max:160`).
- [П] **Fieldsets**: перевикористовувані набори полів (наприклад, `seo.yaml` — підключається в Pages, Articles і Courses одним імпортом).
- [П] Огляд основних Fieldtypes: Text, Textarea, Markdown, Assets, Entries (зв'язки між колекціями), Terms, Toggle, Date, Select, Grid.
- [SCR] Конструктор Blueprint у Statamic CP (вкладки, секції, додавання поля, налаштування ширини й валідації) із рамками `1–6`;
- [SCR] Екран Fieldsets (перевикористовуваний SEO-fieldset) із рамками `1–3`;
- [HTML] Відповідність візуального Blueprint файлу `resources/blueprints/collections/courses/course.yaml`.

#### `03.bard-and-replicator.md` — Конструктори сторінок: Bard і Replicator
- [П] **Replicator** (повторювані типізовані набори — *Sets*): побудова модульних лендингів («Hero», «Переваги», «FAQ», «CTA») без того, щоб редактор ламав верстку.
- [П] **Bard**: блоковий rich-text редактор (на базі ProseMirror/Tiptap), який дозволяє вставляти ті самі структуровані Sets (таблиця, callout, галерея, блок коду) прямо між абзацами тексту.
- [П] Порівняння: коли використовувати Markdown, коли Bard, а коли Replicator.
- [SCR] Редагування запису з полем Bard (вставка кастомного Set усередину тексту) із рамками `1–5`;
- [SCR] Редагування лендингу з полем Replicator (згортання й перетягування секцій) із рамками `1–4`.

#### `04.antlers-templating.md` — Шаблонізатор Antlers: теги, модифікатори та макети
- [П] Layout `resources/views/layout.antlers.html` і `{{ template_content }}`, partials (`{{ partial:header }}`).
- [П] Виведення змінних, умов, циклів, тегів `{{ collection:courses limit="6" sort="date:desc" paginate="true" }}`, виведення Bard/Replicator через `{{ if type == "hero" }}` або динамічний `{{ partial src="sets/{type}" }}`.
- [П] Модифікатори (*Modifiers*): `{{ title | upper }}`, `{{ content | truncate:160:... }}`, `{{ image | glide:width="800" :format="webp" }}`, `{{ date | iso_format:"D MMMM YYYY" }}`.
- [HTML] Анатомія шаблону `courses/index.antlers.html` із підсвіткою тегів, параметрів і модифікаторів;
- [MPL] Схема рендерингу сторінки в Statamic (Layout + View + Partials + Glide).

#### `05.blade-and-antlers-comparison.md` — Blade vs Antlers та інтеграція з Laravel-контролерами
- [П] Як використовувати Laravel Blade (`*.blade.php`) у Statamic: коли Blade кращий за Antlers (складна PHP-логіка, Blade-компоненти, існуючий Laravel-код, Livewire).
- [П] Поєднання стандартного роутингу Statamic із кастомними маршрутами Laravel (`routes/web.php` + `Statamic\View\View`).
- [+] Огляд `Peak` та starter kits Statamic.
- [MPL] Порівняння синтаксису та сфери застосування Antlers vs Blade.

---

### Тема 9. Вебсайт на плоских файлах у Statamic — `09.statamic-flat-file/`

*Локальний стенд: `statamic-demo` у режимі flat-file із формами, пошуком, Static Caching та Git-репозиторієм.*

#### `01.yaml-markdown-storage.md` — Формат зберігання YAML + Markdown (Front Matter)
- [П] Як виглядає реальний запис у `content/collections/courses/cms-basics.md`: UUID (`id`), системні метадані (`blueprint`, `updated_by`, `updated_at`), кастомні поля, Bard-масив і Markdown-тіло.
- [П] Зберігання таксономій, навігацій, глобальних змінних та користувачів (`users/*.yaml`).
- [П] Плюси та обмеження плоских файлів (ідеальні диффи, нульові SQL-запити при читанні, миттєве клонування середовища; межі масштабування на десятках тисяч записів).
- [HTML] Анатомія реального файлу `content/collections/articles/first-post.md` із підсвіткою YAML Front Matter і тіла.

#### `02.stache-index-internals.md` — Індекс Stache: як Statamic працює швидко без БД
- [П] Проблема сканування тисяч `.md`-файлів на кожен запит і як її вирішує **Stache** (файловий/Redis-індекс у `storage/framework/cache/stache/`).
- [П] Stache Stores (`entries`, `terms`, `assets`, `users`, `navigation`, `globals`), Watcher у dev-режимі (`STATAMIC_STACHE_WATCHER=true` vs `false` у production), команди `php please stache:warm`, `stache:clear`, `stache:refresh`.
- [MPL] Схема роботи Stache: плоскі файли на диску → індексація в кеш → швидкий пошук і фільтрація записів.

#### `03.git-workflow-and-revisions.md` — Git-workflow для контенту та версіонування
- [П] Версіонування контенту разом із кодом: гілки, Pull Requests, code review змін у Blueprints та статтях, миттєвий відкат.
- [П] Розділення змін розробника (`resources/`, `config/`) і контент-менеджера (`content/`): як уникнути merge-конфліктів.
- [+] Statamic Git Integration (Pro): автоматичні коміти при збереженні в CP (`config/statamic/git.php`) та Revisions (історія версій одного запису).
- [SCR] Розділ Utilities → Git у Statamic CP (або реальний `git diff` після редагування запису в CP) із рамками `1–4`;
- [UML] Потік роботи команди: Редактор зберігає в CP → автокоміт/гілка → CI → деплой.

#### `04.forms-and-search.md` — Форми зворотного зв'язку та повнотекстовий пошук
- [П] Створення форми (`Tools → Forms`) з власним Blueprint (валідація, honeypot проти спаму, email-сповіщення у Mailpit, збереження заявок у `storage/forms/` або експорт у CSV/JSON).
- [П] Пошукові індекси (`config/statamic/search.php`): вбудований Comb-драйвер (працює з коробки на плоских файлах) vs Algolia/Meilisearch для великих сайтів; оновлення `php please search:update --all`.
- [SCR] Конструктор форми та перегляд отриманих заявок (`Submissions`) у Statamic CP — рамки `1–5`;
- [SCR] Розділ Utilities → Search (стан індексів і перебудова) із рамками `1–3`.

#### `05.static-caching.md` — Статичне кешування: Half-Measure та Full-Measure
- [П] Стратегії Static Caching (`config/statamic/static_caching.php`):
  - **Half-Measure**: PHP-рівень кешує готовий HTML, але запит ще проходить через PHP/Laravel.
  - **Full-Measure**: Nginx/Caddy віддає готовий `.html` із `public/static/` напряму, минаючи PHP (TTFB < 5 мс!).
- [П] Правила автоматичної інвалідації кешу при редагуванні запису (`invalidation: rules`) та динамічні «острівці» `{{ nocache }}` (CSRF-токени форм, ім'я авторизованого користувача).
- [MPL] Порівняння шляху запиту: без кешу vs Half-Measure vs Full-Measure (Nginx → `public/static/`);
- [HTML] Конфігурація `static_caching.php` + фрагмент правила `try_files` в Nginx.

---

### Тема 10. Вебсайт із використанням бази даних у Statamic — `10.statamic-database/`

*Локальний стенд: переведення `statamic-demo` (або окремої гілки/стенду) на `statamic/eloquent-driver` із PostgreSQL у Docker + інспекція таблиць та запитів.*

#### `01.when-flat-file-is-not-enough.md` — Межі плоских файлів і коли переходити на БД
- [П] Кількісні та архітектурні тригери переходу: десятки тисяч записів, часті паралельні записи від користувачів (UGC, замовлення, коментарі), складні реляційні запити й агрегації, горизонтальне масштабування (кілька серверів без спільного диска).
- [П] Гібридна модель Statamic: можливість перенести в БД лише частину сховищ (наприклад, `entries` і `users` у PostgreSQL, а `blueprints` і `collections` залишити у файлах під Git!).
- [MPL] Гібридна схема зберігання Statamic: Git (Blueprints, Templates, Config) + PostgreSQL (Entries, Users, Forms).

#### `02.eloquent-driver-setup.md` — Встановлення `statamic/eloquent-driver` і схема БД
- [П] Підняття PostgreSQL у Docker (`docker-compose.yml`), встановлення `composer require statamic/eloquent-driver`, публікація конфігів і міграцій (`php please eloquent:install`).
- [П] Аналіз створених таблиць БД (`entries`, `taxonomy_terms`, `asset_meta`, `global_set_variables`, `form_submissions`): колонка `data` (`JSONB` у PostgreSQL) + індексовані метадані.
- [П] Міграція існуючих плоских файлів у БД командою `php please eloquent:import-entries` (і зворотний експорт `export-entries`).
- [MPL] ER-схема ключових таблиць `statamic/eloquent-driver` та будова JSONB-колонки `data`;
- [SCR] Стан бази даних (перегляд таблиці `entries` із реальними записами після імпорту) із рамками `1–4`.

#### `03.eloquent-queries-and-optimization.md` — Оптимізація запитів, N+1 та індекси
- [П] Проблема N+1 при виведенні зв'язків (`entries`, `authors`, `terms`) у шаблонах та її діагностика (Laravel Debugbar / SQL-лог).
- [П] Індексація полів у JSONB (PostgreSQL GIN / expression index), eager loading, кешування запитів, пагінація.
- [П] Використання Eloquent-моделей напряму поруч зі Statamic Entry API.
- [MPL] Порівняння кількості SQL-запитів до та після оптимізації (реальні заміри зі стенду).

#### `04.flat-file-vs-database-benchmarks.md` — Інженерне порівняння Flat-File vs Eloquent
- [П] Реальний тест продуктивності на локальному стенді: читання списку з 100 / 1 000 записів, фільтрація, пошук, збереження, споживання RAM.
- [П] Чеклист «коли лишати Flat-File, коли гібрид, коли повний Eloquent».
- [MPL] Графік реальних замірів (час відповіді та пам'ять: Flat-File + Stache vs Eloquent + PostgreSQL vs Full Static Cache).

---

### Тема 11. Просунуті backend-можливості та система доповнень — `11.statamic-backend-addons/`

*Локальний стенд: розробка власного локального доповнення (`addons/devpulse/reading-time` або кастомні Tags/Modifiers/Listeners у `app/`), RBAC, Live Preview, Multi-site.*

#### `01.custom-tags-modifiers-scopes.md` — Власні Tags, Modifiers і Query Scopes
- [П] Коли вбудованих тегів Antlers не вистачає: створення власного тегу (`php please make:tag ReadingTime`) для обчислення часу читання статті або виведення динамічних даних.
- [П] Створення кастомного модифікатора (`php please make:modifier`) та Query Scope (`php please make:scope`) для чистої фільтрації колекцій.
- [HTML] Анатомія класу Statamic Tag і використання у шаблоні Antlers.

#### `02.events-listeners-and-hooks.md` — Події (Events), Listeners та автоматизація
- [П] Життєвий цикл подій Statamic (`EntrySaving`, `EntrySaved`, `EntryDeleted`, `FormSubmitted`, `AssetUploaded`).
- [П] Практичний приклад: автоматичне обчислення поля `reading_time`, генерація slug або відправка сповіщення в Telegram/Webhook при публікації статті через Event Listener.
- [П] Кастомні маршрути, Middleware та інтеграція фонових черг Laravel (`Queues`) для важких операцій.
- [UML] Діаграма послідовності обробки `EntrySaved` → Listener → Queue Job → зовнішній Webhook.

#### `03.building-addons.md` — Архітектура та розробка власного Statamic Addon
- [П] Коли виносити функціональність із `app/` у перевикористовуваний Addon (`php please make:addon`).
- [П] Структура пакета: `composer.json`, `ServiceProvider`, реєстрація власних Fieldtypes, Widgets для Dashboard, маршрутів CP, команд `please` та ресурсів.
- [П] Локальне підключення через Composer path-репозиторій і публікація на Packagist / Statamic Marketplace.
- [SCR] Панель Dashboard із власним кастомним віджетом із Addon та розділ Addons у CP — рамки `1–4`;
- [MPL] Структура файлів Statamic Addon і порядок завантаження через `AddonServiceProvider`.

#### `04.rbac-and-permissions.md` — Користувачі, ролі, групи та гранулярні права (RBAC)
- [П] Модель безпеки Statamic: Users, Roles (права на рівні колекцій: view/edit/create/delete/publish/reorder, асетів, форм, глобалів), Groups, Super User.
- [П] Кастомні Policies та розширення прав доступу через Laravel Gate.
- [SCR] Екран редагування ролі (`Users → Roles`: матриця дозволів для колекцій, таксономій, асетів) — рамки `1–5`.

#### `05.live-preview-and-multisite.md` — Live Preview, локалізація та Multi-site
- [П] Налаштування **Live Preview** (миттєвий перегляд змін у редакторі без збереження, `targets` у налаштуваннях колекції).
- [П] **Multi-site** (`config/statamic/sites.php`): побудова двомовного сайту (`uk` + `en`), синхронізація полів (`localizable: true/false`), перемикач локалей у шаблоні.
- [SCR] Режим Live Preview у Statamic CP (форма зліва + живий рендер справа) із рамками `1–4`;
- [SCR] Перемикач локалей Multi-site при редагуванні запису (`uk` / `en`) із рамками `1–3`.

---

### Тема 12. Просунуті frontend-можливості. Інтеграція з Vue — `12.statamic-frontend-vue/`

*Локальний стенд: `statamic-demo` із увімкненим REST API / GraphQL + окремий клієнт на Vue 3 + Vite (`samples/cms/statamic-vue-frontend/`) із реальними скріншотами та перевіркою API.*

#### `01.rest-content-api.md` — Вбудований REST Content API Statamic
- [П] Активація та конфігурація `config/statamic/api.php` (які колекції, таксономії, навігації й глобали відкрито).
- [П] Ендпоінти `/api/collections/courses/entries`, фільтрація (`filter[level:is]=beginner`), сортування, пагінація, вибірка полів (`fields`), кешування відповідей і налаштування CORS.
- [П] Безпека API: middleware, rate limiting, кастомні API Resources для формування чистого JSON без зайвих системних полів.
- [HTML] Структура JSON-відповіді `/api/collections/courses/entries` із підсвіткою `data`, `meta`, `links`.

#### `02.graphql-api.md` — GraphQL API у Statamic
- [П] Активація `config/statamic/graphql.php` і робота з інтерактивним GraphiQL (`/graphiql`).
- [П] Запити для колекцій, вкладених зв'язків, фрагментів Bard/Replicator (`... on Set_Content_Hero`), пагінації та фільтрів.
- [П] Порівняння REST vs GraphQL у контексті CMS: over-fetching, кешування HTTP, складність запитів.
- [SCR] Вікно GraphiQL у Statamic (запит зліва, JSON-відповідь справа, дерево схеми) із рамками `1–4`.

#### `03.vue3-vite-integration.md` — Інтеграція з Vue 3 + Vite (гібридний підхід «острівців»)
- [П] Підключення Vite + Vue 3 усередині Statamic (`vite.config.js`, `@vitejs/plugin-vue`, директива `{{ vite }}`).
- [П] Патерн інтерактивних компонентів («острівців») поверх серверних шаблонів Antlers: передача початкових даних із Statamic у Vue props, живий фільтр каталогу курсів або інтерактивна форма без перетворення всього сайту на SPA.
- [SCR] Сторінка сайту з інтерактивним Vue 3 компонентом фільтрації + Vue DevTools — рамки `1–4`;
- [MPL] Схема гібридного рендерингу: Statamic SSR HTML + монтування Vue-компонента на окремому DOM-вузлі.

#### `04.headless-spa-with-vue.md` — Повний Headless-фронтенд на Vue 3 (SPA / Nuxt)
- [П] Окремий Vue 3 + Vue Router + Vite застосунок, що забирає навігацію, сторінки та статті зі Statamic REST/GraphQL API.
- [П] Обробка станів завантаження, помилок, кешування на клієнті, динамічний рендеринг блоків Bard/Replicator через `<component :is="...">`.
- [П] Налаштування Live Preview для зовнішнього Headless-фронтенду (iframe + preview token).
- [SCR] Працюючий Headless-фронтенд на Vue 3, що відображає дані зі Statamic API + Network-панель DevTools — рамки `1–4`;
- [UML] Послідовність запитів Headless Vue SPA ↔ Statamic API.

#### `05.inertia-and-deployment.md` — Альтернатива Inertia.js та деплой фінального проєкту
- [+] Підхід **Inertia.js** зі Statamic і Vue 3: SSR-роутинг Laravel без окремого REST/GraphQL-шару.
- [П] Деплой Statamic-проєкту на продакшен (збірка Vite, оптимізація кешів `config:cache`, `route:cache`, `stache:warm`, налаштування прав `storage/` та `content/`, чеклист безпеки).
- [MPL] Порівняння трьох архітектур фронтенду зі Statamic: Antlers + Vue-острівці vs Inertia.js vs Headless SPA/Nuxt.

---

### Бонусні теми для 121 (`13–16`) — Найкращі сучасні CMS індустрії

Кожна бонусна тема оформлюється як окрема папка з реальним локальним запуском, українським контентом, скріншотами з рамками/номерами та робочим стендом у `samples/cms/`.

#### Бонус 1. Directus 12 (Data-first Headless CMS) — `13.bonus-directus/`
*Стенд: Docker Compose (`directus/directus:12.7` + PostgreSQL 16 + Redis), офіційна українська локалізація UI (`uk-UA`), демо-база «Портал ІТ-подій».*
- `01.data-first-architecture.md` — Філософія «обгортка поверх будь-якої чистої SQL-БД», запуск Directus 12 у Docker, огляд оновленого Data Studio, **Native Draft & Publishing**. [SCR] Dashboard і Data Studio (укр. UI) з рамками `1–6`. [MPL] Архітектура Directus 12 над PostgreSQL.
- `02.data-model-and-relations.md` — Моделювання таблиць, реальні зв'язки M2O, O2M, M2M, M2A (Any — конструктор блоків), JSON Filtering, Live Preview, інспекція реальних SQL-таблиць у PostgreSQL. [SCR] Конструктор моделі даних та форма запису з рамками `1–5`.
- `03.access-control-and-flows.md` — Гранулярні Access Policies + Row-Level Permissions (`item.author == $CURRENT_USER`), візуальний конструктор автоматизації **Flows** (тригери, умови, Webhooks, **AI-операції та AI-переклади** в Directus 12). [SCR] Налаштування Policies з умовами фільтрації; [SCR] Візуальний граф Flow із рамками `1–5`.
- `04.api-sdk-and-realtime.md` — Автоматичні REST, GraphQL, WebSockets, OAuth 2.1 + **MCP** для AI-агентів та типізований `@directus/sdk` (TypeScript), перетворення зображень на льоту (`?width=800&format=webp`). [SCR] Перевірка API / Insights Dashboard; [UML] Потік підписки WebSockets.

#### Бонус 2. Strapi 5 (`5.67.0`, Node.js Headless CMS) — `14.bonus-strapi/`
*Стенд: локальний Strapi `5.67.0` (Node 26 / Docker + PostgreSQL/SQLite), українська локалізація UI (`uk`), демо-каталог «ТехноБлог та продукти».*
- `01.strapi-architecture-and-setup.md` — Архітектура Strapi 5 (Koa, Document Service API, Draft & Publish за замовчуванням, **Content Releases**), запуск, огляд адмін-панелі. [SCR] Головний екран Strapi 5 (укр. UI) з рамками `1–5`.
- `02.content-type-builder-and-dynamic-zones.md` — Collection Types, Single Types, Components, **Blocks Editor** та **Dynamic Zones** (гнучкий конструктор сторінок), Media Library, інтернаціоналізація (`i18n`). [SCR] Content-Type Builder із Dynamic Zone; [SCR] Content Manager із Draft/Published та локалями — рамки `1–6`.
- `03.api-permissions-and-populate.md` — REST API (`/api/articles?populate=*&filters[...]`), API Tokens (Read-Only / Full-Access / Custom), Users & Permissions плагін, особливості глибокого `populate` у Strapi 5. [SCR] Налаштування API Tokens та Roles & Permissions із рамками `1–4`.
- `04.lifecycle-hooks-and-plugins.md` — Кастомізація контролерів, сервісів, middlewares, Document Service middlewares і огляд екосистеми плагінів Strapi Marketplace. [HTML] Анатомія кастомного контролера/сервісу Strapi 5.

#### Бонус 3. Payload CMS 3 (`3.97.0` + Next.js 16) — `15.bonus-payload/`
*Стенд: Payload `3.97.0` + Next.js `16.5` App Router + PostgreSQL у Docker, українська локалізація UI (`@payloadcms/translations/languages/uk`), демо-проєкт «Портал курсів».*
- `01.code-first-inside-nextjs.md` — Чому Payload 3 змінив правила гри: CMS живе прямо всередині Next.js-проєкту (немає окремого сервера, є Local API без HTTP-оверхеду, автогенерація TypeScript-типів `payload-types.ts`, **MCP-сервер**). [MPL] Порівняння традиційної Headless (2 сервери + HTTP) vs Payload 3 усередині Next.js (Local API). [SCR] Адмін-панель Payload 3 (укр. UI) з рамками `1–5`.
- `02.collections-fields-and-lexical.md` — Декларативне оголошення `Collections`, `Globals`, `Blocks`, `Relationships` у TypeScript; редактор **Lexical** із кастомними блоками. [HTML] Анатомія `Courses.ts` (CollectionConfig); [SCR] Редагування документа в Payload з Lexical та Blocks — рамки `1–5`.
- `03.access-control-hooks-and-versions.md` — Декларативний Access Control функціями на рівні колекцій і полів, multi-tenancy, життєвий цикл Hooks (`beforeValidate`, `beforeChange`, `afterChange`), чернетки (*Drafts*), автозбереження і версії (*Versions*). [SCR] Історія версій (Versions diff) у Payload — рамки `1–4`.
- `04.local-api-live-preview-and-plugins.md` — Виклики `payload.find()` у React Server Components, налаштування Live Preview, офіційні плагіни (SEO, Redirects, Form Builder, S3 Storage, MCP). [SCR] Live Preview у Payload 3 (редактор + Next.js сторінка поруч) — рамки `1–4`.

#### Бонус 4. Keystatic + Astro 7 (Сучасна Git-based CMS без сервера) — `16.bonus-keystatic-astro/`
*Стенд: **Astro `7.5`** + **`@keystatic/astro 6.0`** (`@keystatic/core 0.6.10`) + Vite 8 у `samples/cms/keystatic-astro/`, локальний режим + схема GitHub-режиму, демо-блог документації.*
- `01.git-based-cms-evolution.md` — Еволюція Git-based CMS (Netlify CMS → Decap CMS → Keystatic): чому Keystatic не потребує БД, а контент живе у Markdoc/MDX прямо в Git. [MPL] Порівняння Publii (desktop SQLite) vs Statamic (PHP flat-file) vs Keystatic + Astro (TS Git-first).
- `02.keystatic-schema-and-ui.md` — Налаштування `keystatic.config.ts` (Collections, Singletons, Markdoc-компоненти, українські підписи полів), локальний інтерфейс `/keystatic`. [SCR] Головний інтерфейс Keystatic та редактор Markdoc із кастомним компонентом — рамки `1–5`; [HTML] Анатомія `keystatic.config.ts`.
- `03.astro-content-collections.md` — Читання контенту в Astro 7 через Content Layer API (`getCollection`, `render`), нульовий клієнтський JS за замовчуванням, Islands Architecture та Vite Environment API. [SCR] Зібраний сайт Astro 7 + Lighthouse 100/100 — рамки `1–4`.
- `04.github-mode-and-editorial-workflow.md` — Режим `storage: { kind: 'github' }`: створення гілок і Pull Requests редактором прямо з браузера, прев'ю деплоїв на Cloudflare Pages / Netlify. [UML] Потік: Редактор у Keystatic → PR у GitHub → Preview Deploy → Merge → Production.

---

## Частина 2. Підпапка `content/23.cms/02.production-cms/` (Програма F2 — на сучасному стеку без WordPress)

### Затверджений стек для F2: **Payload CMS `3.97+` + Next.js `16.5+` (TypeScript) + PostgreSQL 16**

Усі 12 тем програми F2 у каталозі мають **універсальні назви** (вступ, класифікація, архітектура, встановлення, контент, дизайн, безпека, оптимізація, інтеграція/API, ролі/доступ, хмарні та headless-тенденції, підсумковий проєкт). Замість WordPress/Drupal/Joomla ядром курсу обрано **Payload CMS 3 + Next.js 16 + PostgreSQL**:
- строго типізований TypeScript (колекції, хуки, права доступу, плагіни, React/Tailwind-компоненти);
- офіційна українська локалізація UI (`@payloadcms/translations/languages/uk`);
- нормалізована реляційна БД через Drizzle ORM + PostgreSQL (реальні міграції в Git, без EAV-таблиць);
- вбудований Local API, REST, GraphQL, Live Preview, Lexical, Drafts & Versions, Multi-tenancy та MCP-сервер.

> Після завершення Частини 1 перед стартом Частини 2 синхронізуємо також документи в `13_Системи управління контентом/curriculum-and-syllabus/F2-2025/` під стек **Payload CMS 3 + Next.js 16 + PostgreSQL**.

### Попередня структура 12 папок для `02.production-cms/`

1. `01.cms-fundamentals/` — Поняття CMS, історія розвитку (від CGI/статичних HTML → моноліти 2000-х → API-first і composable 2020-х), базові принципи (3–4 файли).
2. `02.cms-classification-and-legacy/` — Класифікація сучасних CMS **та окремий чесний інженерний розбір** `02.legacy-monoliths-why-not-wordpress.md` (чому **WordPress**, **Drupal** і **Joomla** сьогодні — технічний борг: глобальний стан і спадщина PHP 4/5, EAV-таблиця `wp_postmeta` і деградація SQL-запитів, конфлікти та діри безпеки екосистеми плагінів, відсутність декларативних міграцій у Git, складність CI/CD та автотестування; порівняння з сучасними типізованими CMS) (4 файли).
3. `03.cms-architecture-and-plugins/` — Модульна архітектура сучасної CMS, схема БД (нормалізовані таблиці проти EAV), система хуків, подій і плагінів (4 файли).
4. `04.installation-hosting-and-env/` — Docker Compose, змінні середовища `.env`, вибір хостингу (VPS / PaaS / Serverless / Managed DB), reverse proxy + HTTPS, SMTP (Mailpit у dev) (4 файли).
5. `05.content-modeling-and-lifecycle/` — Колекції, зв'язки (1:N, M:N, поліморфні блоки), таксономії, чернетки, версіонування, відкладена публікація, медіа-менеджмент (4–5 файлів).
6. `06.design-ui-and-preview/` — Побудова інтерфейсу та дизайн-системи (компоненти, блокові конструктори сторінок, теми/токени, доступність WCAG 2.2, Live Preview) (4 файли).
7. `07.cms-security-and-backups/` — OWASP Top 10 для CMS (XSS, SQLi, CSRF, SSRF, IDOR, broken access control), валідація вводу, rate limiting, політика оновлень, стратегія бекапів 3-2-1 і перевірка відновлення (4–5 файлів).
8. `08.performance-caching-and-seo/` — Стратегії кешування (ISR, Redis, HTTP Cache-Control, CDN), оптимізація зображень і запитів до БД, технічне SEO (`sitemap.xml`, `robots.txt`, canonical, Open Graph, Schema.org JSON-LD), Core Web Vitals (LCP, INP, CLS) (4–5 файлів).
9. `09.integrations-api-and-analytics/` — REST API, GraphQL, типізований SDK, Webhooks, інтеграція із зовнішніми сервісами (CRM, пошта, пошук Meilisearch, аналітика) (4 файли).
10. `10.users-roles-and-rbac/` — Адміністрування, автентифікація (JWT/Cookies, OAuth2/SSO, 2FA), матриця RBAC, Row-Level та Field-Level Access Control, редакційні процеси (Approval Workflows), аудит-логи (4 файли).
11. `11.cloud-headless-and-automation/` — Хмарні vs self-hosted рішення, Headless та Composable архітектура, автоматизація (Flows/Jobs/Cron), AI-інтеграції для редакції (переклад, тегування, семантичний пошук) (4 файли).
12. `12.capstone-project/` — Практичне впровадження повного вебпроєкту: проєктування схеми, реалізація, безпека й аудит Lighthouse, контейнеризація, деплой та документація для адміністратора (4 файли).

---

## Статус реалізації

- [x] **Етап 0 (Інфраструктура):** `content/23.cms/.navigation.yml`, `content/23.cms/01.modern-cms/.navigation.yml`, `tools/figures/cms/_annotate.py`, `tools/figures/cms/_capture.py`, встановлення `Publii 0.48.3`.
- [x] **Етап 1 (`01.modern-cms`, Теми 1–4):**
  - [x] **Тема 1 (`01.cms-types-and-static/`):** 4 лекції + 7 HTML+CSS схем + 4 Nano Banana ілюстрації + 1 matplotlib-карта (перевірено у `pnpm dev`).
  - [x] **Тема 2 (`02.publii-intro/`):** 4 лекції + 8 реальних анотованих скріншотів `Publii 0.48.3` + 3 HTML+CSS схеми + 2 Nano Banana ілюстрації (перевірено у `pnpm dev`).
  - [x] **Тема 3 (`03.publii-full-cycle/`):** 5 лекцій + 12 реальних скріншотів `Publii 0.48.3` (з 4x гладкими бейджами) + 2 HTML+CSS схеми + 2 Nano Banana ілюстрації (перевірено у `pnpm dev`).
  - [x] **Тема 4 (`04.static-deployment/`):** 4 лекції + 3 реальні скріншоти `Publii Server` (4x гладкі бейджі) + 5 HTML+CSS схем + 1 Nano Banana ілюстрація + реальний Docker-стенд Nginx/Caddy, `dig kostyl.dev` та GitHub Actions CI/CD (перевірено у `pnpm dev`).
- [x] **Етап 2 (`01.modern-cms`, Теми 5–6):**
  - [x] **Тема 5 (`05.ghost-architecture/`):** 5 лекцій (включно з окремою глибокою лекцією `05.native-analytics-and-social-web.md` про Tinybird та ActivityPub) + 13 реальних анотованих скріншотів `Ghost 6.85.0` і `Mailpit` (4x гладкі бейджі) + 6 HTML+CSS схем + Docker-стенд `Ghost 6.85 + MySQL 8.4 + Mailpit` (перевірено у `pnpm dev`).
  - [x] **Тема 6 (`06.ghost-content-site/`):** 5 лекцій + власна тема `devpulse-theme` (0 помилок, 0 попереджень у `gscan --v6`) + `routes.yaml`/`redirects.yaml` + 7 реальних анотованих скріншотів + 3 HTML+CSS схеми + живі тести Content API та Admin API (JWT) (перевірено у `pnpm dev`).
- [x] **Етап 3 (`01.modern-cms`, Теми 7–12):**
  - [x] **Тема 7 (`07.statamic-intro/`):** 4 лекції + реальний стенд `Statamic 6.45.0` (`Laravel 13.48.0`, `PHP 8.4.19`) з українським CP («ІТ-Академія») + 7 реальних анотованих скріншотів (Passkey, Dashboard, Command Palette, Utilities, Pages Tree, Globals, Navigations) + 2 HTML+CSS схеми (перевірено у `pnpm dev`).
  - [x] **Тема 8 (`08.statamic-blueprints-templates/`):** 5 лекцій + розширення `statamic-demo/` (`Courses`, `Articles`, `Categories`, `Assets` + Focal Point, `seo` Fieldset, `Bard` Sets, `Replicator` Page Builder, живий каталог `/courses` на Antlers + Glide WebP) + 7 реальних анотованих скріншотів + 4 HTML+CSS схеми (перевірено у `pnpm dev`).
  - [x] **Тема 9 (`09.statamic-flat-file/`):** 5 лекцій + розширення `statamic-demo/` (датована колекція `articles`, `Revisions` із 2 публікаціями та робочою копією, утиліта `Git`, форма `enrollment` із Honeypot і 3 заявками + `/enroll`, пошуковий індекс `courses_index` + `/search`, живий замір TTFB у Half-Measure Static Cache) + 11 реальних анотованих скріншотів + 4 HTML+CSS схеми (перевірено у `pnpm dev`).
  - [x] **Тема 10 (`10.statamic-database/`):** 4 лекції + реальний Docker-стенд `PostgreSQL 16 + Adminer` (`samples/cms/statamic-demo/docker-compose.yml`), `statamic/eloquent-driver 5.14.1`, `UuidEntryModel`, `Laravel Debugbar`, реальні `EXPLAIN ANALYZE` GIN та B-tree expression індексів (10 000 рядків) і реальний бенчмарк Flat-File vs Eloquent (100 / 1 000 / 5 000 записів) + 8 реальних анотованих скріншотів + 3 HTML+CSS схеми + 1 matplotlib-графік бенчмарку (перевірено у `pnpm dev`).
  - [x] **Тема 11 (`11.statamic-backend-addons/`):** 5 лекцій + реальні розширення у `statamic-demo/` (`ReadingTime` Tag, `UkPlural` Modifier, `ActiveCourses` Scope, `CalculateCourseStats` Listener + `NotifyEditorialWebhook` Queued Job, локальний Statamic Addon `addons/it-academy/course-insights/` із кастомним віджетом `Аналітика ІТ-Академії`, RBAC ролі `content_editor`/`course_reviewer` + група `editorial_team` + користувач `editor@it-academy.local`, Live Preview і двомовний Multi-Site `uk` + `en`) + 10 реальних анотованих скріншотів + 3 HTML+CSS схеми (перевірено у `pnpm dev`).
  - [x] **Тема 12 (`12.statamic-frontend-vue/`):** 5 лекцій + увімкнені REST Content API (`allowed_filters`, `config/cors.php`) і GraphQL (`GraphiQL`), гібридний Vue 3.5 острівець у `/courses` (`@{{ }}`) та окремий робочий Headless SPA `samples/cms/statamic-vue-frontend/` (Vue `3.5.46` + Vue Router `5.6.0` + Vite `8.4.0`, живий замір економії 77% трафіку GraphQL проти REST, динамічний `BardRenderer.vue` через `<component :is>`) + 5 реальних анотованих скріншотів + 3 HTML+CSS схеми + 1 PlantUML-діаграма (перевірено у `pnpm dev`).
- [x] **Етап 4 (`01.modern-cms`, Бонуси 13–16):**
  - [x] **Бонус 1 (`13.bonus-directus/`):** 4 лекції + реальний Docker-стенд `directus/directus:12.7.0 + PostgreSQL 16 + Redis 7` (`samples/cms/directus/docker-compose.yml`) з українською Data Studio (`uk-UA`, портал «TechEvents UA»: `events`, `speakers`, `topics`, `events_topics`, Insights Dashboard, Access Policy, Visual Flow, File Library + on-the-fly WebP `12.3 kB`, живий MCP-сервер `/mcp` із 12 інструментами та перевірка чистих SQL-таблиць через `psql`) + 9 реальних анотованих скріншотів (4x гладкі бейджі) + 2 HTML+CSS схеми + 1 PlantUML-діаграма (перевірено у `pnpm dev`).
  - [x] **Бонус 2 (`14.bonus-strapi/`):** 4 лекції + реальний локальний TypeScript-стенд `Strapi 5.67.0` (`samples/cms/strapi-demo/`, Node 26 + pnpm 12 + SQLite) з українським Admin UI (`uk`, портал «ТехноБлог UA»: Collection Types `article`/`product`/`category`, Single Type `homepage`, 5 Components, Blocks Editor, Dynamic Zones `pageBlocks`, i18n `uk`+`en` на спільному `documentId`, кастомний контролер `/api/articles/slug/:slug` із глибоким фрагментним `populate` та Document Service Middleware `strapi.documents.use()`) + 8 реальних анотованих скріншотів (4x гладкі бейджі) + 2 HTML+CSS схеми (перевірено у `pnpm dev`).
  - [x] **Бонус 3 (`15.bonus-payload/`):** 4 лекції + реальний локальний TypeScript-стенд `Payload CMS 3.97.0 + Next.js 16.5.3 + PostgreSQL 16` (`samples/cms/payload-demo/`, Node 26 + pnpm 12 + Docker `postgres:16-alpine`) з офіційною українською адмін-панеллю (`@payloadcms/translations/languages/uk`, «Портал курсів»: колекції `Courses`, `Categories`, `Media` із `sharp`, `Users`, синглтон `SiteSettings`, Lexical `BlocksFeature` (`CalloutBlock`, `CodeSnippetBlock`), `layout` Blocks (`CurriculumModulesBlock`, `FaqBlock`), Row/Field Access Control, хуки `beforeValidate` і `beforeChange`, Versions/Drafts/Autosave + пословний Diff, Local API у React Server Components, живий Live Preview, `@payloadcms/plugin-seo` та `@payloadcms/plugin-mcp` із 3 активними інструментами `/api/mcp`) + 9 реальних анотованих скріншотів (4x гладкі бейджі) + 3 HTML+CSS схеми + 1 PlantUML-діаграма (перевірено у `pnpm dev`).
  - [x] **Бонус 4 (`16.bonus-keystatic-astro/`):** 4 лекції + реальний локальний Git-first стенд `Keystatic 0.6.10 + Astro 7.5.2 + Vite 8 (Rolldown)` (`samples/cms/keystatic-astro/`, без БД: «DevDocs UA» — колекція Markdoc `guides` із кастомними компонентами `Callout` (`wrapper`) і `CommandBox` (`block`), YAML-колекція `authors`, JSON-синглтон `siteSettings`, Content Layer API `glob()` + Zod, реальний білд 5 сторінок за `669ms`, доведено `0` тегів `<script>` / `10.0 KB` HTML на сторінках статей і вибіркову гідратацію React-острівця `GuideSearchIsland` `2.8 KB` через `client:idle`) + 8 реальних анотованих скріншотів (4x гладкі бейджі) + 4 HTML+CSS схеми + 1 PlantUML-діаграма PR-процесу (перевірено у `pnpm dev`).
- [x] **Етап 5 (`02.production-cms`, F2):**
  - [x] Синхронізація силабусу `F2-2025` (`.docx`, `.md`, `.pdf`) під `Payload CMS 3 + Next.js 16 + PostgreSQL 16` (усі перевірки пройдено).
  - [x] **Тема 1 (`01.cms-fundamentals/`):** 3 розширені лекції (`01.what-is-cms-and-evolution.md`, `02.build-vs-buy-and-principles.md`, `03.content-lifecycle-and-adr.md`) — 3 HTML+CSS схеми, 1 matplotlib-графік TCO, 1 PlantUML-діаграма, 8 реальних анотованих скріншотів Payload 3.97 + Keystatic 0.6.10, реальна інспекція 26 таблиць PostgreSQL 16, Scoring Rubric і контрприклад ADR-0002 (перевірено у `pnpm dev`).
  - [x] **Тема 2 (`02.cms-classification-and-legacy/`):** 4 розширені лекції (`01.modern-cms-classification.md`, `02.legacy-monoliths-why-not-wordpress.md`, `03.choosing-modern-typescript-stack.md`, `04.migration-strategies-from-legacy.md`) — 7 HTML+CSS схем, 1 PlantUML-діаграма, **6 свіжих анотованих скріншотів WordPress 7.2 + Adminer (`wp_postmeta` EAV vs Payload 3 `courses` 3NF)**, реальні виводи `EXPLAIN` (MySQL 8.4 vs PostgreSQL 16), галерея всіх 5 класів CMS, живий `scripts/migrate-wp.ts` та Nginx Strangler Fig конфіг (перевірено у `pnpm dev`: **36 зображень** на 7 сторінках, `0` помилок).
  - [x] **Тема 3 (`03.cms-architecture-and-plugins/`):** 4 переписані поглиблені лекції (`1 114` рядків; `01.modular-architecture-and-routes.md`, `02.database-schema-and-migrations.md`, `03.hooks-events-and-request-context.md`, `04.plugin-architecture-and-custom-plugin.md`) — 4 HTML+CSS схеми, 2 анотовані скріншоти Adminer PostgreSQL 16 (26 таблиць + 4 `FOREIGN KEY ON DELETE SET NULL`), 5 повторно використаних скріншотів Payload 3.97, глибокий розбір `payload-types.ts` (Module Augmentation) та `importMap.js` (`/rsc` vs `/client`), `req.context`, `payload_jobs`, Expand-Contract, власні REST `endpoints` + Admin UI-розширення та `auditTrailPlugin()` (перевірено у `pnpm dev`).
  - [x] **Тема 4 (`04.installation-hosting-and-env/`):** 4 переписані поглиблені лекції (`926` рядків; `01.docker-compose-and-local-stack.md`, `02.env-config-and-secrets.md`, `03.hosting-models-and-production-build.md`, `04.reverse-proxy-https-and-smtp.md`) — 4 HTML+CSS схеми, **4 анотовані скріншоти** (`Mailpit`, `MinIO`, українізований екран входу `@payloadcms/translations/languages/uk`, реальна 404 сторінка в оболонці `(frontend)/layout.tsx`), `create-payload-app`, `allowedDevOrigins`, `src/env.ts` (`zod`), Serverless Pooler, `output: 'standalone'`, `/api/health`, `not-found.tsx`/`error.tsx`, Caddy/Nginx (`SAMEORIGIN`) із живим `curl -I` та `nodemailerAdapter` + SPF/DKIM/DMARC (перевірено у `pnpm dev`).
  - [x] **Тема 5 (`05.content-modeling-and-lifecycle/`):** 4 переписані поглиблені лекції (`845` рядків; `01.collections-relations-and-globals.md`, `02.blocks-lexical-and-polymorphic-pages.md`, `03.drafts-versions-and-scheduled-publish.md`, `04.media-pipeline-and-sharp.md`) — 4 HTML+CSS схеми, **4 нові анотовані скріншоти** (`SiteSettings`, `Categories`, `Media` + інтерактивний модал **Crop & Focal Point**), 5 повторних скріншотів Payload 3.97, `tabs`/`row`/`collapsible`/`condition`/`validate`, `filterOptions`, `depth`/`select`, Lexical AST vs `layout[]`, `schedulePublish`, ідемпотентний `src/seed.ts`, SVG Stored XSS і `@payloadcms/storage-s3` (перевірено у `pnpm dev`).
  - [x] **Тема 6 (`06.design-ui-and-preview/`):** 4 переписані поглиблені лекції (`874` рядки; `01.design-tokens-and-tailwind-v4.md`, `02.rendering-lexical-and-block-components.md`, `03.wcag-accessibility-and-semantics.md`, `04.live-preview-and-draft-mode.md`) — 4 HTML+CSS схеми, **2 нові анотовані скріншоти** (десктопна сторінка курсу + реальний мобільний вʼюпорт `390px`), 2 скріншоти каталогу та Live Preview, брендування адмінки (`Logo`, `beforeDashboard`), динамічна навігація з Global + хлібні крихти + URL-пагінація `?page=2`, `CourseLiveView.tsx`, WCAG 2.2 AA (`<details>`, `@axe-core/playwright`) і фікс уразливості `?draft=true` через `payload.auth()` + `overrideAccess: false` (перевірено у `pnpm dev`).
  - [x] **Тема 7 (`07.cms-security-and-backups/`):** 4 переписані поглиблені лекції (`720` рядків; `01.owasp-top10-for-cms.md`, `02.input-validation-csrf-and-rate-limiting.md`, `03.supply-chain-and-patch-policy.md`, `04.backups-3-2-1-and-restore-drills.md`) — 4 HTML+CSS схеми, **2 нові анотовані скріншоти RBAC** (`Користувачі` + картка ролі/розблокування), аудит підвищення привілеїв у `Users.ts`, зафіксований **живий тест Nginx Rate Limit (`HTTP 401 -> 429`)**, Security Headers у `next.config.mjs` (`poweredByHeader: false`, `headers()`) і Proxy, `pnpm audit`/Gitleaks/Trivy та **живий Restore Drill на PostgreSQL 16 за `2s`** (`116K` дамп, звірено рядки всіх таблиць) (перевірено у `pnpm dev`).
  - [x] **Тема 8 (`08.performance-caching-and-seo/`):** 4 переписані поглиблені лекції (`849` рядків; `01.caching-layers-and-isr.md`, `02.database-indexes-and-query-tuning.md`, `03.technical-seo-and-jsonld.md`, `04.core-web-vitals-and-images.md`) — 4 HTML+CSS схеми, **2 нові анотовані скріншоти** (`@payloadcms/plugin-seo` валідатор + Google SERP та реальний `EXPLAIN (ANALYZE, BUFFERS)` в Adminer з **`Index Scan using bench_esr_idx` за `0.090 ms`**), реальний бенчмарк на 25 000 рядків ДО/ПІСЛЯ (`1.865 ms -> 0.073 ms`, 25.5× швидше; GIN `jsonb_path_ops`), `revalidateTag`/`revalidatePath`, `plugin-redirects`, `generateMetadata`/`sitemap.ts`/`robots.ts`/JSON-LD (`\\u003c`), `next/image`/`next/font`/`lighthouserc.json` (**24/24 сторінок Тем 3–8 перевірено Playwright у `pnpm dev`: `HTTP 200`, `badImgs=0`, `badColons=0`, `emptyIds=0`, 26/26 внутрішніх посилань `/cms/` — `200 OK`**).
  - [x] **Тема 9 (`09.integrations-api-and-analytics/`):** 4 лекції (`863` рядки; `01.rest-api-filtering-and-select.md`, `02.graphql-and-custom-endpoints.md`, `03.webhooks-queues-and-search.md`, `04.mcp-server-and-analytics.md`) — 3 HTML+CSS схеми, **2 нові анотовані скріншоти** (`GraphQL Playground` із виконаним запитом та вбудована вкладка **`API Inspector`**), повторно використаний скріншот `MCP API Key`, живий замір проєкції REST `select` (`13 178 B -> 467 B`) і GraphQL (`313 B`), кастомні endpoints із Zod, реальна знахідка union-типу `User | PayloadMcpApiKey` (`TS2339` у `tsc --noEmit`), Outbox Webhooks у `payload_jobs` з HMAC-SHA256 (`timingSafeEqual`), Meilisearch та Umami/Plausible (перевірено у `pnpm dev`).
  - [x] **Тема 10 (`10.users-roles-and-rbac/`):** 4 лекції (`751` рядок; `01.rbac-and-row-level-security.md`, `02.editorial-approval-workflows.md`, `03.multi-tenancy-and-sso.md`, `04.audit-logs-and-gdpr.md`) — 3 HTML+CSS схеми, **1 новий анотований скріншот** (`Особистий профіль викладача` із заблокованим на рівні поля `Роль`), живі тести REST (`PATCH role:'admin'` проігноровано, `DELETE /api/courses` -> `HTTP 403`), `users_sessions`, багатоетапний `Approval Workflow` із guard-хуком `APIError`, Multi-tenancy (`(tenant_id, slug)`), OAuth 2.0 SSO, 2FA/Passkeys, розширений `auditTrailPlugin` та GDPR (перевірено у `pnpm dev`).
  - [x] **Тема 11 (`11.cloud-headless-and-automation/`):** 4 лекції (`690` рядків; `01.composable-and-headless-architecture.md`, `02.self-hosted-vs-saas-and-serverless.md`, `03.background-jobs-cron-and-deploy-hooks.md`, `04.ai-workflows-and-semantic-search.md`) — 3 HTML+CSS схеми, 3 реальні скріншоти альтернатив з Частини 1 (`Directus 12`, `Strapi 5`, `Astro 7 + Keystatic`), Astro Content Layer клієнт поверх Payload REST, аналіз TCO Self-Hosted vs SaaS, `PgBouncer` і правило регіонів, Cron/CI Deploy Hooks з дебаунсом `waitUntil`, асинхронне ШІ-збагачення без рекурсії та векторний пошук у PostgreSQL 16 через `pgvector` + HNSW (перевірено у `pnpm dev`).
  - [x] **Тема 12 (`12.capstone-project/`):** 4 лекції (`623` рядки; `01.project-specification-and-architecture.md`, `02.implementation-testing-and-audit.md`, `03.production-deploy-migrations-and-ci.md`, `04.documentation-editorial-guide-and-defense.md`) — 2 HTML+CSS схеми (`Capstone Blueprint` і 6 `Acceptance Gates`), Mermaid ER, `seed.ts`, суворий TypeScript + Playwright E2E / `@axe-core/playwright`, чеклист OWASP і Lighthouse, `docker-compose.prod.yml` із ізоляцією `postgres` і `Caddyfile` (`SAMEORIGIN`), повний GitHub Actions CI/CD pipeline (`Gitleaks`, `pnpm audit`, `tsc`, `migrate`, `Trivy`), посібник редактора, 5-хвилинне демо й питання до захисту (**16/16 сторінок Тем 9–12 перевірено Playwright у `pnpm dev`: `HTTP 200`, `badImgs=0`, `badColons=0`, `badHashes=0`, `zeroIcons=0`, 27/27 посилань `/cms/` — `200 OK`; загалом у `02.production-cms/` 47 файлів, `9 608` рядків, `103` зображення, `0` помилок**).
