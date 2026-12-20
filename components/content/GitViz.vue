<script setup>
// ::git-viz{set="staging-flow"} — інтерактивна HTML+CSS схема зон Git, графу комітів і конфліктів.
import VizPlayer from '../viz/VizPlayer.vue'
import GitStage from '../viz/GitStage.vue'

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
    :src="`git-viz/${set}.json`"
    :scene-id="$props.scene"
    :title="title"
    fallback-title="Стан репозиторію Git"
    icon="i-lucide-git-branch"
    :code-lines="codeLines"
  >
    <template #default="{ scene, step }">
      <GitStage :scene="scene" :step="step" />
    </template>
  </VizPlayer>
</template>
