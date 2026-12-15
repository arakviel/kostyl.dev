<script setup>
// Сцени ::threads-viz: потоки, спільні дані, блокування та кінцевий автомат async-методу.
import { computed } from 'vue'

const props = defineProps({
  scene: { type: Object, required: true },
  step: { type: Object, required: true },
})

const out = computed(() => props.scene.steps.at(-1).out)
const machine = computed(() => props.step.machine)
const hasLocal = computed(() => props.scene.steps.some(s => s.threads.some(t => t.local)))

const STATE = { idle: 'не виконується', run: 'виконується', wait: 'чекає', done: 'завершив' }
const badge = name => name.startsWith('Потік ') ? name.slice(-1).toLowerCase() : null

// хто щойно записав у спільну змінну: значення «летить» з його копії
const writer = computed(() => {
  const at = props.scene.steps.indexOf(props.step)
  if (at < 1) return null

  const before = props.scene.steps[at - 1].threads
  const found = props.step.threads.find((t, i) => t.local && t.state === 'done' && before[i].state !== 'done' && /записав|вийшов/.test(t.action))
  return found ? badge(found.name) : null
})

const read = (thread, i) => {
  const at = props.scene.steps.indexOf(props.step)
  return thread.action === 'прочитав' && at > 0 && props.scene.steps[at - 1].threads[i].action !== 'прочитав'
}

const counter = computed(() => props.step.shared.find(s => s.name === 'counter'))
const fields = computed(() => [{ n: '<>1__state' }, { n: 'bytes' }].map(f => machine.value?.fields.find(x => x.n === f.n) ?? { ...f, v: '—' }))
</script>

<template>
  <div class="tv-stage">
    <div class="tv-threads">
      <div
        v-for="(thread, i) in step.threads" :key="thread.name" class="tv-thread"
        :class="[`is-${thread.state}`, badge(thread.name) && `who-${badge(thread.name)}`]"
      >
        <div class="tv-head"><b>{{ thread.name }}</b><span class="tv-state">{{ STATE[thread.state] }}</span></div>
        <div class="tv-action">
          <UIcon v-if="thread.state === 'wait'" name="i-lucide-hourglass" class="lv-icon" />{{ thread.action }}
        </div>
        <div v-if="hasLocal" class="tv-local">
          <span
            v-if="thread.local" :key="thread.local" class="tv-chip" :data-v="`local-${badge(thread.name)}`"
            :data-from="read(thread, i) && counter ? 'shared-counter' : null"
          >{{ thread.local }}</span>
          <span v-else class="tv-muted">копії ще немає</span>
        </div>
      </div>
    </div>

    <div v-if="step.shared.length" class="tv-shared">
      <div class="lv-label">спільне для обох потоків</div>
      <div class="tv-cells">
        <div v-for="cell in step.shared" :key="cell.name" class="tv-cell" :class="[cell.owner && `held who-${badge(cell.owner)}`, { changed: cell.changed }]">
          <span class="tv-muted">{{ cell.name }}</span>
          <b
            :key="`${cell.value}-${cell.name === 'counter' ? writer : ''}`" :data-v="`shared-${cell.name}`"
            :data-from="cell.name === 'counter' && writer ? `local-${writer}` : null"
          >{{ cell.value }}</b>
          <span class="tv-owner">
            <template v-if="cell.owner"><UIcon name="i-lucide-lock" class="lv-icon" />{{ cell.owner }}</template>
          </span>
        </div>
      </div>
    </div>

    <div v-if="machine" class="tv-machine">
      <div class="tv-panel">
        <div class="lv-label">Task&lt;int&gt;</div>
        <b :class="{ 'lv-good': machine.task.startsWith('завершена') }">{{ machine.task }}</b>
      </div>
      <div class="tv-panel">
        <div class="lv-label">автомат CalculateAsync</div>
        <div v-for="field in fields" :key="field.n" class="tv-field">
          <span>{{ field.n }}</span>
          <b :key="field.v" :class="{ changed: field.c }">{{ field.v }}</b>
        </div>
      </div>
      <div class="tv-panel">
        <div class="lv-label">ввід-вивід</div>
        <div v-for="op in machine.operations" :key="op.name" class="tv-field">
          <span>{{ op.name }}</span>
          <b :class="op.done ? 'lv-good' : 'tv-muted'">{{ op.done ? 'готово' : 'триває' }}</b>
        </div>
      </div>
    </div>

    <div v-if="out.length" class="tv-console">
      <div class="lv-label">консоль</div>
      <div class="lv-zone">
        <div class="tv-out lv-ghost">{{ out.join('\n') }}</div>
        <div class="tv-out"><template v-if="step.out.length">{{ step.out.join('\n') }}</template><span v-else class="tv-muted">поки нічого не виведено</span></div>
      </div>
    </div>

    <p class="tv-caveat"><UIcon name="i-lucide-info" class="lv-icon" />{{ scene.caveat }}</p>
  </div>
