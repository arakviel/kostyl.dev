<script setup lang="ts">
import { CSS_QUEST_GAMES } from '~/composables/useCssQuestEngine'
import { GRID_LEVELS } from '~/composables/useGridGame'

definePageMeta({ layout: false })

const game = CSS_QUEST_GAMES.find((g) => g.id === 'grid')!

useHead({
  title: 'GridCity — 2D-гра з CSS Grid | kostyl.dev',
  meta: [
    {
      name: 'description',
      content:
        'Інтерактивна 2D-гра на 20 рівнів із CSS Grid: grid-template-columns/rows, repeat, fr, gap, span, grid-template-areas, minmax, auto-fit, dense та Holy Grail.',
    },
  ],
})
</script>

<template>
  <CssQuestGame
    :game="game"
    :levels="GRID_LEVELS"
    victory-title="Головний архітектор GridCity!"
    victory-description="Ви збудували всі 20 кварталів: від базових колонок і span до адаптивного auto-fit, grid-template-areas, накладання шарів і Holy Grail."
  />
</template>
