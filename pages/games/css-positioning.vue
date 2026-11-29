<script setup lang="ts">
import { CSS_QUEST_GAMES } from '~/composables/useCssQuestEngine'
import { POSITIONING_LEVELS } from '~/composables/usePositioningGame'

definePageMeta({ layout: false })

const game = CSS_QUEST_GAMES.find((g) => g.id === 'positioning')!

useHead({
  title: 'PosDetective — Детектив CSS-позиціонування та z-index | kostyl.dev',
  meta: [
    {
      name: 'description',
      content:
        'Інтерактивна CSS-гра на 18 справ-розслідувань: relative, absolute, fixed, sticky, inset, баги overflow+sticky, z-index, Stacking Context та isolation: isolate.',
    },
  ],
})
</script>

<template>
  <CssQuestGame
    :game="game"
    :levels="POSITIONING_LEVELS"
    victory-title="Шеф-детектив CSS-позиціонування!"
    victory-description="Усі 18 справ закрито: жоден утікач-бейдж, зламаний sticky чи пастка Stacking Context більше не зможуть вас зупинити."
  />
</template>
