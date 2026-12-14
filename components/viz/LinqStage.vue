<script setup>
// Сцена ::linq-viz: джерела, картки операторів, пам'ять і результат на поточному кроці.
import { computed } from 'vue'

const props = defineProps({
  scene: { type: Object, required: true },
  step: { type: Object, required: true },
  index: { type: Number, required: true },
})

// розкладає крок по зонах сцени
function view(sc, st) {
  const zones = { ops: sc.ops.map(() => []), mem: { rows: {}, loose: [] }, out: { rows: {}, loose: [] } }
  const memRows = new Set(sc.memRows)
  const outRows = new Set(sc.outRows)
  const put = (zone, rows, row, item) => (rows.has(row) ? (zone.rows[row] ||= []) : zone.loose).push(item)

  for (const [id, zone, row, label, sub, state] of st.tokens) {
    const item = { key: `t${id}`, label, sub, state }

    if (zone.startsWith('op')) zones.ops[Number(zone.slice(2))]?.push(item)
    else if (zone === 'mem') put(zones.mem, memRows, row, item)
    else put(zones.out, outRows, row, item)
  }

  for (const [row, label] of st.chips) {
    put(zones.mem, memRows, row, { key: `c${row}|${label}`, label, chip: true })
  }

  return zones
}

const now = computed(() => view(props.scene, props.step))

// найбільший вміст кожної зони за всю сцену: під нього резервується місце, щоб макет не стрибав
const reserve = computed(() => {
  const sc = props.scene
  const weight = list => list.reduce((sum, item) => sum + item.label.length + (item.sub?.length ?? 0) + 5, 0)
  const bigger = (a = [], b = []) => (weight(b) > weight(a) ? b : a)
  const result = {
    ops: sc.ops.map(() => []),
    calls: sc.ops.map(() => ''),
    mem: { rows: {}, loose: [] },
    out: { rows: {}, loose: [] },
    value: '',
    born: { mem: {}, out: {} },
    hasMem: false,
    hasOut: false,
  }

  for (const [at, st] of sc.steps.entries()) {
    const zones = view(sc, st)
    for (const row of sc.memRows) if (zones.mem.rows[row]) result.born.mem[row] ??= at
    for (const row of sc.outRows) if (zones.out.rows[row]) result.born.out[row] ??= at
    zones.ops.forEach((list, i) => { result.ops[i] = bigger(result.ops[i], list) })

    for (const row of sc.memRows) result.mem.rows[row] = bigger(result.mem.rows[row], zones.mem.rows[row])
    for (const row of sc.outRows) result.out.rows[row] = bigger(result.out.rows[row], zones.out.rows[row])

    result.mem.loose = bigger(result.mem.loose, zones.mem.loose)
    result.out.loose = bigger(result.out.loose, zones.out.loose)
    result.hasMem ||= st.tokens.some(t => t[1] === 'mem') || st.chips.length > 0
    result.hasOut ||= st.tokens.some(t => t[1] === 'out') || st.value != null

    if (st.value != null && st.value.length > result.value.length) result.value = st.value

    if (st.call) {
      const text = `${st.call.text} → ${st.call.res}`
      if (text.length > result.calls[st.call.op].length) result.calls[st.call.op] = text
    }
  }

  return result
})
</script>

