<script setup>
// Сцена ::mem-viz: кадри стеку, об'єкти в купі, стрілки посилань і вивід на поточному кроці.
import { ref, computed, watch, nextTick, onMounted, onBeforeUnmount } from 'vue'

const props = defineProps({
  scene: { type: Object, required: true },
  step: { type: Object, required: true },
})

const stage = ref(null)
const arrows = ref([])
const size = ref({ w: 0, h: 0 })

// найбільший вміст кожної колонки за всю сцену: під нього резервується місце, щоб макет не стрибав
const reserve = computed(() => {
  const steps = props.scene.steps
  const height = frames => frames.reduce((sum, f) => sum + 1.3 + Math.max(f.cells.length, 1), 0)
  const length = o => (o.items?.length ?? 0) * 3 + (o.text?.length ?? 0)

  const objects = new Map()
  for (const st of steps) {
    for (const obj of st.heap) {
      const known = objects.get(obj.id)
      objects.set(obj.id, { ...(known && length(known) > length(obj) ? known : obj), dead: known?.dead || obj.dead })
    }
  }

  return {
    frames: steps.reduce((a, s) => (height(s.frames) > height(a) ? s.frames : a), []),
    heap: [...objects.values()],
    out: steps.at(-1).out,
  }
})

// ---- стрілки ----------------------------------------------------------------
// Місця беруться з offset*, а не з getBoundingClientRect: так не заважають анімації transform

function box(el) {
  let x = 0
  let y = 0
  for (let node = el; node && node !== stage.value; node = node.offsetParent) {
    x += node.offsetLeft + (node.offsetParent !== stage.value ? node.offsetParent?.clientLeft ?? 0 : 0)
    y += node.offsetTop + (node.offsetParent !== stage.value ? node.offsetParent?.clientTop ?? 0 : 0)
  }
  return { x, y, w: el.offsetWidth, h: el.offsetHeight }
}

function route(pin, cell) {
  const root = stage.value
  const frame = box(pin.closest('.mv-frame'))
  const from = box(pin)
  const x1 = from.x + from.w / 2
  const y1 = from.y + from.h / 2
  const exit = frame.x + frame.w + 4

  if (cell.r) {
    const target = root.querySelector(`[data-obj="o${cell.r}"]`)
    if (!target) return null
    const to = box(target)
    const x2 = to.x - 2
    const y2 = to.y + 14
    const bend = Math.max(14, (x2 - exit) / 2)
    return `M ${x1} ${y1} L ${exit} ${y1} C ${exit + bend} ${y1}, ${x2 - bend} ${y2}, ${x2} ${y2}`
  }

  if (cell.t.startsWith('o')) {
    const target = root.querySelector(`[data-obj="${cell.t}"]`)
    if (!target) return null
    const to = box(target)
    const x2 = to.x + to.w / 2
    const below = y1 > to.y + to.h
    const y2 = below ? to.y + to.h + 2 : to.y - 2
    return `M ${x1} ${y1} L ${exit} ${y1} C ${exit + 30} ${y1}, ${x2} ${y2 + (below ? 34 : -34)}, ${x2} ${y2}`
  }

  // інше ім'я змінної з нижчого кадру: дуга ліворуч від стеку
  const target = root.querySelector(`[data-cell="${cell.t}"]`)
  if (!target) return null
  const to = box(target)
  const home = box(target.closest('.mv-frame'))
  const own = box(pin.closest('.mv-cell'))
  const sx = frame.x - 1
  const sy = own.y + own.h / 2
  const tx = home.x - 3
  const ty = to.y + to.h / 2
  const reach = Math.min(34, 14 + Math.abs(sy - ty) / 5)
  return `M ${sx} ${sy} C ${sx - reach} ${sy}, ${tx - reach} ${ty}, ${tx} ${ty}`
}

let drawn = new Map()

async function draw(animate) {
  const root = stage.value
  if (!root) return

  const cells = new Map(props.step.frames.flatMap(f => f.cells).map(c => [c.k, c]))
  const list = []

  for (const pin of root.querySelectorAll('[data-pin]')) {
    const cell = cells.get(pin.dataset.pin)
    if (!cell) continue
    const d = route(pin, cell)
    if (!d) continue
    list.push({ id: cell.k, goal: cell.r ? `o${cell.r}` : cell.t, kind: cell.r ? 'ref' : 'alias', hot: cell.c, d })
  }

  const before = drawn
  drawn = new Map(list.map(a => [a.id, a.goal]))
  arrows.value = list
  size.value = { w: root.scrollWidth, h: root.scrollHeight }

  if (!animate || window.matchMedia('(prefers-reduced-motion: reduce)').matches) return
  await nextTick()

  for (const path of root.querySelectorAll('path[data-id]')) {
    if (before.get(path.dataset.id) === drawn.get(path.dataset.id)) continue
    const length = path.getTotalLength()
    path.animate(
      [
        { strokeDasharray: `${length} ${length}`, strokeDashoffset: length },
        { strokeDasharray: `${length} ${length}`, strokeDashoffset: 0 },
      ],
      { duration: 520, delay: 160, fill: 'backwards', easing: 'cubic-bezier(0.16, 1, 0.3, 1)' },
    )
  }
}

