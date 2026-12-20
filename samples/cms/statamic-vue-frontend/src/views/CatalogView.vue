<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import {
  fetchCoursesGraphQL,
  fetchCoursesRest,
  resolveAssetUrl,
  type CourseSummary,
  type FetchMetrics,
} from '../api/statamic'

const courses = ref<CourseSummary[]>([])
const loading = ref(true)
const error = ref<string | null>(null)
const apiMode = ref<'REST' | 'GraphQL'>('REST')
const selectedLevel = ref<'all' | 'intermediate' | 'advanced'>('all')
const searchQuery = ref('')
const metrics = ref<FetchMetrics | null>(null)
const restBytes = ref<number | null>(null)
const gqlBytes = ref<number | null>(null)

async function loadCourses(mode: 'REST' | 'GraphQL') {
  apiMode.value = mode
  loading.value = true
  error.value = null
  try {
    const res = mode === 'REST' ? await fetchCoursesRest() : await fetchCoursesGraphQL()
    courses.value = res.courses
    metrics.value = res.metrics
    if (mode === 'REST') restBytes.value = res.metrics.bytes
    if (mode === 'GraphQL') gqlBytes.value = res.metrics.bytes
  } catch (e: any) {
    error.value = e?.message || 'Помилка завантаження API'
  } finally {
    loading.value = false
  }
}

const filteredCourses = computed(() => {
  return courses.value.filter((c) => {
    const lvl = typeof c.level === 'string' ? c.level : c.level?.value
    if (selectedLevel.value !== 'all' && lvl !== selectedLevel.value) return false
    if (searchQuery.value.trim()) {
      const q = searchQuery.value.trim().toLowerCase()
      return c.title.toLowerCase().includes(q) || c.summary.toLowerCase().includes(q)
    }
    return true
  })
})

onMounted(async () => {
  // Fetch both once so we can compare REST vs GraphQL payload sizes live!
  const gql = await fetchCoursesGraphQL()
  gqlBytes.value = gql.metrics.bytes
  await loadCourses('REST')
})
</script>

<template>
  <section class="hero">
    <div class="wrap">
      <div class="hero-top">
        <div>
          <span class="pill">Headless Vue 3.5 + Vite + Statamic 6 API</span>
          <h1>Каталог курсів ІТ-Академії</h1>
          <p class="lead">
            Окремий SPA-застосунок, що забирає дані зі Statamic 6 через REST Content API або GraphQL.
          </p>
        </div>

        <div v-if="metrics" class="api-panel">
          <div class="api-panel-head">
            <span class="dot-ok"></span>
            <strong>{{ metrics.mode }} HTTP {{ metrics.status }}</strong>
            <span class="ms">{{ metrics.latencyMs }} мс</span>
          </div>
          <code class="endpoint">{{ metrics.endpoint }}</code>
          <div class="bytes-row">
            <span>Payload: <strong>{{ (metrics.bytes / 1024).toFixed(1) }} КБ</strong></span>
            <span v-if="restBytes && gqlBytes" class="saving">
              GraphQL легший на {{ Math.round((1 - gqlBytes / restBytes) * 100) }}% ({{ (gqlBytes / 1024).toFixed(1) }} vs {{ (restBytes / 1024).toFixed(1) }} КБ)
            </span>
          </div>
        </div>
      </div>

      <div class="toolbar">
        <div class="mode-switch">
          <button :class="{ active: apiMode === 'REST' }" @click="loadCourses('REST')">REST Content API</button>
          <button :class="{ active: apiMode === 'GraphQL' }" @click="loadCourses('GraphQL')">GraphQL API</button>
        </div>

        <div class="filters">
          <button :class="{ active: selectedLevel === 'all' }" @click="selectedLevel = 'all'">Усі рівні</button>
          <button :class="{ active: selectedLevel === 'intermediate' }" @click="selectedLevel = 'intermediate'">Середній (3 курс)</button>
          <button :class="{ active: selectedLevel === 'advanced' }" @click="selectedLevel = 'advanced'">Просунутий (4 курс)</button>
        </div>

        <input v-model="searchQuery" type="search" class="search" placeholder="Фільтр по назві курсу..." />
      </div>
    </div>
  </section>

  <section class="wrap main-sec">
    <div v-if="loading" class="state">Завантаження даних зі Statamic 6...</div>
    <div v-else-if="error" class="state err">{{ error }}</div>

    <div v-else class="grid">
      <article v-for="course in filteredCourses" :key="course.id" class="card">
        <img
          v-if="course.cover_image?.url"
          :src="resolveAssetUrl(course.cover_image.url)"
          :alt="course.title"
        />
        <div class="card-body">
          <div class="tags">
            <span v-for="cat in course.categories || []" :key="cat.slug" class="tag">{{ cat.title }}</span>
          </div>
          <h3>
            <RouterLink :to="`/course/${course.slug}`">{{ course.title }}</RouterLink>
          </h3>
          <p>{{ course.summary }}</p>
          <div class="card-foot">
            <span>{{ course.credits }} кредити ECTS</span>
            <span :class="course.is_free ? 'free' : 'paid'">
              {{ course.is_free ? 'Безкоштовно' : `${course.price_uah} грн` }}
            </span>
          </div>
        </div>
      </article>
    </div>
  </section>
