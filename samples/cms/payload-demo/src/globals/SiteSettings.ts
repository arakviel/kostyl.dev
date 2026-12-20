import type { GlobalConfig } from 'payload'

export const SiteSettings: GlobalConfig = {
  slug: 'site-settings',
  label: 'Налаштування порталу',
  admin: {
    group: 'Адміністрування',
  },
  access: {
    read: () => true,
    update: ({ req: { user } }) => user?.role === 'admin' || user?.role === 'editor',
  },
  fields: [
    {
      name: 'siteName',
      label: 'Назва порталу',
      type: 'text',
      required: true,
      defaultValue: 'Портал курсів ІТ-коледжу',
    },
    {
      name: 'tagline',
      label: 'Підзаголовок порталу',
      type: 'text',
      defaultValue: 'Актуальні навчальні дисципліни спеціальностей 121 та F2',
    },
    {
      name: 'academicYear',
      label: 'Навчальний рік',
      type: 'text',
      defaultValue: '2026/2027',
    },
    {
      name: 'contactEmail',
      label: 'Електронна пошта циклової комісії',
      type: 'email',
      defaultValue: 'courses@college.edu.ua',
    },
    {
      name: 'announcementBanner',
      label: 'Банер оголошення на головній',
      type: 'text',
      defaultValue: 'Відкрито вибір дисциплін на весняний семестр 2026/2027 навчального року.',
    },
  ],
}
