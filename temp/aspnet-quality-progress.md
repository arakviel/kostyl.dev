# Стан роботи: модуль «Якість проєкту» і модуль GitHub Actions

Читати після стиснення контексту або в новій сесії. План і рішення: `temp/aspnet-quality-plan.md`.
Норми: `.agents/skills/college-lectures/SKILL.md` (перечитати повністю) і пам'ять проєкту.

## Доручення (2026-12-24)

«можеш сам запускати. Пиши всі наступні автономно, дотошно і за всіма узгодженими нормами.»

Тобто: усі решта лекцій без проміжних погоджень; dev-сервер, Docker і VS Code Web запускати самому.
Не комітити й не пушити. Демо-репозиторій на GitHub не створювати без окремого дозволу.

## Чекліст

Модуль `content/01.csharp/11.aspnet/14.quality/`:

- [x] 03 compiler-analyzers
- [x] 04 more-analyzers
- [x] 01 quality-gates (2026-12-24; каст 01-exit-code, 1 схема; сторінка перевірена)
- [x] 02 formatting (2026-12-24; приклади 02-format, 03 і 04 тепер накладаються поверх нього; касти, скріншоти й відео 03 перезняті)
- [x] 05 security (2026-12-24; приклади 05-security, касти security/, відео атаки, схеми; сторінка перевірена)
- [x] 06 custom-analyzer (2026-12-24; приклади 06-analyzer, касти, відео Fix All, 2 схеми; сторінка перевірена)
- [x] 07 code-inspection + домашнє 1 (2026-12-24; приклади 07-inspection з tools/inspect.cs, касти, відео SARIF Viewer, схема; сторінка перевірена)
- [x] 08 tests-gate (2026-12-24; приклад 08-tests з draft/, 3 касти, відео звіту Stryker, 4 зображення; сторінка перевірена)
- [x] 09 safe-migrations (проєкт samples/aspnet/quality/09-migrations; casts 01-04; 1 фігура, 1 знімок VS Code)
- [x] 10 api-contract + ДЗ-2 (samples/aspnet/quality/10-contract; casts 01-04; відео anim-01-types; 1 фігура)
- [x] 11 frontend-quality (samples/aspnet/quality/11-frontend; casts 01-04; відео anim-01-oxc; 1 знімок)
- [x] 12 git-hooks (samples/aspnet/quality/12-hooks; casts 01-04; 1 фігура, 1 знімок VS Code)
- [x] 13 container-quality
- [x] GitHub Actions: `content/07.tools/03.git/06.github-actions/` 01–10 (перед лекцією 14)
  - [x] 01 CI/CD і перший workflow  - [x] 02 події та фільтри  - [x] 03 jobs і matrix  - [x] 04 actions і composite  - [x] 05 contexts, outputs, артефакти, кеш  - [x] 06 secrets, GITHUB_TOKEN, OIDC  - [x] 07 PR checks, rulesets  - [x] 08 debug, actionlint, act  - [x] 09 reusable workflows, Pages  - [x] 10 pipeline security
- [x] 14 ci-gate + домашнє 3 (2026-12-24; приклади 14-ci з draft/renovate.json, відео anim-01-commits, схема, 2 знімки PR Polly; job перевірені в act на чистих клонах; CodeQL, Dependabot і ruleset на GitHub не запускалися)
- [x] фінальний прохід (2026-12-24): посилання, навігація, перевірка всіх 25 сторінок; лишилися лише 404 на файли зразків до push

## Що входить у кожну лекцію

