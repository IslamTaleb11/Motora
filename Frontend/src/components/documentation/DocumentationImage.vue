<template>
  <figure class="my-space-lg overflow-hidden rounded-xl border border-outline-variant/30 bg-surface-container-lowest">
    <a
      :href="src"
      target="_blank"
      rel="noopener noreferrer"
      :aria-label="`Open full-size image: ${alt}`"
      class="block max-w-full focus-visible:outline focus-visible:outline-2 focus-visible:outline-primary"
    >
      <img :src="src" :alt="alt" class="mx-auto block h-auto w-auto max-w-full object-contain" loading="lazy" />
    </a>
    <figcaption v-if="caption" class="border-t border-outline-variant/20 px-space-md py-space-sm text-center text-label-md text-secondary">
      {{ caption }}
    </figcaption>
  </figure>
</template>

<script setup>
defineProps({
  src: { type: String, required: true },
  alt: { type: String, required: true },
  caption: { type: String, default: '' },
})
</script>
