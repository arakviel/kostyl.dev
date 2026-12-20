import type { Block } from 'payload'

export const CurriculumModulesBlock: Block = {
  slug: 'curriculumModules',
  interfaceName: 'CurriculumModulesBlockData',
  labels: {
    singular: 'Модулі програми',
    plural: 'Модулі програми',
  },
  fields: [
    {
      name: 'sectionTitle',
      label: 'Заголовок секції',
      type: 'text',
      required: true,
      defaultValue: 'Програма курсу',
    },
    {
      name: 'modules',
      label: 'Навчальні модулі',
      type: 'array',
      minRows: 1,
      fields: [
        {
          name: 'title',
          label: 'Назва модуля',
          type: 'text',
          required: true,
        },
        {
          name: 'hours',
          label: 'Кількість годин',
          type: 'number',
          required: true,
          min: 1,
          max: 60,
        },
        {
          name: 'outcome',
          label: 'Результат навчання',
          type: 'textarea',
        },
      ],
    },
  ],
}
