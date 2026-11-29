<script setup lang="ts">
import { CSS_QUEST_GAMES } from '~/composables/useCssQuestEngine'
import { SIZING_LEVELS } from '~/composables/useSizingGame'

definePageMeta({ layout: false })

const game = CSS_QUEST_GAMES.find((g) => g.id === 'sizing')!

useHead({
  title: 'SizeQuest — Гра з одиниць і функцій розмірів CSS | kostyl.dev',
  meta: [
    {
      name: 'description',
      content:
        'Інтерактивна CSS-гра на 18 рівнів: %, em, ch, lh, dvh, vw, min/max/fit-content, calc(), min(), max(), clamp(), aspect-ratio, cqw та логічні властивості.',
    },
  ],
})
</script>

<template>
  <CssQuestGame
    :game="game"
    :levels="SIZING_LEVELS"
    victory-title="Володар CSS-розмірів!"
    victory-description="Ви пройшли всі 12 рівнів: від % та em до dvh, fit-content, calc(), min(), aspect-ratio, контейнерних одиниць cqw та логічних властивостей із fr."
  />
</template>
