<script setup lang="ts">
import { CSS_QUEST_GAMES } from '~/composables/useCssQuestEngine'
import { BOX_MODEL_LEVELS } from '~/composables/useBoxModelGame'

definePageMeta({ layout: false })

const game = CSS_QUEST_GAMES.find((g) => g.id === 'box-model')!

useHead({
  title: 'BoxQuest — Гра з блокової моделі CSS | kostyl.dev',
  meta: [
    {
      name: 'description',
      content:
        'Інтерактивна CSS-гра на 18 рівнів: padding, border, border-radius, margin, box-sizing: border-box, margin collapse, display, overflow, visibility, min-height та outline.',
    },
  ],
})
</script>

<template>
  <CssQuestGame
    :game="game"
    :levels="BOX_MODEL_LEVELS"
    victory-title="Архітектор блокової моделі!"
    victory-description="Ви приборкали padding, border, margin, пастку content-box, колапс марджинів, display-типи, overflow та фокусний outline без стрибків макета."
  />
</template>
