import { defineConfig } from 'astro/config'
import react from '@astrojs/react'
import markdoc from '@astrojs/markdoc'
import keystatic from '@keystatic/astro'

const isStaticBuild = process.env.STATIC_BUILD === 'true'

export default defineConfig({
  site: 'https://devdocs-ua.example.com',
  integrations: [
    react(),
    markdoc(),
    ...(isStaticBuild ? [] : [keystatic()]),
  ],
})
