<script setup>
// Сцени ::coll-viz: масив List<T>, кошики й записи Dictionary, купа PriorityQueue.
import { computed } from 'vue'

const props = defineProps({
  scene: { type: Object, required: true },
  step: { type: Object, required: true },
})

const most = pick => Math.max(0, ...props.scene.steps.map(pick))

// місце під найбільші масиви сцени відведене одразу, щоб плеєр не стрибав
const size = computed(() => ({
  items: most(s => s.list?.items.length ?? 0),
  old: most(s => s.list?.old?.length ?? 0),
  buckets: most(s => s.dict?.buckets.length ?? 0),
  entries: most(s => s.dict?.entries.length ?? 0),
}))

const out = computed(() => props.scene.steps.at(-1).out)

// ---- List<T> ----------------------------------------------------------------
const rows = length => Math.ceil(length / 8)

// ---- Dictionary -------------------------------------------------------------
const dict = computed(() => props.step.dict)
const current = computed(() => dict.value?.probed?.at(-1))

const bucketText = i => (dict.value.buckets[i] ? `запис ${dict.value.buckets[i] - 1}` : '—')
const entry = i => dict.value.entries[i]
const nextText = i => (!entry(i) ? '' : entry(i).next >= 0 ? `→ ${entry(i).next}` : 'кінець')

// ---- купа -------------------------------------------------------------------
const SPOTS = [[50, 6], [12.5, 66], [37.5, 66], [62.5, 66], [87.5, 66], [8, 126], [23, 126]]
const HEIGHT = 162
const heap = computed(() => props.step.heap)
const shown = i => heap.value.nodes[i] !== null || heap.value.hole === i
const compared = v => v !== null && heap.value.compare?.includes(v)
const edges = computed(() => SPOTS.slice(1).map((_, k) => {
  const child = k + 1
  const parent = (child - 1) >> 2
  return { child, x1: SPOTS[parent][0], y1: SPOTS[parent][1] + 15, x2: SPOTS[child][0], y2: SPOTS[child][1] + 15 }
}))
</script>

