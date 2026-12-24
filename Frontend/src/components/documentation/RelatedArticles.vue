<template>
  <section v-if="articles.length" class="mt-space-2xl border-t border-outline-variant/30 pt-space-xl" aria-labelledby="related-articles-heading">
    <h2 id="related-articles-heading" class="mb-space-md text-headline-md font-semibold text-on-surface">Related articles</h2>
    <div class="grid gap-space-sm sm:grid-cols-2">
      <RouterLink
        v-for="article in articles"
        :key="article.id"
        :to="article.path"
        class="group rounded-xl border border-outline-variant/30 bg-surface-container-lowest p-space-md transition-colors hover:border-primary/30 hover:bg-surface-container-low"
      >
        <span class="text-label-sm font-medium text-secondary">{{ article.category }}</span>
        <span class="mt-1 flex items-center justify-between gap-space-sm text-body-md font-semibold text-on-surface">
          {{ article.title }}
          <span class="material-symbols-outlined text-[18px] text-secondary transition-transform group-hover:translate-x-0.5">arrow_forward</span>
        </span>
        <span class="mt-1 block text-body-sm leading-5 text-on-surface-variant">{{ article.description }}</span>
      </RouterLink>
    </div>
  </section>
</template>

<script setup>
defineProps({
  articles: { type: Array, default: () => [] },
})
</script>
