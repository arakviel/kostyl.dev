<script setup lang="ts">
import { CSS_QUEST_GAMES } from '~/composables/useCssQuestEngine'
import { TYPOGRAPHY_LEVELS } from '~/composables/useTypographyGame'

definePageMeta({ layout: false })

const game = CSS_QUEST_GAMES.find((g) => g.id === 'typography')!

useHead({
  title: 'TypoQuest — Гра з CSS-типографіки | kostyl.dev',
  meta: [
    {
      name: 'description',
      content:
        'Інтерактивна CSS-гра на 16 рівнів: font-family, rem vs em, line-height, ch, small-caps, word-spacing, text-decoration, ellipsis, -webkit-line-clamp, CSS-змінні та clamp().',
    },
  ],
})
</script>

<template>
  <CssQuestGame
    :game="game"
    :levels="TYPOGRAPHY_LEVELS"
    victory-title="Майстер CSS-типографіки!"
    victory-description="Ви пройшли всі 12 рівнів: від стеків шрифтів та боротьби з каскадом em до мікротипографіки, -webkit-line-clamp, CSS-змінних і плавного clamp()."
  />
</template>
