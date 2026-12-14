<script setup lang="ts">
// Замінює AppSearch теми Docus (5.15). Тема на кожній сторінці тягнула всю базу статей
// (десятки МБ і сотні МБ пам'яті), щоб зібрати пошуковий індекс, навіть якщо пошук не відкривали.
// Тут індекс (SQLite FTS5) будується лише після відкриття пошуку, а поки це триває, видно стан.
import type { ContentNavigationItem } from '@nuxt/content'

const props = defineProps<{
  navigation?: ContentNavigationItem[]
}>()

const { forced: forcedColorMode } = useDocusColorMode()
const { search, status, init } = useSearchCollection('docs', { immediate: false, ignoredTags: ['style'] })
const { open } = useContentSearch()

// База статей не вміщається в localStorage, а @nuxt/content 3.17.0 після невдалого запису
// лишає там новий checksum поряд зі старою копією бази (nuxt/content#3957). Прибираємо обидва
// ключі, щоб відвідувач не отримав застарілий пошук; повторне завантаження покриває HTTP-кеш.
if (import.meta.client) {
  localStorage.removeItem('content_checksum_docs')
  localStorage.removeItem('content_collection_docs')
}

watch(open, (value) => {
  if (value && (status.value === 'idle' || status.value === 'error')) {
    init().catch(error => console.error('Не вдалося побудувати пошуковий індекс', error))
  }
})

const term = ref('')
const sections = computed(() => props.navigation
  ?.filter(item => item.children?.length)
  .map(item => ({
    label: item.title,
    icon: item.icon as string | undefined,
    to: item.children![0]!.path,
  })),
)
// Коли щось набрано, лишаємо тільки розділи з такою назвою на початку («C#», «Java»):
// нечіткий збіг теми ставив випадкові розділи над результатами
const links = computed(() => {
  const query = term.value.trim().toLowerCase()
  return query ? sections.value?.filter(item => item.label.toLowerCase().startsWith(query)) : sections.value
})
</script>

<template>
  <LazyUContentSearch
    v-model:search-term="term"
    :search="search"
    :search-status="status"
    :links="links"
    :navigation="navigation"
    :color-mode="!forcedColorMode"
    :loading="status === 'loading'"
  >
    <template v-if="status === 'loading' || status === 'error'" #empty>
      <p class="px-4 py-6 text-center text-sm text-muted">
        {{ status === 'loading'
          ? 'Готую пошук: завантажуються статті. Перший раз це може тривати кілька десятків секунд.'
          : 'Не вдалося завантажити пошук. Закрийте це вікно й відкрийте ще раз.' }}
      </p>
    </template>
  </LazyUContentSearch>
</template>
