<script setup>
// ::zoom-video{src="/videos/…/anim-01-name" title="…"}
// Скрінкаст із масштабуванням. src без розширення: поруч лежать .mp4, .webm і .png (poster).
// Масштаб: кнопки, Ctrl/Cmd + колесо, щипок, подвійний клік; у збільшеному кадрі — перетягування.
import { ref, computed, onMounted, onBeforeUnmount } from 'vue'

const props = defineProps({
  src: { type: String, required: true },
  title: { type: String, default: 'Відео' },
  ratio: { type: String, default: '16/9' },
})

const MIN = 1
const MAX = 4

const root = ref(null)
const stage = ref(null)
const video = ref(null)
const scale = ref(1)
// Зсув у частках кадру (а не в пікселях), щоб він не ламався при зміні розміру та в повноекранному режимі
const x = ref(0)
const y = ref(0)
const playing = ref(false)
const time = ref(0)
const duration = ref(0)
const full = ref(false)
const canFull = ref(false)
const dragging = ref(false)

const style = computed(() => ({ transform: `translate(${x.value * 100}%, ${y.value * 100}%) scale(${scale.value})` }))
const percent = computed(() => `${Math.round(scale.value * 100)}%`)
const aspect = computed(() => {
  const [w, h] = props.ratio.split('/').map(Number)
  return w && h ? w / h : 16 / 9
})

const clamp = (v, lo, hi) => Math.min(hi, Math.max(lo, v))

function setOffset(nx, ny) {
  x.value = clamp(nx, 1 - scale.value, 0)
  y.value = clamp(ny, 1 - scale.value, 0)
}

// (px, py) — точка кадру в частках, яка лишається на місці під час масштабування
function zoomTo(next, px = 0.5, py = 0.5) {
  const s = clamp(next, MIN, MAX)
  const k = s / scale.value
  const nx = px - (px - x.value) * k
  const ny = py - (py - y.value) * k
  scale.value = s
  setOffset(nx, ny)
}

const zoomIn = () => zoomTo(scale.value + 0.5)
const zoomOut = () => zoomTo(scale.value - 0.5)
const reset = () => zoomTo(1)

function point(e) {
  const r = stage.value.getBoundingClientRect()
  return [(e.clientX - r.left) / r.width, (e.clientY - r.top) / r.height]
}

function toggle() {
  const v = video.value
  if (!v) return
  if (v.paused) v.play().catch(() => {})
  else v.pause()
}

const pointers = new Map()
let moved = 0
let pinch = 0

function onDown(e) {
  if (e.button > 0) return
  stage.value.setPointerCapture(e.pointerId)
  pointers.set(e.pointerId, { x: e.clientX, y: e.clientY })
  if (pointers.size === 1) moved = 0
  if (pointers.size === 2) pinch = distance()
}

function distance() {
  const [a, b] = [...pointers.values()]
  return Math.hypot(a.x - b.x, a.y - b.y)
}

function onMove(e) {
  const prev = pointers.get(e.pointerId)
  if (!prev) return
  const dx = e.clientX - prev.x
  const dy = e.clientY - prev.y
  pointers.set(e.pointerId, { x: e.clientX, y: e.clientY })
  moved += Math.abs(dx) + Math.abs(dy)
  const r = stage.value.getBoundingClientRect()
  if (pointers.size === 2) {
    const d = distance()
    const [a, b] = [...pointers.values()]
    if (pinch) zoomTo(scale.value * (d / pinch), ((a.x + b.x) / 2 - r.left) / r.width, ((a.y + b.y) / 2 - r.top) / r.height)
    pinch = d
  }
  else if (scale.value > 1) {
    dragging.value = true
    setOffset(x.value + dx / r.width, y.value + dy / r.height)
  }
}

function onUp(e) {
  if (!pointers.delete(e.pointerId)) return
  if (pointers.size === 0) {
    if (moved < 6 && e.type === 'pointerup') toggle()
    dragging.value = false
    pinch = 0
  }
}

