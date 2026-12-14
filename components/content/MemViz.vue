<script setup>
// ::mem-viz{set="copy"} — покрокова анімація стеку й купи.
// Дані записані з реального виконання: tools/mem-viz → public/mem-viz/*.json
import VizPlayer from '../viz/VizPlayer.vue'
import MemStage from '../viz/MemStage.vue'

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

// ---- рух: копія значення чи посилання «перелітає» з комірки в комірку -------

function measure(root) {
  const places = new Map()
  for (const el of root.querySelectorAll('[data-v]')) places.set(el.dataset.v, el.getBoundingClientRect())
  return places
}

function fly(before, { root, step, speed, forward }) {
  if (!forward) return

  for (const [source, target] of step.fly ?? []) {
    const from = before.get(source)
    const el = root.querySelector(`[data-v="${target}"]`)
    if (!from || !el) continue

    const to = el.getBoundingClientRect()
    el.animate(
      [
        { transform: `translate(${from.left - to.left}px, ${from.top - to.top}px) scale(1.15)`, zIndex: 6, boxShadow: '0 6px 18px -6px rgba(0,0,0,0.45)' },
        { transform: 'none', zIndex: 6, boxShadow: '0 0 0 0 rgba(0,0,0,0)' },
      ],
      { duration: 750 / Math.max(1, speed), easing: 'cubic-bezier(0.16, 1, 0.3, 1)' },
    )
  }
}
</script>

<template>
  <VizPlayer
    :src="`mem-viz/${set}.json`" :scene-id="$props.scene" :title="title" fallback-title="Стек і купа"
    icon="i-lucide-memory-stick" :code-lines="codeLines" :capture="measure" :play="fly"
  >
    <template #default="{ scene, step }">
      <MemStage :key="scene.id" :scene="scene" :step="step" />
    </template>
  </VizPlayer>
</template>
