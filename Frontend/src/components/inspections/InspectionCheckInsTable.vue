<template>
  <ScrollableTable scroll-class="max-h-64">
    <table class="w-full min-w-[1450px] border-collapse text-left text-body-sm">
      <thead class="sticky top-0 bg-surface-container-low text-label-sm uppercase tracking-wide text-secondary">
        <tr>
          <th class="px-3 py-2">ID</th><th class="px-3 py-2">Vehicle</th><th class="px-3 py-2">License Plate</th>
          <th class="px-3 py-2">Customer</th><th class="px-3 py-2">Mileage</th><th class="px-3 py-2">Fuel Tank</th>
          <th class="px-3 py-2">Intake Source</th><th class="px-3 py-2">Received</th><th class="px-3 py-2">Completed</th>
          <th class="px-3 py-2">Advisor</th><th class="px-3 py-2">Status</th><th class="px-3 py-2 text-right">Actions</th>
        </tr>
      </thead>
      <tbody v-if="loading"><tr><td colspan="12" class="px-3 py-5 text-center text-secondary">Loading check-ins...</td></tr></tbody>
      <tbody v-else-if="checkIns.length" class="divide-y divide-outline-variant/30">
        <tr
          v-for="checkIn in checkIns"
          :key="checkIn.id"
          class="cursor-pointer hover:bg-surface-container-low/60 focus:outline-none focus-visible:ring-2 focus-visible:ring-inset focus-visible:ring-primary"
          :class="{ 'bg-primary-fixed/40': selectedId === checkIn.id, 'cursor-not-allowed opacity-60': disabled }"
          :aria-selected="selectedId === checkIn.id"
          :tabindex="disabled ? -1 : 0"
          @click="!disabled && $emit('select', checkIn.id)"
          @keydown.enter.self.prevent="!disabled && $emit('select', checkIn.id)"
          @keydown.space.self.prevent="!disabled && $emit('select', checkIn.id)"
        >
          <td class="px-3 py-2 font-mono">{{ checkIn.id }}</td>
          <td class="px-3 py-2">{{ checkIn.vehicleName }}</td>
          <td class="px-3 py-2 font-mono">{{ checkIn.plate || '—' }}</td>
          <td class="px-3 py-2"><span class="block">{{ checkIn.customer }}</span><span class="text-label-sm text-outline">{{ checkIn.phone }}</span></td>
          <td class="px-3 py-2 font-mono">{{ formatConfiguredDistance(checkIn.mileage) }}</td>
          <td class="px-3 py-2">{{ fuelLevelLabel(checkIn.fuelLevel) }}</td>
          <td class="px-3 py-2">{{ checkIn.intakeType || '—' }}</td>
          <td class="whitespace-nowrap px-3 py-2">{{ formatDateTime(checkIn.received) }}</td>
          <td class="whitespace-nowrap px-3 py-2">{{ formatDateTime(checkIn.completedAt) }}</td>
          <td class="px-3 py-2">{{ checkIn.advisor || '—' }}</td>
          <td class="px-3 py-2"><span class="whitespace-nowrap rounded-full px-2 py-0.5 text-label-sm font-semibold" :class="statusClass(checkIn.status)">{{ statusLabel(checkIn.status) }}</span></td>
          <td class="px-3 py-2 text-right">
            <button class="rounded-md px-2.5 py-1 text-label-sm font-semibold disabled:cursor-not-allowed disabled:opacity-50" :class="selectedId === checkIn.id ? 'bg-primary text-white' : 'bg-surface-container text-primary hover:bg-primary-fixed'" type="button" :disabled="disabled" @click.stop="$emit('select', checkIn.id)">{{ selectedId === checkIn.id ? 'Selected' : 'Select' }}</button>
          </td>
        </tr>
      </tbody>
      <tbody v-else><tr><td colspan="12" class="px-3 py-5 text-center text-secondary">No completed check-ins found.</td></tr></tbody>
    </table>
  </ScrollableTable>
</template>

<script setup>
import ScrollableTable from './ScrollableTable.vue'
import { formatDateTime as formatConfiguredDateTime } from '../../utils/dateTime.js'
import { formatDistance as formatConfiguredDistance } from '../../utils/format.js'

defineProps({
  checkIns: { type: Array, default: () => [] },
  selectedId: { type: Number, default: 0 },
  loading: { type: Boolean, default: false },
  disabled: { type: Boolean, default: false },
})

defineEmits(['select'])

function fuelLevelLabel(level) {
  return { 0: 'Empty', 1: '1/4', 2: '1/2', 3: '3/4', 4: 'Full' }[level] ?? '—'
}

function statusLabel(status) {
  return { 0: 'Awaiting', 1: 'In Progress', 2: 'Cancelled', 3: 'Completed' }[status] || 'Unknown'
}

function statusClass(status) {
  return {
    0: 'bg-secondary-container text-on-secondary-container',
    1: 'bg-primary-fixed text-primary',
    2: 'bg-error-container text-on-error-container',
    3: 'bg-tertiary-fixed text-on-tertiary-fixed',
  }[status] || 'bg-surface-container text-secondary'
}

function formatDateTime(value) {
  return formatConfiguredDateTime(value)
}
</script>
