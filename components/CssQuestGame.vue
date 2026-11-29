<script setup lang="ts">
import { ref, computed, watch, onMounted, onBeforeUnmount, nextTick } from 'vue'
import '~/assets/css/apple-games.css'
import {
  CSS_QUEST_GAMES,
  createCssInspector,
  highlightCss,
  type CheckCriterion,
  type QuestGameMeta,
  type QuestLevel,
} from '~/composables/useCssQuestEngine'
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
  levels: QuestLevel[]
  victoryTitle: string
  victoryDescription: string
}>()

const currentIdx = ref(0)
const userCodes = ref<Record<number, string>>({})
const completedIds = ref<number[]>([])
const revealedHints = ref(0)
const showSolutionMode = ref(false)
const showVictoryModal = ref(false)
const showLevelDrawer = ref(false)
const showGameSwitcher = ref(false)
const allGamesProgress = ref<Record<string, number>>({})

// Інтерактивні контролери прев'ю
const simRootFontSize = ref(16)
const simViewportWidth = ref(640)
const simContainerWidth = ref(420)
const boxXrayEnabled = ref(false)
const mobileBarVisible = ref(true)
const simDarkMode = ref(true)
const curtainEnabled = ref(false)
const curtainPos = ref(50)
const liveMetricText = ref('')

const previewIframe = ref<HTMLIFrameElement | null>(null)
const refIframe = ref<HTMLIFrameElement | null>(null)
const criteria = ref<CheckCriterion[]>([])

const level = computed(() => props.levels[currentIdx.value])

