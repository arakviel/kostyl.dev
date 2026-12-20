# План курсу: `content/07.tools/03.git` — Командний рядок і контроль версій: Git та хостинг репозиторіїв GitHub

Статус: **виконано (2026-12-20): створено всі 25 лекцій + index, стенд `samples/tools/git/`, інтерактивні `::cli-viz`/`::git-viz`, 29 PNG, демо-репо `arakviel/dev-notes-demo` і живий GitHub Pages; лишились опціональні 2 скріншоти VS Code та майбутні відео-слоти**. Дата: 2026-12-20.

Джерела для звірки тем (100 % написання з нуля без копіювання текстів і брендингу): `/Users/arakviel/Downloads/git-cmd/` (`Програма-курсу-Git,-GitHub-і.md`, версія `1.1.0`, 10 пар, 5 модулів; `1.pdf`–`5.pdf`).

Стиль і формат: [`.agents/skills/college-lectures/SKILL.md`](../.agents/skills/college-lectures/SKILL.md) — сухий інженерний виклад українською, без емодзі, без нумерації у заголовках `##`/`###`, без ASCII-графіки, без «води» та заповнювачів, реальні виводи команд, компоненти Docus MDC.

---

## Перевірене середовище й актуальні версії (станом на грудень 2026)

| Інструмент / середовище | Версія / статус | Примітка |
|---|---|---|
| **Git** (останній стабільний реліз, git-scm.com) | `2.56.1` (2026-10-26) | Вказати у «Технологічному стеку» актуальну гілку `2.56.x`; локальний запуск перевірити й за потреби зафіксувати точну версію у кожному виводі |
| **Git** (локально, macOS) | `2.54.0` (Apple Git-157) | Перевірено в терміналі |
| **GitHub CLI (`gh`)** (локально) | `2.106.1` (2026-12-04) | Доступний для створення тестового репозиторію та `gh` прикладів |
| **`zsh`** (локально, macOS) | `5.9.2` | Основний `shell` macOS |
| **`bash`** (локально, macOS) | `3.2.57` | Для перевірки сучасного `bash 5.x` і Linux-виводів доступний Docker |
| **Docker** (локально) | `28.5.2` | Для перевірки Linux (`bash` + актуальний `git`) та за потреби PowerShell-контейнера |
| **PowerShell (`pwsh`)** (локально) | не встановлено | Перед зняттям реальних виводів PowerShell встановити `pwsh` або запускати через Docker (`mcr.microsoft.com/powershell`) |
| **`python3` + `uv`** (локально) | доступні | Для `tools/figures-html/render.py`, matplotlib та `_annotate.py` |
| **Наявні компоненти анімацій** | `components/viz/VizPlayer.vue` | Основа для інтерактивних HTML+CSS сцен (`CliStage.vue`, `GitStage.vue`) |
| **Наявний конвеєр скріншотів** | `tools/figures/cms/_annotate.py` | 4x supersampled кольорові рамки + нумеровані бейджі `1, 2, 3…` |

---

## Затверджені рамки та архітектурні рішення

