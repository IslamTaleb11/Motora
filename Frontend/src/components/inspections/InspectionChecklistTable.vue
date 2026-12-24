<template>
  <ScrollableTable scroll-class="max-h-80">
    <table class="w-full min-w-[760px] border-collapse text-left text-body-sm">
      <thead class="sticky top-0 bg-surface-container-low text-label-sm uppercase tracking-wide text-secondary">
        <tr><th class="px-3 py-2">System / Component</th><th class="px-3 py-2">Status</th><th class="px-3 py-2">Diagnostic Observation</th></tr>
      </thead>
      <tbody v-if="items.length" class="divide-y divide-outline-variant/30">
        <tr v-for="item in items" :key="item.id" class="align-top hover:bg-surface-container-low/40">
          <td class="px-3 py-3 font-semibold">{{ item.name }}</td>
          <td class="px-3 py-2">
            <div class="flex min-w-[290px] flex-wrap gap-1">
              <button v-for="status in statuses" :key="status.value" class="rounded border px-2 py-1 text-label-sm" :class="values[item.id]?.status === status.value ? choiceClass(status.value) : 'border-slate-200 bg-white text-secondary'" type="button" @click="$emit('status-change', item.id, status.value)">{{ status.label }}</button>
            </div>
          </td>
          <td class="px-3 py-2"><input class="w-full min-w-64 rounded border border-slate-200 bg-white px-2 py-1.5 text-body-sm focus:border-primary focus:outline-none" :value="values[item.id]?.notes || ''" :aria-label="`${item.name} notes`" placeholder="Add diagnostic observation..." @input="$emit('notes-change', item.id, $event.target.value)" /></td>
        </tr>
      </tbody>
      <tbody v-else><tr><td colspan="3" class="px-3 py-5 text-center text-secondary">No active inspection checklist items are available.</td></tr></tbody>
    </table>
  </ScrollableTable>
</template>

<script setup>
import ScrollableTable from './ScrollableTable.vue'

defineProps({
  items: { type: Array, default: () => [] },
  values: { type: Object, default: () => ({}) },
})

defineEmits(['status-change', 'notes-change'])

const statuses = [
  { value: 1, label: 'Not Inspected' },
  { value: 2, label: 'Good' },
  { value: 3, label: 'Attention' },
  { value: 4, label: 'Needs Repair' },
]

function choiceClass(status) {
  return {
    1: 'border-slate-300 bg-slate-100 font-bold text-slate-800',
    2: 'border-emerald-300 bg-emerald-100 font-bold text-emerald-900',
    3: 'border-amber-300 bg-amber-100 font-bold text-amber-900',
    4: 'border-rose-300 bg-rose-100 font-bold text-rose-900',
  }[status] || ''
}
</script>
