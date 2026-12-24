# Стан проєкту після лекції «Git hooks»

Лекція: https://kostyl.dev/csharp/aspnet/quality/git-hooks

Нове порівняно зі станом після лекції 11:

- `lefthook.yml` — перевірки перед комітом, для повідомлення коміту та перед push;
- `commitlint.config.mjs` — правила Conventional Commits;
- `package.json` у корені — Lefthook і commitlint, `prepare` встановлює hooks.

Потрібні Node.js 24 або новіший, .NET SDK 10 і [gitleaks](https://github.com/gitleaks/gitleaks) 8.30.1 у `PATH`.

```bash
./apply.sh ~/tm-hooks
cd ~/tm-hooks && git init
npm install                 # встановлює hooks
npm --prefix web ci
dotnet tool restore
git add -A && git commit -m "chore: project with git hooks"
```
