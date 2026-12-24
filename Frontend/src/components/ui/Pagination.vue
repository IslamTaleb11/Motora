<template>
  <footer class="flex flex-col items-center justify-between gap-space-md border-t border-outline-variant/30 bg-surface-container-lowest p-space-md sm:flex-row">
    <div class="flex flex-wrap items-center justify-center gap-space-md text-body-sm text-on-surface-variant">
      <span>
        Showing <strong class="font-mono text-on-surface">{{ start }}</strong>
        to <strong class="font-mono text-on-surface">{{ end }}</strong>
        of <strong class="font-mono text-on-surface">{{ total }}</strong>
        {{ noun }}
      </span>
      <label v-if="pageSizeOptions.length" class="flex items-center gap-space-xs text-label-sm text-on-surface-variant">
        Rows per page
        <select
          :value="pageSize"
          class="h-8 rounded-lg border border-outline-variant/40 bg-surface-container-low px-2 text-label-md text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20"
          @change="$emit('update:pageSize', Number($event.target.value))"
        >
          <option v-for="size in pageSizeOptions" :key="size" :value="size">{{ size }}</option>
        </select>
      </label>
    </div>
    <nav class="flex items-center gap-1" aria-label="Pagination">
      <button class="motora-icon-button" type="button" aria-label="Previous page" :disabled="currentPage <= 1" @click="$emit('update:page', currentPage - 1)">
        <span class="material-symbols-outlined text-[18px]">chevron_left</span>
      </button>
      <template v-for="item in items" :key="item">
        <span v-if="typeof item === 'string'" class="flex h-8 w-5 items-center justify-center text-label-sm text-outline">…</span>
        <button
          v-else
          type="button"
          class="h-8 min-w-8 rounded-lg px-2 text-label-md font-semibold"
          :class="item === currentPage ? 'bg-primary text-on-primary' : 'border border-outline-variant/40 bg-surface-container-lowest text-on-surface hover:bg-surface-container'"
          :aria-current="item === currentPage ? 'page' : undefined"
          @click="$emit('update:page', item)"
        >
          {{ item }}
        </button>
      </template>
      <button class="motora-icon-button" type="button" aria-label="Next page" :disabled="currentPage >= pageCount" @click="$emit('update:page', currentPage + 1)">
        <span class="material-symbols-outlined text-[18px]">chevron_right</span>
      </button>
    </nav>
  </footer>
</template>

<script setup>
import { computed } from 'vue'

const props = defineProps({
  currentPage: { type: Number, default: 1 },
  pageSize: { type: Number, default: 20 },
  pageSizeOptions: { type: Array, default: () => [10, 20, 50] },
  total: { type: Number, default: 0 },
  noun: { type: String, default: 'records' },
})
defineEmits(['update:page', 'update:pageSize'])

const pageCount = computed(() => Math.max(1, Math.ceil(props.total / props.pageSize)))
const start = computed(() => props.total === 0 ? 0 : (props.currentPage - 1) * props.pageSize + 1)
const end = computed(() => Math.min(props.currentPage * props.pageSize, props.total))
const items = computed(() => {
  if (pageCount.value <= 7) return Array.from({ length: pageCount.value }, (_, index) => index + 1)
  const result = [1]
  const current = props.currentPage
  if (current > 3) result.push('ellipsis-start')
  for (let page = Math.max(2, current - 1); page <= Math.min(pageCount.value - 1, current + 1); page++) result.push(page)
  if (current < pageCount.value - 2) result.push('ellipsis-end')
  result.push(pageCount.value)
  return [...new Set(result)]
})
</script>
