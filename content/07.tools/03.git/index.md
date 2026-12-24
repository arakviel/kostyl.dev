---
title: "Командний рядок і контроль версій: Git та хостинг репозиторіїв GitHub"
description: "Практичний курс із командного рядка (Git Bash, PowerShell, bash, zsh), системи контролю версій Git і роботи з репозиторіями, Pull Request, Code Review та GitHub Pages на GitHub."
---

# Командний рядок і контроль версій: Git та хостинг репозиторіїв GitHub

Курс побудований навколо реального статичного вебжурналу **«Нотатки розробника» (`dev-notes`)** і розрахований на роботу з чотирма середовищами: **Git Bash (Windows)**, **PowerShell (Windows)**, **`bash` (Linux)** і **`zsh` (macOS)**. **Git** тут розглядається як локальна система контролю версій (*version control system, VCS*), а **GitHub** — як віддалений хостинг репозиторіїв (*repository hosting*) і платформа для спільної розробки.

::card-group

::card{title="Технологічний стек" icon="i-lucide-cpu"}

- **Git:** гілка `2.56.x` (записи терміналу зроблено на `2.56.1`)
- **Shell:** Git Bash, PowerShell 7+, `bash 5.x` / `3.2`, `zsh 5.9`
- **GitHub CLI:** `gh 2.106.1`
- **Приклади:** [samples/tools/git/](https://github.com/arakviel/kostyl.dev/tree/main/samples/tools/git)
- **Демо-репозиторій:** [arakviel/dev-notes-demo](https://github.com/arakviel/dev-notes-demo)

::

::card{title="Як влаштований курс" icon="i-lucide-layers"}

- **5 модулів × 5 компактних лекцій** і модуль **GitHub Actions** з 10 лекцій (35 матеріалів)
- У кожній лекції: **записи терміналу** з реальними командами (їх можна поставити на паузу й копіювати), схеми та знімки екрана, міні-завдання «Спробуйте», самоперевірка, шпаргалка і практичні завдання
- Розширені інженерні теми (внутрішня будова `.git`, `rebase`, `reset`, `reflog`, `bisect`) винесено в фіолетові рамки **«Поглиблено»**; GitHub Actions і rulesets розібрані в окремому модулі

::

::

---

## Модуль: Командний рядок і файли проєкту

::card-group

::card{title="Термінал, shell та середовище" to="/tools/git/command-line/terminal-and-shell" icon="i-lucide-terminal"}
Різниця між терміналом і `shell`, будова команди й `prompt`, коди завершення та налаштування вбудованого термінала VS Code.
::

::card{title="Файлове дерево, шляхи та навігація" to="/tools/git/command-line/paths-and-navigation" icon="i-lucide-folder-tree"}
Абсолютні й відносні шляхи, `.`, `..`, `~`, відмінності Windows / Git Bash / Linux / macOS, `pwd`, `ls`, `cd`, `Tab`.
::

::card{title="Робота з файлами та папками" to="/tools/git/command-line/files-and-folders" icon="i-lucide-files"}
`mkdir`, `touch`, `cat`, `cp`, `mv`, `rm` і перевірка шляху перед незворотною дією. Кейс GitLab 2017.
::

::card{title="Пошук, пайпи, права й оточення" to="/tools/git/command-line/pipes-search-and-environment" icon="i-lucide-filter"}
`grep`, `find`, `wc -l`, пайпи `|`, перенаправлення `>` / `>>`; у «Поглиблено» — `chmod`, `PATH`, `.bashrc`/`.zshrc`.
::

::card{title="Робочий потік і AI у терміналі" to="/tools/git/command-line/project-workflow-and-ai-cli" icon="i-lucide-bot"}
Запуск команд із кореня проєкту, історія команд, `Ctrl+R`, `Ctrl+C`, безпечні промпти та робота з AI-агентами.
::

::

---

## Модуль: Git та історія змін проєкту

::card-group

::card{title="Контроль версій і роль Git" to="/tools/git/git-basics/version-control-concept" icon="i-lucide-history"}
Чому копії папок не працюють, будова репозиторію, відмінність Git від GitHub та історія появи Git у 2005 році.
::

::card{title="Налаштування Git та git init" to="/tools/git/git-basics/setup-and-init" icon="i-lucide-settings-2"}
`user.name`, `user.email`, `init.defaultBranch`, `core.editor`, `core.autocrlf` і `.gitattributes`, перший `git init`.
::

::card{title="Staging area та git diff" to="/tools/git/git-basics/staging-and-diff" icon="i-lucide-file-diff"}
Tracked і untracked файли, читання `git diff`, `git add`, `git restore --staged`; у «Поглиблено» — `git add -p` та об'єкти `.git/`.
::

::card{title="Коміти й перегляд історії" to="/tools/git/git-basics/commits-and-history" icon="i-lucide-git-commit-horizontal"}
Атомарні коміти, повідомлення англійською, `git log --oneline`, `git show`; у «Поглиблено» — Conventional Commits, `--amend`, `git tag`.
::

::card{title=".gitignore, секрети та AI" to="/tools/git/git-basics/gitignore-secrets-and-ai" icon="i-lucide-shield-alert"}
Правила `.gitignore`, `.env` / `.env.example`, `git rm --cached`, ризик відкритого `.git/` і перевірка змін за допомогою AI.
::

::

---

## Модуль: GitHub і віддалений репозиторій

::card-group

::card{title="Репозиторій на GitHub і README" to="/tools/git/github-and-remotes/github-repository" icon="i-simple-icons-github"}
Роль віддаленого репозиторію, public vs private, `git ls-files`, оформлення `README.md` у Markdown.
::

::card{title="Автентифікація, remote і push" to="/tools/git/github-and-remotes/auth-and-connecting" icon="i-lucide-key-round"}
`git remote add origin`, GCM, Fine-grained PAT, SSH-ключі (`ed25519`), `git push -u origin main`, GitHub CLI `gh`.
::

::card{title="Клонування, fetch і pull" to="/tools/git/github-and-remotes/clone-fetch-and-pull" icon="i-lucide-download"}
`git clone`, дві незалежні копії, `git fetch` vs `git pull`, fast-forward; у «Поглиблено» — Git LFS.
::

::card{title="Історія на GitHub і релізи" to="/tools/git/github-and-remotes/github-history-and-releases" icon="i-lucide-search-code"}
`compare`, історія файлу, пошук регресій; у «Поглиблено» — `git blame`, `git bisect`, `git grep`, GitHub Releases.
::

::card{title="Безпека remotes та AI" to="/tools/git/github-and-remotes/security-and-ai-remotes" icon="i-lucide-lock"}
Push protection, приватний репозиторій ≠ сейф (кейс Uber 2016), дії при витоку секрету, `git filter-repo` і правила для AI.
::

::

---

## Модуль: Гілки та спільна розробка

::card-group

::card{title="Гілки Git і git stash" to="/tools/git/branches-and-collaboration/branches-fundamentals" icon="i-lucide-git-branch"}
`main` і гілка завдання, `git branch`, `git switch -c`, зв'язок із `git checkout`; у «Поглиблено» — `git stash`.
::

::card{title="Робота у гілці й локальний merge" to="/tools/git/branches-and-collaboration/feature-workflow-and-local-merge" icon="i-lucide-git-merge"}
`main..branch` vs `main...branch`, fast-forward merge та 3-way merge.
::

::card{title="Pull Request і стратегії злиття" to="/tools/git/branches-and-collaboration/pull-requests-and-merge-strategies" icon="i-lucide-git-pull-request"}
Створення PR, Draft PR, Merge commit vs Squash vs Rebase; у «Поглиблено» — `gh pr create` і шаблон PR.
::

::card{title="Code Review, pull і Fork + PR" to="/tools/git/branches-and-collaboration/code-review-and-sync" icon="i-lucide-message-square-code"}
Перевірка чужих змін у парі й у solo-режимі, оновлення `main`, видалення гілок; у «Поглиблено» — Fork + PR.
::

::card{title="Правила репо, CI, GUI та AI" to="/tools/git/branches-and-collaboration/team-governance-and-ai-review" icon="i-lucide-workflow"}
AI для PR і review; у «Поглиблено» — Rulesets, `CODEOWNERS`, GitHub Actions CI, VS Code / GitHub Desktop / Lazygit.
::

::

---

## Модуль: Конфлікти, відновлення та публікація

::card-group

::card{title="Розбіжність історій і rebase" to="/tools/git/conflicts-and-recovery/divergent-histories" icon="i-lucide-git-fork"}
Чому виникає `! [rejected]`, налаштування `pull.rebase false`, `git log --graph`; у «Поглиблено» — `git rebase` і `cherry-pick`.
::

::card{title="Конфлікти злиття" to="/tools/git/conflicts-and-recovery/merge-conflicts" icon="i-lucide-triangle-alert"}
Стан `MERGING`, `git merge --abort`, розбір маркерів, VS Code Merge Editor, завершення злиття.
::

::card{title="Відновлення: restore, revert, reset" to="/tools/git/conflicts-and-recovery/recovery-and-undo" icon="i-lucide-undo-2"}
Матриця рішень, `git restore`, `git revert`; у «Поглиблено» — `restore --source`, `clean`, `reset` і `reflog`.
::

::card{title="Аудит репозиторію й GitHub Pages" to="/tools/git/conflicts-and-recovery/repository-audit-and-github-pages" icon="i-lucide-globe"}
Чек-лист перед показом, публікація `dev-notes`, пастка root-relative шляхів, `404.html`, `.nojekyll`, `CNAME`, Actions workflow.
::

::card{title="AI-діагностика і підсумок" to="/tools/git/conflicts-and-recovery/ai-troubleshooting-and-capstone" icon="i-lucide-check-check"}
Безпечний розбір конфліктів з AI, три питання перед незворотною командою та наскрізна перевірка `dev-notes`.
::

::

---

## Модуль: GitHub Actions

::card-group

::card{title="CI/CD і перший workflow" to="/tools/git/github-actions/ci-cd-and-first-workflow" icon="i-lucide-play"}
CI, CD і будова workflow: події, jobs, кроки; перший запуск перевірки `dev-notes` на вкладці Actions.
::

::card{title="Події та фільтри" to="/tools/git/github-actions/triggers-and-filters" icon="i-lucide-filter"}
`push`, `pull_request`, ручний запуск і розклад, фільтри гілок та шляхів, `concurrency`, `actionlint`.
::

::card{title="Jobs, runners і matrix" to="/tools/git/github-actions/jobs-and-matrix" icon="i-lucide-layout-grid"}
Паралельні jobs, `needs`, `matrix`, runners, умови `if` та підсумковий job.
::

::card{title="Готові actions і власна composite action" to="/tools/git/github-actions/actions-and-composite" icon="i-lucide-package"}
Marketplace, `uses` і `with`, версії та commit SHA, lockfile, власна composite action.
::

::card{title="Contexts, outputs, артефакти й кеш" to="/tools/git/github-actions/data-and-caching" icon="i-lucide-database"}
Contexts і вирази, `outputs`, звіт запуску, артефакти та кеш залежностей.
::

::card{title="Секрети, GITHUB_TOKEN і OIDC" to="/tools/git/github-actions/secrets-and-tokens" icon="i-lucide-key-round"}
`secrets` і `vars`, маскування, `GITHUB_TOKEN` і `permissions`, коментар у PR, OIDC.
::

::card{title="Перевірки pull request і rulesets" to="/tools/git/github-actions/pr-checks-and-rulesets" icon="i-lucide-shield-check"}
Обов'язкові перевірки, rulesets гілки `main`, пастка пропущених job, auto-merge.
::

::card{title="Налагодження та локальний запуск" to="/tools/git/github-actions/debug-and-local" icon="i-lucide-bug"}
Журнали й анотації, debug logging, `actionlint` із shellcheck, локальний запуск через `act`.
::

::card{title="Reusable workflows і публікація на GitHub Pages" to="/tools/git/github-actions/reusable-and-deploy" icon="i-lucide-rocket"}
Reusable workflows з inputs і secrets, публікація на GitHub Pages, environments.
::

::card{title="Безпека pipeline" to="/tools/git/github-actions/pipeline-security" icon="i-lucide-lock"}
Закріплення actions, script injection, `pull_request_target`, аналіз `zizmor`.
::

::
