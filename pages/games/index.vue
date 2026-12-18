<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import '~/assets/css/apple-games.css'
import { CSS_QUEST_GAMES } from '~/composables/useCssQuestEngine'
import { HTML_QUEST_GAMES } from '~/composables/useHtmlQuestEngine'
import { useGameTheme } from '~/composables/useGameTheme'
import { useGameSound } from '~/composables/useGameSound'

const { gameTheme, toggleGameTheme } = useGameTheme()
const { isMuted, toggleMute } = useGameSound()

useHead({
  title: 'Інтерактивні ігри з HTML та CSS | kostyl.dev',
  meta: [
    {
      name: 'description',
      content:
        'Каталог із 18 інтерактивних ігор (316 рівнів) для вивчення HTML5 та сучасного CSS прямо у браузері.',
    },
  ],
})

const filter = ref<'all' | 'html' | 'css'>('all')
const progressMap = ref<Record<string, number>>({})

const allGames = computed(() => [
  ...HTML_QUEST_GAMES.map((g) => ({ ...g, track: 'HTML' as const })),
  ...CSS_QUEST_GAMES.map((g) => ({ ...g, track: 'CSS' as const })),
])

const visibleGames = computed(() => {
  if (filter.value === 'html') return allGames.value.filter((g) => g.track === 'HTML')
  if (filter.value === 'css') return allGames.value.filter((g) => g.track === 'CSS')
  return allGames.value
})

const totalLevelsAll = computed(() =>
  allGames.value.reduce((acc, g) => acc + g.totalLevels, 0),
)

const totalCompletedAll = computed(() =>
  allGames.value.reduce((acc, g) => acc + (progressMap.value[g.id] ?? 0), 0),
)

const totalPercent = computed(() =>
  totalLevelsAll.value > 0
    ? Math.round((totalCompletedAll.value / totalLevelsAll.value) * 100)
    : 0,
)

onMounted(() => {
  const map: Record<string, number> = {}
  for (const g of allGames.value) {
    try {
      const raw = window.localStorage.getItem(g.storageKey)
      const parsed = raw ? JSON.parse(raw) : null
      map[g.id] = Array.isArray(parsed?.completedIds) ? parsed.completedIds.length : 0
    } catch {
      map[g.id] = 0
    }
  }
  progressMap.value = map
})
</script>