</template>

<style scoped>
.hero { background: linear-gradient(180deg, #f8fafc, #fff); border-bottom: 1px solid #e2e8f0; padding: 34px 0 24px; }
.hero-top { display: flex; justify-content: space-between; align-items: flex-start; gap: 24px; }
.pill { display: inline-block; background: #ecfdf5; color: #047857; border: 1px solid #a7f3d0; font-size: 12px; font-weight: 700; padding: 4px 12px; border-radius: 999px; margin-bottom: 10px; }
h1 { margin: 0 0 8px; font-size: 32px; color: #0f172a; letter-spacing: -0.025em; }
.lead { margin: 0; font-size: 15.5px; color: #475569; max-width: 580px; }

.api-panel { background: #0f172a; color: #e2e8f0; border-radius: 14px; padding: 14px 18px; min-width: 390px; border: 1px solid #334155; }
.api-panel-head { display: flex; align-items: center; gap: 8px; font-size: 13px; margin-bottom: 6px; }
.dot-ok { width: 9px; height: 9px; border-radius: 50%; background: #22c55e; }
.ms { margin-left: auto; color: #86efac; font-family: ui-monospace, monospace; font-weight: 700; }
.endpoint { display: block; font-size: 11.5px; color: #7dd3fc; background: #1e293b; padding: 6px 9px; border-radius: 7px; margin-bottom: 8px; word-break: break-all; }
.bytes-row { display: flex; flex-direction: column; gap: 3px; font-size: 12px; color: #cbd5e1; }
.saving { color: #fcd34d; font-weight: 600; }

.toolbar { display: flex; flex-wrap: wrap; align-items: center; gap: 12px; margin-top: 22px; }
.mode-switch, .filters { display: flex; gap: 6px; }
.mode-switch button, .filters button {
  padding: 7px 14px; border-radius: 999px; border: 1px solid #cbd5e1; background: #fff;
  font-size: 13px; font-weight: 600; color: #334155; cursor: pointer;
}
.mode-switch button.active { background: #0f172a; color: #fff; border-color: #0f172a; }
.filters button.active { background: #2563eb; color: #fff; border-color: #2563eb; }
.search { margin-left: auto; padding: 8px 14px; border: 1px solid #cbd5e1; border-radius: 10px; font-size: 13.5px; width: 240px; }

.main-sec { padding: 28px 24px 48px; }
.grid { display: grid; grid-template-columns: repeat(3, minmax(0, 1fr)); gap: 22px; }
.card { border: 1px solid #e2e8f0; border-radius: 16px; overflow: hidden; background: #fff; display: flex; flex-direction: column; box-shadow: 0 2px 8px rgba(15, 23, 42, .04); }
.card img { width: 100%; height: 175px; object-fit: cover; display: block; }
.card-body { padding: 18px 20px; display: flex; flex-direction: column; flex: 1; }
.tags { display: flex; gap: 6px; flex-wrap: wrap; margin-bottom: 8px; }
.tag { font-size: 11.5px; font-weight: 700; color: #2563eb; background: #eff6ff; padding: 2px 9px; border-radius: 999px; }
.card h3 { margin: 0 0 8px; font-size: 18px; line-height: 1.3; color: #0f172a; }
.card h3 a:hover { color: #2563eb; }
.card p { margin: 0 0 14px; font-size: 14px; color: #475569; flex: 1; }
.card-foot { display: flex; justify-content: space-between; padding-top: 12px; border-top: 1px solid #f1f5f9; font-size: 13px; font-weight: 600; color: #475569; }
.free { color: #16a34a; }
.paid { color: #d97706; }
.state { padding: 48px; text-align: center; color: #475569; font-weight: 600; }
.state.err { color: #dc2626; }
</style>
