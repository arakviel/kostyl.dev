<script setup lang="ts">
import { computed, ref, watch, nextTick } from 'vue'
import QuestShell from './quest/QuestShell.vue'
import {
  createCssInspector,
  highlightCss,
  type QuestGameMeta,
  type QuestLevel,
} from '~/composables/useCssQuestEngine'
import { useQuestSession } from '~/composables/useQuestSession'

const props = defineProps<{
  game: QuestGameMeta
  levels: QuestLevel[]
  victoryTitle: string
  victoryDescription: string
}>()

// Інтерактивні контролери прев'ю
const rootFontSize = ref(16)
const viewportWidth = ref(640)
const containerWidth = ref(420)
const xray = ref(false)
const mobileBar = ref(true)
const darkScheme = ref(true)
const curtain = ref(false)
const curtainPos = ref(50)
const liveMetric = ref('')

const preview = ref<HTMLIFrameElement | null>(null)
const refPreview = ref<HTMLIFrameElement | null>(null)

function buildUserCss(level: QuestLevel, code: string): string {
  if (level.selectorOnlyMode) {
    const sel = code.trim()
    if (!sel) return ''
    const decl = level.selectorOnlyMode.highlightDeclaration
      ?? 'outline: 3px solid #10b981 !important; outline-offset: 2px !important; background-color: rgba(16, 185, 129, 0.16) !important;'
    return `${sel} { ${decl} }`
  }
  // зафіксовані рядки редактора теж мають діяти: прев'ю отримує рівно те, що видно
  if (level.selectorMode) return `${level.selectorMode.before}\n${code}\n${level.selectorMode.after}`
  return code
}

function buildOverrideCss(level: QuestLevel): string {
  const parts = [`:root { --sim-root-size: ${rootFontSize.value}px; }`]

  if (level.control === 'container-width') {
    parts.push(`.sim-resizable-container { width: ${containerWidth.value}px !important; }`)
  }
  if (level.control === 'mobile-bar') {
    parts.push(
      `.sim-mobile-bar { height: ${mobileBar.value ? '68px' : '0px'} !important; opacity: ${mobileBar.value ? '1' : '0'} !important; }`,
      `:root { --sim-dvh-height: ${mobileBar.value ? '352px' : '420px'}; --sim-vh-height: 420px; }`,
    )
  }
  if (level.control === 'box-xray' && xray.value) {
    parts.push(`.xray-target, .box, .card, .btn, .badge, .pill, .avatar, .item, .panel, .box-a, .box-b {
      outline: 1px dashed rgba(249, 115, 22, 0.85) !important;
      box-shadow: inset 0 0 0 1000px rgba(34, 197, 94, 0.12) !important;
      position: relative;
    }`)
  }
  if (level.selectorOnlyMode) {
    parts.push(`@keyframes tqPulse {
      0%, 100% { box-shadow: 0 0 0 2px rgba(245, 158, 11, 0.75); }
      50% { box-shadow: 0 0 0 5px rgba(245, 158, 11, 0.25); }
    }
    ${level.selectorOnlyMode.targetMatchSelector} { animation: tqPulse 1.6s ease-in-out infinite; }
    @media (prefers-reduced-motion: reduce) {
      ${level.selectorOnlyMode.targetMatchSelector} { animation: none; box-shadow: 0 0 0 3px rgba(245, 158, 11, 0.75); }
    }`)
  }
  return parts.join('\n')
}

/** Порожній документ; код студента додаємо через textContent, щоб `</style>` нічого не ламав */
function writeDocument(doc: Document, level: QuestLevel) {
  doc.open()
  // base target=_blank без allow-popups: посилання й форми сцени нікуди не переходять
  doc.write(`<!DOCTYPE html>
<html lang="uk" data-level="${level.id}">
<head>
<meta charset="UTF-8" />
<base target="_blank" />
<style id="base-css">${level.baseCss}</style>
<style id="dyn-override"></style>
<style id="user-css"></style>
</head>
<body>${level.html}</body>
</html>`)
  doc.close()
}