<template>
  <div class="hub-page ag-shell" :data-color-theme="gameTheme">
    <div class="hub-wrap">
      <div class="hub-top-actions">
        <NuxtLink to="/html-css/intro-html-structure" class="hub-back ag-pressable">
          <UIcon name="i-lucide-arrow-left" /> До курсу HTML &amp; CSS
        </NuxtLink>
        <div class="hub-controls">
          <button
            type="button"
            class="ag-icon-btn ag-pressable"
            :title="isMuted ? 'Увімкнути звук в іграх' : 'Вимкнути звук в іграх'"
            :aria-label="isMuted ? 'Увімкнути звук в іграх' : 'Вимкнути звук в іграх'"
            @click="toggleMute"
          >
            <UIcon :name="isMuted ? 'i-lucide-volume-x' : 'i-lucide-volume-2'" />
          </button>
          <button
            type="button"
            class="ag-icon-btn ag-pressable"
            :title="gameTheme === 'dark' ? 'Світла тема' : 'Темна тема'"
            :aria-label="gameTheme === 'dark' ? 'Світла тема' : 'Темна тема'"
            @click="toggleGameTheme"
          >
            <UIcon :name="gameTheme === 'dark' ? 'i-lucide-sun' : 'i-lucide-moon'" />
          </button>
        </div>
      </div>

      <header class="hub-hero">
        <div class="hub-eyebrow">ІНТЕРАКТИВНА ПРАКТИКА · KOSTYL.DEV</div>
        <h1 class="ag-display-title">Каталог HTML &amp; CSS ігор</h1>
        <p>
          {{ allGames.length }} тематичних тренажерів та <strong>{{ totalLevelsAll }} рівнів</strong> із миттєвою перевіркою коду, підсвіткою синтаксису та збереженням прогресу.
        </p>

        <div class="hub-total-card">
          <div class="hub-total-top">
            <span>Загальний прогрес</span>
            <strong>{{ totalCompletedAll }} / {{ totalLevelsAll }} рівнів ({{ totalPercent }}%)</strong>
          </div>
          <div class="hub-bar">
            <div class="hub-bar-fill" :style="{ width: `${totalPercent}%` }" />
          </div>
        </div>

        <div class="hub-tabs" role="tablist" aria-label="Фільтр ігор">
          <button
            type="button"
            role="tab"
            :aria-selected="filter === 'all'"
            class="ag-pressable"
            :class="{ active: filter === 'all' }"
            @click="filter = 'all'"
          >
            Усі ігри ({{ allGames.length }})
          </button>
          <button
            type="button"
            role="tab"
            :aria-selected="filter === 'html'"
            class="ag-pressable"
            :class="{ active: filter === 'html' }"
            @click="filter = 'html'"
          >
            HTML5 ({{ HTML_QUEST_GAMES.length }})
          </button>
          <button
            type="button"
            role="tab"
            :aria-selected="filter === 'css'"
            class="ag-pressable"
            :class="{ active: filter === 'css' }"
            @click="filter = 'css'"
          >
            CSS ({{ CSS_QUEST_GAMES.length }})
          </button>
        </div>
      </header>

      <div class="hub-grid">
        <NuxtLink
          v-for="g in visibleGames"
          :key="g.id"
          :to="g.route"
          prefetch-on="interaction"
          class="hub-card ag-pressable"
          :style="{ '--card-accent': g.accent }"
        >
          <div class="hub-card-top">
            <span class="hub-mark" :style="{ background: g.accent }"><UIcon :name="g.icon" /></span>
            <span class="hub-track" :data-track="g.track">{{ g.track }}</span>
          </div>
          <h2>{{ g.name }}</h2>
          <p>{{ g.subtitle }}</p>
          <div class="hub-card-foot">
            <div class="hub-mini-bar">
              <div
                class="hub-mini-fill"
                :style="{
                  width: `${Math.round(((progressMap[g.id] ?? 0) / g.totalLevels) * 100)}%`,
                  background: g.accent,
                }"
              />
            </div>
            <span class="hub-stat">
              {{ progressMap[g.id] ?? 0 }} / {{ g.totalLevels }} рівнів
            </span>
          </div>
        </NuxtLink>
      </div>
    </div>
  </div>
</template>

<style scoped>
.hub-page {
  min-height: 100vh;
  background:
    radial-gradient(840px circle at 50% -12%, color-mix(in srgb, #007aff 10%, transparent), transparent 60%),
    var(--ag-bg);
}

.hub-wrap {
  max-width: 1120px;
  margin: 0 auto;
  padding: 24px 24px 80px;
}

.hub-top-actions {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 24px;
}

.hub-back {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  padding: 7px 12px;
  border-radius: 10px;
  font-size: 0.86rem;
  font-weight: 500;
  color: var(--ag-text-2);
  text-decoration: none;
  background: var(--ag-surface);
  border: 1px solid var(--ag-border);
  box-shadow: var(--ag-shadow-sm);
}

.hub-back:hover {
  color: var(--ag-text);
  border-color: var(--ag-border-strong);
}

.hub-controls {
  display: flex;
  gap: 8px;
}

.hub-hero {
  text-align: center;
  max-width: 680px;
  margin: 0 auto 40px;
}

.hub-eyebrow {
  font-family: var(--ag-font-mono);
  font-size: 0.74rem;
  font-weight: 700;
  letter-spacing: 0.09em;
  color: var(--ag-tint);
  margin-bottom: 10px;
}

.hub-hero h1 {
  margin: 0 0 12px;
  font-weight: 700;
  letter-spacing: -0.025em;
  font-size: clamp(2rem, 4.2vw, 2.85rem);
  color: var(--ag-text);
}

.hub-hero p {
  margin: 0 0 24px;
  font-size: 1.02rem;
  color: var(--ag-text-2);
  line-height: 1.55;
}

.hub-total-card {
  padding: 16px 20px;
  border-radius: 16px;
  border: 1px solid var(--ag-border);
  background: var(--ag-chrome);
  backdrop-filter: blur(20px) saturate(180%);
  -webkit-backdrop-filter: blur(20px) saturate(180%);
  box-shadow: var(--ag-shadow-sm);
  margin-bottom: 22px;
}

.hub-total-top {
  display: flex;
  justify-content: space-between;
  font-size: 0.86rem;
  color: var(--ag-text-2);
  margin-bottom: 10px;
  font-variant-numeric: tabular-nums;
}

.hub-total-top strong {
  color: var(--ag-text);
}

.hub-bar {
  height: 7px;
  border-radius: 999px;
  background: var(--ag-border);
  overflow: hidden;
}

.hub-bar-fill {
  height: 100%;
  border-radius: 999px;
  background: var(--ag-tint);
  transition: width 360ms var(--ag-spring);
}

.hub-tabs {
  display: inline-flex;
  gap: 4px;
  padding: 4px;
  border-radius: 12px;
  background: var(--ag-surface-2);
  border: 1px solid var(--ag-border);
}

.hub-tabs button {
  border: none;
  background: transparent;
  padding: 7px 16px;
  border-radius: 8px;
  font-weight: 600;
  font-size: 0.86rem;
  cursor: pointer;
  color: var(--ag-text-2);
}

.hub-tabs button.active {
  background: var(--ag-surface);
  color: var(--ag-text);
  box-shadow: var(--ag-shadow-sm);
}

.hub-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(268px, 1fr));
  gap: 16px;
}

