<script setup>
// ::coll-viz{set="list-growth"} — що відбувається всередині колекцій.
// Вміст масивів прочитаний зі справжніх List, Dictionary і PriorityQueue: tools/coll-viz → public/coll-viz/*.json
import VizPlayer from '../viz/VizPlayer.vue'
import CollStage from '../viz/CollStage.vue'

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

// елементи переїжджають між комірками, а в новий масив копіюються зі старого
function move(before, { root, step, speed, forward }) {
  const copying = forward && step.list?.old
  let order = 0

  for (const el of root.querySelectorAll('[data-v]')) {
    const key = el.dataset.v
    const source = copying && key.startsWith('n.')
      ? root.querySelector(`[data-v="o.${key.slice(2)}"]`)?.getBoundingClientRect()
      : null
    const from = source ?? before.get(key)
    if (!from) continue

    const to = el.getBoundingClientRect()
    if (Math.abs(from.left - to.left) < 2 && Math.abs(from.top - to.top) < 2) continue

    el.animate(
      [
        { transform: `translate(${from.left - to.left}px, ${from.top - to.top}px)`, zIndex: 6 },
        { transform: 'none', zIndex: 6 },
      ],
      {
        duration: 750 / Math.max(1, speed),
        delay: source ? order++ * 50 / speed : 0,
        fill: 'backwards',
        easing: 'cubic-bezier(0.16, 1, 0.3, 1)',
      },
    )
  }
}
</script>

<template>
  <VizPlayer
    :src="`coll-viz/${set}.json`" :scene-id="$props.scene" :title="title" fallback-title="Колекції"
    icon="i-lucide-boxes" :code-lines="codeLines" :capture="measure" :play="move"
  >
    <template #default="{ scene, step }">
      <CollStage :key="scene.id" :scene="scene" :step="step" />
    </template>
  </VizPlayer>
</template>
