<script setup>
// Сцени ::call-viz: списки викликів делегатів і слоти віртуальних методів.
import { computed } from 'vue'

const props = defineProps({
  scene: { type: Object, required: true },
  step: { type: Object, required: true },
})

const most = pick => Math.max(0, ...props.scene.steps.map(pick))
const out = computed(() => props.scene.steps.at(-1).out)

// ---- делегати ---------------------------------------------------------------
const delegates = computed(() => props.step.delegates)

// місце під найбільшу кількість об'єктів і найдовший список відведене одразу
const room = computed(() => ({
  objects: most(s => s.delegates?.objects.length ?? 0),
  methods: most(s => Math.max(0, ...(s.delegates?.objects.map(o => o.methods.length) ?? []))),
  names: [...new Set(props.scene.steps.flatMap(s => s.delegates?.variables.map(v => v.name) ?? []))],
}))

const holders = id => delegates.value.variables.filter(v => v.target === id).map(v => v.name)
const empty = computed(() => delegates.value.variables.filter(v => !v.target).map(v => v.name))
const running = (id, i) => delegates.value.current?.[0] === id && delegates.value.current[1] === i
const failed = (id, i) => Boolean(delegates.value.failed?.includes(i))

// ---- віртуальні методи ------------------------------------------------------
const dispatch = computed(() => props.step.dispatch)
const looked = computed(() => (dispatch.value?.stage === 'compile' ? dispatch.value.static : dispatch.value?.object))
const hit = (type, row) => Boolean(dispatch.value.stage) && type.name === looked.value
  && row.impl === dispatch.value.target && row.id === dispatch.value.slot

const longest = key => props.scene.steps.map(s => s.dispatch?.[key] ?? '').reduce((a, v) => (v.length > a.length ? v : a), '')
</script>

<template>
  <div class="cl-stage">
    <!-- делегати -->
    <template v-if="delegates">
      <div class="cl-objects" :style="{ '--methods': room.methods }">
        <div v-for="object in delegates.objects" :key="object.id" class="cl-object">
          <div class="cl-head">
            <span>делегат №{{ object.id }}</span>
            <span class="cl-tags"><b v-for="name in holders(object.id)" :key="name" class="cl-tag">{{ name }}</b></span>
          </div>
          <ol class="cl-list">
            <li
              v-for="(method, i) in object.methods" :key="i" class="cl-method"
              :class="{ run: running(object.id, i), bad: failed(object.id, i) }"
            >
              <i>{{ i + 1 }}</i>{{ method }}
              <UIcon v-if="failed(object.id, i)" name="i-lucide-triangle-alert" class="lv-icon" />
              <UIcon v-else-if="running(object.id, i)" name="i-lucide-play" class="lv-icon" />
            </li>
          </ol>
        </div>
        <div v-for="name in empty" :key="name" class="cl-object null">
          <div class="cl-head"><b class="cl-tag">{{ name }}</b><span>= null</span></div>
        </div>
      </div>
    </template>

    <!-- віртуальні методи -->
    <template v-if="dispatch">
      <div class="lv-zone cl-call">
        <div class="cl-facts lv-ghost" aria-hidden="true">
          <span class="cl-fact">тип виразу <b>{{ longest('static') }}</b></span>
          <span class="cl-fact">об'єкт <b>{{ longest('object') }}</b></span>
          <span class="cl-fact">результат <b>{{ longest('result') }}</b></span>
        </div>
        <div class="cl-facts">
          <span v-if="dispatch.static" class="cl-fact" :class="{ compile: dispatch.stage === 'compile' }">тип виразу <b>{{ dispatch.static }}</b></span>
          <span v-if="dispatch.object" class="cl-fact" :class="{ run: dispatch.stage === 'run' }">об'єкт <b>{{ dispatch.object }}</b></span>
          <span v-if="dispatch.result" class="cl-fact good">результат <b>{{ dispatch.result }}</b></span>
          <span v-if="!dispatch.object" class="cl-muted">виклику ще немає</span>
        </div>
      </div>

      <div class="cl-types">
        <div
          v-for="type in dispatch.types" :key="type.name" class="cl-type"
          :class="{ compile: dispatch.stage === 'compile' && dispatch.static === type.name, run: dispatch.stage && dispatch.stage !== 'compile' && dispatch.object === type.name }"
        >
          <div class="cl-head"><b>{{ type.name }}</b><span v-if="type.base" class="cl-muted">: {{ type.base }}</span></div>
          <div class="cl-caption">віртуальні слоти</div>
          <div v-for="row in type.slots" :key="row.id" class="cl-slot" :class="{ hit: hit(type, row) }">
            <span class="cl-muted">{{ row.id }}</span>
            <span><UIcon name="i-lucide-arrow-right" class="lv-icon" />{{ row.impl }} «{{ row.returns }}»</span>
          </div>
          <template v-if="type.plain.length">
            <div class="cl-caption">звичайні методи</div>
            <div v-for="row in type.plain" :key="row.id" class="cl-slot plain" :class="{ hit: hit(type, row) }">
              <span>{{ row.impl }}<template v-if="!row.impl.endsWith('Greet')"> «{{ row.returns }}»</template></span>
            </div>
          </template>
        </div>
      </div>
    </template>

    <div v-if="out.length" class="cl-console">
      <div class="lv-label">консоль</div>
      <div class="lv-zone">
        <div class="cl-out lv-ghost">{{ out.join('\n') }}</div>
        <div class="cl-out"><template v-if="step.out.length">{{ step.out.join('\n') }}</template><span v-else class="cl-muted">поки нічого не виведено</span></div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.cl-stage { display: flex; flex-direction: column; gap: 10px; padding: 12px 18px 16px; font-family: 'JetBrains Mono', ui-monospace, monospace; font-size: 13px; line-height: 1.4; }
