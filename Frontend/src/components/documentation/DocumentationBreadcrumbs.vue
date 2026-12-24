<template>
  <nav class="mb-space-lg flex flex-wrap items-center gap-x-1.5 gap-y-1 text-label-md text-secondary" aria-label="Breadcrumb">
    <RouterLink class="transition-colors hover:text-primary" to="/documentation">Help Center</RouterLink>
    <span class="material-symbols-outlined text-[14px] text-outline" aria-hidden="true">chevron_right</span>
    <span>{{ category }}</span>
    <template v-if="title">
      <span class="material-symbols-outlined text-[14px] text-outline" aria-hidden="true">chevron_right</span>
      <span class="font-medium text-on-surface">{{ title }}</span>
    </template>
  </nav>
</template>

<script setup>
defineProps({
  category: { type: String, default: 'Documentation' },
  title: { type: String, default: '' },
})
</script>
