<script setup lang="ts">
defineProps<{
  language?: string
  code: string
}>()
</script>

<template>
  <div class="code-wrap">
    <div class="code-lang">{{ language || 'bash' }}</div>
    <pre><code>{{ code }}</code></pre>
  </div>
</template>

<style scoped>
.code-wrap {
  margin: 18px 0;
  border-radius: 12px;
  overflow: hidden;
  border: 1px solid #1e293b;
  background: #0f172a;
}
.code-lang {
  background: #1e293b;
  color: #94a3b8;
  font-family: ui-monospace, SFMono-Regular, Menlo, monospace;
  font-size: 11.5px;
  font-weight: 700;
  padding: 6px 14px;
  text-transform: uppercase;
}
pre {
  margin: 0;
  padding: 16px 18px;
  color: #e2e8f0;
  font-family: ui-monospace, SFMono-Regular, Menlo, monospace;
  font-size: 13.5px;
  line-height: 1.6;
  overflow-x: auto;
}
</style>
