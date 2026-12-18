<script setup lang="ts">
/** Спільна оболонка ігор: шапка, карта рівнів, редактор, критерії. Сцену передає гра. */
import { computed, nextTick, onBeforeUnmount, onMounted, ref, watch } from 'vue'
import '~/assets/css/apple-games.css'
import { CSS_QUEST_GAMES, type QuestGameMeta } from '~/composables/useCssQuestEngine'
import { HTML_QUEST_GAMES } from '~/composables/useHtmlQuestEngine'
import type { QuestSession, SessionLevel } from '~/composables/useQuestSession'
import { useGameSound } from '~/composables/useGameSound'
import { useGameTheme } from '~/composables/useGameTheme'

const props = defineProps<{
  game: QuestGameMeta
  levels: SessionLevel[]
  session: QuestSession
  highlighted: string
  fileName: string
  placeholder: string
  checksTitle: string
  lockedBefore?: string
  lockedAfter?: string
  victoryTitle: string
  victoryDescription: string
}>()

const { isMuted, toggleMute } = useGameSound()
const { gameTheme, toggleGameTheme } = useGameTheme()

const groups = [
  { title: 'HTML', games: HTML_QUEST_GAMES },
  { title: 'CSS', games: CSS_QUEST_GAMES },
]

const s = computed(() => props.session)
const level = computed(() => s.value.level)
const progress = computed(() => s.value.completedIds.length / props.levels.length)
const lineCount = computed(() => Math.max(props.lockedBefore ? 2 : 5, s.value.code.split('\n').length))
const firstLine = computed(() => props.lockedBefore ? props.lockedBefore.split('\n').length + 1 : 1)

// ---- Шари поверх гри ----
const menu = ref<'games' | 'levels' | null>(null)
const confirmReset = ref(false)
const pane = ref<'task' | 'result'>('task')

function toggle(name: 'games' | 'levels') {
  menu.value = menu.value === name ? null : name
  confirmReset.value = false
}

function pickLevel(index: number) {
  menu.value = null
  s.value.goTo(index)
}

function reset() {
  if (!confirmReset.value) {
    confirmReset.value = true
    return
  }
  menu.value = null
  confirmReset.value = false
  s.value.resetAll()
}

function onEscape(e: KeyboardEvent) {
  if (e.key !== 'Escape') return
  menu.value = null
  s.value.showVictory = false
}

watch(() => level.value.id, () => {
  pane.value = 'task'
  nextTick(() => scroller.value?.scrollTo({ top: 0 }))
})

const scroller = ref<HTMLElement | null>(null)

// ---- Редактор ----
function onEditorKeydown(e: KeyboardEvent) {
  const area = e.target as HTMLTextAreaElement
  if (e.key === 'Escape') {
    area.blur()
  }
  else if (e.key === 'Tab' && !e.shiftKey) {
    e.preventDefault()
    // insertText зберігає нативний Ctrl+Z
    document.execCommand('insertText', false, '  ')
  }
}

// ---- Поділ панелей ----
const SPLIT_KEY = 'kostyl-games-split'
const SPLIT = { min: 28, max: 68, initial: 44 }
const split = ref(SPLIT.initial)
const dragging = ref(false)
const main = ref<HTMLElement | null>(null)
let stopDrag: (() => void) | null = null

const clamp = (v: number) => Math.min(SPLIT.max, Math.max(SPLIT.min, v))

/** За межею панель піддається дедалі менше */
function rubberband(v: number) {
  const over = v - clamp(v)
  return clamp(v) + (over * 10 * 0.55) / (10 + 0.55 * Math.abs(over))
}

function commitSplit(v: number) {
  split.value = clamp(v)
  try {
    window.localStorage.setItem(SPLIT_KEY, String(split.value))
  }
  catch {
    // не критично
  }
  s.value.scheduleCheck()
}

