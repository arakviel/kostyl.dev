<script setup>
// ::asm-viz{set="intro-calc"} — покрокове виконання асемблерної функції: код і регістри.
// Значення записані з реального запуску: tools/asm-viz → public/asm-viz/*.json
import VizPlayer from '../viz/VizPlayer.vue'
import AsmStage from '../viz/AsmStage.vue'

defineProps({
  set: { type: String, required: true },
  scene: { type: String, default: '' },
  title: { type: String, default: '' },
})

const codeLines = (sc, st) => sc.code.map((text, i) => ({ text: text || ' ', tokens: sc.tokens?.[i], on: i === st.line }))
</script>

<template>
  <VizPlayer
    :src="`asm-viz/${set}.json`" :scene-id="$props.scene" :title="title" fallback-title="Виконання інструкцій"
    icon="i-lucide-cpu" :code-lines="codeLines"
  >
    <template #default="{ scene, step }">
      <AsmStage :scene="scene" :step="step" />
    </template>
  </VizPlayer>
</template>
