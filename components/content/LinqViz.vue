<script setup>
// ::linq-viz{set="filter"} — покрокова анімація операторів LINQ.
// Дані записані з реального виконання: tools/linq-viz → public/linq-viz/*.json
import VizPlayer from '../viz/VizPlayer.vue'
import LinqStage from '../viz/LinqStage.vue'

defineProps({
  set: { type: String, required: true },
  scene: { type: String, default: '' },
  title: { type: String, default: '' },
})

// ---- рух ------------------------------------------------------------------
// FLIP: запам'ятати місця до зміни кроку і «перевезти» елементи з них на нові

function measure(root) {
  const places = new Map()
  for (const el of root.querySelectorAll('[data-k]')) places.set(el.dataset.k, el.getBoundingClientRect())
  return places
}

function glide(before, { root, scene: sc, speed }) {
  const origins = new Map(sc.origins.map(([id, from]) => [`t${id}`, from]))
  const moving = [...root.querySelectorAll('[data-k^="t"]')]
  moving.forEach(el => el.getAnimations().forEach(a => a.cancel()))

  for (const el of moving) {
    let from = before.get(el.dataset.k)
    const fresh = !from
    if (fresh) from = before.get(origins.get(el.dataset.k))
    if (!from) continue

    const to = el.getBoundingClientRect()
    const dx = from.left - to.left
    const dy = from.top - to.top
    if (!fresh && Math.abs(dx) < 1 && Math.abs(dy) < 1) continue

    el.animate(
      [
        { transform: `translate(${dx}px, ${dy}px)`, opacity: fresh ? 0.4 : 1, zIndex: 5 },
        { transform: 'none', opacity: 1, zIndex: 5 },
      ],
      { duration: 480 / Math.max(1, speed), easing: 'cubic-bezier(0.16, 1, 0.3, 1)' },
    )
  }
}

const codeLines = (sc, st) => sc.code.map((line, i) => ({
  text: `${i ? '    ' : ''}${line[0]}`,
  on: line[1] === st.op && st.op >= 0,
  dim: st.op >= 0 && line[1] !== st.op,
}))
</script>

<template>
  <VizPlayer
    :src="`linq-viz/${set}.json`" :scene-id="$props.scene" :title="title" fallback-title="LINQ"
    :code-lines="codeLines" :capture="measure" :play="glide"
  >
    <template #default="{ scene, step, index }">
      <LinqStage :key="scene.id" :scene="scene" :step="step" :index="index" />
    </template>

    <template #aside="{ step }">
      <span v-if="step.slots.flat().length" class="lv-read" title="Скільки елементів уже прочитано з джерела">прочитано {{ step.slots.flat().filter(s => s !== 'wait').length }} з {{ step.slots.flat().length }}</span>
    </template>
  </VizPlayer>
</template>

<style scoped>
.lv-read { font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 12px; color: var(--lv-muted); white-space: nowrap; padding-top: 2px; }
</style>
