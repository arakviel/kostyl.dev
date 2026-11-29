<script setup lang="ts">
import { ref, computed, watch, onMounted, onBeforeUnmount, nextTick } from 'vue'
import '~/assets/css/apple-games.css'
import { CSS_QUEST_GAMES, type CheckCriterion, type QuestGameMeta } from '~/composables/useCssQuestEngine'
import {
  HTML_QUEST_GAMES,
  HTML_STAGE_BASE,
  SEO_PREVIEW_CSS,
  buildDomTreeText,
  buildSeoPreviewHtml,
  highlightHtml,
  type HtmlQuestLevel,
} from '~/composables/useHtmlQuestEngine'
import { useGameSound } from '~/composables/useGameSound'
import { useGameTheme } from '~/composables/useGameTheme'

const { isMuted, toggleMute, playCriterionTick, playLevelComplete } = useGameSound()
const { gameTheme, toggleGameTheme } = useGameTheme()

const mainRef = ref<HTMLElement | null>(null)
const splitPercent = ref(46)
const isDraggingSplit = ref(false)
let prevPassedCount = 0

function startSplitDrag(e: PointerEvent) {
  const container = mainRef.value
  if (!container) return
  e.preventDefault()
  const target = e.currentTarget as HTMLElement | null
  target?.setPointerCapture?.(e.pointerId)
  isDraggingSplit.value = true

  const onMove = (ev: PointerEvent) => {
    const rect = container.getBoundingClientRect()
    if (rect.width <= 0) return
    const pct = ((ev.clientX - rect.left) / rect.width) * 100
    splitPercent.value = Math.max(28, Math.min(68, Math.round(pct * 10) / 10))
  }

  const onUp = (ev: PointerEvent) => {
    isDraggingSplit.value = false
    try {
      target?.releasePointerCapture?.(ev.pointerId)
    } catch {
      /* ignore */
    }
    window.removeEventListener('pointermove', onMove)
    window.removeEventListener('pointerup', onUp)
    window.removeEventListener('pointercancel', onUp)
  }

  window.addEventListener('pointermove', onMove)
  window.addEventListener('pointerup', onUp)
  window.addEventListener('pointercancel', onUp)
}

function resetSplit() {
  splitPercent.value = 46
}

const props = defineProps<{
  game: QuestGameMeta
  levels: HtmlQuestLevel[]
  victoryTitle: string
  victoryDescription: string
}>()

const currentIdx = ref(0)
const userCodes = ref<Record<number, string>>({})
const completedIds = ref<number[]>([])
const revealedHints = ref(0)
const showSolutionMode = ref(false)
const showDomTree = ref(false)
const showVictoryModal = ref(false)
const showLevelDrawer = ref(false)
const showGameSwitcher = ref(false)
const allGamesProgress = ref<Record<string, number>>({})
const domTreeText = ref('')

const previewIframe = ref<HTMLIFrameElement | null>(null)
const criteria = ref<CheckCriterion[]>([])

const level = computed(() => props.levels[currentIdx.value])

const currentCode = computed({
  get() {
    return userCodes.value[level.value.id] ?? level.value.initialCode
  },
  set(val: string) {
    userCodes.value[level.value.id] = val
    saveProgress()
  },
})

const allPassed = computed(
  () => criteria.value.length > 0 && criteria.value.every((c) => c.passed),
)
const isCurrentCompleted = computed(() => completedIds.value.includes(level.value.id))
const progressPercent = computed(() =>
  Math.round((completedIds.value.length / props.levels.length) * 100),
)
const lineCount = computed(() => Math.max(5, currentCode.value.split('\n').length))
const highlightedCode = computed(() => highlightHtml(currentCode.value))

function renderPreview() {
  const iframe = previewIframe.value
  const doc = iframe?.contentDocument
  if (!doc) return

  const activeHtml = showSolutionMode.value ? level.value.solution : currentCode.value

  doc.open()
  if (level.value.previewMode === 'seo') {
    doc.write(`<!DOCTYPE html>
<html lang="uk"><head><meta charset="UTF-8" /><style id="hq-stage-css">${SEO_PREVIEW_CSS}</style></head>
<body>${buildSeoPreviewHtml(activeHtml)}</body></html>`)
  } else {
    doc.write(`<!DOCTYPE html>
<html lang="uk"><head><meta charset="UTF-8" /><style id="hq-stage-css">${HTML_STAGE_BASE}\n${level.value.stageCss ?? ''}</style></head>
<body>${activeHtml}</body></html>`)
  }
  doc.close()

  nextTick(() => {
    domTreeText.value = buildDomTreeText(doc)
    runCheck()
  })
}

function updatePreviewBodyOnly() {
  const iframe = previewIframe.value
  const doc = iframe?.contentDocument
  if (!doc || !doc.body || !doc.getElementById('hq-stage-css')) {
    renderPreview()
    return
  }

  const activeHtml = showSolutionMode.value ? level.value.solution : currentCode.value
  doc.body.innerHTML = level.value.previewMode === 'seo'
    ? buildSeoPreviewHtml(activeHtml)
    : activeHtml

  domTreeText.value = buildDomTreeText(doc)
  runCheck()
}

function runCheck() {
  if (showSolutionMode.value) return
  const doc = previewIframe.value?.contentDocument ?? null
  const parsedDoc =
    typeof DOMParser !== 'undefined'
      ? new DOMParser().parseFromString(currentCode.value, 'text/html')
      : null

  const results = level.value.check({
    rawHtml: currentCode.value,
    doc,
    parsedDoc,
  })
  criteria.value = results

  const passedCount = results.filter((r) => r.passed).length
  const nowAllPassed = results.length > 0 && passedCount === results.length

  if (nowAllPassed) {
    if (!completedIds.value.includes(level.value.id)) {
      completedIds.value = [...completedIds.value, level.value.id]
      saveProgress()
      refreshAllGamesProgress()
      playLevelComplete()
    } else if (passedCount > prevPassedCount) {
      playCriterionTick()
    }
  } else if (passedCount > prevPassedCount) {
    playCriterionTick()
  }
  prevPassedCount = passedCount
}

function goToLevel(index: number) {
  if (index < 0 || index >= props.levels.length) return
  prevPassedCount = 0
  currentIdx.value = index
  revealedHints.value = 0
  showSolutionMode.value = false
  showLevelDrawer.value = false
  saveProgress()
  nextTick(() => renderPreview())
}

