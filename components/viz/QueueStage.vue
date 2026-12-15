<script setup>
// Сцени ::queue-viz: обмежений канал і черги пулу потоків.
import { computed } from 'vue'

const props = defineProps({
  scene: { type: Object, required: true },
  step: { type: Object, required: true },
})

const out = computed(() => props.scene.steps.at(-1).out)
const channel = computed(() => props.step.channel)
const pool = computed(() => props.step.pool)

const producer = computed(() => ({
  writing: channel.value.value ? `пише ${channel.value.value}` : 'готовий писати',
  waiting: `чекає місця для ${channel.value.value}`,
  done: 'завершив запис',
})[channel.value.producer])

const slots = computed(() => Array.from({ length: channel.value.capacity }, (_, i) => channel.value.items[i] ?? null))
const drops = computed(() => props.scene.steps.some(s => s.channel?.dropped?.length))

const WORKER = { idle: 'вільний', busy: 'працює' }
</script>

<template>
  <div class="qv-stage">
    <!-- канал -->
    <template v-if="channel">
      <div class="qv-pipe">
        <div class="qv-end" :class="{ wait: channel.producer === 'waiting' }">
          <div class="qv-title">виробник</div>
          <div class="qv-state">{{ producer }}</div>
          <div class="qv-hold">
            <b v-if="channel.producer === 'waiting'" class="qv-item" :data-v="`i.${channel.value}`">{{ channel.value }}</b>
          </div>
        </div>

        <div class="qv-buffer" :class="{ full: channel.items.length === channel.capacity }">
          <div class="qv-title">канал <span class="qv-muted">{{ channel.items.length }} з {{ channel.capacity }}</span></div>
          <div class="qv-slots">
            <span v-for="(v, i) in slots" :key="i" class="qv-slot"><b v-if="v !== null" class="qv-item" :data-v="`i.${v}`">{{ v }}</b></span>
          </div>
          <div class="qv-ends"><span>читають</span><span>пишуть</span></div>
        </div>

        <div class="qv-end" :class="{ busy: channel.consuming }">
          <div class="qv-title">споживач</div>
          <div class="qv-state">{{ channel.consuming ? `обробляє ${channel.consuming}` : 'не читає' }}</div>
          <div class="qv-hold">
            <b v-if="channel.consuming" class="qv-item" :data-v="`i.${channel.consuming}`">{{ channel.consuming }}</b>
          </div>
        </div>
      </div>

      <div v-if="drops" class="qv-dropped">
        <span class="qv-muted">відкинуто:</span>
        <b v-for="v in channel.dropped" :key="v" class="qv-item bad" :data-v="`i.${v}`">{{ v }}</b>
        <span v-if="!channel.dropped.length" class="qv-muted">ще нічого</span>
      </div>
    </template>

    <!-- пул потоків -->
    <template v-if="pool">
      <div class="qv-queue global" :class="{ from: pool.from === 'global' }">
        <div class="qv-title">спільна черга <span class="qv-muted">перший прийшов — перший вийшов</span></div>
        <div class="qv-chips">
          <b v-for="task in pool.global" :key="task" class="qv-task" :data-v="`w.${task}`">{{ task }}</b>
          <span v-if="!pool.global.length" class="qv-muted">порожня</span>
        </div>
      </div>

      <div class="qv-workers">
        <div v-for="(worker, i) in pool.workers" :key="worker.name" class="qv-worker" :class="{ took: pool.by === i + 1 }">
          <div class="qv-title">
            {{ worker.name }}
            <span class="qv-status" :class="`is-${worker.state}`">{{ WORKER[worker.state] }}</span>
          </div>
          <div class="qv-running">
            <span class="qv-muted">виконує</span>
            <b v-if="worker.running" class="qv-task run" :data-v="`w.${worker.running}`">{{ worker.running }}</b>
            <span v-else class="qv-muted">—</span>
          </div>
          <div class="qv-local" :class="{ from: pool.from === 'steal' && i === 0, own: pool.from === 'own' && pool.by === i + 1 }">
            <div class="qv-muted qv-small">власна черга</div>
            <div class="qv-chips">
              <b v-for="task in worker.local" :key="task" class="qv-task" :data-v="`w.${task}`">{{ task }}</b>
              <span v-if="!worker.local.length" class="qv-muted">порожня</span>
            </div>
            <div class="qv-ends"><span>крадуть звідси</span><span>власник бере звідси</span></div>
          </div>
        </div>
      </div>
    </template>

    <div v-if="out.length" class="qv-console">
      <div class="lv-label">консоль</div>
      <div class="lv-zone">
        <div class="qv-out lv-ghost">{{ out.join('\n') }}</div>
        <div class="qv-out"><template v-if="step.out.length">{{ step.out.join('\n') }}</template><span v-else class="qv-muted">поки нічого не виведено</span></div>
      </div>
    </div>

    <div class="qv-caveat"><UIcon name="i-lucide-info" class="lv-icon" />{{ scene.caveat }}</div>
  </div>
</template>

