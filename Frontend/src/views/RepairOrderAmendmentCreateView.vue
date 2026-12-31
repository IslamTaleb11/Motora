<template>
  <section class="mx-auto w-full max-w-5xl px-space-md pb-space-2xl pt-space-lg sm:px-space-xl">
    <header class="mb-space-lg">
      <nav class="mb-1 flex flex-wrap items-center gap-space-xs text-label-md text-on-surface-variant" aria-label="Breadcrumb">
        <RouterLink class="transition-colors hover:text-primary" :to="{ name: 'repair-orders' }">Repair Orders</RouterLink>
        <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
        <span class="font-semibold text-on-surface">Add Amendment</span>
      </nav>
      <h1 class="text-2xl font-semibold tracking-tight text-on-surface sm:text-headline-lg">Add Repair Order Amendment</h1>
      <p class="mt-1 text-body-md text-secondary">Describe why this accepted repair order needs additional work.</p>
    </header>

    <div v-if="loading" class="flex min-h-40 items-center justify-center gap-2 rounded-xl bg-surface-container-lowest text-body-sm text-secondary" role="status">
      <span class="material-symbols-outlined animate-spin">progress_activity</span>Loading repair order...
    </div>
    <div v-else-if="error" class="flex flex-col gap-space-sm rounded-xl border border-error/20 bg-error-container p-space-md text-body-sm text-on-error-container" role="alert">
      <p>{{ error }}</p>
      <button class="w-fit font-semibold underline" type="button" @click="loadRepairOrder">Retry</button>
    </div>
    <template v-else-if="repairOrder">
      <section class="mb-space-lg rounded-xl border border-outline-variant/30 bg-surface-container-lowest p-space-md shadow-sm sm:p-space-lg" aria-labelledby="amendment-order-title">
        <div class="mb-space-md flex items-center gap-2">
          <span class="material-symbols-outlined text-primary">receipt_long</span>
          <h2 id="amendment-order-title" class="text-label-lg font-semibold text-on-surface">Repair order summary</h2>
        </div>
        <dl class="grid grid-cols-1 gap-space-sm sm:grid-cols-2 lg:grid-cols-4">
          <div class="rounded-lg bg-surface-container-low p-space-sm">
            <dt class="text-label-sm text-secondary">Order number</dt>
            <dd class="mt-1 font-mono text-label-md font-semibold text-primary">{{ repairOrder.number }}</dd>
          </div>
          <div class="rounded-lg bg-surface-container-low p-space-sm">
            <dt class="text-label-sm text-secondary">Customer</dt>
            <dd class="mt-1 truncate text-label-md font-semibold text-on-surface">{{ repairOrder.customer }}</dd>
          </div>
          <div class="rounded-lg bg-surface-container-low p-space-sm">
            <dt class="text-label-sm text-secondary">Vehicle</dt>
            <dd class="mt-1 truncate text-label-md font-semibold text-on-surface">{{ repairOrder.vehicle }}</dd>
            <dd class="font-mono text-label-sm text-secondary">{{ repairOrder.plate }}</dd>
          </div>
          <div class="rounded-lg bg-surface-container-low p-space-sm">
            <dt class="text-label-sm text-secondary">Status</dt>
            <dd class="mt-1">
              <span class="inline-flex rounded-full px-2 py-1 text-label-sm font-semibold" :class="statusClass">{{ repairOrder.status }}</span>
            </dd>
          </div>
        </dl>
      </section>

      <form class="rounded-xl border border-outline-variant/30 bg-surface-container-lowest p-space-md shadow-sm sm:p-space-lg" @submit.prevent="continueToItems">
        <div class="mb-space-md">
          <h2 class="text-headline-sm font-semibold text-on-surface">Amendment information</h2>
          <p class="mt-1 text-body-sm text-secondary">You will add services and parts in the next step. The amendment is submitted after you review the items.</p>
        </div>

        <div class="space-y-space-md">
          <label class="block space-y-1.5 text-label-md font-semibold text-on-surface" for="amendment-reason">
            Reason <span class="text-error">*</span>
            <select id="amendment-reason" v-model.number="reason" class="h-10 w-full rounded-lg bg-surface-container-low px-space-md text-body-sm font-normal text-on-surface focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" required>
              <option :value="null" disabled>Select a reason</option>
              <option v-for="option in repairOrderAmendmentReasonOptions" :key="option.value" :value="option.value">{{ option.label }}</option>
            </select>
          </label>

          <label class="block space-y-1.5 text-label-md font-semibold text-on-surface" for="amendment-notes">
            Notes <span class="font-normal text-secondary">(optional)</span>
            <textarea id="amendment-notes" v-model="notes" class="min-h-24 w-full resize-y rounded-lg bg-surface-container-low px-space-md py-space-sm text-body-sm font-normal focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" maxlength="1000" placeholder="Add any supporting details..."></textarea>
            <span class="block text-right text-label-sm font-normal text-secondary">{{ notes.length }}/1000</span>
          </label>

          <p v-if="error" class="text-body-sm text-error" role="alert">{{ error }}</p>
        </div>

        <footer class="mt-space-lg flex flex-col-reverse gap-space-sm border-t border-outline-variant/30 pt-space-md sm:flex-row sm:justify-between">
          <button class="h-10 rounded-lg px-space-md text-label-md font-semibold text-on-surface transition-colors hover:bg-surface-container" type="button" @click="router.push({ name: 'repair-orders' })">Back to Repair Orders</button>
          <button class="inline-flex h-10 items-center justify-center gap-1.5 rounded-lg bg-primary px-space-lg text-label-md font-semibold text-on-primary transition-colors hover:bg-primary-container disabled:cursor-not-allowed disabled:opacity-50" type="submit" :disabled="!reason || !canManageAmendments">
            Continue to items<span class="material-symbols-outlined text-[18px]">arrow_forward</span>
          </button>
        </footer>
      </form>
    </template>
  </section>
