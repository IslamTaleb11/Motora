<template>
  <ScrollableTable scroll-class="w-full">
    <table class="w-full min-w-[1050px] border-collapse text-left">
      <thead class="bg-surface-container-low text-label-md uppercase tracking-wider text-on-surface-variant">
        <tr>
          <th class="px-space-lg py-3 font-semibold">Inspection ID</th>
          <th class="px-space-md py-3 font-semibold">Vehicle</th>
          <th class="px-space-md py-3 font-semibold">Customer</th>
          <th class="px-space-md py-3 font-semibold">Mechanic</th>
          <th class="px-space-md py-3 font-semibold">Inspection Date</th>
          <th class="px-space-md py-3 font-semibold">Status</th>
          <th class="px-space-lg py-3 text-right font-semibold">{{ selectable ? 'Select' : 'Actions' }}</th>
        </tr>
      </thead>
      <tbody v-if="loading && !inspections.length" class="divide-y divide-surface-container-high text-body-md text-on-surface">
        <tr><td colspan="7" class="px-space-lg py-space-xl text-center text-body-sm text-secondary">Loading vehicle inspections...</td></tr>
      </tbody>
      <tbody v-else class="divide-y divide-surface-container-high text-body-md text-on-surface">
        <tr
          v-for="inspection in inspections"
          :key="inspection.id"
          class="group cursor-pointer transition-colors hover:bg-surface-container-low focus:outline-none focus-visible:ring-2 focus-visible:ring-inset focus-visible:ring-primary"
          :class="{ 'bg-primary-fixed/40': selectable && selectedId === inspection.id }"
          :aria-selected="selectable ? selectedId === inspection.id : undefined"
          tabindex="0"
          @click="selectable ? $emit('select', inspection) : $emit('view', inspection)"
          @keydown.enter.self.prevent="selectable ? $emit('select', inspection) : $emit('view', inspection)"
          @keydown.space.self.prevent="selectable ? $emit('select', inspection) : $emit('view', inspection)"
        >
          <td class="px-space-lg py-3.5">
            <div class="flex items-center gap-2">
              <span class="rounded bg-primary-fixed/40 px-2 py-0.5 font-mono text-label-lg font-semibold text-primary">{{ inspection.displayId }}</span>
              <span class="material-symbols-outlined text-[16px] font-bold text-tertiary" :title="`Linked to Check-In ${inspection.checkInDisplayId}`">link</span>
            </div>
          </td>
          <td class="px-space-md py-3.5">
            <span class="rounded border border-slate-300 bg-surface-container-highest px-2 py-0.5 font-mono text-label-sm font-bold uppercase tracking-wider text-on-surface">{{ inspection.plate || '—' }}</span>
            <span class="mt-1 block font-label-lg font-medium text-on-surface">{{ inspection.vehicle }}</span>
            <span class="block text-body-sm text-outline">{{ formatConfiguredDistance(inspection.mileage, undefined, 'Mileage unavailable') }}</span>
          </td>
          <td class="px-space-md py-3.5">
            <span class="block font-label-lg font-semibold">{{ inspection.customer }}</span>
            <span class="text-body-sm text-outline">{{ inspection.phone }}</span>
          </td>
          <td class="px-space-md py-3.5">
            <span class="flex items-center gap-space-xs whitespace-nowrap">
              <span class="flex h-6 w-6 items-center justify-center rounded-full text-label-sm font-bold text-white" :class="inspection.avatarClass">{{ initials(inspection.mechanic) }}</span>
              <span class="font-label-lg">{{ inspection.mechanic }}</span>
            </span>
          </td>
          <td class="whitespace-nowrap px-space-md py-3.5">
            <span class="block">{{ inspection.dateLabel }}</span>
            <span class="block text-body-sm text-outline">{{ inspection.time }}</span>
          </td>
          <td class="whitespace-nowrap px-space-md py-3.5">
            <span class="inline-flex items-center gap-1.5 rounded-full border px-2.5 py-1 text-label-md font-semibold" :class="statusClass(inspection.status)">
              <span class="h-1.5 w-1.5 rounded-full" :class="statusDotClass(inspection.status)"></span>
              {{ inspection.status === 'pending' ? 'Pending Review' : statusLabel(inspection.status) }}
            </span>
          </td>
          <td class="px-space-lg py-3.5 text-right" @click.stop>
            <button
              v-if="selectable"
              class="rounded-md px-2.5 py-1 text-label-sm font-semibold disabled:cursor-not-allowed disabled:opacity-50"
              :class="selectedId === inspection.id ? 'bg-primary text-white' : 'bg-surface-container text-primary hover:bg-primary-fixed'"
              type="button"
              :disabled="loading"
              @click="$emit('select', inspection)"
            >
              {{ selectedId === inspection.id ? 'Selected' : 'Select' }}
            </button>
            <div v-else class="flex items-center justify-end gap-1">
              <button class="flex h-8 w-8 items-center justify-center rounded-lg text-primary-container transition-colors hover:bg-surface-container-high" type="button" title="View inspection details" @click="$emit('view', inspection)">
                <span class="material-symbols-outlined text-[18px]">visibility</span>
              </button>
              <template v-if="inspection.status === 'pending' || inspection.status === 'inProgress'">
                <button v-if="canManage" class="flex h-8 w-8 items-center justify-center rounded-lg text-on-surface-variant transition-colors hover:bg-surface-container-high" type="button" title="Edit inspection" @click="$emit('edit', inspection)">
                  <span class="material-symbols-outlined text-[18px]">edit</span>
                </button>
                <button v-if="canStatus" class="flex h-8 w-8 items-center justify-center rounded-lg text-emerald-700 transition-colors hover:bg-emerald-50" type="button" title="Complete inspection" aria-label="Complete inspection" @click="$emit('complete', inspection)">
                  <span class="material-symbols-outlined text-[18px]">check_circle</span>
                </button>
                <button v-if="canStatus" class="flex h-8 w-8 items-center justify-center rounded-lg text-error transition-colors hover:bg-rose-50" type="button" title="Cancel inspection" @click="$emit('cancel', inspection)">
                  <span class="material-symbols-outlined text-[18px]">cancel</span>
                </button>
              </template>
              <span v-else class="px-2 text-label-sm italic text-outline">{{ inspection.status === 'completed' ? 'Locked' : 'Void' }}</span>
            </div>
          </td>
        </tr>
        <tr v-if="!inspections.length && !loading">
          <td colspan="7" class="px-space-lg py-space-2xl text-center text-body-sm text-secondary">
            {{ selectable ? 'No vehicle inspections found.' : 'No inspections match these filters.' }}
            <button v-if="!selectable" class="ml-1 font-semibold text-primary underline" type="button" @click="$emit('clear-filters')">Clear filters</button>
          </td>
        </tr>
      </tbody>
    </table>
  </ScrollableTable>
  <div v-if="showPagination" class="flex flex-col gap-space-sm border-t border-outline-variant/30 px-space-lg py-space-sm sm:flex-row sm:items-center sm:justify-between">
    <span class="text-body-sm text-secondary">Showing {{ totalCount ? rangeStart + 1 : 0 }} – {{ Math.min(rangeStart + inspections.length, totalCount) }} of {{ totalCount }} inspections</span>
    <div class="flex flex-wrap items-center gap-space-md">
      <label class="flex items-center gap-2 text-body-sm text-secondary">
        Rows per page:
        <select class="rounded bg-surface-container-low px-2 py-1 text-on-surface" :value="pageSize" aria-label="Rows per page" @change="$emit('page-size-change', Number($event.target.value))">
          <option v-for="size in pageSizeOptions" :key="size" :value="size">{{ size }}</option>
        </select>
      </label>
      <div class="flex items-center gap-1">
        <button class="inline-flex h-8 w-8 items-center justify-center rounded-lg bg-surface-container-low text-label-sm text-on-surface transition-colors hover:bg-surface-container-high disabled:cursor-not-allowed disabled:opacity-40" type="button" aria-label="First inspections page" :disabled="page === 1 || loading" @click="$emit('page-change', 1)">
          <span class="material-symbols-outlined text-[16px]">first_page</span>
        </button>
        <button class="inline-flex h-8 items-center gap-1 rounded-lg bg-surface-container-low px-2 text-label-sm text-on-surface transition-colors hover:bg-surface-container-high disabled:cursor-not-allowed disabled:opacity-40" type="button" :disabled="page === 1 || loading" @click="$emit('page-change', page - 1)">
          <span class="material-symbols-outlined text-[16px]">chevron_left</span>Previous
        </button>
        <span class="px-2 text-label-md font-semibold text-primary">{{ page }} / {{ pageCount }}</span>
        <button class="inline-flex h-8 items-center gap-1 rounded-lg bg-surface-container-low px-2 text-label-sm text-on-surface transition-colors hover:bg-surface-container-high disabled:cursor-not-allowed disabled:opacity-40" type="button" :disabled="page >= pageCount || loading" @click="$emit('page-change', page + 1)">
          Next<span class="material-symbols-outlined text-[16px]">chevron_right</span>
        </button>
        <button class="inline-flex h-8 w-8 items-center justify-center rounded-lg bg-surface-container-low text-label-sm text-on-surface transition-colors hover:bg-surface-container-high disabled:cursor-not-allowed disabled:opacity-40" type="button" aria-label="Last inspections page" :disabled="page >= pageCount || loading" @click="$emit('page-change', pageCount)">
          <span class="material-symbols-outlined text-[16px]">last_page</span>
        </button>
      </div>
    </div>
  </div>