<template>
  <div class="lv-stage">
    <template v-for="(source, s) in scene.sources" :key="source.name">
      <div class="lv-label">джерело <b>{{ source.name }}</b></div>
      <div class="lv-items">
        <span v-for="(item, i) in source.items" :key="i" class="lv-slot" :class="`is-${step.slots[s]?.[i] ?? 'wait'}`" :data-k="`s${s}-${i}`">{{ item }}</span>
        <span v-if="!source.items.length" class="lv-muted">порожньо</span>
      </div>
    </template>

    <div class="lv-label">{{ scene.ops.length > 1 ? 'оператори' : 'оператор' }}</div>
    <div class="lv-ops">
      <template v-for="(op, o) in scene.ops" :key="o">
        <UIcon v-if="o" name="i-lucide-arrow-right" class="lv-arrow" />
        <div class="lv-op" :class="{ on: step.op === o }" :data-k="`op${o}`">
          <div class="lv-op-head"><b>{{ op.name }}</b> <span v-if="op.arg" class="lv-arg">{{ op.arg }}</span></div>
          <div class="lv-zone">
            <div v-for="(list, layer) in [reserve.ops[o], now.ops[o]]" :key="layer" class="lv-items" :class="{ 'lv-ghost': !layer }">
              <span v-for="item in list" :key="item.key" class="lv-token" :class="`is-${item.state}`" :data-k="layer ? item.key : undefined">
                {{ item.label }}<small v-if="item.sub">{{ item.sub }}</small>
              </span>
            </div>
          </div>
          <div v-if="reserve.calls[o]" class="lv-zone lv-call">
            <span class="lv-ghost">{{ reserve.calls[o] }}</span>
            <span v-if="step.call && step.call.op === o" :key="index">
              {{ step.call.text }} →
              <b :class="step.call.ok === true ? 'lv-good' : step.call.ok === false ? 'lv-bad' : 'lv-flow'">{{ step.call.res }}</b>
            </span>
          </div>
        </div>
      </template>
    </div>

    <template v-if="reserve.hasMem">
      <div class="lv-label">пам'ять <b>{{ scene.mem }}</b></div>
      <div class="lv-box lv-mem">
        <div v-for="row in scene.memRows" :key="row" class="lv-row" :class="{ on: step.row === row && now.mem.rows[row], 'lv-ghost': !(index >= reserve.born.mem[row]) }">
          <span class="lv-key">{{ row }}</span>
          <div class="lv-zone">
            <div v-for="(list, layer) in [reserve.mem.rows[row], now.mem.rows[row]]" :key="layer" class="lv-items" :class="{ 'lv-ghost': !layer }">
              <span v-for="item in list" :key="item.key" :class="item.chip ? 'lv-chip' : ['lv-token', `is-${item.state}`]" :data-k="layer && !item.chip ? item.key : undefined">
                {{ item.label }}<small v-if="item.sub">{{ item.sub }}</small>
              </span>
            </div>
          </div>
        </div>
        <div class="lv-zone">
          <div v-for="(list, layer) in [reserve.mem.loose, now.mem.loose]" :key="layer" class="lv-items" :class="{ 'lv-ghost': !layer }">
            <span v-for="item in list" :key="item.key" :class="item.chip ? 'lv-chip' : ['lv-token', `is-${item.state}`]" :data-k="layer && !item.chip ? item.key : undefined">
              {{ item.label }}<small v-if="item.sub">{{ item.sub }}</small>
            </span>
          </div>
        </div>
      </div>
    </template>

    <template v-if="reserve.hasOut">
      <div class="lv-label">результат <b v-if="scene.out !== 'результат'">{{ scene.out }}</b></div>
      <div class="lv-box lv-out">
        <div v-for="row in scene.outRows" :key="row" class="lv-row" :class="{ on: step.row === row && now.out.rows[row], 'lv-ghost': !(index >= reserve.born.out[row]) }">
          <span class="lv-key">{{ row }}</span>
          <div class="lv-zone">
            <div v-for="(list, layer) in [reserve.out.rows[row], now.out.rows[row]]" :key="layer" class="lv-items" :class="{ 'lv-ghost': !layer }">
              <span v-for="item in list" :key="item.key" class="lv-token is-ok" :data-k="layer ? item.key : undefined">{{ item.label }}</span>
            </div>
          </div>
        </div>
        <div class="lv-zone">
          <div v-for="(list, layer) in [reserve.out.loose, now.out.loose]" :key="layer" class="lv-items" :class="{ 'lv-ghost': !layer }">
            <span v-for="item in list" :key="item.key" class="lv-token is-ok" :data-k="layer ? item.key : undefined">{{ item.label }}</span>
          </div>
        </div>
        <div v-if="reserve.value" class="lv-zone">
          <span class="lv-value lv-ghost">{{ reserve.value }}</span>
          <span v-if="step.value != null" :key="step.value" class="lv-value" :class="{ 'is-error': step.value.endsWith('Exception') }">{{ step.value }}</span>
        </div>
      </div>
    </template>
  </div>
</template>

<style scoped>
.lv-stage { display: grid; grid-template-columns: 112px minmax(0, 1fr); gap: 14px 12px; padding: 16px 16px 18px; align-items: start; }
@media (max-width: 640px) { .lv-stage { grid-template-columns: minmax(0, 1fr); gap: 6px; } }

