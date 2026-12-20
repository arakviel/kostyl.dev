import type { Block } from 'payload'

export const FaqBlock: Block = {
  slug: 'faqSection',
  interfaceName: 'FaqBlockData',
  labels: {
    singular: 'Часті запитання (FAQ)',
    plural: 'Секції FAQ',
  },
  fields: [
    {
      name: 'heading',
      label: 'Заголовок секції',
      type: 'text',
      required: true,
      defaultValue: 'Часті запитання',
    },
    {
      name: 'items',
      label: 'Запитання та відповіді',
      type: 'array',
      minRows: 1,
      fields: [
        {
          name: 'question',
          label: 'Запитання',
          type: 'text',
          required: true,
        },
        {
          name: 'answer',
          label: 'Відповідь',
          type: 'textarea',
          required: true,
        },
      ],
    },
  ],
}
