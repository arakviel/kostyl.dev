<script setup lang="ts">
import { CSS_QUEST_GAMES } from '~/composables/useCssQuestEngine'
import { FLEXBOX_LEVELS } from '~/composables/useFlexboxGame'

definePageMeta({ layout: false })

const game = CSS_QUEST_GAMES.find((g) => g.id === 'flexbox')!

useHead({
  title: 'FlexBots — Гра з CSS Flexbox (роботи на платформах) | kostyl.dev',
  meta: [
    {
      name: 'description',
      content:
        'Інтерактивна CSS-гра на 20 рівнів у форматі Flexbox Froggy: посадіть роботів на зарядні станції через justify-content, align-items, flex-direction, flex-wrap, gap, order, flex-grow та align-self.',
    },
  ],
})
</script>

<template>
  <CssQuestGame
    :game="game"
    :levels="FLEXBOX_LEVELS"
    victory-title="Командир ангара FlexBots!"
    victory-description="Усі 20 місій виконано: ви бездоганно керуєте головною й поперечною осями, переносами, порядком, flex-grow та індивідуальним вирівнюванням роботів."
  />
</template>
