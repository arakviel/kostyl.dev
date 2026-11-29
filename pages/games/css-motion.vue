<script setup lang="ts">
import { CSS_QUEST_GAMES } from '~/composables/useCssQuestEngine'
import { MOTION_LEVELS } from '~/composables/useMotionGame'

definePageMeta({ layout: false })

const game = CSS_QUEST_GAMES.find((g) => g.id === 'motion')!

useHead({
  title: 'MotionStudio — Гра з CSS-анімацій, transform та transition | kostyl.dev',
  meta: [
    {
      name: 'description',
      content:
        'Інтерактивна CSS-гра на 18 рівнів: translate, rotate, scale, skew, 3D perspective, transition, cubic-bezier, @keyframes, steps(), will-change та prefers-reduced-motion.',
    },
  ],
})
</script>

<template>
  <CssQuestGame
    :game="game"
    :levels="MOTION_LEVELS"
    victory-title="Режисер CSS-анімацій!"
    victory-description="Усі 18 сцен MotionStudio змонтовано: ви керуєте GPU-трансформаціями, пружними кривими Безьє, @keyframes та доступним рухом."
  />
</template>
