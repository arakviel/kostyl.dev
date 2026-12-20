<script setup>
// Сцена ::cli-viz: навігація файловим деревом або проходження потоку даних через пайпи та перенаправлення.
defineProps({
  scene: { type: Object, required: true },
  step: { type: Object, required: true },
})
</script>

<template>
  <div class="cv-stage">
    <!-- Режим файлового дерева (pwd, ls, cd, mkdir, mv, rm) -->
    <template v-if="scene.mode === 'fs'">
      <div class="cv-bar">
        <span class="cv-chip">
          <UIcon name="i-lucide-folder-open" class="cv-ic" />
          <span class="cv-muted">pwd:</span>
          <b>{{ step.pwd }}</b>
        </span>
        <span v-if="step.exitCode !== undefined" class="cv-exit" :class="step.exitCode === 0 ? 'ok' : 'err'">
          exit {{ step.exitCode }}
        </span>
      </div>

      <div class="cv-grid">
        <div class="cv-panel">
          <div class="cv-panel-title">Файлова система</div>
          <ul class="cv-tree">
            <li
              v-for="item in step.tree"
              :key="item.path"
              class="cv-node"
              :class="{
                current: item.path === step.pwd,
                match: item.highlight,
                removed: item.state === 'removed',
                added: item.state === 'added',
              }"
              :style="{ paddingLeft: `${8 + (item.depth || 0) * 18}px` }"
            >
              <UIcon
                :name="item.type === 'dir' ? (item.path === step.pwd ? 'i-lucide-folder-open' : 'i-lucide-folder') : 'i-lucide-file-text'"
                class="cv-ic"
              />
              <span class="cv-node-name">{{ item.label }}</span>
              <span v-if="item.badge" class="cv-badge">{{ item.badge }}</span>
            </li>
          </ul>
        </div>

        <div class="cv-panel">
          <div class="cv-panel-title">Вивід термінала</div>
          <pre v-if="step.output?.length" class="cv-out"><div v-for="(line, i) in step.output" :key="i" :class="line.kind">{{ line.text }}</div></pre>
          <div v-else class="cv-empty">Команда завершилася без текстового виводу.</div>
        </div>
      </div>
    </template>

    <!-- Режим пайпа (grep | wc -l > report.txt) -->
    <template v-else>
      <div class="cv-pipe">
        <template v-for="(stage, idx) in step.stages" :key="stage.id">
          <div class="cv-pipe-box" :class="{ on: stage.active, dim: stage.dim, file: stage.kind === 'file' }">
            <div class="cv-pipe-head">
              <UIcon :name="stage.kind === 'file' ? 'i-lucide-file-output' : 'i-lucide-filter'" class="cv-ic" />
              <span>{{ stage.label }}</span>
            </div>
            <div class="cv-pipe-cmd">{{ stage.cmd }}</div>
            <div class="cv-pipe-lines">
              <div
                v-for="(line, li) in stage.lines"
                :key="li"
                class="cv-pipe-line"
                :class="line.kind"
              >
                {{ line.text }}
              </div>
              <div v-if="!stage.lines?.length" class="cv-empty-sm">—</div>
            </div>
          </div>

          <div v-if="idx < step.stages.length - 1" class="cv-pipe-arrow" :class="{ on: stage.flow }">
            <span>{{ stage.op || '|' }}</span>
            <UIcon name="i-lucide-arrow-right" class="cv-arrow-ic" />
          </div>
        </template>
      </div>
    </template>
  </div>
</template>

<style scoped>
.cv-stage { padding: 14px 16px; display: flex; flex-direction: column; gap: 12px; }
.cv-bar { display: flex; flex-wrap: wrap; align-items: center; justify-content: space-between; gap: 8px; }
.cv-chip {
  display: inline-flex; align-items: center; gap: 6px;
  padding: 5px 10px; border-radius: 8px;
  background: var(--lv-panel); border: 1px solid var(--lv-border);
  font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 12.5px;
}
.cv-muted { color: var(--lv-muted); }
.cv-exit {
  font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 11.5px; font-weight: 700;
  padding: 3px 8px; border-radius: 999px; border: 1px solid transparent;
}
.cv-exit.ok { background: var(--lv-good-bg); color: var(--lv-good); border-color: var(--lv-good); }
.cv-exit.err { background: var(--lv-bad-bg); color: var(--lv-bad); border-color: var(--lv-bad); }

