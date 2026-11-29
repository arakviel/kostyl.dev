<script setup lang="ts">
import { CSS_QUEST_GAMES } from '~/composables/useCssQuestEngine'
import { MODERN_CSS_LEVELS } from '~/composables/useModernCssGame'

definePageMeta({ layout: false })

const game = CSS_QUEST_GAMES.find((g) => g.id === 'modern')!

useHead({
  title: 'ModernCSS Arena — Гра із сучасного CSS (Nesting, :has, @layer) | kostyl.dev',
  meta: [
    {
      name: 'description',
      content:
        'Інтерактивна CSS-гра на 18 рівнів із сучасного CSS 2024–2026: нативний Nesting, :has(), :where(), @layer, @scope, color-mix(), light-dark(), @property та @starting-style.',
    },
  ],
})
</script>

<template>
  <CssQuestGame
    :game="game"
    :levels="MODERN_CSS_LEVELS"
    victory-title="Піонер сучасного CSS!"
    victory-description="Ви опанували всі 18 сучасних можливостей CSS без препроцесорів: Nesting, :has(), @layer, @scope, color-mix(), light-dark() та @property."
  />
</template>
