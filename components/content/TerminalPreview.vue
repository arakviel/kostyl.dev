<script setup>
import { ref } from 'vue'

const props = defineProps({
  title: {
    type: String,
    default: 'bash',
  },
  showButtons: {
    type: Boolean,
    default: true,
  },
  cursor: {
    type: Boolean,
    default: false,
  },
  shell: {
    type: String,
    default: '',
  },
  lines: {
    type: String,
    default: '',
  },
})

const bodyRef = ref(null)
const copied = ref(false)
let copyTimer = null

async function copyOutput() {
  const text = bodyRef.value?.innerText?.trimEnd() || ''
  if (!text) return
  try {
    await navigator.clipboard.writeText(text)
    copied.value = true
    clearTimeout(copyTimer)
    copyTimer = setTimeout(() => { copied.value = false }, 1600)
  }
  catch {
    copied.value = false
  }
}
</script>

<template>
  <div class="my-7 rounded-xl overflow-hidden terminal-window not-prose relative">
    <!-- Header -->
    <div class="flex items-center justify-between h-10 px-4 terminal-header select-none relative">
      <div class="flex items-center gap-3 z-10 min-w-0">
        <div v-if="showButtons" class="flex gap-[7px] shrink-0">
          <span class="w-3 h-3 rounded-full btn-red"></span>
          <span class="w-3 h-3 rounded-full btn-yellow"></span>
          <span class="w-3 h-3 rounded-full btn-green"></span>
        </div>
        <span v-if="shell" class="terminal-shell">{{ shell }}</span>
      </div>

      <div class="absolute inset-x-24 flex items-center justify-center gap-1.5 text-[12.5px] terminal-title font-mono tracking-tight pointer-events-none truncate">
        <UIcon name="i-lucide-terminal" class="w-3.5 h-3.5 shrink-0 opacity-70" />
        <span class="truncate">{{ title }}</span>
      </div>

      <button
        type="button"
        class="terminal-copy z-10 shrink-0"
        :title="copied ? 'Скопійовано' : 'Копіювати вивід'"
        :aria-label="copied ? 'Скопійовано' : 'Копіювати вивід'"
        @click="copyOutput"
      >
        <UIcon :name="copied ? 'i-lucide-check' : 'i-lucide-copy'" class="w-3.5 h-3.5" />
        <span>{{ copied ? 'OK' : 'Copy' }}</span>
      </button>
    </div>

    <!-- Body -->
    <div
      ref="bodyRef"
      class="px-5 py-3.5 font-mono text-[13.5px] leading-[1.6] terminal-body overflow-x-auto relative flex flex-col"
    >
      <slot />
      <span v-if="cursor" class="inline-block w-[7px] h-[1.15em] align-middle ml-0.5 animate-cursor terminal-cursor"></span>
    </div>
  </div>
</template>

<style scoped>
@keyframes cursor-blink {
  0%, 100% { opacity: 1; }
  50% { opacity: 0; }
}
.animate-cursor {
  animation: cursor-blink 1s step-end infinite;
}

/* Фірмова контрастна палітра термінала (однакова глибина у світлій і темній темі сайту) */
.terminal-window {
  --t-bg: #0f1120;
  --t-header: #171a2c;
  --t-border: #252a42;
  --t-text: #edeff7;
  --t-title: #9aa3c7;
  --t-muted: #7f88ab;
  --t-red: #ff6b85;
  --t-red-bg: rgba(255, 77, 109, 0.16);
  --t-green: #4ade9a;
  --t-green-bg: rgba(74, 222, 154, 0.14);
  --t-blue: #8f9ae8;
  --t-blue-bg: rgba(124, 134, 208, 0.18);
  --t-gold: #f2b230;
  --t-gold-bg: rgba(242, 178, 48, 0.15);
  --t-purple: #c4b5fd;
  --t-cyan: #22d3ee;

  background-color: var(--t-bg) !important;
  border: 1px solid var(--t-border) !important;
  box-shadow:
    0 18px 40px -22px rgba(10, 11, 23, 0.55),
    0 0 0 1px rgba(255, 255, 255, 0.03) inset;
}

:is(.dark *) .terminal-window {
  --t-bg: #0a0b17;
  --t-header: #121426;
  --t-border: rgba(174, 182, 232, 0.14);
  box-shadow:
    0 22px 48px -24px rgba(0, 0, 0, 0.75),
    0 0 0 1px rgba(255, 255, 255, 0.04) inset;
}

.terminal-header {
  background-color: var(--t-header) !important;
  border-bottom: 1px solid var(--t-border) !important;
}

.terminal-title {
  color: var(--t-title) !important;
}

.terminal-shell {
  font-family: 'JetBrains Mono', ui-monospace, monospace;
  font-size: 10.5px;
  font-weight: 700;
  letter-spacing: 0.04em;
  text-transform: uppercase;
  padding: 2px 7px;
  border-radius: 5px;
  color: var(--t-cyan);
  background: rgba(34, 211, 238, 0.12);
  border: 1px solid rgba(34, 211, 238, 0.28);
}

