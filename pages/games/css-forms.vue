<script setup lang="ts">
import { CSS_QUEST_GAMES } from '~/composables/useCssQuestEngine'
import { FORMS_A11Y_LEVELS } from '~/composables/useFormsA11yGame'

definePageMeta({ layout: false })

const game = CSS_QUEST_GAMES.find((g) => g.id === 'forms')!

useHead({
  title: 'FormClinic — Клініка CSS-форм та доступності (A11y) | kostyl.dev',
  meta: [
    {
      name: 'description',
      content:
        'Інтерактивна CSS-гра на 18 кейсів із форм та доступності: :focus-visible, touch target 44px, accent-color, :valid/:invalid, :focus-within, sr-only, forced-colors та WCAG.',
    },
  ],
})
</script>

<template>
  <CssQuestGame
    :game="game"
    :levels="FORMS_A11Y_LEVELS"
    victory-title="Головний лікар A11y та Форм!"
    victory-description="Усі 18 пацієнтів вилікувано: ваші форми зручні для миші, пальців, клавіатури та скрінрідерів за стандартами WCAG."
  />
</template>
