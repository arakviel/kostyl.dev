import { readFileSync } from 'node:fs'
export default defineNuxtConfig({
  extends: ['docus'],

  // Explicit: Docus/OG Image need useSiteConfig(); pnpm may not auto-register transitive module.
  modules: ['nuxt-site-config'],

  devtools: {
    enabled: true,
  },

  // Не сканувати/стежити за референс-додатками та службовими каталогами.
  // Інакше Vite/chokidar відкриває десятки тисяч файлів у projects/**/node_modules
  // і на macOS падає з EMFILE: too many open files, watch.
  // Не додавати сюди загальний '**/node_modules/**' — ламає шари модулів Nuxt.
  ignore: [
    'projects/**',
    'temp/**',
    'tests/**',
    'scripts/**',
    'screenshoter/**',
    'tools/**',
    // host source only; built assets live in public/rn-preview
    'tools/rn-preview/**',
    'answer_images/**',
    '**/.git/**',
  ],

  app: {
    baseURL: '/',
    buildAssetsDir: '/_nuxt/',
    head: {
      link: [{ rel: 'icon', type: 'image/svg+xml', href: '/favicon.svg' }],
    },
  },

  // nuxt-site-config / Docus SEO (useSiteConfig)
  site: {
    name: 'kostyl.dev',
    url: 'https://kostyl.dev',
    description: 'Навчальні матеріали з програмування',
    defaultLocale: 'uk',
  },

  // Не дублювати public/images у _ipx/ (економить ~225 MB у GitHub Pages артефакті)
  image: {
    provider: 'none',
  },

  // Не генерувати PNG OG-картинки для тисяч сторінок (економить ~35 MB і значно прискорює build)
  ogImage: {
    enabled: false,
  },

  nitro: {
    preset: 'github-pages',
    prerender: {
      ignore: [
        /^\/raw(\/|$)/,
        '/llms-full.txt',
      ],
      routes: [
        '/games',
        '/games/html-markup',
        '/games/html-tables',
        '/games/html-forms',
        '/games/html-semantic',
        '/games/html-seo',
        '/games/css-selectors',
        '/games/css-box-model',
        '/games/css-sizing',
        '/games/css-typography',
        '/games/css-colors',
        '/games/css-shadows',
        '/games/css-flexbox',
        '/games/css-grid',
        '/games/css-positioning',
        '/games/css-motion',
        '/games/css-responsive',
        '/games/css-modern',
        '/games/css-forms',
        // Крапка в адресі: обхід посилань вважає це файлом і пропускає сторінку
        '/cpp/27a.ellipsis',
      ],
    },
  },

  css: [
    '~/assets/css/content-images.css',
    '~/assets/css/code-line-numbers.css',
    '~/assets/css/terminal-frame.css',
    '~/assets/css/content-width.css',
    '~/assets/css/zen-mode.css',
  ],

  content: {
    markdown: {
      tags: {
        'code-block': 'CodeBlock',
        callout: 'Callout',
        mermaid: 'Mermaid',
      },
    },
    build: {
      markdown: {
        highlight: {
          theme: {
            default: 'dark-plus',
            dark: 'dark-plus',
            light: 'light-plus',
          },
          langs: [
            // .NET Languages
            'csharp',
            'fsharp',
            'vb',
            // Web Languages
            'typescript',
            'ts',
            'javascript',
            'js',
            'jsx',
            'tsx',
            'html',
            'css',
            'vue',
            'php',
            // Shell/Script Languages
            'bash',
            'shell',
            'powershell',
            'docker',
            'dockerfile',
            // Data/Config Languages
            'json',
            'jsonc',
            'yaml',
            'xml',
            'toml',
            'ini',
            // Other Programming Languages
            'cpp',
            'c',
            'java',
            'python',
            'rust',
            'go',
            'asm',
            // власна граматика MASM/NASM/ARM64: мнемоніки, директиви, регістри (```masm, ```nasm, ```armasm)
            JSON.parse(readFileSync(new URL('./assets/grammars/asm-x86.tmLanguage.json', import.meta.url), 'utf-8')),
            // Markup/Documentation
            'markdown',
            'http',
            // Database
            'sql',
            // Utility
            'diff',
          ],
        },
      },
    },
  },

  compatibilityDate: '2025-01-26',

  icon: {
    serverBundle: 'auto',
    fetchTimeout: 5000,
  },

  vite: {
    server: {
      allowedHosts: ['865fb62d150c.ngrok-free.app'],
      watch: {
        // Подвійний захист: не вішати fs.watch на RN-проєкти та їхні node_modules
        ignored: [
          '**/node_modules/**',
          '**/projects/**',
          '**/temp/**',
          '**/tests/**',
          '**/scripts/**',
          '**/screenshoter/**',
          '**/tools/**',
          '**/.git/**',
          '**/.nuxt/**',
          '**/.output/**',
          '**/dist/**',
        ],
      },
    },
    // manualChunks через rollupOptions ламає CSS chunk refs у Vite 8/Rolldown
    // (entry-styles-1.mjs-!~{...}~.js не резолвиться під час Nitro prerender).
  },
})
