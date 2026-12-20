import type { CollectionConfig } from 'payload'

export const Categories: CollectionConfig = {
  slug: 'categories',
  labels: {
    singular: 'Категорія',
    plural: 'Категорії',
  },
  admin: {
    useAsTitle: 'title',
    defaultColumns: ['title', 'slug', 'accentColor'],
    group: 'Контент',
  },
  access: {
    read: () => true,
    create: ({ req: { user } }) => user?.role === 'admin' || user?.role === 'editor',
    update: ({ req: { user } }) => user?.role === 'admin' || user?.role === 'editor',
    delete: ({ req: { user } }) => user?.role === 'admin',
  },
  fields: [
    {
      name: 'title',
      label: 'Назва категорії',
      type: 'text',
      required: true,
    },
    {
      name: 'slug',
      label: 'URL-слаг',
      type: 'text',
      required: true,
      unique: true,
      index: true,
    },
    {
      name: 'description',
      label: 'Опис напряму',
      type: 'textarea',
    },
    {
      name: 'accentColor',
      label: 'Акцентний колір',
      type: 'select',
      defaultValue: 'blue',
      options: [
        { label: 'Синій (#2563EB)', value: 'blue' },
        { label: 'Зелений (#16A34A)', value: 'green' },
        { label: 'Фіолетовий (#7C3AED)', value: 'violet' },
        { label: 'Бурштиновий (#D97706)', value: 'amber' },
      ],
    },
  ],
}
