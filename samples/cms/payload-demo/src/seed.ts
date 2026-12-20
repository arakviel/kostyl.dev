import path from 'path'
import { fileURLToPath } from 'url'
import { getPayload } from 'payload'
import config from './payload.config'

const filename = fileURLToPath(import.meta.url)
const dirname = path.dirname(filename)
const assetsDir = path.resolve(dirname, '../seed-assets')

function p(text: string) {
  return {
    type: 'paragraph',
    version: 1,
    direction: 'ltr' as const,
    format: '' as const,
    indent: 0,
    textFormat: 0,
    textStyle: '',
    children: [
      {
        type: 'text',
        version: 1,
        detail: 0,
        format: 0,
        mode: 'normal',
        style: '',
        text,
      },
    ],
  }
}

function h2(text: string) {
  return {
    type: 'heading',
    version: 1,
    tag: 'h2' as const,
    direction: 'ltr' as const,
    format: '' as const,
    indent: 0,
    children: [
      {
        type: 'text',
        version: 1,
        detail: 0,
        format: 0,
        mode: 'normal',
        style: '',
        text,
      },
    ],
  }
}

function inlineBlock(fields: Record<string, unknown>) {
  return {
    type: 'block',
    version: 2,
    format: '' as const,
    fields,
  }
}

function lexicalRoot(children: unknown[]) {
  return {
    root: {
      type: 'root',
      version: 1,
      direction: 'ltr' as const,
      format: '' as const,
      indent: 0,
      children,
    },
  }
}

