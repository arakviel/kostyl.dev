# Стан проєкту після лекції «CI: quality gate на сервері»

Лекція: https://kostyl.dev/csharp/aspnet/quality/ci-gate

Нове порівняно зі станом після лекції 13:

- `.github/workflows/quality.yml` — усі перевірки модуля та job `Quality gate`;
- `.github/workflows/codeql.yml` — пошук вразливостей у C#, TypeScript і workflow;
- `.github/dependabot.yml` — оновлення NuGet, npm, Docker та actions;
- `ruleset.json` — правила гілки `main` з обов'язковою перевіркою;
- `draft/renovate.json` — те саме оновлення залежностей через Renovate.

```bash
./apply.sh ~/tm-ci
cd ~/tm-ci
git init -b main && git add -A && git commit -m "ci: add quality gate"
```

Workflow запускається після push у репозиторій на GitHub. Окремий job локально можна
запустити з [act](https://github.com/nektos/act) і Docker.
