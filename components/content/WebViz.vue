<script setup>
// ::web-viz{set="middleware-flow"} — запит у конвеєрі middleware та часи життя сервісів.
// Записано зі справжнього сервера й DI-контейнера: tools/web-viz → public/web-viz/*.json
import VizPlayer from '../viz/VizPlayer.vue'
import WebStage from '../viz/WebStage.vue'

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

// позначка запиту переїжджає між шарами
const measure = root => root.querySelector('[data-v="token"]')?.getBoundingClientRect() ?? {}

function move(before, { root, speed }) {
  const el = root.querySelector('[data-v="token"]')
  if (!el || before.top === undefined) return

  const to = el.getBoundingClientRect()
  if (Math.abs(before.top - to.top) < 2) return

  el.animate(
    [{ transform: `translate(${before.left - to.left}px, ${before.top - to.top}px)`, zIndex: 6 }, { transform: 'none', zIndex: 6 }],
    { duration: 650 / Math.max(1, speed), easing: 'cubic-bezier(0.16, 1, 0.3, 1)' },
  )
}
</script>

<template>
  <VizPlayer
    :src="`web-viz/${set}.json`" :scene-id="$props.scene" :title="title" fallback-title="ASP.NET Core"
    :icon="set.startsWith('di') ? 'i-lucide-package' : 'i-lucide-layers'" :code-lines="codeLines" :capture="measure" :play="move"
  >
    <template #default="{ scene, step }">
      <WebStage :key="scene.id" :scene="scene" :step="step" />
    </template>
  </VizPlayer>
</template>
