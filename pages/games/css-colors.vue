<script setup lang="ts">
import { CSS_QUEST_GAMES } from '~/composables/useCssQuestEngine'
import { COLORS_LEVELS } from '~/composables/useColorsGame'

definePageMeta({ layout: false })

const game = CSS_QUEST_GAMES.find((g) => g.id === 'colors')!

useHead({
  title: 'ColorQuest — Гра з кольорів, градієнтів і фонів CSS | kostyl.dev',
  meta: [
    {
      name: 'description',
      content:
        'Інтерактивна CSS-гра на 12 рівнів: HEX, currentColor, rgba(), hsl(), oklch(), opacity vs rgba, linear/radial/conic-gradient, background-size, множинні фони та темна тема на CSS-змінних.',
    },
  ],
})
</script>

<template>
  <CssQuestGame
    :game="game"
    :levels="COLORS_LEVELS"
    victory-title="Майстер кольору та фонів!"
    victory-description="Ви пройшли всі 12 рівнів: від HEX, currentColor, HSL та OKLCH до пастки opacity, трьох видів градієнтів, множинних фонів і темної теми на CSS-змінних."
  />
</template>
