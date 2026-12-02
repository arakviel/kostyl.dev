<template>
  <div class="logo">
    <svg
      xmlns="http://www.w3.org/2000/svg"
      viewBox="0 0 64 64"
      fill="none"
      class="logo-mark"
      aria-hidden="true"
    >
      <rect x="8.5" y="10" width="22" height="6" rx="3" fill="#3b82f6" />
      <path d="M13.5 16V30L19.5 40V52" stroke="#3b82f6" stroke-width="4.5" stroke-linecap="round" stroke-linejoin="round" />
      <path d="M25.5 16V30L19.5 40" stroke="#3b82f6" stroke-width="4.5" stroke-linecap="round" stroke-linejoin="round" />
      <path d="M14 27H25" stroke="#3b82f6" stroke-width="3.8" stroke-linecap="round" />
      <rect x="16" y="50" width="7" height="5" rx="2" fill="currentColor" />
      <path d="M52.5 14L32.5 32L52.5 50" stroke="currentColor" stroke-width="6.5" stroke-linecap="round" stroke-linejoin="round" />
    </svg>
    <span><span class="text-primary-500">kostyl</span>.dev</span>
  </div>
</template>

<style scoped>
.logo {
  font-weight: 800;
  font-size: 1.5rem;
  display: flex;
  align-items: center;
  gap: 0.35rem;
  letter-spacing: -0.02em;
}

.logo-mark {
  width: 1.75rem;
  height: 1.75rem;
  flex-shrink: 0;
}
</style>