</template>

<script setup>
import { computed, onMounted, ref } from 'vue'
import { RouterLink, useRoute, useRouter } from 'vue-router'
import { getRepairOrderById } from '../api/repairOrders.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'
import { normalizeRepairOrderAmendmentReason, RepairOrderAmendmentReason, repairOrderAmendmentReasonOptions } from '../enums/repairOrderAmendmentReason.js'

const route = useRoute()
const router = useRouter()
const { hasPermission } = useCurrentUser()
const canViewRepairOrders = computed(() => hasPermission(PERMISSIONS.RepairOrdersView))
const canManageAmendments = computed(() => hasPermission(PERMISSIONS.RepairOrderAmendmentsManage))
const repairOrder = ref(null)
const loading = ref(true)
const error = ref('')
const reason = ref(null)
const notes = ref('')
const draftKey = computed(() => `motora:repair-order-amendment:${route.params.repairOrderId}`)
const statusClass = computed(() => repairOrder.value?.status === 'Accepted'
  ? 'bg-tertiary-fixed/60 text-on-tertiary-fixed-variant'
  : 'bg-surface-container-high text-on-surface-variant')

function field(record, key) {
  if (!record) return undefined
  const camelKey = key.charAt(0).toLowerCase() + key.slice(1)
  return record[key] ?? record[camelKey]
}

function normalizeOrderStatus(value) {
  const status = String(value ?? '').toLowerCase().replace(/[\s_-]/g, '')
  return {
    '1': 'Approval Pending',
    approvalpending: 'Approval Pending',
    '2': 'Accepted',
    accepted: 'Accepted',
    '3': 'Rejected',
    rejected: 'Rejected',
    '4': 'Cancelled',
    cancelled: 'Cancelled',
    canceled: 'Cancelled',
  }[status] || 'Unknown'
}

function normalizeRepairOrder(record) {
  return {
    id: Number(field(record, 'Id')),
    number: field(record, 'OrderNumber') || 'Order number unavailable',
    customer: field(record, 'CustomerName') || 'Customer unavailable',
    vehicle: [field(record, 'VehicleCompanyName'), field(record, 'VehicleModelName')].filter(Boolean).join(' ') || 'Vehicle unavailable',
    plate: field(record, 'VehiclePlateNumber') || '',
    status: normalizeOrderStatus(field(record, 'Status')),
  }
}

function errorMessage(requestError) {
  const data = requestError?.response?.data
  if (typeof data === 'string' && data.trim()) return data
  const message = field(data, 'Message') ?? field(data, 'Title')
  if (message) return message
  if (data?.errors && typeof data.errors === 'object') return Object.values(data.errors).flat().join(' ')
  return requestError?.message || 'An unexpected error occurred.'
}

async function loadRepairOrder() {
  loading.value = true
  error.value = ''
  try {
    if (!canManageAmendments.value) throw new Error('You do not have permission to create repair order amendments.')
    const repairOrderId = Number(route.params.repairOrderId)
    if (!Number.isInteger(repairOrderId) || repairOrderId <= 0) throw new Error('The repair order ID is invalid.')

    const navigationOrder = window.history.state?.repairOrder
    let record
    if (Number(navigationOrder?.id) === repairOrderId) {
      record = navigationOrder
    } else if (canViewRepairOrders.value) {
      record = await getRepairOrderById(repairOrderId)
    } else {
      throw new Error('You do not have permission to view this repair order.')
    }
    if (!record) throw new Error('Repair order not found.')
    repairOrder.value = record.number ? record : normalizeRepairOrder(record)

    if (repairOrder.value.status !== 'Accepted') {
      throw new Error('An amendment can only be created for an accepted repair order.')
    }

    const savedDraft = sessionStorage.getItem(draftKey.value)
    if (savedDraft) {
      const draft = JSON.parse(savedDraft)
      const savedReason = normalizeRepairOrderAmendmentReason(draft.reason)
      reason.value = savedReason ?? (typeof draft.reason === 'string' && draft.reason.trim()
        ? RepairOrderAmendmentReason.Other
        : null)
      notes.value = typeof draft.notes === 'string' ? draft.notes : ''
      if (savedReason == null && typeof draft.reason === 'string' && draft.reason.trim()) {
        notes.value = [`Previous reason: ${draft.reason.trim()}`, notes.value].filter(Boolean).join('\n').slice(0, 1000)
      }
    }
  } catch (requestError) {
    error.value = `Unable to prepare amendment: ${errorMessage(requestError)}`
  } finally {
    loading.value = false
  }
}

function continueToItems() {
  if (!canManageAmendments.value) {
    error.value = 'You do not have permission to create repair order amendments.'
    return
  }
  const selectedReason = normalizeRepairOrderAmendmentReason(reason.value)
  if (selectedReason == null) {
    error.value = 'Select a reason for the amendment.'
    return
  }
  try {
    sessionStorage.setItem(draftKey.value, JSON.stringify({
      reason: selectedReason,
      notes: notes.value.trim(),
    }))
    router.push({
      name: 'repair-order-amendment-items',
      params: { repairOrderId: route.params.repairOrderId },
    })
  } catch (storageError) {
    error.value = `Unable to save the amendment draft: ${errorMessage(storageError)}`
  }
}

onMounted(loadRepairOrder)
</script>
