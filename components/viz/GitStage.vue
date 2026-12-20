<script setup>
// Сцена ::git-viz: зони Git (working / staging / repo / remote / stash), граф комітів та конфліктні маркери.
import { computed } from 'vue'

const props = defineProps({
  scene: { type: Object, required: true },
  step: { type: Object, required: true },
})

const nodeMap = computed(() => {
  const map = {}
  for (const n of props.step.graph?.nodes || []) map[n.id] = n
  return map
})

const edgeCoords = (edge) => {
  const a = nodeMap.value[edge[0]]
  const b = nodeMap.value[edge[1]]
  if (!a || !b) return null
  return { x1: a.x, y1: a.y, x2: b.x, y2: b.y, style: edge[2] || 'solid' }
}

const zoneLabel = (key) => ({
  working: 'Working tree',
  staging: 'Staging area',
  repo: 'Local .git',
  remote: 'origin (GitHub)',
  stash: 'Stash',
}[key] || key)

const zoneOrder = computed(() => props.scene.zones || ['working', 'staging', 'repo'])
</script>

<template>
  <div class="gv-stage">
    <!-- Зони Git -->
    <div v-if="step.zones" class="gv-zones" :style="{ '--gv-cols': zoneOrder.length }">
      <div
        v-for="(key, idx) in zoneOrder"
        :key="key"
        class="gv-zone"
        :class="{ on: step.activeZone === key || step.activeZones?.includes(key) }"
      >
        <div class="gv-zone-head">
          <UIcon
            :name="key === 'remote' ? 'i-lucide-cloud' : key === 'repo' ? 'i-lucide-database' : key === 'staging' ? 'i-lucide-layers' : key === 'stash' ? 'i-lucide-archive' : 'i-lucide-folder-code'"
            class="gv-ic"
          />
          <span>{{ zoneLabel(key) }}</span>
        </div>
        <div class="gv-files">
          <div
            v-for="item in (step.zones[key] || [])"
            :key="`${key}-${item.name}`"
            class="gv-file"
            :class="item.status"
          >
            <span class="gv-file-name">{{ item.name }}</span>
            <span v-if="item.note" class="gv-file-note">{{ item.note }}</span>
          </div>
          <div v-if="!(step.zones[key] || []).length" class="gv-empty">порожньо</div>
        </div>
        <span v-if="idx < zoneOrder.length - 1 && step.flow === `${key}->${zoneOrder[idx + 1]}`" class="gv-flow-tag right">
          <UIcon name="i-lucide-arrow-right" class="gv-ic-sm" />
        </span>
        <span v-if="idx > 0 && step.flow === `${key}->${zoneOrder[idx - 1]}`" class="gv-flow-tag left">
          <UIcon name="i-lucide-arrow-left" class="gv-ic-sm" />
        </span>
      </div>
    </div>

    <!-- Граф комітів (SVG + HTML-підписи) -->
    <div v-if="step.graph" class="gv-graph-wrap">
      <div class="gv-graph-title">Граф історії</div>
      <svg
        class="gv-svg"
        :viewBox="step.graph.viewBox || '0 0 640 165'"
        role="img"
        aria-label="Граф комітів Git"
      >
        <template v-for="(edge, idx) in (step.graph.edges || [])" :key="`e-${idx}`">
          <line
            v-if="edgeCoords(edge)"
            :x1="edgeCoords(edge).x1"
            :y1="edgeCoords(edge).y1"
            :x2="edgeCoords(edge).x2"
            :y2="edgeCoords(edge).y2"
            class="gv-edge"
            :class="edgeCoords(edge).style"
          />
        </template>

        <g
          v-for="node in (step.graph.nodes || [])"
          :key="node.id"
          class="gv-node"
          :class="node.state || 'normal'"
          :transform="`translate(${node.x}, ${node.y})`"
        >
          <circle r="15" />
          <text text-anchor="middle" dy="4" class="gv-node-txt">{{ node.short || node.id }}</text>
          <text v-if="node.caption" text-anchor="middle" dy="30" class="gv-node-cap">{{ node.caption }}</text>
        </g>

        <!-- Вказівники гілок, HEAD, origin/main, tag -->
        <g
          v-for="refItem in (step.graph.refs || [])"
          :key="`${refItem.kind}-${refItem.name}`"
          class="gv-ref"
          :class="refItem.kind"
          :transform="`translate(${refItem.x ?? nodeMap[refItem.target]?.x ?? 0}, ${refItem.y ?? ((nodeMap[refItem.target]?.y ?? 80) - 34)})`"
        >
          <rect
            :x="-Math.max(24, refItem.name.length * 4.1 + 10)"
            y="-11"
            :width="Math.max(48, refItem.name.length * 8.2 + 20)"
            height="20"
            rx="6"
          />
          <text text-anchor="middle" dy="3" class="gv-ref-txt">{{ refItem.name }}</text>
        </g>
      </svg>
    </div>

    <!-- Фрагмент файлу з конфліктом -->
    <div v-if="step.conflict" class="gv-conflict">
      <div class="gv-graph-title">{{ step.conflictTitle || 'Фрагмент файлу' }}</div>
      <div
        v-for="(line, i) in step.conflict"
        :key="i"
        class="gv-cline"
        :class="line.kind"
      >
        {{ line.text }}
      </div>
    </div>

    <!-- Короткий статус / вивід -->
    <div v-if="step.statusLine" class="gv-status" :class="step.statusKind || 'info'">
      {{ step.statusLine }}
    </div>
  </div>