</template>

<style scoped>
.tv-stage { display: flex; flex-direction: column; gap: 10px; padding: 12px 18px 14px; font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 13px; line-height: 1.45; }
.tv-stage .lv-label { padding: 0 0 4px; }
.tv-muted { color: var(--lv-muted); font-weight: 400; font-size: 11px; }

.tv-threads { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 10px; max-width: 640px; }
.tv-thread { display: flex; flex-direction: column; gap: 4px; min-width: 0; padding: 8px 12px 10px; border: 1.5px solid var(--lv-border); border-top: 3px solid var(--lv-muted); border-radius: 10px; background: var(--lv-panel); transition: border-color 0.25s, background-color 0.25s, opacity 0.25s; }
.tv-thread.who-a { border-top-color: var(--lv-flow); }
.tv-thread.who-b { border-top-color: var(--lv-key); }
.tv-thread.is-idle { opacity: 0.6; }
.tv-thread.is-wait { border-color: var(--lv-bad); border-style: dashed; background: var(--lv-bad-bg); }
.tv-head { display: flex; flex-wrap: wrap; align-items: baseline; justify-content: space-between; gap: 2px 8px; }
.tv-state { font-size: 11px; color: var(--lv-muted); }
.is-wait .tv-state { color: var(--lv-bad); font-weight: 700; }
.is-run .tv-state { color: var(--lv-flow); font-weight: 700; }
.is-done .tv-state { color: var(--lv-good); }
.tv-action { display: flex; align-items: center; gap: 5px; min-height: 2.9em; }
.tv-local { min-height: 24px; }
.tv-chip { display: inline-block; position: relative; padding: 1px 9px; border: 1.5px solid var(--lv-flow); border-radius: 6px; background: var(--lv-flow-bg); font-weight: 600; white-space: nowrap; }
.who-b .tv-chip { border-color: var(--lv-key); background: var(--lv-key-bg); }

.tv-cells { display: flex; flex-wrap: wrap; gap: 10px; }
.tv-cell { display: flex; flex-direction: column; align-items: center; min-width: 130px; padding: 4px 12px 6px; border: 1.5px solid var(--lv-border); border-radius: 10px; transition: border-color 0.25s, background-color 0.25s; }
.tv-cell b { position: relative; font-size: 17px; animation: tv-pop 0.45s cubic-bezier(0.34, 1.56, 0.64, 1); }
.tv-cell.held.who-a { border-color: var(--lv-flow); background: var(--lv-flow-bg); }
.tv-cell.held.who-b { border-color: var(--lv-key); background: var(--lv-key-bg); }
.tv-owner { display: flex; align-items: center; gap: 4px; min-height: 16px; font-size: 11px; }
.tv-owner .lv-icon { width: 11px; height: 11px; }

.tv-machine { display: grid; grid-template-columns: repeat(3, minmax(0, 1fr)); gap: 10px; max-width: 640px; }
.tv-panel { min-width: 0; padding: 6px 10px 8px; border: 1.5px solid var(--lv-border); border-radius: 10px; background: var(--lv-panel); }
.tv-field { display: flex; flex-wrap: wrap; justify-content: space-between; gap: 2px 8px; }
.tv-field b.changed { color: var(--lv-key); animation: tv-pop 0.45s cubic-bezier(0.34, 1.56, 0.64, 1); }

.tv-out { white-space: pre-wrap; min-height: 32px; padding: 6px 10px; border-radius: 8px; background: var(--lv-panel); border: 1px solid var(--lv-border); }
.tv-caveat { display: flex; gap: 6px; margin: 0; font-family: inherit; font-size: 11px; color: var(--lv-muted); }
.tv-caveat .lv-icon { width: 13px; height: 13px; margin-top: 1px; }

@keyframes tv-pop { from { transform: scale(1.35); } to { transform: none; } }

@media (max-width: 640px) {
  .tv-stage { padding: 10px 10px 12px; font-size: 12px; }
  .tv-threads { gap: 8px; }
  .tv-thread { padding: 6px 8px 8px; }
  .tv-head { flex-direction: column; gap: 0; }
  .tv-action { min-height: 4.4em; align-items: flex-start; }
  .tv-action .lv-icon { margin-top: 2px; }
  .tv-cells { gap: 8px; }
  .tv-cell { flex: 1 1 0; min-width: 0; padding-inline: 6px; }
  .tv-machine { grid-template-columns: 1fr; gap: 8px; }
}

@media (prefers-reduced-motion: reduce) {
  .tv-cell b, .tv-field b.changed { animation: none; }
  .tv-thread, .tv-cell { transition: none; }
}
</style>
