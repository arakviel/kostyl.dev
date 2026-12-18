/**
 * Спільна логіка HTML- та CSS-ігор: прогрес, навігація рівнями, перевірка, поділ панелей.
 */
import { computed, nextTick, onBeforeUnmount, onMounted, reactive, ref, watch } from 'vue'
import { CSS_QUEST_GAMES, type CheckCriterion, type QuestGameMeta } from './useCssQuestEngine'
import { HTML_QUEST_GAMES } from './useHtmlQuestEngine'
import { playCriterionTick, playLevelComplete } from './useGameSound'

export interface SessionLevel {
  id: number
  title: string
  category: string
  difficulty: string
  story: string
  task: string
  initialCode: string
  solution: string
  hints: string[]
}

interface SessionOptions<L extends SessionLevel> {
  game: QuestGameMeta
  levels: L[]
  /** Оновлює прев'ю; full = переписати документ повністю */
  render: (full: boolean) => void
  /** Перевіряє поточний код; виклик відбувається після завершення CSS-переходів */
  check: () => CheckCriterion[] | null
  previewDoc: () => Document | null
  /** Скидання контролів сцени перед новим рівнем */
  onLevelChange?: () => void
}

export function readCompleted(storageKey: string): number[] {
  try {
    const data = JSON.parse(window.localStorage.getItem(storageKey) || 'null')
    if (!Array.isArray(data?.completedIds)) return []
    return [...new Set<number>(data.completedIds.filter((id: unknown) => Number.isInteger(id)))]
  }
  catch {
    return []
  }
}

/** Чекає, доки в прев'ю закінчаться CSS-переходи: інакше геометрія міряється «на льоту» */
async function settle(doc: Document | null) {
  await new Promise(resolve => setTimeout(resolve, 30))
  const running = doc?.getAnimations?.().filter(a => a.constructor.name === 'CSSTransition') ?? []
  if (!running.length) return
  await Promise.race([
    Promise.allSettled(running.map(a => a.finished)),
    new Promise(resolve => setTimeout(resolve, 1500)),
  ])
}

export function useQuestSession<L extends SessionLevel>(options: SessionOptions<L>) {
  const { game, levels } = options

  const currentIdx = ref(0)
  const userCodes = ref<Record<number, string>>({})
  const completedIds = ref<number[]>([])
  const criteria = ref<CheckCriterion[]>([])
  const revealedHints = ref(0)
  const showSolution = ref(false)
  const showVictory = ref(false)
  const allProgress = ref<Record<string, number>>({})
  const ready = ref(false)

  const level = computed(() => levels[currentIdx.value]!)
  const code = computed({
    get: () => userCodes.value[level.value.id] ?? level.value.initialCode,
    set: (value: string) => {
      userCodes.value[level.value.id] = value
      showSolution.value = false
      save()
    },
  })
  const allPassed = computed(() => criteria.value.length > 0 && criteria.value.every(c => c.passed))

  let checkSeq = 0
  /** null = перша перевірка рівня, звуку за вже виконані критерії не треба */
  let prevPassed: number | null = null
  let debounce: ReturnType<typeof setTimeout> | null = null

  function save() {
    try {
      window.localStorage.setItem(game.storageKey, JSON.stringify({
        currentIdx: currentIdx.value,
        completedIds: completedIds.value,
        userCodes: userCodes.value,
      }))
    }
    catch {
      // приватний режим або переповнене сховище: граємо без збереження
    }
  }

  function load() {
    completedIds.value = readCompleted(game.storageKey).filter(id => levels.some(l => l.id === id))
    try {
      const data = JSON.parse(window.localStorage.getItem(game.storageKey) || 'null')
      if (data?.userCodes && typeof data.userCodes === 'object') {
        userCodes.value = Object.fromEntries(
          Object.entries(data.userCodes).filter(([, v]) => typeof v === 'string'),
        ) as Record<number, string>
      }
      if (Number.isInteger(data?.currentIdx) && levels[data.currentIdx]) currentIdx.value = data.currentIdx
    }
    catch {
      // зіпсований запис ігноруємо
    }
  }

  function refreshAllProgress() {
    allProgress.value = Object.fromEntries(
      [...HTML_QUEST_GAMES, ...CSS_QUEST_GAMES].map(g => [g.id, readCompleted(g.storageKey).length]),
    )
  }

  async function scheduleCheck() {
    const seq = ++checkSeq
    await nextTick()
    await settle(options.previewDoc())
    if (seq !== checkSeq) return

    let results: CheckCriterion[] | null
    try {
      results = options.check()
    }
    catch {
      // напівнабраний селектор може кинути виняток у querySelector
      results = criteria.value.length
        ? criteria.value.map(c => ({ ...c, passed: false }))
        : [{ label: 'Код поки що не вдається розібрати', passed: false }]
    }
    if (!results) return
    criteria.value = results

    const passed = results.filter(r => r.passed).length
    const done = results.length > 0 && passed === results.length
    if (done && !completedIds.value.includes(level.value.id)) {
      completedIds.value = [...completedIds.value, level.value.id]
      save()
      refreshAllProgress()
      playLevelComplete()
    }
    else if (prevPassed !== null && passed > prevPassed) {
      playCriterionTick()
    }
    prevPassed = passed
  }

  function refresh(full = false) {
    options.render(full)
    scheduleCheck()
  }

  function clearDebounce() {
    if (debounce) clearTimeout(debounce)
    debounce = null
  }

  function goTo(index: number) {
    if (!levels[index]) return
    clearDebounce()
    checkSeq++
    prevPassed = null
    criteria.value = []
    revealedHints.value = 0
    showSolution.value = false
    showVictory.value = false
    currentIdx.value = index
    options.onLevelChange?.()
    save()
    nextTick(() => refresh(true))
  }

  function next() {
    if (currentIdx.value < levels.length - 1) {
      goTo(currentIdx.value + 1)
      return
    }
    // перемога лише коли пройдено все; інакше повертаємо до першого пропущеного рівня
    const skipped = levels.findIndex(l => !completedIds.value.includes(l.id))
    if (skipped === -1) showVictory.value = true
    else goTo(skipped)
  }

  function setCode(value: string) {
    clearDebounce()
    code.value = value
    nextTick(() => refresh())
  }

  function resetAll() {
    completedIds.value = []
    userCodes.value = {}
    goTo(0)
    refreshAllProgress()
  }

  watch(() => [level.value.id, code.value] as const, ([id], [oldId]) => {
    if (id !== oldId) return
    clearDebounce()
    debounce = setTimeout(() => refresh(), 140)
  })
  watch(showSolution, () => refresh())

  function onKeydown(e: KeyboardEvent) {
    if ((e.metaKey || e.ctrlKey) && e.key === 'Enter') {
      e.preventDefault()
      if (!e.repeat && allPassed.value && !showVictory.value) next()
    }
  }

  onMounted(() => {
    document.documentElement.classList.add('q-game-page')
    window.addEventListener('keydown', onKeydown)
    load()
    refreshAllProgress()
    ready.value = true
    nextTick(() => refresh(true))
  })

  onBeforeUnmount(() => {
    clearDebounce()
    checkSeq++
    document.documentElement.classList.remove('q-game-page')
    window.removeEventListener('keydown', onKeydown)
  })

  return reactive({
    currentIdx,
    completedIds,
    criteria,
    revealedHints,
    showSolution,
    showVictory,
    allProgress,
    ready,
    level,
    code,
    allPassed,
    refresh,
    scheduleCheck,
    goTo,
    next,
    setCode,
    resetAll,
  })
}

export type QuestSession = ReturnType<typeof useQuestSession<SessionLevel>>