watch(() => props.step, () => draw(true), { flush: 'post' })

let observer = null

onMounted(() => {
  observer = new ResizeObserver(() => draw(false))
  observer.observe(stage.value)
  document.fonts?.ready.then(() => draw(false))
})

onBeforeUnmount(() => observer?.disconnect())
</script>

<template>
  <div ref="stage" class="mv-stage">
    <svg class="mv-arrows" :width="size.w" :height="size.h" aria-hidden="true">
      <defs>
        <marker id="mv-head-ref" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto"><path d="M0,0 L10,5 L0,10 z" class="mv-head-ref" /></marker>
        <marker id="mv-head-alias" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto"><path d="M0,0 L10,5 L0,10 z" class="mv-head-alias" /></marker>
      </defs>
      <path
        v-for="a in arrows" :key="a.id" :data-id="a.id" :d="a.d"
        class="mv-arrow" :class="[`is-${a.kind}`, { hot: a.hot }]" :marker-end="`url(#mv-head-${a.kind})`"
      />
    </svg>

    <div class="mv-col">
      <div class="lv-label">стек <span class="mv-hint">кадри викликів</span></div>
      <div class="lv-zone">
        <div v-for="(frames, layer) in [reserve.frames, step.frames]" :key="layer" class="mv-frames" :class="{ 'lv-ghost': !layer }">
          <div v-for="(frame, i) in frames" :key="frame.id" class="mv-frame" :class="{ top: i === frames.length - 1 }">
            <div class="mv-frame-name">{{ frame.name }}</div>
            <div v-if="!frame.cells.length" class="mv-empty">змінних немає</div>
            <div v-for="cell in frame.cells" :key="cell.k" class="mv-cell" :class="{ changed: cell.c, ret: cell.ret }" :data-cell="layer ? cell.k : undefined">
              <span class="mv-name">{{ cell.n }}</span>
              <span v-if="cell.r" class="mv-ref" :data-v="layer ? cell.k : undefined">#{{ cell.r }}<i class="mv-pin" :data-pin="layer ? cell.k : undefined" /></span>
              <span v-else-if="cell.t" class="mv-alias" :data-v="layer ? cell.k : undefined"><UIcon name="i-lucide-link-2" class="lv-icon" />{{ cell.to }}<i class="mv-pin is-alias" :data-pin="layer ? cell.k : undefined" /></span>
              <span v-else class="mv-val" :data-v="layer ? cell.k : undefined">{{ cell.v }}</span>
            </div>
          </div>
        </div>
      </div>
    </div>

    <div class="mv-col">
      <div class="lv-label">купа <span class="mv-hint">об'єкти</span></div>
      <div class="lv-zone">
        <div v-for="(objects, layer) in [reserve.heap, step.heap]" :key="layer" class="mv-heap" :class="{ 'lv-ghost': !layer }">
          <div v-if="!objects.length" class="mv-empty">об'єктів немає</div>
          <div v-for="obj in objects" :key="obj.id" class="mv-obj" :class="{ dead: obj.dead, changed: obj.c, fresh: obj.new }" :data-obj="layer ? `o${obj.id}` : undefined">
            <div class="mv-obj-head"><b>#{{ obj.id }}</b> <span>{{ obj.type }}</span> <span v-if="obj.size" class="mv-size">{{ obj.size }}</span></div>
            <div v-if="obj.items" class="mv-items">
              <div v-for="(item, i) in obj.items" :key="i" class="mv-item" :class="{ changed: item.c }" :data-obj="layer ? `o${obj.id}.${i}` : undefined">
                <small>{{ i }}</small>
                <span :data-v="layer ? `o${obj.id}.${i}` : undefined">{{ item.v }}</span>
              </div>
            </div>
            <div v-else class="mv-text">{{ obj.text }}</div>
            <div v-if="obj.dead" class="mv-dead">немає посилань</div>
          </div>
        </div>
      </div>
    </div>

    <div v-if="reserve.out.length" class="mv-console">
      <div class="lv-label">консоль</div>
      <div class="lv-zone">
        <div class="mv-out lv-ghost">{{ reserve.out.join('\n') }}</div>
        <div class="mv-out"><template v-if="step.out.length">{{ step.out.join('\n') }}</template><span v-else class="mv-empty">поки нічого не виведено</span></div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.mv-stage {
  position: relative; display: grid; grid-template-columns: minmax(0, 1fr) minmax(0, 1fr);
  gap: 14px 58px; padding: 8px 18px 16px 42px; align-items: start;
  font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 13px; line-height: 1.4;
}
.mv-hint { font-size: 11px; font-weight: 400; text-transform: none; letter-spacing: 0; opacity: 0.75; }
.mv-col { display: flex; flex-direction: column; gap: 6px; min-width: 0; }
.mv-frames, .mv-heap { display: flex; flex-direction: column; align-content: flex-start; justify-content: flex-start; gap: 8px; min-width: 0; }
.mv-heap { align-items: flex-start; }
.mv-empty { font-size: 12px; font-style: italic; color: var(--lv-muted); padding: 4px 0; }
.mv-out .mv-empty { padding: 0; }

