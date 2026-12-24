<template>
  <div class="relative w-full overflow-hidden">
    <!-- Subtle Ambient Top Light -->
    <div
      class="absolute -top-32 left-1/2 -translate-x-1/2 w-[720px] h-[360px] bg-gradient-to-b from-primary-fixed/30 to-transparent blur-3xl pointer-events-none rounded-full"
    ></div>
    <div class="max-w-7xl mx-auto px-gutter-lg py-space-2xl">
      <!-- Section Header -->
      <div class="max-w-2xl mx-auto text-center mb-space-2xl">
        <div
          v-if="badge"
          class="inline-flex items-center gap-space-xs px-space-md py-space-xs rounded-full bg-surface-container text-primary text-label-md mb-space-md shadow-sm"
        >
          <span class="material-symbols-outlined text-[15px]" style="font-variation-settings: 'FILL' 1"
            >verified</span
          >
          <span>{{ badge }}</span>
        </div>
        <h1 class="text-headline-xl text-on-surface tracking-tight font-semibold">
          {{ title }}
        </h1>
        <p v-if="subtitle" class="text-body-lg text-on-surface-variant mt-space-sm">
          {{ subtitle }}
        </p>
      </div>
      <!-- Card -->
      <div class="max-w-2xl mx-auto w-full">
        <div class="bg-surface-container-lowest rounded-xl shadow-sm p-space-2xl">
          <slot />
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
defineProps({
  badge: { type: String, default: '' },
  title: { type: String, required: true },
  subtitle: { type: String, default: '' },
})
</script>
