<script setup>
// Сцена ::asm-viz: значення регістрів на поточному кроці (16 шістнадцяткових цифр і число зі знаком).
const props = defineProps({
  scene: { type: Object, required: true },
  step: { type: Object, required: true },
})

// scene.hexWidth — скільки молодших шістнадцяткових цифр показувати (за замовчуванням усі 16)
const groups = hex => { const h = props.scene.hexWidth ? hex.slice(-props.scene.hexWidth) : hex; return h.toUpperCase().match(/.{1,4}(?=(.{4})*$)/g).join(' ') }
// scene.signedWidth — розрядність для колонки «зі знаком» (за замовчуванням 64), scene.noSigned — без колонки, scene.flagsName — назва регістра прапорців
const signed = hex => BigInt.asIntN(props.scene.signedWidth || 64, BigInt(`0x${hex}`)).toString().replace('-', '−')
const changed = name => props.step.changed.includes(name)
const flagChanged = name => props.step.changedFlags?.includes(name)
// scene.bits = 8 або 16: ще й молодші біти кожного регістра (для побітових операцій)
const bits = hex => BigInt.asUintN(props.scene.bits, BigInt(`0x${hex}`)).toString(2).padStart(props.scene.bits, '0').match(/.{4}/g).join(' ')
</script>

<template>
  <div class="as-stage">
    <table class="as-regs">
      <thead>
        <tr><th>Регістр</th><th>Роль</th><th>Вміст, hex</th><th v-if="!scene.noSigned">Число зі знаком</th><th v-if="scene.bits">Молодші біти</th></tr>
      </thead>
      <tbody>
        <tr v-for="(value, name) in step.regs" :key="name" :class="{ on: changed(name) }">
          <td class="as-name">{{ name.toUpperCase() }}</td>
          <td class="as-role">{{ scene.roles[name] }}</td>
          <td class="as-num">{{ groups(value) }}</td>
          <td v-if="!scene.noSigned" class="as-num">{{ signed(value) }}</td>
          <td v-if="scene.bits" class="as-num">{{ bits(value) }}</td>
        </tr>
      </tbody>
    </table>
    <!-- стек: верхній рядок — вершина (RSP) -->
    <table v-if="step.stack" class="as-regs as-stack">
      <thead>
        <tr><th>Адреса</th><th>Вміст стека, hex</th><th>Що це</th></tr>
      </thead>
      <tbody>
        <tr v-for="row in step.stack" :key="row.address" :class="{ on: row.changed }">
          <td class="as-name">{{ row.address }}</td>
          <td class="as-num">{{ groups(row.value) }}</td>
          <td class="as-role">{{ row.label }}</td>
        </tr>
        <tr v-if="!step.stack.length"><td colspan="3" class="as-role">порожньо</td></tr>
      </tbody>
    </table>
    <div v-if="step.flags" class="as-flags">
      <span class="as-flags-title">{{ scene.flagsName || 'RFLAGS' }}</span>
      <span v-for="(value, name) in step.flags" :key="name" class="as-flag" :class="{ set: value, on: flagChanged(name) }">{{ name }} = {{ value }}</span>
    </div>
  </div>
</template>

<style scoped>
.as-stage { padding: 12px 16px; overflow-x: auto; }
.as-regs { width: 100%; border-collapse: collapse; font-size: 13px; }
.as-regs th { text-align: left; font-size: 11px; font-weight: 600; text-transform: uppercase; letter-spacing: 0.04em; color: var(--lv-muted); padding: 0 10px 6px; }
.as-regs td { padding: 6px 10px; border-top: 1px solid var(--lv-border); white-space: nowrap; transition: background 0.3s; }
.as-regs tr.on td { background: var(--lv-key-bg); }
.as-regs tr.on .as-num { color: var(--lv-key); font-weight: 700; }
.as-name, .as-num { font-family: 'JetBrains Mono', ui-monospace, monospace; }
.as-name { font-weight: 700; }
.as-role { color: var(--lv-muted); }
.as-stack { margin-top: 14px; }
.as-flags { display: flex; flex-wrap: wrap; align-items: center; gap: 8px; padding: 12px 10px 2px; font-size: 13px; }
.as-flags-title { font-size: 11px; font-weight: 600; letter-spacing: 0.04em; color: var(--lv-muted); margin-right: 4px; }
.as-flag { font-family: 'JetBrains Mono', ui-monospace, monospace; padding: 3px 9px; border: 1px solid var(--lv-border); border-radius: 6px; color: var(--lv-muted); transition: background 0.3s; }
.as-flag.set { color: inherit; font-weight: 700; }
.as-flag.on { background: var(--lv-key-bg); color: var(--lv-key); border-color: var(--lv-key); }

/* на телефоні колонка ролі не вміщується: a, b, c видно з пояснення під таблицею */
@media (max-width: 640px) {
  .as-stage { padding: 10px 8px; }
  .as-regs { font-size: 12px; }
  .as-regs th, .as-regs td { padding-left: 4px; padding-right: 4px; }
  .as-regs:not(.as-stack) th:nth-child(2), .as-regs:not(.as-stack) .as-role { display: none; }
}

@media (prefers-reduced-motion: reduce) {
  .as-regs td, .as-flag { transition: none; }
}
</style>
