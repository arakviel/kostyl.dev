// Виконується після `nuxt generate`.
// GitHub Pages віддає `/x` із файлу `x.html`, а на `/x/` відповідає 404: тоді застосунок
// рендериться з запасної сторінки й тягне всю базу статей. Тому поруч із кожною готовою
// сторінкою кладемо `x/index.html`, який одразу перенаправляє на адресу без слеша.
import { existsSync, readdirSync, writeFileSync } from 'node:fs'
import { join, relative, sep } from 'node:path'

const root = join(import.meta.dirname, '..', '.output', 'public')
const siteUrl = 'https://kostyl.dev'

const stub = (url) => `<!DOCTYPE html>
<html lang="uk">
<head>
<meta charset="utf-8">
<title>kostyl.dev</title>
<link rel="canonical" href="${siteUrl}${url}">
<script>if (location.pathname.endsWith('/')) location.replace(location.pathname.replace(/\\/+$/, '') + location.search + location.hash)</script>
<noscript><meta http-equiv="refresh" content="0; url=${url}"></noscript>
</head>
<body><a href="${url}">Перейти на сторінку</a></body>
</html>
`

let written = 0
for (const file of readdirSync(root, { recursive: true })) {
  if (!file.endsWith('.html')) continue
  const page = file.slice(0, -'.html'.length)
  const folder = join(root, page)
  // Лише сторінки Nuxt (у них поруч лежить payload), а не статичні демо з public/
  if (!existsSync(join(folder, '_payload.json')) || existsSync(join(folder, 'index.html'))) continue
  const url = encodeURI('/' + relative(root, folder).split(sep).join('/'))
  writeFileSync(join(folder, 'index.html'), stub(url))
  written++
}

if (!written) throw new Error(`postgenerate: у ${root} не знайдено жодної сторінки`)
console.log(`postgenerate: перенаправлень для адрес зі слешем: ${written}`)
