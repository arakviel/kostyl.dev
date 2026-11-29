<script setup lang="ts">
import { HTML_QUEST_GAMES } from '~/composables/useHtmlQuestEngine'
import { HTML_TABLES_LEVELS } from '~/composables/useHtmlTablesGame'

definePageMeta({ layout: false })
const game = HTML_QUEST_GAMES.find((g) => g.id === 'tables')!

useHead({ title: 'TableLink Lab — Гра з посилань, медіа, списків і таблиць HTML | kostyl.dev' })
</script>

<template>
  <HtmlQuestGame
    :game="game"
    :levels="HTML_TABLES_LEVELS"
    victory-title="Архітектор даних і медіа!"
    victory-description="Усі 16 рівнів пройдено: безпечні посилання, адаптивні <picture>, вкладені списки, <dl> та таблиці з colspan/rowspan під вашим контролем."
  />
</template>
