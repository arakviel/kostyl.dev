<script setup lang="ts">
import { HTML_QUEST_GAMES } from '~/composables/useHtmlQuestEngine'
import { HTML_MARKUP_LEVELS } from '~/composables/useHtmlMarkupGame'

definePageMeta({ layout: false })
const game = HTML_QUEST_GAMES.find((g) => g.id === 'markup')!

useHead({ title: 'MarkupForge — Гра зі структури та форматування HTML5 | kostyl.dev' })
</script>

<template>
  <HtmlQuestGame
    :game="game"
    :levels="HTML_MARKUP_LEVELS"
    victory-title="Майстер HTML-розмітки!"
    victory-description="Ви пройшли всі 16 рівнів MarkupForge: від базової ієрархії заголовків і семантичного форматування до HTML-сутностей і валідного скелета HTML5."
  />
</template>
