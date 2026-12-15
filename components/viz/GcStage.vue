<script setup>
// Сцена ::gc-viz. Три вигляди: граф об'єктів від коренів, стрічка пам'яті та покоління.
import { ref, computed, watch, nextTick, onMounted, onBeforeUnmount } from 'vue'

const props = defineProps({
  scene: { type: Object, required: true },
  step: { type: Object, required: true },
})

const BADGES = { marked: 'позначено', garbage: 'сміття', freed: 'зібрано' }
const LANES = ['покоління 0', 'покоління 1', 'покоління 2', 'LOH']

// Місця під усі об'єкти та корені сцени відводяться одразу, щоб макет не стрибав
const all = computed(() => {
  const objects = new Map()
  const roots = new Map()
  let slots = 0
  let lanes = 3

  for (const st of props.scene.steps) {
    for (const obj of st.objects) {
      const known = objects.get(obj.id)
      const fields = Math.max(known?.fields ?? 0, obj.fields?.length ?? 0)
      objects.set(obj.id, { id: obj.id, type: obj.type, fields })
      if (obj.slot != null) slots = Math.max(slots, obj.slot + 1)
      if (obj.gen != null) lanes = Math.max(lanes, obj.gen + 1)
    }
    for (const root of st.roots) roots.set(root.k, root)
  }

  return { objects: [...objects.values()], roots: [...roots.values()], slots: slots + 2, lanes }
})

const now = computed(() => new Map(props.step.objects.map(o => [o.id, o])))
const roots = computed(() => new Map(props.step.roots.map(r => [r.k, r])))

// ---- стрічка пам'яті --------------------------------------------------------

const free = computed(() => {
  const taken = props.step.objects.filter(o => o.state !== 'freed' && o.slot != null)
  return taken.reduce((end, o) => Math.max(end, o.slot + 1), 0)
})

const blocks = computed(() => props.step.objects.filter(o => o.slot != null))

const nameOf = id => props.step.roots.find(r => r.to === id)?.name
const addressOf = id => (id == null ? 'null' : now.value.get(id)?.address ?? `#${id}`)

// ---- стрілки графа ------------------------------------------------------------

const stage = ref(null)
const arrows = ref([])
const size = ref({ w: 0, h: 0 })

// координати відносно графа, у якому лежить і полотно стрілок
function box(el, origin) {
  let x = 0
  let y = 0
  for (let node = el; node && node !== origin; node = node.offsetParent) {
    x += node.offsetLeft + (node.offsetParent !== origin ? node.offsetParent?.clientLeft ?? 0 : 0)
    y += node.offsetTop + (node.offsetParent !== origin ? node.offsetParent?.clientTop ?? 0 : 0)
  }
  return { x, y, w: el.offsetWidth, h: el.offsetHeight }
}

let drawn = new Set()

