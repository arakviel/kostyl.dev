import type { Block } from 'payload'

export const CalloutBlock: Block = {
  slug: 'callout',
  interfaceName: 'CalloutBlockData',
  labels: {
    singular: 'Примітка (Callout)',
    plural: 'Примітки (Callout)',
  },
  fields: [
    {
      name: 'tone',
      label: 'Тип повідомлення',
      type: 'select',
      required: true,
      defaultValue: 'info',
      options: [
        { label: 'Інформація', value: 'info' },
        { label: 'Порада', value: 'tip' },
        { label: 'Увага', value: 'warning' },
      ],
    },
    {
      name: 'heading',
      label: 'Заголовок примітки',
      type: 'text',
      required: true,
    },
    {
      name: 'body',
      label: 'Текст примітки',
      type: 'textarea',
      required: true,
    },
  ],
}