<style scoped>
.qv-stage { display: flex; flex-direction: column; gap: 10px; padding: 12px 18px 16px; font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 13px; line-height: 1.4; }
.qv-stage .lv-label { padding: 0 0 4px; }
.qv-muted { color: var(--lv-muted); font-weight: 400; }
.qv-small { font-size: 11px; }
.qv-title { display: flex; flex-wrap: wrap; align-items: center; justify-content: space-between; gap: 2px 8px; min-height: 20px; font-size: 12px; font-weight: 700; }
.qv-item, .qv-task { display: inline-flex; position: relative; align-items: center; justify-content: center; min-width: 34px; height: 30px; padding: 0 8px; border: 1.5px solid var(--lv-flow); border-radius: 8px; background: var(--lv-flow-bg); font-size: 13px; }
.qv-item.bad { border-color: var(--lv-bad); background: var(--lv-bad-bg); color: var(--lv-bad); }

/* канал */
.qv-pipe { display: grid; grid-template-columns: minmax(0, 1fr) auto minmax(0, 1fr); gap: 10px; align-items: stretch; }
.qv-end, .qv-buffer { display: flex; flex-direction: column; gap: 6px; min-width: 0; padding: 8px 10px 10px; border: 1.5px solid var(--lv-border); border-radius: 10px; background: var(--lv-panel); transition: border-color 0.25s, background-color 0.25s; }
.qv-end.wait { border-color: var(--lv-key); background: var(--lv-key-bg); }
.qv-end.busy { border-color: var(--lv-good); }
.qv-state { min-height: 2.8em; font-size: 12px; color: var(--lv-muted); }
.qv-hold { display: flex; height: 30px; }
.qv-buffer.full { border-color: var(--lv-key); }
.qv-slots { display: flex; gap: 6px; }
.qv-slot { display: flex; align-items: center; justify-content: center; width: 42px; height: 38px; border: 1.5px dashed var(--lv-border); border-radius: 9px; }
.qv-ends { display: flex; justify-content: space-between; gap: 8px; font-size: 10px; color: var(--lv-muted); }
.qv-dropped { display: flex; flex-wrap: wrap; align-items: center; gap: 6px; min-height: 32px; }

/* пул */
.qv-queue { display: flex; flex-direction: column; gap: 6px; padding: 8px 10px; border: 1.5px solid var(--lv-border); border-radius: 10px; background: var(--lv-panel); transition: border-color 0.25s, box-shadow 0.25s; }
.qv-queue.from { border-color: var(--lv-key); box-shadow: 0 0 0 3px var(--lv-key-bg); }
.qv-chips { display: flex; flex-wrap: wrap; align-items: center; gap: 6px; min-height: 30px; }
.qv-workers { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 10px; }
.qv-worker { display: flex; flex-direction: column; gap: 8px; min-width: 0; padding: 8px 10px 10px; border: 1.5px solid var(--lv-border); border-radius: 10px; background: var(--lv-panel); transition: border-color 0.25s, box-shadow 0.25s; }
.qv-worker.took { border-color: var(--lv-flow); box-shadow: 0 0 0 3px var(--lv-flow-bg); }
.qv-status { padding: 0 7px; border-radius: 999px; border: 1px solid var(--lv-border); font-size: 10px; font-weight: 600; color: var(--lv-muted); }
.qv-status.is-busy { border-color: var(--lv-good); color: var(--lv-good); }
.qv-running { display: flex; flex-wrap: wrap; align-items: center; gap: 8px; min-height: 30px; font-size: 12px; }
.qv-task.run { border-color: var(--lv-good); background: var(--lv-good-bg); }
.qv-local { display: flex; flex-direction: column; gap: 4px; padding: 6px 8px; border: 1.5px solid var(--lv-border); border-radius: 8px; background: var(--lv-bg); transition: border-color 0.25s, background-color 0.25s; }
.qv-local.from { border-color: var(--lv-bad); background: var(--lv-bad-bg); }
.qv-local.own { border-color: var(--lv-key); background: var(--lv-key-bg); }

.qv-out { white-space: pre-wrap; min-height: 32px; padding: 6px 10px; border-radius: 8px; background: var(--lv-panel); border: 1px solid var(--lv-border); }
.qv-caveat { display: flex; align-items: flex-start; gap: 6px; font-family: inherit; font-size: 11px; color: var(--lv-muted); }
.qv-caveat .lv-icon { margin-top: 1px; }

@media (max-width: 640px) {
  .qv-stage { padding: 10px 10px 12px; font-size: 12px; }
  .qv-pipe { grid-template-columns: minmax(0, 1fr) minmax(0, 1fr); }
  .qv-buffer { grid-column: 1 / -1; grid-row: 2; align-items: stretch; }
  .qv-slots { justify-content: center; }
  .qv-workers { gap: 8px; }
  .qv-worker { padding: 8px; }
  .qv-local { padding: 6px; }
  /* підпис над задачею: довга назва не змінює висоту картки */
  .qv-running { flex-direction: column; align-items: flex-start; gap: 2px; height: 52px; }
  .qv-ends { font-size: 9px; }
  .qv-local .qv-ends span:last-child { text-align: right; }
  .qv-task { min-width: 28px; padding: 0 6px; }
}

@media (prefers-reduced-motion: reduce) {
  .qv-end, .qv-buffer, .qv-queue, .qv-worker, .qv-local { transition: none; }
}
</style>
