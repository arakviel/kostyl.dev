<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { RouterLink, useRoute } from 'vue-router'
import { fetchCourseBySlug, type CourseDetail, type FetchMetrics } from '../api/statamic'
import BardRenderer from '../components/BardRenderer.vue'

const route = useRoute()
const course = ref<CourseDetail | null>(null)
const metrics = ref<FetchMetrics | null>(null)
const loading = ref(true)

onMounted(async () => {
  const slug = String(route.params.slug || 'modern-cms')
  const res = await fetchCourseBySlug(slug)
  course.value = res.course
  metrics.value = res.metrics
  loading.value = false
})
</script>

<template>
  <div v-if="loading" class="wrap pad">Завантаження курсу...</div>
  <template v-else-if="course">
    <section class="hero">
      <div class="wrap">
        <RouterLink to="/" class="back">← Повернутися до каталогу курсів</RouterLink>
        <div class="meta-row">
          <span class="pill">Vue &lt;component :is="..."&gt; · Bard Sets</span>
          <span v-if="metrics" class="api-pill">
            GET {{ metrics.endpoint }} · {{ metrics.latencyMs }} мс
          </span>
        </div>
        <h1>{{ course.title }}</h1>
        <p class="lead">{{ course.summary }}</p>
      </div>
    </section>

    <section class="wrap content-col">
      <BardRenderer :blocks="course.content || []" />
    </section>
  </template>
</template>

<style scoped>
.pad { padding: 48px 24px; }
.hero { background: linear-gradient(180deg, #f8fafc, #fff); border-bottom: 1px solid #e2e8f0; padding: 30px 0 28px; }
.back { display: inline-block; font-size: 13.5px; font-weight: 600; color: #2563eb; margin-bottom: 14px; }
.meta-row { display: flex; gap: 10px; flex-wrap: wrap; align-items: center; margin-bottom: 10px; }
.pill { background: #eff6ff; color: #2563eb; border: 1px solid #bfdbfe; font-size: 12px; font-weight: 700; padding: 4px 12px; border-radius: 999px; }
.api-pill { background: #0f172a; color: #86efac; font-family: ui-monospace, monospace; font-size: 11.5px; padding: 4px 11px; border-radius: 999px; }
h1 { margin: 0 0 10px; font-size: 32px; color: #0f172a; }
.lead { margin: 0; max-width: 720px; font-size: 16px; color: #475569; }
.content-col { max-width: 820px; padding: 30px 24px 56px; }
</style>