<template>
  <div class="cv-stage">
    <!-- List<T> -->
    <div v-if="step.list" class="cv-list">
      <div class="cv-head"><span>Count = <b>{{ step.list.count }}</b></span><span>Capacity = <b>{{ step.list.items.length }}</b></span></div>

      <div class="cv-block">
        <div class="lv-label">масив усередині списку: _items</div>
        <div class="cv-cells" :style="{ '--rows': rows(size.items) }">
          <span v-if="!step.list.items.length" class="cv-empty">масиву ще немає</span>
          <span v-for="(v, i) in step.list.items" :key="i" class="cv-cell" :class="{ free: v === null }">
            <i>{{ i }}</i><b v-if="v !== null" :data-v="`n.${v}`">{{ v }}</b>
          </span>
        </div>
      </div>

      <div v-if="size.old" class="cv-block old" :class="{ off: !step.list.old }">
        <div class="lv-label">старий масив: тепер це сміття</div>
        <div class="cv-cells" :style="{ '--rows': rows(size.old) }">
          <span v-for="(v, i) in step.list.old ?? []" :key="i" class="cv-cell" :class="{ free: v === null }">
            <i>{{ i }}</i><b v-if="v !== null" :data-v="`o.${v}`">{{ v }}</b>
          </span>
        </div>
      </div>
    </div>

    <!-- Dictionary -->
    <div v-if="dict" class="cv-dict">
      <div class="cv-table buckets">
        <div class="lv-label">_buckets</div>
        <div v-for="i in size.buckets" :key="i" class="cv-row" :class="{ off: i > dict.buckets.length, on: dict.bucket === i - 1 }">
          <i>{{ i - 1 }}</i><span :class="{ cvmuted: !dict.buckets[i - 1] }">{{ i <= dict.buckets.length ? bucketText(i - 1) : '' }}</span>
        </div>
      </div>

      <div class="cv-table entries">
        <div class="lv-label">_entries</div>
        <div class="cv-row head"><i>#</i><span>key</span><span>value</span><span>next</span></div>
        <div
          v-for="i in size.entries" :key="i" class="cv-row"
          :class="{ off: i > dict.entries.length, seen: dict.probed?.includes(i - 1), on: current === i - 1, found: dict.found === i - 1 }"
        >
          <i>{{ i - 1 }}</i><b>{{ entry(i - 1)?.key }}</b><span>{{ entry(i - 1)?.value }}</span><span class="cvmuted">{{ nextText(i - 1) }}</span>
        </div>
      </div>
    </div>

    <!-- купа -->
    <div v-if="heap" class="cv-heap">
      <div class="cv-tree" :style="{ height: `${HEIGHT}px` }">
        <svg :viewBox="`0 0 100 ${HEIGHT}`" preserveAspectRatio="none" aria-hidden="true">
          <line v-for="e in edges" v-show="shown(e.child)" :key="e.child" :x1="e.x1" :y1="e.y1" :x2="e.x2" :y2="e.y2" vector-effect="non-scaling-stroke" />
        </svg>
        <span
          v-for="(spot, i) in SPOTS" :key="i" class="cv-node"
          :class="{ off: !shown(i), hole: heap.hole === i, cmp: compared(heap.nodes[i]) }"
          :style="{ left: `${spot[0]}%`, top: `${spot[1]}px` }"
        >
          <b v-if="heap.nodes[i] !== null" :data-v="`t.${heap.nodes[i]}`">{{ heap.nodes[i] }}</b>
        </span>
        <span class="cv-hand" :class="{ off: heap.moving === null || heap.moving === undefined, cmp: compared(heap.moving) }">
          шукає місце
          <b v-if="heap.moving !== null && heap.moving !== undefined" :data-v="`t.${heap.moving}`">{{ heap.moving }}</b>
        </span>
      </div>

      <div class="lv-label">масив усередині черги: _nodes</div>
      <div class="cv-cells heap">
        <span v-for="(v, i) in heap.nodes" :key="i" class="cv-cell" :class="{ free: v === null, hole: heap.hole === i, cmp: compared(v) }">
          <i>{{ i }}</i><b v-if="v !== null" :data-v="`a.${v}`">{{ v }}</b>
        </span>
      </div>
    </div>

    <div v-if="out.length" class="cv-console">
      <div class="lv-label">консоль</div>
      <div class="lv-zone">
        <div class="cv-out lv-ghost">{{ out.join('\n') }}</div>
        <div class="cv-out"><template v-if="step.out.length">{{ step.out.join('\n') }}</template><span v-else class="cv-empty">поки нічого не виведено</span></div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.cv-stage { display: flex; flex-direction: column; gap: 8px; padding: 12px 18px 16px; font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 13px; line-height: 1.4; }
.cv-head { display: flex; flex-wrap: wrap; gap: 4px 18px; color: var(--lv-muted); }
.cv-head b { color: var(--lv-text); font-size: 15px; }
.cv-head span { white-space: nowrap; }
.cv-stage .lv-label { padding: 0 0 4px; }
.cv-block + .cv-block { margin-top: 8px; }
.cv-empty { grid-column: 1 / -1; align-self: center; font-size: 12px; font-style: italic; color: var(--lv-muted); }
.off { visibility: hidden; }

/* масиви */
.cv-cells { display: grid; grid-template-columns: repeat(8, minmax(0, 1fr)); grid-auto-rows: 40px; gap: 6px; min-height: calc(var(--rows, 1) * 46px - 6px); align-content: start; max-width: 520px; }
.cv-cells.heap { grid-template-columns: repeat(7, minmax(0, 1fr)); max-width: 455px; }
.cv-cell { position: relative; display: flex; align-items: center; justify-content: center; border: 1.5px solid var(--lv-border); border-radius: 8px; background: var(--lv-panel); transition: border-color 0.25s, background-color 0.25s; }
.cv-cell i { position: absolute; top: 1px; left: 4px; font-style: normal; font-size: 9px; color: var(--lv-muted); }
.cv-cell b { display: inline-block; position: relative; padding-top: 5px; font-size: 14px; }
.cv-cell.free { background: transparent; border-style: dashed; }
.cv-block.old .cv-cell { opacity: 0.55; border-color: var(--lv-bad); background: var(--lv-bad-bg); }
.cv-cell.hole { border-color: var(--lv-flow); border-style: dashed; background: var(--lv-flow-bg); }
.cv-cell.cmp { border-color: var(--lv-key); background: var(--lv-key-bg); }

