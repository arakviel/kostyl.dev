<script setup lang="ts">
import type { Component } from 'vue'
import type { BardNode } from '../api/statamic'
import CalloutBlock from './sets/CalloutBlock.vue'
import CodeBlock from './sets/CodeBlock.vue'

defineProps<{
  blocks: BardNode[]
}>()

const setRegistry: Record<string, Component> = {
  callout: CalloutBlock,
  code_block: CodeBlock,
}

function getSetValues(node: BardNode): Record<string, any> {
  return node.attrs?.values ?? node
}

function extractInlineText(node: BardNode): string {
  if (node.text) return node.text
  if (!node.content) return ''
  return node.content.map(extractInlineText).join('')
}
</script>

<template>
  <div class="bard-content">
    <template v-for="(block, idx) in blocks" :key="idx">
      <!-- REST API augmented Bard: type='text' contains HTML string -->
      <div v-if="block.type === 'text' && block.text" class="bard-html" v-html="block.text" />

      <!-- Raw ProseMirror paragraph / heading -->
      <p v-else-if="block.type === 'paragraph'" class="bard-p">
        {{ extractInlineText(block) }}
      </p>
      <h2 v-else-if="block.type === 'heading'" class="bard-h2">
        {{ extractInlineText(block) }}
      </h2>

      <!-- Dynamic Vue <component :is="..."> for Statamic Bard Sets! -->
      <component
        v-else-if="block.type === 'callout' || block.type === 'code_block' || (block.type === 'set' && setRegistry[getSetValues(block).type])"
        :is="setRegistry[block.type === 'set' ? getSetValues(block).type : block.type]"
        :tone="getSetValues(block).tone"
        :note-text="getSetValues(block).note_text"
        :language="getSetValues(block).language"
        :code="typeof getSetValues(block).code === 'object' ? getSetValues(block).code?.code : getSetValues(block).code"
      />
    </template>
  </div>
</template>

<style scoped>
.bard-p,
.bard-html :deep(p) {
  font-size: 16px;
  line-height: 1.7;
  color: #334155;
  margin: 0 0 14px;
}
.bard-h2,
.bard-html :deep(h2) {
  font-size: 23px;
  font-weight: 800;
  color: #0f172a;
  margin: 26px 0 12px;
}
</style>
