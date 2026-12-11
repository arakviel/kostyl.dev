<script setup lang="ts">
    // ::youtube-video{id="…" poster="/images/…-poster.jpg" title="…"}
    // The player (and any request to YouTube) is loaded only after a click.
    const props = defineProps({
        id: {
            type: String,
            required: true,
        },
        poster: {
            type: String,
            default: '',
        },
        title: {
            type: String,
            default: 'Відео до лекції',
        },
    })

    const playing = ref(false)

    const posterUrl = computed(() => props.poster || `https://i.ytimg.com/vi/${props.id}/hqdefault.jpg`)

    const embedUrl = computed(
        () => `https://www.youtube-nocookie.com/embed/${props.id}?autoplay=1&rel=0&playsinline=1`,
    )
</script>

<template>
    <div class="youtube-video diagram-img rounded-xl shadow-lg my-6">
        <iframe
            v-if="playing"
            :src="embedUrl"
            :title="title"
            allow="autoplay; encrypted-media; fullscreen; picture-in-picture"
            allowfullscreen
            referrerpolicy="strict-origin-when-cross-origin"
        ></iframe>
        <button v-else type="button" :aria-label="`Відтворити: ${title}`" @click="playing = true">
            <img :src="posterUrl" alt="" loading="lazy" />
            <span class="play" aria-hidden="true"></span>
        </button>
    </div>
</template>

<style scoped>
    .youtube-video {
        position: relative;
        width: 100%;
        aspect-ratio: 16 / 9;
        overflow: hidden;
        background: #0a0b17;
    }

    iframe,
    button,
    img {
        position: absolute;
        inset: 0;
        width: 100%;
        height: 100%;
        margin: 0;
        border: 0;
    }

    img {
        object-fit: cover;
    }

    button {
        cursor: pointer;
    }

    .play {
        position: absolute;
        top: 50%;
        left: 50%;
        width: 4.5rem;
        height: 4.5rem;
        transform: translate(-50%, -50%);
        border-radius: 50%;
        background: rgba(0, 0, 0, 0.7);
    }

    .play::after {
        content: '';
        position: absolute;
        top: 50%;
        left: 54%;
        transform: translate(-50%, -50%);
        border-style: solid;
        border-width: 0.9rem 0 0.9rem 1.45rem;
        border-color: transparent transparent transparent #fff;
    }

    button:hover .play,
    button:focus-visible .play {
        background: #f2b230;
    }
</style>