/* Dictionary */
.cv-dict { display: grid; grid-template-columns: minmax(0, 2fr) minmax(0, 3.4fr); gap: 16px; max-width: 620px; }
.cv-table { display: flex; flex-direction: column; gap: 4px; min-width: 0; }
.cv-table .lv-label { padding-bottom: 0; }
.cv-row { display: grid; align-items: center; gap: 6px; height: 30px; padding: 0 8px; border: 1.5px solid var(--lv-border); border-radius: 7px; background: var(--lv-panel); white-space: nowrap; overflow: hidden; transition: border-color 0.25s, background-color 0.25s; }
.cv-row i { font-style: normal; font-size: 11px; color: var(--lv-muted); }
.buckets .cv-row { grid-template-columns: 14px minmax(0, 1fr); }
/* підпис кошиків такий заввишки, щоб їхні рядки стояли врівень із записами */
.buckets .lv-label { height: 46.5px; }
.entries .cv-row { grid-template-columns: 14px 2.4em minmax(0, 1fr) 4.4em; }
.cv-row.head { height: 26px; border-color: transparent; background: transparent; font-size: 11px; color: var(--lv-muted); }
.cv-row.seen { border-color: var(--lv-flow); }
.cv-row.on { border-color: var(--lv-key); background: var(--lv-key-bg); }
.cv-row.found { border-color: var(--lv-good); background: var(--lv-good-bg); }
.cvmuted { color: var(--lv-muted); }

/* купа */
.cv-tree { position: relative; max-width: 520px; margin-bottom: 8px; }
.cv-tree svg { position: absolute; inset: 0; width: 100%; height: 100%; }
.cv-tree line { stroke: var(--lv-border); stroke-width: 1.5px; }
.dark .cv-tree line { stroke: rgba(255, 255, 255, 0.18); }
.cv-node { position: absolute; width: 40px; height: 30px; margin-left: -20px; display: flex; align-items: center; justify-content: center; border: 1.5px solid var(--lv-border); border-radius: 9px; background: var(--lv-panel); transition: border-color 0.25s, background-color 0.25s; }
.cv-node b, .cv-hand b { display: inline-block; position: relative; font-size: 14px; }
.cv-node.hole { border-color: var(--lv-flow); border-style: dashed; background: var(--lv-bg); }
.cv-node.cmp { border-color: var(--lv-key); background: var(--lv-key-bg); }
.cv-hand { position: absolute; top: 4px; right: 0; display: flex; align-items: center; gap: 7px; font-size: 11px; color: var(--lv-muted); white-space: nowrap; }
.cv-hand b { display: inline-flex; align-items: center; justify-content: center; min-width: 40px; height: 30px; border: 1.5px solid var(--lv-flow); border-radius: 9px; background: var(--lv-flow-bg); color: var(--lv-text); }
.cv-hand.cmp b { border-color: var(--lv-key); background: var(--lv-key-bg); }

.cv-out { white-space: pre-wrap; min-height: 32px; padding: 6px 10px; border-radius: 8px; background: var(--lv-panel); border: 1px solid var(--lv-border); }

@media (max-width: 640px) {
  .cv-stage { padding: 10px 10px 12px; font-size: 12px; }
  .cv-cells { gap: 4px; }
  .cv-dict { gap: 8px; }
  .cv-row { padding: 0 5px; gap: 4px; }
  .cv-hand { flex-direction: column; align-items: flex-end; gap: 2px; top: 0; font-size: 10px; }
}

@media (prefers-reduced-motion: reduce) {
  .cv-cell, .cv-row, .cv-node { transition: none; }
}
</style>
