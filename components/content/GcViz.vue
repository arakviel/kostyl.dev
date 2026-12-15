<script setup>
// ::gc-viz{set="gc-roots"} — покрокова анімація збирання сміття.
// Дані записані з реального виконання: tools/gc-viz → public/gc-viz/*.json
import VizPlayer from '../viz/VizPlayer.vue'
import GcStage from '../viz/GcStage.vue'

defineProps({
  set: { type: String, required: true },
  scene: { type: String, default: '' },
  title: { type: String, default: '' },
})

const codeLines = (sc, st) => sc.code.map((text, i) => ({
  text,
  on: i === st.line,
  dim: st.line >= 0 && i !== st.line,
}))

// об'єкт «переїжджає» з покоління в покоління
function measure(root) {
  const places = new Map()
  for (const el of root.querySelectorAll('[data-v]')) places.set(el.dataset.v, el.getBoundingClientRect())
  return places
}

function move(before, { root, speed }) {
  for (const el of root.querySelectorAll('[data-v]')) {
    const from = before.get(el.dataset.v)
    if (!from) continue
    const to = el.getBoundingClientRect()
    if (Math.abs(from.left - to.left) < 2 && Math.abs(from.top - to.top) < 2) continue
    el.animate(
      [
        { transform: `translate(${from.left - to.left}px, ${from.top - to.top}px)`, zIndex: 6 },
        { transform: 'none', zIndex: 6 },
      ],
      { duration: 750 / Math.max(1, speed), easing: 'cubic-bezier(0.16, 1, 0.3, 1)' },
    )
  }
}
</script>

<template>
  <VizPlayer
    :src="`gc-viz/${set}.json`" :scene-id="$props.scene" :title="title" fallback-title="Збирання сміття"
    icon="i-lucide-recycle" :code-lines="codeLines" :capture="measure" :play="move"
  >
    <template #default="{ scene, step }">
      <GcStage :key="scene.id" :scene="scene" :step="step" />
    </template>
  </VizPlayer>
</template>
