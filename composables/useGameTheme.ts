import { onMounted, ref } from 'vue'

const STORAGE_KEY = 'kostyl-games-color-theme'

export type GameColorTheme = 'light' | 'dark'

const gameTheme = ref<GameColorTheme>('light')
let initialized = false

function initTheme() {
  if (initialized || typeof window === 'undefined') return
  initialized = true
  try {
    const saved = window.localStorage.getItem(STORAGE_KEY)
    if (saved === 'light' || saved === 'dark') {
      gameTheme.value = saved
      return
    }
  } catch {
    /* ignore */
  }
  const prefersDark = window.matchMedia?.('(prefers-color-scheme: dark)').matches
  gameTheme.value = prefersDark ? 'dark' : 'light'
}

export function useGameTheme() {
  onMounted(initTheme)

  function toggleGameTheme() {
    gameTheme.value = gameTheme.value === 'dark' ? 'light' : 'dark'
    try {
      window.localStorage.setItem(STORAGE_KEY, gameTheme.value)
    } catch {
      /* ignore */
    }
  }

  function setGameTheme(next: GameColorTheme) {
    gameTheme.value = next
    try {
      window.localStorage.setItem(STORAGE_KEY, next)
    } catch {
      /* ignore */
    }
  }

  return {
    gameTheme,
    toggleGameTheme,
    setGameTheme,
  }
}
