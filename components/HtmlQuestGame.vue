<script setup lang="ts">
import { computed, ref } from 'vue'
import QuestShell from './quest/QuestShell.vue'
import type { QuestGameMeta } from '~/composables/useCssQuestEngine'
import {
  HTML_STAGE_BASE,
  SEO_PREVIEW_CSS,
  buildDomTreeText,
  buildSeoPreviewHtml,
  highlightHtml,
  type HtmlQuestLevel,
} from '~/composables/useHtmlQuestEngine'
import { useQuestSession } from '~/composables/useQuestSession'

const props = defineProps<{
  game: QuestGameMeta
  levels: HtmlQuestLevel[]
  victoryTitle: string
  victoryDescription: string
}>()

const preview = ref<HTMLIFrameElement | null>(null)
const showDomTree = ref(false)
const domTree = ref('')

function render(full: boolean) {
  const level = session.level as HtmlQuestLevel
  const doc = preview.value?.contentDocument
  if (!doc) return

  if (full || doc.documentElement?.dataset.level !== String(level.id)) {
    const css = level.previewMode === 'seo' ? SEO_PREVIEW_CSS : `${HTML_STAGE_BASE}\n${level.stageCss ?? ''}`
    doc.open()
    // base target=_blank без allow-popups: посилання й форми прев'ю нікуди не переходять,
    // а нативна валідація форм працює
    doc.write(`<!DOCTYPE html>
<html lang="uk" data-level="${level.id}"><head><meta charset="UTF-8" /><base target="_blank" /><style id="hq-stage-css">${css}</style></head><body></body></html>`)
    doc.close()
  }

  const html = session.showSolution ? level.solution : session.code
  doc.body.innerHTML = level.previewMode === 'seo' ? buildSeoPreviewHtml(html) : html
  domTree.value = buildDomTreeText(doc)
}

function onFrameLoad() {
  if (!preview.value?.contentDocument?.getElementById('hq-stage-css')) session.refresh(true)
}

function check() {
  if (session.showSolution) return null
  return (session.level as HtmlQuestLevel).check({
    rawHtml: session.code,
    doc: preview.value?.contentDocument ?? null,
    parsedDoc: new DOMParser().parseFromString(session.code, 'text/html'),
  })
}

const session = useQuestSession<HtmlQuestLevel>({
  game: props.game,
  levels: props.levels,
  render,
  check,
  previewDoc: () => preview.value?.contentDocument ?? null,
})

const level = computed(() => session.level as HtmlQuestLevel)
const highlighted = computed(() => highlightHtml(session.code))
</script>

<template>
  <QuestShell
    :game="game"
    :levels="levels"
    :session="session"
    :highlighted="highlighted"
    file-name="index.html"
    placeholder="Пишіть HTML тут…"
    checks-title="Перевірка DOM"
    :victory-title="victoryTitle"
    :victory-description="victoryDescription"
  >
    <template #toolbar>
      <button
        v-if="level.previewMode !== 'seo'"
        type="button"
        class="q-btn"
        :class="{ active: showDomTree }"
        :aria-pressed="showDomTree"
        @click="showDomTree = !showDomTree"
      >
        <UIcon name="i-lucide-list-tree" /> Дерево DOM
      </button>
    </template>

    <template #stage>
      <div class="q-frame">
        <div v-if="session.showSolution" class="q-ref-banner">Це еталон. Поверніться на «Ваш результат», щоб продовжити.</div>
        <div class="q-frame-body">
          <iframe ref="preview" :title="`Прев'ю ${game.name}`" sandbox="allow-same-origin allow-forms" @load="onFrameLoad" />
        </div>
        <pre v-if="showDomTree && level.previewMode !== 'seo'" class="q-dom">{{ domTree }}</pre>
      </div>
    </template>
  </QuestShell>
</template>
