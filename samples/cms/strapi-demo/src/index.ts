import { defineApp } from '@strapi/strapi';

function extractWordsFromBlocks(blocks: unknown): number {
  if (!Array.isArray(blocks)) return 0;
  let words = 0;
  const walk = (node: any) => {
    if (!node || typeof node !== 'object') return;
    if (typeof node.text === 'string') {
      const count = node.text.trim().split(/\s+/).filter(Boolean).length;
      words += count;
    }
    if (Array.isArray(node.children)) {
      for (const child of node.children) walk(child);
    }
  };
  for (const b of blocks) walk(b);
  return words;
}

export default defineApp({
  register({ strapi }) {
    // Strapi 5 Document Service Middleware: авторозрахунок часу читання з Blocks AST
    strapi.documents.use(async (context, next) => {
      if (
        context.uid === 'api::article.article' &&
        (context.action === 'create' || context.action === 'update')
      ) {
        const data = context.params?.data as Record<string, any> | undefined;
        if (data && Array.isArray(data.content)) {
          const words = extractWordsFromBlocks(data.content);
          data.readingTimeMinutes = Math.max(1, Math.ceil(words / 180));
        }
      }
      return next();
    });
  },

  async bootstrap({ strapi }) {
    // 1. Забезпечити локалі i18n: uk та en
    const localeService = strapi.plugin('i18n')?.service('locales');
    if (localeService) {
      const existingLocales = await localeService.find();
      const codes = existingLocales.map((l: any) => l.code);
      if (!codes.includes('uk')) {
        await localeService.create({ code: 'uk', name: 'Ukrainian (uk)' });
      }
      if (!codes.includes('en')) {
        await localeService.create({ code: 'en', name: 'English (en)' });
      }
    }

    // 2. Перевірити чи вже засіяні категорії
    const existingCats = await strapi.documents('api::category.category').findMany();
    if (existingCats.length === 0) {
      const catCms = await strapi.documents('api::category.category').create({
        data: {
          name: 'Архітектура CMS',
          slug: 'cms-architecture',
          description: 'Headless, Composable, Document Service API та сучасні підходи до керування контентом.',
        },
      });
      const catApi = await strapi.documents('api::category.category').create({
        data: {
          name: 'Backend & API',
          slug: 'backend-api',
          description: 'Node.js, TypeScript, REST, GraphQL, безпека токенів та оптимізація баз даних.',
        },
      });
      const catProd = await strapi.documents('api::category.category').create({
        data: {
          name: 'Освітні продукти',
          slug: 'edu-products',
          description: 'Навчальні гайди, стартові шаблони та практичні інтенсиви для розробників.',
        },
      });

      // 3. Статті (2 published + 1 draft + EN переклад для першої статті з тим самим documentId!)
      const leadArticle = await strapi.documents('api::article.article').create({
        locale: 'uk',
        status: 'published',
        data: {
          title: 'Strapi 5 Document Service API: перехід від Entity Service до єдиного documentId',
          slug: 'strapi-5-document-service-api',
          excerpt:
            'Розбираємо головну архітектурну зміну Strapi 5: як один documentId об’єднує чернетку, опубліковану версію та локалізації i18n без дублювання зв’язків.',
          category: catCms.documentId,
          content: [
            {
              type: 'heading',
              level: 2,
              children: [{ type: 'text', text: 'Чому Strapi 5 відмовився від числових ID у публічному API' }],
            },
            {
              type: 'paragraph',
              children: [
                {
                  type: 'text',
                  text: 'У Strapi 4 кожна локаль та кожна версія запису мали власний автоінкрементний id, через що зв’язки між колекціями часто ламалися під час публікації. У Strapi 5 запроваджено стабільний рядок ',
                },
                { type: 'text', text: 'documentId', code: true },
                {
                  type: 'text',
                  text: ', який залишається незмінним для чернетки, опублікованої копії та всіх мовних версій документа.',
                },
              ],
            },
            {
              type: 'paragraph',
              children: [
                {
                  type: 'text',
                  text: 'Новий Document Service API також замінив застарілі життєві хуки бази даних прозорими Document Service Middlewares, які працюють однаково для REST, GraphQL і програмного коду.',
                },
              ],
            },
          ],
          pageBlocks: [
            {
              __component: 'sections.hero-banner',
              eyebrow: 'Архітектурний розбір Strapi 5.67',
              heading: 'Єдиний documentId для чернеток, публікацій і перекладів',
              subheading:
                'Пласка структура JSON без обгортки data.attributes та повна сумісність із TypeScript 5.',
              ctaLabel: 'Відкрити REST API',
              ctaUrl: '/api/articles?populate=*',
            },
            {
              __component: 'sections.code-callout',
              tone: 'tip',
              title: 'Вибірка опублікованого документа через Document Service API',
              language: 'ts',
              snippet:
                "const article = await strapi.documents('api::article.article').findOne({\n  documentId: 'abc123',\n  locale: 'uk',\n  status: 'published',\n});",
            },
            {
              __component: 'sections.feature-grid',
              sectionTitle: 'Ключові покращення Strapi 5',
              items: [
                {
                  title: 'Плаский JSON-відгук',
                  description: 'Поля повертаються напряму в об’єкті без вкладеного attributes.',
                  badge: 'REST v5',
                },
                {
                  title: 'Blocks Editor',
                  description: 'Структурований JSON-AST замість сирого HTML для безпечного рендерингу.',
                  badge: 'Rich Text',
                },
                {
                  title: 'Content Releases',
                  description: 'Групування десятків змін у єдиний атомарний реліз за розкладом.',
                  badge: 'Workflow',
                },
              ],
            },
          ],
          seo: {
            metaTitle: 'Strapi 5 Document Service API — ТехноБлог UA',
            metaDescription: 'Архітектура documentId, Blocks Editor, Dynamic Zones і міграція на Strapi 5.',
          },
        },
      });

      // Англійська локалізація того самого documentId!
      await strapi.documents('api::article.article').update({
        documentId: leadArticle.documentId,
        locale: 'en',
        status: 'published',
        data: {
          title: 'Strapi 5 Document Service API: Unified documentId Across Drafts and Locales',
          slug: 'strapi-5-document-service-api-en',
          excerpt:
            'Deep dive into Strapi 5 Document Service API, flat REST responses, Blocks Editor, and i18n localization.',
          category: catCms.documentId,
          content: [
            {
              type: 'paragraph',
              children: [
                {
                  type: 'text',
                  text: 'Strapi 5 introduces a unified documentId that connects draft, published, and localized entries cleanly.',
                },
              ],
            },
          ],
          seo: {
            metaTitle: 'Strapi 5 Document Service API — TechBlog UA',
            metaDescription: 'How documentId unifies drafts, published versions, and i18n locales in Strapi 5.',
          },
        },
      });

      await strapi.documents('api::article.article').create({
        locale: 'uk',
        status: 'published',
        data: {
          title: 'Глибокий populate у Strapi 5: як уникнути зайвих запитів у Dynamic Zones',
          slug: 'strapi-5-deep-populate-guide',
          excerpt:
            'Чому populate=* розкриває лише перший рівень зв’язків і як писати точні запити з бібліотекою qs для вкладених компонентів.',
          category: catApi.documentId,
          content: [
            {
              type: 'paragraph',
              children: [
                {
                  type: 'text',
                  text: 'У Strapi 5 параметр populate=* навмисно обмежено першим рівнем вкладеності, щоб захистити API від неконтрольованого перевантаження бази даних та циклічних посилань.',
                },
              ],
            },
          ],
          pageBlocks: [
            {
              __component: 'sections.code-callout',
              tone: 'warning',
              title: 'Правило продакшену для Dynamic Zones',
              language: 'ts',
              snippet:
                "qs.stringify({ populate: { pageBlocks: { on: { 'sections.feature-grid': { populate: ['items'] } } } } })",
            },
          ],
          seo: {
            metaTitle: 'Глибокий populate у Strapi 5',
            metaDescription: 'Оптимізація REST-запитів, qs і фрагментний populate для Dynamic Zones.',
          },
        },
      });

      // Чернетка (draft) — для демонстрації Draft & Publish у Content Manager!
      await strapi.documents('api::article.article').create({
        locale: 'uk',
        status: 'draft',
        data: {
          title: 'Плагіни Strapi Marketplace та безпека API-токенів у продакшені',
          slug: 'strapi-5-plugins-and-api-tokens-draft',
          excerpt:
            'Чернетка огляду офіційних плагінів Strapi 5 (GraphQL, SEO, Documentation, S3 Upload) і ротації Read-Only токенів.',
          category: catApi.documentId,
          content: [
            {
              type: 'paragraph',
              children: [
                {
                  type: 'text',
                  text: 'Ця стаття перебуває в статусі чернетки (Draft) і не потрапляє до публічного REST API, доки редактор не натисне «Опублікувати».',
                },
              ],
            },
          ],
        },
      });

      // 4. Продукти каталогу
      await strapi.documents('api::product.product').create({
        status: 'published',
        data: {
          name: 'Стартер-кіт Strapi 5 + Nuxt 4 (TypeScript)',
          slug: 'starter-strapi5-nuxt4',
          sku: 'TB-KIT-001',
          priceUah: 890,
          inStock: true,
          summary: 'Готовий монорепозиторій із типізованим REST-клієнтом, Docker Compose та CI/CD.',
          specs: { node: '22–26', database: 'PostgreSQL 16', auth: 'Read-Only API Token' },
          category: catProd.documentId,
        },
      });

      await strapi.documents('api::product.product').create({
        status: 'published',
        data: {
          name: 'Практикум із моделювання Dynamic Zones та i18n',
          slug: 'workshop-dynamic-zones-i18n',
          sku: 'TB-WS-002',
          priceUah: 650,
          inStock: true,
          summary: 'Покрокова методика побудови багатомовних лендінгів із повторно використовуваними компонентами.',
          specs: { modules: 6, locales: ['uk', 'en'], format: 'PDF + Git Repo' },
          category: catProd.documentId,
        },
      });

      await strapi.documents('api::product.product').create({
        status: 'draft',
        data: {
          name: 'Міграція з WordPress на Headless Strapi 5 (Чеклист)',
          slug: 'migration-wp-to-strapi5',
          sku: 'TB-MIG-003',
          priceUah: 0,
          inStock: false,
          summary: 'Безкоштовний чеклист перенесення контенту, 301-редиректів і медіафайлів.',
          specs: { status: 'In editorial review' },
          category: catCms.documentId,
        },
      });

      // 5. Головна сторінка (Single Type)
      await strapi.documents('api::homepage.homepage').create({
        locale: 'uk',
        status: 'published',
        data: {
          siteName: 'ТехноБлог UA',
          tagline: 'Сучасні Headless CMS, TypeScript та інженерна архітектура',
          featuredSections: [
            {
              __component: 'sections.hero-banner',
              eyebrow: 'Strapi 5.67 + TypeScript',
              heading: 'Керуйте контентом і продуктами через єдиний API',
              subheading: 'Collection Types, Single Types, Dynamic Zones та вбудована локалізація i18n.',
              ctaLabel: 'Переглянути статті',
              ctaUrl: '/articles',
            },
          ],
          seo: {
            metaTitle: 'ТехноБлог UA — Портал про Headless CMS',
            metaDescription: 'Статті, гайди та освітні продукти на базі Strapi 5.',
          },
        },
      });
    }

    // 6. Налаштувати публічні права (Users & Permissions -> Public role)
    const publicRole = await strapi
      .query('plugin::users-permissions.role')
      .findOne({ where: { type: 'public' } });
    if (publicRole) {
      const actions = [
        'api::article.article.find',
        'api::article.article.findOne',
        'api::product.product.find',
        'api::product.product.findOne',
        'api::category.category.find',
        'api::category.category.findOne',
        'api::homepage.homepage.find',
      ];
      for (const action of actions) {
        const exists = await strapi.query('plugin::users-permissions.permission').findOne({
          where: { role: publicRole.id, action },
        });
        if (!exists) {
          await strapi.query('plugin::users-permissions.permission').create({
            data: { role: publicRole.id, action },
          });
        }
      }
    }

    // 7. Створити 2 демонстраційні API-токени для скріншоту Settings -> API Tokens
    const tokenService = strapi.service('admin::api-token');
    if (tokenService) {
      const tokenCount = await strapi.query('admin::api-token').count();
      if (tokenCount === 0) {
        await tokenService.create({
          name: 'Frontend Read-Only (Nuxt / Next.js)',
          description: 'Лише читання (find / findOne) для серверного рендерингу публічного сайту.',
          type: 'read-only',
          lifespan: 7776000000, // 90 days
        });
        await tokenService.create({
          name: 'CI/CD Content Sync (Custom)',
          description: 'Обмежений токен для читання статей і перевірки чернеток у Preview-середовищі.',
          type: 'custom',
          lifespan: 2592000000, // 30 days
          permissions: ['api::article.article.find', 'api::article.article.findOne'],
        });
      }
    }
  },
});
