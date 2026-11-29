<script setup lang="ts">
import { HTML_QUEST_GAMES } from '~/composables/useHtmlQuestEngine'
import { HTML_SEMANTIC_LEVELS } from '~/composables/useHtmlSemanticGame'

definePageMeta({ layout: false })
const game = HTML_QUEST_GAMES.find((g) => g.id === 'semantic')!

useHead({ title: 'SemanticRescue — Реанімація Div-супу та мультимедіа HTML5 | kostyl.dev' })
</script>

<template>
  <HtmlQuestGame
    :game="game"
    :levels="HTML_SEMANTIC_LEVELS"
    victory-title="Рятівник семантики HTML5!"
    victory-description="Жодного зайвого div: ви опанували landmarks, <details>/<dialog>, <time>, <video>/<track>, безпечний <iframe> та інлайн <svg>."
  />
</template>