function startDrag(e: PointerEvent) {
  const box = main.value
  const handle = e.currentTarget as HTMLElement
  if (!box || e.button !== 0) return
  e.preventDefault()
  handle.setPointerCapture(e.pointerId)
  dragging.value = true

  const rect = box.getBoundingClientRect()
  // зберігаємо зсув від точки захоплення, щоб панель не стрибала
  const offset = e.clientX - (rect.left + (split.value / 100) * rect.width)
  const move = (ev: PointerEvent) => {
    split.value = rubberband(((ev.clientX - offset - rect.left) / rect.width) * 100)
  }
  const up = () => {
    stopDrag?.()
    commitSplit(split.value)
  }
  stopDrag = () => {
    dragging.value = false
    handle.removeEventListener('pointermove', move)
    handle.removeEventListener('pointerup', up)
    handle.removeEventListener('pointercancel', up)
    stopDrag = null
  }
  handle.addEventListener('pointermove', move)
  handle.addEventListener('pointerup', up)
  handle.addEventListener('pointercancel', up)
}

onMounted(() => {
  const saved = Number(window.localStorage.getItem(SPLIT_KEY))
  if (saved) split.value = clamp(saved)
  window.addEventListener('keydown', onEscape)
})

onBeforeUnmount(() => {
  stopDrag?.()
  window.removeEventListener('keydown', onEscape)
})
</script>

