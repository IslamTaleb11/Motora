<template>
  <ScrollableTable scroll-class="max-h-64">
    <table class="w-full border-collapse text-left text-body-sm" :class="compact ? 'min-w-[700px]' : 'min-w-[900px]'">
      <thead class="sticky top-0 bg-surface-container-low text-label-sm uppercase tracking-wide text-secondary">
        <tr>
          <th class="px-3 py-2">Service Name</th>
          <th class="px-3 py-2 text-right">Standard Rate</th>
          <th class="px-3 py-2 text-right">Standard Labor Hours</th>
          <th v-if="!compact" class="px-3 py-2 text-center">Status</th>
          <th v-if="!compact" class="px-3 py-2">Created Date</th>
          <th class="px-3 py-2 text-right">Actions</th>
        </tr>
      </thead>
      <tbody v-if="loading"><tr><td :colspan="compact ? 4 : 6" class="px-3 py-5 text-center text-secondary">Loading services...</td></tr></tbody>
      <tbody v-else-if="services.length" class="divide-y divide-outline-variant/30">
        <tr
          v-for="service in services"
          :key="service.id"
          class="cursor-pointer hover:bg-surface-container-low/60 focus:outline-none focus-visible:ring-2 focus-visible:ring-inset focus-visible:ring-primary"
          :class="{ 'bg-primary-fixed/40': selections[service.id]?.selected }"
          :aria-selected="Boolean(selections[service.id]?.selected)"
          tabindex="0"
          @click="$emit('toggle', service.id)"
          @keydown.enter.self.prevent="$emit('toggle', service.id)"
          @keydown.space.self.prevent="$emit('toggle', service.id)"
        >
          <td class="px-3 py-2">
            <span class="block font-semibold" :class="{ 'text-outline line-through': !service.isActive }">{{ service.name }}</span>
            <span class="font-mono text-label-sm text-outline">SVC-{{ String(service.id).padStart(4, '0') }}</span>
          </td>
          <td class="whitespace-nowrap px-3 py-2 text-right font-mono font-medium">{{ formatCurrency(service.price) }}</td>
          <td class="whitespace-nowrap px-3 py-2 text-right font-mono">{{ formatStandardLaborHours(service.standardLaborHours) }}</td>
          <td v-if="!compact" class="px-3 py-2 text-center">
            <span class="inline-flex items-center gap-1.5 rounded-full px-2.5 py-0.5 text-label-sm font-medium" :class="service.isActive ? 'bg-tertiary-fixed text-on-tertiary-fixed-variant' : 'bg-secondary-container text-on-secondary-container'">
              <span class="h-1.5 w-1.5 rounded-full" :class="service.isActive ? 'bg-tertiary' : 'bg-outline'"></span>{{ service.isActive ? 'Active' : 'Inactive' }}
            </span>
          </td>
          <td v-if="!compact" class="whitespace-nowrap px-3 py-2 text-on-surface-variant">{{ formatDate(service.createdAt) }}</td>
          <td class="px-3 py-2 text-right">
            <button class="rounded-md px-2.5 py-1 text-label-sm font-semibold" :class="selections[service.id]?.selected ? 'bg-primary text-white' : 'bg-surface-container text-primary hover:bg-primary-fixed'" type="button" @click.stop="$emit('toggle', service.id)">{{ selections[service.id]?.selected ? 'Selected' : 'Select' }}</button>
          </td>
        </tr>
      </tbody>
      <tbody v-else><tr><td :colspan="compact ? 4 : 6" class="px-3 py-5 text-center text-secondary">No active services found.</td></tr></tbody>
    </table>
  </ScrollableTable>
</template>

<script setup>
import ScrollableTable from './ScrollableTable.vue'
import { formatDate as formatConfiguredDate } from '../../utils/dateTime.js'
import { formatCurrency as formatConfiguredCurrency } from '../../utils/format.js'

defineProps({
  services: { type: Array, default: () => [] },
  selections: { type: Object, default: () => ({}) },
  loading: { type: Boolean, default: false },
  compact: { type: Boolean, default: false },
})

defineEmits(['toggle'])

function formatCurrency(value) {
  return formatConfiguredCurrency(value || 0)
}

function formatStandardLaborHours(value) {
  if (value == null) return '—'
  const hours = Number(value)
  return Number.isFinite(hours) ? `${hours.toFixed(2)} hrs` : '—'
}

function formatDate(value) {
  return formatConfiguredDate(value)
}
</script>
