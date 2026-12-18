<script setup>
// Спільний плеєр покрокових анімацій (::linq-viz, ::mem-viz, ::gc-viz, ::threads-viz та інші): вкладки, код, пояснення, керування.
// Саму сцену малює компонент-власник у слоті, а рух між кроками — через capture і play.
import { ref, computed, nextTick, onMounted, onBeforeUnmount } from 'vue'

const props = defineProps({
  src: { type: String, required: true },
  sceneId: { type: String, default: '' },
  title: { type: String, default: '' },
  fallbackTitle: { type: String, default: '' },
  icon: { type: String, default: 'i-lucide-workflow' },
  codeLines: { type: Function, required: true }, // (scene, step) => [{ text, tokens?, on, dim, hold, tags }]
  capture: { type: Function, default: null }, // (root) => положення до зміни кроку
  play: { type: Function, default: null }, // (before, { root, scene, step, speed, forward })
})

const root = ref(null)
const code = ref(null)
const data = ref(null)
const failed = ref(false)
const sceneIndex = ref(0)
const index = ref(0)
const playing = ref(false)
const speed = ref(1)
const SPEEDS = [0.5, 1, 2]

const scene = computed(() => data.value?.scenes[sceneIndex.value] ?? null)
const step = computed(() => scene.value?.steps[index.value] ?? null)
const total = computed(() => scene.value?.steps.length ?? 0)
const isLast = computed(() => index.value >= total.value - 1)
const lines = computed(() => (scene.value ? props.codeLines(scene.value, step.value) : []))
const longestNote = computed(() => scene.value?.steps.reduce((a, s) => (s.note.length > a.length ? s.note : a), '') ?? '')

// довгий код прокручується всередині панелі, щоб поточний рядок лишався на видноті
function follow() {
  const panel = code.value
  const line = panel?.querySelector('.lv-line.on')
  if (!line) return

  const top = line.offsetTop - panel.offsetTop
  if (top < panel.scrollTop + line.offsetHeight || top > panel.scrollTop + panel.clientHeight - 2 * line.offsetHeight) {
    panel.scrollTop = top - panel.clientHeight / 2
  }
}

const reducedMotion = () => window.matchMedia('(prefers-reduced-motion: reduce)').matches

async function show(target) {
  const next = Math.min(Math.max(target, 0), total.value - 1)
  if (next === index.value) return

  const forward = next === index.value + 1
  const before = props.capture && !reducedMotion() ? props.capture(root.value) : null
  index.value = next
  await nextTick()
  follow()
  if (before) props.play?.(before, { root: root.value, scene: scene.value, step: step.value, speed: speed.value, forward })
}

// ---- відтворення -----------------------------------------------------------

let timer = null

function stop() {
  playing.value = false
  clearTimeout(timer)
}

function schedule() {
  timer = setTimeout(async () => {
    await show(index.value + 1)
    if (isLast.value) stop()
    else if (playing.value) schedule()
  }, (data.value?.pace ?? 1300) / speed.value)
}

async function toggle() {
  if (playing.value) return stop()
  if (isLast.value) await show(0)
  playing.value = true
  await show(index.value + 1)
  schedule()
}

function go(target) {
  stop()
  show(target)
}

function pick(i) {
  stop()
  sceneIndex.value = i
  index.value = 0
  if (code.value) code.value.scrollTop = 0
}

function cycleSpeed() {
  speed.value = SPEEDS[(SPEEDS.indexOf(speed.value) + 1) % SPEEDS.length]
}

function onKey(event) {
  if (event.target.tagName === 'INPUT') return

  const actions = {
    ArrowRight: () => go(index.value + 1),
    ArrowLeft: () => go(index.value - 1),
    Home: () => go(0),
    End: () => go(total.value - 1),
  }
  if (event.key === ' ' && event.target === root.value) actions[' '] = toggle

  if (actions[event.key]) {
    event.preventDefault()
    actions[event.key]()
  }
}

// ---- завантаження ----------------------------------------------------------

let loader = null
let watcher = null

async function load() {
  try {
    const base = useRuntimeConfig().app.baseURL
    const json = await $fetch(`${base}${props.src}`)
    data.value = typeof json === 'string' ? JSON.parse(json) : json
    const wanted = data.value.scenes.findIndex(s => s.id === props.sceneId)
    if (wanted > 0) sceneIndex.value = wanted
  }
  catch {
    failed.value = true
  }
}

onMounted(() => {
  loader = new IntersectionObserver((entries) => {
    if (entries.some(e => e.isIntersecting)) {
      loader.disconnect()
      load()
    }
  }, { rootMargin: '600px' })
  loader.observe(root.value)

  watcher = new IntersectionObserver((entries) => {
    if (!entries[0].isIntersecting) stop()
  })
  watcher.observe(root.value)
})

