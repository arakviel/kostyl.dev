<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { CSS_QUEST_GAMES } from '~/composables/useCssQuestEngine'
import { HTML_QUEST_GAMES } from '~/composables/useHtmlQuestEngine'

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
  <div class="hub-wrap">
    <div class="hub-hero">
      <div class="hub-eyebrow">ІНТЕРАКТИВНА ПРАКТИКА · KOSTYL.DEV</div>
      <h1>Каталог HTML &amp; CSS ігор</h1>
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

      <div class="hub-tabs">
        <button type="button" :class="{ active: filter === 'all' }" @click="filter = 'all'">
          Усі ігри ({{ allGames.length }})
        </button>
        <button type="button" :class="{ active: filter === 'html' }" @click="filter = 'html'">
          HTML5 ({{ HTML_QUEST_GAMES.length }})
        </button>
        <button type="button" :class="{ active: filter === 'css' }" @click="filter = 'css'">
          CSS ({{ CSS_QUEST_GAMES.length }})
        </button>
      </div>
    </div>

    <div class="hub-grid">
      <NuxtLink
        v-for="g in visibleGames"
        :key="g.id"
        :to="g.route"
        prefetch-on="interaction"
        class="hub-card"
        :style="{ '--card-accent': g.accent }"
      >
        <div class="hub-card-top">
          <span class="hub-mark" :style="{ background: g.accent }">{{ g.mark }}</span>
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
</template>

<style scoped>
.hub-wrap {
  max-width: 1120px;
  margin: 0 auto;
  padding: 40px 24px 72px;
}
.hub-hero {
  text-align: center;
  max-width: 680px;
  margin: 0 auto 36px;
}
.hub-eyebrow {
  font-family: ui-monospace, monospace;
  font-size: 0.76rem;
  font-weight: 700;
  letter-spacing: 0.1em;
  color: #3b82f6;
  margin-bottom: 10px;
}
.hub-hero h1 {
  margin: 0 0 12px;
  font-size: clamp(1.9rem, 4vw, 2.7rem);
  font-weight: 800;
  letter-spacing: -0.02em;
}
.hub-hero p {
  margin: 0 0 22px;
  font-size: 1.02rem;
  opacity: 0.82;
  line-height: 1.6;
}
.hub-total-card {
  padding: 14px 18px;
  border-radius: 12px;
  border: 1px solid rgba(148, 163, 184, 0.25);
  background: rgba(148, 163, 184, 0.06);
  margin-bottom: 22px;
}
.hub-total-top {
  display: flex;
  justify-content: space-between;
  font-size: 0.85rem;
  margin-bottom: 8px;
}
.hub-bar {
  height: 8px;
  border-radius: 99px;
  background: rgba(148, 163, 184, 0.22);
  overflow: hidden;
}
.hub-bar-fill {
  height: 100%;
  background: linear-gradient(90deg, #ea580c, #3b82f6, #10b981);
  transition: width 0.3s ease;
}
.hub-tabs {
  display: inline-flex;
  gap: 8px;
  padding: 4px;
  border-radius: 10px;
  background: rgba(148, 163, 184, 0.12);
}
.hub-tabs button {
  border: none;
  background: transparent;
  padding: 7px 16px;
  border-radius: 7px;
  font-weight: 600;
  font-size: 0.88rem;
  cursor: pointer;
  color: inherit;
  opacity: 0.75;
}
.hub-tabs button.active {
  background: #2563eb;
  color: #ffffff;
  opacity: 1;
}

.hub-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(265px, 1fr));
  gap: 16px;
}
.hub-card {
  display: flex;
  flex-direction: column;
  padding: 20px;
  border-radius: 14px;
  border: 1px solid rgba(148, 163, 184, 0.25);
  background: rgba(148, 163, 184, 0.04);
  text-decoration: none;
  color: inherit;
  transition: transform 0.15s ease, border-color 0.15s ease, box-shadow 0.15s ease;
}
.hub-card:hover {
  transform: translateY(-2px);
  border-color: var(--card-accent, #3b82f6);
  box-shadow: 0 12px 30px rgba(0, 0, 0, 0.08);
}
.hub-card-top {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 12px;
}
.hub-mark {
  width: 36px;
  height: 36px;
  border-radius: 8px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  color: #ffffff;
  font-weight: 800;
  font-size: 0.95rem;
}
.hub-track {
  font-family: ui-monospace, monospace;
  font-size: 0.7rem;
  font-weight: 800;
  padding: 3px 8px;
  border-radius: 99px;
  background: rgba(59, 130, 246, 0.14);
  color: #3b82f6;
}
.hub-track[data-track='HTML'] {
  background: rgba(234, 88, 12, 0.14);
  color: #ea580c;
}
.hub-card h2 {
  margin: 0 0 6px;
  font-size: 1.1rem;
  font-weight: 700;
}
.hub-card p {
  margin: 0 0 16px;
  font-size: 0.86rem;
  opacity: 0.75;
  line-height: 1.5;
  flex: 1;
}
.hub-card-foot {
  display: flex;
  flex-direction: column;
  gap: 6px;
}
.hub-mini-bar {
  height: 5px;
  border-radius: 99px;
  background: rgba(148, 163, 184, 0.2);
  overflow: hidden;
}
.hub-mini-fill {
  height: 100%;
  transition: width 0.3s ease;
}
.hub-stat {
  font-family: ui-monospace, monospace;
  font-size: 0.75rem;
  opacity: 0.7;
}
</style>
