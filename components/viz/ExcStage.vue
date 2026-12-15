<script setup>
// Сцена ::exc-viz: кадри стека з їхніми catch і finally та проходи runtime під час винятку.
import { computed } from 'vue'

const props = defineProps({
  scene: { type: Object, required: true },
  step: { type: Object, required: true },
})

const PHASES = [['run', 'виконання'], ['search', '1. пошук catch'], ['unwind', '2. розмотування']]
const MARKS = {
  ask: 'i-lucide-circle-help',
  yes: 'i-lucide-check',
  no: 'i-lucide-x',
  run: 'i-lucide-play',
  done: 'i-lucide-check-check',
}

// місце під кадри відведене одразу: для кожної позиції беремо найбільший кадр сцени
const slots = computed(() => {
  const widest = []
  const weight = frame => frame.title.length + frame.handlers.reduce((a, h) => a + h.text.length + 4, 0)

  for (const st of props.scene.steps) {
    st.frames.forEach((frame, i) => {
      if (!widest[i] || weight(frame) > weight(widest[i])) widest[i] = frame
    })
  }

  return widest
})

const error = computed(() => props.scene.steps.map(s => s.error ?? '').reduce((a, e) => (e.length > a.length ? e : a), ''))
const out = computed(() => props.scene.steps.at(-1).out)
</script>

<template>
  <div class="ex-stage">
    <div class="ex-phases">
      <span v-for="[id, title] in PHASES" :key="id" class="ex-phase" :class="[`is-${id}`, { on: step.phase === id }]">{{ title }}</span>
    </div>

    <div class="ex-stack">
      <div class="lv-label">стек викликів: кожен наступний кадр викликаний з попереднього</div>

      <div v-for="(widest, i) in slots" :key="i" class="lv-zone ex-slot" :style="{ '--depth': i }">
        <div class="ex-frame lv-ghost" aria-hidden="true">
          <div class="ex-head"><b>{{ widest.title }}</b><span class="ex-error">{{ error }}</span></div>
          <div class="ex-handlers">
            <span v-for="h in widest.handlers" :key="h.id" class="ex-handler"><UIcon name="i-lucide-check" class="lv-icon" />{{ h.text }}</span>
          </div>
        </div>

        <div v-if="step.frames[i]" class="ex-frame" :class="{ gone: step.frames[i].gone, at: step.at === step.frames[i].id }">
          <div class="ex-head">
            <b>{{ step.frames[i].title }}</b>
            <span v-if="step.at === step.frames[i].id && step.error" class="ex-error" data-v="ex">{{ step.error }}</span>
            <span v-else-if="step.frames[i].gone" class="ex-gone">знятий зі стека</span>
          </div>
          <div v-if="step.frames[i].handlers.length" class="ex-handlers">
            <span v-for="h in step.frames[i].handlers" :key="h.id" class="ex-handler" :class="h.mark ? `is-${h.mark}` : ''">
              <UIcon v-if="h.mark" :name="MARKS[h.mark]" class="lv-icon" />{{ h.text }}
            </span>
          </div>
        </div>
      </div>
    </div>

    <div v-if="out.length" class="ex-console">
      <div class="lv-label">консоль</div>
      <div class="lv-zone">
        <div class="ex-out lv-ghost">{{ out.join('\n') }}</div>
        <div class="ex-out"><template v-if="step.out.length">{{ step.out.join('\n') }}</template><span v-else class="ex-empty">поки нічого не виведено</span></div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.ex-stage { display: flex; flex-direction: column; gap: 10px; padding: 12px 18px 16px; font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 13px; line-height: 1.4; }
.ex-stage .lv-label { padding: 0 0 4px; }
.ex-phases { display: flex; flex-wrap: wrap; gap: 6px; }
.ex-phase { padding: 2px 10px; border-radius: 999px; border: 1px solid var(--lv-border); font-size: 11px; color: var(--lv-muted); transition: border-color 0.25s, background-color 0.25s, color 0.25s; }
.ex-phase.on { font-weight: 700; border-color: var(--lv-flow); background: var(--lv-flow-bg); color: var(--lv-flow); }
.ex-phase.is-search.on { border-color: var(--lv-key); background: var(--lv-key-bg); color: var(--lv-key); }
.ex-phase.is-unwind.on { border-color: var(--lv-bad); background: var(--lv-bad-bg); color: var(--lv-bad); }

.ex-stack { display: flex; flex-direction: column; gap: 6px; }
.ex-slot { margin-left: calc(var(--depth) * 18px); max-width: 560px; }
.ex-frame { display: flex; flex-direction: column; gap: 5px; min-width: 0; padding: 6px 10px 8px; border: 1.5px solid var(--lv-border); border-radius: 10px; background: var(--lv-panel); transition: opacity 0.3s, border-color 0.3s, box-shadow 0.3s; }
.ex-frame.at { border-color: var(--lv-bad); box-shadow: 0 0 0 3px var(--lv-bad-bg); }
.ex-frame.gone { opacity: 0.4; border-style: dashed; }
.ex-head { display: flex; flex-wrap: wrap; align-items: center; justify-content: space-between; gap: 4px 10px; min-height: 22px; }
.ex-error { display: inline-block; position: relative; padding: 1px 9px; border-radius: 999px; background: var(--lv-bad); color: #fff; font-size: 11px; font-weight: 700; overflow-wrap: anywhere; }
.dark .ex-error { color: #111322; }
.ex-gone { font-size: 11px; color: var(--lv-muted); }
.ex-handlers { display: flex; flex-wrap: wrap; gap: 5px; }
.ex-handler { display: inline-flex; align-items: center; gap: 5px; min-width: 0; padding: 1px 8px; border: 1.5px solid var(--lv-border); border-radius: 7px; background: var(--lv-bg); font-size: 12px; overflow-wrap: anywhere; transition: border-color 0.25s, background-color 0.25s; }
.ex-handler.is-ask { border-color: var(--lv-key); background: var(--lv-key-bg); }
.ex-handler.is-yes { border-color: var(--lv-good); background: var(--lv-good-bg); color: var(--lv-good); }
.ex-handler.is-no { border-color: var(--lv-bad); color: var(--lv-muted); text-decoration: line-through; }
.ex-handler.is-run { border-color: var(--lv-flow); background: var(--lv-flow-bg); color: var(--lv-flow); font-weight: 700; }
.ex-handler.is-done { border-color: var(--lv-good); color: var(--lv-muted); }

.ex-out { white-space: pre-wrap; min-height: 32px; padding: 6px 10px; border-radius: 8px; background: var(--lv-panel); border: 1px solid var(--lv-border); }
.ex-empty { font-size: 12px; font-style: italic; color: var(--lv-muted); }

@media (max-width: 640px) {
  .ex-stage { padding: 10px 10px 12px; font-size: 12px; }
  .ex-slot { margin-left: calc(var(--depth) * 9px); }
  .ex-handler { font-size: 11px; }
}

@media (prefers-reduced-motion: reduce) {
  .ex-phase, .ex-frame, .ex-handler { transition: none; }
}
</style>