.cv-grid { display: grid; grid-template-columns: minmax(0, 1.1fr) minmax(0, 1fr); gap: 12px; }
.cv-panel {
  border: 1px solid var(--lv-border); border-radius: 10px; background: var(--lv-panel);
  padding: 10px 12px; min-width: 0;
}
.cv-panel-title {
  font-size: 11px; font-weight: 700; text-transform: uppercase; letter-spacing: 0.04em;
  color: var(--lv-muted); margin-bottom: 8px;
}
.cv-tree { list-style: none; margin: 0; padding: 0; display: flex; flex-direction: column; gap: 2px; }
.cv-node {
  display: flex; align-items: center; gap: 6px;
  padding: 4px 8px; border-radius: 6px;
  font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 12.5px;
  border: 1px solid transparent;
  transition: background 0.35s cubic-bezier(0.16, 1, 0.3, 1), border-color 0.35s ease, opacity 0.3s ease;
}
.cv-node.current { background: var(--lv-flow-bg); border-color: var(--lv-flow); color: var(--lv-flow); font-weight: 700; }
.cv-node.match { background: var(--lv-key-bg); border-color: var(--lv-key); }
.cv-node.added { background: var(--lv-good-bg); color: var(--lv-good); }
.cv-node.removed { opacity: 0.45; text-decoration: line-through; color: var(--lv-bad); }
.cv-node-name { overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
.cv-badge {
  margin-left: auto; font-size: 10.5px; padding: 1px 6px; border-radius: 999px;
  background: var(--lv-bg); border: 1px solid var(--lv-border); color: var(--lv-muted);
}

.cv-out {
  margin: 0; font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 12.5px;
  line-height: 1.55; white-space: pre-wrap; word-break: break-word;
}
.cv-out .err { color: var(--lv-bad); font-weight: 600; }
.cv-out .ok { color: var(--lv-good); }
.cv-out .dim { color: var(--lv-muted); }
.cv-empty, .cv-empty-sm { font-size: 12.5px; color: var(--lv-muted); font-style: italic; }

.cv-pipe { display: flex; flex-wrap: nowrap; align-items: stretch; gap: 8px; overflow-x: auto; padding-bottom: 4px; }
.cv-pipe-box {
  flex: 1 1 200px; min-width: 170px;
  border: 1px solid var(--lv-border); border-radius: 10px; background: var(--lv-panel);
  padding: 10px 12px; display: flex; flex-direction: column; gap: 6px;
  transition: transform 0.35s cubic-bezier(0.16, 1, 0.3, 1), border-color 0.3s ease, background 0.3s ease, opacity 0.3s ease;
}
.cv-pipe-box.on { border-color: var(--lv-flow); background: var(--lv-flow-bg); transform: translateY(-2px); }
.cv-pipe-box.file.on { border-color: var(--lv-good); background: var(--lv-good-bg); }
.cv-pipe-box.dim { opacity: 0.45; }
.cv-pipe-head { display: flex; align-items: center; gap: 6px; font-size: 11px; font-weight: 700; text-transform: uppercase; letter-spacing: 0.04em; color: var(--lv-muted); }
.cv-pipe-cmd { font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 12px; font-weight: 700; }
.cv-pipe-lines { display: flex; flex-direction: column; gap: 3px; font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 11.5px; }
.cv-pipe-line { padding: 2px 6px; border-radius: 4px; background: var(--lv-bg); border: 1px solid var(--lv-border); white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
.cv-pipe-line.match { background: var(--lv-key-bg); border-color: var(--lv-key); }
.cv-pipe-line.out { background: var(--lv-good-bg); border-color: var(--lv-good); color: var(--lv-good); font-weight: 700; }
.cv-pipe-arrow {
  display: flex; flex-direction: column; align-items: center; justify-content: center; gap: 2px;
  color: var(--lv-muted); font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 12px; font-weight: 700;
  transition: color 0.3s ease, transform 0.3s ease;
}
.cv-pipe-arrow.on { color: var(--lv-flow); transform: translateX(2px); }
.cv-ic { width: 14px; height: 14px; flex: none; }
.cv-arrow-ic { width: 16px; height: 16px; }

@media (max-width: 640px) {
  .cv-grid { grid-template-columns: 1fr; }
  .cv-pipe { flex-direction: column; }
  .cv-pipe-arrow { flex-direction: row; padding: 2px 0; }
  .cv-arrow-ic { transform: rotate(90deg); }
}

@media (prefers-reduced-motion: reduce) {
  .cv-node, .cv-pipe-box, .cv-pipe-arrow { transition: none; }
}
</style>
