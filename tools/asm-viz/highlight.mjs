// Фарбує асемблерний код тією самою граматикою й темами, що й блоки коду на сайті.
// stdin: ["код", ...]  stdout: [[рядки з [{c: текст, l: колір світлої теми, d: колір темної}]], ...]
import { readFileSync } from 'node:fs'

const root = new URL('../../', import.meta.url)
const { createHighlighter } = await import(new URL('node_modules/.pnpm/node_modules/shiki/dist/index.mjs', root))
const grammar = JSON.parse(readFileSync(new URL('assets/grammars/asm-x86.tmLanguage.json', root), 'utf-8'))
const highlighter = await createHighlighter({ themes: ['light-plus', 'dark-plus'], langs: [grammar] })

const result = JSON.parse(readFileSync(0, 'utf-8')).map(code =>
  highlighter.codeToTokensWithThemes(code, { lang: 'nasm', themes: { light: 'light-plus', dark: 'dark-plus' } })
    .map(line => line.map(t => ({ c: t.content, l: t.variants.light.color, d: t.variants.dark.color }))))
process.stdout.write(JSON.stringify(result))
