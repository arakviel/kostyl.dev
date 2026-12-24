# План модуля «Якість проєкту» (ASP.NET)

Обговорено 2026-12-23. Лекції пишуться за `.agents/skills/college-lectures/SKILL.md`.

## Рішення

- Розташування: `content/01.csharp/11.aspnet/14.quality/`.
- Приклади: `samples/aspnet/quality/`, новий TaskManager. Backend: .NET 10 Minimal API, EF Core, PostgreSQL. Frontend: React + TypeScript.
- Стартовий стан занедбаний: кожна лекція вмикає перевірку, вона знаходить реальні проблеми, ми їх виправляємо.
- `start/` містить занедбаний код, `NN-тема/` — файли, які додає лекція, і скрипт, що відтворює вивід.
- Студенти знають ASP.NET, EF Core, Git, базовий Docker. CI бачать уперше.
- Архітектурні тести: ArchUnitNET + AwesomeAssertions. Стара лекція `07.testing/18.architecture-testing.md` лишається, нова на неї посилається.
- Безпека: вбудовані security-правила, SonarAnalyzer.CSharp (аналог SecurityCodeScan), CodeQL. Про SecurityCodeScan один абзац (останній реліз 5.6.7, вересень 2022).
- Контракт API: і збіг згенерованої специфікації з `openapi.json`, і перевірка відповідей за схемою.
- Додані теми: gitleaks, Dependabot / Renovate, CPM + `global.json`, coverage + Stryker.NET (Stryker у «Поглиблено»).
- CI: лише GitHub Actions. oxfmt беремо з приміткою, що це 0.x (beta).
- Візуали: HTML+CSS-схеми, terminal casts, відео лише слотами. Команди, що різняться між ОС, — вкладками.

## Лекції

| № | Лекція | Зміст |
|---|---|---|
| 01 | Quality gates | де ловити помилку: IDE, hook, CI, merge; знайомство з TaskManager |
| 02 | Форматування | `.editorconfig`, CSharpier |
| 03 | Компілятор як перша перевірка | Roslyn-аналізатори, Nullable, `TreatWarningsAsErrors`, `Directory.Build.props`, CPM, `global.json` |
| 04 | Додаткові аналізатори | Roslynator, Meziantou.Analyzer, BannedApiAnalyzers |
| 05 | Безпека коду й пакетів | security-правила CA, SonarAnalyzer.CSharp, NuGet audit, gitleaks |
| 06 | Власний Roslyn-аналізатор | analyzer, code fix, тести |
| 07 | Інспекція рішення | ReSharper InspectCode, SARIF |
| 08 | Тести як quality gate | ArchUnitNET, AwesomeAssertions, coverage, Stryker.NET |
| 09 | Безпечні міграції | `dotnet ef migrations has-pending-model-changes`, Squawk |
| 10 | Контракт API | OpenAPI, contract-тести, oasdiff, openapi-typescript |
| 11 | Якість фронтенду | oxfmt, oxlint, knip |
| 12 | Git hooks | Lefthook, Commitlint, gitleaks у hook |
| 13 | Якість контейнера | Hadolint, Trivy |
| 14 | CI як фінальний gate | workflow з усіма перевірками модуля, CodeQL, Dependabot / Renovate; основи — посиланнями на модуль GitHub Actions |

Порядок: Git hooks і CI в кінці, бо вони запускають перевірки, які треба спершу пояснити.

## Домашні завдання (три проміжні)

1. Після лекції 07: форматування й аналізатори.
2. Після лекції 10: тести, міграції, контракт API.
3. Після лекції 14: фронтенд, hooks, контейнер, CI.

## Порядок роботи

Спершу пілот: занедбаний TaskManager і лекція 03 на схвалення, потім решта.

Стан на 2026-12-24: пілот (лекція 03) схвалений, лекція 04 зібрана (`04.more-analyzers.md`, приклади `04-analyzers`, 6 кастів, 3 скріншоти, 3 схеми, 2 відео). Побажання після пілота: більше відео та скріншотів, зум у плеєрах, довідкові розбори нових бібліотек із посиланнями (правило 2.11 скіла). Далі: решта лекцій модуля, потім GitHub Actions (перед лекцією 14). Відео перекодовують із окремим посиланням на кожен кадр 1/60 (concat з картинками гальмує рух).

Стан на 2026-12-23: пілот зібраний. Лекція `14.quality/03.compiler-analyzers.md`, приклади `samples/aspnet/quality/{start,03-compiler}`, касти й схеми під `csharp/aspnet/quality/compiler-analyzers/`, одне відео (mp4/webm у .gitignore). Нічого не закомічено.

Як знімали:
- касти: `python3 tools/casts/record.py tools/casts/csharp/aspnet/quality/compiler-analyzers/NN.scn`, образ `kostyl-dotnet-casts` (`tools/casts/Dockerfile.dotnet`);
- скріншоти й відео VS Code: `code serve-web` і headless Chrome через Playwright, потім обрізка до потрібної області (повний кадр 1280 pt на сторінці не читається);
- .NET 10.0.404 через mise (`samples/aspnet/quality/mise.toml`); системний `dotnet` — 11.0.

## Модуль GitHub Actions у Git-курсі

Окремий детальний модуль `content/07.tools/03.git/06.github-actions/`. Лекція 14 модуля якості на нього спирається, тому пишеться після нього.

| № | Лекція | Зміст |
|---|---|---|
| 01 | Що таке CI/CD і перший workflow | вкладка Actions, `on`, `jobs`, `steps`, читання логів |
| 02 | Синтаксис workflow і тригери | YAML, `push`, `pull_request`, фільтри, `workflow_dispatch`, `schedule` |
| 03 | Jobs, runners і matrix | `needs`, паралельність, ОС, `concurrency` |
| 04 | Actions із Marketplace | `uses`, версії, commit SHA, власний composite action |
| 05 | Дані між кроками | contexts, expressions, outputs, artifacts, cache |
| 06 | Secrets, variables і `GITHUB_TOKEN` | environments, `permissions`, OIDC |
| 07 | Перевірки pull request | required checks, rulesets, branch protection |
| 08 | Дебаг і локальна перевірка | debug logging, re-run, actionlint, `act` |
| 09 | Reusable workflows і деплой | `workflow_call`, environments з approval, GitHub Pages |
| 10 | Безпека pipeline | `pull_request_target`, script injection, злам Trivy у березні 2026 |

## Медіа

Усе, що можна показати, показується: скріншоти GUI з пронумерованими позначками, terminal casts для команд, короткі скрінкасти з підписами-інструкціями для дій мишею. Нові mp4 — поки в `public/videos/` (`git add -f`), перенесення на YouTube пізніше.

Скріншоти й скрінкасти GitHub вимагають демо-репозиторію на GitHub: перед створенням чи push спитати.