.mv-frame { border: 1.5px solid var(--lv-border); border-radius: 10px; background: var(--lv-panel); padding: 5px 6px 6px; animation: mv-in 0.42s cubic-bezier(0.16, 1, 0.3, 1); }
.mv-frame.top { border-color: var(--lv-flow); }
.mv-frame-name { font-size: 12px; font-weight: 700; padding: 0 4px 3px; overflow-wrap: anywhere; }
.mv-frame .mv-empty { padding: 2px 4px; }
.mv-cell {
  display: flex; align-items: center; justify-content: space-between; gap: 8px; min-height: 28px;
  padding: 2px 5px; border-radius: 7px; transition: background-color 0.25s;
}
.mv-cell.changed { background: var(--lv-key-bg); }
.mv-name { color: var(--lv-flow); font-weight: 600; overflow-wrap: anywhere; }
.mv-cell.ret .mv-name { color: var(--lv-muted); font-style: italic; }
.mv-val, .mv-ref, .mv-alias {
  position: relative; display: inline-flex; align-items: center; gap: 5px; white-space: nowrap;
  padding: 1px 8px; border-radius: 6px; border: 1.5px solid var(--lv-border); background: var(--lv-bg); font-weight: 600;
}
.mv-cell.changed .mv-val, .mv-cell.changed .mv-ref { border-color: var(--lv-key); }
.mv-ref { color: var(--lv-flow); }
.mv-alias { color: var(--lv-key); border-style: dashed; border-color: var(--lv-key); }
.mv-pin { width: 9px; height: 9px; border-radius: 999px; background: var(--lv-flow); flex: none; }
.mv-pin.is-alias { background: var(--lv-key); }

.mv-obj {
  position: relative; max-width: 100%; border: 1.5px solid var(--lv-good); border-radius: 10px; background: var(--lv-bg);
  transition: opacity 0.35s; animation: mv-pop 0.4s cubic-bezier(0.34, 1.56, 0.64, 1);
}
.mv-obj.changed { border-color: var(--lv-key); }
.mv-obj.dead { opacity: 0.45; border-style: dashed; border-color: var(--lv-muted); }
.mv-obj-head { display: flex; flex-wrap: wrap; gap: 0 8px; padding: 3px 9px; border-bottom: 1px solid var(--lv-border); font-size: 11px; color: var(--lv-muted); }
.mv-obj-head b { color: var(--lv-good); }
.mv-size { color: var(--lv-key); }
.mv-items { display: flex; flex-wrap: wrap; gap: 4px; padding: 6px 8px; }
.mv-item {
  display: flex; flex-direction: column; align-items: center; min-width: 30px; padding: 1px 5px 3px;
  border: 1.5px solid var(--lv-border); border-radius: 6px; font-weight: 600; transition: border-color 0.25s, background-color 0.25s;
}
.mv-item small { font-size: 9px; font-weight: 400; color: var(--lv-muted); }
.mv-item.changed { border-color: var(--lv-key); background: var(--lv-key-bg); }
.mv-text { padding: 6px 10px; font-weight: 600; overflow-wrap: anywhere; }
.mv-dead { padding: 0 9px 4px; font-size: 11px; font-style: italic; color: var(--lv-muted); }

.mv-console { grid-column: 1 / -1; margin-left: -26px; }
.mv-console .lv-label { padding: 0 0 4px; }
.mv-out { white-space: pre-wrap; min-height: 32px; padding: 6px 10px; border-radius: 8px; background: var(--lv-panel); border: 1px solid var(--lv-border); }

.mv-arrows { position: absolute; left: 0; top: 0; pointer-events: none; overflow: visible; z-index: 3; }
.mv-arrow { fill: none; stroke-width: 1.6; }
.mv-arrow.is-ref { stroke: var(--lv-flow); }
.mv-arrow.is-alias { stroke: var(--lv-key); stroke-dasharray: 5 4; }
.mv-arrow.hot { stroke-width: 2.6; }
.mv-head-ref { fill: var(--lv-flow); }
.mv-head-alias { fill: var(--lv-key); }

@keyframes mv-in { from { opacity: 0; transform: translateY(-10px); } to { opacity: 1; transform: none; } }
@keyframes mv-pop { from { transform: scale(0.85); opacity: 0; } to { transform: scale(1); } }

@media (max-width: 640px) {
  .mv-stage { gap: 12px 24px; padding: 6px 8px 12px 26px; font-size: 12px; }
  .mv-console { margin-left: -18px; }
  .mv-cell { flex-wrap: wrap; gap: 2px 6px; }
  .mv-val, .mv-ref, .mv-alias { padding: 1px 5px; }
  .mv-hint { display: none; }
}

@media (prefers-reduced-motion: reduce) {
  .mv-frame, .mv-obj { animation: none; }
  .mv-cell, .mv-item, .mv-obj { transition: none; }
}
</style>