function onWheel(e) {
  // Звичайна прокрутка лишається прокруткою сторінки
  if (!e.ctrlKey && !e.metaKey) return
  e.preventDefault()
  const [px, py] = point(e)
  zoomTo(scale.value * Math.exp(-clamp(e.deltaY, -40, 40) * 0.01), px, py)
}

function onDouble(e) {
  if (scale.value > 1) reset()
  else zoomTo(2, ...point(e))
}

function onKey(e) {
  if (e.target.tagName === 'INPUT') return
  const step = 0.15
  const actions = {
    '+': zoomIn,
    '=': zoomIn,
    '-': zoomOut,
    '0': reset,
    ' ': toggle,
    'f': toggleFull,
    'ArrowLeft': () => (scale.value > 1 ? setOffset(x.value + step, y.value) : seek(time.value - 2)),
    'ArrowRight': () => (scale.value > 1 ? setOffset(x.value - step, y.value) : seek(time.value + 2)),
    'ArrowUp': () => setOffset(x.value, y.value + step),
    'ArrowDown': () => setOffset(x.value, y.value - step),
  }
  if (!actions[e.key]) return
  if (e.ctrlKey || e.metaKey) return
  if ((e.key === 'ArrowUp' || e.key === 'ArrowDown') && scale.value === 1) return
  e.preventDefault()
  actions[e.key]()
}

function seek(t) {
  if (!video.value || !duration.value) return
  video.value.currentTime = clamp(Number(t), 0, duration.value)
}

function toggleFull() {
  if (document.fullscreenElement) document.exitFullscreen()
  else root.value?.requestFullscreen?.()
}

const onFullChange = () => { full.value = document.fullscreenElement === root.value }

const clock = s => `${Math.floor(s / 60)}:${String(Math.floor(s % 60)).padStart(2, '0')}`

function sync() {
  const v = video.value
  if (!v) return
  playing.value = !v.paused
  time.value = v.currentTime
  duration.value = Number.isFinite(v.duration) ? v.duration : 0
}

onMounted(() => {
  canFull.value = Boolean(root.value?.requestFullscreen)
  stage.value.addEventListener('wheel', onWheel, { passive: false })
  document.addEventListener('fullscreenchange', onFullChange)
  // Після SSR властивість muted не виставляється сама, а без неї браузер не дозволить autoplay
  video.value.muted = true
  video.value.play().catch(() => {})
  sync()
})

onBeforeUnmount(() => {
  stage.value?.removeEventListener('wheel', onWheel)
  document.removeEventListener('fullscreenchange', onFullChange)
})
</script>

