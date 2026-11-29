<script setup lang="ts">
import { HTML_QUEST_GAMES } from '~/composables/useHtmlQuestEngine'
import { HTML_SEO_LEVELS } from '~/composables/useHtmlSeoGame'

definePageMeta({ layout: false })
const game = HTML_QUEST_GAMES.find((g) => g.id === 'seo')!

useHead({ title: 'SeoBot Lab — Симулятор Google, Open Graph та JSON-LD | kostyl.dev' })
</script>

<template>
  <HtmlQuestGame
    :game="game"
    :levels="HTML_SEO_LEVELS"
    victory-title="Гуру технічного SEO та Schema.org!"
    victory-description="Усі 14 рівнів SeoBot Lab пройдено: ваші сторінки ідеально виглядають у Google, Telegram, X та підтримують Microdata й JSON-LD."
  />
</template>
