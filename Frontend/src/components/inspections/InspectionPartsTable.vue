<template>
  <ScrollableTable scroll-class="max-h-64">
    <table class="w-full border-collapse text-left text-body-sm" :class="compact ? 'min-w-[760px]' : 'min-w-[1800px]'">
      <thead class="sticky top-0 bg-surface-container-low text-label-sm uppercase tracking-wide text-secondary">
        <tr>
          <template v-if="compact">
            <th class="px-3 py-2">ID</th><th class="px-3 py-2">Part Name</th><th class="px-3 py-2">SKU</th>
            <th class="px-3 py-2">Category</th><th class="px-3 py-2">Brand</th><th class="px-3 py-2 text-right">Selling Price</th>
            <th class="px-3 py-2 text-right">In Stock</th><th class="px-3 py-2 text-right">Select / Quantity</th>
          </template>
          <template v-else>
            <th class="px-3 py-2">ID</th><th class="px-3 py-2">Part Name</th><th class="px-3 py-2">SKU</th>
            <th class="px-3 py-2">Category</th><th class="px-3 py-2">Brand</th><th class="px-3 py-2 text-right">Cost Price</th>
            <th class="px-3 py-2 text-right">Selling Price</th><th class="px-3 py-2 text-right">Quantity in Stock</th>
            <th class="px-3 py-2 text-right">Minimum Stock</th><th class="px-3 py-2">Location</th><th class="px-3 py-2">Barcode</th>
            <th class="px-3 py-2">Description</th><th class="px-3 py-2">Status</th><th class="px-3 py-2">Created</th>
            <th class="px-3 py-2">Updated</th><th class="px-3 py-2">Suppliers</th><th class="px-3 py-2 text-right">Select / Quantity</th>
          </template>
        </tr>
      </thead>
      <tbody v-if="loading"><tr><td :colspan="compact ? 8 : 17" class="px-3 py-5 text-center text-secondary">Loading parts...</td></tr></tbody>
      <tbody v-else-if="parts.length" class="divide-y divide-outline-variant/30">
        <tr
          v-for="part in parts"
          :key="part.id"
          class="cursor-pointer hover:bg-surface-container-low/60 focus:outline-none focus-visible:ring-2 focus-visible:ring-inset focus-visible:ring-primary"
          :class="{ 'bg-primary-fixed/40': selections[part.id]?.selected }"
          :aria-selected="Boolean(selections[part.id]?.selected)"
          tabindex="0"
          @click="$emit('toggle', part.id, !selections[part.id]?.selected)"
          @keydown.enter.self.prevent="$emit('toggle', part.id, !selections[part.id]?.selected)"
          @keydown.space.self.prevent="$emit('toggle', part.id, !selections[part.id]?.selected)"
        >
          <template v-if="compact">
            <td class="px-3 py-2 font-mono">{{ part.id }}</td><td class="px-3 py-2 font-medium">{{ part.name }}</td>
            <td class="px-3 py-2 font-mono">{{ part.sku || '—' }}</td><td class="px-3 py-2">{{ part.categoryName || '—' }}</td>
            <td class="px-3 py-2">{{ part.brandName || '—' }}</td><td class="whitespace-nowrap px-3 py-2 text-right font-mono">{{ formatCurrency(part.price) }}</td>
            <td class="px-3 py-2 text-right">{{ part.quantityInStock }}</td>
          </template>
          <template v-else>
            <td class="px-3 py-2 font-mono">{{ part.id }}</td><td class="px-3 py-2 font-medium">{{ part.name }}</td>
            <td class="px-3 py-2 font-mono">{{ part.sku || '—' }}</td><td class="px-3 py-2">{{ part.categoryName || '—' }}</td>
            <td class="px-3 py-2">{{ part.brandName || '—' }}</td><td class="px-3 py-2 text-right">{{ formatCurrency(part.costPrice) }}</td>
            <td class="px-3 py-2 text-right">{{ formatCurrency(part.price) }}</td><td class="px-3 py-2 text-right">{{ part.quantityInStock }}</td>
            <td class="px-3 py-2 text-right">{{ part.minimumStock }}</td><td class="px-3 py-2">{{ part.location || '—' }}</td>
            <td class="px-3 py-2 font-mono">{{ part.barcode || '—' }}</td><td class="max-w-56 truncate px-3 py-2" :title="part.description">{{ part.description || '—' }}</td>
            <td class="px-3 py-2">{{ part.isActive ? 'Active' : 'Inactive' }}</td><td class="whitespace-nowrap px-3 py-2">{{ formatDate(part.createdAt) }}</td>
            <td class="whitespace-nowrap px-3 py-2">{{ formatDate(part.updatedAt) }}</td><td class="px-3 py-2">{{ part.suppliers || '—' }}</td>
          </template>
          <td class="px-3 py-2 text-right">
            <div class="inline-flex items-center gap-2">
              <input type="checkbox" :checked="selections[part.id]?.selected" :aria-label="`Select ${part.name}`" @click.stop @change="$emit('toggle', part.id, $event.target.checked)" />
              <input class="w-16 rounded border border-slate-300 px-2 py-1 text-right text-body-sm disabled:bg-surface-container-low" type="number" min="1" :value="selections[part.id]?.quantity || 1" :disabled="!selections[part.id]?.selected" :aria-label="`Quantity for ${part.name}`" @click.stop @input="$emit('quantity-change', part.id, $event.target.value)" />
            </div>
          </td>
        </tr>
      </tbody>
      <tbody v-else><tr><td :colspan="compact ? 8 : 17" class="px-3 py-5 text-center text-secondary">No parts found.</td></tr></tbody>
    </table>
  </ScrollableTable>
</template>

<script setup>
import ScrollableTable from './ScrollableTable.vue'
import { formatDate as formatConfiguredDate } from '../../utils/dateTime.js'
import { formatCurrency as formatConfiguredCurrency } from '../../utils/format.js'

defineProps({
  parts: { type: Array, default: () => [] },
  selections: { type: Object, default: () => ({}) },
  loading: { type: Boolean, default: false },
  compact: { type: Boolean, default: false },
})

defineEmits(['toggle', 'quantity-change'])

function formatCurrency(value) {
  return formatConfiguredCurrency(value || 0)
}

function formatDate(value) {
  return formatConfiguredDate(value)
}
</script>