</template>

<style scoped>
.gv-stage { padding: 14px 16px; display: flex; flex-direction: column; gap: 12px; }
.gv-zones {
  display: grid;
  grid-template-columns: repeat(var(--gv-cols, 3), minmax(0, 1fr));
  gap: 10px;
}
.gv-zone {
  position: relative;
  border: 1px solid var(--lv-border); border-radius: 10px; background: var(--lv-panel);
  padding: 10px; min-height: 92px;
  transition: border-color 0.35s ease, background 0.35s ease, transform 0.35s cubic-bezier(0.16, 1, 0.3, 1);
}
.gv-zone.on { border-color: var(--lv-flow); background: var(--lv-flow-bg); transform: translateY(-2px); }
.gv-zone-head {
  display: flex; align-items: center; gap: 6px;
  font-size: 11px; font-weight: 700; text-transform: uppercase; letter-spacing: 0.04em;
  color: var(--lv-muted); margin-bottom: 8px;
}
.gv-files { display: flex; flex-direction: column; gap: 5px; }
.gv-file {
  display: flex; align-items: center; justify-content: space-between; gap: 6px;
  padding: 4px 8px; border-radius: 6px;
  background: var(--lv-bg); border: 1px solid var(--lv-border);
  font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 11.5px;
  transition: background 0.3s ease, border-color 0.3s ease;
}
.gv-file.staged { background: var(--lv-good-bg); border-color: var(--lv-good); color: var(--lv-good); }
.gv-file.modified { background: var(--lv-key-bg); border-color: var(--lv-key); color: var(--lv-key); }
.gv-file.untracked { border-style: dashed; color: var(--lv-muted); }
.gv-file.conflict { background: var(--lv-bad-bg); border-color: var(--lv-bad); color: var(--lv-bad); font-weight: 700; }
.gv-file.clean { color: var(--lv-text); }
.gv-file.deleted { opacity: 0.5; text-decoration: line-through; color: var(--lv-bad); }
.gv-file-name { overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
.gv-file-note { font-size: 10px; opacity: 0.85; flex: none; }
.gv-empty { font-size: 11.5px; color: var(--lv-muted); font-style: italic; }

.gv-flow-tag {
  position: absolute; top: 50%; transform: translateY(-50%);
  width: 22px; height: 22px; border-radius: 999px;
  display: inline-flex; align-items: center; justify-content: center;
  background: var(--lv-flow); color: #fff; z-index: 2;
}
.gv-flow-tag.right { right: -16px; }
.gv-flow-tag.left { left: -16px; }

.gv-graph-wrap, .gv-conflict {
  border: 1px solid var(--lv-border); border-radius: 10px; background: var(--lv-panel);
  padding: 10px 12px;
}
.gv-graph-title {
  font-size: 11px; font-weight: 700; text-transform: uppercase; letter-spacing: 0.04em;
  color: var(--lv-muted); margin-bottom: 6px;
}
.gv-svg { width: 100%; height: auto; display: block; overflow: visible; }
.gv-edge { stroke: var(--lv-muted); stroke-width: 2.2; transition: all 0.35s ease; }
.gv-edge.dashed { stroke-dasharray: 5 4; }
.gv-edge.active { stroke: var(--lv-flow); stroke-width: 2.8; }
.gv-node { transition: transform 0.45s cubic-bezier(0.16, 1, 0.3, 1); }
.gv-node circle { fill: var(--lv-bg); stroke: var(--lv-flow); stroke-width: 2.5; transition: fill 0.3s ease, stroke 0.3s ease; }
.gv-node.new circle { fill: var(--lv-good-bg); stroke: var(--lv-good); }
.gv-node.remote circle { fill: var(--lv-key-bg); stroke: var(--lv-key); }
.gv-node.merge circle { fill: var(--lv-flow-bg); stroke: var(--lv-flow); stroke-width: 3; }
.gv-node.reverted circle, .gv-node.dropped circle { fill: var(--lv-bad-bg); stroke: var(--lv-bad); opacity: 0.65; }
.gv-node.dropped circle { stroke-dasharray: 4 3; }
.gv-node-txt { fill: var(--lv-text); font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 9.5px; font-weight: 700; }
.gv-node-cap { fill: var(--lv-muted); font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 9px; }

.gv-ref rect { stroke-width: 1.5; transition: transform 0.35s ease; }
.gv-ref.head rect { fill: var(--lv-flow); stroke: var(--lv-flow); }
.gv-ref.head .gv-ref-txt { fill: #fff; }
.gv-ref.branch rect { fill: var(--lv-good-bg); stroke: var(--lv-good); }
.gv-ref.branch .gv-ref-txt { fill: var(--lv-good); }
.gv-ref.remote rect { fill: var(--lv-key-bg); stroke: var(--lv-key); }
.gv-ref.remote .gv-ref-txt { fill: var(--lv-key); }
.gv-ref.tag rect { fill: var(--lv-bg); stroke: var(--lv-muted); }
.gv-ref.tag .gv-ref-txt { fill: var(--lv-text); }
.gv-ref-txt { font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 9.5px; font-weight: 700; }

.gv-conflict { font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 12.5px; line-height: 1.6; }
.gv-cline { padding: 1px 8px; border-radius: 4px; white-space: pre; }
.gv-cline.head { background: var(--lv-flow-bg); color: var(--lv-flow); }
.gv-cline.incoming { background: var(--lv-key-bg); color: var(--lv-key); }
.gv-cline.marker { background: var(--lv-bad-bg); color: var(--lv-bad); font-weight: 700; }
.gv-cline.resolved { background: var(--lv-good-bg); color: var(--lv-good); font-weight: 600; }

.gv-status {
  padding: 6px 10px; border-radius: 8px; font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 12px;
  border: 1px solid var(--lv-border); background: var(--lv-panel);
}
.gv-status.ok { background: var(--lv-good-bg); border-color: var(--lv-good); color: var(--lv-good); }
.gv-status.err { background: var(--lv-bad-bg); border-color: var(--lv-bad); color: var(--lv-bad); }
.gv-status.warn { background: var(--lv-key-bg); border-color: var(--lv-key); color: var(--lv-key); }

.gv-ic { width: 14px; height: 14px; flex: none; }
.gv-ic-sm { width: 13px; height: 13px; }

@media (max-width: 640px) {
  .gv-zones { grid-template-columns: 1fr; }
  .gv-flow-tag { display: none; }
}

@media (prefers-reduced-motion: reduce) {
  .gv-zone, .gv-file, .gv-edge, .gv-node { transition: none; }
}
</style>