.lv-items { display: flex; flex-wrap: wrap; align-content: flex-start; align-items: flex-start; gap: 6px; min-height: 34px; }

.lv-slot, .lv-token, .lv-chip, .lv-value {
  font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 13px; line-height: 1.4;
  padding: 6px 10px; border-radius: 8px; border: 1.5px solid var(--lv-border); white-space: nowrap;
}
.lv-slot { background: var(--lv-panel); transition: opacity 0.3s, border-color 0.3s, background-color 0.3s, color 0.3s; }
.lv-slot.is-taken { border-style: dashed; border-color: var(--lv-flow); background: transparent; opacity: 0.55; }
.lv-slot.is-ok { border-color: var(--lv-good); background: var(--lv-good-bg); opacity: 0.6; }
.lv-slot.is-no { border-color: var(--lv-bad); background: var(--lv-bad-bg); color: var(--lv-muted); text-decoration: line-through; }
.lv-slot.is-used { background: transparent; opacity: 0.4; }

.lv-token { position: relative; background: var(--lv-bg); font-weight: 600; transition: border-color 0.25s, background-color 0.25s, color 0.25s; }
.lv-token small { display: block; font-size: 11px; font-weight: 500; color: var(--lv-key); }
.lv-token.is-hot { border-color: var(--lv-flow); background: var(--lv-flow-bg); }
.lv-token.is-ok { border-color: var(--lv-good); background: var(--lv-good-bg); }
.lv-token.is-no { border-color: var(--lv-bad); background: var(--lv-bad-bg); text-decoration: line-through; }

.lv-chip { border-color: var(--lv-key); background: var(--lv-key-bg); color: var(--lv-key); font-weight: 600; animation: lv-pop 0.35s cubic-bezier(0.34, 1.56, 0.64, 1); }
.lv-value { justify-self: start; font-size: 17px; font-weight: 700; border-color: var(--lv-good); background: var(--lv-good-bg); animation: lv-pop 0.35s cubic-bezier(0.34, 1.56, 0.64, 1); }
.lv-value.is-error { border-color: var(--lv-bad); background: var(--lv-bad-bg); color: var(--lv-bad); }
@keyframes lv-pop { from { transform: scale(0.8); opacity: 0; } to { transform: scale(1); opacity: 1; } }

.lv-ops { display: flex; flex-wrap: wrap; align-items: stretch; gap: 8px; }
.lv-arrow { align-self: center; color: var(--lv-muted); width: 16px; height: 16px; }
.lv-op {
  flex: 1 1 170px; min-width: 0; display: flex; flex-direction: column; gap: 8px; padding: 8px 10px;
  border: 1.5px solid var(--lv-border); border-radius: 10px; background: var(--lv-panel); transition: border-color 0.25s;
}
.lv-op.on { border-color: var(--lv-flow); }
.lv-op-head { font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 12px; overflow-wrap: anywhere; }
.lv-arg { color: var(--lv-muted); white-space: pre-line; }
.lv-call { font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 12px; overflow-wrap: anywhere; }

.lv-box { display: flex; flex-direction: column; gap: 6px; padding: 8px 10px; border-radius: 10px; border: 1.5px dashed var(--lv-border); min-width: 0; }
.lv-out { border-style: solid; }
.lv-box > .lv-zone:has(> .lv-items:last-child:empty):has(> .lv-ghost:empty) { display: none; }
.lv-row { display: grid; grid-template-columns: minmax(46px, max-content) minmax(0, 1fr); gap: 8px; align-items: center; border-radius: 8px; padding: 2px; transition: background-color 0.25s; }
.lv-row.on { background: var(--lv-key-bg); }
.lv-key { font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 12px; font-weight: 700; color: var(--lv-key); }

.lv-muted { font-size: 13px; color: var(--lv-muted); padding-top: 6px; }

@media (max-width: 640px) {
  .lv-ops { flex-direction: column; }
  .lv-op { flex: none; }
  .lv-arrow { transform: rotate(90deg); }
}

@media (prefers-reduced-motion: reduce) {
  .lv-chip, .lv-value { animation: none; }
  .lv-slot, .lv-token, .lv-op, .lv-row { transition: none; }
}
</style>
