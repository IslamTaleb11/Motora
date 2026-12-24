<template>
  <li class="relative flex gap-space-md pb-space-lg last:pb-0">
    <span class="relative z-10 flex h-8 w-8 shrink-0 items-center justify-center rounded-full bg-primary-fixed text-label-md font-semibold text-primary">{{ number }}</span>
    <div class="min-w-0 pt-1">
      <h3 class="text-body-md font-semibold text-on-surface">{{ title }}</h3>
      <p class="mt-1 text-body-md leading-7 text-on-surface-variant">{{ text }}</p>
    </div>
  </li>
</template>

<script setup>
defineProps({
  number: { type: Number, required: true },
  title: { type: String, required: true },
  text: { type: String, required: true },
})
</script>
