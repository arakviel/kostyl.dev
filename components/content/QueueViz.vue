<script setup>
// ::queue-viz{set="channel-backpressure"} — обмежений канал і черги пулу потоків.
// Стани записані з реального виконання: tools/queue-viz → public/queue-viz/*.json
import VizPlayer from '../viz/VizPlayer.vue'
import QueueStage from '../viz/QueueStage.vue'

defineProps({
  set: { type: String, required: true },
  scene: { type: String, default: '' },
  title: { type: String, default: '' },
})

const codeLines = (sc, st) => sc.code.map((text, i) => ({
  text,
  on: i === st.line,
  dim: i !== st.line,
}))

function measure(root) {
  const places = new Map()
  for (const el of root.querySelectorAll('[data-v]')) places.set(el.dataset.v, el.getBoundingClientRect())
  return places
}

// елементи й задачі переїжджають між чергами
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
    :src="`queue-viz/${set}.json`" :scene-id="$props.scene" :title="title" fallback-title="Черги"
    icon="i-lucide-arrow-right-left" :code-lines="codeLines" :capture="measure" :play="move"
  >
    <template #default="{ scene, step }">
      <QueueStage :key="scene.id" :scene="scene" :step="step" />
    </template>
  </VizPlayer>
</template>