async function draw(animate) {
  const root = stage.value?.querySelector('.gc-graph')
  if (!root) {
    arrows.value = []
    return
  }

  const card = id => root.querySelector(`[data-obj="${id}"]`)
  // дуги між об'єктами мають уміститися в праве поле графа
  const widest = (parseFloat(getComputedStyle(root).paddingRight) - 6) / 0.75
  const list = []

  for (const item of props.step.roots) {
    const pin = root.querySelector(`[data-root="${item.k}"]`)
    const target = item.to && card(item.to)
    if (!pin || !target) continue
    const from = box(pin, root)
    const to = box(target, root)
    const x1 = from.x + from.w
    const y1 = from.y + from.h / 2
    const x2 = to.x - 2
    const y2 = to.y + 13
    const bend = Math.max(16, (x2 - x1) / 2)
    list.push({
      id: `${item.k}>${item.to}`,
      kind: item.kind === 'weak' ? 'weak' : 'root',
      d: `M ${x1} ${y1} C ${x1 + bend} ${y1}, ${x2 - bend} ${y2}, ${x2} ${y2}`,
    })
  }

  for (const obj of props.step.objects) {
    ;(obj.fields ?? []).forEach((field, i) => {
      const pin = root.querySelector(`[data-pin="${obj.id}.${i}"]`)
      const target = field.to && card(field.to)
      if (!pin || !target) return
      const from = box(pin, root)
      const to = box(target, root)
      const x1 = from.x + from.w / 2
      const y1 = from.y + from.h / 2
      const x2 = to.x + to.w + 2
      const y2 = to.y + 13
      const reach = x2 + widest * (obj.id > field.to ? 1 : 0.65)
      list.push({
        id: `${obj.id}.${i}>${field.to}`,
        kind: obj.state === 'garbage' ? 'dead' : now.value.get(field.to)?.state === 'marked' ? 'mark' : 'ref',
        d: `M ${x1} ${y1} C ${reach} ${y1}, ${reach} ${y2}, ${x2} ${y2}`,
      })
    })
  }

  const before = drawn
  drawn = new Set(list.map(a => a.id))
  arrows.value = list
  size.value = { w: root.scrollWidth, h: root.scrollHeight }

  if (!animate || window.matchMedia('(prefers-reduced-motion: reduce)').matches) return
  await nextTick()

  for (const path of root.querySelectorAll('path[data-id]')) {
    if (before.has(path.dataset.id) || path.classList.contains('is-weak')) continue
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
  <div ref="stage" class="gc-stage">
    <!-- граф: корені ліворуч, об'єкти праворуч -->
    <div v-if="scene.layout === 'graph'" class="gc-graph">
      <svg class="gc-arrows" :width="size.w" :height="size.h" aria-hidden="true">
        <defs>
          <marker v-for="kind in ['root', 'weak', 'ref', 'mark', 'dead']" :id="`gc-head-${kind}`" :key="kind" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto">
            <path d="M0,0 L10,5 L0,10 z" :class="`gc-head-${kind}`" />
          </marker>
        </defs>
        <path v-for="a in arrows" :key="a.id" :data-id="a.id" :d="a.d" class="gc-arrow" :class="`is-${a.kind}`" :marker-end="`url(#gc-head-${a.kind})`" />
      </svg>

      <div class="gc-col">
        <div class="lv-label">корені</div>
        <div
          v-for="item in all.roots" :key="item.k" class="gc-root"
          :class="[`is-${roots.get(item.k)?.kind ?? item.kind}`, { gone: !roots.has(item.k) }]"
          :data-root="item.k"
        >
          <span class="gc-name">{{ item.name }}</span>
          <span class="gc-kind">{{ item.kind === 'weak' ? 'слабке' : item.kind === 'static' ? 'static' : 'локальна' }}</span>
          <span v-if="roots.has(item.k) && !roots.get(item.k).to" class="gc-null">null</span>
        </div>
      </div>

      <div class="gc-col gc-heap">
        <div class="lv-label">купа</div>
        <div
          v-for="obj in all.objects" :key="obj.id" class="gc-obj"
          :class="now.has(obj.id) ? `is-${now.get(obj.id).state}` : 'gone'"
          :data-obj="obj.id"
        >
          <div class="gc-obj-head">
            <span><b>#{{ obj.id }}</b> {{ obj.type }}</span>
            <span v-if="BADGES[now.get(obj.id)?.state]" class="gc-badge">{{ BADGES[now.get(obj.id).state] }}</span>
          </div>
          <div v-for="i in obj.fields" :key="i" class="gc-field">
            <template v-if="now.get(obj.id)?.fields?.[i - 1]">
              <span>{{ now.get(obj.id).fields[i - 1].n }}</span>
              <span v-if="now.get(obj.id).fields[i - 1].to" class="gc-to">#{{ now.get(obj.id).fields[i - 1].to }}<i class="gc-pin" :data-pin="`${obj.id}.${i - 1}`" /></span>
              <span v-else class="gc-null">null</span>
            </template>
            <span v-else>&nbsp;</span>
          </div>
        </div>
      </div>
    </div>

    <!-- стрічка: змінні та суцільна ділянка пам'яті -->
    <template v-else-if="scene.layout === 'strip'">
      <div class="lv-label">змінні</div>
      <div class="gc-vars">
        <div v-for="item in all.roots" :key="item.k" class="gc-var" :class="{ gone: !roots.has(item.k), off: roots.has(item.k) && !roots.get(item.k).to }">
          <span class="gc-name">{{ item.name }}</span>
          <span>{{ roots.has(item.k) ? addressOf(roots.get(item.k).to) : '' }}</span>
        </div>
      </div>

      <div class="lv-label">купа <span class="gc-hint">адреси зростають праворуч</span></div>
      <div class="gc-strip" :style="{ '--slots': all.slots }">
        <div class="gc-space" :style="{ '--at': free }"><span>вільно</span></div>
        <div
          v-for="obj in blocks" :key="obj.id" class="gc-block"
          :class="`is-${obj.state}`" :style="{ '--at': obj.slot }"
        >
          <b>{{ nameOf(obj.id) ?? '—' }}</b>
          <span>{{ obj.type }}</span>
          <small>{{ obj.address }}</small>
        </div>
        <div class="gc-pointer" :style="{ '--at': free }"><span>new</span></div>
      </div>
      <div class="gc-legend">
        <span class="is-live">живий</span><span class="is-marked">позначений</span><span class="is-garbage">сміття</span><span class="is-freed">зібраний</span>
      </div>
    </template>

    <!-- покоління: об'єкти переїжджають між колонками -->
    <div v-else class="gc-lanes" :style="{ '--lanes': all.lanes }">
      <div v-for="lane in all.lanes" :key="lane" class="gc-lane">
        <div class="lv-label">{{ LANES[lane - 1] }}</div>
        <template v-for="obj in step.objects" :key="obj.id">
          <div v-if="obj.gen === lane - 1" class="gc-chip" :class="`is-${obj.state}`" :data-v="`g${obj.id}`">
            <b>{{ nameOf(obj.id) ?? '—' }}</b>
            <span>{{ obj.type }}</span>
            <span v-if="BADGES[obj.state]" class="gc-badge">{{ BADGES[obj.state] }}</span>
          </div>
        </template>
      </div>
    </div>

    <div v-if="scene.steps.at(-1).out.length" class="gc-console">
      <div class="lv-label">консоль</div>
      <div class="lv-zone">
        <div class="gc-out lv-ghost">{{ scene.steps.at(-1).out.join('\n') }}</div>
        <div class="gc-out"><template v-if="step.out.length">{{ step.out.join('\n') }}</template><span v-else class="gc-empty">поки нічого не виведено</span></div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.gc-stage { position: relative; padding: 4px 18px 16px; font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 13px; line-height: 1.4; }
.gc-hint { font-size: 11px; font-weight: 400; text-transform: none; letter-spacing: 0; opacity: 0.75; }
.gone { visibility: hidden; }
.gc-null, .gc-empty { color: var(--lv-muted); font-style: italic; }
/* бейдж лежить на рамці, щоб його поява не змінювала висоту картки */
.gc-badge { position: absolute; top: -7px; right: 8px; padding: 0 5px; border-radius: 5px; background: var(--lv-bg); font-size: 9px; font-weight: 700; line-height: 13px; text-transform: uppercase; letter-spacing: 0.04em; }

/* граф */
.gc-graph { position: relative; display: grid; grid-template-columns: minmax(0, 1fr) minmax(0, 1fr); gap: 0 56px; padding-right: 56px; align-items: start; }
.gc-col { display: flex; flex-direction: column; gap: 10px; min-width: 0; }
.gc-root {
  display: flex; flex-wrap: wrap; align-items: baseline; justify-content: space-between; gap: 2px 8px; padding: 6px 10px;
  border: 1.5px solid var(--lv-flow); border-radius: 8px; background: var(--lv-panel); animation: gc-in 0.42s cubic-bezier(0.16, 1, 0.3, 1);
}
.gc-root.is-weak { border-style: dashed; border-color: var(--lv-muted); }
.gc-name { color: var(--lv-flow); font-weight: 700; overflow-wrap: anywhere; }
.is-weak .gc-name { color: var(--lv-muted); }
.gc-kind { font-size: 11px; color: var(--lv-muted); }

.gc-obj { position: relative; border: 1.5px solid var(--lv-border); border-radius: 10px; background: var(--lv-bg); transition: opacity 0.4s, border-color 0.3s, box-shadow 0.3s; animation: gc-pop 0.4s cubic-bezier(0.34, 1.56, 0.64, 1); }
.gc-obj-head { display: flex; flex-wrap: wrap; justify-content: space-between; gap: 0 8px; padding: 4px 10px; border-bottom: 1px solid var(--lv-border); font-size: 12px; color: var(--lv-muted); }
.gc-obj-head b { color: var(--lv-text); }
.gc-field { display: flex; justify-content: space-between; gap: 8px; min-height: 26px; padding: 3px 10px; font-weight: 600; }
.gc-to { display: inline-flex; align-items: center; gap: 5px; color: var(--lv-flow); white-space: nowrap; }
.gc-pin { width: 9px; height: 9px; border-radius: 999px; background: var(--lv-flow); flex: none; }
.gc-obj.is-marked { border-color: var(--lv-good); background: var(--lv-good-bg); box-shadow: 0 0 0 3px var(--lv-good-bg); }
.gc-obj.is-garbage { border-style: dashed; border-color: var(--lv-muted); opacity: 0.55; }
.gc-obj.is-freed { border-style: dashed; border-color: var(--lv-bad); opacity: 0.35; }
.is-marked .gc-badge { color: var(--lv-good); }
.is-garbage .gc-badge { color: var(--lv-muted); }
.is-freed .gc-badge { color: var(--lv-bad); }

.gc-arrows { position: absolute; left: 0; top: 0; pointer-events: none; overflow: visible; z-index: 3; }
.gc-arrow { fill: none; stroke-width: 1.6; }
.gc-arrow.is-root { stroke: var(--lv-flow); }
.gc-arrow.is-weak { stroke: var(--lv-muted); stroke-dasharray: 3 5; }
.gc-arrow.is-ref { stroke: var(--lv-flow); }
.gc-arrow.is-mark { stroke: var(--lv-good); stroke-width: 2.6; }
.gc-arrow.is-dead { stroke: var(--lv-muted); opacity: 0.6; }
.gc-head-root, .gc-head-ref { fill: var(--lv-flow); }
.gc-head-weak, .gc-head-dead { fill: var(--lv-muted); }
.gc-head-mark { fill: var(--lv-good); }

/* стрічка */
.gc-vars { display: grid; grid-template-columns: repeat(auto-fill, minmax(118px, 1fr)); gap: 6px; padding: 4px 0 6px; }
.gc-var { display: flex; justify-content: space-between; gap: 6px; padding: 4px 8px; border: 1.5px solid var(--lv-flow); border-radius: 8px; background: var(--lv-panel); font-size: 12px; white-space: nowrap; }
.gc-var.off { border-style: dashed; border-color: var(--lv-muted); color: var(--lv-muted); }
.gc-strip { --w: calc(100% / var(--slots)); position: relative; height: 92px; margin: 4px 0 4px; border: 1.5px solid var(--lv-border); border-radius: 10px; background: var(--lv-panel); }
.gc-block, .gc-space, .gc-pointer { position: absolute; top: 6px; bottom: 6px; left: calc(var(--at) * var(--w)); transition: left 0.75s cubic-bezier(0.16, 1, 0.3, 1), opacity 0.35s, border-color 0.3s; }
.gc-block {
  display: flex; flex-direction: column; align-items: center; justify-content: center; gap: 1px; width: calc(var(--w) - 4px); margin-left: 2px; overflow: hidden;
  border: 1.5px solid var(--lv-flow); border-radius: 7px; background: var(--lv-bg); font-size: 11px; z-index: 1;
}
.gc-block b { font-size: 14px; color: var(--lv-flow); }
.gc-block small { font-size: 10px; color: var(--lv-muted); }
.gc-block.is-new { animation: gc-pop 0.4s cubic-bezier(0.34, 1.56, 0.64, 1); }
.gc-block.is-marked { border-color: var(--lv-good); background: var(--lv-good-bg); border-width: 2.5px; }
.gc-block.is-garbage { border-style: dashed; border-color: var(--lv-muted); opacity: 0.55; }
.gc-block.is-freed { border-style: dashed; border-color: var(--lv-bad); background: repeating-linear-gradient(135deg, transparent 0 6px, var(--lv-bad-bg) 6px 10px); }
.gc-block.is-freed > * { opacity: 0.4; }
.gc-space { right: 0; display: flex; align-items: center; justify-content: center; color: var(--lv-muted); font-size: 11px; }
.gc-pointer { width: 0; border-left: 2.5px solid var(--lv-key); z-index: 2; }
.gc-pointer span { position: absolute; top: -2px; left: 4px; font-size: 10px; font-weight: 700; color: var(--lv-key); }
.gc-legend { display: flex; flex-wrap: wrap; gap: 4px 14px; padding: 2px 0 4px; font-size: 11px; color: var(--lv-muted); }
.gc-legend span::before { content: ''; display: inline-block; width: 10px; height: 10px; margin-right: 5px; border-radius: 3px; border: 1.5px solid var(--lv-flow); vertical-align: -1px; }
.gc-legend .is-marked::before { border-color: var(--lv-good); background: var(--lv-good-bg); }
.gc-legend .is-garbage::before { border-style: dashed; border-color: var(--lv-muted); }
.gc-legend .is-freed::before { border-style: dashed; border-color: var(--lv-bad); }

/* покоління */
.gc-lanes { display: grid; grid-template-columns: repeat(var(--lanes), minmax(0, 1fr)); gap: 8px; }
.gc-lane { display: flex; flex-direction: column; gap: 6px; min-height: 150px; padding: 0 6px 8px; border: 1.5px solid var(--lv-border); border-radius: 10px; background: var(--lv-panel); }
.gc-chip { position: relative; display: flex; flex-direction: column; align-items: center; gap: 1px; padding: 5px 4px; border: 1.5px solid var(--lv-flow); border-radius: 8px; background: var(--lv-bg); font-size: 11px; text-align: center; overflow-wrap: anywhere; }
.gc-chip b { font-size: 13px; color: var(--lv-flow); }
.gc-chip.is-new { animation: gc-pop 0.4s cubic-bezier(0.34, 1.56, 0.64, 1); }
.gc-chip.is-garbage { border-style: dashed; border-color: var(--lv-muted); opacity: 0.55; }
.gc-chip.is-freed { border-style: dashed; border-color: var(--lv-bad); opacity: 0.4; }

.gc-console { padding-top: 10px; }
.gc-console .lv-label { padding: 0 0 4px; }
.gc-out { white-space: pre-wrap; min-height: 32px; padding: 6px 10px; border-radius: 8px; background: var(--lv-panel); border: 1px solid var(--lv-border); }

@keyframes gc-in { from { opacity: 0; transform: translateY(-10px); } to { opacity: 1; transform: none; } }
@keyframes gc-pop { from { transform: scale(0.85); opacity: 0; } to { transform: scale(1); } }

@media (max-width: 640px) {
  .gc-stage { padding: 4px 10px 12px; font-size: 12px; }
  .gc-graph { gap: 0 28px; padding-right: 36px; }
  .gc-kind, .gc-hint { display: none; }
  .gc-block { font-size: 9px; }
  .gc-block small { font-size: 8px; }
  .gc-lanes { grid-template-columns: repeat(2, minmax(0, 1fr)); }
  .gc-lane { min-height: 96px; }
}

@media (prefers-reduced-motion: reduce) {
  .gc-root, .gc-obj, .gc-block, .gc-chip { animation: none; }
  .gc-obj, .gc-block, .gc-space, .gc-pointer { transition: none; }
}
</style>
