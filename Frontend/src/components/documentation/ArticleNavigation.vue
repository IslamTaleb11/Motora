<template>
  <nav class="mt-space-xl grid gap-space-sm border-t border-outline-variant/30 pt-space-lg sm:grid-cols-2" aria-label="Article navigation">
    <RouterLink
      v-if="previous"
      :to="previous.path"
      class="group rounded-xl border border-outline-variant/30 bg-surface-container-lowest p-space-md transition-colors hover:bg-surface-container-low"
    >
      <span class="flex items-center gap-1 text-label-sm text-secondary"><span class="material-symbols-outlined text-[16px]">arrow_back</span>Previous article</span>
      <span class="mt-1 block text-body-md font-semibold text-on-surface group-hover:text-primary">{{ previous.title }}</span>
    </RouterLink>
    <div v-else></div>
    <RouterLink
      v-if="next"
      :to="next.path"
      class="group rounded-xl border border-outline-variant/30 bg-surface-container-lowest p-space-md text-right transition-colors hover:bg-surface-container-low"
    >
      <span class="flex items-center justify-end gap-1 text-label-sm text-secondary">Next article<span class="material-symbols-outlined text-[16px]">arrow_forward</span></span>
      <span class="mt-1 block text-body-md font-semibold text-on-surface group-hover:text-primary">{{ next.title }}</span>
    </RouterLink>
  </nav>
</template>

<script setup>
defineProps({
  previous: { type: Object, default: null },
  next: { type: Object, default: null },
})
</script>
