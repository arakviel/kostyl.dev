<template>
    <div class="flex items-center gap-2">
        <UButton
            color="neutral"
            variant="ghost"
            size="sm"
            class="zen-toggle hidden lg:inline-flex"
            :aria-label="label"
            :title="label"
            @click="cycleZenMode"
        >
            <Transition name="zen-icon" mode="out-in">
                <UIcon :key="zenState" :name="icon" class="size-5" />
            </Transition>
        </UButton>
    </div>
</template>

<script setup lang="ts">
    const { zenState, cycleZenMode } = useZenMode()

    // Іконка й підказка показують, що станеться за наступного кліку
    const icons = ['i-lucide-maximize-2', 'i-lucide-maximize', 'i-lucide-minimize-2']
    const labels = [
        'Сховати ліву панель',
        'Сховати обидві бічні панелі',
        'Показати всі панелі',
    ]
    const icon = computed(() => icons[zenState.value])
    const label = computed(() => labels[zenState.value])
</script>

<style scoped>
    .zen-toggle:active {
        transform: scale(0.9);
    }

    .zen-toggle {
        transition: transform 0.15s ease;
    }

    .zen-icon-enter-active,
    .zen-icon-leave-active {
        transition:
            transform 0.18s ease,
            opacity 0.18s ease;
    }

    .zen-icon-enter-from {
        opacity: 0;
        transform: rotate(-90deg) scale(0.5);
    }

    .zen-icon-leave-to {
        opacity: 0;
        transform: rotate(90deg) scale(0.5);
    }

    @media (prefers-reduced-motion: reduce) {
        .zen-icon-enter-active,
        .zen-icon-leave-active,
        .zen-toggle {
            transition: none;
        }
    }
</style>