function render(full: boolean) {
  const level = session.level as QuestLevel
  const doc = preview.value?.contentDocument
  if (!doc) return
  if (full || doc.documentElement?.dataset.level !== String(level.id)) writeDocument(doc, level)

  doc.getElementById('dyn-override')!.textContent = buildOverrideCss(level)
  doc.getElementById('user-css')!.textContent = buildUserCss(level, session.showSolution ? level.solution : session.code)
  doc.querySelectorAll('.sim-theme-target').forEach((el) => {
    if (level.control === 'color-scheme') el.classList.toggle('dark', darkScheme.value)
  })
  renderReference()
}

function renderReference() {
  const level = session.level as QuestLevel
  const doc = refPreview.value?.contentDocument
  if (!curtain.value || !doc) return
  writeDocument(doc, level)
  doc.getElementById('user-css')!.textContent = buildUserCss(level, level.solution)
}

/** Firefox і Safari можуть замінити about:blank уже після запису */
function onFrameLoad() {
  if (!preview.value?.contentDocument?.getElementById('user-css')) session.refresh(true)
}

function check() {
  const level = session.level as QuestLevel
  const doc = preview.value?.contentDocument ?? null
  const win = preview.value?.contentWindow ?? null

  liveMetric.value = ''
  if (doc && win && level.liveMetric) {
    try {
      liveMetric.value = level.liveMetric(doc, win)
    }
    catch {
      // метрика необов'язкова
    }
  }
  if (session.showSolution || !doc) return null

  const inspector = createCssInspector(session.code, level.selectorMode?.targetSelector)
  return level.check({
    rawCss: session.code,
    doc,
    win,
    getProp: inspector.getProp,
    getAllProps: inspector.getAllProps,
  })
}

const session = useQuestSession<QuestLevel>({
  game: props.game,
  levels: props.levels,
  render,
  check,
  previewDoc: () => preview.value?.contentDocument ?? null,
  onLevelChange: () => {
    rootFontSize.value = 16
    viewportWidth.value = 640
    containerWidth.value = 420
    xray.value = false
    mobileBar.value = true
    curtain.value = false
    curtainPos.value = 50
  },
})

const level = computed(() => session.level as QuestLevel)
const highlighted = computed(() => highlightCss(session.code, Boolean(level.value.selectorOnlyMode)))
const resizable = computed(() => level.value.control === 'viewport-width' || level.value.control === 'device-presets')

watch([rootFontSize, containerWidth, xray, mobileBar, darkScheme], () => session.refresh())
watch(viewportWidth, () => nextTick(() => session.scheduleCheck()))
watch(curtain, (on) => {
  if (on) {
    session.showSolution = false
    nextTick(renderReference)
  }
})

const devices = [
  { icon: 'i-lucide-smartphone', width: 375 },
  { icon: 'i-lucide-tablet', width: 640 },
  { icon: 'i-lucide-monitor', width: 860 },
]
</script>

