<script setup>
// Сцени ::web-viz: прохід запиту крізь middleware та часи життя сервісів у DI.
import { computed } from 'vue'

const props = defineProps({
  scene: { type: Object, required: true },
  step: { type: Object, required: true },
})

const out = computed(() => props.scene.steps.at(-1).out)
const pipeline = computed(() => props.step.pipeline)
const di = computed(() => props.step.di)

const STATE = { idle: 'ще не виконувався', run: 'виконується', wait: 'чекає next()', done: 'завершив', skipped: 'не викликано', failed: 'перервано винятком' }

// місце під найбільшу кількість екземплярів у кожній коробці відведене одразу
const room = computed(() => {
  const most = {}
  for (const st of props.scene.steps) {
    for (const box of st.di?.boxes ?? []) most[box.id] = Math.max(most[box.id] ?? 0, box.items.length)
  }
  return most
})
const holds = computed(() => props.scene.steps.some(s => s.di?.boxes.some(b => b.items.some(i => i.holds))))
const BOX = { none: 'ще не створений', open: 'відкритий', closed: 'закритий' }
</script>

<template>
  <div class="wv-stage">
    <!-- middleware -->
    <template v-if="pipeline">
      <div class="wv-request">
        <span class="wv-chip">{{ pipeline.request || 'запиту ще немає' }}</span>
        <span v-if="pipeline.status" class="wv-chip" :class="pipeline.status < 300 ? 'good' : 'bad'">відповідь {{ pipeline.status }}</span>
      </div>

      <div class="wv-layers">
        <div
          v-for="(layer, i) in pipeline.layers" :key="layer.id" class="wv-layer" :style="{ '--depth': i }"
          :class="[`is-${layer.state}`, { at: pipeline.at === layer.id }]"
        >
          <b>{{ layer.title }}</b>
          <span v-if="pipeline.at === layer.id && pipeline.direction" class="wv-token" :class="pipeline.direction" data-v="token">
            <UIcon :name="pipeline.direction === 'in' ? 'i-lucide-arrow-down' : 'i-lucide-arrow-up'" class="lv-icon" />{{ pipeline.direction === 'in' ? 'запит' : 'відповідь' }}
          </span>
          <span class="wv-state">{{ STATE[layer.state] }}</span>
        </div>
      </div>
    </template>

    <!-- DI -->
    <template v-if="di">
      <div class="wv-boxes">
        <div v-for="box in di.boxes" :key="box.id" class="wv-box" :class="[`is-${box.state}`, box.id]">
          <div class="wv-head"><b>{{ box.title }}</b><span class="wv-muted">{{ BOX[box.state] }}</span></div>
          <div class="wv-items" :style="{ '--n': room[box.id] || 1, '--h': holds ? '46px' : '30px' }">
            <div
              v-for="item in box.items" :key="item.id" class="wv-item"
              :class="[`life-${item.lifetime}`, { got: di.got === item.id && box.state !== 'closed', disposed: item.disposed }]"
            >
              <div class="wv-line">
                <b>{{ item.id }}</b>
                <span class="wv-muted">{{ item.disposed ? 'Dispose()' : item.lifetime }}</span>
                <span v-if="di.got === item.id && box.state !== 'closed'" class="wv-fresh">{{ di.fresh ? 'новий' : 'той самий' }}</span>
              </div>
              <div v-if="item.holds" class="wv-holds"><UIcon name="i-lucide-lock" class="lv-icon" />тримає {{ item.holds }}</div>
            </div>
            <span v-if="!box.items.length" class="wv-muted wv-none">порожньо</span>
          </div>
        </div>
      </div>
    </template>

    <div v-if="out.length" class="wv-console">
      <div class="lv-label">консоль сервера</div>
      <div class="lv-zone">
        <div class="wv-out lv-ghost">{{ out.join('\n') }}</div>
        <div class="wv-out"><template v-if="step.out.length">{{ step.out.join('\n') }}</template><span v-else class="wv-muted">поки нічого не виведено</span></div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.wv-stage { display: flex; flex-direction: column; gap: 10px; padding: 12px 18px 16px; font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 13px; line-height: 1.4; }
.wv-stage .lv-label { padding: 0 0 4px; }
.wv-muted { color: var(--lv-muted); font-weight: 400; font-size: 11px; }

