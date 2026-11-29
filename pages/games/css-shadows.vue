<script setup lang="ts">
import { CSS_QUEST_GAMES } from '~/composables/useCssQuestEngine'
import { SHADOWS_LEVELS } from '~/composables/useShadowsGame'

definePageMeta({ layout: false })

const game = CSS_QUEST_GAMES.find((g) => g.id === 'shadows')!

useHead({
  title: 'ShadowLab — Гра з тіней, фільтрів і Glassmorphism | kostyl.dev',
  meta: [
    {
      name: 'description',
      content:
        'Інтерактивна CSS-гра на 18 рівнів зі шторкою порівняння (як CSSBattle): box-shadow, inset, багатошарові тіні, text-shadow, filter, drop-shadow та backdrop-filter.',
    },
  ],
})
</script>

<template>
  <CssQuestGame
    :game="game"
    :levels="SHADOWS_LEVELS"
    victory-title="Майстер світла й тіні!"
    victory-description="Ви пройшли всі 18 рівнів ShadowLab: від м’яких і бруталістських тіней до неоморфізму, контурного drop-shadow та скляного Glassmorphism."
  />
</template>