onBeforeUnmount(() => {
  stop()
  loader?.disconnect()
  watcher?.disconnect()
})
</script>

<template>
  <div ref="root" class="lv not-prose" tabindex="0" @keydown="onKey">
    <div class="lv-head">
      <span class="lv-title"><UIcon :name="icon" class="lv-icon" />{{ title || data?.title || fallbackTitle }}</span>
      <div v-if="data && data.scenes.length > 1" class="lv-tabs" role="tablist">
        <button
          v-for="(item, i) in data.scenes" :key="item.id"
          class="lv-tab" :class="{ on: i === sceneIndex }"
          role="tab" :aria-selected="i === sceneIndex" @click="pick(i)"
        >
          {{ item.name }}
        </button>
      </div>
    </div>

    <div v-if="failed" class="lv-empty lv-bad">Не вдалося завантажити анімацію «{{ src }}».</div>
    <div v-else-if="!scene" class="lv-empty">Завантаження анімації…</div>

    <template v-else>
      <div ref="code" class="lv-code">
        <div v-for="(line, i) in lines" :key="`${scene.id}-${i}`" class="lv-line" :class="{ on: line.on, dim: line.dim, hold: line.hold, tagged: line.tags }"><span v-if="line.tags" class="lv-gutter"><i v-for="tag in line.tags" :key="tag" class="lv-tag" :class="`tag-${tag.toLowerCase()}`">{{ tag }}</i></span><template v-if="line.tokens"><span v-for="(token, j) in line.tokens" :key="j" class="lv-tok" :style="{ '--l': token.l, '--d': token.d }">{{ token.c }}</span></template><template v-else>{{ line.text }}</template></div>
      </div>

      <slot :scene="scene" :step="step" :index="index" />

      <div class="lv-foot">
        <div class="lv-zone lv-note">
          <span class="lv-ghost">{{ longestNote }}</span>
          <span aria-live="polite">{{ step.note }}</span>
        </div>
        <slot name="aside" :step="step" />
      </div>

      <div class="lv-controls">
        <button class="lv-btn" :disabled="index === 0" title="На початок (Home)" @click="go(0)"><UIcon name="i-lucide-skip-back" class="lv-icon" /></button>
        <button class="lv-btn" :disabled="index === 0" title="Крок назад (←)" @click="go(index - 1)"><UIcon name="i-lucide-chevron-left" class="lv-icon" /></button>
        <button class="lv-btn lv-play" :title="playing ? 'Пауза' : 'Відтворити'" @click="toggle"><UIcon :name="playing ? 'i-lucide-pause' : 'i-lucide-play'" class="lv-icon" /></button>
        <button class="lv-btn" :disabled="isLast" title="Крок уперед (→)" @click="go(index + 1)"><UIcon name="i-lucide-chevron-right" class="lv-icon" /></button>
        <button class="lv-btn" :disabled="isLast" title="В кінець (End)" @click="go(total - 1)"><UIcon name="i-lucide-skip-forward" class="lv-icon" /></button>
        <input class="lv-range" type="range" min="0" :max="total - 1" :value="index" aria-label="Крок анімації" @input="go(Number($event.target.value))">
        <span class="lv-counter">{{ index + 1 }} / {{ total }}</span>
        <button class="lv-btn lv-speed" title="Швидкість відтворення" @click="cycleSpeed">{{ speed }}×</button>
      </div>
    </template>
  </div>
</template>

<style>
/* без scoped: ці класи вживають і сцени, які передані в слот */
.lv {
  --lv-bg: #ffffff;
  --lv-panel: #f8fafc;
  --lv-border: #e4e4e7;
  --lv-text: #18181b;
  --lv-muted: #71717a;
  --lv-flow: #2563eb;
  --lv-flow-bg: #eff6ff;
  --lv-good: #15803d;
  --lv-good-bg: #ecfdf5;
  --lv-bad: #dc2626;
  --lv-bad-bg: #fef2f2;
  --lv-key: #b45309;
  --lv-key-bg: #fffbeb;

  background: var(--lv-bg);
  color: var(--lv-text);
  border: 1px solid var(--lv-border);
  border-radius: 12px;
  overflow: hidden;
  box-shadow: 0 20px 40px -24px rgba(0, 0, 0, 0.25);
  outline: none;
  font-variant-ligatures: none;
}
.lv:focus-visible { box-shadow: 0 0 0 2px var(--lv-flow); }

.dark .lv {
  --lv-bg: #111322;
  --lv-panel: #171a2c;
  --lv-border: rgba(255, 255, 255, 0.09);
  --lv-text: #edeff7;
  --lv-muted: #8b90b0;
  --lv-flow: #8f9ae8;
  --lv-flow-bg: rgba(124, 134, 208, 0.18);
  --lv-good: #4ade9a;
  --lv-good-bg: rgba(74, 222, 154, 0.12);
  --lv-bad: #ff6b85;
  --lv-bad-bg: rgba(255, 77, 109, 0.12);
  --lv-key: #f2b230;
  --lv-key-bg: rgba(242, 178, 48, 0.13);
}