</template>

<script setup>
import { computed } from 'vue'
import { formatDistance as formatConfiguredDistance } from '../../utils/format.js'

const props = defineProps({
  inspections: { type: Array, default: () => [] },
  loading: { type: Boolean, default: false },
  selectable: { type: Boolean, default: false },
  canManage: { type: Boolean, default: true },
  canStatus: { type: Boolean, default: true },
  selectedId: { type: Number, default: 0 },
  page: { type: Number, default: 1 },
  pageSize: { type: Number, default: 8 },
  pageSizeOptions: { type: Array, default: () => [8, 20, 50] },
  totalCount: { type: Number, default: 0 },
  showPagination: { type: Boolean, default: true },
})

defineEmits(['select', 'view', 'edit', 'complete', 'cancel', 'page-change', 'page-size-change', 'clear-filters'])

const pageCount = computed(() => Math.max(1, Math.ceil(props.totalCount / props.pageSize)))
const rangeStart = computed(() => (props.page - 1) * props.pageSize)

function initials(name) {
  return String(name || '?').split(/\s+/).filter(Boolean).map((part) => part[0]).join('').slice(0, 2).toUpperCase()
}

function statusLabel(status) {
  return {
    pending: 'Pending',
    inProgress: 'In Progress',
    completed: 'Completed',
    cancelled: 'Cancelled',
  }[status] || 'Unknown'
}

function statusClass(status) {
  return {
    pending: 'border-amber-200 bg-amber-50 text-amber-800',
    inProgress: 'border-blue-200 bg-blue-50 text-blue-800',
    completed: 'border-emerald-200 bg-emerald-50 text-emerald-800',
    cancelled: 'border-slate-200 bg-slate-100 text-slate-600',
  }[status] || 'border-slate-200 bg-slate-100 text-slate-600'
}

function statusDotClass(status) {
  return {
    pending: 'animate-pulse bg-amber-500',
    inProgress: 'bg-blue-600',
    completed: 'bg-emerald-600',
    cancelled: 'bg-slate-500',
  }[status] || 'bg-slate-500'
}
</script>