async function seed() {
  const payload = await getPayload({ config })

  // 1. Users
  const existingAdmin = await payload.find({
    collection: 'users',
    where: { email: { equals: 'admin@college.edu.ua' } },
    limit: 1,
  })

  const adminUser =
    existingAdmin.docs[0] ??
    (await payload.create({
      collection: 'users',
      data: {
        email: 'admin@college.edu.ua',
        password: 'Admin1234!',
        fullName: 'Олександр Коваль',
        role: 'admin',
        department: 'Програмування та інформаційні технології',
      },
    }))

  const existingInstructor = await payload.find({
    collection: 'users',
    where: { email: { equals: 'instructor@college.edu.ua' } },
    limit: 1,
  })

  const instructorUser =
    existingInstructor.docs[0] ??
    (await payload.create({
      collection: 'users',
      data: {
        email: 'instructor@college.edu.ua',
        password: 'Teach1234!',
        fullName: 'Ірина Мельник',
        role: 'instructor',
        department: 'Програмування та інформаційні технології',
      },
    }))

  // 2. Site Settings Global
  await payload.updateGlobal({
    slug: 'site-settings',
    data: {
      siteName: 'Портал курсів ІТ-коледжу',
      tagline: 'Практичні навчальні дисципліни спеціальностей 121 та F2 на сучасному стеку TypeScript і PostgreSQL',
      academicYear: '2026/2027',
      contactEmail: 'courses@college.edu.ua',
      announcementBanner: 'Весняний семестр 2026/2027: відкрито запис на вибіркові дисципліни з Headless CMS та Cloud.',
    },
  })

  // 3. Categories
  const categorySpecs = [
    {
      title: 'Веброзробка та CMS',
      slug: 'web-and-cms',
      description: 'Сучасні Headless CMS, Next.js App Router, рендеринг та дизайн-системи.',
      accentColor: 'blue' as const,
    },
    {
      title: 'Backend та бази даних',
      slug: 'backend-and-databases',
      description: 'PostgreSQL 16, Drizzle ORM, індекси, транзакції та проєктування API.',
      accentColor: 'green' as const,
    },
    {
      title: 'Хмарні технології та DevOps',
      slug: 'cloud-and-devops',
      description: 'Docker Compose, CI/CD, моніторинг та контейнеризація вебзастосунків.',
      accentColor: 'violet' as const,
    },
  ]

  const categories: Record<string, number> = {}
  for (const spec of categorySpecs) {
    const found = await payload.find({
      collection: 'categories',
      where: { slug: { equals: spec.slug } },
      limit: 1,
    })
    const doc =
      found.docs[0] ??
      (await payload.create({
        collection: 'categories',
        data: spec,
      }))
    categories[spec.slug] = doc.id
  }

  // 4. Media uploads
  async function ensureMedia(fileName: string, alt: string, caption: string) {
    const found = await payload.find({
      collection: 'media',
      where: { alt: { equals: alt } },
      limit: 1,
    })
    if (found.docs[0]) return found.docs[0].id
    const created = await payload.create({
      collection: 'media',
      data: { alt, caption },
      filePath: path.join(assetsDir, fileName),
    })
    return created.id
  }

  const coverCms = await ensureMedia(
    'cover-cms.png',
    'Обкладинка курсу Payload CMS 3 та Next.js 16',
    'Code-first CMS усередині Next.js App Router',
  )
  const coverPg = await ensureMedia(
    'cover-postgres.png',
    'Обкладинка курсу PostgreSQL 16 та Drizzle ORM',
    'Нормалізовані таблиці та SQL-міграції',
  )
  const coverApi = await ensureMedia(
    'cover-api.png',
    'Обкладинка курсу TypeScript REST та GraphQL API',
    'Контракти API, типізація та MCP-сервер',
  )

  // 5. Courses (with real version history on Course 1!)
  const existingCmsCourse = await payload.find({
    collection: 'courses',
    where: { slug: { equals: 'systemy-upravlinnia-kontentom-payload3' } },
    limit: 1,
  })

  if (!existingCmsCourse.docs[0]) {
    // Version 1: Initial draft
    const created = await payload.create({
      collection: 'courses',
      draft: true,
      data: {
        title: 'Системи управління контентом на Payload CMS 3',
        slug: 'systemy-upravlinnia-kontentom-payload3',
        summary: 'Базовий курс із побудови code-first CMS усередині Next.js 16 та PostgreSQL 16.',
        category: categories['web-and-cms'],
        instructor: adminUser.id,
        level: 'intermediate',
        credits: 3,
        cover: coverCms,
        internalNotes: 'Чернетка силабусу: перевірити кількість практичних годин перед засіданням ЦК.',
        _status: 'draft',
        content: lexicalRoot([
          h2('Чому Payload 3 працює всередині Next.js'),
          p('Payload CMS 3 вбудовується безпосередньо в папку /app проєкту Next.js, усуваючи окремий бекенд-сервер і HTTP-оверхед між CMS та фронтендом.'),
        ]),
        layout: [
          {
            blockType: 'curriculumModules',
            sectionTitle: 'Навчальні модулі курсу',
            modules: [
              {
                title: 'Архітектура Code-first CMS та PostgreSQL',
                hours: 12,
                outcome: 'Налаштовувати buildConfig, підключати PostgreSQL через Drizzle ORM і генерувати payload-types.ts.',
              },
              {
                title: 'Колекції, Lexical та кастомні блоки',
                hours: 12,
                outcome: 'Описувати типізовані схеми колекцій, вбудовані блоки в Lexical і зв’язки між таблицями.',
              },
            ],
          },
        ],
      },
    })

    // Version 2: Published version with richer content, inline Lexical blocks, and 3rd module
    await payload.update({
      collection: 'courses',
      id: created.id,
      data: {
        title: 'Системи управління контентом: Payload CMS 3 та Next.js 16',
        summary:
          'Практичний інженерний курс із проєктування code-first CMS: колекції в TypeScript, Drizzle ORM + PostgreSQL 16, Lexical Blocks, Access Control, Local API, Live Preview та MCP-сервер.',
        credits: 4,
        internalNotes: 'Затверджено на засіданні ЦК. Додано модуль про Local API, Live Preview та @payloadcms/plugin-mcp.',
        _status: 'published',
        meta: {
          title: 'Системи управління контентом: Payload CMS 3 та Next.js 16 — Портал курсів',
          description:
            'Вивчайте сучасну code-first CMS усередині Next.js 16 App Router із PostgreSQL 16, Lexical та Local API.',
          image: coverCms,
        },
        content: lexicalRoot([
          h2('Архітектура єдиного застосунку'),
          p(
            'На відміну від класичних Headless CMS, які потребують окремого сервера й мережевих запитів REST або GraphQL для кожного рендеру, Payload 3 виконується в тому самому процесі Next.js. React Server Components звертаються до бази даних напряму через Local API.',
          ),
          inlineBlock({
            blockType: 'callout',
            tone: 'tip',
            heading: 'Ключова перевага Local API',
            body: 'Виклик payload.find() всередині Server Component не відкриває HTTP-з’єднання і повертає строго типізований масив Course[] із payload-types.ts.',
          }),
          h2('Мінімальний виклик Local API у Next.js 16'),
          inlineBlock({
            blockType: 'codeSnippet',
            filename: 'src/app/(frontend)/page.tsx',
            language: 'typescript',
            code: `const payload = await getPayload({ config })\nconst { docs } = await payload.find({\n  collection: 'courses',\n  where: { _status: { equals: 'published' } },\n  depth: 2,\n})`,
          }),
        ]),
        layout: [
          {
            blockType: 'curriculumModules',
            sectionTitle: 'Навчальні модулі курсу',
            modules: [
              {
                title: 'Архітектура Code-first CMS та PostgreSQL 16',
                hours: 12,
                outcome: 'Налаштовувати buildConfig, підключати PostgreSQL через Drizzle ORM і генерувати payload-types.ts.',
              },
              {
                title: 'Колекції, Lexical та кастомні блоки',
                hours: 12,
                outcome: 'Описувати типізовані схеми колекцій, вбудовані блоки в Lexical і зв’язки між таблицями.',
              },
              {
                title: 'Access Control, Hooks, Local API та Live Preview',
                hours: 12,
                outcome: 'Писати функції доступу на рівні рядків і полів, автоматизувати обчислення в хуках та підключати Live Preview і MCP.',
              },
            ],
          },
          {
            blockType: 'callout',
            tone: 'info',
            heading: 'Підсумковий контроль',
            body: 'Курс завершується заліком і захистом власного контентного порталу на Payload CMS 3 із нормалізованою схемою PostgreSQL.',
          },
          {
            blockType: 'faqSection',
            heading: 'Часті запитання студентів',
            items: [
              {
                question: 'Чи потрібен окремий сервер для адмін-панелі Payload 3?',
                answer: 'Ні. Адмін-панель монтується як звичайна група маршрутів Next.js App Router у src/app/(payload)/admin.',
              },
              {
                question: 'Як створюються таблиці в PostgreSQL?',
                answer: 'Payload 3 використовує Drizzle ORM: у режимі розробки схема синхронізується через push, а для продакшену генеруються версіоновані SQL-міграції.',
              },
            ],
          },
        ],
      },
    })

    // Version 3: Follow-up edit so Versions history shows 3 distinct revisions
    await payload.update({
      collection: 'courses',
      id: created.id,
      data: {
        summary:
          'Повний інженерний курс із проєктування code-first CMS на Payload 3.97 + Next.js 16.5: схеми в TypeScript, Drizzle ORM + PostgreSQL 16, Lexical Blocks, RBAC-функції, Local API, Live Preview та MCP.',
        _status: 'published',
      },
    })
  }

  // Course 2 (Published)
  const existingPg = await payload.find({
    collection: 'courses',
    where: { slug: { equals: 'proyektuvannia-bd-postgresql-16' } },
    limit: 1,
  })
  if (!existingPg.docs[0]) {
    await payload.create({
      collection: 'courses',
      data: {
        title: 'Проєктування реляційних баз даних у PostgreSQL 16',
        slug: 'proyektuvannia-bd-postgresql-16',
        summary: 'Нормалізація схем, B-Tree та GIN-індекси, транзакції MVCC, SQL-міграції та інтеграція з Drizzle ORM.',
        category: categories['backend-and-databases'],
        instructor: adminUser.id,
        level: 'intermediate',
        credits: 4,
        cover: coverPg,
        internalNotes: 'Синхронізовано з курсом CMS: студенти аналізують реальні таблиці, створені Payload.',
        _status: 'published',
        content: lexicalRoot([
          h2('Реляційна цілісність замість EAV'),
          p('Студенти досліджують відмінність між нормалізованими таблицями Drizzle ORM та антипатерном EAV у застарілих CMS.'),
        ]),
        layout: [
          {
            blockType: 'curriculumModules',
            sectionTitle: 'Модулі курсу PostgreSQL',
            modules: [
              { title: 'Нормальні форми та зовнішні ключі', hours: 14, outcome: 'Проєктувати схеми 3NF без аномалій оновлення.' },
              { title: 'Індекси, EXPLAIN ANALYZE та оптимізація', hours: 16, outcome: 'Усувати Sequential Scan і налаштовувати складені індекси.' },
              { title: 'Міграції та бекапи у продакшені', hours: 12, outcome: 'Автоматизувати pg_dump і версіоновані міграції.' },
            ],
          },
        ],
      },
    })
  }

  // Course 3 (Published)
  const existingApi = await payload.find({
    collection: 'courses',
    where: { slug: { equals: 'arkhitektura-rest-graphql-typescript' } },
    limit: 1,
  })
  if (!existingApi.docs[0]) {
    await payload.create({
      collection: 'courses',
      data: {
        title: 'Архітектура REST, GraphQL та MCP API на TypeScript',
        slug: 'arkhitektura-rest-graphql-typescript',
        summary: 'Проєктування типізованих API-контрактів, авторизація на рівні рядків, вебхуки та інтеграція AI-агентів через Model Context Protocol.',
        category: categories['backend-and-databases'],
        instructor: instructorUser.id,
        level: 'advanced',
        credits: 3,
        cover: coverApi,
        internalNotes: 'Для 4 курсу: порівняння REST, GraphQL і Local API.',
        _status: 'published',
        content: lexicalRoot([
          h2('Три інтерфейси доступу до даних'),
          p('Одна схема даних у TypeScript автоматично генерує REST-ендпоінти, GraphQL-схему та інструменти MCP.'),
        ]),
        layout: [
          {
            blockType: 'curriculumModules',
            sectionTitle: 'Модулі курсу API',
            modules: [
              { title: 'REST-фільтрація, пагінація та вибірка полів', hours: 15, outcome: 'Будувати передбачувані REST-контракти з мінімальним payload.' },
              { title: 'GraphQL і Model Context Protocol (MCP)', hours: 15, outcome: 'Налаштовувати гранулярні API-ключі для зовнішніх клієнтів і LLM-агентів.' },
            ],
          },
        ],
      },
    })
  }

  // Course 4 (Draft — owned by instructor, hidden from public REST API!)
  const existingDraft = await payload.find({
    collection: 'courses',
    where: { slug: { equals: 'konteyneryzatsiia-docker-cicd' } },
    draft: true,
    limit: 1,
  })
  if (!existingDraft.docs[0]) {
    await payload.create({
      collection: 'courses',
      draft: true,
      data: {
        title: 'Контейнеризація та CI/CD у Docker і GitHub Actions',
        slug: 'konteyneryzatsiia-docker-cicd',
        summary: 'Чернетка нового курсу: multi-stage Dockerfile для Next.js + Payload, Docker Compose та автоматичний деплой.',
        category: categories['cloud-and-devops'],
        instructor: instructorUser.id,
        level: 'advanced',
        credits: 3,
        internalNotes: 'Ще не опубліковано — недоступно анонімним користувачам через Access Control.',
        _status: 'draft',
        content: lexicalRoot([
          p('Матеріали модуля перебувають у розробці та збережені як чернетка.'),
        ]),
        layout: [
          {
            blockType: 'curriculumModules',
            sectionTitle: 'Попередній план модулів',
            modules: [
              { title: 'Multi-stage Docker builds для Next.js standalone', hours: 10, outcome: 'Зменшувати розмір образу до < 200 МБ.' },
            ],
          },
        ],
      },
    })
  }

  // 6. MCP API Key (so we can test /api/mcp live!)
  const existingKey = await payload.find({
    collection: 'payload-mcp-api-keys',
    where: { label: { equals: 'AI-асистент редакції (Read + Courses)' } },
    limit: 1,
  })
  let mcpKey = existingKey.docs[0]
  if (!mcpKey) {
    mcpKey = await payload.create({
      collection: 'payload-mcp-api-keys',
      data: {
        user: adminUser.id,
        label: 'AI-асистент редакції (Read + Courses)',
        description: 'Ключ для демонстрації MCP-сервера Payload 3 у лекції 04.',
        courses: { find: true, create: false, update: false, delete: false },
        categories: { find: true },
        siteSettings: { find: true },
      },
    })
  }

  console.log('Seed completed successfully!')
  console.log('Admin:', adminUser.email, 'ID:', adminUser.id)
  console.log('Instructor:', instructorUser.email, 'ID:', instructorUser.id)
  console.log('MCP API Key ID:', mcpKey.id, 'Key:', mcpKey.apiKey ?? '(already created)')
  process.exit(0)
}

seed().catch((err) => {
  console.error(err)
  process.exit(1)
})
