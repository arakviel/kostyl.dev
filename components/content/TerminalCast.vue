<script setup>
// ::terminal-cast{src="/casts/tools/git/…/01-name.cast" title="…"}
// Відтворення справжнього запису терміналу (asciicast v2): текст, а не відео.
// Кожна команда — позначка-розділ: клік перемотує запис, кнопка копіює всі команди.
import { ref, computed, onMounted, onBeforeUnmount } from 'vue'

const props = defineProps({
  src: { type: String, required: true },
  title: { type: String, default: '' },
  speed: { type: Number, default: 1 },
  autoPlay: { type: Boolean, default: false },
  fit: { type: String, default: 'width' },
  // Панель файлів поруч із записом: стан проєкту й статуси Git (NN-name.state.json, директива @panel у сценарії)
  panel: { type: Boolean, default: false },
})

const host = ref(null)
// Масштаб тексту: плеєр підганяє шрифт під ширину (fit: 'width'), тому достатньо розширити його контейнер
const ZOOMS = [1, 1.25, 1.5, 1.75, 2, 2.5]
const zoom = ref(0)
const scrollBox = ref(null)

// Панель керування зсувається разом із прокруткою, щоб лишатися у видимій частині
function onScroll() {
  scrollBox.value.style.setProperty('--tcast-left', `${scrollBox.value.scrollLeft}px`)
}

function setZoom(i) {
  zoom.value = Math.min(ZOOMS.length - 1, Math.max(0, i))
  if (zoom.value === 0 && scrollBox.value) {
    scrollBox.value.scrollLeft = 0
    scrollBox.value.style.setProperty('--tcast-left', '0px')
  }
}
const commands = ref([])
const active = ref(-1)
const copied = ref(false)
const failed = ref(false)
const snaps = ref([])
const snapIdx = ref(0)
const changed = ref(new Set())
let player = null
let timer = null
let copyTimer = null

async function loadCommands() {
  const text = await (await fetch(props.src)).text()
  const lines = text.trim().split('\n').slice(1)
  const out = []
  for (const ln of lines) {
    try {
      const ev = JSON.parse(ln)
      if (ev[1] === 'm') out.push({ time: ev[0], label: ev[2] })
    }
    catch { /* пропускаємо */ }
  }
  commands.value = out
  return out
}

// Плеєр лежить у public/vendor (asciinema-player 3.19.0, Apache-2.0), без npm-залежності.
function loadPlayer() {
  if (window.AsciinemaPlayer) return Promise.resolve(window.AsciinemaPlayer)
  if (!document.querySelector('link[data-asciinema]')) {
    const link = document.createElement('link')
    link.rel = 'stylesheet'
    link.href = '/vendor/asciinema-player/asciinema-player.css'
    link.dataset.asciinema = '1'
    document.head.appendChild(link)
  }
  return new Promise((resolve, reject) => {
    const el = document.querySelector('script[data-asciinema]') || document.createElement('script')
    const done = () => (window.AsciinemaPlayer ? resolve(window.AsciinemaPlayer) : reject(new Error('player missing')))
    el.addEventListener('load', done, { once: true })
    el.addEventListener('error', () => reject(new Error('player load failed')), { once: true })
    if (!el.src) {
      el.src = '/vendor/asciinema-player/asciinema-player.min.js'
      el.dataset.asciinema = '1'
      document.head.appendChild(el)
    }
  })
}

async function seekTo(i) {
  if (!player) return
  await player.seek(Math.max(commands.value[i].time - 0.05, 0))
  await player.play()
}

async function copyAll() {
  const text = commands.value.map(c => c.label).join('\n')
  try {
    await navigator.clipboard.writeText(text)
    copied.value = true
    clearTimeout(copyTimer)
    copyTimer = setTimeout(() => { copied.value = false }, 1600)
  }
  catch { copied.value = false }
}

async function loadSnaps() {
  try {
    const res = await fetch(props.src.replace(/\.cast$/, '.state.json'))
    snaps.value = (await res.json()).snaps || []
    snapIdx.value = 0
    changed.value = new Set()
  }
  catch { snaps.value = [] }
}