.hub-card {
  display: flex;
  flex-direction: column;
  padding: 20px;
  border-radius: 18px;
  border: 1px solid var(--ag-border);
  background:
    radial-gradient(240px circle at 100% 0%, color-mix(in srgb, var(--card-accent, #007aff) 9%, transparent), transparent 70%),
    var(--ag-surface);
  text-decoration: none;
  color: var(--ag-text);
  box-shadow: var(--ag-shadow-sm);
}

.hub-card:active {
  transform: scale(0.98);
}

@media (hover: hover) {
  .hub-card:hover:not(:active) {
    transform: translateY(-2px);
  }
}

.hub-card:hover {
  border-color: color-mix(in srgb, var(--card-accent, #007aff) 42%, var(--ag-border));
  box-shadow: var(--ag-shadow-md);
}

.hub-card-top {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 14px;
}

.hub-mark {
  width: 38px;
  height: 38px;
  border-radius: 10px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  color: #ffffff;
  font-size: 20px;
  box-shadow: 0 4px 12px color-mix(in srgb, var(--card-accent, #007aff) 35%, transparent);
}

.hub-track {
  font-family: var(--ag-font-mono);
  font-size: 0.68rem;
  font-weight: 700;
  letter-spacing: 0.04em;
  padding: 3px 9px;
  border-radius: 999px;
  background: color-mix(in srgb, #007aff 12%, transparent);
  color: color-mix(in oklab, #007aff 75%, var(--ag-text));
}

.hub-track[data-track='HTML'] {
  background: color-mix(in srgb, #ea580c 13%, transparent);
  color: #ea580c;
}

.hub-card h2 {
  margin: 0 0 6px;
  font-size: 1.08rem;
  font-weight: 700;
  letter-spacing: -0.015em;
  color: var(--ag-text);
}

.hub-card p {
  margin: 0 0 18px;
  font-size: 0.86rem;
  color: var(--ag-text-2);
  line-height: 1.5;
  flex: 1;
}

.hub-card-foot {
  display: flex;
  flex-direction: column;
  gap: 7px;
}

.hub-mini-bar {
  height: 5px;
  border-radius: 999px;
  background: var(--ag-border);
  overflow: hidden;
}

.hub-mini-fill {
  height: 100%;
  border-radius: 999px;
  transition: width 320ms var(--ag-spring);
}

.hub-stat {
  font-family: var(--ag-font-mono);
  font-size: 0.74rem;
  color: var(--ag-text-3);
  font-variant-numeric: tabular-nums;
}
</style>
