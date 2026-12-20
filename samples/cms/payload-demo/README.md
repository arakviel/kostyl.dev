# Демо-стенд Payload CMS 3.97.0 + Next.js 16.5.3 + PostgreSQL 16 («Портал курсів»)

Навчальний проєкт для бонусної теми `15.bonus-payload` курсу «Системи управління контентом» (`kostyl.dev`).

## Що реалізовано

- **Єдиний процес Next.js 16 App Router + Payload 3.97.0:** Route Groups `(frontend)` та `(payload)`.
- **Офіційна українська локалізація адмін-панелі:** `@payloadcms/translations/languages/uk`.
- **Нормалізована схема PostgreSQL 16 через Drizzle ORM:** колекції `Courses`, `Categories`, `Media` (із `sharp`), `Users` і синглтон `SiteSettings`.
- **Lexical із кастомними блоками:** `CalloutBlock`, `CodeSnippetBlock` (`BlocksFeature`) та конструктор секцій `layout` (`CurriculumModulesBlock`, `FaqBlock`).
- **Access Control, Hooks та Versions:** Row-Level SQL-фільтри, Field-Level захист `internalNotes` і `role`, хуки `beforeValidate` (автослаг) та `beforeChange` (сума годин), чернетки, автозбереження (`800ms`) і пословний Diff.
- **Local API, Live Preview, SEO та MCP:** серверний каталог `/`, живий прев’ю `/courses/[slug]` через `useLivePreview`, `@payloadcms/plugin-seo` та `@payloadcms/plugin-mcp` (`/api/mcp`).

## Локальний запуск

```bash
cp .env.example .env
docker compose up -d
pnpm install
set -a && source .env && set +a
pnpm generate:importmap
pnpm generate:types
pnpm seed
pnpm dev
```

- Каталог (Local API): `http://localhost:3015/`
- Українська адмін-панель: `http://localhost:3015/admin`
- Облікові записи (створюються `pnpm seed`):
  - Адміністратор: `admin@college.edu.ua` / `Admin1234!`
  - Викладач: `instructor@college.edu.ua` / `Teach1234!`
