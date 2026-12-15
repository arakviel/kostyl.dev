<script setup>
// Сцена ::yield-viz: викликач, об'єкт ітератора з полями кінцевого автомата та те, що вони передають.
import { computed } from 'vue'

const props = defineProps({
  scene: { type: Object, required: true },
  step: { type: Object, required: true },
})

const STATUS = { new: 'не виконувався', running: 'виконується', paused: 'на паузі', done: 'завершено' }

// усі змінні й поля сцени та найдовші їхні значення: під них місце відведене одразу
const all = computed(() => {
  const caller = new Map()
  const fields = new Map()
  const keep = (map, v) => { if (!map.has(v.n) || v.v.length > map.get(v.n).length) map.set(v.n, v.v) }

  for (const st of props.scene.steps) {
    st.caller.forEach(v => keep(caller, v))
    st.object?.fields.forEach(v => keep(fields, v))
  }

  return {
    caller: [...caller],
    fields: [...fields],
    out: props.scene.steps.at(-1).out,
  }
})

const caller = computed(() => new Map(props.step.caller.map(v => [v.n, v])))
const fields = computed(() => new Map((props.step.object?.fields ?? []).map(v => [v.n, v])))
const back = computed(() => props.step.call === 'true' || props.step.call === 'false')
</script>

<template>
  <div class="yv-stage">
    <div class="yv-side" :class="{ active: step.who === 'caller' }">
      <div class="yv-title">викликач</div>
      <div v-if="!all.caller.length" class="yv-empty">змінних немає</div>
      <div v-for="[name, widest] in all.caller" :key="name" class="yv-cell" :class="{ changed: caller.get(name)?.c, gone: !caller.has(name) }">
        <span class="yv-name">{{ name }}</span>
        <span class="yv-val">
          <span class="lv-ghost">{{ widest }}</span>
          <span :data-v="`c.${name}`">{{ caller.get(name)?.v }}</span>
        </span>
      </div>
    </div>

    <div class="yv-link" aria-hidden="true">
      <span v-if="step.call" :key="`${step.call}-${step.line}`" class="yv-call" :class="{ back, last: step.call === 'false' }">
        <UIcon :name="back ? 'i-lucide-arrow-left' : 'i-lucide-arrow-right'" class="lv-icon" />{{ step.call }}
      </span>
    </div>

    <div class="yv-side" :class="{ active: step.who === 'iterator' }">
      <div class="yv-title">
        {{ step.object?.name ?? 'об\'єкт ітератора' }}
        <span v-if="step.object" class="yv-status" :class="`is-${step.object.status}`">{{ STATUS[step.object.status] }}</span>
      </div>
      <div v-for="[name, widest] in all.fields" :key="name" class="yv-cell" :class="{ changed: fields.get(name)?.c, gone: !fields.has(name) }">
        <span class="yv-name">{{ name }}</span>
        <span class="yv-val">
          <span class="lv-ghost">{{ widest }}</span>
          <span :data-v="`f.${name}`">{{ fields.get(name)?.v }}</span>
        </span>
      </div>
    </div>

    <div v-if="all.out.length" class="yv-console">
      <div class="lv-label">консоль</div>
      <div class="lv-zone">
        <div class="yv-out lv-ghost">{{ all.out.join('\n') }}</div>
        <div class="yv-out"><template v-if="step.out.length">{{ step.out.join('\n') }}</template><span v-else class="yv-empty">поки нічого не виведено</span></div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.yv-stage {
  display: grid; grid-template-columns: minmax(0, 1fr) 118px minmax(0, 1fr); gap: 10px 8px; padding: 12px 18px 16px;
  font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 13px; line-height: 1.4; align-items: stretch;
}
.yv-side { display: flex; flex-direction: column; gap: 4px; min-width: 0; padding: 7px 8px 9px; border: 1.5px solid var(--lv-border); border-radius: 10px; background: var(--lv-panel); transition: border-color 0.3s, box-shadow 0.3s; }
.yv-side.active { border-color: var(--lv-flow); box-shadow: 0 0 0 3px var(--lv-flow-bg); }
.yv-title { display: flex; flex-wrap: wrap; align-items: center; justify-content: space-between; gap: 2px 8px; min-height: 20px; padding: 0 2px 3px; font-size: 12px; font-weight: 700; }
.yv-status { padding: 0 7px; border-radius: 999px; border: 1px solid var(--lv-border); font-size: 10px; font-weight: 600; color: var(--lv-muted); }
.yv-status.is-running { border-color: var(--lv-flow); color: var(--lv-flow); }
.yv-status.is-paused { border-color: var(--lv-key); color: var(--lv-key); }
.yv-status.is-done { border-color: var(--lv-good); color: var(--lv-good); }
.yv-cell { display: flex; flex-wrap: wrap; align-items: center; justify-content: space-between; gap: 2px 8px; min-height: 28px; padding: 2px 5px; border-radius: 7px; transition: background-color 0.25s; }
.yv-cell.changed { background: var(--lv-key-bg); }
.yv-cell.gone { visibility: hidden; }
.yv-name { color: var(--lv-flow); font-weight: 600; overflow-wrap: anywhere; }
.yv-val { display: grid; min-width: 0; padding: 1px 8px; border: 1.5px solid var(--lv-border); border-radius: 6px; background: var(--lv-bg); font-weight: 600; text-align: right; }
.yv-val > * { grid-area: 1 / 1; overflow-wrap: anywhere; }
.yv-cell.changed .yv-val { border-color: var(--lv-key); }
.yv-link { display: flex; align-items: center; justify-content: center; min-width: 0; }
.yv-call { display: inline-flex; align-items: center; gap: 4px; padding: 3px 8px; border-radius: 999px; background: var(--lv-flow); color: #fff; font-size: 11px; font-weight: 700; white-space: nowrap; animation: yv-go 0.45s cubic-bezier(0.16, 1, 0.3, 1); }
.yv-call.back { background: var(--lv-good); color: var(--lv-bg); animation-name: yv-back; }
.yv-call.back.last { background: var(--lv-muted); }
.yv-empty { font-size: 12px; font-style: italic; color: var(--lv-muted); }
.yv-console { grid-column: 1 / -1; }
.yv-console .lv-label { padding: 0 0 4px; }
.yv-out { white-space: pre-wrap; min-height: 32px; padding: 6px 10px; border-radius: 8px; background: var(--lv-panel); border: 1px solid var(--lv-border); }

@keyframes yv-go { from { opacity: 0; transform: translateX(-22px); } to { opacity: 1; transform: none; } }
@keyframes yv-back { from { opacity: 0; transform: translateX(22px); } to { opacity: 1; transform: none; } }

@media (max-width: 640px) {
  .yv-stage { grid-template-columns: minmax(0, 1fr); padding: 10px 10px 12px; font-size: 12px; }
  .yv-link { min-height: 26px; }
}

@media (prefers-reduced-motion: reduce) {
  .yv-call { animation: none; }
  .yv-side, .yv-cell { transition: none; }
}
</style>
