import type { CollectionConfig } from 'payload'
import { BlocksFeature, lexicalEditor } from '@payloadcms/richtext-lexical'
import { CalloutBlock } from '../blocks/CalloutBlock'
import { CodeSnippetBlock } from '../blocks/CodeSnippetBlock'
import { CurriculumModulesBlock } from '../blocks/CurriculumModulesBlock'
import { FaqBlock } from '../blocks/FaqBlock'

const UK_TO_LATIN: Record<string, string> = {
  а: 'a', б: 'b', в: 'v', г: 'h', ґ: 'g', д: 'd', е: 'e', є: 'ye',
  ж: 'zh', з: 'z', и: 'y', і: 'i', ї: 'yi', й: 'y', к: 'k', л: 'l',
  м: 'm', н: 'n', о: 'o', п: 'p', р: 'r', с: 's', т: 't', у: 'u',
  ф: 'f', х: 'kh', ц: 'ts', ч: 'ch', ш: 'sh', щ: 'shch', ь: '',
  ю: 'yu', я: 'ya',
}

function slugifyUk(input: string): string {
  return input
    .toLowerCase()
    .split('')
    .map((ch) => UK_TO_LATIN[ch] ?? ch)
    .join('')
    .replace(/[^a-z0-9]+/g, '-')
    .replace(/^-+|-+$/g, '')
    .slice(0, 80)
}

export const Courses: CollectionConfig = {
  slug: 'courses',
  labels: {
    singular: 'Курс',
    plural: 'Курси',
  },
  admin: {
    useAsTitle: 'title',
    defaultColumns: ['title', 'category', 'level', 'credits', 'estimatedHours', '_status'],
    group: 'Контент',
    livePreview: {
      url: ({ data }) => {
        const base = process.env.NEXT_PUBLIC_SERVER_URL || 'http://localhost:3015'
        const slug = typeof data?.slug === 'string' && data.slug ? data.slug : 'preview'
        return `${base}/courses/${slug}?draft=true`
      },
    },
  },
  access: {
    read: ({ req: { user } }) => {
      if (!user) {
        return { _status: { equals: 'published' } }
      }
      if (user.role === 'admin' || user.role === 'editor') {
        return true
      }
      return {
        or: [
          { _status: { equals: 'published' } },
          { instructor: { equals: user.id } },
        ],
      }
    },
    create: ({ req: { user } }) => Boolean(user),
    update: ({ req: { user } }) => {
      if (!user) return false
      if (user.role === 'admin' || user.role === 'editor') return true
      return { instructor: { equals: user.id } }
    },
    delete: ({ req: { user } }) => user?.role === 'admin',
  },
  versions: {
    drafts: {
      autosave: {
        interval: 800,
      },
      schedulePublish: true,
    },
    maxPerDoc: 20,
  },
  hooks: {
    beforeValidate: [
      ({ data }) => {
        if (data && !data.slug && typeof data.title === 'string' && data.title.trim()) {
          data.slug = slugifyUk(data.title)
        }
        return data
      },
    ],
    beforeChange: [
      ({ data }) => {
        if (!data) return data
        let totalHours = 0
        if (Array.isArray(data.layout)) {
          for (const block of data.layout) {
            if (block?.blockType === 'curriculumModules' && Array.isArray(block.modules)) {
              for (const mod of block.modules) {
                totalHours += Number(mod?.hours || 0)
              }
            }
          }
        }
        data.estimatedHours = totalHours
        return data
      },
    ],
  },
  fields: [
    {
      name: 'title',
      label: 'Назва курсу',
      type: 'text',
      required: true,
    },
    {
      name: 'summary',
      label: 'Короткий опис (анотація)',
      type: 'textarea',
      required: true,
    },
    {
      type: 'tabs',
      tabs: [
        {
          label: 'Опис курсу (Lexical)',
          fields: [
            {
              name: 'cover',
              label: 'Обкладинка курсу',
              type: 'upload',
              relationTo: 'media',
            },
            {
              name: 'content',
              label: 'Основний зміст курсу',
              type: 'richText',
              editor: lexicalEditor({
                features: ({ defaultFeatures }) => [
                  ...defaultFeatures,
                  BlocksFeature({
                    blocks: [CalloutBlock, CodeSnippetBlock],
                  }),
                ],
              }),
            },
          ],
        },
        {
          label: 'Конструктор секцій (Blocks)',
          fields: [
            {
              name: 'layout',
              label: 'Секції сторінки курсу',
              type: 'blocks',
              blocks: [CurriculumModulesBlock, CalloutBlock, FaqBlock],
            },
          ],
        },
      ],
    },
    {
      name: 'slug',
      label: 'URL-слаг',
      type: 'text',
      required: true,
      unique: true,
      index: true,
      admin: {
        position: 'sidebar',
        description: 'Генерується автоматично з назви, якщо залишити порожнім.',
      },
    },
    {
      name: 'category',
      label: 'Категорія',
      type: 'relationship',
      relationTo: 'categories',
      required: true,
      admin: {
        position: 'sidebar',
      },
    },
    {
      name: 'instructor',
      label: 'Викладач',
      type: 'relationship',
      relationTo: 'users',
      admin: {
        position: 'sidebar',
      },
    },
    {
      name: 'level',
      label: 'Рівень підготовки',
      type: 'select',
      required: true,
      defaultValue: 'intermediate',
      options: [
        { label: 'Початковий (1–2 курс)', value: 'beginner' },
        { label: 'Базовий інженерний (3 курс)', value: 'intermediate' },
        { label: 'Поглиблений (4 курс)', value: 'advanced' },
      ],
      admin: {
        position: 'sidebar',
      },
    },
    {
      name: 'credits',
      label: 'Кредити ЄКТС',
      type: 'number',
      required: true,
      defaultValue: 3,
      min: 1,
      max: 12,
      admin: {
        position: 'sidebar',
      },
    },
    {
      name: 'estimatedHours',
      label: 'Сума годин за модулями (авто)',
      type: 'number',
      defaultValue: 0,
      admin: {
        position: 'sidebar',
        readOnly: true,
        description: 'Обчислюється хуком beforeChange із блоку «Модулі програми».',
      },
    },
    {
      name: 'internalNotes',
      label: 'Методичні нотатки (лише редакція)',
      type: 'textarea',
      access: {
        read: ({ req: { user } }) => Boolean(user),
      },
      admin: {
        position: 'sidebar',
      },
    },
  ],
}
