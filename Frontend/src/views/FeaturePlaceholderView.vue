<template>
  <section class="mx-auto flex min-h-[calc(100vh-4rem)] w-full max-w-[1680px] items-center justify-center p-space-md sm:p-space-xl">
    <div class="max-w-md text-center">
      <span class="material-symbols-outlined mb-space-md inline-flex h-14 w-14 items-center justify-center rounded-2xl bg-primary-fixed/40 text-[28px] text-primary">{{ icon }}</span>
      <p class="mb-1 text-label-sm font-semibold uppercase tracking-widest text-secondary">Workshop ERP</p>
      <h1 class="text-headline-xl font-semibold tracking-tight text-on-surface">{{ title }}</h1>
      <p class="mt-space-sm text-body-lg text-secondary">This section isn’t available yet. It will appear here when it’s ready.</p>
      <RouterLink class="mt-space-lg inline-flex h-9 items-center gap-1.5 rounded-lg bg-primary px-space-md text-label-lg font-medium text-on-primary transition-colors hover:bg-primary-container" to="/customers">
        <span class="material-symbols-outlined text-headline-md">arrow_back</span>Back to Customers
      </RouterLink>
    </div>
  </section>
</template>

<script setup>
import { computed } from 'vue'
import { useRoute } from 'vue-router'

const route = useRoute()
const title = computed(() => route.meta.title)
const icon = computed(() => route.meta.icon)
</script>
