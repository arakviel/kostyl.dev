<script setup lang="ts">
import { CSS_QUEST_GAMES } from '~/composables/useCssQuestEngine'
import { RESPONSIVE_LEVELS } from '~/composables/useResponsiveGame'

definePageMeta({ layout: false })

const game = CSS_QUEST_GAMES.find((g) => g.id === 'responsive')!

useHead({
  title: 'ResponsiveLab — Гра з адаптивного CSS (@media, @container) | kostyl.dev',
  meta: [
    {
      name: 'description',
      content:
        'Інтерактивна CSS-гра на 18 рівнів із пресетами пристроїв: Mobile-first @media, range-синтаксис, object-fit, @container queries, pointer: coarse та адаптивні сітки.',
    },
  ],
})
</script>

<template>
  <CssQuestGame
    :game="game"
    :levels="RESPONSIVE_LEVELS"
    victory-title="Інженер адаптивних інтерфейсів!"
    victory-description="Усі 18 випробувань на 375px, 640px і 860px пройдено: ваші макети бездоганно працюють на будь-якому екрані та всередині будь-якого контейнера."
  />
</template>