1. Факти: версії та поведінка з пакетів, офіційної документації та запуску (Context7 / web), не з пам'яті.
2. Приклади `samples/aspnet/quality/NN-тема/` з `apply.sh`, що накладає шар на попередній стан.
3. Касти: `tools/casts/csharp/aspnet/quality/<slug>/*.scn` -> `python3 tools/casts/record.py <scn>`.
4. Схеми HTML+CSS: `tools/figures-html/csharp/aspnet/quality/<slug>/` -> `python3 tools/figures-html/render.py`.
5. Скріншоти з позначками та відео: `tools/vscode-shots/` (README там). Відео вставляти `::zoom-video`.
6. Паспорт кожного нового інструмента, розбір ключів, «коли що», посилання, `## Документація`.
7. «Спробуйте» після понять, 6–10 питань, шпаргалка, 3–5 практичних завдань (розв'язки перевірені запуском).
8. Перевірка: `uv run --with playwright python tools/vscode-shots/check_page.py <шлях>`; grep емодзі та «лекці».
9. Оновити посилання вперед у попередніх лекціях і чекліст вище.

## Середовище

- .NET: `export DOTNET_ROOT=$HOME/.local/share/mise/installs/dotnet/10.0.404; export PATH="$DOTNET_ROOT:$PATH" DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1; unset CI`
- Dev-сервер: `NODE_OPTIONS=--max-old-space-size=14336 node ./node_modules/nuxt/bin/nuxt.mjs dev --port 3100` (фоном, зупиняти за PID).
- Касти .NET: образ `kostyl-dotnet-casts` (`tools/casts/Dockerfile.dotnet`), директиви `@image @sandbox copy @copy @cd @timeout @size`.
- Демо-папки VS Code копіювати в scratchpad; там вимкнений autosave (`tools/vscode-shots/settings.json`).

## Пастки, вже знайдені

- Перед кожним закриваючим `::` / `:::` / `::::` порожній рядок.
- `::code-tree` з файлами без розширення рендериться порожнім.
- Повний кадр скріншота не читається: обрізати (`.wide-img` має max-height 400px).
- serve-web і VS Code без `files.autoSave: off` зберігають правки з відео.
- Demo-папка потребує `security.workspace.trust.enabled: false`, інакше Restricted Mode.
- concat у ffmpeg округлює тривалість кадрів: `lib.encode` робить окреме посилання на кожен кадр.
- Грубий `sed 's|.*/src/||'` губить рядки BannedApi (URL містить /src/).

## Ланцюжок прикладів

`start` -> `02-format/apply.sh` -> `03-compiler/apply.sh` -> `04-analyzers/apply.sh` -> далі кожен новий шар
викликає попередній. Нові .cs файли проганяти через `dotnet csharpier format`; `.editorconfig` у кожному
шарі повний (форматування + правила аналізаторів). Перевірка шару: build без попереджень,
`dotnet csharpier check .`, `dotnet format --verify-no-changes`.

Касти: у кожному `.scn` спершу `cp -r ~/l2/. .`, потім наступні шари. `tools/casts/dump.py` друкує текст касту.
Скрипти знімків: `tools/vscode-shots/` (бібліотека), разові скрипти в scratchpad.

Нотатки про середовище (2026-12-24):
- VS Code Web: якщо Problems порожні, а в Output «C#» висить «Locating .NET runtime», перезапустіть serve.sh
  (накопичуються покинуті сесії з 3-годинним очікуванням).
- PostgreSQL для демонстрацій: контейнер `kostyl-quality-db` (порт 54329), запущений мною; зупинити наприкінці.
- Команди з `rm -rf $VAR` і `sh -c` з `rm` блокує перевірка безпеки: нові тимчасові папки створювати через `mktemp -d`.
- Webview розширень VS Code (SARIF Viewer) порожній за емульованого device_scale_factor: `open_code(..., webview=True)`.
- jq доданий в образ `kostyl-dotnet-casts`. Перед записом `dotnet run file.cs` запустити його приховано (інакше в касті restore).
- Зауваження `CompilationEnd` у VS Code видно лише з `analyzerDiagnosticsScope: fullSolution`.
- gitleaks оголошено feature-complete, у лекції 05 поруч показано Betterleaks.

## Відкриті питання до користувача

- Чи створювати демо-репозиторій на GitHub для знімків вкладки Actions (потрібен окремий дозвіл).
- Покриття: тільки Microsoft.Testing.Extensions.CodeCoverage (coverlet.MTP за замовчуванням не рахує тіла async-лямбд: 99,4 % замість 79,1 %).
- Stryker.NET міряти лише з Testcontainers: зі спільною базою оцінка інша. Касти з тестами бази: TEST_DATABASE=host.docker.internal:54329.
- record.py не підтримує перенесення рядка `\` у сценарії.
- Заголовки `{title=…}` у ::note/::warning/::tip/::caution сайт НЕ показує: заголовок пишемо жирним у тексті блоку.
- Squawk: не бачить SQL у блоках DO (--idempotent); розширення VS Code не читає .squawk.toml.
- Образ кастів: додано squawk 2.76.0 і postgresql-client.
- Образ кастів: додано Node 26 і oasdiff 1.46.0.
- VS Code для знімків: термінал лише з terminal.integrated.gpuAcceleration=off (додано в tools/vscode-shots/settings.json).
- Екранна VS Code: встановлено розширення oxc.oxc-vscode 1.64.2.
- zsh: "$B:web/..." треба писати як "${B}:web/..." (інакше модифікатор :w).
- Root .gitignore ігнорує .vscode: у прикладах потрібен виняток !web/.vscode/.

## Нотатки після лекції 13

- Образ кастів: hadolint 2.17.0 і trivy 0.77.0, закріплені за digest.
- `tools/casts/record.py`: декодування UTF-8 інкрементне (раніше таблиці Trivy отримували U+FFFD на межі шматків).
- Приклад 13: `tools/container.cs` не віддає сканеру Docker socket (`docker save` + `trivy image --input`).
- Приклад `draft/` не копіюється `apply.sh`; якщо покласти його в копію, `trivy config .` зупинить перевірку.


## Нотатки модуля GitHub Actions

- Приклади: `samples/tools/git/actions/apply.sh <номер> <папка>` (шари накопичуються). act: `$SCRATCH/bin/act` 0.2.99.
- act і actionlint 1.7.12 не знають `background`/`wait`/`cancel` та `$/` (для лекції 08).
- act: паралельні job «Розмітка» й «Посилання» отримують однакову назву контейнера (лекція 04, для лекції 08). Після невдалих запусків act лишає контейнери: прибирати лише свої.
- Lockfile: `gh-actions-lock` 0.5.1 запускався бінарником зі scratchpad, не як розширення; пише журнал у ~/Library/Caches/gh-actions-lock.
- Версії actions: checkout v7.0.1, setup-node v7.2.0, setup-dotnet v6.1.0, cache v6.1.0, upload-artifact v7.0.2, download-artifact v8.0.2, upload-pages-artifact v5.0.1, deploy-pages v5.0.1, configure-pages v6.0.0.
- act: `upload-artifact@v7` не приймається (mime_type), локально підставляти @v4 і `--artifact-server-path`. `.actrc` з `--cache-server-path=` ігнорується: прапорець лише в командному рядку. Мій `~/.cache/actcache` перенесений у scratchpad.
