<script setup>
// Сцена ::git-viz: зони Git (working / staging / repo / remote / stash), граф комітів та конфліктні маркери.
import { computed } from 'vue'

const props = defineProps({
  scene: { type: Object, required: true },
  step: { type: Object, required: true },
})

// --- Граф: картки комітів, автоматичне розташування вказівників, щільний viewBox ---
const CW = 120 // ширина картки коміту
const CH = 48 // висота картки
const PH = 24 // висота «пігулки» вказівника
const GAP = 6

const allGraphSteps = computed(() => (props.scene.steps || []).filter((st) => st.graph))

// Масштаб координат із JSON, щоб картки не накладалися (JSON малювали для кружечків).
const scaleXY = computed(() => {
  let minDx = Infinity
  let minDy = Infinity
  for (const st of allGraphSteps.value) {
    const ns = st.graph.nodes || []
    for (let i = 0; i < ns.length; i++) {
      for (let j = i + 1; j < ns.length; j++) {
        const dx = Math.abs(ns[i].x - ns[j].x)
        const dy = Math.abs(ns[i].y - ns[j].y)
        if (dy < CH) { if (dx > 0) minDx = Math.min(minDx, dx) }
        else if (dx < CW + 10 && dy > 0) minDy = Math.min(minDy, dy)
      }
    }
  }
  return {
    sx: Number.isFinite(minDx) ? Math.max(1, (CW + 44) / minDx) : 1,
    sy: Number.isFinite(minDy) ? Math.max(1, (CH + 2 * (PH + GAP) + 10) / minDy) : 1,
  }
})

const refW = (name) => Math.round(name.length * 7.7 + 20)

const layoutOf = (step) => {
  const { sx, sy } = scaleXY.value
  const g = step.graph || {}
  const nodes = (g.nodes || []).map((n) => ({ ...n, px: n.x * sx, py: n.y * sy, label: n.short || n.id }))
  const byId = {}
  for (const n of nodes) byId[n.id] = n
  const edges = []
  for (const e of g.edges || []) {
    const a = byId[e[0]]
    const b = byId[e[1]]
    if (!a || !b) continue
    const dir = b.px >= a.px ? 1 : -1
    const x1 = a.px + (Math.abs(b.px - a.px) < 4 ? 0 : dir * CW / 2)
    const x2 = b.px - (Math.abs(b.px - a.px) < 4 ? 0 : dir * CW / 2)
    const vertical = Math.abs(b.px - a.px) < 4
    const y1 = vertical ? a.py + (b.py > a.py ? CH / 2 : -CH / 2) : a.py
    const y2 = vertical ? b.py + (b.py > a.py ? -CH / 2 : CH / 2) : b.py
    const mx = (x1 + x2) / 2
    const d = vertical ? `M${x1} ${y1} L${x2} ${y2}` : `M${x1} ${y1} C${mx} ${y1} ${mx} ${y2} ${x2} ${y2}`
    edges.push({ key: `${e[0]}-${e[1]}`, d, style: e[2] || 'solid' })
  }
  // вказівники: групуємо за комітом, складаємо стовпчиком над (або під) карткою
  const groups = {}
  const refs = []
  for (const r of g.refs || []) {
    const n = byId[r.target]
    if (!n) { refs.push({ ...r, w: refW(r.name), cx: (r.x ?? 0) * sx, cy: (r.y ?? 0) * sy, link: null }); continue }
    const below = r.y != null && r.y > n.y
    const k = `${r.target}:${below ? 'b' : 'a'}`
    ;(groups[k] ||= []).push({ r, n, below })
  }
  for (const list of Object.values(groups)) {
    list.forEach(({ r, n, below }, i) => {
      const off = CH / 2 + GAP + PH / 2 + i * (PH + GAP)
      const cy = below ? n.py + off : n.py - off
      refs.push({ ...r, w: refW(r.name), cx: n.px, cy, link: i === 0 ? { x: n.px, y1: below ? n.py + CH / 2 : n.py - CH / 2, y2: below ? cy - PH / 2 : cy + PH / 2 } : null })
    })
  }
  return { nodes, edges, refs }
}

const graphLayout = computed(() => layoutOf(props.step))

