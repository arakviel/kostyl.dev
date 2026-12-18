import { onMounted, ref } from 'vue'

const STORAGE_KEY = 'kostyl-games-sound-muted'

const isMuted = ref(false)
let initialized = false
let audioCtx: AudioContext | null = null

function ensureInit() {
  if (initialized || typeof window === 'undefined') return
  initialized = true
  try {
    isMuted.value = window.localStorage.getItem(STORAGE_KEY) === '1'
  } catch {
    isMuted.value = false
  }
}

function getContext(): AudioContext | null {
  if (typeof window === 'undefined') return null
  if (!audioCtx) {
    const Ctx = window.AudioContext || (window as unknown as { webkitAudioContext?: typeof AudioContext }).webkitAudioContext
    if (!Ctx) return null
    audioCtx = new Ctx()
  }
  if (audioCtx.state === 'suspended') {
    audioCtx.resume().catch(() => {})
  }
  return audioCtx
}

/**
 * М'який, короткий macOS-тік при виконанні окремого критерію.
 * Спрацьовує в той самий кадр, коли критерій стає зеленим (Harmony + Utility).
 */
export function playCriterionTick() {
  ensureInit()
  if (isMuted.value) return
  const ctx = getContext()
  if (!ctx) return

  const now = ctx.currentTime
  const osc = ctx.createOscillator()
  const gain = ctx.createGain()

  osc.type = 'sine'
  osc.frequency.setValueAtTime(880, now)
  osc.frequency.exponentialRampToValueAtTime(1174.66, now + 0.045)

  gain.gain.setValueAtTime(0.0001, now)
  gain.gain.exponentialRampToValueAtTime(0.045, now + 0.008)
  gain.gain.exponentialRampToValueAtTime(0.0001, now + 0.075)

  osc.connect(gain)
  gain.connect(ctx.destination)
  osc.start(now)
  osc.stop(now + 0.08)
}

/**
 * Теплий стриманий мажорний акорд при повному проходженні рівня.
 */
export function playLevelComplete() {
  ensureInit()
  if (isMuted.value) return
  const ctx = getContext()
  if (!ctx) return

  const now = ctx.currentTime
  const notes = [523.25, 659.25, 783.99, 1046.5] // C5 E5 G5 C6

  notes.forEach((freq, i) => {
    const start = now + i * 0.055
    const osc = ctx.createOscillator()
    const gain = ctx.createGain()

    osc.type = 'triangle'
    osc.frequency.setValueAtTime(freq, start)

    gain.gain.setValueAtTime(0.0001, start)
    gain.gain.exponentialRampToValueAtTime(0.055, start + 0.012)
    gain.gain.exponentialRampToValueAtTime(0.0001, start + 0.28)

    osc.connect(gain)
    gain.connect(ctx.destination)
    osc.start(start)
    osc.stop(start + 0.3)
  })
}

export function useGameSound() {
  onMounted(ensureInit)

  function toggleMute() {
    isMuted.value = !isMuted.value
    try {
      window.localStorage.setItem(STORAGE_KEY, isMuted.value ? '1' : '0')
    } catch {
      /* ignore */
    }
    if (!isMuted.value) {
      playCriterionTick()
    }
  }

  return {
    isMuted,
    toggleMute,
    playCriterionTick,
    playLevelComplete,
  }
}