<template>
  <QuestShell
    :game="game"
    :levels="levels"
    :session="session"
    :highlighted="highlighted"
    :file-name="level.selectorOnlyMode ? 'selector.css' : 'styles.css'"
    :placeholder="level.selectorOnlyMode?.placeholder || 'Пишіть CSS тут…'"
    :locked-before="level.selectorMode?.before"
    :locked-after="level.selectorMode?.after"
    checks-title="Перевірка критеріїв"
    :victory-title="victoryTitle"
    :victory-description="victoryDescription"
  >
    <template v-if="level.htmlPreviewCode" #peek>
      <div class="q-editor">
        <div class="q-editor-bar"><span>HTML-структура сцени</span></div>
        <pre class="q-peek">{{ level.htmlPreviewCode }}</pre>
      </div>
    </template>

    <template #toolbar>
      <div v-if="level.control === 'root-font-size'" class="q-control">
        <span>Шрифт html</span>
        <div class="q-options">
          <button v-for="size in [16, 20, 24]" :key="size" type="button" :class="{ active: rootFontSize === size }" @click="rootFontSize = size">{{ size }}px</button>
        </div>
      </div>

      <label v-else-if="level.control === 'viewport-width'" class="q-control">
        <span>Екран <strong>{{ viewportWidth }}px</strong></span>
        <input v-model.number="viewportWidth" type="range" min="340" max="860" step="10">
      </label>

      <label v-else-if="level.control === 'container-width'" class="q-control">
        <span>Картка <strong>{{ containerWidth }}px</strong></span>
        <input v-model.number="containerWidth" type="range" min="240" max="620" step="10">
      </label>

      <button v-else-if="level.control === 'box-xray'" type="button" class="q-btn" :class="{ active: xray }" :aria-pressed="xray" @click="xray = !xray">
        <UIcon name="i-lucide-scan" /> Рентген DevTools
      </button>

      <button v-else-if="level.control === 'mobile-bar'" type="button" class="q-btn" :class="{ active: mobileBar }" :aria-pressed="mobileBar" @click="mobileBar = !mobileBar">
        <UIcon name="i-lucide-panel-top" /> Адрес-бар: {{ mobileBar ? 'видимий' : 'прихований' }}
      </button>

      <div v-else-if="level.control === 'color-scheme'" class="q-options">
        <button type="button" :class="{ active: !darkScheme }" @click="darkScheme = false"><UIcon name="i-lucide-sun" /> Світла</button>
        <button type="button" :class="{ active: darkScheme }" @click="darkScheme = true"><UIcon name="i-lucide-moon" /> Темна</button>
      </div>

      <div v-else-if="level.control === 'compare-curtain'" class="q-control">
        <button type="button" class="q-btn" :class="{ active: curtain }" :aria-pressed="curtain" @click="curtain = !curtain">
          <UIcon name="i-lucide-columns-2" /> Шторка порівняння
        </button>
        <input v-if="curtain" v-model.number="curtainPos" type="range" min="5" max="95" aria-label="Положення шторки">
      </div>

      <div v-else-if="level.control === 'device-presets'" class="q-control">
        <div class="q-options">
          <button v-for="d in devices" :key="d.width" type="button" :class="{ active: viewportWidth === d.width }" @click="viewportWidth = d.width">
            <UIcon :name="d.icon" /> {{ d.width }}
          </button>
        </div>
        <input v-model.number="viewportWidth" type="range" min="340" max="860" step="5" aria-label="Ширина екрана">
        <span>{{ viewportWidth }}px</span>
      </div>

      <span v-if="liveMetric" class="q-metric">{{ liveMetric }}</span>
    </template>

    <template #stage>
      <div v-if="game.id === 'sizing'" class="q-ruler" aria-hidden="true" />
      <div class="q-frame" :style="resizable ? { width: `${viewportWidth}px` } : undefined">
        <div v-if="session.showSolution" class="q-ref-banner">Це еталон. Поверніться на «Ваш результат», щоб продовжити.</div>
        <div class="q-frame-body">
          <iframe ref="preview" :title="`Прев'ю ${game.name}`" sandbox="allow-same-origin" @load="onFrameLoad" />
          <template v-if="level.control === 'compare-curtain' && curtain">
            <iframe ref="refPreview" class="q-ref-frame" title="Еталон для шторки" sandbox="allow-same-origin" :style="{ clipPath: `inset(0 0 0 ${curtainPos}%)` }" @load="renderReference" />
            <div class="q-curtain" :style="{ left: `${curtainPos}%` }" aria-hidden="true">
              <span>Ви</span>
              <span>Еталон</span>
            </div>
          </template>
        </div>
      </div>
    </template>
  </QuestShell>
</template>
