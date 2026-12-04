/**
 * Режим макета сторінки документації (кнопка розгортання в шапці).
 * 0 — усе видно, 1 — сховано ліву панель навігації, 2 — сховано обидві бічні панелі (ліву й «On this page»).
 * Кожен клік переходить до наступного стану: 0 → 1 → 2 → 0.
 */
export type ZenState = 0 | 1 | 2

const LAYOUT_NAMES = ['all', 'no-left', 'focus'] as const
const STORAGE_KEY = 'layoutMode'

export const useZenMode = () => {
    const zenState = useState<ZenState>('layoutMode', () => 0)

    const applyToBody = (state: ZenState) => {
        document.body.dataset.layout = LAYOUT_NAMES[state]
    }

    if (import.meta.client) {
        onMounted(() => {
            // Міграція зі старого булевого ключа zenMode: true означало «сховати все»
            const saved = localStorage.getItem(STORAGE_KEY)
            const legacy = localStorage.getItem('zenMode')
            if (saved !== null && ['0', '1', '2'].includes(saved)) {
                zenState.value = Number(saved) as ZenState
            } else if (legacy === 'true') {
                zenState.value = 2
            }
            applyToBody(zenState.value)
            // Анімацію вмикаємо лише після першого кадру, щоб збережений стан не «програвався» при завантаженні
            requestAnimationFrame(() => {
                requestAnimationFrame(() => document.body.classList.add('layout-ready'))
            })
        })
    }

    watch(zenState, (state) => {
        if (import.meta.client) {
            localStorage.setItem(STORAGE_KEY, String(state))
            applyToBody(state)
        }
    })

    const cycleZenMode = () => {
        zenState.value = ((zenState.value + 1) % 3) as ZenState
    }

    return {
        zenState: readonly(zenState),
        isZenMode: computed(() => zenState.value > 0),
        cycleZenMode,
        toggleZenMode: cycleZenMode,
    }
}
