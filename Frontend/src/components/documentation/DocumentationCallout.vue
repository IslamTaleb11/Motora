<template>
  <aside class="my-space-lg rounded-xl border p-space-md" :class="toneClasses[tone] || toneClasses.info" role="note">
    <div class="flex items-start gap-space-sm">
      <span class="material-symbols-outlined mt-0.5 text-[20px]">{{ toneIcons[tone] || toneIcons.info }}</span>
      <div>
        <p v-if="title" class="text-body-md font-semibold">{{ title }}</p>
        <div class="mt-1 text-body-sm leading-6"><slot>{{ text }}</slot></div>
      </div>
    </div>
  </aside>
</template>

<script setup>
defineProps({
  tone: { type: String, default: 'info' },
  title: { type: String, default: '' },
  text: { type: String, default: '' },
})

const toneClasses = {
  info: 'border-primary/15 bg-primary-fixed/20 text-on-surface',
  warning: 'border-error/20 bg-error-container/50 text-on-error-container',
}
const toneIcons = { info: 'info', warning: 'warning' }
</script>