.cl-stage .lv-label { padding: 0 0 4px; }
.cl-muted { color: var(--lv-muted); }
.cl-head { display: flex; flex-wrap: wrap; align-items: center; gap: 4px 8px; min-height: 22px; }

/* делегати */
.cl-objects { display: grid; grid-template-columns: repeat(2, minmax(0, 230px)); align-items: start; gap: 12px; min-height: calc(var(--methods) * 32px + 46px); align-content: start; }
.cl-object { min-width: 0; padding: 7px 10px 9px; border: 1.5px solid var(--lv-border); border-radius: 10px; background: var(--lv-panel); animation: cl-pop 0.45s cubic-bezier(0.34, 1.56, 0.64, 1); }
.cl-object.null { border-style: dashed; color: var(--lv-muted); }
.cl-object .cl-head { justify-content: space-between; font-size: 12px; }
.cl-object.null .cl-head { justify-content: flex-start; }
.cl-tags { display: inline-flex; flex-wrap: wrap; gap: 4px; }
.cl-tag { padding: 0 8px; border-radius: 999px; background: var(--lv-flow-bg); border: 1px solid var(--lv-flow); color: var(--lv-flow); font-size: 11px; }
.cl-list { display: flex; flex-direction: column; gap: 4px; margin: 6px 0 0; padding: 0; list-style: none; }
.cl-method { display: flex; align-items: center; gap: 8px; height: 28px; padding: 0 8px; border: 1.5px solid var(--lv-border); border-radius: 7px; background: var(--lv-bg); transition: border-color 0.25s, background-color 0.25s; }
.cl-method i { font-style: normal; font-size: 10px; color: var(--lv-muted); }
.cl-method .lv-icon { margin-left: auto; }
.cl-method.run { border-color: var(--lv-key); background: var(--lv-key-bg); }
.cl-method.bad { border-color: var(--lv-bad); background: var(--lv-bad-bg); color: var(--lv-bad); }

/* віртуальні методи */
.cl-facts { display: flex; flex-wrap: wrap; align-items: center; gap: 6px; align-content: flex-start; }
.cl-fact { display: inline-flex; align-items: center; gap: 6px; padding: 2px 10px; border: 1.5px solid var(--lv-border); border-radius: 999px; font-size: 11px; color: var(--lv-muted); white-space: nowrap; }
.cl-fact b { color: var(--lv-text); font-size: 12px; }
.cl-fact.compile { border-color: var(--lv-flow); background: var(--lv-flow-bg); }
.cl-fact.run { border-color: var(--lv-key); background: var(--lv-key-bg); }
.cl-fact.good { border-color: var(--lv-good); background: var(--lv-good-bg); }
.cl-types { display: grid; grid-template-columns: repeat(auto-fit, minmax(230px, 1fr)); gap: 10px; }
.cl-type { display: flex; flex-direction: column; gap: 4px; min-width: 0; padding: 7px 10px 9px; border: 1.5px solid var(--lv-border); border-radius: 10px; background: var(--lv-panel); transition: border-color 0.25s, box-shadow 0.25s; }
.cl-type.compile { border-color: var(--lv-flow); box-shadow: 0 0 0 3px var(--lv-flow-bg); }
.cl-type.run { border-color: var(--lv-key); box-shadow: 0 0 0 3px var(--lv-key-bg); }
.cl-type .cl-head b { font-size: 13px; }
.cl-caption { font-size: 10px; text-transform: uppercase; letter-spacing: 0.04em; color: var(--lv-muted); }
.cl-slot { display: flex; flex-direction: column; min-width: 0; padding: 2px 7px; border: 1.5px solid var(--lv-border); border-radius: 7px; background: var(--lv-bg); font-size: 11px; overflow-wrap: anywhere; transition: border-color 0.25s, background-color 0.25s; }
.cl-slot .lv-icon { width: 11px; height: 11px; margin-right: 4px; vertical-align: -1px; }
.cl-slot.plain { border-style: dashed; }
.cl-slot.hit { border-color: var(--lv-good); background: var(--lv-good-bg); border-style: solid; }

.cl-out { white-space: pre-wrap; min-height: 32px; padding: 6px 10px; border-radius: 8px; background: var(--lv-panel); border: 1px solid var(--lv-border); }

@keyframes cl-pop { from { opacity: 0; transform: scale(0.94); } to { opacity: 1; transform: none; } }

@media (max-width: 640px) {
  .cl-stage { padding: 10px 10px 12px; font-size: 12px; }
  .cl-objects { gap: 8px; }
  .cl-object { padding-inline: 8px; }
  .cl-object .cl-head { gap: 4px; font-size: 11px; }
  .cl-tag { padding: 0 6px; }
}

@media (prefers-reduced-motion: reduce) {
  .cl-object { animation: none; }
  .cl-type, .cl-slot, .cl-method { transition: none; }
}
</style>