.lv-head { display: flex; flex-wrap: wrap; align-items: center; gap: 8px 14px; padding: 10px 14px; border-bottom: 1px solid var(--lv-border); background: var(--lv-panel); }
.lv-title { display: inline-flex; align-items: center; gap: 6px; font-weight: 700; font-size: 14px; }
.lv-tabs { display: flex; flex-wrap: wrap; gap: 4px; }
.lv-tab {
  padding: 3px 9px; border-radius: 999px; border: 1px solid var(--lv-border); background: var(--lv-bg);
  font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 12px; color: var(--lv-muted); cursor: pointer;
}
.lv-tab:hover { color: var(--lv-text); border-color: var(--lv-flow); }
.lv-tab.on { background: var(--lv-flow-bg); border-color: var(--lv-flow); color: var(--lv-flow); font-weight: 600; }

.lv-empty { padding: 28px 16px; font-size: 14px; color: var(--lv-muted); min-height: 320px; }

.lv-code { padding: 10px 0; border-bottom: 1px solid var(--lv-border); font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 13px; line-height: 1.65; overflow: auto; max-height: min(440px, 48vh); }
.lv-line { white-space: pre; min-height: 1.65em; padding: 0 16px; border-left: 3px solid transparent; transition: opacity 0.25s; }
.lv-line.on { border-left-color: var(--lv-flow); background: var(--lv-flow-bg); }
/* підсвітка синтаксису: кольори світлої й темної теми приходять разом із даними */
.lv-tok { color: var(--l); }
.dark .lv-tok { color: var(--d); }
.lv-line.dim { opacity: 0.45; }
/* рядок, на якому ітератор стоїть на паузі */
.lv-line.hold { border-left-color: var(--lv-key); background: var(--lv-key-bg); }
.lv-line.hold::after { content: 'пауза'; margin-left: 14px; font-size: 10px; font-weight: 700; text-transform: uppercase; color: var(--lv-key); }

/* жолоб із позначками потоків, які стоять на рядку */
.lv-line.tagged { padding-left: 6px; }
.lv-gutter { display: inline-flex; gap: 3px; width: 34px; margin-right: 8px; vertical-align: top; }
.lv-tag { display: inline-flex; align-items: center; justify-content: center; width: 15px; height: 15px; margin-top: 3px; border-radius: 4px; font-size: 10px; font-style: normal; font-weight: 700; color: var(--lv-bg); background: var(--lv-flow); }
.lv-tag.tag-b { background: var(--lv-key); }

.lv-label { font-size: 11px; line-height: 1.5; text-transform: uppercase; letter-spacing: 0.04em; color: var(--lv-muted); padding-top: 7px; }
.lv-label b { display: block; text-transform: none; letter-spacing: 0; font-size: 12px; font-weight: 600; color: var(--lv-text); overflow-wrap: anywhere; }

.lv-zone { display: grid; min-width: 0; }
.lv-zone > * { grid-area: 1 / 1; }
.lv-ghost { visibility: hidden; pointer-events: none; }

.lv-foot { display: flex; flex-wrap: wrap; align-items: flex-start; gap: 6px 16px; padding: 10px 16px; border-top: 1px solid var(--lv-border); background: var(--lv-panel); }
.lv-note { flex: 1 1 320px; font-size: 14px; line-height: 1.5; }

.lv-controls { display: flex; flex-wrap: wrap; align-items: center; gap: 6px; padding: 8px 14px 10px; border-top: 1px solid var(--lv-border); }
.lv-btn { display: inline-flex; align-items: center; justify-content: center; min-width: 30px; height: 30px; padding: 0 7px; border-radius: 8px; border: 1px solid var(--lv-border); background: var(--lv-bg); cursor: pointer; }
.lv-btn:hover:not(:disabled) { border-color: var(--lv-flow); }
.lv-btn:disabled { opacity: 0.4; cursor: default; }
.lv-play { min-width: 40px; background: var(--lv-flow); border-color: var(--lv-flow); color: #fff; }
.lv-speed { font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 12px; }
.lv-range { flex: 1; min-width: 120px; accent-color: var(--lv-flow); }
.lv-counter { font-size: 12px; color: var(--lv-muted); font-family: 'JetBrains Mono', ui-monospace, monospace; white-space: nowrap; }

.lv-icon { width: 15px; height: 15px; flex: none; }
.lv-good { color: var(--lv-good); }
.lv-bad { color: var(--lv-bad); }
.lv-flow { color: var(--lv-flow); }

@media (prefers-reduced-motion: reduce) {
  .lv-line { transition: none; }
}
</style>
