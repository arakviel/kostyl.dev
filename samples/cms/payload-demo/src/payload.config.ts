import { buildConfig } from 'payload'
import { postgresAdapter } from '@payloadcms/db-postgres'
import { lexicalEditor } from '@payloadcms/richtext-lexical'
import { seoPlugin } from '@payloadcms/plugin-seo'
import { mcpPlugin } from '@payloadcms/plugin-mcp'
import { uk } from '@payloadcms/translations/languages/uk'
import { en } from '@payloadcms/translations/languages/en'
import path from 'path'
import sharp from 'sharp'
import { fileURLToPath } from 'url'

import { Users } from './collections/Users'
import { Media } from './collections/Media'
import { Categories } from './collections/Categories'
import { Courses } from './collections/Courses'
import { SiteSettings } from './globals/SiteSettings'

const filename = fileURLToPath(import.meta.url)
const dirname = path.dirname(filename)

export default buildConfig({
  admin: {
    user: Users.slug,
    importMap: {
      baseDir: path.resolve(dirname),
    },
    meta: {
      titleSuffix: ' — Портал курсів (Payload 3)',
    },
    livePreview: {
      breakpoints: [
        { label: 'Мобільний', name: 'mobile', width: 390, height: 844 },
        { label: 'Планшет', name: 'tablet', width: 768, height: 1024 },
        { label: 'Десктоп', name: 'desktop', width: 1280, height: 900 },
      ],
    },
  },
  i18n: {
    supportedLanguages: { uk, en },
    fallbackLanguage: 'uk',
  },
  collections: [Courses, Categories, Media, Users],
  globals: [SiteSettings],
  editor: lexicalEditor(),
  secret: process.env.PAYLOAD_SECRET || 'dev-payload-courses-portal-secret-key-2026',
  typescript: {
    outputFile: path.resolve(dirname, 'payload-types.ts'),
  },
  db: postgresAdapter({
    pool: {
      connectionString:
        process.env.DATABASE_URI ||
        'postgresql://payload:payload_dev_pass@127.0.0.1:5439/payload_courses',
    },
    push: true,
  }),
  sharp,
  plugins: [
    seoPlugin({
      collections: ['courses'],
      uploadsCollection: 'media',
      generateTitle: ({ doc }) =>
        `${(doc as { title?: string })?.title || 'Курс'} — Портал курсів ІТ-коледжу`,
      generateDescription: ({ doc }) =>
        (doc as { summary?: string })?.summary || '',
    }),
    mcpPlugin({
      collections: {
        courses: {
          enabled: true,
          description: 'Каталог навчальних курсів ІТ-коледжу (програми, кредити, модулі).',
        },
        categories: {
          enabled: { find: true },
          description: 'Напрями та категорії дисциплін.',
        },
      },
      globals: {
        'site-settings': {
          enabled: { find: true },
          description: 'Глобальні налаштування порталу курсів.',
        },
      },
    }),
  ],
})