.terminal-copy {
  display: inline-flex;
  align-items: center;
  gap: 5px;
  padding: 3px 8px;
  border-radius: 6px;
  font-family: 'JetBrains Mono', ui-monospace, monospace;
  font-size: 11px;
  font-weight: 600;
  color: var(--t-title);
  background: rgba(255, 255, 255, 0.04);
  border: 1px solid rgba(255, 255, 255, 0.08);
  cursor: pointer;
  transition: color 0.15s ease, background 0.15s ease, border-color 0.15s ease;
}
.terminal-copy:hover {
  color: var(--t-text);
  background: rgba(255, 255, 255, 0.09);
  border-color: rgba(143, 154, 232, 0.45);
}

.terminal-body {
  color: var(--t-text) !important;
  font-family: 'JetBrains Mono', ui-monospace, SFMono-Regular, Menlo, monospace;
  font-variant-ligatures: none;
  background-image: radial-gradient(circle at 12% 0%, rgba(124, 134, 208, 0.06), transparent 42%);
}

.terminal-cursor {
  background-color: var(--t-gold) !important;
}

.btn-red { background-color: #ff5f56 !important; box-shadow: inset 0 0 0 0.5px rgba(0, 0, 0, 0.25); }
.btn-yellow { background-color: #ffbd2e !important; box-shadow: inset 0 0 0 0.5px rgba(0, 0, 0, 0.25); }
.btn-green { background-color: #27c93f !important; box-shadow: inset 0 0 0 0.5px rgba(0, 0, 0, 0.25); }

/* Reset prose styles inside slot */
:deep(p) { margin: 0 !important; padding: 0 !important; }
:deep(pre),
:deep(code),
:deep(.code-block) {
  background: transparent !important;
  color: inherit !important;
  padding: 0 !important;
  margin: 0 !important;
  border: none !important;
  font-family: inherit !important;
  font-size: inherit !important;
  line-height: inherit !important;
  box-shadow: none !important;
}

/* Рядки з фоновими акцентами */
:deep(.line) {
  display: block;
  white-space: pre;
  min-height: 1.45em;
  line-height: 1.6;
  margin: 0 -20px;
  padding: 0 20px;
  border-left: 3px solid transparent;
}
/* Рядок із командою: prompt + команда, відокремлений від попереднього виводу */
:deep(.line-cmd) {
  margin-top: 10px;
  padding-top: 3px;
  padding-bottom: 3px;
  background: rgba(255, 255, 255, 0.045);
  border-left-color: var(--t-green);
}
:deep(.line-cmd:first-child) { margin-top: 0; }
:deep(.terminal-body > p:empty),
:deep(.terminal-body > br) { display: none; }
:deep(.terminal-body > *:last-child) { margin-bottom: 0 !important; }
:deep(.line-hl),
:deep(.line.hl) {
  background: var(--t-blue-bg);
  border-left-color: var(--t-blue);
}
:deep(.line-add),
:deep(.line.add) {
  background: var(--t-green-bg);
  border-left-color: var(--t-green);
  color: var(--t-green);
}
:deep(.line-del),
:deep(.line.del) {
  background: var(--t-red-bg);
  border-left-color: var(--t-red);
  color: var(--t-red);
}
:deep(.line-warn),
:deep(.line.warn) {
  background: var(--t-gold-bg);
  border-left-color: var(--t-gold);
}
:deep(.line-hunk),
:deep(.line.hunk) {
  background: rgba(34, 211, 238, 0.12);
  border-left-color: var(--t-cyan);
  color: var(--t-cyan);
}

/* Вбудована підсвітка токенів у терміналі */
:deep(.hl-gold) { background: var(--t-gold-bg); color: var(--t-gold); border-radius: 4px; padding: 0 5px; font-weight: 700; }
:deep(.hl-blue) { background: var(--t-blue-bg); color: #c7d2fe; border-radius: 4px; padding: 0 5px; font-weight: 700; }
:deep(.hl-green) { background: var(--t-green-bg); color: var(--t-green); border-radius: 4px; padding: 0 5px; font-weight: 700; }
:deep(.hl-red) { background: var(--t-red-bg); color: var(--t-red); border-radius: 4px; padding: 0 5px; font-weight: 700; }
:deep(.hl-cyan) { background: rgba(34, 211, 238, 0.15); color: var(--t-cyan); border-radius: 4px; padding: 0 5px; font-weight: 700; }

/* Зворотна сумісність + нові кольорові класи */
:deep(.text-red-400), :deep(.t-err) { color: var(--t-red) !important; }
:deep(.text-green-400), :deep(.t-ok) { color: var(--t-green) !important; }
:deep(.text-blue-400), :deep(.t-info) { color: var(--t-blue) !important; }
:deep(.text-yellow-400), :deep(.t-gold) { color: var(--t-gold) !important; }
:deep(.text-purple-400), :deep(.t-purple) { color: var(--t-purple) !important; }
:deep(.text-cyan-400), :deep(.t-cyan) { color: var(--t-cyan) !important; }
:deep(.text-gray-400), :deep(.t-dim) { color: var(--t-muted) !important; }
:deep(.t-prompt) { color: var(--t-green); font-weight: 700; }
:deep(.t-cmd) { color: #ffffff; font-weight: 700; }
:deep(.font-bold), :deep(strong), :deep(b) { font-weight: 700 !important; }
:deep(.opacity-40) { opacity: 0.55; }
:deep(.opacity-60) { opacity: 0.72; }
</style>
