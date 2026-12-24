<template>
  <div class="space-y-space-xl">
    <div class="grid grid-cols-1 gap-space-md rounded-xl border border-slate-200/80 bg-surface-container-low/60 p-space-md sm:grid-cols-2">
      <div>
        <span class="mb-1 block text-label-sm uppercase tracking-wider text-outline">Vehicle Specifications</span>
        <div class="font-label-lg font-semibold text-on-surface">{{ inspection.vehicle }}</div>
        <div class="mt-1 flex flex-wrap items-center gap-2">
          <span class="rounded border border-slate-300 bg-surface-container-highest px-2 py-0.5 font-mono text-label-sm font-bold uppercase text-on-surface">{{ inspection.plate || '—' }}</span>
          <span class="text-body-sm text-outline">{{ formatConfiguredDistance(inspection.mileage, undefined, 'Mileage unavailable') }}</span>
        </div>
      </div>
      <div>
        <span class="mb-1 block text-label-sm uppercase tracking-wider text-outline">Customer &amp; Mechanic</span>
        <div class="font-label-lg font-semibold text-on-surface">{{ inspection.customer }}</div>
        <div class="text-body-sm text-outline">{{ inspection.phone || 'Phone unavailable' }}</div>
        <div class="mt-1.5 flex items-center gap-1.5">
          <span class="text-label-sm text-outline">Assigned:</span>
          <span class="flex h-5 w-5 items-center justify-center rounded-full bg-primary-container text-[9px] font-bold text-white">{{ initials(inspection.mechanic) }}</span>
          <span class="text-label-sm font-medium text-on-surface">{{ inspection.mechanic }}</span>
        </div>
      </div>
    </div>
    <section>
      <div class="mb-space-sm flex flex-wrap items-center justify-between gap-2">
        <h3 class="flex items-center gap-1.5 text-headline-sm font-semibold text-on-surface"><span class="material-symbols-outlined text-[18px] text-primary">checklist</span>Component Health Findings</h3>
        <span class="text-label-sm text-outline">{{ inspection.items.length }} Inspection Points Tested</span>
      </div>
      <ScrollableTable scroll-class="rounded-lg border border-slate-200">
        <table class="w-full min-w-[560px] border-collapse text-left text-body-sm">
          <thead class="bg-surface-container-low text-label-sm uppercase tracking-wider text-on-surface-variant">
            <tr><th class="px-3 py-2.5">System / Component</th><th class="px-3 py-2.5">Status</th><th class="px-3 py-2.5">Diagnostic Observation</th></tr>
          </thead>
          <tbody class="divide-y divide-slate-100">
            <tr v-for="finding in inspection.items" :key="finding.id">
              <td class="px-3 py-2.5 font-medium">{{ finding.name }}</td>
              <td class="px-3 py-2.5"><span class="rounded border px-2 py-0.5 text-label-sm font-semibold" :class="itemStatusClass(finding.status)">{{ itemStatusLabel(finding.status) }}</span></td>
              <td class="px-3 py-2.5 text-outline">{{ finding.notes || '—' }}</td>
            </tr>
            <tr v-if="!inspection.items.length"><td colspan="3" class="px-3 py-4 text-center text-outline">No checklist items were recorded.</td></tr>
          </tbody>
        </table>
      </ScrollableTable>
    </section>
    <section class="rounded-xl border border-slate-200 bg-surface-container-low/50 p-space-md">
      <h3 class="mb-2 flex items-center gap-1.5 text-headline-sm font-semibold"><span class="material-symbols-outlined text-[18px] text-primary">inventory_2</span>Recommended Parts</h3>
      <div v-for="part in inspection.parts" :key="part.id" class="flex flex-wrap items-center justify-between gap-2 border-t border-slate-200/70 py-2 text-body-sm first:border-0">
        <div><span class="block font-medium">{{ part.name }}</span><span class="text-label-sm text-outline">{{ part.sku || `Part #${part.id}` }}</span></div>
        <span class="font-medium">Qty {{ part.quantity }}</span>
      </div>
      <p v-if="!inspection.parts.length" class="text-body-sm text-outline">No parts were recommended.</p>
    </section>
    <section>
      <h3 class="mb-2 flex items-center gap-1.5 text-headline-sm font-semibold"><span class="material-symbols-outlined text-[18px] text-primary">build</span>Recommended Workshop Services</h3>
      <div class="grid gap-2 sm:grid-cols-2">
        <div v-for="service in inspection.services" :key="service.id" class="rounded-lg border border-slate-200 bg-surface-container-low/50 p-3">
          <span class="block font-label-lg font-semibold">{{ service.name }}</span>
        </div>
      </div>
      <p v-if="!inspection.services.length" class="text-body-sm text-outline">No services were recommended.</p>
    </section>
    <section class="rounded-xl border border-amber-200 bg-amber-50/60 p-space-md">
      <h3 class="mb-2 text-headline-sm font-semibold">Mechanic Diagnostic Notes</h3>
      <p class="text-body-sm leading-relaxed text-on-surface-variant">{{ inspection.generalDiagnosis || inspection.notes || 'No diagnostic notes were recorded.' }}</p>
      <p class="mt-2 text-label-sm text-outline">Signed: {{ inspection.mechanic }} · Logged {{ inspection.dateLabel }} {{ inspection.time }}</p>
    </section>
  </div>
</template>

<script setup>
import { formatDistance as formatConfiguredDistance } from '../../utils/format.js'

defineProps({
  inspection: { type: Object, required: true },
})

function initials(name) {
  return String(name || '?').split(/\s+/).filter(Boolean).map((part) => part[0]).join('').slice(0, 2).toUpperCase()
}

function itemStatusLabel(status) {
  return { 1: 'Not Inspected', 2: 'Good', 3: 'Needs Attention', 4: 'Needs Repair' }[status] || 'Unknown'
}

function itemStatusClass(status) {
  return {
    1: 'border-slate-200 bg-slate-100 text-slate-700',
    2: 'border-emerald-200 bg-emerald-50 text-emerald-800',
    3: 'border-amber-200 bg-amber-50 text-amber-800',
    4: 'border-rose-200 bg-rose-50 text-rose-800',
  }[status] || 'border-slate-200 bg-slate-100 text-slate-700'
}
</script>
