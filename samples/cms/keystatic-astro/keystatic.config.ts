import { config, fields, collection, singleton } from '@keystatic/core'
import { wrapper, block } from '@keystatic/core/content-components'

export default config({
  storage: {
    kind: 'local',
  },
  ui: {
    brand: {
      name: 'DevDocs UA — Keystatic',
    },
    navigation: {
      'Контент порталу': ['guides', 'authors'],
      'Конфігурація': ['siteSettings'],
    },
  },
  collections: {
    guides: collection({
      label: 'Технічні гайди',
      slugField: 'title',
      path: 'src/content/guides/*/',
      format: { contentField: 'content' },
      columns: ['title', 'category', 'level', 'publishedAt'],
      schema: {
        title: fields.slug({
          name: {
            label: 'Назва гайду',
            validation: { isRequired: true },
          },
          slug: {
            label: 'URL-слаг (латиницею)',
            description: 'Формує назву папки у src/content/guides/<slug>/index.mdoc',
          },
        }),
        summary: fields.text({
          label: 'Короткий опис (анотація)',
          multiline: true,
          validation: { isRequired: true, length: { min: 20 } },
        }),
        category: fields.select({
          label: 'Категорія',
          defaultValue: 'architecture',
          options: [
            { label: 'Архітектура Git-first', value: 'architecture' },
            { label: 'Astro та продуктивність', value: 'performance' },
            { label: 'Деплой і CI/CD', value: 'deployment' },
            { label: 'Редакційний Git-workflow', value: 'git-workflow' },
          ],
        }),
        level: fields.select({
          label: 'Рівень складності',
          defaultValue: 'intermediate',
          options: [
            { label: 'Початковий', value: 'beginner' },
            { label: 'Базовий інженерний', value: 'intermediate' },
            { label: 'Поглиблений', value: 'advanced' },
          ],
        }),
        author: fields.relationship({
          label: 'Автор',
          collection: 'authors',
          validation: { isRequired: true },
        }),
        publishedAt: fields.date({
          label: 'Дата публікації',
          defaultValue: { kind: 'today' },
        }),
        readingMinutes: fields.integer({
          label: 'Час читання (хв)',
          defaultValue: 7,
          validation: { min: 1, max: 60 },
        }),
        draft: fields.checkbox({
          label: 'Чернетка (приховати у продакшен-збірці)',
          defaultValue: false,
        }),
        tags: fields.array(fields.text({ label: 'Тег' }), {
          label: 'Теги',
          itemLabel: (props) => props.value || 'Новий тег',
        }),
        content: fields.markdoc({
          label: 'Зміст гайду (Markdoc)',
          components: {
            Callout: wrapper({
              label: 'Примітка (Callout)',
              description: 'Виділений інженерний блок із порадою або попередженням',
              schema: {
                tone: fields.select({
                  label: 'Тип',
                  defaultValue: 'info',
                  options: [
                    { label: 'Інформація', value: 'info' },
                    { label: 'Порада', value: 'tip' },
                    { label: 'Застереження', value: 'warning' },
                  ],
                }),
                title: fields.text({
                  label: 'Заголовок блоку',
                  validation: { isRequired: true },
                }),
              },
            }),
            CommandBox: block({
              label: 'Команда терміналу (CommandBox)',
              description: 'Структурований блок CLI-команди з підписом',
              schema: {
                label: fields.text({
                  label: 'Опис команди',
                  validation: { isRequired: true },
                }),
                command: fields.text({
                  label: 'Команда',
                  validation: { isRequired: true },
                }),
                note: fields.text({
                  label: 'Пояснення результату',
                }),
              },
            }),
          },
        }),
      },
    }),

    authors: collection({
      label: 'Автори',
      slugField: 'name',
      path: 'src/content/authors/*',
      format: { data: 'yaml' },
      schema: {
        name: fields.slug({
          name: { label: 'Ім’я автора', validation: { isRequired: true } },
        }),
        role: fields.text({ label: 'Посада / роль', validation: { isRequired: true } }),
        github: fields.text({ label: 'GitHub handle' }),
        bio: fields.text({ label: 'Коротке біо', multiline: true }),
      },
    }),
  },

  singletons: {
    siteSettings: singleton({
      label: 'Налаштування сайту',
      path: 'src/content/settings/site',
      format: { data: 'json' },
      schema: {
        siteName: fields.text({
          label: 'Назва порталу',
          defaultValue: 'DevDocs UA — Інженерна документація',
        }),
        tagline: fields.text({
          label: 'Підзаголовок',
          defaultValue: 'Git-first портал технічних гайдів на Keystatic 0.6 та Astro 7.5',
        }),
        announcement: fields.text({
          label: 'Інформаційний банер',
          multiline: true,
        }),
        repoUrl: fields.url({
          label: 'Посилання на Git-репозиторій',
        }),
        footerNote: fields.text({
          label: 'Текст футера',
        }),
      },
    }),
  },
})
