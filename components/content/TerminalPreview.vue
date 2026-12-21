<script setup>
// ::terminal-preview{title="…" shell="bash"} — статичний вивід команд.
// Звичайні блоки ```text``` підсвічуються автоматично (команди, помилки, diff, git status/log);
// ручна розмітка рядків (div.line, .t-*, .hl-*) працює як раніше.
import { ref, onMounted } from 'vue'

const props = defineProps({
  title: { type: String, default: 'bash' },
  showButtons: { type: Boolean, default: true }, // збережено для сумісності, не використовується
  cursor: { type: Boolean, default: false },
  shell: { type: String, default: '' },
  lines: { type: String, default: '' },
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

const esc = s => s.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;')
const span = (cls, s) => `<span class="${cls}">${esc(s)}</span>`
const SUBCOMMAND_TOOLS = new Set(['git', 'docker', 'gh', 'npm', 'pnpm', 'kubectl', 'dotnet', 'uv'])

// Підсвітка введеної команди: команда, підкоманда, опції, рядки, змінні, оператори
function highlightCommand(cmd) {
  const re = /("[^"]*"?|'[^']*'?|\S+)/g
  let out = ''
  let last = 0
  let idx = 0
  let first = ''
  let m
  while ((m = re.exec(cmd))) {
    out += esc(cmd.slice(last, m.index))
    const w = m[0]
    let cls = ''
    if (idx === 0) { cls = 'tk-cmd'; first = w }
    else if (idx === 1 && SUBCOMMAND_TOOLS.has(first) && !w.startsWith('-')) cls = 'tk-cmd'
    else if (/^(\||>>?|<|&&|\|\||;|2>)$/.test(w)) cls = 'tk-op'
    else if (w.startsWith('-')) cls = 'tk-opt'
    else if (w[0] === '"' || w[0] === '\'') cls = 'tk-str'
    else if (w.startsWith('$')) cls = 'tk-var'
    out += cls ? span(cls, w) : esc(w)
    last = m.index + w.length
    idx++
  }
  return out + esc(cmd.slice(last))
}

const PROMPT_RE = /^(\s*)(\$|%|PS [^>]*>|[\w.-]+(?:@[\w.-]+)?:[~/][^\s$#%]*[$#%])\s(.*)$/
const ERR_RE = /^(fatal|error|ERROR|Error)[:\s].*|^(bash|zsh|sh): .*|.*(No such file or directory|Permission denied|command not found|is not recognized|rejected|Authentication failed|CONFLICT|not a git repository|unknown option|Aborting).*/
const WARN_RE = /^(warning|Warning|WARNING)\b.*/
const HINT_RE = /^(hint|Hint):.*/

function highlightLine(text, ctx) {
  const prompt = text.match(PROMPT_RE)
  if (prompt) return `${esc(prompt[1])}${span('tk-prompt', prompt[2])} ${highlightCommand(prompt[3])}`

  if (ctx.diff) {
    if (/^@@/.test(text)) return span('tk-hunk', text)
    if (/^(diff --git|index |--- |\+\+\+ )/.test(text)) return span('tk-meta', text)
    if (/^\+/.test(text)) return span('tk-add', text)
    if (/^-/.test(text)) return span('tk-del', text)
  }

  if (HINT_RE.test(text)) return span('tk-hint', text)
  if (WARN_RE.test(text)) return span('tk-warn', text)
  if (ERR_RE.test(text)) return span('tk-err', text)

  let m
  if ((m = text.match(/^(On branch )(\S+)(.*)$/))) return `${esc(m[1])}${span('tk-branch', m[2])}${esc(m[3])}`
  if (/^Changes to be committed/.test(text)) { ctx.section = 'staged'; return span('tk-head', text) }
  if (/^(Changes not staged|Untracked files|Unmerged paths)/.test(text)) { ctx.section = 'unstaged'; return span('tk-head', text) }
  if ((m = text.match(/^(\s+)(new file|modified|deleted|renamed|both modified|typechange):(\s+)(.*)$/))) {
    const cls = m[2] === 'new file' ? 'tk-add' : (m[2] === 'deleted' || m[2] === 'both modified') ? 'tk-del' : m[2] === 'renamed' ? 'tk-hunk' : 'tk-warn'
    return `${esc(m[1])}${span(cls, `${m[2]}:`)}${esc(m[3])}${esc(m[4])}`
  }
  if (ctx.section && /^\t\S/.test(text)) return span(ctx.section === 'staged' ? 'tk-add' : 'tk-del', text)
  if ((m = text.match(/^(commit )([0-9a-f]{7,40})(.*)$/))) return `${esc(m[1])}${span('tk-hash', m[2])}${decorate(m[3])}`
  if ((m = text.match(/^([0-9a-f]{7,10})( \([^)]*\))?( .*)?$/)) && /\d/.test(m[1])) {
    return `${span('tk-hash', m[1])}${m[2] ? decorate(m[2]) : ''}${esc(m[3] || '')}`
  }
  if (/^(Author|Date):/.test(text)) return span('tk-dim', text)
  return esc(text)
}

function decorate(s) {
  return esc(s).replace(/HEAD -&gt; [\w./-]+/g, x => `<span class="tk-head-ref">${x}</span>`)
    .replace(/origin\/[\w./-]+/g, x => `<span class="tk-remote">${x}</span>`)
    .replace(/tag: [\w./-]+/g, x => `<span class="tk-tag">${x}</span>`)
}

function enhance() {
  const root = bodyRef.value
  if (!root) return
  root.querySelectorAll('pre').forEach((pre) => {
    if (pre.dataset.tk) return
    const code = pre.querySelector('code') || pre
    const lineEls = code.querySelectorAll(':scope > .line, :scope > span.line')
    const texts = lineEls.length
      ? [...lineEls].map(el => el.textContent)
      : code.textContent.replace(/\n$/, '').split('\n')
    const ctx = { diff: texts.some(t => /^(@@|diff --git)/.test(t)), section: '' }
    const html = texts.map(t => highlightLine(t, ctx))
    code.innerHTML = html.map(h => `<span class="tk-line">${h || ' '}</span>`).join('')
    pre.dataset.tk = '1'
  })
}

onMounted(() => { enhance() })
</script>

<template>
  <div class="term-frame tpreview not-prose">
    <div class="term-head">
      <UIcon name="i-lucide-square-terminal" class="w-4 h-4 opacity-80" />
      <span class="term-title">{{ title }}</span>
      <span v-if="shell" class="term-badge">{{ shell }}</span>
      <button
        type="button"
        class="term-copy"
        :title="copied ? 'Скопійовано' : 'Копіювати вивід'"
        :aria-label="copied ? 'Скопійовано' : 'Копіювати вивід'"
        @click="copyOutput"
      >
        <UIcon :name="copied ? 'i-lucide-check' : 'i-lucide-copy'" class="w-3.5 h-3.5" />
        <span>{{ copied ? 'Скопійовано' : 'Копіювати' }}</span>
      </button>
    </div>

    <div ref="bodyRef" class="terminal-body">
      <slot />
      <span v-if="cursor" class="terminal-cursor"></span>
    </div>
  </div>
</template>

<style scoped>
@keyframes cursor-blink { 0%, 100% { opacity: 1; } 50% { opacity: 0; } }

/* Локальні псевдоніми на спільну палітру з terminal-frame.css */
.tpreview {
  --t-bg: var(--term-bg);
  --t-text: var(--term-fg);
  --t-muted: var(--term-dim);
  --t-red: var(--term-red);
  --t-red-bg: var(--term-red-bg);
  --t-green: var(--term-green);
  --t-green-bg: var(--term-green-bg);
  --t-blue: var(--term-blue);
  --t-blue-bg: var(--term-blue-bg);
  --t-gold: var(--term-gold);
  --t-gold-bg: var(--term-gold-bg);
  --t-purple: var(--term-purple);
  --t-cyan: var(--term-cyan);
  --t-cyan-bg: var(--term-cyan-bg);
  --t-cmd: var(--c-strong);
  --t-band: var(--term-band);
}

.terminal-body {
  display: flex;
  flex-direction: column;
  padding: 12px 18px 14px;
  overflow-x: auto;
  background: var(--term-bg);
  color: var(--term-fg);
  font-family: 'JetBrains Mono', ui-monospace, SFMono-Regular, Menlo, monospace;
  font-size: 13.5px;
  line-height: 1.5;
  font-variant-ligatures: none;
}
.terminal-cursor {
  display: inline-block;
  width: 7px;
  height: 1.15em;
  margin-left: 2px;
  vertical-align: middle;
  background: var(--t-gold);
  animation: cursor-blink 1s step-end infinite;
}

/* Скидання prose-стилів і обгортки блоку коду Docus (відступи my-5, власна кнопка копіювання) */
:deep(p) { margin: 0 !important; padding: 0 !important; }
:deep(.group) { margin: 0 !important; }
:deep(.group > button),
:deep(.group > div > button),
:deep([aria-label="Copy code to clipboard"]) { display: none !important; }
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
:deep(pre) { white-space: pre; overflow: visible; }
:deep(.terminal-body > p:empty),
:deep(.terminal-body > br) { display: none; }
:deep(.terminal-body > *:last-child) { margin-bottom: 0 !important; }

/* Ручна розмітка рядків */
:deep(div.line) {
  display: block;
  white-space: pre;
  min-height: 1.45em;
  margin: 0 -18px;
  padding: 0 18px;
  border-left: 3px solid transparent;
}
:deep(.line-cmd) {
  margin-top: 10px;
  padding-top: 2px;
  padding-bottom: 2px;
  background: var(--t-band);
  border-left-color: var(--t-green);
}
:deep(.line-cmd:first-child) { margin-top: 0; }
:deep(.line-hl), :deep(.line.hl) { background: var(--t-blue-bg); border-left-color: var(--t-blue); }
:deep(.line-add), :deep(.line.add) { background: var(--t-green-bg); border-left-color: var(--t-green); color: var(--t-green); }
:deep(.line-del), :deep(.line.del) { background: var(--t-red-bg); border-left-color: var(--t-red); color: var(--t-red); }
:deep(.line-warn), :deep(.line.warn) { background: var(--t-gold-bg); border-left-color: var(--t-gold); }
:deep(.line-hunk), :deep(.line.hunk) { background: var(--t-cyan-bg); border-left-color: var(--t-cyan); color: var(--t-cyan); }

:deep(.hl-gold), :deep(.hl-blue), :deep(.hl-green), :deep(.hl-red), :deep(.hl-cyan) {
  border-radius: 4px;
  padding: 0 5px;
  font-weight: 700;
}
:deep(.hl-gold) { background: var(--t-gold-bg); color: var(--t-gold); }
:deep(.hl-blue) { background: var(--t-blue-bg); color: var(--t-blue); }
:deep(.hl-green) { background: var(--t-green-bg); color: var(--t-green); }
:deep(.hl-red) { background: var(--t-red-bg); color: var(--t-red); }
:deep(.hl-cyan) { background: var(--t-cyan-bg); color: var(--t-cyan); }

/* Зворотна сумісність + кольорові класи */
:deep(.text-red-400), :deep(.t-err) { color: var(--t-red) !important; }
:deep(.text-green-400), :deep(.t-ok) { color: var(--t-green) !important; }
:deep(.text-blue-400), :deep(.t-info) { color: var(--t-blue) !important; }
:deep(.text-yellow-400), :deep(.t-gold) { color: var(--t-gold) !important; }
:deep(.text-purple-400), :deep(.t-purple) { color: var(--t-purple) !important; }
:deep(.text-cyan-400), :deep(.t-cyan) { color: var(--t-cyan) !important; }
:deep(.text-gray-400), :deep(.t-dim) { color: var(--t-muted) !important; }
:deep(.t-prompt) { color: var(--t-green); font-weight: 700; }
:deep(.t-cmd) { color: var(--t-cmd); font-weight: 700; }
:deep(.font-bold), :deep(strong), :deep(b) { font-weight: 700 !important; }
:deep(.opacity-40) { opacity: 0.55; }
:deep(.opacity-60) { opacity: 0.72; }

/* Автоматична підсвітка звичайних блоків */
:deep(.tk-line) { display: block; white-space: pre; min-height: 1.5em; }
:deep(.tk-prompt) { color: var(--t-green); font-weight: 700; }
:deep(.tk-cmd) { color: var(--t-cyan); font-weight: 700; }
:deep(.tk-opt) { color: var(--t-gold); }
:deep(.tk-str) { color: var(--t-green); }
:deep(.tk-var) { color: var(--t-purple); }
:deep(.tk-op) { color: var(--t-red); font-weight: 700; }
:deep(.tk-err) { color: var(--t-red); }
:deep(.tk-warn) { color: var(--t-gold); }
:deep(.tk-hint), :deep(.tk-dim) { color: var(--t-muted); }
:deep(.tk-add) { color: var(--t-green); }
:deep(.tk-del) { color: var(--t-red); }
:deep(.tk-hunk) { color: var(--t-cyan); }
:deep(.tk-meta) { color: var(--t-muted); font-weight: 700; }
:deep(.tk-head) { color: var(--t-text); font-weight: 700; }
:deep(.tk-branch) { color: var(--t-cyan); font-weight: 700; }
:deep(.tk-hash) { color: var(--t-gold); }
:deep(.tk-head-ref) { color: var(--t-cyan); font-weight: 700; }
:deep(.tk-remote) { color: var(--t-red); font-weight: 700; }
:deep(.tk-tag) { color: var(--t-gold); font-weight: 700; }
</style>