function nextLevel() {
  if (currentIdx.value < props.levels.length - 1) goToLevel(currentIdx.value + 1)
  else showVictoryModal.value = true
}

function prevLevel() {
  if (currentIdx.value > 0) goToLevel(currentIdx.value - 1)
}

function revealNextHint() {
  if (revealedHints.value < level.value.hints.length) revealedHints.value++
}

function applySolution() {
  currentCode.value = level.value.solution
  showSolutionMode.value = false
  nextTick(() => renderPreview())
}

function resetLevelCode() {
  currentCode.value = level.value.initialCode
  showSolutionMode.value = false
  nextTick(() => renderPreview())
}

function resetAllProgress() {
  completedIds.value = []
  userCodes.value = {}
  showVictoryModal.value = false
  goToLevel(0)
  if (typeof window !== 'undefined') window.localStorage.removeItem(props.game.storageKey)
  refreshAllGamesProgress()
}

function handleEditorKeydown(e: KeyboardEvent) {
  if (e.key === 'Tab') {
    e.preventDefault()
    const target = e.target as HTMLTextAreaElement
    const start = target.selectionStart
    const end = target.selectionEnd
    currentCode.value = currentCode.value.slice(0, start) + '  ' + currentCode.value.slice(end)
    nextTick(() => {
      target.selectionStart = target.selectionEnd = start + 2
    })
  }
}

function handleGlobalKeydown(e: KeyboardEvent) {
  if ((e.metaKey || e.ctrlKey) && e.key === 'Enter' && allPassed.value && !showVictoryModal.value) {
    e.preventDefault()
    nextLevel()
  }
}

function saveProgress() {
  if (typeof window === 'undefined') return
  try {
    window.localStorage.setItem(
      props.game.storageKey,
      JSON.stringify({
        currentIdx: currentIdx.value,
        completedIds: completedIds.value,
        userCodes: userCodes.value,
      }),
    )
  } catch {}
}

function loadProgress() {
  if (typeof window === 'undefined') return
  try {
    const raw = window.localStorage.getItem(props.game.storageKey)
    if (!raw) return
    const data = JSON.parse(raw)
    if (Array.isArray(data.completedIds)) completedIds.value = data.completedIds
    if (data.userCodes && typeof data.userCodes === 'object') userCodes.value = data.userCodes
    if (typeof data.currentIdx === 'number' && data.currentIdx >= 0 && data.currentIdx < props.levels.length) {
      currentIdx.value = data.currentIdx
    }
  } catch {}
}

function refreshAllGamesProgress() {
  if (typeof window === 'undefined') return
  const map: Record<string, number> = {}
  for (const g of [...HTML_QUEST_GAMES, ...CSS_QUEST_GAMES]) {
    try {
      const raw = window.localStorage.getItem(g.storageKey)
      const parsed = raw ? JSON.parse(raw) : null
      map[g.id] = Array.isArray(parsed?.completedIds) ? parsed.completedIds.length : 0
    } catch {
      map[g.id] = 0
    }
  }
  allGamesProgress.value = map
}

let codeDebounceTimer: ReturnType<typeof setTimeout> | null = null

watch(currentCode, () => {
  if (showSolutionMode.value) showSolutionMode.value = false
  if (codeDebounceTimer) clearTimeout(codeDebounceTimer)
  codeDebounceTimer = setTimeout(() => {
    codeDebounceTimer = null
    updatePreviewBodyOnly()
  }, 150)
})

watch(showSolutionMode, () => updatePreviewBodyOnly())

onMounted(() => {
  document.documentElement.classList.add('tq-game-page')
  window.addEventListener('keydown', handleGlobalKeydown)
  loadProgress()
  refreshAllGamesProgress()
  nextTick(() => renderPreview())
})

onBeforeUnmount(() => {
  if (codeDebounceTimer) clearTimeout(codeDebounceTimer)
  document.documentElement.classList.remove('tq-game-page')
  window.removeEventListener('keydown', handleGlobalKeydown)
})
</script>