// Які файли змінилися відносно попереднього знімка (для короткого підсвічування)
function setSnap(k) {
  const prev = new Map((snaps.value[k - 1]?.files || []).map(f => [f.p, f.h + f.s]))
  const set = new Set()
  if (k === snapIdx.value + 1 || k === snapIdx.value - 1 || k > 0) {
    for (const f of snaps.value[k].files) if (prev.get(f.p) !== f.h + f.s) set.add(f.p)
  }
  changed.value = set
  snapIdx.value = k
}

const snap = computed(() => snaps.value[snapIdx.value] || null)

// Дерево: папки зверху, потім файли; кожен вузол — рядок списку, як у Finder (вигляд «список»)
const rows = computed(() => {
  if (!snap.value) return []
  const root = { dirs: {}, files: [] }
  for (const f of snap.value.files) {
    const parts = f.p.split('/')
    let node = root
    parts.slice(0, -1).forEach((d) => { node = node.dirs[d] ||= { dirs: {}, files: [] } })
    node.files.push({ ...f, name: parts[parts.length - 1] })
  }
  const out = []
  const walk = (node, depth, prefix) => {
    for (const d of Object.keys(node.dirs).sort()) {
      const sub = node.dirs[d]
      const all = []
      const collect = (n) => { n.files.forEach(f => all.push(f)); Object.values(n.dirs).forEach(collect) }
      collect(sub)
      const dirChanged = all.some(f => changed.value.has(f.p))
      // Папка розгорнута, лише якщо в ній є файли з особливим станом Git; інакше — один рядок із лічильником
      const open = all.some(f => f.s && f.s !== '!!')
      out.push({ key: `${prefix}${d}/`, name: d, dir: true, depth, ignored: all.every(f => f.s === '!!'), count: open ? 0 : all.length, flash: dirChanged })
      if (open) walk(sub, depth + 1, `${prefix}${d}/`)
    }
    node.files.sort((a, b) => a.name.localeCompare(b.name))
    for (const f of node.files) out.push({ key: f.p, name: f.name, dir: false, depth, s: f.s, flash: changed.value.has(f.p) })
  }
  walk(root, 0, '')
  return out
})

function badges(s) {
  switch (s) {
    case '??': return [{ t: 'новий', c: 'gold' }]
    case ' M': return [{ t: 'змінено', c: 'orange' }]
    case 'M ': return [{ t: 'в індексі', c: 'green' }]
    case 'A ': return [{ t: 'додано в індекс', c: 'green' }]
    case 'MM': return [{ t: 'в індексі', c: 'green' }, { t: 'змінено ще раз', c: 'orange' }]
    case 'AM': return [{ t: 'додано в індекс', c: 'green' }, { t: 'змінено ще раз', c: 'orange' }]
    case ' D': return [{ t: 'видалено', c: 'red' }]
    case 'D ': return [{ t: 'видалення в індексі', c: 'green' }]
    case '!!': return [{ t: 'ігнорується', c: 'dim' }]
    default: return []
  }
}

const summary = computed(() => {
  const files = snap.value?.files || []
  const n = { staged: 0, work: 0, fresh: 0 }
  for (const f of files) {
    if (f.s === '??') n.fresh++
    else if (f.s && f.s !== '!!') {
      if (f.s[0] !== ' ') n.staged++
      if (f.s[1] !== ' ') n.work++
    }
  }
  return n
})

function refChips(refs) {
  return refs.map((r) => {
    if (r.startsWith('HEAD -> ')) return { t: `HEAD → ${r.slice(8)}`, c: 'green' }
    if (r === 'HEAD') return { t: 'HEAD (detached)', c: 'blue' }
    if (r.startsWith('tag: ')) return { t: r.slice(5), c: 'gold' }
    return { t: r, c: 'blue' }
  })
}

let AsciinemaPlayer = null
let observer = null
let markers = []

function mountPlayer(position = 0) {
  host.value.innerHTML = ''
  player = AsciinemaPlayer.create(props.src, host.value, {
    theme: 'kostyl',
    fit: props.fit,
    speed: props.speed,
    autoPlay: props.autoPlay,
    idleTimeLimit: 3,
    markers,
    startAt: position,
    poster: position > 0 ? `npt:${position}` : 'npt:0:01',
    terminalFontFamily: '"JetBrains Mono", ui-monospace, Menlo, Consolas, monospace',
    terminalLineHeight: 1.35,
    controls: true,
  })
}