<template>
  <div
    class="q-root ag-shell"
    :class="{ 'is-ready': session.ready, 'is-dragging': dragging }"
    :data-color-theme="gameTheme"
    :style="{ '--ag-tint': game.accent }"
  >
    <header class="q-header">
      <div class="q-group q-start">
        <NuxtLink :to="game.lessonRoute" class="q-btn q-quiet" title="До лекції" aria-label="До лекції">
          <UIcon name="i-lucide-arrow-left" />
          <span class="q-wide">До лекції</span>
        </NuxtLink>
        <button type="button" class="q-btn q-brand" :aria-expanded="menu === 'games'" @click="toggle('games')">
          <span class="q-mark"><UIcon :name="game.icon" /></span>
          <span class="q-brand-name">{{ game.name }}</span>
          <UIcon name="i-lucide-chevron-down" class="q-chevron" />
        </button>
      </div>

      <div class="q-group q-levelnav">
        <button type="button" class="q-btn q-square" :disabled="session.currentIdx === 0" aria-label="Попередній рівень" @click="session.goTo(session.currentIdx - 1)">
          <UIcon name="i-lucide-chevron-left" />
        </button>
        <button type="button" class="q-btn q-level-pill" :aria-expanded="menu === 'levels'" @click="toggle('levels')">
          <span class="q-level-num">{{ level.id }}/{{ levels.length }}</span>
          <span class="q-level-name">{{ level.title }}</span>
          <UIcon name="i-lucide-chevron-down" class="q-chevron" />
        </button>
        <button type="button" class="q-btn q-square" :disabled="session.currentIdx === levels.length - 1" aria-label="Наступний рівень" @click="session.goTo(session.currentIdx + 1)">
          <UIcon name="i-lucide-chevron-right" />
        </button>
      </div>

      <div class="q-group q-end">
        <span class="q-total" :title="`Пройдено ${session.completedIds.length} з ${levels.length}`">
          {{ session.completedIds.length }}/{{ levels.length }}
        </span>
        <button type="button" class="q-btn q-square" :aria-label="isMuted ? 'Увімкнути звук' : 'Вимкнути звук'" :title="isMuted ? 'Увімкнути звук' : 'Вимкнути звук'" @click="toggleMute">
          <UIcon :name="isMuted ? 'i-lucide-volume-x' : 'i-lucide-volume-2'" />
        </button>
        <button type="button" class="q-btn q-square" :aria-label="gameTheme === 'dark' ? 'Світла тема' : 'Темна тема'" :title="gameTheme === 'dark' ? 'Світла тема' : 'Темна тема'" @click="toggleGameTheme">
          <UIcon :name="gameTheme === 'dark' ? 'i-lucide-sun' : 'i-lucide-moon'" />
        </button>
      </div>

      <div class="q-track" role="progressbar" :aria-valuenow="Math.round(progress * 100)" aria-valuemin="0" aria-valuemax="100" aria-label="Прогрес гри">
        <span :style="{ transform: `scaleX(${progress})` }" />
      </div>
    </header>

    <div v-if="menu" class="q-scrim" :class="{ dim: menu === 'levels' }" @click="menu = null" />

    <Transition name="q-pop">
      <nav v-if="menu === 'games'" class="q-popover q-games" aria-label="Ігри">
        <div v-for="group in groups" :key="group.title">
          <div class="q-caption">{{ group.title }}</div>
          <NuxtLink
            v-for="g in group.games"
            :key="g.id"
            :to="g.route"
            prefetch-on="interaction"
            class="q-game"
            :class="{ active: g.id === game.id }"
            :style="{ '--ag-tint': g.accent }"
            @click="menu = null"
          >
            <span class="q-mark"><UIcon :name="g.icon" /></span>
            <span class="q-game-info">
              <strong>{{ g.name }}</strong>
              <small>{{ g.subtitle }}</small>
            </span>
            <span class="q-total">{{ session.allProgress[g.id] ?? 0 }}/{{ g.totalLevels }}</span>
          </NuxtLink>
        </div>
        <NuxtLink to="/games" class="q-game q-catalog">
          <UIcon name="i-lucide-layout-grid" />
          Каталог ігор
        </NuxtLink>
      </nav>
    </Transition>

    <Transition name="q-pop">
      <div v-if="menu === 'levels'" class="q-popover q-levels" role="dialog" aria-label="Карта рівнів">
        <div class="q-levels-head">
          <h2>Карта рівнів</h2>
          <button type="button" class="q-btn q-danger" @click="reset">
            {{ confirmReset ? 'Точно стерти прогрес і код?' : 'Скинути прогрес' }}
          </button>
        </div>
        <div class="q-level-grid">
          <button
            v-for="(lvl, idx) in levels"
            :key="lvl.id"
            type="button"
            class="q-level-card"
            :class="{ active: idx === session.currentIdx, done: session.completedIds.includes(lvl.id) }"
            :aria-current="idx === session.currentIdx"
            @click="pickLevel(idx)"
          >
            <span class="q-card-top">
              {{ lvl.id }}
              <UIcon v-if="session.completedIds.includes(lvl.id)" name="i-lucide-circle-check" aria-label="Пройдено" />
            </span>
            <strong>{{ lvl.title }}</strong>
            <small>{{ lvl.category }}</small>
          </button>
        </div>
      </div>
    </Transition>

    <div class="q-tabs" role="tablist">
      <div class="q-seg" :data-index="pane === 'task' ? 0 : 1">
        <button type="button" role="tab" :aria-selected="pane === 'task'" @click="pane = 'task'">Завдання</button>
        <button type="button" role="tab" :aria-selected="pane === 'result'" @click="pane = 'result'">
          Результат
          <span v-if="session.allPassed" class="q-dot" />
        </button>
      </div>
    </div>

    <main ref="main" class="q-main" :data-pane="pane">
      <section class="q-left" :style="{ '--q-split': `${split}%` }">
        <div ref="scroller" class="q-scroll">
          <div class="q-meta">
            <span class="q-chip q-chip-tint">{{ level.category }}</span>
            <span class="q-chip">{{ level.difficulty }}</span>
            <span v-if="session.completedIds.includes(level.id)" class="q-chip q-chip-done">
              <UIcon name="i-lucide-check" /> Пройдено
            </span>
          </div>

          <h1 class="q-title">{{ level.title }}</h1>
          <p class="q-story">{{ level.story }}</p>

          <div class="q-task">
            <div class="q-caption">Завдання</div>
            <p>{{ level.task }}</p>
          </div>

          <slot name="peek" />

          <div class="q-editor">
            <div class="q-editor-bar">
              <span>{{ fileName }}</span>
              <div class="q-group">
                <button type="button" class="q-mini" @click="session.setCode(level.initialCode)">
                  <UIcon name="i-lucide-rotate-ccw" /> Спочатку
                </button>
                <button v-if="session.revealedHints < level.hints.length" type="button" class="q-mini" @click="session.revealedHints++">
                  <UIcon name="i-lucide-lightbulb" /> Підказка {{ session.revealedHints }}/{{ level.hints.length }}
                </button>
                <button v-else type="button" class="q-mini" @click="session.setCode(level.solution)">
                  <UIcon name="i-lucide-wand-sparkles" /> Вставити рішення
                </button>
              </div>
            </div>

            <div class="q-code">
              <div v-if="lockedBefore" class="q-locked">
                <div class="q-gutter">
                  <span v-for="n in firstLine - 1" :key="n">{{ n }}</span>
                </div>
                <pre>{{ lockedBefore }}</pre>
              </div>
              <div class="q-code-row">
                <div class="q-gutter" aria-hidden="true">
                  <span v-for="n in lineCount" :key="n">{{ firstLine + n - 1 }}</span>
                </div>
                <div class="q-stack-wrap">
                  <div class="q-stack" :style="{ minHeight: `${lineCount * 1.65}em` }">
                    <pre aria-hidden="true" v-html="highlighted" />
                    <textarea
                      v-model="session.code"
                      spellcheck="false"
                      autocomplete="off"
                      autocorrect="off"
                      autocapitalize="off"
                      wrap="off"
                      :aria-label="`Код рівня: ${level.title}`"
                      :placeholder="placeholder"
                      @keydown="onEditorKeydown"
                    />
                  </div>
                </div>
              </div>
              <div v-if="lockedAfter" class="q-locked">
                <div class="q-gutter"><span>{{ firstLine + lineCount }}</span></div>
                <pre>{{ lockedAfter }}</pre>
              </div>
            </div>
          </div>

          <TransitionGroup v-if="session.revealedHints" tag="ul" name="q-rise" class="q-hints">
            <li v-for="h in level.hints.slice(0, session.revealedHints)" :key="h">{{ h }}</li>
          </TransitionGroup>

          <div class="q-checks" aria-live="polite">
            <div class="q-caption">{{ checksTitle }}</div>
            <ul class="q-checks-list">
              <li v-for="c in session.criteria" :key="c.label" :class="{ passed: c.passed }">
                <UIcon :name="c.passed ? 'i-lucide-circle-check' : 'i-lucide-circle'" class="q-check-icon" />
                <span>{{ c.label }}</span>
              </li>
            </ul>
          </div>
        </div>

        <footer class="q-footer">
          <span class="q-hint-text">
            <template v-if="session.allPassed">Готово! <kbd>⌘/Ctrl</kbd> + <kbd>Enter</kbd></template>
            <template v-else>Зміни застосовуються миттєво</template>
          </span>
          <button type="button" class="q-next" :disabled="!session.allPassed" @click="session.next()">
            {{ session.currentIdx < levels.length - 1 ? 'Наступний рівень' : session.completedIds.length === levels.length ? 'Завершити квест' : 'До пропущених' }}
            <UIcon name="i-lucide-arrow-right" />
          </button>
        </footer>
      </section>

      <div
        class="ag-resizer"
        :class="{ 'is-dragging': dragging }"
        role="separator"
        tabindex="0"
        aria-orientation="vertical"
        aria-label="Ширина панелі коду"
        :aria-valuenow="Math.round(split)"
        :aria-valuemin="SPLIT.min"
        :aria-valuemax="SPLIT.max"
        title="Перетягніть, щоб змінити пропорцію (подвійний клік скидає)"
        @pointerdown="startDrag"
        @dblclick="commitSplit(SPLIT.initial)"
        @keydown.left.prevent="commitSplit(split - 2)"
        @keydown.right.prevent="commitSplit(split + 2)"
      />

      <section class="q-right">
        <div class="q-toolbar">
          <div class="q-seg" :data-index="session.showSolution ? 1 : 0">
            <button type="button" :aria-selected="!session.showSolution" @click="session.showSolution = false">Ваш результат</button>
            <button type="button" :aria-selected="session.showSolution" @click="session.showSolution = true">Еталон</button>
          </div>
          <slot name="toolbar" />
        </div>
        <div class="q-canvas">
          <slot name="stage" />
        </div>
      </section>
    </main>

    <Transition name="q-modal">
      <div v-if="session.showVictory" class="q-modal-wrap" @click.self="session.showVictory = false">
        <div class="q-modal" role="dialog" aria-modal="true" :aria-label="victoryTitle">
          <span class="q-trophy"><UIcon name="i-lucide-trophy" /></span>
          <div class="q-caption">{{ session.completedIds.length }} / {{ levels.length }} рівнів пройдено</div>
          <h2>{{ victoryTitle }}</h2>
          <p>{{ victoryDescription }}</p>
          <NuxtLink :to="game.lessonRoute" class="q-next">Повернутися до лекції</NuxtLink>
          <div class="q-group">
            <NuxtLink to="/games" class="q-btn">Каталог ігор</NuxtLink>
            <button type="button" class="q-btn" @click="session.showVictory = false">Залишитися</button>
          </div>
        </div>
      </div>
    </Transition>
  </div>
</template>
