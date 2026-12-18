<script setup lang="ts">
// Перевизначення компонента Docus. На GitHub Pages немає `/raw/*.md`: їх генерацію
// вимкнено через ліміт 1 ГБ, тому markdown беремо з репозиторію на GitHub.
// Пунктів MCP тут немає: статичний хостинг не має сервера `/mcp`.
import { useClipboard } from '@vueuse/core'
import { kebabCase } from 'scule'

const route = useRoute()
const toast = useToast()
const { github } = useAppConfig().docus as { github: { owner: string, repo: string, branch: string } }

const { copy, copied } = useClipboard()
const { t } = useDocusI18n()

// Сторінку вже завантажив [...slug].vue під цим ключем
const { data: page } = useNuxtData<{ stem: string, extension: string }>(kebabCase(route.path))

const markdownLink = computed(() => {
  // У dev віддаємо локальну версію, разом із незакоміченими правками
  if (import.meta.dev || !page.value) {
    return `${window?.location?.origin}/raw${route.path}.md`
  }
  const file = `content/${page.value.stem}.${page.value.extension}`
  return `https://raw.githubusercontent.com/${github.owner}/${github.repo}/${github.branch}/${encodeURI(file)}`
})

const prompt = computed(() => encodeURIComponent(`Read ${markdownLink.value} so I can ask questions about it.`))

const items = computed(() => [
  {
    label: t('docs.copy.link'),
    icon: 'i-lucide-link',
    onSelect() {
      copy(markdownLink.value)
    },
  },
  {
    label: t('docs.copy.view'),
    icon: 'i-simple-icons:markdown',
    target: '_blank',
    to: markdownLink.value,
  },
  {
    label: t('docs.copy.gpt'),
    icon: 'i-simple-icons:openai',
    target: '_blank',
    to: `https://chatgpt.com/?hints=search&q=${prompt.value}`,
  },
  {
    label: t('docs.copy.claude'),
    icon: 'i-simple-icons:anthropic',
    target: '_blank',
    to: `https://claude.ai/new?q=${prompt.value}`,
  },
])

async function copyPage() {
  try {
    await copy(await $fetch<string>(markdownLink.value, { responseType: 'text' }))
  }
  catch {
    toast.add({
      title: 'Не вдалося скопіювати сторінку',
      icon: 'i-lucide-circle-alert',
      color: 'error',
    })
  }
}
</script>

<template>
  <UFieldGroup size="sm">
    <UButton
      :label="t('docs.copy.page')"
      :icon="copied ? 'i-lucide-check' : 'i-lucide-copy'"
      color="neutral"
      variant="soft"
      :ui="{
        leadingIcon: 'text-neutral size-3.5',
      }"
      @click="copyPage"
    />

    <UDropdownMenu
      size="sm"
      :items="items"
      :content="{
        align: 'end',
        side: 'bottom',
        sideOffset: 8,
      }"
    >
      <UButton
        icon="i-lucide-chevron-down"
        color="neutral"
        variant="soft"
        :aria-label="t('docs.copy.more')"
        class="border-l border-muted"
      />
    </UDropdownMenu>
  </UFieldGroup>
</template>
