<script setup>
// ::yield-viz{set="yield-steps"} — як виконується метод з yield return.
// Стан енумератора записаний з реального виконання: tools/yield-viz → public/yield-viz/*.json
import VizPlayer from '../viz/VizPlayer.vue'
import YieldStage from '../viz/YieldStage.vue'

defineProps({
  set: { type: String, required: true },
  scene: { type: String, default: '' },
  title: { type: String, default: '' },
})

const codeLines = (sc, st) => sc.code.map((text, i) => ({
  text,
  on: i === st.line,
  hold: i === st.hold && i !== st.line,
  dim: i !== st.line && i !== st.hold,
}))

// значення Current «перелітає» з поля енумератора в змінну викликача
function measure(root) {
  const from = root.querySelector('[data-v="f.<>2__current"]')
  return { current: from?.getBoundingClientRect() }
}

function fly(before, { root, scene, step, speed, forward }) {
  if (!forward || !step.fly) return
  const source = root.querySelector('[data-v="f.<>2__current"]')?.getBoundingClientRect()
  const changed = step.caller.filter(v => v.c).at(-1)
  const target = changed && root.querySelector(`[data-v="c.${changed.n}"]`)
  if (!source || !target) return

  const to = target.getBoundingClientRect()
  target.animate(
    [
      { transform: `translate(${source.right - to.right}px, ${source.top - to.top}px) scale(1.2)`, color: 'var(--lv-key)' },
      { transform: 'none' },
    ],
    { duration: 750 / Math.max(1, speed), easing: 'cubic-bezier(0.16, 1, 0.3, 1)' },
  )
}
</script>

<template>
  <VizPlayer
    :src="`yield-viz/${set}.json`" :scene-id="$props.scene" :title="title" fallback-title="Ітератор"
    icon="i-lucide-pause" :code-lines="codeLines" :capture="measure" :play="fly"
  >
    <template #default="{ scene, step }">
      <YieldStage :key="scene.id" :scene="scene" :step="step" />
    </template>
  </VizPlayer>
</template>