// Єдиний viewBox для всіх кроків сцени, щоб схема не «стрибала» і не мала порожніх полів.
const graphBox = computed(() => {
  let x0 = Infinity; let y0 = Infinity; let x1 = -Infinity; let y1 = -Infinity
  for (const st of allGraphSteps.value) {
    const l = layoutOf(st)
    for (const n of l.nodes) {
      x0 = Math.min(x0, n.px - CW / 2); x1 = Math.max(x1, n.px + CW / 2)
      y0 = Math.min(y0, n.py - CH / 2); y1 = Math.max(y1, n.py + CH / 2)
    }
    for (const r of l.refs) {
      x0 = Math.min(x0, r.cx - r.w / 2); x1 = Math.max(x1, r.cx + r.w / 2)
      y0 = Math.min(y0, r.cy - PH / 2); y1 = Math.max(y1, r.cy + PH / 2)
    }
  }
  if (!Number.isFinite(x0)) return { vb: '0 0 600 150', w: 600 }
  const pad = 14
  const w = x1 - x0 + pad * 2
  const h = y1 - y0 + pad * 2
  return { vb: `${x0 - pad} ${y0 - pad} ${w} ${h}`, w }
})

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
        :viewBox="graphBox.vb"
        :style="{ maxWidth: `${Math.round(graphBox.w * 1.25)}px` }"
        role="img"
        aria-label="Граф комітів Git"
      >
        <path
          v-for="edge in graphLayout.edges"
          :key="`e-${edge.key}`"
          :d="edge.d"
          class="gv-edge"
          :class="edge.style"
          fill="none"
        />

        <g
          v-for="node in graphLayout.nodes"
          :key="node.id"
          class="gv-node"
          :class="node.state || 'normal'"
          :style="{ transform: `translate(${node.px}px, ${node.py}px)` }"
        >
          <rect :x="-CW / 2" :y="-CH / 2" :width="CW" :height="CH" rx="10" />
          <text text-anchor="middle" :dy="node.caption ? -3 : 5" class="gv-node-txt">{{ node.label }}</text>
          <text v-if="node.caption" text-anchor="middle" dy="14" class="gv-node-cap">{{ node.caption }}</text>
        </g>

        <!-- Вказівники гілок, HEAD, origin/main, tag -->
        <g
          v-for="refItem in graphLayout.refs"
          :key="`${refItem.kind}-${refItem.name}`"
          class="gv-ref"
          :class="refItem.kind"
          :style="{ transform: `translate(${refItem.cx}px, ${refItem.cy}px)` }"
        >
          <line v-if="refItem.link" class="gv-ref-link" x1="0" :y1="refItem.link.y1 - refItem.cy" x2="0" :y2="refItem.link.y2 - refItem.cy" />
          <rect :x="-refItem.w / 2" :y="-PH / 2" :width="refItem.w" :height="PH" rx="12" />
          <text text-anchor="middle" dy="4.5" class="gv-ref-txt">{{ refItem.name }}</text>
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
.gv-svg { width: 100%; height: auto; display: block; margin: 0 auto; overflow: visible; }
.gv-edge { stroke: var(--lv-muted); stroke-width: 2.4; stroke-linecap: round; transition: stroke 0.35s ease; }
.gv-edge.dashed { stroke-dasharray: 6 5; }
.gv-edge.active { stroke: var(--lv-flow); stroke-width: 3; }
.gv-node, .gv-ref { transition: transform 0.5s cubic-bezier(0.16, 1, 0.3, 1); }
.gv-node rect { fill: var(--lv-bg); stroke: var(--lv-flow); stroke-width: 2; transition: fill 0.3s ease, stroke 0.3s ease; }
.gv-node.new rect { fill: var(--lv-good-bg); stroke: var(--lv-good); }
.gv-node.remote rect { fill: var(--lv-key-bg); stroke: var(--lv-key); }
.gv-node.merge rect { fill: var(--lv-flow-bg); stroke: var(--lv-flow); stroke-width: 3; }
.gv-node.reverted rect, .gv-node.dropped rect { fill: var(--lv-bad-bg); stroke: var(--lv-bad); opacity: 0.7; }
.gv-node.dropped rect { stroke-dasharray: 5 4; }
.gv-node-txt { fill: var(--lv-text); font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 14px; font-weight: 700; }
.gv-node-cap { fill: var(--lv-muted); font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 11.5px; }

.gv-ref rect { stroke-width: 1.5; }
.gv-ref-link { stroke: var(--lv-muted); stroke-width: 1.5; stroke-dasharray: 2 3; }
.gv-ref.head rect { fill: var(--lv-flow); stroke: var(--lv-flow); }
.gv-ref.head .gv-ref-txt { fill: #fff; }
.gv-ref.branch rect { fill: var(--lv-good-bg); stroke: var(--lv-good); }
.gv-ref.branch .gv-ref-txt { fill: var(--lv-good); }
.gv-ref.remote rect { fill: var(--lv-key-bg); stroke: var(--lv-key); }
.gv-ref.remote .gv-ref-txt { fill: var(--lv-key); }
.gv-ref.tag rect { fill: var(--lv-bg); stroke: var(--lv-muted); }
.gv-ref.tag .gv-ref-txt { fill: var(--lv-text); }
.gv-ref-txt { font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 12.5px; font-weight: 700; }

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
  .gv-zone, .gv-file, .gv-edge, .gv-node, .gv-ref { transition: none; }
}
</style>