onMounted(async () => {
  try {
    markers = (await loadCommands()).map(c => [c.time, c.label])
    if (props.panel) await loadSnaps()
    AsciinemaPlayer = await loadPlayer()
    if (document.fonts?.load) await document.fonts.load('14px "JetBrains Mono"').catch(() => {})
    mountPlayer()
    timer = setInterval(async () => {
      if (!player) return
      const t = await player.getCurrentTime()
      let idx = -1
      commands.value.forEach((c, i) => { if (t >= c.time - 0.01) idx = i })
      active.value = idx
      if (snaps.value.length) {
        let k = 0
        snaps.value.forEach((s, i) => { if (t >= s.t - 0.01) k = i })
        if (k !== snapIdx.value) setSnap(k)
      }
    }, 250)
    // Плеєр читає кольори теми під час створення: при зміні світлої/темної теми перестворюємо його на тій самій позиції
    let dark = document.documentElement.classList.contains('dark')
    observer = new MutationObserver(async () => {
      const now = document.documentElement.classList.contains('dark')
      if (now === dark) return
      dark = now
      const t = player ? await player.getCurrentTime() : 0
      try { player?.dispose() } catch { /* ігноруємо */ }
      mountPlayer(t)
    })
    observer.observe(document.documentElement, { attributes: true, attributeFilter: ['class'] })
  }
  catch (e) {
    console.error('terminal-cast', e)
    failed.value = true
  }
})

onBeforeUnmount(() => {
  clearInterval(timer)
  observer?.disconnect()
  clearTimeout(copyTimer)
  try { player?.dispose() } catch { /* ігноруємо */ }
})
</script>

<template>
  <figure class="term-frame tcast not-prose">
    <div class="term-head">
      <UIcon name="i-lucide-circle-play" class="w-4 h-4 opacity-80" />
      <span class="term-title">{{ title || 'Запис терміналу' }}</span>
      <span class="tcast-zoom">
        <button type="button" title="Зменшити текст" aria-label="Зменшити текст" :disabled="zoom === 0" @click="setZoom(zoom - 1)">
          <UIcon name="i-lucide-zoom-out" class="w-3.5 h-3.5" />
        </button>
        <button type="button" class="pct" title="Скинути масштаб" aria-label="Скинути масштаб" @click="setZoom(0)">{{ Math.round(ZOOMS[zoom] * 100) }}%</button>
        <button type="button" title="Збільшити текст" aria-label="Збільшити текст" :disabled="zoom === ZOOMS.length - 1" @click="setZoom(zoom + 1)">
          <UIcon name="i-lucide-zoom-in" class="w-3.5 h-3.5" />
        </button>
      </span>
      <button v-if="commands.length" type="button" class="term-copy" @click="copyAll">
        <UIcon :name="copied ? 'i-lucide-check' : 'i-lucide-copy'" class="w-3.5 h-3.5" />
        {{ copied ? 'Скопійовано' : 'Копіювати команди' }}
      </button>
    </div>
    <div ref="scrollBox" class="tcast-scroll" :style="{ '--tcast-zoom': ZOOMS[zoom] }" @scroll="onScroll">
      <div ref="host" class="tcast-host" :style="{ width: `${ZOOMS[zoom] * 100}%` }" />
    </div>
    <p v-if="failed" class="tcast-fail">Запис не вдалося завантажити.</p>
    <div v-if="panel && snap" class="fpanel">
      <div class="fp-bar">
        <span class="fp-dots"><i /><i /><i /></span>
        <UIcon name="i-lucide-folder-open" class="w-4 h-4" />
        <b>dev-notes</b>
        <span class="fp-sum">
          <span class="s-green">в індексі: {{ summary.staged }}</span>
          <span class="s-orange">змінено: {{ summary.work }}</span>
          <span class="s-gold">нові: {{ summary.fresh }}</span>
        </span>
      </div>
      <div class="fp-body">
        <ul class="fp-list">
          <li v-for="r in rows" :key="r.key" :class="{ flash: r.flash, ign: r.ignored || r.s === '!!' }" :style="{ paddingLeft: `${10 + r.depth * 18}px` }">
            <UIcon :name="r.dir ? 'i-lucide-folder' : 'i-lucide-file-text'" class="fp-ico w-4 h-4" />
            <span class="fp-name">{{ r.name }}{{ r.dir ? '/' : '' }}</span>
            <span v-if="r.dir && r.count" class="fp-count">{{ r.count }} файл.</span>
            <span v-for="b in badges(r.s)" :key="b.t" class="fp-badge" :class="b.c">{{ b.t }}</span>
          </li>
        </ul>
        <div class="fp-hist">
          <div class="fp-h">Історія (.git)</div>
          <p v-if="!snap.log.length" class="fp-empty">Комітів ще немає</p>
          <ol v-else>
            <li v-for="c in snap.log" :key="c.h" :class="{ ahead: c.a === false }" :title="c.a === false ? 'Цей коміт існує, але лежить попереду поточного HEAD' : ''">
              <code>{{ c.h }}</code>
              <span class="fp-subj">{{ c.s }}</span>
              <span v-for="ch in refChips(c.r)" :key="ch.t" class="fp-badge" :class="ch.c">{{ ch.t }}</span>
            </li>
          </ol>
        </div>
      </div>
    </div>
    <ol v-if="commands.length" class="tcast-steps">
      <li v-for="(c, i) in commands" :key="i">
        <button type="button" :class="{ on: i === active }" @click="seekTo(i)">
          <span class="n">{{ i + 1 }}</span>
          <code>{{ c.label }}</code>
        </button>
      </li>
    </ol>
  </figure>
