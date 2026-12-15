<script setup>
// ::exc-viz{set="exception-passes"} — два проходи обробки винятку.
// Порядок фільтрів, finally і catch записаний з реального виконання: tools/exc-viz → public/exc-viz/*.json
import VizPlayer from '../viz/VizPlayer.vue'
import ExcStage from '../viz/ExcStage.vue'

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

// позначка винятку переїжджає з кадру в кадр
const measure = root => root.querySelector('[data-v="ex"]')?.getBoundingClientRect() ?? {}

function move(before, { root, speed }) {
  const el = root.querySelector('[data-v="ex"]')
  if (!el || before.top === undefined) return

  const to = el.getBoundingClientRect()
  if (Math.abs(before.top - to.top) < 2) return

  el.animate(
    [{ transform: `translate(${before.right - to.right}px, ${before.top - to.top}px)`, zIndex: 6 }, { transform: 'none', zIndex: 6 }],
    { duration: 700 / Math.max(1, speed), easing: 'cubic-bezier(0.16, 1, 0.3, 1)' },
  )
}
</script>

<template>
  <VizPlayer
    :src="`exc-viz/${set}.json`" :scene-id="$props.scene" :title="title" fallback-title="Винятки"
    icon="i-lucide-triangle-alert" :code-lines="codeLines" :capture="measure" :play="move"
  >
    <template #default="{ scene, step }">
      <ExcStage :key="scene.id" :scene="scene" :step="step" />
    </template>
  </VizPlayer>
</template>
