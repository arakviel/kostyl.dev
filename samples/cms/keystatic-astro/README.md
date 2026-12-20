# Демо-стенд Keystatic 0.6.10 + Astro 7.5.2 («DevDocs UA»)

Навчальний Git-first проєкт без бази даних для бонусної теми `16.bonus-keystatic-astro` курсу «Системи управління контентом» (`kostyl.dev`).

## Що реалізовано

- **Keystatic 0.6.10 (`keystatic.config.ts`):** колекція Markdoc `guides` із кастомними компонентами `Callout` (`wrapper`) і `CommandBox` (`block`), YAML-колекція `authors` (зв’язок `fields.relationship`) та JSON-синглтон `siteSettings`.
- **Astro 7.5.2 Content Layer API (`src/content.config.ts`):** `glob()`-завантажувачі для `.mdoc` і `.yaml`, валідація frontmatter схемою Zod, фільтрація чернеток (`!data.draft`).
- **Нульовий JS + Islands Architecture:** сторінки статей (`/guides/[id]`) компілюються у чистий HTML із `0` тегів `<script>`, а головна (`/`) гідратує лише інтерактивний React-острівець пошуку (`GuideSearchIsland` через `client:idle`).

## Локальний запуск

```bash
pnpm install
pnpm dev
```

- Локальний портал: `http://localhost:4321/`
- Візуальний редактор Keystatic: `http://localhost:4321/keystatic`
- Чиста статична продакшен-збірка (без `/keystatic`):

```bash
STATIC_BUILD=true pnpm build
STATIC_BUILD=true pnpm preview
```
