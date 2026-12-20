import type { Block } from 'payload'

export const CodeSnippetBlock: Block = {
  slug: 'codeSnippet',
  interfaceName: 'CodeSnippetBlockData',
  labels: {
    singular: 'Фрагмент коду',
    plural: 'Фрагменти коду',
  },
  fields: [
    {
      name: 'filename',
      label: 'Назва файлу',
      type: 'text',
      admin: {
        placeholder: 'src/collections/Courses.ts',
      },
    },
    {
      name: 'language',
      label: 'Мова програмування',
      type: 'select',
      defaultValue: 'typescript',
      options: [
        { label: 'TypeScript', value: 'typescript' },
        { label: 'SQL', value: 'sql' },
        { label: 'Bash', value: 'bash' },
        { label: 'JSON', value: 'json' },
      ],
    },
    {
      name: 'code',
      label: 'Код',
      type: 'code',
      required: true,
    },
  ],
}