<template>
  <div
    class="hq-root ag-shell"
    :data-theme="game.id"
    :data-color-theme="gameTheme"
    :style="{ '--hq-accent': game.accent, '--ag-tint': game.accent }"
  >
    <header class="hq-header ag-glass-bar">
      <div class="hq-header-left">
        <NuxtLink :to="game.lessonRoute" class="hq-back-link">← До лекції</NuxtLink>
        <div class="hq-divider" />
        <div class="hq-switcher-wrap">
          <button
            type="button"
            class="hq-brand-btn"
            @click="showGameSwitcher = !showGameSwitcher; showLevelDrawer = false"
          >
            <span class="hq-brand-mark">{{ game.mark }}</span>
            <span class="hq-brand-name">{{ game.name }}</span>
            <span class="hq-brand-sub">{{ game.subtitle }}</span>
            <span class="hq-chevron">▾</span>
          </button>

          <div v-if="showGameSwitcher" class="hq-switcher-menu ag-popover" @click.stop>
            <div class="hq-sw-top">
              <span>HTML-ігри</span>
              <NuxtLink to="/games" class="hq-all-link" @click="showGameSwitcher = false">
                Усі 18 ігор →
              </NuxtLink>
            </div>
            <NuxtLink
              v-for="g in HTML_QUEST_GAMES"
              :key="g.id"
              :to="g.route"
              prefetch-on="interaction"
              class="hq-sw-item"
              :class="{ active: g.id === game.id }"
              @click="showGameSwitcher = false"
            >
              <span class="hq-sw-mark" :style="{ background: g.accent }">{{ g.mark }}</span>
              <span class="hq-sw-info">
                <span class="hq-sw-name">{{ g.name }}</span>
                <span class="hq-sw-sub">{{ g.subtitle }}</span>
              </span>
              <span class="hq-sw-prog">{{ allGamesProgress[g.id] ?? 0 }}/{{ g.totalLevels }}</span>
            </NuxtLink>
          </div>
        </div>
      </div>

      <div class="hq-header-center">
        <button type="button" class="hq-nav-btn" :disabled="currentIdx === 0" @click="prevLevel">‹</button>
        <button type="button" class="hq-level-pill" @click="showLevelDrawer = !showLevelDrawer; showGameSwitcher = false">
          <span class="hq-level-num">Рівень {{ level.id }} / {{ levels.length }}</span>
          <span class="hq-level-sep">·</span>
          <span class="hq-level-name">{{ level.title }}</span>
          <span class="hq-chevron">▾</span>
        </button>
        <button type="button" class="hq-nav-btn" :disabled="currentIdx === levels.length - 1" @click="goToLevel(currentIdx + 1)">›</button>
      </div>

      <div class="hq-header-right">
        <div class="hq-progress-wrap">
          <span class="hq-progress-text">{{ completedIds.length }}/{{ levels.length }}</span>
          <div class="hq-progress-bar">
            <div class="hq-progress-fill" :style="{ width: `${progressPercent}%` }" />
          </div>
        </div>
        <button
          type="button"
          class="ag-icon-btn ag-pressable"
          :class="{ 'is-active': !isMuted }"
          :title="isMuted ? 'Увімкнути звук' : 'Вимкнути звук'"
          :aria-label="isMuted ? 'Увімкнути звук' : 'Вимкнути звук'"
          @click="toggleMute"
        >
          {{ isMuted ? '🔇' : '🔊' }}
        </button>
        <button
          type="button"
          class="ag-icon-btn ag-pressable"
          :title="gameTheme === 'dark' ? 'Світла тема' : 'Темна тема'"
          :aria-label="gameTheme === 'dark' ? 'Світла тема' : 'Темна тема'"
          @click="toggleGameTheme"
        >
          {{ gameTheme === 'dark' ? '☀️' : '🌙' }}
        </button>
      </div>
    </header>

    <div v-if="showGameSwitcher" class="hq-click-away" @click="showGameSwitcher = false" />

    <div v-if="showLevelDrawer" class="hq-drawer-backdrop" @click="showLevelDrawer = false">
      <div class="hq-drawer ag-popover ag-popover-center" @click.stop>
        <div class="hq-drawer-head">
          <h3>Карта рівнів — {{ game.name }}</h3>
          <button type="button" class="hq-reset-all" @click="resetAllProgress">Скинути прогрес</button>
        </div>
        <div class="hq-level-grid">
          <button
            v-for="(lvl, idx) in levels"
            :key="lvl.id"
            type="button"
            class="hq-level-card"
            :class="{ active: idx === currentIdx, done: completedIds.includes(lvl.id) }"
            @click="goToLevel(idx)"
          >
            <div class="hq-lc-top">
              <span>{{ lvl.id }}</span>
              <span v-if="completedIds.includes(lvl.id)" class="hq-lc-check">✓</span>
            </div>
            <div class="hq-lc-title">{{ lvl.title }}</div>
            <div class="hq-lc-cat">{{ lvl.category }}</div>
          </button>
        </div>
      </div>
    </div>

    <main ref="mainRef" class="hq-main" :class="{ 'is-dragging-split': isDraggingSplit }">
      <section class="hq-left" :style="{ width: `${splitPercent}%`, flexBasis: `${splitPercent}%` }">
        <div class="hq-left-scroll">
          <div class="hq-meta-row">
            <span class="hq-badge-cat">{{ level.category }}</span>
            <span class="hq-badge-diff">{{ level.difficulty }}</span>
            <span v-if="isCurrentCompleted" class="hq-badge-done">✓ Пройдено</span>
          </div>

          <h1 class="hq-title">{{ level.id }}. {{ level.title }}</h1>
          <p class="hq-story">{{ level.story }}</p>

          <div class="hq-task-box">
            <div class="hq-task-label">Завдання</div>
            <p class="hq-task-text">{{ level.task }}</p>
          </div>

          <div class="hq-editor-card">
            <div class="hq-editor-bar">
              <span class="hq-editor-file">index.html</span>
              <div class="hq-editor-actions">
                <button type="button" class="hq-mini-btn" @click="resetLevelCode">Скинути</button>
                <button
                  v-if="revealedHints < level.hints.length"
                  type="button"
                  class="hq-mini-btn hq-hint-btn"
                  @click="revealNextHint"
                >
                  Підказка ({{ revealedHints }}/{{ level.hints.length }})
                </button>
                <button v-else type="button" class="hq-mini-btn hq-sol-btn" @click="applySolution">
                  Вставити рішення
                </button>
              </div>
            </div>

            <div class="hq-editor-body">
              <div class="hq-code-row">
                <div class="hq-gutter" aria-hidden="true">
                  <span v-for="n in lineCount" :key="n" class="hq-ln">{{ n }}</span>
                </div>
                <div class="hq-editor-stack">
                  <pre class="hq-highlight" aria-hidden="true" v-html="highlightedCode" />
                  <textarea
                    v-model="currentCode"
                    class="hq-textarea"
                    spellcheck="false"
                    autocomplete="off"
                    autocorrect="off"
                    autocapitalize="off"
                    :rows="Math.max(5, lineCount)"
                    placeholder="Пишіть HTML тут..."
                    @keydown="handleEditorKeydown"
                  />
                </div>
              </div>
            </div>
          </div>

          <div v-if="revealedHints > 0" class="hq-hints-box">
            <div class="hq-hints-title">Підказки</div>
            <ul class="hq-hints-list">
              <li v-for="(h, i) in level.hints.slice(0, revealedHints)" :key="i">{{ h }}</li>
            </ul>
          </div>

          <div class="hq-checks-box">
            <div class="hq-checks-head">
              <span>Перевірка DOM</span>
              <span v-if="allPassed" class="hq-checks-ok">Усе вірно!</span>
            </div>
            <ul class="hq-checks-list">
              <li v-for="(c, i) in criteria" :key="i" :class="{ passed: c.passed }">
                <span class="hq-check-icon">{{ c.passed ? '✓' : '○' }}</span>
                <span>{{ c.label }}</span>
              </li>
            </ul>
          </div>
        </div>

        <div class="hq-left-footer">
          <div class="hq-shortcut-hint">
            <span v-if="allPassed">Готово! Натисніть <code>Ctrl/⌘ + Enter</code></span>
            <span v-else>DOM оновлюється миттєво</span>
          </div>
          <button
            type="button"
            class="hq-next-btn"
            :class="{ ready: allPassed }"
            :disabled="!allPassed"
            @click="nextLevel"
          >
            {{ currentIdx === levels.length - 1 ? 'Завершити квест →' : 'Наступний рівень →' }}
          </button>
        </div>
      </section>

      <div
        class="ag-resizer hq-split-resizer"
        :class="{ 'is-dragging': isDraggingSplit }"
        title="Перетягніть для зміни пропорції (подвійний клік — скинути)"
        @pointerdown="startSplitDrag"
        @dblclick="resetSplit"
      />

      <section class="hq-right">
        <div class="hq-stage-toolbar ag-glass-bar">
          <div class="hq-mode-switch">
            <button type="button" class="hq-mode-btn" :class="{ active: !showSolutionMode }" @click="showSolutionMode = false">
              Ваш результат
            </button>
            <button type="button" class="hq-mode-btn" :class="{ active: showSolutionMode }" @click="showSolutionMode = true">
              Еталон
            </button>
          </div>

          <button
            v-if="level.previewMode !== 'seo'"
            type="button"
            class="hq-dom-btn"
            :class="{ active: showDomTree }"
            @click="showDomTree = !showDomTree"
          >
            {{ showDomTree ? '🌳 DOM-дерево: УВІМК' : '🌳 Дерево DOM' }}
          </button>
        </div>

        <div class="hq-stage-canvas">
          <div class="hq-frame-shell">
            <div v-if="showSolutionMode" class="hq-ref-banner">
              Режим перегляду еталону — перемкніться на «Ваш результат», щоб продовжити
            </div>
            <iframe
              ref="previewIframe"
              class="hq-iframe"
              :class="{ 'hq-iframe-dragging': isDraggingSplit }"
              :title="`Прев'ю ${game.name}`"
              sandbox="allow-same-origin allow-forms"
            />
            <div v-if="showDomTree && level.previewMode !== 'seo'" class="hq-dom-panel">
              <div class="hq-dom-head">Згенероване дерево DOM (body)</div>
              <pre class="hq-dom-code">{{ domTreeText }}</pre>
            </div>
          </div>
        </div>
      </section>
    </main>

    <div v-if="showVictoryModal" class="hq-modal-backdrop" @click="showVictoryModal = false">
      <div class="hq-modal" @click.stop>
        <div class="hq-modal-badge">{{ levels.length }} / {{ levels.length }} рівнів пройдено</div>
        <h2>{{ victoryTitle }}</h2>
        <p>{{ victoryDescription }}</p>
        <div class="hq-modal-actions">
          <NuxtLink :to="game.lessonRoute" class="hq-modal-primary">Повернутися до лекції</NuxtLink>
          <NuxtLink to="/games" class="hq-modal-secondary">Каталог ігор</NuxtLink>
          <button type="button" class="hq-modal-secondary" @click="resetAllProgress">Пройти ще раз</button>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.hq-root {
  position: relative;
  display: flex;
  flex-direction: column;
  height: calc(100dvh - var(--ui-header-height, 64px));
  min-height: 520px;
  width: 100%;
  overflow: hidden;
  background: #14110f;
  color: #f5f2eb;
  font-family: system-ui, -apple-system, 'Segoe UI', Roboto, sans-serif;
}

