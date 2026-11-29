<script setup lang="ts">
import { HTML_QUEST_GAMES } from '~/composables/useHtmlQuestEngine'
import { HTML_FORMS_LEVELS } from '~/composables/useHtmlFormsGame'

definePageMeta({ layout: false })
const game = HTML_QUEST_GAMES.find((g) => g.id === 'html-forms')!

useHead({ title: 'FormBuilder — Гра з HTML-форм та нативної валідації | kostyl.dev' })
</script>

<template>
  <HtmlQuestGame
    :game="game"
    :levels="HTML_FORMS_LEVELS"
    victory-title="Інженер HTML-форм!"
    victory-description="Усі 16 рівнів FormBuilder пройдено: ви будуєте доступні форми з нативною валідацією, datalist, fieldset та регулярними виразами без жодного рядка JS."
  />
</template>
