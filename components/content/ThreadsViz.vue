<script setup>
// ::threads-viz{set="race-counter"} — гонка потоків, deadlock і async/await по кроках.
// Записано зі справжніх потоків: tools/threads-viz → public/threads-viz/*.json
import VizPlayer from '../viz/VizPlayer.vue'
import ThreadsStage from '../viz/ThreadsStage.vue'

defineProps({
  set: { type: String, required: true },
  scene: { type: String, default: '' },
  title: { type: String, default: '' },
})

// там, де потоки A і B, кожен рядок має жолоб для їхніх позначок
const codeLines = (sc, st) => {
  const tagged = sc.steps.some(s => s.marks.some(m => m.who))

  return sc.code.map((text, i) => {
    const marks = st.marks.filter(m => m.line === i)

    return {
      text,
      on: marks.length > 0,
      dim: marks.length === 0,
      tags: tagged ? marks.map(m => m.who).filter(Boolean).sort() : undefined,
    }
  })
}

// прочитане й записане значення перелітає між спільною змінною та копією потоку
function move(_, { root, speed, forward }) {
  if (!forward) return

  for (const el of root.querySelectorAll('[data-from]')) {
    const source = root.querySelector(`[data-v="${el.dataset.from}"]`)
    if (!source) continue

    const from = source.getBoundingClientRect()
    const to = el.getBoundingClientRect()
    el.animate(
      [{ transform: `translate(${from.left - to.left}px, ${from.top - to.top}px)`, zIndex: 6 }, { transform: 'none', zIndex: 6 }],
      { duration: 750 / Math.max(1, speed), easing: 'cubic-bezier(0.16, 1, 0.3, 1)' },
    )
  }
}
</script>

<template>
  <VizPlayer
    :src="`threads-viz/${set}.json`" :scene-id="$props.scene" :title="title" fallback-title="Потоки"
    :icon="set.startsWith('async') ? 'i-lucide-hourglass' : 'i-lucide-split'" :code-lines="codeLines" :capture="() => true" :play="move"
  >
    <template #default="{ scene, step }">
      <ThreadsStage :key="scene.id" :scene="scene" :step="step" />
    </template>
  </VizPlayer>
</template>