<template>
  <figure ref="root" class="zv not-prose" tabindex="0" :style="{ '--zv-ar': aspect }" :aria-label="title" @keydown="onKey">
    <div
      ref="stage"
      class="zv-stage"
      :class="{ zoomed: scale > 1, dragging }"
      @pointerdown="onDown"
      @pointermove="onMove"
      @pointerup="onUp"
      @pointercancel="onUp"
      @dblclick="onDouble"
    >
      <video
        ref="video"
        class="zv-video"
        :style="style"
        :poster="`${src}.png`"
        autoplay
        loop
        muted
        playsinline
        preload="metadata"
        @play="sync"
        @pause="sync"
        @timeupdate="sync"
        @loadedmetadata="sync"
      >
        <source :src="`${src}.mp4`" type="video/mp4">
        <source :src="`${src}.webm`" type="video/webm">
      </video>
    </div>
    <div class="zv-bar">
      <button type="button" :title="playing ? 'Пауза (пробіл)' : 'Відтворити (пробіл)'" :aria-label="playing ? 'Пауза' : 'Відтворити'" @click="toggle">
        <UIcon :name="playing ? 'i-lucide-pause' : 'i-lucide-play'" class="w-4 h-4" />
      </button>
      <input
        class="zv-seek"
        type="range"
        min="0"
        step="0.05"
        :max="duration || 0"
        :value="time"
        aria-label="Позиція відео"
        @input="seek($event.target.value)"
      >
      <span class="zv-time">{{ clock(time) }} / {{ clock(duration) }}</span>
      <span class="zv-zoom">
        <button type="button" title="Зменшити (−)" aria-label="Зменшити" :disabled="scale <= 1" @click="zoomOut">
          <UIcon name="i-lucide-zoom-out" class="w-4 h-4" />
        </button>
        <button type="button" class="zv-percent" title="Скинути масштаб (0)" aria-label="Скинути масштаб" @click="reset">{{ percent }}</button>
        <button type="button" title="Збільшити (+)" aria-label="Збільшити" :disabled="scale >= 4" @click="zoomIn">
          <UIcon name="i-lucide-zoom-in" class="w-4 h-4" />
        </button>
      </span>
      <button v-if="canFull" type="button" title="На весь екран (f)" aria-label="На весь екран" @click="toggleFull">
        <UIcon :name="full ? 'i-lucide-minimize' : 'i-lucide-maximize'" class="w-4 h-4" />
      </button>
    </div>
    <figcaption class="zv-hint">Масштаб: кнопки, Ctrl/Cmd + колесо, щипок або подвійний клік. Збільшений кадр перетягується.</figcaption>
  </figure>
</template>

<style scoped>
.zv {
  margin: 1.5rem 0;
  border: 1px solid var(--ui-border, #e2e8f0);
  border-radius: 12px;
  overflow: hidden;
  background: var(--ui-bg, #fff);
  outline: none;
}
.zv:focus-visible { box-shadow: 0 0 0 2px var(--ui-primary, #3b82f6); }
.zv-stage {
  position: relative;
  aspect-ratio: var(--zv-ar);
  overflow: hidden;
  touch-action: pan-y;
  cursor: pointer;
  user-select: none;
}
.zv-stage.zoomed { cursor: grab; touch-action: none; }
.zv-stage.dragging { cursor: grabbing; }
.zv-video {
  display: block;
  width: 100%;
  height: 100%;
  margin: 0;
  object-fit: contain;
  transform-origin: 0 0;
  transition: transform 0.22s cubic-bezier(0.16, 1, 0.3, 1);
}
.zv-stage.dragging .zv-video { transition: none; }
.zv-bar {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 8px 10px;
  border-top: 1px solid var(--ui-border, #e2e8f0);
  background: var(--ui-bg-elevated, #f1f5f9);
  color: var(--ui-text, #334155);
  font-size: 13px;
}
.zv-bar button {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  min-width: 30px;
  height: 30px;
  border-radius: 8px;
  cursor: pointer;
}
.zv-bar button:hover:not(:disabled) { background: var(--ui-bg-accented, #e2e8f0); }
.zv-bar button:disabled { opacity: 0.35; cursor: default; }
.zv-seek { flex: 1; min-width: 60px; accent-color: var(--ui-primary, #3b82f6); }
.zv-time { font-variant-numeric: tabular-nums; white-space: nowrap; }
.zv-zoom { display: inline-flex; align-items: center; }
.zv-bar .zv-percent { min-width: 52px; font-variant-numeric: tabular-nums; }
.zv-hint {
  padding: 0 12px 8px;
  background: var(--ui-bg-elevated, #f1f5f9);
  color: var(--ui-text-muted, #64748b);
  font-size: 12px;
}
.zv:fullscreen {
  display: flex;
  flex-direction: column;
  justify-content: center;
  margin: 0;
  border: 0;
  border-radius: 0;
}
.zv:fullscreen .zv-stage { width: min(100vw, calc((100vh - 76px) * var(--zv-ar))); margin: auto; }
@media (max-width: 560px) {
  .zv-time, .zv-hint { display: none; }
}
</style>