| Питання | Рішення |
|---|---|
| Розташування в репозиторії | `content/07.tools/03.git/` (поруч із `01.docker` і `02.kubernetes`), із `index.md`, `.navigation.yml` у корені курсу та в кожному модулі |
| Назва курсу | **Командний рядок і контроль версій: Git та хостинг репозиторіїв GitHub** (чітко розділено СКВ Git і хостинг репозиторіїв GitHub) |
| Гранулярність | **25 компактних лекцій** (5 модулів × 5 файлів `.md`) + `index.md` курсу |
| Охоплення | База програми 10 пар + найважливіші індустріальні практики в основі (`git fetch`, локальний `git merge`, `core.editor`, `core.autocrlf`/`.gitattributes`, SSH-ключі, Fine-grained PAT, стратегії злиття PR, пастка root-relative шляхів на GitHub Pages) + решта просунутих тем у `:::::deep-dive` («Поглиблено») |
| Послідовність («не забігати вперед») | `git config --global pull.rebase false` **перенесено з Модуля 2 у Модуль 5** (`05.01`), де з'являються розбіжні історії |
| ОС і `shell` | Повна четвірка: **Git Bash (Windows)**, **PowerShell (Windows)**, **Linux (`bash`)**, **macOS (`zsh`)**. Скрізь, де синтаксис різний, використовуються `::tabs` із вкладками `Git Bash / bash / zsh` і `PowerShell (Windows)` |
| Термінологія (`SKILL.md` §1.1) | Англійська основа для термінів інструменту: `shell`, опція (замість «ключ»/«прапорець»), `prompt`, `pull request` (PR), `build` (замість «збирання»), `staging area`, `commit`, `branch`, `merge`, `fast-forward` — при першому введенні коротке українське пояснення в дужках |
| Мова прикладів коду / Git | Повідомлення комітів, назви гілок і вміст `README.md` — **англійською** (`Fix broken link in footer`, `fix-mobile-nav`) |
| Авторство та стиль | 100 % з нуля в стилі `kostyl.dev`, без згадок IT STEP і копірайту |
| Наскрізний демо-проєкт | Реалістичний статичний тех-блог / журнал **«Нотатки розробника» (`dev-notes`)** (HTML/CSS/JS, 3–4 сторінки, зображення, `README.md`) |
| Персонаж у прикладах | Вигаданий розробник **Iryna Bondar** (`iryna-bondar`, `iryna@example.com`, репозиторій `dev-notes`) |
| Реальні виводи й стенди | `samples/tools/git/` (стартовий `dev-notes` + скрипти відтворення через локальний bare `origin`) **та** реальний тестовий репозиторій на GitHub (створюється через `gh CLI` після підтвердження акаунта й видимості) для справжніх PR, code review і GitHub Pages скріншотів |
| Історичні кейси | Залишити 3 кейси з вхідних матеріалів (**GitLab 2017**, **Linus Torvalds 2005**, **Uber 2016**) із фактчеком усіх дат/цифр за першоджерелами + додати кейси витоку `.git/` у вебкорені (та сканування публічних ключів на GitHub) |
| AI-розділи | Вбудувати в останню лекцію кожного модуля (`NN.05`), без окремого 6-го модуля. Обидва рівні: вебчат-промпти + безпечна робота з AI-агентами в IDE/терміналі (GitHub Copilot, Claude Code, Codex) |
| Перелінковка й головна | Двостороння перелінковка з `content/19.ai-core/`, `content/20.ai-developer/`, `content/07.tools/01.docker/`, `content/23.cms/01.modern-cms/16.bonus-keystatic-astro/` + нова картка на `content/index.md` |
| Спільна робота (Модуль 4 і 5) | Для кожного командного сценарію (PR, review, конфлікти) — **обидва варіанти**: робота в парі одногрупників і запасний solo-сценарій через другий локальний клон / PR |
| «Хибні уявлення» і «Терміни уроку» | «Хибні уявлення» рознести по тексті як `::warning`/`::note` («А що, якщо…»); «Терміни уроку» злити зі «Шпаргалкою» |
| Візуалізація (усі 4 типи) | **`[HTML]`** (`tools/figures-html/render.py`), **`[MPL]`** (`tools/figures/_style.py`), **`[UML]`** (`::plant-uml`), **`[SCR]`** (реальні анотовані скріншоти VS Code через `agent-screen` + GitHub UI через `_annotate.py` з рамками `1, 2, 3…`) |
| Анімації | **Інтерактивні HTML+CSS анімовані схеми як Vue/MDC-компоненти** на сторінці (у `components/viz/`, на базі патерну `VizPlayer.vue`), **не** matplotlib-відео |
| Відео-слоти | Закладати коментарі-слоти `<!-- VIDEO … -->` у ключових місцях під майбутні ролики HyperFrames (за скілом `college-videos`) |
| Структура кожної лекції | `::card-group` («Зміст», «Технологічний стек», за потреби «Поглиблено») → основний матеріал + `:::::deep-dive` + міні-завдання «Спробуйте» (`::::accordion`) → «Питання для самоперевірки» (6–10) → «Шпаргалка» (терміни + команди) → «Практичні завдання» (3–5 на 5–15 хв із прихованим розв'язком, без балів) |
| Поза обсягом | Домашні завдання, практичні під пару (80 хв) і тести Wayground — **не включати** |

---

## Конвеєр артефактів та прикладів

| Шлях | Призначення |
|---|---|
| `samples/tools/git/dev-notes/` | Стартовий статичний сайт журналу «Нотатки розробника» (`index.html`, `articles.html`, `about.html`, `contacts.html`, `css/style.css`, `js/main.js`, `images/`, `README.md`, `.env.example`) |
| `samples/tools/git/scenarios/` | Детерміновані bash-скрипти (та перевірні `pwsh`-фрагменти), що проганяють сценарії кожного модуля в ізольованій тимчасовій папці з локальним bare `origin` для генерації 100 % реальних `::terminal-preview`, `git diff`, `git log`, кодів виходу |
| `tools/figures/git/` | matplotlib-скрипти `[MPL]` (графи комітів, гілки, `main..branch` vs `main...branch`, staging flow, матриця відновлення) + `_annotate.py` (використовує спільну логіку анотування з `tools/figures/cms/_annotate.py`) |
| `tools/figures-html/tools/git/` | HTML+CSS схеми `[HTML]` (анатомія команд, дерево `dev-notes`, порівняння шляхів Windows/Git Bash/Linux/macOS, кольорові `git status`/`git diff`, `.gitignore`, маркери конфлікту) |
| `public/images/tools/git/<module>/<lesson>/` | Готові PNG (2x DPI, світлий фон) за авто-шляхом `SKILL.md` §3.0 без числових префіксів |
| `components/viz/` | Нові інтерактивні HTML+CSS сцени (`CliStage.vue`, `GitStage.vue`) для `VizPlayer.vue` — без залежності від matplotlib-відео |
| Тестовий GitHub-репозиторій | Створюється через `gh CLI` перед зйомкою `[SCR]` Модулів 3–5 (після підтвердження акаунта й видимості) для справжніх скріншотів PR, `Files changed`, `Review`, `Rulesets`, `Actions` і `GitHub Pages` |

Позначки в таблицях модулів нижче:
- **[П]** — основний матеріал за програмою курсу
- **[+]** — розширена тема, винесена в `:::::deep-dive` («Поглиблено»)
- **[HTML]** / **[MPL]** / **[UML]** / **[SCR]** — статична схема / графік / PlantUML / реальний анотований скріншот
- **[VIZ]** — інтерактивний HTML+CSS Vue/MDC компонент
- **[VIDEO]** — коментар-слот `<!-- VIDEO … -->`

---

## Модуль 1. Командний рядок і файли проєкту — `01.command-line/`

*Контекст: локальний каталог `~/projects/dev-notes`. Усі команди, де синтаксис різний, подаються через `::tabs` (`Git Bash / bash / zsh` і `PowerShell (Windows)`).*

### `01.terminal-and-shell.md` — Термінал, shell та налаштування робочого середовища
- [П] Навіщо розробнику командний рядок; різниця між терміналом і `shell`.
- [П] `Git Bash` (Windows), `PowerShell` (Windows), `bash` (Linux), `zsh` (macOS); будова `prompt`.
- [П] Анатомія команди: програма, аргументи, опції (`-a`, `--help`), роль пробілів і регістру літер.
- [П] Мовчазний успіх, читання повідомлень про помилки та код завершення (`echo $?` у bash/zsh vs `$LASTEXITCODE` / `$?` у PowerShell).
- [П] Вибір `shell` за замовчуванням у вбудованому терміналі VS Code (Windows Git Bash / PowerShell, Linux bash, macOS zsh).
- Візуали: `[HTML]` анатомія команди з легендою; `[HTML]` порівняння `prompt` у 4 `shell`; `[SCR]` вибір default profile терміналу VS Code (рамки `1–4`).

### `02.paths-and-navigation.md` — Файлове дерево, шляхи та навігація
- [П] Папка проєкту `dev-notes` та вкладені директорії (`css/`, `js/`, `images/`).
- [П] Абсолютний і відносний шлях; службові `.`, `..`, `~`.
- [П] Запис шляхів у Windows (`C:\...`), Git Bash (`/c/...`), PowerShell, Linux (`/home/...`) і macOS (`/Users/...`); пастка зворотної косої риски та різниця регістру літер (Windows/macOS vs Linux).
- [П] Пробіли в іменах файлів (`"..."` і екранування `\ ` у bash/zsh; лапки у PowerShell).
- [П] Навігація: `pwd`, `ls` (`-a`, `-l` / `Get-ChildItem -Force`), `cd`, `cd ..`, автодоповнення `Tab`, помилка `No such file or directory`.
- Візуали: `[HTML]` дерево `dev-notes` + 4 варіанти запису шляху до `css/style.css`; `[VIZ]` інтерактивний симулятор `pwd`/`ls`/`cd` зі зміною поточної папки; `[VIDEO]` «Абсолютний vs відносний шлях і чому падає команда не в тій папці».

### `03.files-and-folders.md` — Створення, копіювання, переміщення та видалення файлів
- [П] `mkdir` / `mkdir -p`, `touch` (PowerShell: `New-Item`), `cat` (`Get-Content`), `cp` / `cp -r` (`Copy-Item -Recurse`), `mv` (`Move-Item`), опція `-i` перед перезаписом.
- [П] `rm` / `rm -r` (`Remove-Item -Recurse`), wildcard `*`, відсутність кошика та обов'язковий порядок «`pwd` → `ls` → дія → `ls`».
- [П] Реальний кейс: **GitLab.com (31 січня 2017)** — `rm -rf` не на тому сервері (з перевіркою точних цифр за офіційним postmortem GitLab).
- [+] Базові утиліти перегляду й довідки: `head`, `tail`, `less`, `clear`, `which` / `type`, `man` / `--help`, `tree` (і відповідники PowerShell).
- Візуали: `[HTML]` таблиця відповідників команд `bash/zsh` ↔ `PowerShell`; `[MPL]` схема наслідків `mv`/`cp`/`rm` та чек-лист перевірки перед `rm`.

### `04.pipes-search-and-environment.md` — Пошук тексту, пайпи, права доступу й оточення shell
- [П] Швидкий пошук файлів і рядків у проєкті `dev-notes`: `grep` (`Select-String`), `find` (`Get-ChildItem -Recurse`), `wc -l` (`Measure-Object -Line`).
- [П] Комбінування команд: пайп `|` і перенаправлення виводу `>` та `>>` (без затирання важливих файлів).
- [+] Права доступу на Linux/macOS (`ls -la`, `rwx`, `chmod +x`), змінні середовища й `PATH` (`$PATH` / `$env:PATH`), файли конфігурації `.bashrc` / `.zshrc` і власні `alias`.
- Візуали: `[HTML]` анатомія пайплайна `grep ... | wc -l > report.txt`; `[HTML]` розбір рядка `ls -la` (`-rwxr-xr-x`); `[VIZ]` інтерактивне проходження потоку даних через `|` і `>` / `>>`.

### `05.project-workflow-and-ai-cli.md` — Робота з кореня проєкту та безпечне використання AI у терміналі
- [П] Чому команди запускають із кореня `dev-notes`; `history`, стрілка вгору, `Ctrl+R`, `Ctrl+C`, копіювання/вставка в терміналі (особливо Git Bash).
- [П] Безпечний повтор команд з історії (контекст поточної папки).
- [П] AI у терміналі (вебчат): три обов'язкові частини контексту (команда + `shell` + `pwd`/`ls` + повний текст помилки), заборона руйнівних команд і секретів у промпті.
- [П] Безпечна робота з AI-агентами в IDE/терміналі (GitHub Copilot, Claude Code, Codex): перевірка запропонованої команди й кожного аргументу до підтвердження, обмеження `rm`/`mv`/`*`/`-r`, перевірка результату після виконання.
- Перелінковка на `content/19.ai-core/` (принципи промптів, захист даних, галюцинації) та `content/20.ai-developer/`.
- Візуали: `[MPL]` схема перевірки поради AI (від запиту до верифікації результату); `[UML]` послідовність «Помилка → контекст без секретів → AI → перевірка людиною → запуск → перевірка `ls`/`$?`».

---

## Модуль 2. Git та історія змін проєкту — `02.git-basics/`

*Контекст: ініціалізація Git-репозиторію у `dev-notes`, налаштування під Windows / Linux / macOS. `pull.rebase false` тут НЕ вводиться (перенесено в Модуль 5).*

### `01.version-control-concept.md` — Контроль версій, репозиторій та відмінність Git від GitHub
- [П] Чому копії папок (`dev-notes-final-2`) не працюють; поняття історії змін (що, коли, навіщо).
- [П] Репозиторій Git: робочі файли (*working tree*) і прихована папка `.git`.
- [П] Git (локальна програма СКВ) vs GitHub (хмарний хостинг репозиторіїв і платформа спільної роботи).
- [П] Реальний кейс: **Linus Torvalds та створення Git (квітень 2005)** — конфлікт довкола BitKeeper, передача підтримки Junio Hamano (фактчек дат).
- Візуали: `[MPL]` копії папок vs єдиний репозиторій з лінією комітів; `[HTML]` порівняння ролей Git і GitHub; `[VIDEO]` «Навіщо Git: від `final_v2` до історії змін».

### `02.setup-and-init.md` — Налаштування Git та створення репозиторію
- [П] Перевірка `git --version`; глобальне налаштування `user.name`, `user.email`, `init.defaultBranch main`, перегляд `git config --global --list`.
- [П] Налаштування **`core.editor`** (`code --wait` / `nano`, щоб уникнути раптового потрапляння у Vim).
- [П] Налаштування **`core.autocrlf`** (CRLF vs LF) між Windows, Linux і macOS та роль **`.gitattributes`** (`* text=auto eol=lf`).
- [П] `git init` у корені `dev-notes` (перевірка `pwd` до старту, що робити при випадковому `git init ~`) та перший `git status`.
- [+] Короткі псевдоніми `git alias` (наприклад, `git config --global alias.lg ...`).
- Візуали: `[HTML]` порівняння закінчень рядків CRLF vs LF у Windows/Linux/macOS; `[HTML]` анатомія `git config --global --list`; `[SCR]` приклад `git init` + `git status` у реальному `dev-notes`.

### `03.staging-and-diff.md` — Відстежувані файли, staging area та git diff
- [П] *Tracked* vs *untracked* файли; розбір трьох секцій виводу `git status`.
- [П] Читання `git diff` (заголовок `@@ -8,5 +8,5 @@`, `-`, `+`, контекстні рядки, пагінація `q`).
- [П] `git add <file>` vs `git add .` (чому перед `.` потрібен `git status`), `staging area`, перевірка `git diff --staged` (і чому звичайний `git diff` порожній після `git add`).
- [П] Виключення зайвого файла з `staging area` командою `git restore --staged <file>`.
- [+] Інтерактивний порядковий staging **`git add -p`**.
- [+] Внутрішня будова `.git/`: об'єкти `blob`, `tree`, `commit`, посилання `HEAD` і `refs/heads/main`, SHA-1 (і нотатка про SHA-256).
- Візуали: `[HTML]` кольоровий `git status` і `git diff` із легендою; `[VIZ]` інтерактивний `GitStage.vue` «Working tree → `git add` → Staging area → `git commit` → Repository» (+ `restore --staged`); `[MPL]` схема об'єктів `commit → tree → blob` (для `deep-dive`); `[VIDEO]` «Навіщо потрібна staging area».

### `04.commits-and-history.md` — Коміти, повідомлення та перегляд історії
- [П] Атомарний коміт: хеш, автор, дата, повідомлення, посилання на батьківський коміт; правило «якщо хочеться написати "and" — це два коміти».
- [П] Правила повідомлень комітів англійською (імператив, ~50 символів у темі); порівняння поганих і добрих повідомлень.
- [П] `git commit -m "..."`, перевірка `nothing to commit, working tree clean`.
- [П] `git log`, `git log --oneline`, `HEAD -> main`, `git show <hash>`, `--stat`, перегляд старої версії файлу `git show <hash>:<path>`.
- [+] **Conventional Commits** (`feat:`, `fix:`, `docs:`, `refactor:`, `chore:`).
- [+] Виправлення останнього локального коміту через **`git commit --amend`** (застереження: не для вже надісланих).
- [+] Теги й версіонування: **`git tag`** (lightweight vs annotated) і базовий SemVer (`v1.0.0`).
- Візуали: `[MPL]` ланцюжок комітів із хешами, `HEAD -> main` і анотованим тегом; `[HTML]` анатомія повідомлення Conventional Commit.

### `05.gitignore-secrets-and-ai.md` — .gitignore, захист секретів та AI у локальному Git
- [П] Службові, тимчасові, редакторські й `build`-файли (`.DS_Store`, `Thumbs.db`, `.vscode/`, `node_modules/`, `*.log`, `*.tmp`); синтаксис `.gitignore` і чому сам `.gitignore` комітиться.
- [П] Секрети (паролі, API-ключі, токени, персональні дані), шаблон `.env` + `.env.example`.
- [П] Обмеження `.gitignore`: `git rm --cached <file>` припиняє відстеження, але НЕ видаляє файл із минулих комітів.
- [П] Реальний кейс: **відкритий каталог `.git/` у вебкорені** (коли публікація папки сайту разом із `.git/` дозволяє скачати весь вихідний код і старі секрети; фактчек на реальному класі інцидентів / OWASP / публічному дослідженні).
- [П] AI у локальному Git: розбір `git status` і помилок, генерація повідомлень комітів із `git diff --staged` (умова про розділення кількох завдань і перевірку секретів), правила для AI-агентів (робити коміт-точку збереження перед великим рефакторингом агента, перевіряти `git diff`).
- Візуали: `[HTML]` анотований `.gitignore` + матриця «чи відстежить Git файл?»; `[MPL]` чому `git rm --cached` не чистить попередні коміти.

---

## Модуль 3. GitHub і віддалений репозиторій — `03.github-and-remotes/`

*Контекст: публікація `dev-notes` на реальному тестовому репозиторії GitHub, робота через HTTPS/SSH та `gh`.*

### `01.github-repository.md` — Віддалений репозиторій на GitHub та README.md
- [П] Навіщо remote: резервна копія, робота з різних машин, спільна розробка; GitHub не автосинхронізується як хмарний диск.
- [П] Ім'я, опис, видимість (*public* vs *private*), учасники, файли, історія; перевірка `git ls-files` перед першим надсиланням.
- [П] `README.md` і базовий Markdown (заголовки, списки, блоки коду, посилання, приклад `README.md` для `dev-notes`).
- [+] Розширена шпаргалка Markdown: таблиці, зображення, бейджі, чек-листи, посилання на заголовки.
- Візуали: `[UML]` огляд локального репозиторію, GitHub і другого комп'ютера; `[SCR]` головна сторінка тестового репозиторію `dev-notes` на GitHub (рамки `1–5`).

### `02.auth-and-connecting.md` — Автентифікація, підключення origin та перший push
- [П] Створення **порожнього** репозиторію на GitHub (без README, `.gitignore` і ліцензії, якщо історія вже є локально).
- [П] `git remote add origin <url>`, `git remote -v`, `git remote set-url origin <new-url>`, типові помилки `repository not found` / `remote origin already exists`.
- [П] Чому пароль GitHub не працює з 13 серпня 2021 року. Усі сучасні способи автентифікації (`::tabs` + «коли що»):
  - Git Credential Manager (Windows / macOS) через браузер;
  - **Fine-grained PAT** (рекомендована заміна Classic PAT, огляд прав і строку дії);
  - **SSH-ключі** (`ssh-keygen -t ed25519`, `~/.ssh/config`, додавання ключа на GitHub, `ssh -T git@github.com`).
- [П] Перший `git push -u origin main`, роль `-u` (upstream tracking), перевірка результату у браузері.
- [+] **GitHub CLI (`gh`)**: `gh auth login`, `gh repo create`, `gh repo view --web`.
- Візуали: `[SCR]` сторінка `New repository` на GitHub (`1–5`); `[SCR]` налаштування Fine-grained PAT і SSH-ключа на GitHub; `[UML]` SSH-перевірка й автентифікація при `git push`; `[HTML]` порівняння HTTPS+GCM vs Fine-grained PAT vs SSH.

### `03.clone-fetch-and-pull.md` — Клонування, fetch і pull
- [П] `git clone <url>` (і `git clone <url> <dir>`), перехід у створену папку, перевірка `git remote -v`, локальний `git config` на новому комп'ютері.
- [П] Дві незалежні копії; перевірка 3 причин, чому коміту «немає на GitHub» (`ahead of 'origin/main'`).
- [П] **`git fetch` окремо від `git pull`**: що таке remote-tracking refs (`origin/main`), як подивитися різницю перед об'єднанням (`git log HEAD..origin/main`), чому `git pull = git fetch + git merge`.
- [П] Оновлення *fast-forward*, перевірка `git status` і `git log --oneline` до й після.
- [+] **Git LFS** (Large File Storage): коли потрібен для медіа/бінарників, ліміти GitHub, базовий workflow (`git lfs install`, `git lfs track`).
- Візуали: `[VIZ]` інтерактивний `GitStage.vue` (`git clone`, `git fetch` → оновлення `origin/main` без зміни робочих файлів → `git merge`/`git pull`); `[MPL]` схема *fast-forward* при `git pull`; `[VIDEO]` «`git fetch` vs `git pull` і чому коміт не з'явився на GitHub».

### `04.github-history-and-releases.md` — Історія змін на GitHub та пошук регресій
- [П] Список комітів на GitHub, сторінка одного коміту зі зміненими рядками, URL порівняння `compare/hash1...hash2`.
- [П] Пошук коміту, який зламав сторінку: `git log --oneline -- <file>` + `git show` і кнопка `History` на GitHub.
- [+] Діагностика в історії: **`git blame`**, **`git grep`**, **`git bisect`** (`start`, `bad`, `good`, `reset` — пошук проблемного коміту бінарним пошуком).
- [+] **GitHub Releases**: публікація релізу з анотованого тегу (`git tag v1.0.0`, `git push origin v1.0.0`), release notes і артефакти.
- Візуали: `[SCR]` сторінка коміту та `History` файлу на GitHub (`1–4`); `[MPL]` схема бінарного пошуку `git bisect` на лінії з 8 комітів.

### `05.security-and-ai-remotes.md` — Безпека віддаленого репозиторію та AI при роботі з remotes
- [П] Перевірка перед `git push`: `git status`, `git log`, `git ls-files`, аудит конфігів (`config.js`, `settings.json`, `.env`).
- [П] GitHub `push protection` і secret scanning (чому це страховка, а не гарантія).
- [П] Чому приватний репозиторій ≠ сейф; реальний кейс **Uber (жовтень 2016)** (фактчек цифр: ~57 млн користувачів/водіїв, ~600 тис. посвідчень, розкриття у 2017).
- [П] Порядок дій при витоку секрету: 1) відкликати/змінити ключ, 2) прибрати з поточного коду, 3) перевірити журнали сервісу, 4) за потреби чистити історію.
- [+] Чистка історії через **`git filter-repo`** (принцип роботи, обов'язковий backup, чому потребує координації всієї команди).
- [П] AI при роботі з remote: розбір помилок (`repository not found`, `Authentication failed`, `rejected`), заборона `--force`, абсолютна заборона надсилати токени/`.env`/URL із токеном у вебчат чи AI-агенту.
- Візуали: `[MPL]` алгоритм дій при витоку секрету; `[HTML]` приклад маскування токена перед передачею в AI.

---

## Модуль 4. Гілки та спільна розробка — `04.branches-and-collaboration/`

*Контекст: фічі, багфікси, справжні PR та Code Review у тестовому GitHub-репозиторії `dev-notes`.*

### `01.branches-fundamentals.md` — Гілки Git, перемикання та тимчасове збереження змін
- [П] Навіщо паралельні гілки; `main` як стабільна версія; іменування гілок (`fix-mobile-nav`, `add-search-filter`).
- [П] Дешевизна гілок (це вказівник на коміт, не копія папки).
- [П] `git branch`, `git switch -c <name>`, `git switch <name>`; поведінка незакомічених змін при перемиканні; перевірка поточної гілки в `prompt` і `git status`.
- [П] Зв'язок зі старими інструкціями: `git checkout` vs розділення у Git 2.23 (`switch` і `restore`).
- [+] **`git stash`**: `git stash push -m "..."`, `git stash list`, `git stash pop` / `apply`, `git stash drop` (що робити, коли треба терміново перемкнутися з незакінченою роботою).
- Візуали: `[MPL]` граф гілки `fix-mobile-nav`, що відходить від `main`; `[VIZ]` інтерактивний `GitStage.vue` створення/перемикання гілки й `git stash`; `[VIDEO]` «Гілка — це не копія папки: як працює `HEAD`».

### `02.feature-workflow-and-local-merge.md` — Робота в окремій гілці та локальний merge
- [П] Принцип «одне завдання — одна гілка»; повний цикл: `switch -c` → редагування → `diff` → `add` → `diff --staged` → `commit` → `git push -u origin <branch>`.
- [П] Порівняння гілки з `main` перед PR: `git log --oneline main..fix-mobile-nav` (2 крапки) vs `git diff main...fix-mobile-nav` (3 крапки).
- [П] **Локальний `git merge`**: *fast-forward merge* vs *3-way merge* (коміт злиття з двома батьками).
- Візуали: `[MPL]` різниця між `main..branch` і `main...branch`, коли `main` пішов уперед; `[MPL]` *fast-forward* vs *3-way merge* (до/після); `[SCR]` список гілок і плашка `Compare & pull request` на GitHub.

### `03.pull-requests-and-merge-strategies.md` — Pull Request та стратегії злиття
- [П] Призначення `pull request` (PR): перевірка й збереження контексту рішень.
- [П] Створення PR: `base` vs `compare`, назва, опис із розділом «Як перевірити», `Draft PR`.
- [П] Додаткові коміти у ту саму гілку автоматично оновлюють відкритий PR.
- [П] Усі 3 стратегії злиття на GitHub + блок «коли що» (`::callout`): **Merge commit**, **Squash and merge**, **Rebase and merge** (плюс `Delete branch` після злиття).
- [+] Створення PR через **`gh pr create`**, **`gh pr checkout`**, шаблон PR (`.github/pull_request_template.md`).
- Візуали: `[SCR]` сторінка створення PR на GitHub (`1–5`); `[MPL]` порівняння графу історії після Merge commit vs Squash vs Rebase; `[VIZ]` інтерактивний цикл PR (від `switch -c` до `Merged` і видалення гілки).

### `04.code-review-and-sync.md` — Code Review, оновлення main та модель Fork + PR
- [П] Модель Collaborators: додавання учасника, перегляд опису й `Files changed` за чек-листом (релевантність, відсутність сміття/секретів, читабельність, сусідні місця).
- [П] Локальна перевірка чужої гілки (`git fetch` + `git switch <branch>`) — **два сценарії**: у парі одногрупників та запасний solo-сценарій (другий локальний клон / PR із власної гілки).
- [П] Коментарі до рядків, `Comment` / `Approve` / `Request changes`, відповідь автора новими комітами, повторна перевірка, `Resolve conversation`.
- [П] Синхронізація після злиття: `git switch main`, `git pull`, видалення злитої гілки локально (`git branch -d`, пояснення захисту `not fully merged`) та на GitHub (`git push origin --delete`).
- [+] Модель **Fork + Pull Request** (open source): fork → clone → remote `upstream` → гілка → PR між репозиторіями → синхронізація форку.
- Візуали: `[SCR]` вкладка `Files changed` із реальним коментарем до рядка й `Review changes` (`1–5`); `[UML]` послідовність PR + Code Review + правки + Merge + Pull; `[MPL]` порівняння моделей Collaborators vs Fork + PR.

### `05.team-governance-and-ai-review.md` — Правила репозиторію, CI, GUI-клієнти та AI у командній роботі
- [П] AI у спільній розробці: генерація чернетки опису PR з `main..branch` / `main...branch`, пошук потенційних проблем (перевірка кожної гіпотези на працюючому сайті), пояснення коротких зауважень рев'юера, робота з AI-агентами в окремих гілках (агент робить правки в гілці, людина рев'юїть `diff` і тестує перед PR).
- [+] **Branch protection / Rulesets** на GitHub (заборона прямого `push` у `main`, обов'язкове рев'ю й статус-чеки).
- [+] **`CODEOWNERS`** (автоматичне призначення рев'юерів на папки/файли).
- [+] Вступ до **GitHub Actions / CI** (мінімальний `.github/workflows/check.yml`, який перевіряє HTML/лінки при кожному PR, статус-чеки у PR).
- [+] Порівняльний огляд GUI-клієнтів Git (VS Code Source Control + Git Graph, GitHub Desktop, Lazygit) з блоком «коли CLI, а коли GUI».
- Візуали: `[SCR]` статус-чек Actions у PR та вкладка Rulesets на GitHub; `[SCR]` порівняльний кадр VS Code Source Control; `[HTML]` мінімальний приклад `CODEOWNERS` і workflow-файлу.

---

## Модуль 5. Конфлікти, відновлення та публікація — `05.conflicts-and-recovery/`

*Контекст: навмисна розбіжність історій, конфлікт, відновлення зіпсованих файлів і комітів, повна публікація `dev-notes` на GitHub Pages.*

### `01.divergent-histories.md` — Розбіжність історій, pull.rebase false та rebase
- [П] Чому GitHub відхиляє `git push` (`! [rejected] ... remote contains work that you do not have locally`) і чому `--force` руйнує чужу роботу.
- [П] **Тут уперше налаштовується `git config --global pull.rebase false`** із повним розумінням merge vs rebase: перевірка `git status` до й після `git pull`, перевірка сайту (Git об'єднує текст, а не зміст!), `git log --oneline --graph`.
- [+] **`git rebase`** (звичайний: перебазування локальної гілки на свіжий `main`, коли варто й коли **заборонено** — золоте правило не переписувати спільну історію), короткий огляд **`git rebase -i`** (squash/reword/drop), **`git rebase --abort`**, та **`git cherry-pick`**.
- Візуали: `[MPL]` розійшлися локальна й віддалена лінії → `! [rejected]` → `pull` (merge commit); `[VIZ]` інтерактивний `GitStage.vue`: merge vs rebase графічно; `[MPL]` робота `git cherry-pick`; `[VIDEO]` «`merge` vs `rebase`: коли який спосіб обирати».

### `02.merge-conflicts.md` — Конфлікти злиття: читання маркерів та розв'язання
- [П] Чому виникає конфлікт і як зменшити їх частоту (короткі гілки, частий `pull`, домовленість про зони коду).
- [П] Стан `MERGING` у `prompt`, `both modified` у `git status`, безпечний відкат **`git merge --abort`**.
- [П] Розбір маркерів `<<<<<<< HEAD`, `=======`, `>>>>>>>`, вибір підсумкового коду (поточний / вхідний / обидва / ручна комбінація), кнопки Accept у VS Code.
- [П] Пошук забутих маркерів, перевірка сайту в браузері, завершення через `git add` → `git status` → `git commit` → `git push`.
- [П] Обидва сценарії практики: у парі одногрупників та solo через два локальні клони.
- Візуали: `[HTML]` кольорова анатомія конфліктного фрагмента в `index.html`; `[SCR]` VS Code Merge Conflict UI (`Accept Current / Incoming / Both`); `[VIZ]` інтерактивний крок-за-кроком розв'язання конфлікту; `[VIDEO]` «Що насправді роблять маркери конфлікту».

### `03.recovery-and-undo.md` — Відновлення після помилок: restore, revert, reset та reflog
- [П] Матриця рішень: що сталося (до коміту / у staging / у локальному коміті / у вже надісланому коміті) → яку команду вибрати.
- [П] `git restore <file>` (безповоротне скидання незакомічених правок — спершу `git diff`!), контраст із `git restore --staged <file>`.
- [П] Дрібна помилка у надісланому коміті → виправлення новим комітом; повне скасування надісланого коміту → **`git revert --no-edit <hash>`** (і скасування самого revert, якщо помилився).
- [+] Відновлення конкретного файлу зі старого коміту: **`git restore --source=<hash> <file>`**.
- [+] Очищення невідстежуваного сміття: **`git clean -n`** (dry run) і `-f` / `-d`.
- [+] Три режими **`git reset`** (`--soft`, `--mixed`, `--hard`) + **`git reflog`** як рятівне коло для «втрачених» комітів після помилкового `reset`.
- Візуали: `[MPL]` дерево вибору команди відновлення (4 основні + 3 `deep-dive`); `[VIZ]` інтерактивний `GitStage.vue` порівняння `reset --soft / --mixed / --hard` і `revert` (вплив на `HEAD`, staging area та working tree); `[VIDEO]` «`revert` vs `reset` vs `restore`».

### `04.repository-audit-and-github-pages.md` — Аудит репозиторію та публікація через GitHub Pages
- [П] Чек-лист перевірки репозиторію перед показом/здачею: актуальна `main`, чиста історія, `git ls-files` і відсутність секретів, `README.md` з лінком на живий сайт, закриті PR/гілки, перевірка через **свіжий `git clone` у порожню папку**.
- [П] GitHub Pages (`Deploy from a branch`, `main`, `/ (root)`): обмеження (лише статика, public на Free плані, `index.html` у корені, затримка до 10 хв, регістр літер файлів, вкладка `Actions`).
- [П] **Пастка root-relative шляхів**: чому `/css/style.css` працює локально на `/` і ламається на `https://user.github.io/dev-notes/` (виправлення на відносні шляхи).
- [П] Корисні файли Pages: **`404.html`**, **`.nojekyll`**, власний домен (**`CNAME`**).
- [П] Блок «коли що» (`::callout`): **GitHub Pages vs Netlify vs Vercel vs Cloudflare Pages**.
- [+] Публікація **GitHub Pages через GitHub Actions workflow** (build-крок, deploy artifact, контроль версій у `.github/workflows/pages.yml`).
- Візуали: `[SCR]` `Settings → Pages` і вкладка `Actions` на тестовому репо (`1–5`); `[HTML]` порівняння `/css/style.css` vs `./css/style.css` на GitHub Pages subpath; `[SCR]` опублікований живий сайт `dev-notes`.

### `05.ai-troubleshooting-and-capstone.md` — Розбір складних проблем з AI та фінальне завдання
- [П] Як просити AI допомогти з конфліктом чи зламаним станом: повний контекст (`git status`, `git log --oneline -5`, конфліктний фрагмент), вимога дати **2–3 варіанти з описом наслідків** (файли, історія, оборотність, доля чужих комітів), заборона `reset --hard`, `--force`, `clean`.
- [П] Три питання перед будь-якою командою скасування або об'єднання; перевірка після виконання.
- [П] Безпечна поведінка при використанні AI-агентів у конфліктах та аваріях (не дозволяти автовиконання `push --force`/`reset --hard`, перевіряти diff та роботу в браузері).
- [П] Підсумкова наскрізна перевірка `dev-notes` (без балів і без формату ДЗ): відтворюване клонування, перевірка Pages, живих лінків і історії.
- Візуали: `[MPL]` три питання безпеки перед незворотною командою Git; `[UML]` цикл діагностики проблеми за участю AI-агента.

---

## Перелінковка й оновлення сайту

| Напрямок | Де ставити посилання |
|---|---|
| `content/index.md` | Нова картка **«Командний рядок, Git і GitHub»** → `/tools/git/command-line/terminal-and-shell` (або `/tools/git/`) |
| Новий курс → сусідні | На [`content/19.ai-core/`](../content/19.ai-core/) (принципи промптів, структура, галюцинації, захист даних, перевірка результатів), [`content/20.ai-developer/`](../content/20.ai-developer/) (Vibe Coding workflow, контекст проєкту, відновлення, публікація), [`content/07.tools/01.docker/`](../content/07.tools/01.docker/) (перевірка контейнерних середовищ), [`content/23.cms/01.modern-cms/16.bonus-keystatic-astro/`](../content/23.cms/01.modern-cms/16.bonus-keystatic-astro/) (Git-based workflow) |
| Сусідні → новий курс | Оновити відповідні згадки Git/GitHub/Pages у `19.ai-core`, `20.ai-developer`, `07.tools/01.docker` та `23.cms` (усі посилання перевірити в браузері за `SKILL.md` §2.10) |

---

## Реалістичний план робіт після фінального погодження

1. **Фактчек інцидентів та середовища:** перевірити першоджерела GitLab (2017), Git/BitKeeper (2005), Uber (2016) та інцидент витоку `.git/`; підготувати середовище для PowerShell (`pwsh` або Docker-образ) та Linux `bash` (Docker).
2. **Стенди `samples/tools/git/` і тестовий GitHub-репо:** створити сайт `dev-notes`, скрипти відтворення сценаріїв, підтвердити акаунт/видимість і створити тестовий репо на GitHub через `gh CLI` (з реальним PR, review, Ruleset, Actions, GitHub Pages).
3. **Спільні візуальні компоненти:** створити `CliStage.vue` та `GitStage.vue` у `components/viz/` (на базі `VizPlayer.vue`), налаштувати папки `tools/figures/git/` і `tools/figures-html/tools/git/`, перевикористати `_annotate.py`.
4. **Написання по модулях (1 → 2 → 3 → 4 → 5):** для кожного модуля — генерація реальних виводів, фігур, `[SCR]` скріншотів, інтеграція `<!-- VIDEO -->` слотів, перевірка емодзі/MDC/посилань.
5. **Інтеграція та верифікація:** `content/index.md`, двостороння перелінковка, `pnpm dev` у `kostyl.dev`, візуальний огляд усіх сторінок (без сирих `::`, битих зображень, непрацюючих якорів чи інтерактивних сцен).
