<template>
  <button
    :type="type"
    :disabled="loading || disabled"
    class="w-full py-3 px-space-lg rounded-lg bg-primary-container hover:bg-primary text-on-primary text-headline-sm font-semibold shadow-md hover:shadow-lg transition-all flex items-center justify-center gap-space-sm cursor-pointer disabled:opacity-70 disabled:cursor-not-allowed"
  >
    <span v-if="loading" class="material-symbols-outlined animate-spin text-[18px]"
      >progress_activity</span
    >
    <span>{{ loading ? loadingText : label }}</span>
    <span v-if="!loading && icon" class="material-symbols-outlined text-[18px]">{{ icon }}</span>
  </button>
</template>

<script setup>
defineProps({
  label: { type: String, required: true },
  loadingText: { type: String, default: 'Please wait…' },
  loading: { type: Boolean, default: false },
  disabled: { type: Boolean, default: false },
  type: { type: String, default: 'submit' },
  icon: { type: String, default: 'arrow_forward' },
})
</script>