.hq-header {
  height: 54px;
  flex-shrink: 0;
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0 20px;
  background: #1c1815;
  border-bottom: 1px solid #2e2823;
  gap: 16px;
  position: relative;
  z-index: 45;
}
.hq-header-left, .hq-header-center, .hq-header-right { display: flex; align-items: center; gap: 12px; }
.hq-back-link { color: #a8a29e; text-decoration: none; font-size: 0.85rem; padding: 5px 10px; border-radius: 6px; }
.hq-back-link:hover { color: #fff; background: #292420; }
.hq-divider { width: 1px; height: 20px; background: #2e2823; }

.hq-switcher-wrap { position: relative; }
.hq-brand-btn { display: inline-flex; align-items: center; gap: 8px; background: transparent; border: 1px solid transparent; padding: 4px 8px; border-radius: 8px; color: #f5f2eb; cursor: pointer; }
.hq-brand-btn:hover { background: #26211d; border-color: #3a322c; }
.hq-brand-mark { display: inline-flex; align-items: center; justify-content: center; width: 28px; height: 28px; border-radius: 6px; background: var(--hq-accent, #ea580c); color: #fff; font-family: ui-monospace, monospace; font-weight: 800; font-size: 0.82rem; }
.hq-brand-name { font-weight: 700; font-size: 0.94rem; }
.hq-brand-sub { font-size: 0.78rem; color: #a8a29e; display: none; }
@media (min-width: 1120px) { .hq-brand-sub { display: inline; } }

.hq-click-away { position: fixed; inset: 0; z-index: 42; }
.hq-switcher-menu { position: absolute; top: calc(100% + 8px); left: 0; width: 320px; background: #1c1815; border: 1px solid #352e28; border-radius: 12px; padding: 8px; box-shadow: 0 20px 50px rgba(0,0,0,0.55); z-index: 50; }
.hq-sw-top { display: flex; justify-content: space-between; align-items: center; padding: 6px 10px 8px; font-size: 0.72rem; text-transform: uppercase; letter-spacing: 0.08em; color: #a8a29e; font-weight: 700; }
.hq-all-link { color: #fb923c; text-decoration: none; font-weight: 700; }
.hq-sw-item { display: flex; align-items: center; gap: 10px; padding: 8px 10px; border-radius: 8px; text-decoration: none; color: #e7e5e4; }
.hq-sw-item:hover { background: #292420; }
.hq-sw-item.active { background: #26211d; outline: 1px solid #44403c; }
.hq-sw-mark { width: 28px; height: 28px; border-radius: 6px; display: inline-flex; align-items: center; justify-content: center; color: #fff; font-weight: 800; font-size: 0.78rem; flex-shrink: 0; }
.hq-sw-info { display: flex; flex-direction: column; flex: 1; min-width: 0; }
.hq-sw-name { font-size: 0.85rem; font-weight: 600; }
.hq-sw-sub { font-size: 0.72rem; color: #a8a29e; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
.hq-sw-prog { font-family: ui-monospace, monospace; font-size: 0.74rem; color: #a8a29e; background: #14110f; padding: 2px 6px; border-radius: 5px; }

.hq-nav-btn { width: 30px; height: 30px; border-radius: 6px; border: 1px solid #352e28; background: #26211d; color: #e7e5e4; font-size: 1.1rem; cursor: pointer; }
.hq-nav-btn:disabled { opacity: 0.35; cursor: not-allowed; }
.hq-level-pill { display: inline-flex; align-items: center; gap: 8px; padding: 5px 12px; border-radius: 7px; border: 1px solid #352e28; background: #26211d; color: #f5f2eb; font-size: 0.85rem; cursor: pointer; }
.hq-level-num { color: #fb923c; font-weight: 700; font-family: ui-monospace, monospace; font-size: 0.8rem; }
.hq-level-sep { color: #57534e; }
.hq-level-name { font-weight: 500; max-width: 210px; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
.hq-chevron { color: #a8a29e; font-size: 0.75rem; }

.hq-progress-wrap { display: flex; align-items: center; gap: 8px; }
.hq-progress-text { font-family: ui-monospace, monospace; font-size: 0.78rem; color: #a8a29e; }
.hq-progress-bar { width: 84px; height: 6px; background: #292420; border-radius: 99px; overflow: hidden; }
.hq-progress-fill { height: 100%; background: linear-gradient(90deg, var(--hq-accent, #ea580c), #10b981); transition: width 0.3s ease; }

.hq-drawer-backdrop { position: absolute; inset: 54px 0 0 0; background: rgba(0,0,0,0.55); z-index: 40; display: flex; justify-content: center; align-items: flex-start; padding: 20px; }
.hq-drawer { width: 100%; max-width: 780px; background: #1c1815; border: 1px solid #352e28; border-radius: 14px; padding: 20px; max-height: 75vh; overflow-y: auto; }
.hq-drawer-head { display: flex; justify-content: space-between; align-items: center; margin-bottom: 14px; }
.hq-drawer-head h3 { margin: 0; font-size: 1rem; }
.hq-reset-all { background: transparent; border: 1px solid #44403c; color: #a8a29e; font-size: 0.78rem; padding: 4px 10px; border-radius: 6px; cursor: pointer; }
.hq-level-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(165px, 1fr)); gap: 10px; }
.hq-level-card { text-align: left; padding: 11px; border-radius: 10px; border: 1px solid #2e2823; background: #14110f; color: #e7e5e4; cursor: pointer; }
.hq-level-card.active { border-color: var(--hq-accent, #ea580c); background: #241c17; }
.hq-level-card.done { border-color: rgba(16, 185, 129, 0.45); }
.hq-lc-top { display: flex; justify-content: space-between; font-size: 0.75rem; color: #a8a29e; margin-bottom: 4px; }
.hq-lc-check { color: #10b981; font-weight: 800; }
.hq-lc-title { font-size: 0.84rem; font-weight: 600; margin-bottom: 2px; }
.hq-lc-cat { font-size: 0.72rem; color: #a8a29e; font-family: ui-monospace, monospace; }

.hq-main { flex: 1; display: grid; grid-template-columns: minmax(400px, 47%) 1fr; min-height: 0; }
@media (max-width: 900px) { .hq-main { grid-template-columns: 1fr; grid-template-rows: 1fr 1fr; } }

.hq-left { display: flex; flex-direction: column; min-height: 0; background: #161311; border-right: 1px solid #2e2823; }
.hq-left-scroll { flex: 1; overflow-y: auto; padding: 20px 24px; }
.hq-meta-row { display: flex; flex-wrap: wrap; gap: 8px; margin-bottom: 10px; }
.hq-badge-cat { font-family: ui-monospace, monospace; font-size: 0.74rem; padding: 3px 8px; border-radius: 5px; background: rgba(234, 88, 12, 0.16); color: #fdba74; border: 1px solid rgba(234, 88, 12, 0.35); }
.hq-badge-diff { font-size: 0.74rem; padding: 3px 8px; border-radius: 5px; background: #26211d; color: #a8a29e; border: 1px solid #352e28; }
.hq-badge-done { font-size: 0.74rem; padding: 3px 8px; border-radius: 5px; background: rgba(16, 185, 129, 0.15); color: #34d399; border: 1px solid rgba(16, 185, 129, 0.35); }

.hq-title { margin: 0 0 8px; font-size: 1.45rem; font-weight: 800; color: #faf8f5; }
.hq-story { margin: 0 0 14px; font-size: 0.9rem; line-height: 1.6; color: #d6d3d1; }
.hq-task-box { padding: 12px 14px; border-radius: 8px; background: #201b17; border-left: 3px solid var(--hq-accent, #ea580c); margin-bottom: 14px; }
.hq-task-label { font-size: 0.7rem; font-weight: 700; text-transform: uppercase; letter-spacing: 0.08em; color: #fb923c; margin-bottom: 4px; }
.hq-task-text { margin: 0; font-size: 0.87rem; line-height: 1.55; }

.hq-editor-card { border-radius: 10px; border: 1px solid #352e28; background: #0f0d0c; overflow: hidden; margin-bottom: 14px; }
.hq-editor-bar { display: flex; justify-content: space-between; align-items: center; padding: 8px 12px; background: #1c1815; border-bottom: 1px solid #2e2823; }
.hq-editor-file { font-family: ui-monospace, monospace; font-size: 0.76rem; color: #a8a29e; }
.hq-editor-actions { display: flex; gap: 6px; }
.hq-mini-btn { font-size: 0.74rem; padding: 4px 9px; border-radius: 5px; border: 1px solid #3a322c; background: #26211d; color: #d6d3d1; cursor: pointer; }
.hq-hint-btn { border-color: rgba(245, 158, 11, 0.4); color: #fbbf24; }
.hq-sol-btn { border-color: rgba(16, 185, 129, 0.4); color: #34d399; }

.hq-editor-body { padding: 10px 0; }
.hq-code-row { display: flex; align-items: stretch; }
.hq-gutter { display: flex; flex-direction: column; padding-top: 2px; user-select: none; }
.hq-ln { display: inline-block; width: 36px; text-align: right; padding-right: 12px; color: #57534e; font-size: 0.8rem; font-family: ui-monospace, monospace; line-height: 1.65; }
.hq-editor-stack { flex: 1; display: grid; position: relative; min-width: 0; }
.hq-highlight, .hq-textarea {
  grid-area: 1 / 1;
  margin: 0;
  padding: 2px 14px 2px 0;
  font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace;
  font-size: 0.86rem;
  line-height: 1.65;
  tab-size: 2;
  white-space: pre-wrap;
  word-wrap: break-word;
  overflow-wrap: break-word;
}
.hq-highlight { pointer-events: none; color: #f5f2eb; user-select: none; min-height: calc(5 * 1.65em + 4px); }
.hq-textarea { width: 100%; height: 100%; background: transparent; border: none; outline: none; color: transparent; caret-color: #fb923c; resize: none; overflow: hidden; }
.hq-textarea::placeholder { color: #57534e; }
.hq-textarea::selection { background: rgba(234, 88, 12, 0.28); color: transparent; }

.hq-highlight :deep(.hl-comment) { color: #78716c; font-style: italic; }
.hq-highlight :deep(.hl-tag) { color: #f97316; font-weight: 600; }
.hq-highlight :deep(.hl-attr) { color: #7dd3fc; }
.hq-highlight :deep(.hl-str) { color: #86efac; }
.hq-highlight :deep(.hl-num) { color: #f472b6; }
.hq-highlight :deep(.hl-punct) { color: #a8a29e; }

.hq-hints-box { padding: 12px 14px; border-radius: 8px; background: rgba(245, 158, 11, 0.08); border: 1px solid rgba(245, 158, 11, 0.25); margin-bottom: 14px; }
.hq-hints-title { font-size: 0.72rem; text-transform: uppercase; font-weight: 700; color: #fbbf24; margin-bottom: 6px; }
.hq-hints-list { margin: 0; padding-left: 18px; font-size: 0.84rem; line-height: 1.55; color: #fde68a; }

.hq-checks-box { padding: 12px 14px; border-radius: 8px; background: #1c1815; border: 1px solid #2e2823; }
.hq-checks-head { display: flex; justify-content: space-between; font-size: 0.75rem; text-transform: uppercase; color: #a8a29e; margin-bottom: 8px; }
.hq-checks-ok { color: #34d399; font-weight: 700; }
.hq-checks-list { list-style: none; margin: 0; padding: 0; display: flex; flex-direction: column; gap: 6px; }
.hq-checks-list li { display: flex; gap: 8px; font-size: 0.84rem; color: #a8a29e; }
.hq-checks-list li.passed { color: #d1fae5; }
.hq-check-icon { font-weight: 700; color: #57534e; }
.hq-checks-list li.passed .hq-check-icon { color: #10b981; }

.hq-left-footer { flex-shrink: 0; padding: 14px 24px; background: #1c1815; border-top: 1px solid #2e2823; display: flex; align-items: center; justify-content: space-between; gap: 12px; }
.hq-shortcut-hint { font-size: 0.78rem; color: #a8a29e; }
.hq-shortcut-hint code { background: #292420; padding: 2px 5px; border-radius: 4px; color: #e7e5e4; }
.hq-next-btn { padding: 9px 18px; border-radius: 8px; border: 1px solid #352e28; background: #292420; color: #78716c; font-size: 0.88rem; font-weight: 600; cursor: not-allowed; }
.hq-next-btn.ready { background: #10b981; border-color: #10b981; color: #052e16; cursor: pointer; box-shadow: 0 0 20px rgba(16, 185, 129, 0.35); }

.hq-right { display: flex; flex-direction: column; min-height: 0; background-color: #f4efe8; background-image: radial-gradient(#d6cfc2 1px, transparent 1px); background-size: 18px 18px; }
.hq-stage-toolbar { flex-shrink: 0; min-height: 48px; padding: 8px 18px; background: #faf7f2; border-bottom: 1px solid #e2d9cd; display: flex; align-items: center; justify-content: space-between; gap: 12px; color: #292524; }
.hq-mode-switch { display: inline-flex; background: #e7e0d6; padding: 3px; border-radius: 8px; }
.hq-mode-btn { border: none; background: transparent; color: #57534e; font-size: 0.8rem; font-weight: 600; padding: 5px 12px; border-radius: 6px; cursor: pointer; }
.hq-mode-btn.active { background: #fff; color: #1c1917; box-shadow: 0 1px 3px rgba(0,0,0,0.08); }
.hq-dom-btn { border: 1px solid #d6cfc2; background: #fff; color: #44403c; font-size: 0.78rem; font-weight: 600; padding: 5px 11px; border-radius: 7px; cursor: pointer; }
.hq-dom-btn.active { background: #1c1917; color: #fb923c; border-color: #1c1917; }

.hq-stage-canvas { flex: 1; min-height: 0; overflow: auto; display: flex; justify-content: center; padding: 22px; }
.hq-frame-shell { width: 100%; max-width: 720px; display: flex; flex-direction: column; background: #faf8f5; border-radius: 14px; border: 2px solid #e2d9cd; box-shadow: 0 16px 40px rgba(28, 25, 23, 0.1); overflow: hidden; }
.hq-ref-banner { background: #fef3c7; color: #92400e; font-size: 0.78rem; font-weight: 600; padding: 7px 14px; text-align: center; border-bottom: 1px solid #fde68a; }
.hq-iframe { width: 100%; flex: 1; min-height: 300px; border: none; background: #faf8f5; }

.hq-dom-panel { border-top: 1px solid #cbd5e1; background: #0f172a; color: #e2e8f0; max-height: 180px; overflow: auto; }
.hq-dom-head { padding: 6px 12px; font-size: 0.7rem; text-transform: uppercase; letter-spacing: 0.08em; color: #94a3b8; background: #1e293b; font-weight: 700; }
.hq-dom-code { margin: 0; padding: 10px 12px; font-family: ui-monospace, monospace; font-size: 0.78rem; line-height: 1.5; color: #7dd3fc; }

.hq-modal-backdrop { position: fixed; inset: 0; background: rgba(0,0,0,0.65); display: flex; align-items: center; justify-content: center; z-index: 50; padding: 20px; }
.hq-modal { max-width: 480px; width: 100%; background: #1c1815; border: 1px solid #352e28; border-radius: 16px; padding: 28px; text-align: center; }
.hq-modal-badge { display: inline-block; padding: 4px 12px; border-radius: 99px; background: rgba(16, 185, 129, 0.16); color: #34d399; font-size: 0.78rem; font-weight: 700; margin-bottom: 12px; }
.hq-modal h2 { margin: 0 0 10px; font-size: 1.55rem; }
.hq-modal p { margin: 0 0 22px; font-size: 0.92rem; line-height: 1.6; color: #d6d3d1; }
.hq-modal-actions { display: flex; justify-content: center; gap: 10px; flex-wrap: wrap; }
.hq-modal-primary { padding: 10px 18px; border-radius: 8px; background: var(--hq-accent, #ea580c); color: #fff; font-weight: 700; font-size: 0.88rem; text-decoration: none; }
.hq-modal-secondary { padding: 10px 16px; border-radius: 8px; border: 1px solid #44403c; background: transparent; color: #e7e5e4; font-weight: 600; font-size: 0.88rem; cursor: pointer; text-decoration: none; }

/* Distinct Themes per HTML Game */
.hq-root[data-theme='tables'] .hq-right { background-color: #e6f2fa; }
.hq-root[data-theme='tables'] .hq-frame-shell { border-color: #7dd3fc; }
.hq-root[data-theme='html-forms'] .hq-right { background-color: #f3eefe; }
.hq-root[data-theme='html-forms'] .hq-frame-shell { border-color: #c4b5fd; }
.hq-root[data-theme='semantic'] .hq-right { background-color: #ecfdf5; }
.hq-root[data-theme='semantic'] .hq-frame-shell { border-color: #6ee7b7; }
.hq-root[data-theme='seo'] .hq-right { background-color: #fef9ec; }
.hq-root[data-theme='seo'] .hq-frame-shell { border-color: #fcd34d; }

/* ==========================================================================
   APPLE DESIGN UNIFIED OVERRIDE (Light + Dark + Subtle Game Tint)
   ========================================================================== */
.hq-root.ag-shell {
  background: var(--ag-bg) !important;
  color: var(--ag-text) !important;
  font-family: var(--ag-font-sans) !important;
}

.hq-root.ag-shell .hq-header {
  background: var(--ag-chrome) !important;
  border-bottom: 1px solid var(--ag-border) !important;
  color: var(--ag-text) !important;
  height: 54px;
  padding: 0 16px;
}

.hq-root.ag-shell .hq-header-right {
  display: flex;
  align-items: center;
  gap: 8px;
}

.hq-root.ag-shell .hq-back-link,
.hq-root.ag-shell .hq-brand-btn,
.hq-root.ag-shell .hq-level-pill,
.hq-root.ag-shell .hq-nav-btn,
.hq-root.ag-shell .hq-mini-btn,
.hq-root.ag-shell .hq-mode-btn,
.hq-root.ag-shell .hq-dom-btn,
.hq-root.ag-shell .hq-next-btn {
  transition: transform 110ms ease-out, background-color 140ms ease, border-color 140ms ease, color 140ms ease, box-shadow 150ms ease;
}

.hq-root.ag-shell .hq-back-link:active,
.hq-root.ag-shell .hq-brand-btn:active,
.hq-root.ag-shell .hq-level-pill:active,
.hq-root.ag-shell .hq-nav-btn:active:not(:disabled),
.hq-root.ag-shell .hq-mini-btn:active,
.hq-root.ag-shell .hq-mode-btn:active,
.hq-root.ag-shell .hq-dom-btn:active,
.hq-root.ag-shell .hq-next-btn:active:not(:disabled) {
  transform: scale(0.97);
}

.hq-root.ag-shell .hq-back-link {
  color: var(--ag-text-2) !important;
  padding: 6px 10px;
  border-radius: 9px;
  font-weight: 500;
}

.hq-root.ag-shell .hq-back-link:hover {
  color: var(--ag-text) !important;
  background: var(--ag-surface-2) !important;
}

.hq-root.ag-shell .hq-divider { background: var(--ag-border) !important; }

.hq-root.ag-shell .hq-brand-btn,
.hq-root.ag-shell .hq-nav-btn,
.hq-root.ag-shell .hq-level-pill {
  background: var(--ag-surface) !important;
  border: 1px solid var(--ag-border) !important;
  color: var(--ag-text) !important;
  border-radius: 10px !important;
  box-shadow: var(--ag-shadow-sm);
}

.hq-root.ag-shell .hq-brand-mark {
  background: var(--ag-tint) !important;
  color: #ffffff !important;
  border-radius: 7px !important;
  box-shadow: 0 2px 6px color-mix(in srgb, var(--ag-tint) 35%, transparent);
}

.hq-root.ag-shell .hq-brand-sub,
.hq-root.ag-shell .hq-sw-sub,
.hq-root.ag-shell .hq-sw-prog,
.hq-root.ag-shell .hq-lc-cat {
  color: var(--ag-text-3) !important;
}

.hq-root.ag-shell .hq-level-num {
  color: var(--ag-tint) !important;
  font-weight: 700;
}

.hq-root.ag-shell .hq-progress-text {
  color: var(--ag-text-2) !important;
  font-variant-numeric: tabular-nums;
}

.hq-root.ag-shell .hq-progress-bar { background: var(--ag-border) !important; }
.hq-root.ag-shell .hq-progress-fill { background: var(--ag-tint) !important; transition: width 320ms var(--ag-spring); }

.hq-root.ag-shell .hq-switcher-menu,
.hq-root.ag-shell .hq-drawer,
.hq-root.ag-shell .hq-modal {
  background: var(--ag-popover) !important;
  border: 1px solid var(--ag-border) !important;
  color: var(--ag-text) !important;
  box-shadow: var(--ag-shadow-popover) !important;
  border-radius: 16px !important;
}

.hq-root.ag-shell .hq-sw-top {
  border-bottom: 1px solid var(--ag-border) !important;
  color: var(--ag-text-2) !important;
}

.hq-root.ag-shell .hq-sw-item { color: var(--ag-text) !important; border-radius: 10px !important; }
.hq-root.ag-shell .hq-sw-item:hover { background: color-mix(in srgb, var(--ag-tint) 9%, transparent) !important; }
.hq-root.ag-shell .hq-sw-item.active { background: color-mix(in srgb, var(--ag-tint) 14%, transparent) !important; }

.hq-root.ag-shell .hq-level-card {
  background: var(--ag-surface) !important;
  border: 1px solid var(--ag-border) !important;
  border-radius: 12px !important;
  color: var(--ag-text) !important;
  box-shadow: var(--ag-shadow-sm);
}

.hq-root.ag-shell .hq-level-card.active {
  border-color: var(--ag-tint) !important;
  box-shadow: 0 0 0 2px color-mix(in srgb, var(--ag-tint) 24%, transparent) !important;
}

.hq-root.ag-shell .hq-main {
  display: flex !important;
  flex-direction: row !important;
}

.hq-root.ag-shell .hq-left {
  background: var(--ag-surface) !important;
  border-right: 1px solid var(--ag-border) !important;
  color: var(--ag-text) !important;
  flex-shrink: 0;
  min-width: 320px;
}

.hq-root.ag-shell .hq-right {
  flex: 1 1 0% !important;
  min-width: 300px;
  background:
    radial-gradient(620px circle at 16% 0%, color-mix(in srgb, var(--ag-tint) 11%, transparent), transparent 65%),
    var(--ag-bg) !important;
}

.hq-root.ag-shell .hq-title {
  color: var(--ag-text) !important;
  font-family: var(--ag-font-sans) !important;
  font-size: 1.4rem !important;
  font-weight: 700 !important;
  letter-spacing: -0.025em !important;
  line-height: 1.18 !important;
}

.hq-root.ag-shell .hq-story { color: var(--ag-text-2) !important; }

.hq-root.ag-shell .hq-badge-cat {
  background: color-mix(in srgb, var(--ag-tint) 12%, transparent) !important;
  color: var(--ag-tint) !important;
  border: 1px solid color-mix(in srgb, var(--ag-tint) 28%, transparent) !important;
  border-radius: 999px !important;
}

.hq-root.ag-shell .hq-badge-diff {
  background: var(--ag-surface-2) !important;
  color: var(--ag-text-2) !important;
  border: 1px solid var(--ag-border) !important;
  border-radius: 999px !important;
}

.hq-root.ag-shell .hq-badge-done {
  background: var(--ag-success-bg) !important;
  color: var(--ag-success-fg) !important;
  border: 1px solid color-mix(in srgb, var(--ag-success) 35%, transparent) !important;
  border-radius: 999px !important;
}

.hq-root.ag-shell .hq-task-box {
  background: color-mix(in srgb, var(--ag-tint) 6%, var(--ag-surface-2)) !important;
  border: 1px solid color-mix(in srgb, var(--ag-tint) 18%, var(--ag-border)) !important;
  border-left: 3px solid var(--ag-tint) !important;
  border-radius: 12px !important;
  color: var(--ag-text) !important;
}

.hq-root.ag-shell .hq-task-label { color: var(--ag-tint) !important; }
.hq-root.ag-shell .hq-task-text { color: var(--ag-text) !important; }

.hq-root.ag-shell .hq-editor-card {
  background: var(--ag-code-bg) !important;
  border: 1px solid var(--ag-border) !important;
  border-radius: 14px !important;
  box-shadow: var(--ag-shadow-sm);
}

.hq-root.ag-shell .hq-editor-bar {
  background: var(--ag-code-header) !important;
  border-bottom: 1px solid var(--ag-code-border) !important;
}

.hq-root.ag-shell .hq-checks-box {
  background: var(--ag-surface-2) !important;
  border: 1px solid var(--ag-border) !important;
  border-radius: 14px !important;
}

.hq-root.ag-shell .hq-checks-head { color: var(--ag-text-2) !important; }

.hq-root.ag-shell .hq-checks-list li {
  background: var(--ag-surface) !important;
  border: 1px solid var(--ag-border) !important;
  border-radius: 10px !important;
  color: var(--ag-text-2) !important;
}

.hq-root.ag-shell .hq-checks-list li.passed {
  background: var(--ag-success-bg) !important;
  border-color: color-mix(in srgb, var(--ag-success) 38%, transparent) !important;
  color: var(--ag-text) !important;
}

.hq-root.ag-shell .hq-left-footer {
  background: var(--ag-chrome) !important;
  backdrop-filter: blur(18px) saturate(180%);
  -webkit-backdrop-filter: blur(18px) saturate(180%);
  border-top: 1px solid var(--ag-border) !important;
}

.hq-root.ag-shell .hq-next-btn { border-radius: 11px !important; font-weight: 600 !important; }
.hq-root.ag-shell .hq-next-btn.ready {
  background: var(--ag-tint) !important;
  color: #ffffff !important;
  box-shadow: 0 6px 18px color-mix(in srgb, var(--ag-tint) 38%, transparent) !important;
}

.hq-root.ag-shell .hq-stage-toolbar {
  background: var(--ag-chrome) !important;
  border-bottom: 1px solid var(--ag-border) !important;
  color: var(--ag-text) !important;
}

.hq-root.ag-shell .hq-mode-switch {
  background: var(--ag-surface-2) !important;
  border: 1px solid var(--ag-border) !important;
  border-radius: 10px !important;
  padding: 3px !important;
}

.hq-root.ag-shell .hq-mode-btn { color: var(--ag-text-2) !important; border-radius: 7px !important; }
.hq-root.ag-shell .hq-mode-btn.active {
  background: var(--ag-surface) !important;
  color: var(--ag-text) !important;
  box-shadow: var(--ag-shadow-sm) !important;
}

.hq-root.ag-shell .hq-dom-btn {
  background: var(--ag-surface) !important;
  border: 1px solid var(--ag-border) !important;
  color: var(--ag-text-2) !important;
  border-radius: 9px !important;
}

.hq-root.ag-shell .hq-dom-btn.active {
  border-color: var(--ag-tint) !important;
  color: var(--ag-tint) !important;
  background: color-mix(in srgb, var(--ag-tint) 10%, var(--ag-surface)) !important;
}

.hq-root.ag-shell .hq-frame-shell {
  border: 1px solid var(--ag-border) !important;
  border-radius: 16px !important;
  box-shadow: var(--ag-shadow-md) !important;
  overflow: hidden;
  background: #ffffff;
}

.hq-root.ag-shell .hq-iframe-dragging { pointer-events: none; }

@media (max-width: 960px) {
  .hq-root.ag-shell .hq-main { flex-direction: column !important; }
  .hq-root.ag-shell .hq-left { width: 100% !important; flex-basis: auto !important; min-width: 0; }
  .hq-root.ag-shell .hq-split-resizer { display: none !important; }
}
</style>

<style>
html.tq-game-page,
html.tq-game-page body {
  overflow: hidden;
}
html.tq-game-page footer {
  display: none !important;
}
</style>
