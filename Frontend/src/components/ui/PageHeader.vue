<template>
  <header class="mb-space-lg flex flex-col justify-between gap-space-md sm:flex-row sm:items-end">
    <div class="min-w-0">
      <nav v-if="breadcrumbs.length" class="mb-1 flex flex-wrap items-center gap-1.5 text-label-md text-on-surface-variant" aria-label="Breadcrumb">
        <template v-for="(item, index) in breadcrumbs" :key="`${item.label}-${index}`">
          <RouterLink
            v-if="item.to && index < breadcrumbs.length - 1"
            :to="item.to"
            class="transition-colors hover:text-primary"
          >
            {{ item.label }}
          </RouterLink>
          <span v-else :class="index === breadcrumbs.length - 1 ? 'font-semibold text-on-surface' : ''" :aria-current="index === breadcrumbs.length - 1 ? 'page' : undefined">
            {{ item.label }}
          </span>
          <span v-if="index < breadcrumbs.length - 1" class="material-symbols-outlined text-[14px] text-outline" aria-hidden="true">chevron_right</span>
        </template>
      </nav>
      <h1 class="text-headline-xl font-semibold tracking-tight text-on-surface">{{ title }}</h1>
      <p v-if="description" class="mt-1 max-w-3xl text-body-md text-on-surface-variant">{{ description }}</p>
    </div>
    <div v-if="$slots.actions" class="flex shrink-0 flex-wrap items-center gap-space-sm self-start sm:self-auto">
      <slot name="actions" />
    </div>
  </header>
</template>

<script setup>
defineProps({
  title: { type: String, required: true },
  description: { type: String, default: '' },
  breadcrumbs: { type: Array, default: () => [] },
})
</script>
