<template>
  <div class="motora-card flex items-center justify-between p-space-lg">
    <div>
      <span class="mb-1 block text-label-md uppercase tracking-wider text-secondary">{{ label }}</span>
      <div class="flex items-baseline gap-2">
        <span class="text-headline-xl text-on-surface">{{ value }}</span>
        <span v-if="change" class="flex items-center text-label-sm font-semibold" :class="toneClass">{{ change }}</span>
      </div>
      <p class="mt-1 text-body-sm text-secondary">{{ detail }}</p>
    </div>
    <div class="flex h-11 w-11 items-center justify-center rounded-xl" :class="iconContainerClass">
      <span class="material-symbols-outlined text-headline-lg">{{ icon }}</span>
    </div>
  </div>
</template>

<script setup>
import { computed } from 'vue'

const props = defineProps({
  label: String,
  value: [String, Number],
  detail: String,
  change: String,
  icon: String,
  tone: String,
})

const toneClass = computed(() => props.tone === 'green'
  ? 'text-tertiary'
  : props.tone === 'blue' || props.tone === 'sky'
    ? 'text-primary'
    : 'text-secondary')

const iconContainerClass = computed(() => props.tone === 'blue'
  ? 'bg-primary-fixed/40 text-primary'
  : props.tone === 'green'
    ? 'bg-surface-container text-tertiary'
    : props.tone === 'slate'
      ? 'bg-secondary-container text-on-secondary-fixed'
      : 'bg-surface-container-highest text-primary')
</script>
