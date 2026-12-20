<script setup lang="ts">
import { RouterLink, RouterView } from 'vue-router'
</script>

<template>
  <header>
    <div class="wrap hdr">
      <RouterLink to="/" class="brand">
        <span class="dot"></span>
        <span>ІТ-Академія · Vue 3.5 Headless SPA</span>
      </RouterLink>
      <div class="hdr-right">
        <span class="badge-api">Backend: Statamic 6.45 (127.0.0.1:8091)</span>
        <a href="http://127.0.0.1:8091/cp" target="_blank" class="btn">Statamic CP</a>
      </div>
    </div>
  </header>

  <main>
    <RouterView />
  </main>
</template>

<style>
* { box-sizing: border-box; }
body { margin: 0; font-family: -apple-system, BlinkMacSystemFont, "Inter", "Segoe UI", sans-serif; color: #1e293b; background: #fff; line-height: 1.6; }
a { color: inherit; text-decoration: none; }
.wrap { max-width: 1140px; margin: 0 auto; padding: 0 24px; }
header { border-bottom: 1px solid #e2e8f0; background: #fff; position: sticky; top: 0; z-index: 10; }
.hdr { display: flex; justify-content: space-between; align-items: center; height: 64px; }
.brand { display: flex; align-items: center; gap: 9px; font-weight: 800; font-size: 17px; color: #0f172a; }
.dot { width: 10px; height: 10px; border-radius: 50%; background: #10b981; }
.hdr-right { display: flex; align-items: center; gap: 12px; }
.badge-api { font-size: 12px; font-weight: 600; color: #475569; background: #f1f5f9; padding: 5px 11px; border-radius: 999px; font-family: ui-monospace, monospace; }
.btn { background: #0f172a; color: #fff; padding: 7px 15px; border-radius: 999px; font-size: 13px; font-weight: 600; }
</style>