</template>

<style>
.tcast .tcast-host .ap-wrapper, .tcast .tcast-host .ap-player { margin: 0; }
.tcast-scroll { overflow-x: auto; }
/* Панель керування лишається у видимій частині, коли запис збільшений і гортається вбік */
.tcast .tcast-scroll .ap-control-bar { position: relative; left: var(--tcast-left, 0px); width: calc(100% / var(--tcast-zoom, 1)) !important; box-sizing: border-box; }
.tcast-zoom { display: inline-flex; align-items: center; gap: 2px; margin-left: auto; margin-right: 8px; font-size: 12px; }
.tcast-zoom button { display: inline-flex; align-items: center; justify-content: center; min-width: 24px; height: 24px; border-radius: 6px; cursor: pointer; color: var(--c-text); }
.tcast-zoom button:hover:not(:disabled) { background: var(--c-chip); }
.tcast-zoom button:disabled { opacity: 0.35; cursor: default; }
.tcast-zoom .pct { min-width: 40px; font-variant-numeric: tabular-nums; }
.tcast-fail { color: #dc2626; padding: 12px 14px; margin: 0; font-size: 14px; }
.tcast-steps {
  list-style: none; margin: 0; padding: 8px 10px 10px;
  display: flex; flex-wrap: wrap; gap: 6px;
  background: var(--c-head); border-top: 1px solid var(--c-border);
}
.tcast-steps li { margin: 0; }
.tcast-steps button {
  display: inline-flex; align-items: center; gap: 8px;
  padding: 4px 10px; border-radius: 8px; cursor: pointer;
  border: 1px solid var(--c-chip-border); background: var(--c-chip);
  color: var(--c-text); font-size: 12.5px;
  transition: border-color 0.2s, background 0.2s;
}
.tcast-steps button:hover { border-color: var(--c-accent); }
.tcast-steps button.on { border-color: var(--c-accent); background: var(--c-accent-bg); color: var(--c-strong); }
.tcast-steps .n { color: var(--c-muted); font-size: 11px; }
.tcast-steps button.on .n { color: var(--c-accent); }
.tcast-steps code { background: none; color: inherit; padding: 0; font-family: 'JetBrains Mono', ui-monospace, monospace; }

/* Панель файлів: вигляд «список» у стилі Finder, стани Git — кольоровими мітками */
.fpanel { border-top: 1px solid var(--c-border); background: var(--c-frame); }
.fp-bar {
  display: flex; align-items: center; gap: 8px; padding: 7px 12px;
  background: var(--c-head); border-bottom: 1px solid var(--c-border);
  color: var(--c-text); font-size: 13px;
}
.fp-dots { display: inline-flex; gap: 5px; margin-right: 6px; }
.fp-dots i { width: 10px; height: 10px; border-radius: 50%; background: #ff5f57; display: block; }
.fp-dots i:nth-child(2) { background: #febc2e; }
.fp-dots i:nth-child(3) { background: #28c840; }
.fp-bar b { color: var(--c-strong); font-weight: 600; }
.fp-sum { margin-left: auto; display: flex; gap: 12px; font-size: 12px; }
.fp-sum .s-green { color: var(--term-green); }
.fp-sum .s-orange { color: #c2410c; }
.dark .fp-sum .s-orange { color: #fb923c; }
.fp-sum .s-gold { color: var(--term-gold); }
.fp-body { display: grid; grid-template-columns: minmax(0, 1.25fr) minmax(0, 1fr); }
@media (max-width: 720px) { .fp-body { grid-template-columns: 1fr; } }
.fp-list, .fp-hist ol { list-style: none; margin: 0; padding: 4px 0; }
.fp-list li {
  display: flex; align-items: center; gap: 8px; min-height: 24px; margin: 0;
  padding-right: 10px; font-size: 13px; color: var(--c-text);
  transition: background 0.3s;
}
.fp-list li:nth-child(even) { background: var(--term-band); }
.fp-list li.flash { animation: fp-flash 1.6s cubic-bezier(0.16, 1, 0.3, 1); }
@keyframes fp-flash { 0% { background: var(--term-gold-bg); box-shadow: inset 3px 0 var(--term-gold); } 100% { box-shadow: inset 3px 0 transparent; } }
.fp-list li.ign { opacity: 0.5; }
.fp-ico { color: var(--c-muted); flex: none; }
.fp-name { font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 12.5px; color: var(--c-strong); }
.fp-count { font-size: 11.5px; color: var(--c-muted); }
.fp-badge {
  margin-left: auto; font-size: 11px; line-height: 1; padding: 3px 8px; border-radius: 999px;
  border: 1px solid; white-space: nowrap;
}
.fp-list .fp-badge + .fp-badge, .fp-hist .fp-badge { margin-left: 0; }
.fp-list .fp-name + .fp-badge, .fp-list .fp-count + .fp-badge { margin-left: auto; }
.fp-badge.green { color: var(--term-green); background: var(--term-green-bg); border-color: transparent; }
.fp-badge.orange { color: #c2410c; background: rgba(234, 88, 12, 0.10); border-color: transparent; }
.dark .fp-badge.orange { color: #fb923c; background: rgba(251, 146, 60, 0.14); }
.fp-badge.gold { color: var(--term-gold); background: var(--term-gold-bg); border-color: transparent; }
.fp-badge.red { color: var(--term-red); background: var(--term-red-bg); border-color: transparent; }
.fp-badge.blue { color: var(--term-blue); background: var(--term-blue-bg); border-color: transparent; }
.fp-badge.dim { color: var(--c-muted); background: var(--term-band); border-color: transparent; }
.fp-hist { border-left: 1px solid var(--c-border); }
@media (max-width: 720px) { .fp-hist { border-left: 0; border-top: 1px solid var(--c-border); } }
.fp-h { padding: 8px 12px 2px; font-size: 11px; letter-spacing: 0.06em; text-transform: uppercase; color: var(--c-muted); }
.fp-hist li { display: flex; flex-wrap: wrap; align-items: center; gap: 6px; padding: 3px 12px; font-size: 12.5px; margin: 0; color: var(--c-text); }
.fp-hist code { color: var(--c-accent); background: none; padding: 0; font-family: 'JetBrains Mono', ui-monospace, monospace; }
.fp-subj { color: var(--c-strong); }
.fp-hist li.ahead { opacity: 0.45; }
.fp-empty { margin: 0; padding: 8px 12px; font-size: 13px; color: var(--c-muted); }

/* Палітра плеєра береться з тих самих змінних, що й terminal-preview */
.ap-player.asciinema-player-theme-kostyl {
  --term-color-foreground: var(--term-fg);
  --term-color-background: var(--term-bg);
  --term-color-0: var(--term-fg);       --term-color-8: var(--term-dim);
  --term-color-1: var(--term-red);      --term-color-9: var(--term-red);
  --term-color-2: var(--term-green);    --term-color-10: var(--term-green);
  --term-color-3: var(--term-gold);     --term-color-11: var(--term-gold);
  --term-color-4: var(--term-blue);     --term-color-12: var(--term-blue);
  --term-color-5: var(--term-purple);   --term-color-13: var(--term-purple);
  --term-color-6: var(--term-cyan);     --term-color-14: var(--term-cyan);
  --term-color-7: var(--term-dim);      --term-color-15: var(--term-fg);
}
</style>