/* конвеєр */
.wv-request { display: flex; flex-wrap: wrap; gap: 8px; min-height: 26px; }
.wv-chip { padding: 2px 10px; border: 1.5px solid var(--lv-border); border-radius: 999px; font-size: 12px; white-space: pre-wrap; }
.wv-chip.good { border-color: var(--lv-good); background: var(--lv-good-bg); color: var(--lv-good); font-weight: 700; }
.wv-chip.bad { border-color: var(--lv-bad); background: var(--lv-bad-bg); color: var(--lv-bad); font-weight: 700; }
.wv-layers { display: flex; flex-direction: column; gap: 6px; max-width: 600px; }
.wv-layer { display: flex; flex-wrap: wrap; align-items: center; gap: 4px 12px; margin-inline: calc(var(--depth) * 22px) 0; min-height: 44px; padding: 8px 12px; border: 1.5px solid var(--lv-border); border-radius: 10px; background: var(--lv-panel); transition: border-color 0.25s, background-color 0.25s, opacity 0.25s, box-shadow 0.25s; }
.wv-layer.is-run { border-color: var(--lv-flow); background: var(--lv-flow-bg); }
.wv-layer.is-wait { border-color: var(--lv-key); }
.wv-layer.is-done { border-color: var(--lv-good); }
.wv-layer.is-skipped { opacity: 0.45; border-style: dashed; }
.wv-layer.is-failed { border-color: var(--lv-bad); border-style: dashed; }
.wv-layer.is-failed .wv-state { color: var(--lv-bad); }
.wv-layer.at { box-shadow: 0 0 0 3px var(--lv-flow-bg); }
.wv-state { margin-left: auto; font-size: 11px; color: var(--lv-muted); white-space: nowrap; }
.wv-token { display: inline-flex; position: relative; align-items: center; gap: 4px; padding: 1px 9px; border-radius: 999px; background: var(--lv-flow); color: #fff; font-size: 11px; font-weight: 700; }
.wv-token.out { background: var(--lv-good); color: var(--lv-bg); }

/* DI */
.wv-boxes { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 10px; max-width: 640px; }
.wv-box { min-width: 0; padding: 7px 10px 10px; border: 1.5px solid var(--lv-border); border-radius: 10px; background: var(--lv-panel); transition: opacity 0.25s, border-color 0.25s; }
.wv-box.root { grid-column: 1 / -1; }
.wv-box.is-open { border-color: var(--lv-flow); }
.wv-box.is-none { border-style: dashed; opacity: 0.55; }
.wv-box.is-closed { opacity: 0.6; }
.wv-head { display: flex; flex-wrap: wrap; align-items: baseline; justify-content: space-between; gap: 2px 8px; margin-bottom: 6px; font-size: 12px; }
.wv-items { display: flex; flex-direction: column; gap: 5px; min-height: calc(var(--n) * (var(--h) + 5px) - 5px); }
.wv-none { padding-top: 6px; }
.wv-item { display: flex; flex-direction: column; justify-content: center; min-height: 30px; padding: 2px 8px; border: 1.5px solid var(--lv-border); border-radius: 8px; background: var(--lv-bg); animation: wv-pop 0.45s cubic-bezier(0.34, 1.56, 0.64, 1); transition: border-color 0.25s, box-shadow 0.25s; }
.wv-item.life-singleton { border-color: var(--lv-key); }
.wv-item.life-scoped { border-color: var(--lv-flow); }
.wv-item.life-transient { border-color: var(--lv-good); }
.wv-item.got { box-shadow: 0 0 0 3px var(--lv-key-bg); background: var(--lv-key-bg); }
.wv-item.disposed { border-color: var(--lv-bad); border-style: dashed; }
.wv-item.disposed b { text-decoration: line-through; color: var(--lv-muted); }
.wv-line { display: flex; flex-wrap: wrap; align-items: center; gap: 2px 8px; }
.wv-fresh { margin-left: auto; font-size: 10px; font-weight: 700; color: var(--lv-key); }
.wv-holds { display: flex; align-items: center; gap: 4px; font-size: 11px; color: var(--lv-bad); }
.wv-holds .lv-icon { width: 11px; height: 11px; }

.wv-out { white-space: pre-wrap; min-height: 32px; padding: 6px 10px; border-radius: 8px; background: var(--lv-panel); border: 1px solid var(--lv-border); }

@keyframes wv-pop { from { opacity: 0; transform: scale(0.92); } to { opacity: 1; transform: none; } }

@media (max-width: 640px) {
  .wv-stage { padding: 10px 10px 12px; font-size: 12px; }
  .wv-layer { margin-inline: calc(var(--depth) * 10px) 0; padding: 7px 9px; min-height: 62px; align-content: center; }
  .wv-boxes { gap: 8px; }
  .wv-box { padding: 6px 7px 8px; }
  .wv-items { --h: 46px !important; }
  .wv-item { min-height: 46px; padding: 2px 6px; }
}

@media (prefers-reduced-motion: reduce) {
  .wv-item { animation: none; }
  .wv-layer, .wv-box, .wv-item { transition: none; }
}
</style>
