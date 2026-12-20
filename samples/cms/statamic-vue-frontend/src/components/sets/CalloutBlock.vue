<script setup lang="ts">
defineProps<{
  tone?: string
  noteText: string
}>()
</script>

<template>
  <div class="callout-block" :data-tone="tone || 'info'">
    <div class="callout-label">{{ tone === 'tip' ? 'Порада курсу' : 'Примітка' }}</div>
    <p>{{ noteText }}</p>
  </div>
</template>

<style scoped>
.callout-block {
  background: #eff6ff;
  border: 1px solid #bfdbfe;
  border-left: 4px solid #2563eb;
  border-radius: 12px;
  padding: 14px 18px;
  margin: 18px 0;
}
.callout-label {
  font-size: 11.5px;
  font-weight: 800;
  text-transform: uppercase;
  letter-spacing: 0.05em;
  color: #1d4ed8;
  margin-bottom: 4px;
}
.callout-block p {
  margin: 0;
  color: #1e293b;
  font-size: 14.5px;
  line-height: 1.55;
}
</style>
