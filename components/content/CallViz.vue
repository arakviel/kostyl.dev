<script setup>
// ::call-viz{set="delegate-list"} — що виконає виклик: список делегата або слот віртуального методу.
// Дані записані зі справжніх делегатів і типів: tools/call-viz → public/call-viz/*.json
import VizPlayer from '../viz/VizPlayer.vue'
import CallStage from '../viz/CallStage.vue'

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
</script>

<template>
  <VizPlayer
    :src="`call-viz/${set}.json`" :scene-id="$props.scene" :title="title" fallback-title="Виклик методу"
    :icon="set.startsWith('delegate') ? 'i-lucide-list-ordered' : 'i-lucide-git-fork'" :code-lines="codeLines"
  >
    <template #default="{ scene, step }">
      <CallStage :key="scene.id" :scene="scene" :step="step" />
    </template>
  </VizPlayer>
</template>
