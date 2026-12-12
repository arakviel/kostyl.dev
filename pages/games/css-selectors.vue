<script setup lang="ts">
import { CSS_QUEST_GAMES } from '~/composables/useCssQuestEngine'
import { SELECTORS_LEVELS } from '~/composables/useSelectorsGame'

definePageMeta({ layout: false })

const game = CSS_QUEST_GAMES.find((g) => g.id === 'selectors')!

useHead({
  title: 'SelectorQuest — Гра з CSS-селекторів та специфічності | kostyl.dev',
  meta: [
    {
      name: 'description',
      content:
        'Інтерактивна CSS-гра на 20 рівнів: класи, атрибути, комбінатори (>, +, ~), :nth-child, :not(), :is(), псевдоелементи ::before/::after/::first-letter та дуелі специфічності без !important.',
    },
  ],
})
</script>

<template>
  <CssQuestGame
    :game="game"
    :levels="SELECTORS_LEVELS"
    victory-title="Снайпер CSS-селекторів!"
    victory-description="Ви опанували класи, атрибути, комбінатори, псевдокласи, псевдоелементи, наслідування та виграли дуелі специфічності без жодного !important."
  />
</template>
