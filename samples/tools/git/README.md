# Приклади курсу «Командний рядок і контроль версій: Git та хостинг репозиторіїв GitHub»

- `dev-notes/` — стартовий статичний сайт журналу «Нотатки розробника» (HTML, CSS, JS, SVG, `.env.example`).
- `scenarios/` — детерміновані bash-скрипти, що відтворюють сценарії модулів 1–5 в ізольованій тимчасовій папці (із фіксованими датами комітів і локальним bare `origin`).
- `outputs/` — реальні текстові виводи команд, зняті з останнього запуску скриптів і використані в `::terminal-preview` лекцій.

## Повторний запуск

```bash
bash samples/tools/git/scenarios/generate_m1_m2.sh
bash samples/tools/git/scenarios/generate_m3_m5.sh
```

Скрипти не змінюють ваш глобальний `~/.gitconfig` і не торкаються поточного репозиторію `kostyl.dev`: усі Git-операції виконуються у тимчасовому каталозі з власними `HOME`, `GIT_CONFIG_NOSYSTEM=1` та фіксованими датами `GIT_AUTHOR_DATE` / `GIT_COMMITTER_DATE`.
