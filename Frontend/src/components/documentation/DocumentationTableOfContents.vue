<template>
  <nav v-if="sections.length" class="sticky top-8" aria-label="On this page">
    <h2 class="mb-space-sm text-label-md font-semibold uppercase tracking-wider text-secondary">On this page</h2>
    <ul class="space-y-1 border-l border-outline-variant/40">
      <li v-for="section in sections" :key="section.id">
        <button
          type="button"
          class="-ml-px border-l-2 py-1 pl-space-sm pr-1 text-left text-label-md leading-5 transition-colors"
          :class="activeId === section.id ? 'border-primary font-semibold text-primary' : 'border-transparent text-secondary hover:text-on-surface'"
          :aria-current="activeId === section.id ? 'location' : undefined"
          @click="$emit('select', section.id)"
        >
          {{ section.title }}
        </button>
      </li>
    </ul>
  </nav>
</template>

<script setup>
defineProps({
  sections: { type: Array, default: () => [] },
  activeId: { type: String, default: '' },
})
defineEmits(['select'])
</script>
