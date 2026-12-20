import { defineMarkdocConfig, component } from '@astrojs/markdoc/config'

export default defineMarkdocConfig({
  tags: {
    Callout: {
      render: component('./src/components/Callout.astro'),
      attributes: {
        tone: { type: String, default: 'info' },
        title: { type: String, required: true },
      },
    },
    CommandBox: {
      render: component('./src/components/CommandBox.astro'),
      selfClosing: true,
      attributes: {
        label: { type: String, required: true },
        command: { type: String, required: true },
        note: { type: String },
      },
    },
  },
})