const currentCode = computed({
  get() {
    const id = level.value.id
    return userCodes.value[id] ?? level.value.initialCode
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

const lineCount = computed(() => Math.max(4, currentCode.value.split('\n').length))

const highlightedCode = computed(() =>
  highlightCss(currentCode.value, Boolean(level.value.selectorOnlyMode)),
)

function buildUserCss(code: string): string {
  if (level.value.selectorOnlyMode) {
    const sel = code.trim()
    if (!sel) return ''
    const decl =
      level.value.selectorOnlyMode.highlightDeclaration ??
      'outline: 3px solid #10b981 !important; outline-offset: 2px !important; background-color: rgba(16, 185, 129, 0.16) !important;'
    return `${sel} { ${decl} }`
  }
  if (level.value.selectorMode) {
    return `${level.value.selectorMode.targetSelector} {\n${code}\n}`
  }
  return code
}

function buildDynamicOverrideCss(): string {
  const parts: string[] = [`:root { --sim-root-size: ${simRootFontSize.value}px; }`]

  if (level.value.control === 'container-width') {
    parts.push(`.sim-resizable-container { width: ${simContainerWidth.value}px !important; }`)
  }

  if (level.value.control === 'mobile-bar') {
    parts.push(
      `.sim-mobile-bar { height: ${mobileBarVisible.value ? '68px' : '0px'} !important; opacity: ${mobileBarVisible.value ? '1' : '0'} !important; }`,
    )
    parts.push(
      `:root { --sim-dvh-height: ${mobileBarVisible.value ? '352px' : '420px'}; --sim-vh-height: 420px; }`,
    )
  }

  if (level.value.control === 'box-xray' && boxXrayEnabled.value) {
    parts.push(`
      .xray-target, .box, .card, .btn, .badge, .pill, .avatar, .item, .panel, .box-a, .box-b {
        outline: 1px dashed rgba(249, 115, 22, 0.85) !important;
        box-shadow: inset 0 0 0 1000px rgba(34, 197, 94, 0.12) !important;
        position: relative;
      }
    `)
  }

  if (level.value.selectorOnlyMode) {
    parts.push(`
      @keyframes tqPulse {
        0%, 100% { box-shadow: 0 0 0 2px rgba(245, 158, 11, 0.75); }
        50% { box-shadow: 0 0 0 5px rgba(245, 158, 11, 0.25); }
      }
      ${level.value.selectorOnlyMode.targetMatchSelector} {
        animation: tqPulse 1.6s ease-in-out infinite;
      }
    `)
  }

  return parts.join('\n')
}

function initIframe() {
  const iframe = previewIframe.value
  if (!iframe) return
  const doc = iframe.contentDocument
  if (!doc) return

  const activeCss = showSolutionMode.value
    ? buildUserCss(level.value.solution)
    : buildUserCss(currentCode.value)

  doc.open()
  doc.write(`<!DOCTYPE html>
<html lang="uk">
<head>
<meta charset="UTF-8" />
<style id="base-css">${level.value.baseCss}</style>
<style id="dyn-override">${buildDynamicOverrideCss()}</style>
<style id="user-css">${activeCss}</style>
</head>
<body>${level.value.html}</body>
</html>`)
  doc.close()

  if (level.value.control === 'color-scheme') {
    doc.querySelectorAll('.sim-theme-target').forEach((el) => {
      el.classList.toggle('dark', simDarkMode.value)
    })
  }

  // Якщо активна шторка порівняння — оновлюємо еталонний iframe
  if (level.value.control === 'compare-curtain' && refIframe.value?.contentDocument) {
    const rdoc = refIframe.value.contentDocument
    rdoc.open()
    rdoc.write(`<!DOCTYPE html>
<html lang="uk">
<head>
<meta charset="UTF-8" />
<style>${level.value.baseCss}</style>
<style>${buildUserCss(level.value.solution)}</style>
</head>
<body>${level.value.html}</body>
</html>`)
    rdoc.close()
  }

  nextTick(() => {
    runCheck()
  })
}

function updateUserStyleOnly() {
  const iframe = previewIframe.value
  const doc = iframe?.contentDocument
  if (!doc) {
    initIframe()
    return
  }
  const styleEl = doc.getElementById('user-css')
  const dynEl = doc.getElementById('dyn-override')
  if (!styleEl || !dynEl) {
    initIframe()
    return
  }

  dynEl.textContent = buildDynamicOverrideCss()
  styleEl.textContent = showSolutionMode.value
    ? buildUserCss(level.value.solution)
    : buildUserCss(currentCode.value)

  if (level.value.control === 'color-scheme') {
    doc.querySelectorAll('.sim-theme-target').forEach((el) => {
      el.classList.toggle('dark', simDarkMode.value)
    })
  }

  runCheck()
}

function runCheck() {
  const iframe = previewIframe.value
  const doc = iframe?.contentDocument ?? null
  const win = iframe?.contentWindow ?? null

  if (doc && win && level.value.liveMetric) {
    try {
      liveMetricText.value = level.value.liveMetric(doc, win)
    } catch {
      liveMetricText.value = ''
    }
  } else {
    liveMetricText.value = ''
  }

  if (showSolutionMode.value) return

  const inspector = createCssInspector(
    currentCode.value,
    level.value.selectorMode?.targetSelector,
  )

  const results = level.value.check({
    rawCss: currentCode.value,
    doc,
    win,
    getProp: inspector.getProp,
    getAllProps: inspector.getAllProps,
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
  simRootFontSize.value = 16
  simViewportWidth.value = 640
  simContainerWidth.value = 420
  boxXrayEnabled.value = false
  mobileBarVisible.value = true
  curtainEnabled.value = false
  curtainPos.value = 50
  saveProgress()
  nextTick(() => initIframe())
}

function nextLevel() {
  if (currentIdx.value < props.levels.length - 1) {
    goToLevel(currentIdx.value + 1)
  } else {
    showVictoryModal.value = true
  }
}

function prevLevel() {
  if (currentIdx.value > 0) {
    goToLevel(currentIdx.value - 1)
  }
}

function revealNextHint() {
  if (revealedHints.value < level.value.hints.length) {
    revealedHints.value++
  }
}

function applySolution() {
  currentCode.value = level.value.solution
  showSolutionMode.value = false
  nextTick(() => updateUserStyleOnly())
}

function resetLevelCode() {
  currentCode.value = level.value.initialCode
  showSolutionMode.value = false
  nextTick(() => updateUserStyleOnly())
}

function resetAllProgress() {
  completedIds.value = []
  userCodes.value = {}
  showVictoryModal.value = false
  goToLevel(0)
  if (typeof window !== 'undefined') {
    window.localStorage.removeItem(props.game.storageKey)
  }
  refreshAllGamesProgress()
}

function handleEditorKeydown(e: KeyboardEvent) {
  if (e.key === 'Tab') {
    e.preventDefault()
    const target = e.target as HTMLTextAreaElement
    const start = target.selectionStart
    const end = target.selectionEnd
    const val = currentCode.value
    currentCode.value = val.slice(0, start) + '  ' + val.slice(end)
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
  } catch {
    // ignore storage errors
  }
}

function loadProgress() {
  if (typeof window === 'undefined') return
  try {
    const raw = window.localStorage.getItem(props.game.storageKey)
    if (!raw) return
    const data = JSON.parse(raw)
    if (Array.isArray(data.completedIds)) completedIds.value = data.completedIds
    if (data.userCodes && typeof data.userCodes === 'object') userCodes.value = data.userCodes
    if (
      typeof data.currentIdx === 'number' &&
      data.currentIdx >= 0 &&
      data.currentIdx < props.levels.length
    ) {
      currentIdx.value = data.currentIdx
    }
  } catch {
    // ignore malformed storage
  }
}

function refreshAllGamesProgress() {
  if (typeof window === 'undefined') return
  const map: Record<string, number> = {}
  for (const g of CSS_QUEST_GAMES) {
    try {
      const raw = window.localStorage.getItem(g.storageKey)
      if (raw) {
        const parsed = JSON.parse(raw)
        map[g.id] = Array.isArray(parsed.completedIds) ? parsed.completedIds.length : 0
      } else {
        map[g.id] = 0
      }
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
    updateUserStyleOnly()
  }, 140)
})

watch([showSolutionMode, simRootFontSize, simContainerWidth, boxXrayEnabled, mobileBarVisible, simDarkMode], () => {
  updateUserStyleOnly()
})

watch(curtainEnabled, (val) => {
  if (val) {
    nextTick(() => initIframe())
  }
})

watch(simViewportWidth, () => {
  nextTick(() => {
    setTimeout(() => runCheck(), 40)
  })
})

onMounted(() => {
  document.documentElement.classList.add('tq-game-page')
  window.addEventListener('keydown', handleGlobalKeydown)
  loadProgress()
  refreshAllGamesProgress()
  nextTick(() => initIframe())
})

onBeforeUnmount(() => {
  if (codeDebounceTimer) clearTimeout(codeDebounceTimer)
  document.documentElement.classList.remove('tq-game-page')
  window.removeEventListener('keydown', handleGlobalKeydown)
})
</script>

<template>
  <div
    class="tq-root ag-shell"
    :data-theme="game.id"
    :data-color-theme="gameTheme"
    :style="{ '--tq-accent': game.accent, '--ag-tint': game.accent }"
  >
    <!-- Top Frosted Glass Header -->
    <header class="tq-header ag-glass-bar">
      <div class="tq-header-left">
        <NuxtLink :to="game.lessonRoute" class="tq-back-link">
          <span class="tq-arrow">←</span>
          <span>До лекції</span>
        </NuxtLink>
        <div class="tq-divider" />

        <!-- Game Switcher -->
        <div class="tq-switcher-wrap">
          <button
            type="button"
            class="tq-brand-btn"
            @click="showGameSwitcher = !showGameSwitcher; showLevelDrawer = false"
          >
            <span class="tq-brand-mark">{{ game.mark }}</span>
            <span class="tq-brand-name">{{ game.name }}</span>
            <span class="tq-brand-sub">{{ game.subtitle }}</span>
            <span class="tq-chevron">▾</span>
          </button>

          <div
            v-if="showGameSwitcher"
            class="tq-switcher-menu ag-popover"
            @click.stop
          >
            <div class="tq-switcher-head" style="display:flex;justify-content:space-between;align-items:center;">
              <span>CSS-ігри kostyl.dev</span>
              <NuxtLink to="/games" style="color:#fbbf24;text-decoration:none;" @click="showGameSwitcher = false">Усі 18 ігор →</NuxtLink>
            </div>
            <NuxtLink
              v-for="g in CSS_QUEST_GAMES"
              :key="g.id"
              :to="g.route"
              prefetch-on="interaction"
              class="tq-switcher-item"
              :class="{ active: g.id === game.id }"
              @click="showGameSwitcher = false"
            >
              <span class="tq-sw-mark" :style="{ background: g.accent }">{{ g.mark }}</span>
              <span class="tq-sw-info">
                <span class="tq-sw-name">{{ g.name }}</span>
                <span class="tq-sw-sub">{{ g.subtitle }}</span>
              </span>
              <span class="tq-sw-prog">
                {{ allGamesProgress[g.id] ?? 0 }}/{{ g.totalLevels }}
              </span>
            </NuxtLink>
          </div>
        </div>
      </div>

      <!-- Level Navigator -->
      <div class="tq-header-center">
        <button
          type="button"
          class="tq-nav-btn"
          :disabled="currentIdx === 0"
          title="Попередній рівень"
          @click="prevLevel"
        >
          ‹
        </button>

        <button
          type="button"
          class="tq-level-pill"
          @click="showLevelDrawer = !showLevelDrawer; showGameSwitcher = false"
        >
          <span class="tq-level-num">Рівень {{ level.id }} / {{ levels.length }}</span>
          <span class="tq-level-sep">·</span>
          <span class="tq-level-name">{{ level.title }}</span>
          <span class="tq-chevron">▾</span>
        </button>

        <button
          type="button"
          class="tq-nav-btn"
          :disabled="currentIdx === levels.length - 1"
          title="Наступний рівень"
          @click="goToLevel(currentIdx + 1)"
        >
          ›
        </button>
      </div>

      <!-- Progress + Apple Theme/Sound Controls -->
      <div class="tq-header-right">
        <div
          class="tq-progress-wrap"
          :title="`Пройдено ${completedIds.length} з ${levels.length}`"
        >
          <span class="tq-progress-text">{{ completedIds.length }}/{{ levels.length }}</span>
          <div class="tq-progress-bar">
            <div class="tq-progress-fill" :style="{ width: `${progressPercent}%` }" />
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

    <!-- Backdrop for Game Switcher -->
    <div
      v-if="showGameSwitcher"
      class="tq-click-away"
      @click="showGameSwitcher = false"
    />

    <!-- Level Map Popover -->
    <div v-if="showLevelDrawer" class="tq-drawer-backdrop" @click="showLevelDrawer = false">
      <div class="tq-drawer ag-popover ag-popover-center" @click.stop>
        <div class="tq-drawer-head">
          <h3>Карта рівнів — {{ game.name }}</h3>
          <button type="button" class="tq-reset-all" @click="resetAllProgress">
            Скинути прогрес
          </button>
        </div>
        <div class="tq-level-grid">
          <button
            v-for="(lvl, idx) in levels"
            :key="lvl.id"
            type="button"
            class="tq-level-card"
            :class="{
              active: idx === currentIdx,
              done: completedIds.includes(lvl.id),
            }"
            @click="goToLevel(idx)"
          >
            <div class="tq-level-card-top">
              <span class="tq-lc-num">{{ lvl.id }}</span>
              <span v-if="completedIds.includes(lvl.id)" class="tq-lc-check">✓</span>
            </div>
            <div class="tq-lc-title">{{ lvl.title }}</div>
            <div class="tq-lc-cat">{{ lvl.category }}</div>
          </button>
        </div>
      </div>
    </div>

    <!-- Main Split Workspace -->
    <main ref="mainRef" class="tq-main" :class="{ 'is-dragging-split': isDraggingSplit }">
      <!-- LEFT: Console & CSS Editor -->
      <section class="tq-left" :style="{ width: `${splitPercent}%`, flexBasis: `${splitPercent}%` }">
        <div class="tq-left-scroll">
          <div class="tq-meta-row">
            <span class="tq-badge-cat">{{ level.category }}</span>
            <span class="tq-badge-diff">{{ level.difficulty }}</span>
            <span v-if="isCurrentCompleted" class="tq-badge-done">✓ Пройдено</span>
          </div>

          <h1 class="tq-title">{{ level.id }}. {{ level.title }}</h1>
          <p class="tq-story">{{ level.story }}</p>

          <div class="tq-task-box">
            <div class="tq-task-label">Завдання</div>
            <p class="tq-task-text">{{ level.task }}</p>
          </div>

          <!-- Optional HTML Structure Peek (great for SelectorQuest) -->
          <div v-if="level.htmlPreviewCode" class="tq-html-peek">
            <div class="tq-html-peek-bar">HTML-структура сцени</div>
            <pre class="tq-html-peek-code"><code>{{ level.htmlPreviewCode }}</code></pre>
          </div>

          <!-- CSS Editor -->
          <div class="tq-editor-card">
            <div class="tq-editor-bar">
              <span class="tq-editor-file">
                {{ level.selectorOnlyMode ? 'selector.css' : 'styles.css' }}
              </span>
              <div class="tq-editor-actions">
                <button type="button" class="tq-mini-btn" @click="resetLevelCode">
                  Скинути
                </button>
                <button
                  v-if="revealedHints < level.hints.length"
                  type="button"
                  class="tq-mini-btn tq-hint-btn"
                  @click="revealNextHint"
                >
                  Підказка ({{ revealedHints }}/{{ level.hints.length }})
                </button>
                <button
                  v-else
                  type="button"
                  class="tq-mini-btn tq-sol-btn"
                  @click="applySolution"
                >
                  Вставити рішення
                </button>
              </div>
            </div>

            <div class="tq-editor-body">
              <div v-if="level.selectorMode" class="tq-locked-line">
                <span class="tq-ln">1</span>
                <code>{{ level.selectorMode.before }}</code>
              </div>

              <div class="tq-code-row">
                <div class="tq-gutter" aria-hidden="true">
                  <span
                    v-for="n in lineCount"
                    :key="n"
                    class="tq-ln"
                  >{{ level.selectorMode ? n + 1 : n }}</span>
                </div>
                <div class="tq-editor-stack">
                  <pre
                    class="tq-highlight"
                    aria-hidden="true"
                    v-html="highlightedCode"
                  />
                  <textarea
                    v-model="currentCode"
                    class="tq-textarea"
                    spellcheck="false"
                    autocomplete="off"
                    autocorrect="off"
                    autocapitalize="off"
                    :rows="Math.max(4, lineCount)"
                    :placeholder="
                      level.selectorOnlyMode?.placeholder || 'Пишіть CSS тут...'
                    "
                    @keydown="handleEditorKeydown"
                  />
                </div>
              </div>

              <div v-if="level.selectorMode" class="tq-locked-line">
                <span class="tq-ln">{{ lineCount + 2 }}</span>
                <code>{{ level.selectorMode.after }}</code>
              </div>
            </div>
          </div>

          <!-- Hints -->
          <div v-if="revealedHints > 0" class="tq-hints-box">
            <div class="tq-hints-title">Підказки</div>
            <ul class="tq-hints-list">
              <li v-for="(h, i) in level.hints.slice(0, revealedHints)" :key="i">
                {{ h }}
              </li>
            </ul>
          </div>

          <!-- Live Criteria Checklist -->
          <div class="tq-checks-box">
            <div class="tq-checks-head">
              <span>Перевірка критеріїв</span>
              <span v-if="allPassed" class="tq-checks-ok">Усе вірно!</span>
            </div>
            <ul class="tq-checks-list">
              <li
                v-for="(c, i) in criteria"
                :key="i"
                :class="{ passed: c.passed }"
              >
                <span class="tq-check-icon">{{ c.passed ? '✓' : '○' }}</span>
                <span>{{ c.label }}</span>
              </li>
            </ul>
          </div>
        </div>

        <!-- Bottom Action Bar -->
        <div class="tq-left-footer">
          <div class="tq-shortcut-hint">
            <span v-if="allPassed">Готово! Натисніть <code>Ctrl/⌘ + Enter</code></span>
            <span v-else>Зміни застосовуються миттєво</span>
          </div>
          <button
            type="button"
            class="tq-next-btn"
            :class="{ ready: allPassed }"
            :disabled="!allPassed"
            @click="nextLevel"
          >
            {{
              currentIdx === levels.length - 1
                ? 'Завершити квест →'
                : 'Наступний рівень →'
            }}
          </button>
        </div>
      </section>

      <!-- 1:1 Pointer Events Split-Pane Divider -->
      <div
        class="ag-resizer tq-split-resizer"
        :class="{ 'is-dragging': isDraggingSplit }"
        title="Перетягніть для зміни пропорції (подвійний клік — скинути)"
        @pointerdown="startSplitDrag"
        @dblclick="resetSplit"
      />

      <!-- RIGHT: Preview Stage -->
      <section class="tq-right">
        <div class="tq-stage-toolbar ag-glass-bar">
          <div class="tq-mode-switch">
            <button
              type="button"
              class="tq-mode-btn"
              :class="{ active: !showSolutionMode }"
              @click="showSolutionMode = false"
            >
              Ваш результат
            </button>
            <button
              type="button"
              class="tq-mode-btn"
              :class="{ active: showSolutionMode }"
              @click="showSolutionMode = true"
            >
              Еталон
            </button>
          </div>

          <!-- Control: Root Font Size -->
          <div v-if="level.control === 'root-font-size'" class="tq-sim-control">
            <span class="tq-sim-label">Шрифт браузера (html):</span>
            <div class="tq-seg-group">
              <button
                v-for="sz in [16, 20, 24]"
                :key="sz"
                type="button"
                class="tq-seg-btn"
                :class="{ active: simRootFontSize === sz }"
                @click="simRootFontSize = sz"
              >
                {{ sz }}px
              </button>
            </div>
          </div>

          <!-- Control: Viewport Width -->
          <div v-if="level.control === 'viewport-width'" class="tq-sim-control">
            <span class="tq-sim-label">Екран: <strong>{{ simViewportWidth }}px</strong></span>
            <input
              v-model.number="simViewportWidth"
              type="range"
              min="340"
              max="860"
              step="10"
              class="tq-range"
            />
            <span v-if="liveMetricText" class="tq-fluid-badge">{{ liveMetricText }}</span>
          </div>

          <!-- Control: Container Width (cqw) -->
          <div v-if="level.control === 'container-width'" class="tq-sim-control">
            <span class="tq-sim-label">Картка: <strong>{{ simContainerWidth }}px</strong></span>
            <input
              v-model.number="simContainerWidth"
              type="range"
              min="240"
              max="620"
              step="10"
              class="tq-range"
            />
            <span v-if="liveMetricText" class="tq-fluid-badge">{{ liveMetricText }}</span>
          </div>

          <!-- Control: Box Model X-Ray -->
          <div v-if="level.control === 'box-xray'" class="tq-sim-control">
            <button
              type="button"
              class="tq-xray-btn"
              :class="{ active: boxXrayEnabled }"
              @click="boxXrayEnabled = !boxXrayEnabled"
            >
              {{ boxXrayEnabled ? '● Рентген DevTools: УВІМК' : '○ Рентген DevTools' }}
            </button>
            <span v-if="liveMetricText" class="tq-fluid-badge">{{ liveMetricText }}</span>
          </div>

          <!-- Control: Mobile Address Bar (dvh) -->
          <div v-if="level.control === 'mobile-bar'" class="tq-sim-control">
            <button
              type="button"
              class="tq-xray-btn"
              :class="{ active: mobileBarVisible }"
              @click="mobileBarVisible = !mobileBarVisible"
            >
              {{ mobileBarVisible ? '📱 Адрес-бар: видимий' : '📱 Адрес-бар: прихований' }}
            </button>
          </div>

          <!-- Control: Light / Dark Theme (ColorQuest) -->
          <div v-if="level.control === 'color-scheme'" class="tq-sim-control">
            <div class="tq-seg-group">
              <button
                type="button"
                class="tq-seg-btn"
                :class="{ active: !simDarkMode }"
                @click="simDarkMode = false"
              >
                ☀️ Світла
              </button>
              <button
                type="button"
                class="tq-seg-btn"
                :class="{ active: simDarkMode }"
                @click="simDarkMode = true"
              >
                🌙 Темна
              </button>
            </div>
          </div>

          <!-- Control: Compare Curtain (ShadowLab CSSBattle mode) -->
          <div v-if="level.control === 'compare-curtain'" class="tq-sim-control">
            <button
              type="button"
              class="tq-xray-btn"
              :class="{ active: curtainEnabled }"
              @click="curtainEnabled = !curtainEnabled; showSolutionMode = false"
            >
              {{ curtainEnabled ? '◩ Шторка: УВІМК' : '◩ Шторка порівняння' }}
            </button>
            <input
              v-if="curtainEnabled"
              v-model.number="curtainPos"
              type="range"
              min="5"
              max="95"
              class="tq-range"
              title="Посуньте шторку еталону"
            />
          </div>

          <!-- Control: Device Presets (ResponsiveLab) -->
          <div v-if="level.control === 'device-presets'" class="tq-sim-control">
            <div class="tq-seg-group">
              <button
                v-for="dev in [
                  { label: '📱 375', w: 375 },
                  { label: '📟 640', w: 640 },
                  { label: '💻 860', w: 860 },
                ]"
                :key="dev.w"
                type="button"
                class="tq-seg-btn"
                :class="{ active: simViewportWidth === dev.w }"
                @click="simViewportWidth = dev.w"
              >
                {{ dev.label }}
              </button>
            </div>
            <input
              v-model.number="simViewportWidth"
              type="range"
              min="340"
              max="860"
              step="5"
              class="tq-range"
            />
            <span class="tq-fluid-badge">{{ simViewportWidth }}px</span>
          </div>

          <!-- Generic Live Metric if no other control printed it -->
          <span
            v-if="
              liveMetricText &&
              level.control !== 'viewport-width' &&
              level.control !== 'container-width' &&
              level.control !== 'box-xray'
            "
            class="tq-fluid-badge"
          >
            {{ liveMetricText }}
          </span>
        </div>

        <div class="tq-stage-canvas">
          <div v-if="game.id === 'sizing'" class="tq-ruler" aria-hidden="true" />
          <div
            class="tq-frame-shell"
            :style="
              level.control === 'viewport-width' || level.control === 'device-presets'
                ? { width: `${simViewportWidth}px`, maxWidth: '100%' }
                : { width: '100%', maxWidth: '760px' }
            "
          >
            <div v-if="showSolutionMode" class="tq-ref-banner">
              Режим перегляду еталону — перемкніться на «Ваш результат», щоб продовжити
            </div>
            <div class="tq-iframe-wrap">
              <iframe
                ref="previewIframe"
                class="tq-iframe"
                :class="{ 'tq-iframe-dragging': isDraggingSplit }"
                :title="`Прев'ю ${game.name}`"
                sandbox="allow-same-origin allow-scripts"
              />
              <template v-if="level.control === 'compare-curtain' && curtainEnabled">
                <iframe
                  ref="refIframe"
                  class="tq-iframe tq-iframe-ref"
                  :style="{ clipPath: `inset(0 0 0 ${curtainPos}%)` }"
                  title="Еталон для шторки"
                  sandbox="allow-same-origin allow-scripts"
                />
                <div
                  class="tq-curtain-line"
                  :style="{ left: `${curtainPos}%` }"
                  aria-hidden="true"
                >
                  <span class="tq-curtain-tag tq-ct-left">Ви</span>
                  <span class="tq-curtain-tag tq-ct-right">Еталон</span>
                </div>
              </template>
            </div>
          </div>
        </div>
      </section>
    </main>

    <!-- Victory Modal -->
    <div v-if="showVictoryModal" class="tq-modal-backdrop" @click="showVictoryModal = false">
      <div class="tq-modal" @click.stop>
        <div class="tq-modal-badge">{{ levels.length }} / {{ levels.length }} рівнів пройдено</div>
        <h2>{{ victoryTitle }}</h2>
        <p>{{ victoryDescription }}</p>
        <div class="tq-modal-actions">
          <NuxtLink :to="game.lessonRoute" class="tq-modal-primary">
            Повернутися до лекції
          </NuxtLink>
          <button type="button" class="tq-modal-secondary" @click="resetAllProgress">
            Пройти ще раз
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.tq-root {
  position: relative;
  display: flex;
  flex-direction: column;
  height: calc(100dvh - var(--ui-header-height, 64px));
  min-height: 520px;
  width: 100%;
  overflow: hidden;
  background: #141210;
  color: #f5f2eb;
  font-family: system-ui, -apple-system, 'Segoe UI', Roboto, sans-serif;
}

/* Header */
.tq-header {
  height: 54px;
  flex-shrink: 0;
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0 20px;
  background: #1c1917;
  border-bottom: 1px solid #2e2a26;
  gap: 16px;
  position: relative;
  z-index: 45;
}

.tq-header-left,
.tq-header-center,
.tq-header-right {
  display: flex;
  align-items: center;
  gap: 12px;
}

.tq-back-link {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  color: #a8a29e;
  text-decoration: none;
  font-size: 0.85rem;
  font-weight: 500;
  padding: 5px 10px;
  border-radius: 6px;
  transition: color 0.15s, background 0.15s;
}
.tq-back-link:hover {
  color: #faf8f5;
  background: #292524;
}

.tq-divider {
  width: 1px;
  height: 20px;
  background: #2e2a26;
}

/* Switcher */
.tq-switcher-wrap {
  position: relative;
}
.tq-brand-btn {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  background: transparent;
  border: 1px solid transparent;
  padding: 4px 8px;
  border-radius: 8px;
  color: #f5f2eb;
  cursor: pointer;
  transition: background 0.15s, border-color 0.15s;
}
.tq-brand-btn:hover {
  background: #24201d;
  border-color: #332e2a;
}
.tq-brand-mark {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  width: 28px;
  height: 28px;
  border-radius: 6px;
  background: var(--tq-accent, #d97706);
  color: #141210;
  font-family: Georgia, serif;
  font-weight: 700;
  font-size: 0.88rem;
}
.tq-brand-name {
  font-weight: 700;
  font-size: 0.94rem;
  letter-spacing: -0.01em;
}
.tq-brand-sub {
  font-size: 0.78rem;
  color: #a8a29e;
  display: none;
}
@media (min-width: 1120px) {
  .tq-brand-sub {
    display: inline;
  }
}

.tq-click-away {
  position: fixed;
  inset: 0;
  z-index: 42;
}
.tq-switcher-menu {
  position: absolute;
  top: calc(100% + 8px);
  left: 0;
  width: 310px;
  background: #1c1917;
  border: 1px solid #332e2a;
  border-radius: 12px;
  padding: 8px;
  box-shadow: 0 20px 50px rgba(0, 0, 0, 0.55);
  z-index: 50;
}
.tq-switcher-head {
  font-size: 0.7rem;
  text-transform: uppercase;
  letter-spacing: 0.08em;
  color: #78716c;
  padding: 6px 10px 8px;
  font-weight: 700;
}
.tq-switcher-item {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 9px 10px;
  border-radius: 8px;
  text-decoration: none;
  color: #e7e5e4;
  transition: background 0.15s;
}
.tq-switcher-item:hover {
  background: #292524;
}
.tq-switcher-item.active {
  background: #24201d;
  outline: 1px solid #44403c;
}
.tq-sw-mark {
  width: 28px;
  height: 28px;
  border-radius: 6px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  color: #141210;
  font-family: Georgia, serif;
  font-weight: 700;
  font-size: 0.8rem;
  flex-shrink: 0;
}
.tq-sw-info {
  display: flex;
  flex-direction: column;
  flex: 1;
  min-width: 0;
}
.tq-sw-name {
  font-size: 0.86rem;
  font-weight: 600;
}
.tq-sw-sub {
  font-size: 0.74rem;
  color: #a8a29e;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}
.tq-sw-prog {
  font-family: ui-monospace, SFMono-Regular, Menlo, monospace;
  font-size: 0.74rem;
  color: #a8a29e;
  background: #141210;
  padding: 2px 6px;
  border-radius: 5px;
}

.tq-nav-btn {
  width: 30px;
  height: 30px;
  border-radius: 6px;
  border: 1px solid #332e2a;
  background: #24201d;
  color: #e7e5e4;
  font-size: 1.1rem;
  cursor: pointer;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  transition: background 0.15s, border-color 0.15s;
}
.tq-nav-btn:hover:not(:disabled) {
  background: #2e2a26;
  border-color: #57534e;
}
.tq-nav-btn:disabled {
  opacity: 0.35;
  cursor: not-allowed;
}

.tq-level-pill {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  padding: 5px 12px;
  border-radius: 7px;
  border: 1px solid #332e2a;
  background: #24201d;
  color: #f5f2eb;
  font-size: 0.85rem;
  cursor: pointer;
  transition: border-color 0.15s, background 0.15s;
}
.tq-level-pill:hover {
  border-color: var(--tq-accent, #d97706);
  background: #292524;
}
.tq-level-num {
  color: #f59e0b;
  font-weight: 600;
  font-family: ui-monospace, SFMono-Regular, Menlo, monospace;
  font-size: 0.8rem;
}
.tq-level-sep {
  color: #57534e;
}
.tq-level-name {
  font-weight: 500;
  max-width: 210px;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}
.tq-chevron {
  color: #a8a29e;
  font-size: 0.75rem;
}

.tq-progress-wrap {
  display: flex;
  align-items: center;
  gap: 8px;
}
.tq-progress-text {
  font-family: ui-monospace, SFMono-Regular, Menlo, monospace;
  font-size: 0.78rem;
  color: #a8a29e;
}
.tq-progress-bar {
  width: 84px;
  height: 6px;
  background: #292524;
  border-radius: 99px;
  overflow: hidden;
}
.tq-progress-fill {
  height: 100%;
  background: linear-gradient(90deg, var(--tq-accent, #d97706), #10b981);
  transition: width 0.3s ease;
}

/* Level Drawer */
.tq-drawer-backdrop {
  position: absolute;
  inset: 54px 0 0 0;
  background: rgba(0, 0, 0, 0.55);
  z-index: 40;
  display: flex;
  justify-content: center;
  align-items: flex-start;
  padding: 20px;
}
.tq-drawer {
  width: 100%;
  max-width: 780px;
  background: #1c1917;
  border: 1px solid #332e2a;
  border-radius: 14px;
  padding: 20px;
  box-shadow: 0 24px 60px rgba(0, 0, 0, 0.5);
}
.tq-drawer-head {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 16px;
}
.tq-drawer-head h3 {
  margin: 0;
  font-size: 1rem;
  font-weight: 700;
}
.tq-reset-all {
  background: transparent;
  border: 1px solid #44403c;
  color: #a8a29e;
  font-size: 0.78rem;
  padding: 4px 10px;
  border-radius: 6px;
  cursor: pointer;
}
.tq-reset-all:hover {
  color: #ef4444;
  border-color: #ef4444;
}
.tq-level-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(170px, 1fr));
  gap: 10px;
}
.tq-level-card {
  text-align: left;
  padding: 12px;
  border-radius: 10px;
  border: 1px solid #2e2a26;
  background: #141210;
  color: #e7e5e4;
  cursor: pointer;
  transition: border-color 0.15s, transform 0.12s;
}
.tq-level-card:hover {
  border-color: #78716c;
  transform: translateY(-1px);
}
.tq-level-card.active {
  border-color: #f59e0b;
  background: #241f19;
}
.tq-level-card.done {
  border-color: rgba(16, 185, 129, 0.45);
}
.tq-level-card-top {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 6px;
}
.tq-lc-num {
  font-family: ui-monospace, SFMono-Regular, Menlo, monospace;
  font-size: 0.75rem;
  color: #a8a29e;
}
.tq-lc-check {
  color: #10b981;
  font-weight: 700;
  font-size: 0.85rem;
}
.tq-lc-title {
  font-size: 0.86rem;
  font-weight: 600;
  margin-bottom: 3px;
}
.tq-lc-cat {
  font-size: 0.74rem;
  color: #a8a29e;
  font-family: ui-monospace, SFMono-Regular, Menlo, monospace;
}

/* Main Split */
.tq-main {
  flex: 1;
  display: grid;
  grid-template-columns: minmax(390px, 46%) 1fr;
  min-height: 0;
}
@media (max-width: 900px) {
  .tq-main {
    grid-template-columns: 1fr;
    grid-template-rows: 1fr 1fr;
  }
}

/* Left Panel */
.tq-left {
  display: flex;
  flex-direction: column;
  min-height: 0;
  background: #161412;
  border-right: 1px solid #2e2a26;
}
.tq-left-scroll {
  flex: 1;
  overflow-y: auto;
  padding: 20px 24px;
}
.tq-meta-row {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 8px;
  margin-bottom: 10px;
}
.tq-badge-cat {
  font-family: ui-monospace, SFMono-Regular, Menlo, monospace;
  font-size: 0.74rem;
  padding: 3px 8px;
  border-radius: 5px;
  background: rgba(217, 119, 6, 0.16);
  color: #fbbf24;
  border: 1px solid rgba(217, 119, 6, 0.3);
}
.tq-badge-diff {
  font-size: 0.74rem;
  padding: 3px 8px;
  border-radius: 5px;
  background: #24201d;
  color: #a8a29e;
  border: 1px solid #332e2a;
}
.tq-badge-done {
  font-size: 0.74rem;
  padding: 3px 8px;
  border-radius: 5px;
  background: rgba(16, 185, 129, 0.15);
  color: #34d399;
  border: 1px solid rgba(16, 185, 129, 0.35);
}

.tq-title {
  margin: 0 0 10px;
  font-family: Georgia, 'Times New Roman', serif;
  font-size: 1.5rem;
  font-weight: 700;
  line-height: 1.25;
  color: #faf8f5;
}
.tq-story {
  margin: 0 0 14px;
  font-size: 0.9rem;
  line-height: 1.6;
  color: #d6d3d1;
}

.tq-task-box {
  padding: 12px 14px;
  border-radius: 8px;
  background: #1f1c19;
  border-left: 3px solid var(--tq-accent, #d97706);
  margin-bottom: 14px;
}
.tq-task-label {
  font-size: 0.7rem;
  font-weight: 700;
  text-transform: uppercase;
  letter-spacing: 0.08em;
  color: #f59e0b;
  margin-bottom: 4px;
}
.tq-task-text {
  margin: 0;
  font-size: 0.87rem;
  line-height: 1.55;
  color: #f5f2eb;
}

/* HTML Peek */
.tq-html-peek {
  border-radius: 8px;
  border: 1px solid #2e2a26;
  background: #12100f;
  margin-bottom: 14px;
  overflow: hidden;
}
.tq-html-peek-bar {
  padding: 5px 12px;
  font-size: 0.7rem;
  text-transform: uppercase;
  letter-spacing: 0.07em;
  color: #a8a29e;
  background: #1c1917;
  border-bottom: 1px solid #2e2a26;
}
.tq-html-peek-code {
  margin: 0;
  padding: 10px 12px;
  font-family: ui-monospace, SFMono-Regular, Menlo, monospace;
  font-size: 0.78rem;
  line-height: 1.5;
  color: #cbd5e1;
  overflow-x: auto;
}

/* Editor */
.tq-editor-card {
  border-radius: 10px;
  border: 1px solid #332e2a;
  background: #0f0e0d;
  overflow: hidden;
  margin-bottom: 14px;
}
.tq-editor-bar {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 8px 12px;
  background: #1c1917;
  border-bottom: 1px solid #2e2a26;
}
.tq-editor-file {
  font-family: ui-monospace, SFMono-Regular, Menlo, monospace;
  font-size: 0.76rem;
  color: #a8a29e;
}
.tq-editor-actions {
  display: flex;
  gap: 6px;
}
.tq-mini-btn {
  font-size: 0.74rem;
  padding: 4px 9px;
  border-radius: 5px;
  border: 1px solid #3a3530;
  background: #24201d;
  color: #d6d3d1;
  cursor: pointer;
  transition: background 0.15s, color 0.15s;
}
.tq-mini-btn:hover {
  background: #332e2a;
  color: #fff;
}
.tq-hint-btn {
  border-color: rgba(245, 158, 11, 0.4);
  color: #fbbf24;
}
.tq-sol-btn {
  border-color: rgba(16, 185, 129, 0.4);
  color: #34d399;
}

.tq-editor-body {
  padding: 10px 0;
  font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace;
  font-size: 0.88rem;
  line-height: 1.65;
}
.tq-locked-line {
  display: flex;
  align-items: center;
  padding: 0 14px 0 0;
  color: #a8a29e;
  user-select: none;
}
.tq-locked-line code {
  color: #fbbf24;
  font-family: inherit;
}
.tq-code-row {
  display: flex;
  align-items: stretch;
}
.tq-gutter {
  display: flex;
  flex-direction: column;
  padding-top: 2px;
  user-select: none;
}
.tq-ln {
  display: inline-block;
  width: 38px;
  text-align: right;
  padding-right: 12px;
  color: #57534e;
  font-size: 0.8rem;
  flex-shrink: 0;
}
.tq-editor-stack {
  flex: 1;
  display: grid;
  position: relative;
  min-width: 0;
}
.tq-highlight,
.tq-textarea {
  grid-area: 1 / 1;
  margin: 0;
  padding: 2px 14px 2px 0;
  font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace;
  font-size: 0.88rem;
  line-height: 1.65;
  tab-size: 2;
  white-space: pre-wrap;
  word-wrap: break-word;
  overflow-wrap: break-word;
  letter-spacing: normal;
}
.tq-highlight {
  pointer-events: none;
  color: #f5f2eb;
  user-select: none;
  min-height: calc(4 * 1.65em + 4px);
}
.tq-textarea {
  width: 100%;
  height: 100%;
  background: transparent;
  border: none;
  outline: none;
  color: transparent;
  caret-color: #fbbf24;
  resize: none;
  overflow: hidden;
}
.tq-textarea::placeholder {
  color: #57534e;
}
.tq-textarea::selection {
  background: rgba(245, 158, 11, 0.28);
  color: transparent;
}

/* CSS Syntax Highlighting Tokens */
.tq-highlight :deep(.hl-comment) {
  color: #78716c;
  font-style: italic;
}
.tq-highlight :deep(.hl-sel) {
  color: #fbbf24;
  font-weight: 600;
}
.tq-highlight :deep(.hl-prop) {
  color: #7dd3fc;
}
.tq-highlight :deep(.hl-val) {
  color: #f5f2eb;
}
.tq-highlight :deep(.hl-num) {
  color: #6ee7b7;
}
.tq-highlight :deep(.hl-str) {
  color: #fdba74;
}
.tq-highlight :deep(.hl-fn) {
  color: #c4b5fd;
}
.tq-highlight :deep(.hl-var) {
  color: #f9a8d4;
}
.tq-highlight :deep(.hl-hex) {
  color: #fda4af;
}
.tq-highlight :deep(.hl-punct) {
  color: #a8a29e;
}

/* Hints */
.tq-hints-box {
  padding: 12px 14px;
  border-radius: 8px;
  background: rgba(245, 158, 11, 0.08);
  border: 1px solid rgba(245, 158, 11, 0.25);
  margin-bottom: 14px;
}
.tq-hints-title {
  font-size: 0.72rem;
  text-transform: uppercase;
  letter-spacing: 0.08em;
  font-weight: 700;
  color: #fbbf24;
  margin-bottom: 6px;
}
.tq-hints-list {
  margin: 0;
  padding-left: 18px;
  font-size: 0.84rem;
  line-height: 1.55;
  color: #fde68a;
}
.tq-hints-list li + li {
  margin-top: 4px;
}

/* Criteria */
.tq-checks-box {
  padding: 12px 14px;
  border-radius: 8px;
  background: #1c1917;
  border: 1px solid #2e2a26;
}
.tq-checks-head {
  display: flex;
  justify-content: space-between;
  align-items: center;
  font-size: 0.75rem;
  text-transform: uppercase;
  letter-spacing: 0.07em;
  color: #a8a29e;
  margin-bottom: 8px;
}
.tq-checks-ok {
  color: #34d399;
  font-weight: 700;
}
.tq-checks-list {
  list-style: none;
  margin: 0;
  padding: 0;
  display: flex;
  flex-direction: column;
  gap: 6px;
}
.tq-checks-list li {
  display: flex;
  align-items: flex-start;
  gap: 8px;
  font-size: 0.84rem;
  color: #a8a29e;
  transition: color 0.15s;
}
.tq-checks-list li.passed {
  color: #d1fae5;
}
.tq-check-icon {
  font-weight: 700;
  color: #57534e;
  flex-shrink: 0;
}
.tq-checks-list li.passed .tq-check-icon {
  color: #10b981;
}

/* Left Footer */
.tq-left-footer {
  flex-shrink: 0;
  padding: 14px 24px;
  background: #1c1917;
  border-top: 1px solid #2e2a26;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
}
.tq-shortcut-hint {
  font-size: 0.78rem;
  color: #a8a29e;
}
.tq-shortcut-hint code {
  background: #292524;
  padding: 2px 5px;
  border-radius: 4px;
  color: #e7e5e4;
}
.tq-next-btn {
  padding: 9px 18px;
  border-radius: 8px;
  border: 1px solid #332e2a;
  background: #292524;
  color: #78716c;
  font-size: 0.88rem;
  font-weight: 600;
  cursor: not-allowed;
  transition: all 0.2s ease;
}
.tq-next-btn.ready {
  background: #10b981;
  border-color: #10b981;
  color: #052e16;
  cursor: pointer;
  box-shadow: 0 0 20px rgba(16, 185, 129, 0.35);
}
.tq-next-btn.ready:hover {
  background: #34d399;
}

/* Right Panel — Paper Desk */
.tq-right {
  display: flex;
  flex-direction: column;
  min-height: 0;
  background-color: #efeae2;
  background-image: radial-gradient(#d6cfc2 1px, transparent 1px);
  background-size: 18px 18px;
}
.tq-stage-toolbar {
  flex-shrink: 0;
  min-height: 48px;
  padding: 8px 18px;
  background: #f7f4ef;
  border-bottom: 1px solid #dfd8cd;
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  color: #292524;
}
.tq-mode-switch {
  display: inline-flex;
  background: #e7e1d7;
  padding: 3px;
  border-radius: 8px;
}
.tq-mode-btn {
  border: none;
  background: transparent;
  color: #57534e;
  font-size: 0.8rem;
  font-weight: 600;
  padding: 5px 12px;
  border-radius: 6px;
  cursor: pointer;
  transition: all 0.15s;
}
.tq-mode-btn.active {
  background: #ffffff;
  color: #1c1917;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.08);
}

.tq-sim-control {
  display: flex;
  align-items: center;
  gap: 10px;
  font-size: 0.8rem;
  color: #44403c;
}
.tq-seg-group {
  display: inline-flex;
  border: 1px solid #d6cfc2;
  border-radius: 6px;
  overflow: hidden;
}
.tq-seg-btn {
  border: none;
  background: #fff;
  color: #57534e;
  padding: 4px 9px;
  font-size: 0.76rem;
  font-family: ui-monospace, SFMono-Regular, Menlo, monospace;
  cursor: pointer;
}
.tq-seg-btn + .tq-seg-btn {
  border-left: 1px solid #d6cfc2;
}
.tq-seg-btn.active {
  background: #1c1917;
  color: #faf8f5;
}
.tq-range {
  width: 130px;
  accent-color: var(--tq-accent, #d97706);
}
.tq-fluid-badge {
  font-family: ui-monospace, SFMono-Regular, Menlo, monospace;
  font-size: 0.76rem;
  background: #1c1917;
  color: #fbbf24;
  padding: 3px 8px;
  border-radius: 5px;
}
.tq-xray-btn {
  border: 1px solid #d6cfc2;
  background: #ffffff;
  color: #44403c;
  font-size: 0.78rem;
  font-weight: 600;
  padding: 5px 11px;
  border-radius: 7px;
  cursor: pointer;
  transition: all 0.15s;
}
.tq-xray-btn.active {
  background: #1c1917;
  border-color: #1c1917;
  color: #fbbf24;
}

.tq-stage-canvas {
  flex: 1;
  min-height: 0;
  overflow: auto;
  display: flex;
  justify-content: center;
  align-items: stretch;
  padding: 24px;
}
.tq-frame-shell {
  display: flex;
  flex-direction: column;
  background: #faf8f5;
  border-radius: 14px;
  border: 1px solid #d8d0c4;
  box-shadow: 0 16px 40px rgba(28, 25, 23, 0.1);
  overflow: hidden;
  transition: width 0.15s ease;
}
.tq-ref-banner {
  background: #fef3c7;
  color: #92400e;
  font-size: 0.78rem;
  font-weight: 600;
  padding: 7px 14px;
  text-align: center;
  border-bottom: 1px solid #fde68a;
}
.tq-iframe {
  width: 100%;
  flex: 1;
  min-height: 360px;
  border: none;
  background: #faf8f5;
}

/* Victory Modal */
.tq-modal-backdrop {
  position: fixed;
  inset: 0;
  background: rgba(0, 0, 0, 0.65);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 50;
  padding: 20px;
}
.tq-modal {
  max-width: 460px;
  width: 100%;
  background: #1c1917;
  border: 1px solid #332e2a;
  border-radius: 16px;
  padding: 28px;
  text-align: center;
  box-shadow: 0 24px 60px rgba(0, 0, 0, 0.6);
}
.tq-modal-badge {
  display: inline-block;
  padding: 4px 12px;
  border-radius: 99px;
  background: rgba(16, 185, 129, 0.16);
  color: #34d399;
  font-size: 0.78rem;
  font-weight: 700;
  margin-bottom: 12px;
}
.tq-modal h2 {
  margin: 0 0 10px;
  font-family: Georgia, serif;
  font-size: 1.6rem;
  color: #faf8f5;
}
.tq-modal p {
  margin: 0 0 22px;
  font-size: 0.92rem;
  line-height: 1.6;
  color: #d6d3d1;
}
.tq-modal-actions {
  display: flex;
  justify-content: center;
  gap: 10px;
  flex-wrap: wrap;
}
.tq-modal-primary {
  padding: 10px 18px;
  border-radius: 8px;
  background: var(--tq-accent, #d97706);
  color: #141210;
  font-weight: 700;
  font-size: 0.88rem;
  text-decoration: none;
}
.tq-modal-secondary {
  padding: 10px 18px;
  border-radius: 8px;
  border: 1px solid #44403c;
  background: transparent;
  color: #e7e5e4;
  font-weight: 600;
  font-size: 0.88rem;
  cursor: pointer;
}
.tq-modal-secondary:hover {
  background: #292524;
}

/* =========================================================================
   THEME 1: SelectorQuest — DOM-Сканер / Dark Terminal
   ========================================================================= */
.tq-root[data-theme='selectors'] {
  background: #070b14;
  color: #e2e8f0;
}
.tq-root[data-theme='selectors'] .tq-header,
.tq-root[data-theme='selectors'] .tq-left-footer,
.tq-root[data-theme='selectors'] .tq-editor-bar,
.tq-root[data-theme='selectors'] .tq-html-peek-bar,
.tq-root[data-theme='selectors'] .tq-checks-box,
.tq-root[data-theme='selectors'] .tq-drawer,
.tq-root[data-theme='selectors'] .tq-switcher-menu,
.tq-root[data-theme='selectors'] .tq-modal {
  background: #0d1324;
  border-color: #1e293b;
}
.tq-root[data-theme='selectors'] .tq-left {
  background: #090e1c;
  border-right-color: #1e293b;
}
.tq-root[data-theme='selectors'] .tq-title {
  font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace;
  letter-spacing: -0.02em;
  color: #f8fafc;
}
.tq-root[data-theme='selectors'] .tq-task-box {
  background: #11182e;
  border-left-color: #a855f7;
}
.tq-root[data-theme='selectors'] .tq-task-label,
.tq-root[data-theme='selectors'] .tq-level-num {
  color: #c084fc;
}
.tq-root[data-theme='selectors'] .tq-badge-cat {
  background: rgba(168, 85, 247, 0.16);
  color: #d8b4fe;
  border-color: rgba(168, 85, 247, 0.35);
}
.tq-root[data-theme='selectors'] .tq-editor-card,
.tq-root[data-theme='selectors'] .tq-html-peek,
.tq-root[data-theme='selectors'] .tq-level-card {
  background: #060913;
  border-color: #1e293b;
}
.tq-root[data-theme='selectors'] .tq-nav-btn,
.tq-root[data-theme='selectors'] .tq-level-pill,
.tq-root[data-theme='selectors'] .tq-mini-btn {
  background: #131c33;
  border-color: #24324d;
}
.tq-root[data-theme='selectors'] .tq-right {
  background-color: #0b1120;
  background-image:
    linear-gradient(rgba(34, 211, 238, 0.06) 1px, transparent 1px),
    linear-gradient(90deg, rgba(34, 211, 238, 0.06) 1px, transparent 1px);
  background-size: 28px 28px;
}
.tq-root[data-theme='selectors'] .tq-stage-toolbar {
  background: #0f172a;
  border-bottom-color: #1e293b;
  color: #cbd5e1;
}
.tq-root[data-theme='selectors'] .tq-mode-switch {
  background: #1e293b;
}
.tq-root[data-theme='selectors'] .tq-mode-btn {
  color: #94a3b8;
}
.tq-root[data-theme='selectors'] .tq-mode-btn.active {
  background: #a855f7;
  color: #ffffff;
}
.tq-root[data-theme='selectors'] .tq-frame-shell {
  border-color: rgba(168, 85, 247, 0.4);
  box-shadow: 0 0 0 1px rgba(34, 211, 238, 0.15), 0 20px 50px rgba(0, 0, 0, 0.55);
}

/* =========================================================================
   THEME 2: BoxQuest — Інженерний Blueprint (креслення)
   ========================================================================= */
.tq-root[data-theme='box-model'] {
  background: #091526;
  color: #e0f2fe;
}
.tq-root[data-theme='box-model'] .tq-header,
.tq-root[data-theme='box-model'] .tq-left-footer,
.tq-root[data-theme='box-model'] .tq-editor-bar,
.tq-root[data-theme='box-model'] .tq-checks-box,
.tq-root[data-theme='box-model'] .tq-drawer,
.tq-root[data-theme='box-model'] .tq-switcher-menu,
.tq-root[data-theme='box-model'] .tq-modal {
  background: #0f2138;
  border-color: #1e3a5f;
}
.tq-root[data-theme='box-model'] .tq-left {
  background: #0b192c;
  border-right-color: #1e3a5f;
}
.tq-root[data-theme='box-model'] .tq-title {
  font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace;
  color: #f0f9ff;
}
.tq-root[data-theme='box-model'] .tq-task-box {
  background: #122845;
  border-left-color: #38bdf8;
}
.tq-root[data-theme='box-model'] .tq-task-label,
.tq-root[data-theme='box-model'] .tq-level-num {
  color: #38bdf8;
}
.tq-root[data-theme='box-model'] .tq-badge-cat {
  background: rgba(14, 165, 233, 0.18);
  color: #7dd3fc;
  border-color: rgba(56, 189, 248, 0.35);
}
.tq-root[data-theme='box-model'] .tq-editor-card,
.tq-root[data-theme='box-model'] .tq-level-card {
  background: #07111f;
  border-color: #1e3a5f;
}
.tq-root[data-theme='box-model'] .tq-nav-btn,
.tq-root[data-theme='box-model'] .tq-level-pill,
.tq-root[data-theme='box-model'] .tq-mini-btn {
  background: #142c4c;
  border-color: #244775;
}
.tq-root[data-theme='box-model'] .tq-right {
  background-color: #e6f0fa;
  background-image:
    linear-gradient(rgba(2, 132, 199, 0.14) 1px, transparent 1px),
    linear-gradient(90deg, rgba(2, 132, 199, 0.14) 1px, transparent 1px),
    linear-gradient(rgba(2, 132, 199, 0.06) 1px, transparent 1px),
    linear-gradient(90deg, rgba(2, 132, 199, 0.06) 1px, transparent 1px);
  background-size: 100px 100px, 100px 100px, 20px 20px, 20px 20px;
}
.tq-root[data-theme='box-model'] .tq-stage-toolbar {
  background: #f0f7ff;
  border-bottom-color: #bfdbfe;
  color: #0c4a6e;
}
.tq-root[data-theme='box-model'] .tq-mode-switch {
  background: #dbeafe;
}
.tq-root[data-theme='box-model'] .tq-mode-btn.active {
  background: #0284c7;
  color: #ffffff;
}
.tq-root[data-theme='box-model'] .tq-frame-shell {
  border: 2px solid #7dd3fc;
  border-radius: 6px;
  box-shadow: 0 12px 32px rgba(2, 132, 199, 0.14);
}

/* =========================================================================
   THEME 3: SizeQuest — Швейцарська метрична студія (Swiss Grid + Ruler)
   ========================================================================= */
.tq-root[data-theme='sizing'] {
  background: #101214;
  color: #f4f4f5;
}
.tq-root[data-theme='sizing'] .tq-header,
.tq-root[data-theme='sizing'] .tq-left-footer,
.tq-root[data-theme='sizing'] .tq-editor-bar,
.tq-root[data-theme='sizing'] .tq-checks-box,
.tq-root[data-theme='sizing'] .tq-drawer,
.tq-root[data-theme='sizing'] .tq-switcher-menu,
.tq-root[data-theme='sizing'] .tq-modal {
  background: #16191d;
  border-color: #272b30;
}
.tq-root[data-theme='sizing'] .tq-left {
  background: #111316;
  border-right-color: #272b30;
}
.tq-root[data-theme='sizing'] .tq-title {
  font-family: system-ui, -apple-system, 'Helvetica Neue', sans-serif;
  font-weight: 800;
  letter-spacing: -0.025em;
}
.tq-root[data-theme='sizing'] .tq-task-box,
.tq-root[data-theme='sizing'] .tq-editor-card,
.tq-root[data-theme='sizing'] .tq-checks-box,
.tq-root[data-theme='sizing'] .tq-frame-shell {
  border-radius: 4px;
}
.tq-root[data-theme='sizing'] .tq-task-box {
  background: #1a1f24;
  border-left-color: #10b981;
}
.tq-root[data-theme='sizing'] .tq-task-label,
.tq-root[data-theme='sizing'] .tq-level-num {
  color: #34d399;
}
.tq-root[data-theme='sizing'] .tq-badge-cat {
  background: rgba(16, 185, 129, 0.15);
  color: #6ee7b7;
  border-color: rgba(16, 185, 129, 0.35);
}
.tq-root[data-theme='sizing'] .tq-right {
  background-color: #f4f5f6;
  background-image:
    linear-gradient(rgba(16, 185, 129, 0.08) 1px, transparent 1px),
    linear-gradient(90deg, rgba(16, 185, 129, 0.08) 1px, transparent 1px);
  background-size: 32px 32px;
}
.tq-root[data-theme='sizing'] .tq-stage-canvas {
  position: relative;
  padding-top: 34px;
}
.tq-ruler {
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  height: 18px;
  background:
    repeating-linear-gradient(
      90deg,
      #10b981 0,
      #10b981 1px,
      transparent 1px,
      transparent 80px
    ),
    repeating-linear-gradient(
      90deg,
      rgba(15, 23, 42, 0.25) 0,
      rgba(15, 23, 42, 0.25) 1px,
      transparent 1px,
      transparent 16px
    );
  background-size: 100% 100%, 100% 50%;
  background-position: bottom left, bottom left;
  background-repeat: no-repeat;
  background-color: #e7ecea;
  border-bottom: 1px solid #cbd5e1;
}
.tq-root[data-theme='sizing'] .tq-stage-toolbar {
  background: #ffffff;
  border-bottom-color: #d4d8dc;
}
.tq-root[data-theme='sizing'] .tq-mode-btn.active {
  background: #10b981;
  color: #052e16;
}
.tq-root[data-theme='sizing'] .tq-frame-shell {
  border: 1px solid #cbd5e1;
  box-shadow: 0 10px 28px rgba(15, 23, 42, 0.08);
}

/* =========================================================================
   THEME 4: ColorQuest — Chroma Studio / Колористична лабораторія
   ========================================================================= */
.tq-root[data-theme='colors'] {
  background: #140f18;
  color: #fdf4ff;
}
.tq-root[data-theme='colors'] .tq-header,
.tq-root[data-theme='colors'] .tq-left-footer,
.tq-root[data-theme='colors'] .tq-editor-bar,
.tq-root[data-theme='colors'] .tq-checks-box,
.tq-root[data-theme='colors'] .tq-drawer,
.tq-root[data-theme='colors'] .tq-switcher-menu,
.tq-root[data-theme='colors'] .tq-modal {
  background: #1d1524;
  border-color: #342642;
}
.tq-root[data-theme='colors'] .tq-left {
  background: #17111d;
  border-right-color: #342642;
}
.tq-root[data-theme='colors'] .tq-title {
  font-family: system-ui, -apple-system, 'Segoe UI', sans-serif;
  font-weight: 800;
  color: #fff1f2;
}
.tq-root[data-theme='colors'] .tq-task-box {
  background: #23192c;
  border-left-color: #ec4899;
}
.tq-root[data-theme='colors'] .tq-task-label,
.tq-root[data-theme='colors'] .tq-level-num {
  color: #f472b6;
}
.tq-root[data-theme='colors'] .tq-badge-cat {
  background: rgba(236, 72, 153, 0.16);
  color: #f9a8d4;
  border-color: rgba(236, 72, 153, 0.35);
}
.tq-root[data-theme='colors'] .tq-editor-card,
.tq-root[data-theme='colors'] .tq-level-card {
  background: #100b14;
  border-color: #342642;
}
.tq-root[data-theme='colors'] .tq-nav-btn,
.tq-root[data-theme='colors'] .tq-level-pill,
.tq-root[data-theme='colors'] .tq-mini-btn {
  background: #251b2f;
  border-color: #3e2d4f;
}
.tq-root[data-theme='colors'] .tq-right {
  background-color: #fdf2f8;
  background-image:
    radial-gradient(at 15% 15%, rgba(236, 72, 153, 0.14), transparent 50%),
    radial-gradient(at 85% 85%, rgba(168, 85, 247, 0.14), transparent 50%);
}
.tq-root[data-theme='colors'] .tq-stage-toolbar {
  background: #fff5fa;
  border-bottom-color: #fbcfe8;
  color: #831843;
}
.tq-root[data-theme='colors'] .tq-mode-switch {
  background: #fce7f3;
}
.tq-root[data-theme='colors'] .tq-mode-btn.active {
  background: #ec4899;
  color: #ffffff;
}
.tq-root[data-theme='colors'] .tq-frame-shell {
  border: 1px solid #f9a8d4;
  box-shadow: 0 18px 44px rgba(236, 72, 153, 0.14);
}

/* Curtain Overlay (ShadowLab) */
.tq-iframe-wrap {
  position: relative;
  flex: 1;
  display: flex;
  min-height: 360px;
}
.tq-iframe-ref {
  position: absolute;
  inset: 0;
  pointer-events: none;
}
.tq-curtain-line {
  position: absolute;
  top: 0;
  bottom: 0;
  width: 2px;
  background: #6366f1;
  box-shadow: 0 0 12px rgba(99, 102, 241, 0.8);
  pointer-events: none;
  z-index: 5;
}
.tq-curtain-tag {
  position: absolute;
  top: 10px;
  font-size: 10px;
  font-weight: 700;
  text-transform: uppercase;
  padding: 2px 6px;
  border-radius: 4px;
  background: #1e1b4b;
  color: #e0e7ff;
  white-space: nowrap;
}
.tq-ct-left { right: 8px; }
.tq-ct-right { left: 8px; background: #6366f1; color: #fff; }

/* =========================================================================
   THEME 5: ShadowLab — Темна фотостудія / Glass & Glow
   ========================================================================= */
.tq-root[data-theme='shadows'] {
  background: #0c0a14;
  color: #eef2ff;
}
.tq-root[data-theme='shadows'] .tq-header,
.tq-root[data-theme='shadows'] .tq-left-footer,
.tq-root[data-theme='shadows'] .tq-editor-bar,
.tq-root[data-theme='shadows'] .tq-checks-box,
.tq-root[data-theme='shadows'] .tq-drawer,
.tq-root[data-theme='shadows'] .tq-switcher-menu,
.tq-root[data-theme='shadows'] .tq-modal {
  background: #131122;
  border-color: #272344;
}
.tq-root[data-theme='shadows'] .tq-left {
  background: #0f0d1b;
  border-right-color: #272344;
}
.tq-root[data-theme='shadows'] .tq-task-box {
  background: #18152d;
  border-left-color: #6366f1;
}
.tq-root[data-theme='shadows'] .tq-task-label,
.tq-root[data-theme='shadows'] .tq-level-num {
  color: #818cf8;
}
.tq-root[data-theme='shadows'] .tq-badge-cat {
  background: rgba(99, 102, 241, 0.18);
  color: #a5b4fc;
  border-color: rgba(99, 102, 241, 0.4);
}
.tq-root[data-theme='shadows'] .tq-right {
  background-color: #141224;
  background-image: radial-gradient(circle at 50% 0%, rgba(99, 102, 241, 0.22), transparent 60%);
}
.tq-root[data-theme='shadows'] .tq-stage-toolbar {
  background: #1a1730;
  border-bottom-color: #2b274d;
  color: #e0e7ff;
}
.tq-root[data-theme='shadows'] .tq-mode-switch { background: #262244; }
.tq-root[data-theme='shadows'] .tq-mode-btn { color: #a5b4fc; }
.tq-root[data-theme='shadows'] .tq-mode-btn.active { background: #6366f1; color: #fff; }
.tq-root[data-theme='shadows'] .tq-frame-shell {
  border-color: #3730a3;
  box-shadow: 0 24px 60px rgba(0, 0, 0, 0.55);
}

/* =========================================================================
   THEME 6: FlexBots — Кібер-ангар (Froggy style)
   ========================================================================= */
.tq-root[data-theme='flexbox'] {
  background: #071311;
  color: #ecfdf5;
}
.tq-root[data-theme='flexbox'] .tq-header,
.tq-root[data-theme='flexbox'] .tq-left-footer,
.tq-root[data-theme='flexbox'] .tq-editor-bar,
.tq-root[data-theme='flexbox'] .tq-checks-box,
.tq-root[data-theme='flexbox'] .tq-drawer,
.tq-root[data-theme='flexbox'] .tq-switcher-menu,
.tq-root[data-theme='flexbox'] .tq-modal {
  background: #0d1f1c;
  border-color: #1a3a35;
}
.tq-root[data-theme='flexbox'] .tq-left {
  background: #091815;
  border-right-color: #1a3a35;
}
.tq-root[data-theme='flexbox'] .tq-title {
  font-family: ui-monospace, SFMono-Regular, Menlo, monospace;
}
.tq-root[data-theme='flexbox'] .tq-task-box {
  background: #112925;
  border-left-color: #14b8a6;
}
.tq-root[data-theme='flexbox'] .tq-task-label,
.tq-root[data-theme='flexbox'] .tq-level-num {
  color: #2dd4bf;
}
.tq-root[data-theme='flexbox'] .tq-badge-cat {
  background: rgba(20, 184, 166, 0.16);
  color: #5eead4;
  border-color: rgba(20, 184, 166, 0.4);
}
.tq-root[data-theme='flexbox'] .tq-right {
  background-color: #0b1c1a;
  background-image:
    radial-gradient(rgba(45, 212, 191, 0.12) 1px, transparent 1px);
  background-size: 20px 20px;
}
.tq-root[data-theme='flexbox'] .tq-stage-toolbar {
  background: #0f2522;
  border-bottom-color: #1d403a;
  color: #ccfbf1;
}
.tq-root[data-theme='flexbox'] .tq-mode-switch { background: #163631; }
.tq-root[data-theme='flexbox'] .tq-mode-btn { color: #99f6e4; }
.tq-root[data-theme='flexbox'] .tq-mode-btn.active { background: #14b8a6; color: #042f2e; }
.tq-root[data-theme='flexbox'] .tq-frame-shell {
  border: 2px solid #14b8a6;
  box-shadow: 0 0 36px rgba(20, 184, 166, 0.18);
}

/* =========================================================================
   THEME 7: GridCity — 2D-Карта міста (Grid Garden style)
   ========================================================================= */
.tq-root[data-theme='grid'] {
  background: #10140d;
  color: #f7fee7;
}
.tq-root[data-theme='grid'] .tq-header,
.tq-root[data-theme='grid'] .tq-left-footer,
.tq-root[data-theme='grid'] .tq-editor-bar,
.tq-root[data-theme='grid'] .tq-checks-box,
.tq-root[data-theme='grid'] .tq-drawer,
.tq-root[data-theme='grid'] .tq-switcher-menu,
.tq-root[data-theme='grid'] .tq-modal {
  background: #171e13;
  border-color: #2b3822;
}
.tq-root[data-theme='grid'] .tq-left {
  background: #12170f;
  border-right-color: #2b3822;
}
.tq-root[data-theme='grid'] .tq-task-box {
  background: #1d2617;
  border-left-color: #84cc16;
}
.tq-root[data-theme='grid'] .tq-task-label,
.tq-root[data-theme='grid'] .tq-level-num {
  color: #a3e635;
}
.tq-root[data-theme='grid'] .tq-badge-cat {
  background: rgba(132, 204, 22, 0.16);
  color: #bef264;
  border-color: rgba(132, 204, 22, 0.4);
}
.tq-root[data-theme='grid'] .tq-right {
  background-color: #edf3e4;
  background-image:
    linear-gradient(rgba(101, 163, 13, 0.12) 1px, transparent 1px),
    linear-gradient(90deg, rgba(101, 163, 13, 0.12) 1px, transparent 1px);
  background-size: 40px 40px;
}
.tq-root[data-theme='grid'] .tq-stage-toolbar {
  background: #f5f9ef;
  border-bottom-color: #d9e7c5;
  color: #365314;
}
.tq-root[data-theme='grid'] .tq-mode-switch { background: #e3efd2; }
.tq-root[data-theme='grid'] .tq-mode-btn.active { background: #65a30d; color: #fff; }
.tq-root[data-theme='grid'] .tq-frame-shell {
  border: 2px solid #84cc16;
  box-shadow: 0 16px 36px rgba(101, 163, 13, 0.14);
}

/* =========================================================================
   THEME 8: PosDetective — Нуарна дошка розслідувань (Case File)
   ========================================================================= */
.tq-root[data-theme='positioning'] {
  background: #140e0e;
  color: #fef2f2;
}
.tq-root[data-theme='positioning'] .tq-header,
.tq-root[data-theme='positioning'] .tq-left-footer,
.tq-root[data-theme='positioning'] .tq-editor-bar,
.tq-root[data-theme='positioning'] .tq-checks-box,
.tq-root[data-theme='positioning'] .tq-drawer,
.tq-root[data-theme='positioning'] .tq-switcher-menu,
.tq-root[data-theme='positioning'] .tq-modal {
  background: #1d1414;
  border-color: #3a2626;
}
.tq-root[data-theme='positioning'] .tq-left {
  background: #171010;
  border-right-color: #3a2626;
}
.tq-root[data-theme='positioning'] .tq-title {
  font-family: ui-monospace, SFMono-Regular, Menlo, monospace;
}
.tq-root[data-theme='positioning'] .tq-task-box {
  background: #251818;
  border-left-color: #ef4444;
}
.tq-root[data-theme='positioning'] .tq-task-label,
.tq-root[data-theme='positioning'] .tq-level-num {
  color: #f87171;
}
.tq-root[data-theme='positioning'] .tq-badge-cat {
  background: rgba(239, 68, 68, 0.18);
  color: #fca5a5;
  border-color: rgba(239, 68, 68, 0.4);
}
.tq-root[data-theme='positioning'] .tq-right {
  background-color: #f5efe6;
  background-image: radial-gradient(rgba(185, 28, 28, 0.12) 1px, transparent 1px);
  background-size: 16px 16px;
}
.tq-root[data-theme='positioning'] .tq-stage-toolbar {
  background: #fbf7f1;
  border-bottom-color: #e6d8c8;
  color: #7f1d1d;
}
.tq-root[data-theme='positioning'] .tq-mode-switch { background: #ede1d2; }
.tq-root[data-theme='positioning'] .tq-mode-btn.active { background: #dc2626; color: #fff; }
.tq-root[data-theme='positioning'] .tq-frame-shell {
  border: 2px solid #fca5a5;
  box-shadow: 0 16px 40px rgba(127, 29, 29, 0.12);
}

/* =========================================================================
   THEME 9: MotionStudio — Монтажна кіностудія
   ========================================================================= */
.tq-root[data-theme='motion'] {
  background: #121016;
  color: #fff7ed;
}
.tq-root[data-theme='motion'] .tq-header,
.tq-root[data-theme='motion'] .tq-left-footer,
.tq-root[data-theme='motion'] .tq-editor-bar,
.tq-root[data-theme='motion'] .tq-checks-box,
.tq-root[data-theme='motion'] .tq-drawer,
.tq-root[data-theme='motion'] .tq-switcher-menu,
.tq-root[data-theme='motion'] .tq-modal {
  background: #1b1721;
  border-color: #322a3d;
}
.tq-root[data-theme='motion'] .tq-left {
  background: #15121a;
  border-right-color: #322a3d;
}
.tq-root[data-theme='motion'] .tq-task-box {
  background: #221c2a;
  border-left-color: #f97316;
}
.tq-root[data-theme='motion'] .tq-task-label,
.tq-root[data-theme='motion'] .tq-level-num {
  color: #fb923c;
}
.tq-root[data-theme='motion'] .tq-badge-cat {
  background: rgba(249, 115, 22, 0.18);
  color: #fdba74;
  border-color: rgba(249, 115, 22, 0.4);
}
.tq-root[data-theme='motion'] .tq-right {
  background-color: #16131d;
  background-image:
    linear-gradient(rgba(249, 115, 22, 0.08) 1px, transparent 1px),
    linear-gradient(90deg, rgba(249, 115, 22, 0.08) 1px, transparent 1px);
  background-size: 24px 24px;
}
.tq-root[data-theme='motion'] .tq-stage-toolbar {
  background: #1e1926;
  border-bottom-color: #322a3d;
  color: #fed7aa;
}
.tq-root[data-theme='motion'] .tq-mode-switch { background: #2a2334; }
.tq-root[data-theme='motion'] .tq-mode-btn { color: #fdba74; }
.tq-root[data-theme='motion'] .tq-mode-btn.active { background: #f97316; color: #1c0a00; }
.tq-root[data-theme='motion'] .tq-frame-shell {
  border: 2px solid #ea580c;
  box-shadow: 0 20px 50px rgba(0, 0, 0, 0.55);
}

/* =========================================================================
   THEME 10: ResponsiveLab — Лабораторія пристроїв
   ========================================================================= */
.tq-root[data-theme='responsive'] {
  background: #0b1319;
  color: #ecfeff;
}
.tq-root[data-theme='responsive'] .tq-header,
.tq-root[data-theme='responsive'] .tq-left-footer,
.tq-root[data-theme='responsive'] .tq-editor-bar,
.tq-root[data-theme='responsive'] .tq-checks-box,
.tq-root[data-theme='responsive'] .tq-drawer,
.tq-root[data-theme='responsive'] .tq-switcher-menu,
.tq-root[data-theme='responsive'] .tq-modal {
  background: #101c24;
  border-color: #1e3545;
}
.tq-root[data-theme='responsive'] .tq-left {
  background: #0d171f;
  border-right-color: #1e3545;
}
.tq-root[data-theme='responsive'] .tq-task-box {
  background: #13232e;
  border-left-color: #06b6d4;
}
.tq-root[data-theme='responsive'] .tq-task-label,
.tq-root[data-theme='responsive'] .tq-level-num {
  color: #22d3ee;
}
.tq-root[data-theme='responsive'] .tq-badge-cat {
  background: rgba(6, 182, 212, 0.16);
  color: #67e8f9;
  border-color: rgba(6, 182, 212, 0.4);
}
.tq-root[data-theme='responsive'] .tq-right {
  background-color: #e6f4f8;
  background-image: radial-gradient(rgba(6, 182, 212, 0.25) 1px, transparent 1px);
  background-size: 18px 18px;
}
.tq-root[data-theme='responsive'] .tq-stage-toolbar {
  background: #f0fafc;
  border-bottom-color: #bae6fd;
  color: #164e63;
}
.tq-root[data-theme='responsive'] .tq-mode-switch { background: #cffafe; }
.tq-root[data-theme='responsive'] .tq-mode-btn.active { background: #0891b2; color: #fff; }
.tq-root[data-theme='responsive'] .tq-frame-shell {
  border: 3px solid #0891b2;
  border-radius: 18px;
  box-shadow: 0 18px 40px rgba(8, 145, 178, 0.18);
}

/* =========================================================================
   THEME 11: ModernCSS — Електричний неон майбутнього
   ========================================================================= */
.tq-root[data-theme='modern'] {
  background: #090b16;
  color: #eff6ff;
}
.tq-root[data-theme='modern'] .tq-header,
.tq-root[data-theme='modern'] .tq-left-footer,
.tq-root[data-theme='modern'] .tq-editor-bar,
.tq-root[data-theme='modern'] .tq-checks-box,
.tq-root[data-theme='modern'] .tq-drawer,
.tq-root[data-theme='modern'] .tq-switcher-menu,
.tq-root[data-theme='modern'] .tq-modal {
  background: #101428;
  border-color: #232b4f;
}
.tq-root[data-theme='modern'] .tq-left {
  background: #0c0f1f;
  border-right-color: #232b4f;
}
.tq-root[data-theme='modern'] .tq-task-box {
  background: #151b36;
  border-left-color: #3b82f6;
}
.tq-root[data-theme='modern'] .tq-task-label,
.tq-root[data-theme='modern'] .tq-level-num {
  color: #60a5fa;
}
.tq-root[data-theme='modern'] .tq-badge-cat {
  background: rgba(59, 130, 246, 0.18);
  color: #93c5fd;
  border-color: rgba(59, 130, 246, 0.45);
}
.tq-root[data-theme='modern'] .tq-right {
  background-color: #eef2ff;
  background-image:
    radial-gradient(at 10% 10%, rgba(59, 130, 246, 0.14), transparent 50%),
    radial-gradient(at 90% 90%, rgba(163, 230, 53, 0.16), transparent 50%);
}
.tq-root[data-theme='modern'] .tq-stage-toolbar {
  background: #f5f7ff;
  border-bottom-color: #c7d2fe;
  color: #1e3a8a;
}
.tq-root[data-theme='modern'] .tq-mode-switch { background: #e0e7ff; }
.tq-root[data-theme='modern'] .tq-mode-btn.active { background: #2563eb; color: #fff; }
.tq-root[data-theme='modern'] .tq-frame-shell {
  border: 2px solid #60a5fa;
}

/* =========================================================================
   THEME 12: FormClinic — Висококонтрастна клініка A11y (WCAG AAA)
   ========================================================================= */
.tq-root[data-theme='forms'] {
  background: #0f1419;
  color: #fefce8;
}
.tq-root[data-theme='forms'] .tq-header,
.tq-root[data-theme='forms'] .tq-left-footer,
.tq-root[data-theme='forms'] .tq-editor-bar,
.tq-root[data-theme='forms'] .tq-checks-box,
.tq-root[data-theme='forms'] .tq-drawer,
.tq-root[data-theme='forms'] .tq-switcher-menu,
.tq-root[data-theme='forms'] .tq-modal {
  background: #171e26;
  border-color: #2c3845;
}
.tq-root[data-theme='forms'] .tq-left {
  background: #12181f;
  border-right-color: #2c3845;
}
.tq-root[data-theme='forms'] .tq-task-box {
  background: #1c242e;
  border-left-color: #eab308;
}
.tq-root[data-theme='forms'] .tq-task-label,
.tq-root[data-theme='forms'] .tq-level-num {
  color: #facc15;
}
.tq-root[data-theme='forms'] .tq-badge-cat {
  background: rgba(234, 179, 8, 0.18);
  color: #fde047;
  border-color: rgba(234, 179, 8, 0.45);
}
.tq-root[data-theme='forms'] .tq-right {
  background-color: #f8fafc;
  background-image: radial-gradient(rgba(15, 23, 42, 0.12) 1px, transparent 1px);
  background-size: 18px 18px;
}
.tq-root[data-theme='forms'] .tq-stage-toolbar {
  background: #ffffff;
  border-bottom-color: #cbd5e1;
  color: #0f172a;
}
.tq-root[data-theme='forms'] .tq-mode-switch { background: #e2e8f0; }
.tq-root[data-theme='forms'] .tq-mode-btn.active { background: #eab308; color: #0f172a; }
.tq-root[data-theme='forms'] .tq-frame-shell {
  border: 2px solid #0f172a;
}

/* ==========================================================================
   APPLE DESIGN UNIFIED OVERRIDE (Light + Dark + Subtle Game Tint)
   ========================================================================== */
.tq-root.ag-shell {
  background: var(--ag-bg) !important;
  color: var(--ag-text) !important;
  font-family: var(--ag-font-sans) !important;
}

.tq-root.ag-shell .tq-header {
  background: var(--ag-chrome) !important;
  border-bottom: 1px solid var(--ag-border) !important;
  color: var(--ag-text) !important;
  height: 54px;
  padding: 0 16px;
}

.tq-root.ag-shell .tq-header-right {
  display: flex;
  align-items: center;
  gap: 8px;
}

.tq-root.ag-shell .tq-back-link,
.tq-root.ag-shell .tq-brand-btn,
.tq-root.ag-shell .tq-level-pill,
.tq-root.ag-shell .tq-nav-btn,
.tq-root.ag-shell .tq-mini-btn,
.tq-root.ag-shell .tq-mode-btn,
.tq-root.ag-shell .tq-seg-btn {
  transition: transform 110ms ease-out, background-color 140ms ease, border-color 140ms ease, color 140ms ease, box-shadow 150ms ease;
}

.tq-root.ag-shell .tq-back-link:active,
.tq-root.ag-shell .tq-brand-btn:active,
.tq-root.ag-shell .tq-level-pill:active,
.tq-root.ag-shell .tq-nav-btn:active:not(:disabled),
.tq-root.ag-shell .tq-mini-btn:active,
.tq-root.ag-shell .tq-mode-btn:active,
.tq-root.ag-shell .tq-seg-btn:active,
.tq-root.ag-shell .tq-next-btn:active:not(:disabled) {
  transform: scale(0.97);
}

.tq-root.ag-shell .tq-back-link {
  color: var(--ag-text-2) !important;
  background: transparent;
  padding: 6px 10px;
  border-radius: 9px;
  font-weight: 500;
}

.tq-root.ag-shell .tq-back-link:hover {
  color: var(--ag-text) !important;
  background: var(--ag-surface-2) !important;
}

.tq-root.ag-shell .tq-divider {
  background: var(--ag-border) !important;
}

.tq-root.ag-shell .tq-brand-btn {
  background: var(--ag-surface) !important;
  border: 1px solid var(--ag-border) !important;
  border-radius: 10px !important;
  color: var(--ag-text) !important;
  box-shadow: var(--ag-shadow-sm);
}

.tq-root.ag-shell .tq-brand-btn:hover {
  border-color: var(--ag-border-strong) !important;
}

.tq-root.ag-shell .tq-brand-mark {
  background: var(--ag-tint) !important;
  color: #ffffff !important;
  border-radius: 7px !important;
  box-shadow: 0 2px 6px color-mix(in srgb, var(--ag-tint) 35%, transparent);
}

.tq-root.ag-shell .tq-brand-sub {
  color: var(--ag-text-3) !important;
}

.tq-root.ag-shell .tq-nav-btn,
.tq-root.ag-shell .tq-level-pill {
  background: var(--ag-surface) !important;
  border: 1px solid var(--ag-border) !important;
  color: var(--ag-text) !important;
  border-radius: 10px !important;
  box-shadow: var(--ag-shadow-sm);
}

.tq-root.ag-shell .tq-level-num {
  color: var(--ag-tint) !important;
  font-weight: 700;
}

.tq-root.ag-shell .tq-progress-text {
  color: var(--ag-text-2) !important;
  font-variant-numeric: tabular-nums;
}

.tq-root.ag-shell .tq-progress-bar {
  background: var(--ag-border) !important;
  border-radius: 999px;
}

.tq-root.ag-shell .tq-progress-fill {
  background: var(--ag-tint) !important;
  transition: width 320ms var(--ag-spring);
}

/* Popovers (Game Switcher & Level Drawer) */
.tq-root.ag-shell .tq-switcher-menu,
.tq-root.ag-shell .tq-drawer,
.tq-root.ag-shell .tq-modal {
  background: var(--ag-popover) !important;
  border: 1px solid var(--ag-border) !important;
  color: var(--ag-text) !important;
  box-shadow: var(--ag-shadow-popover) !important;
  border-radius: 16px !important;
}

.tq-root.ag-shell .tq-switcher-head {
  border-bottom: 1px solid var(--ag-border) !important;
  color: var(--ag-text-2) !important;
}

.tq-root.ag-shell .tq-switcher-item {
  color: var(--ag-text) !important;
  border-radius: 10px !important;
}

.tq-root.ag-shell .tq-switcher-item:hover {
  background: color-mix(in srgb, var(--ag-tint) 9%, transparent) !important;
}

.tq-root.ag-shell .tq-switcher-item.active {
  background: color-mix(in srgb, var(--ag-tint) 14%, transparent) !important;
}

.tq-root.ag-shell .tq-sw-sub,
.tq-root.ag-shell .tq-sw-prog {
  color: var(--ag-text-3) !important;
}

.tq-root.ag-shell .tq-level-card {
  background: var(--ag-surface) !important;
  border: 1px solid var(--ag-border) !important;
  border-radius: 12px !important;
  color: var(--ag-text) !important;
  box-shadow: var(--ag-shadow-sm);
}

.tq-root.ag-shell .tq-level-card.active {
  border-color: var(--ag-tint) !important;
  box-shadow: 0 0 0 2px color-mix(in srgb, var(--ag-tint) 24%, transparent) !important;
}

.tq-root.ag-shell .tq-level-card.done {
  border-color: color-mix(in srgb, var(--ag-success) 45%, var(--ag-border)) !important;
}

.tq-root.ag-shell .tq-lc-cat {
  color: var(--ag-text-3) !important;
}

/* Split Workspace */
.tq-root.ag-shell .tq-main {
  display: flex !important;
  flex-direction: row !important;
}

.tq-root.ag-shell .tq-left {
  background: var(--ag-surface) !important;
  border-right: 1px solid var(--ag-border) !important;
  color: var(--ag-text) !important;
  flex-shrink: 0;
  min-width: 320px;
}

.tq-root.ag-shell .tq-right {
  flex: 1 1 0% !important;
  min-width: 300px;
  background:
    radial-gradient(620px circle at 16% 0%, color-mix(in srgb, var(--ag-tint) 11%, transparent), transparent 65%),
    var(--ag-bg) !important;
  background-image:
    radial-gradient(620px circle at 16% 0%, color-mix(in srgb, var(--ag-tint) 11%, transparent), transparent 65%) !important;
}

.tq-root.ag-shell .tq-title {
  color: var(--ag-text) !important;
  font-family: var(--ag-font-sans) !important;
  font-size: 1.4rem !important;
  font-weight: 700 !important;
  letter-spacing: -0.025em !important;
  line-height: 1.18 !important;
  font-optical-sizing: auto;
}

.tq-root.ag-shell .tq-story {
  color: var(--ag-text-2) !important;
  line-height: 1.55 !important;
}

.tq-root.ag-shell .tq-badge-cat {
  background: color-mix(in srgb, var(--ag-tint) 12%, transparent) !important;
  color: var(--ag-tint) !important;
  border: 1px solid color-mix(in srgb, var(--ag-tint) 28%, transparent) !important;
  border-radius: 999px !important;
  letter-spacing: 0.03em;
}

.tq-root.ag-shell .tq-badge-diff {
  background: var(--ag-surface-2) !important;
  color: var(--ag-text-2) !important;
  border: 1px solid var(--ag-border) !important;
  border-radius: 999px !important;
}

.tq-root.ag-shell .tq-badge-done {
  background: var(--ag-success-bg) !important;
  color: var(--ag-success-fg) !important;
  border: 1px solid color-mix(in srgb, var(--ag-success) 35%, transparent) !important;
  border-radius: 999px !important;
}

.tq-root.ag-shell .tq-task-box {
  background: color-mix(in srgb, var(--ag-tint) 6%, var(--ag-surface-2)) !important;
  border: 1px solid color-mix(in srgb, var(--ag-tint) 18%, var(--ag-border)) !important;
  border-left: 3px solid var(--ag-tint) !important;
  border-radius: 12px !important;
  color: var(--ag-text) !important;
}

.tq-root.ag-shell .tq-task-label {
  color: var(--ag-tint) !important;
  letter-spacing: 0.06em;
}

.tq-root.ag-shell .tq-task-text {
  color: var(--ag-text) !important;
}

/* Editor Card (always crisp Xcode-dark code surface for syntax legibility) */
.tq-root.ag-shell .tq-editor-card,
.tq-root.ag-shell .tq-html-peek {
  background: var(--ag-code-bg) !important;
  border: 1px solid var(--ag-border) !important;
  border-radius: 14px !important;
  box-shadow: var(--ag-shadow-sm);
  overflow: hidden;
}

.tq-root.ag-shell .tq-editor-bar,
.tq-root.ag-shell .tq-html-peek-bar {
  background: var(--ag-code-header) !important;
  border-bottom: 1px solid var(--ag-code-border) !important;
}

.tq-root.ag-shell .tq-mini-btn {
  background: rgba(255, 255, 255, 0.08) !important;
  border: 1px solid rgba(255, 255, 255, 0.12) !important;
  color: #e5e5ea !important;
  border-radius: 8px !important;
}

.tq-root.ag-shell .tq-mini-btn:hover {
  background: rgba(255, 255, 255, 0.14) !important;
}

/* Criteria Checklist */
.tq-root.ag-shell .tq-criteria-box {
  background: var(--ag-surface-2) !important;
  border: 1px solid var(--ag-border) !important;
  border-radius: 14px !important;
}

.tq-root.ag-shell .tq-criteria-head {
  color: var(--ag-text-2) !important;
}

.tq-root.ag-shell .tq-criterion {
  background: var(--ag-surface) !important;
  border: 1px solid var(--ag-border) !important;
  border-radius: 10px !important;
  color: var(--ag-text-2) !important;
  transition: background-color 180ms ease, border-color 180ms ease, color 180ms ease;
}

.tq-root.ag-shell .tq-criterion.passed {
  background: var(--ag-success-bg) !important;
  border-color: color-mix(in srgb, var(--ag-success) 38%, transparent) !important;
  color: var(--ag-text) !important;
}

.tq-root.ag-shell .tq-left-footer {
  background: var(--ag-chrome) !important;
  backdrop-filter: blur(18px) saturate(180%);
  -webkit-backdrop-filter: blur(18px) saturate(180%);
  border-top: 1px solid var(--ag-border) !important;
}

.tq-root.ag-shell .tq-next-btn {
  border-radius: 11px !important;
  font-weight: 600 !important;
}

.tq-root.ag-shell .tq-next-btn.ready {
  background: var(--ag-tint) !important;
  color: #ffffff !important;
  box-shadow: 0 6px 18px color-mix(in srgb, var(--ag-tint) 38%, transparent) !important;
}

/* Preview Stage & Toolbar */
.tq-root.ag-shell .tq-stage-toolbar {
  background: var(--ag-chrome) !important;
  border-bottom: 1px solid var(--ag-border) !important;
  color: var(--ag-text) !important;
}

.tq-root.ag-shell .tq-mode-switch,
.tq-root.ag-shell .tq-seg-group {
  background: var(--ag-surface-2) !important;
  border: 1px solid var(--ag-border) !important;
  border-radius: 10px !important;
  padding: 3px !important;
}

.tq-root.ag-shell .tq-mode-btn,
.tq-root.ag-shell .tq-seg-btn {
  color: var(--ag-text-2) !important;
  border-radius: 7px !important;
}

.tq-root.ag-shell .tq-mode-btn.active,
.tq-root.ag-shell .tq-seg-btn.active {
  background: var(--ag-surface) !important;
  color: var(--ag-text) !important;
  box-shadow: var(--ag-shadow-sm) !important;
}

.tq-root.ag-shell .tq-frame-shell {
  border: 1px solid var(--ag-border) !important;
  border-radius: 16px !important;
  box-shadow: var(--ag-shadow-md) !important;
  overflow: hidden;
  background: #ffffff;
}

.tq-root.ag-shell .tq-iframe-dragging {
  pointer-events: none;
}

@media (max-width: 960px) {
  .tq-root.ag-shell .tq-main {
    flex-direction: column !important;
  }
  .tq-root.ag-shell .tq-left {
    width: 100% !important;
    flex-basis: auto !important;
    min-width: 0;
  }
  .tq-root.ag-shell .tq-split-resizer {
    display: none !important;
  }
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
