<script setup>
// ::cli-viz{set="paths-nav"} — інтерактивна HTML+CSS схема навігації, файлів і пайпів.
import VizPlayer from '../viz/VizPlayer.vue'
import CliStage from '../viz/CliStage.vue'

defineProps({
  set: { type: String, required: true },
  scene: { type: String, default: '' },
  title: { type: String, default: '' },
})

const codeLines = (sc, st) => sc.code.map((text, i) => ({
  text: text || ' ',
  on: i === st.line,
  dim: i !== st.line && st.line >= 0,
}))
</script>

<template>
  <VizPlayer
    :src="`cli-viz/${set}.json`"
    :scene-id="$props.scene"
    :title="title"
    fallback-title="Командний рядок"
    icon="i-lucide-terminal"
    :code-lines="codeLines"
  >
    <template #default="{ scene, step }">
      <CliStage :scene="scene" :step="step" />
    </template>
  </VizPlayer>
</template>
