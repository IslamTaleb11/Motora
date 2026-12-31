<template>
  <section class="mx-auto w-full max-w-[1500px] px-space-md pb-space-2xl pt-space-lg sm:px-space-xl">
    <header class="mb-space-lg flex flex-col gap-space-md sm:flex-row sm:items-end sm:justify-between">
      <div>
        <nav class="mb-1 flex flex-wrap items-center gap-space-xs text-label-md text-on-surface-variant" aria-label="Breadcrumb">
          <RouterLink class="transition-colors hover:text-primary" :to="{ name: 'repair-orders' }">Repair Orders</RouterLink>
          <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
          <span class="font-semibold text-on-surface">{{ isEditing ? 'Edit Amendment' : 'Amendment Items' }}</span>
        </nav>
        <h1 class="text-2xl font-semibold tracking-tight text-on-surface sm:text-headline-lg">{{ isEditing ? 'Edit Repair Order Amendment' : 'Add Amendment Items' }}</h1>
        <p class="mt-1 text-body-md text-secondary">Choose services and parts, set quantities, and review the amendment total.</p>
      </div>
      <span v-if="repairOrder" class="rounded-full bg-tertiary-fixed/60 px-3 py-1 text-label-md font-semibold text-on-tertiary-fixed-variant">{{ repairOrder.number }}</span>
    </header>

    <div v-if="loading" class="flex min-h-40 items-center justify-center gap-2 rounded-xl bg-surface-container-lowest text-body-sm text-secondary" role="status">
      <span class="material-symbols-outlined animate-spin">progress_activity</span>Loading amendment...
    </div>
    <div v-else-if="pageError" class="flex flex-col gap-space-sm rounded-xl border border-error/20 bg-error-container p-space-md text-body-sm text-on-error-container" role="alert">
      <p>{{ pageError }}</p>
      <button class="w-fit font-semibold underline" type="button" @click="loadPage">Retry</button>
    </div>
    <template v-else>
      <section v-if="repairOrder" class="mb-space-lg grid grid-cols-1 gap-space-sm rounded-xl border border-outline-variant/30 bg-surface-container-lowest p-space-md shadow-sm sm:grid-cols-3">
        <div>
          <p class="text-label-sm text-secondary">Repair order</p>
          <p class="mt-1 font-mono text-label-md font-semibold text-primary">{{ repairOrder.number }}</p>
          <p class="text-label-sm text-secondary">{{ repairOrder.customer }} · {{ repairOrder.vehicle }}</p>
        </div>
        <div class="sm:col-span-2">
          <label class="block text-label-sm text-secondary" for="amendment-item-reason">Amendment reason <span class="text-error">*</span>
            <select id="amendment-item-reason" v-model.number="reason" class="mt-1 h-10 w-full rounded-lg bg-surface-container-low px-space-md text-body-sm font-medium text-on-surface focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20">
              <option :value="null" disabled>Select a reason</option>
              <option v-for="option in repairOrderAmendmentReasonOptions" :key="option.value" :value="option.value">{{ option.label }}</option>
            </select>
          </label>
        </div>
      </section>

      <div class="grid grid-cols-1 gap-space-lg xl:grid-cols-[minmax(0,1fr)_320px]">
        <section class="min-w-0 overflow-hidden rounded-xl border border-outline-variant/30 bg-surface-container-lowest shadow-sm" aria-label="Select amendment services and parts">
          <div class="flex border-b border-outline-variant/30 p-1.5">
            <button v-if="canViewServices" class="flex-1 rounded-lg px-space-md py-2 text-label-md font-semibold transition-colors" :class="activeTab === 'services' ? 'bg-primary-container text-on-primary' : 'text-secondary hover:bg-surface-container-low'" type="button" @click="activeTab = 'services'">
              <span class="material-symbols-outlined mr-1 align-middle text-[18px]">build</span>Services
            </button>
            <button v-if="canViewParts" class="flex-1 rounded-lg px-space-md py-2 text-label-md font-semibold transition-colors" :class="activeTab === 'parts' ? 'bg-primary-container text-on-primary' : 'text-secondary hover:bg-surface-container-low'" type="button" @click="activeTab = 'parts'">
              <span class="material-symbols-outlined mr-1 align-middle text-[18px]">inventory_2</span>Parts
            </button>
          </div>

          <div class="space-y-space-md p-space-md sm:p-space-lg">
            <label class="relative block">
              <span class="material-symbols-outlined pointer-events-none absolute left-3 top-2.5 text-[18px] text-outline">search</span>
              <input v-if="activeTab === 'services'" v-model="serviceSearch" class="h-10 w-full rounded-lg bg-surface-container-low pl-9 pr-3 text-body-sm focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" type="search" placeholder="Search services..." aria-label="Search services" />
              <input v-else v-model="partSearch" class="h-10 w-full rounded-lg bg-surface-container-low pl-9 pr-3 text-body-sm focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" type="search" placeholder="Search parts by name or SKU..." aria-label="Search parts" />
            </label>

            <div v-if="catalogError" class="flex items-center justify-between gap-space-sm rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
              <span>{{ catalogError }}</span>
              <button class="shrink-0 font-semibold underline" type="button" @click="loadActiveCatalog">Retry</button>
            </div>
            <div v-else-if="catalogLoading" class="flex min-h-32 items-center justify-center gap-space-sm text-body-sm text-secondary" role="status">
              <span class="material-symbols-outlined animate-spin">progress_activity</span>Loading {{ activeTab }}...
            </div>
            <div v-else-if="!catalogItems.length" class="rounded-lg bg-surface-container-low px-space-md py-space-xl text-center text-body-sm text-secondary">
              No {{ activeTab }} match your search.
            </div>
            <div v-else class="space-y-space-xs">
              <article v-for="item in catalogItems" :key="item.id" class="flex flex-col gap-space-sm rounded-lg border border-outline-variant/30 bg-surface-container-lowest p-space-sm sm:flex-row sm:items-center sm:justify-between">
                <div class="min-w-0">
                  <h2 class="truncate text-label-md font-semibold text-on-surface">{{ item.name }}</h2>
                  <p v-if="activeTab === 'parts'" class="font-mono text-label-sm text-secondary">{{ item.sku || 'SKU unavailable' }}</p>
                  <p class="text-label-sm text-secondary">{{ activeTab === 'parts' ? item.category : item.standardLaborHours == null ? 'Service' : `${hours(item.standardLaborHours)} standard hours` }}</p>
                  <p v-if="activeTab === 'parts'" class="text-label-sm font-medium text-secondary">In stock: {{ item.quantityInStock }}</p>
                </div>
                <div class="flex shrink-0 flex-wrap items-center justify-between gap-space-md sm:justify-end">
                  <span class="font-mono text-label-md font-semibold text-on-surface">{{ currency(item.price) }}</span>
                  <label v-if="activeTab === 'parts'" class="flex items-center gap-2 text-label-sm text-secondary">
                    Quantity
                    <input v-model.number="item.quantity" class="h-8 w-20 rounded-md bg-surface-container-low px-2 text-right font-mono text-label-md text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20" type="number" min="1" step="1" :aria-label="`Quantity for ${item.name}`" />
                  </label>
                  <button class="inline-flex h-8 items-center gap-1 rounded-lg bg-primary-container px-3 text-label-sm font-semibold text-on-primary transition-colors hover:bg-primary disabled:cursor-not-allowed disabled:opacity-50" type="button" :disabled="isSelected(item.id) || (activeTab === 'parts' && !validQuantity(item.quantity))" @click="addItem(item)">
                    <span class="material-symbols-outlined text-[16px]">{{ isSelected(item.id) ? 'check' : 'add' }}</span>{{ isSelected(item.id) ? 'Added' : 'Add' }}
                  </button>
                </div>
              </article>
              <footer class="flex items-center justify-between border-t border-outline-variant/25 pt-space-sm text-label-sm text-secondary">
                <button class="flex h-8 w-8 items-center justify-center rounded-lg bg-surface-container-low py-1.5 disabled:opacity-40" type="button" aria-label="First catalog page" :disabled="catalogPage <= 1 || catalogLoading" @click="changeCatalogPage(1)"><span class="material-symbols-outlined text-[18px]">first_page</span></button>
                <button class="rounded-lg bg-surface-container-low px-space-sm py-1.5 disabled:opacity-40" type="button" :disabled="catalogPage <= 1 || catalogLoading" @click="changeCatalogPage(catalogPage - 1)">Previous</button>
                <span>Page {{ catalogPage }} of {{ catalogPages }}</span>
                <button class="rounded-lg bg-surface-container-low px-space-sm py-1.5 disabled:opacity-40" type="button" :disabled="catalogPage >= catalogPages || catalogLoading" @click="changeCatalogPage(catalogPage + 1)">Next</button>
                <button class="flex h-8 w-8 items-center justify-center rounded-lg bg-surface-container-low py-1.5 disabled:opacity-40" type="button" aria-label="Last catalog page" :disabled="catalogPage >= catalogPages || catalogLoading" @click="changeCatalogPage(catalogPages)"><span class="material-symbols-outlined text-[18px]">last_page</span></button>
              </footer>
            </div>
          </div>
        </section>

        <aside class="space-y-space-md">
          <section class="rounded-xl border border-outline-variant/30 bg-surface-container-lowest p-space-md shadow-sm" aria-labelledby="amendment-lines-title">
            <div class="mb-space-md flex items-center justify-between gap-space-sm">
              <h2 id="amendment-lines-title" class="text-label-lg font-semibold text-on-surface">Selected items</h2>
              <span class="rounded-full bg-surface-container-high px-2 py-0.5 text-label-sm font-semibold text-secondary">{{ selectedCount }}</span>
            </div>

            <p v-if="!selectedCount" class="rounded-lg bg-surface-container-low p-space-md text-body-sm text-secondary">Add at least one service or part to continue.</p>

            <div v-if="selectedServices.length" class="mb-space-md">
              <h3 class="mb-space-xs text-label-sm font-semibold uppercase tracking-wide text-secondary">Services</h3>
              <article v-for="item in selectedServices" :key="item.id" class="mb-space-xs rounded-lg bg-surface-container-low p-space-sm">
                <div class="flex items-start justify-between gap-2">
                  <p class="min-w-0 truncate text-label-md font-semibold text-on-surface">{{ item.name }}</p>
                  <button class="flex h-7 w-7 shrink-0 items-center justify-center rounded-md text-error hover:bg-error-container" type="button" :aria-label="`Remove ${item.name}`" @click="removeItem('services', item.id)">
                    <span class="material-symbols-outlined text-[18px]">delete</span>
                  </button>
                </div>
                <label class="mt-1 flex items-center justify-between gap-2 text-label-sm text-secondary">
                  <span>{{ currency(item.price) }} each</span>
                  <span class="flex items-center gap-2">Qty
                    <input v-model.number="item.quantity" class="h-8 w-20 rounded-md bg-surface-container-lowest px-2 text-right font-mono text-label-md text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20" type="number" min="1" step="1" :aria-label="`Quantity for ${item.name}`" />
                  </span>
                </label>
                <p class="mt-1 text-right font-mono text-label-md font-semibold text-on-surface">{{ currency(lineTotal(item)) }}</p>
              </article>
            </div>

            <div v-if="selectedParts.length">
              <h3 class="mb-space-xs text-label-sm font-semibold uppercase tracking-wide text-secondary">Parts</h3>
              <article v-for="item in selectedParts" :key="item.id" class="mb-space-xs rounded-lg bg-surface-container-low p-space-sm">
                <div class="flex items-start justify-between gap-2">
                  <div class="min-w-0">
                    <p class="truncate text-label-md font-semibold text-on-surface">{{ item.name }}</p>
                    <p class="font-mono text-label-sm text-secondary">{{ item.sku || 'SKU unavailable' }}</p>
                  </div>
                  <button class="flex h-7 w-7 shrink-0 items-center justify-center rounded-md text-error hover:bg-error-container" type="button" :aria-label="`Remove ${item.name}`" @click="removeItem('parts', item.id)">
                    <span class="material-symbols-outlined text-[18px]">delete</span>
                  </button>
                </div>
                <label class="mt-1 flex items-center justify-between gap-2 text-label-sm text-secondary">
                  <span>{{ currency(item.price) }} each</span>
                  <span class="flex items-center gap-2">Part quantity
                    <input v-model.number="item.quantity" class="h-8 w-20 rounded-md bg-surface-container-lowest px-2 text-right font-mono text-label-md text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20" type="number" min="1" step="1" :aria-label="`Part quantity for ${item.name}`" />
                  </span>
                </label>
                <p class="mt-1 text-right font-mono text-label-md font-semibold text-on-surface">{{ currency(lineTotal(item)) }}</p>
              </article>
            </div>
          </section>

          <section class="rounded-xl border border-primary/15 bg-primary-fixed/20 p-space-md" aria-labelledby="amendment-summary-title">
            <h2 id="amendment-summary-title" class="mb-space-sm text-label-lg font-semibold text-on-surface">Amendment summary</h2>
            <dl class="space-y-2 text-body-sm">
              <div class="flex justify-between gap-2"><dt class="text-secondary">Services subtotal</dt><dd class="font-mono font-semibold text-on-surface">{{ currency(servicesSubtotal) }}</dd></div>
              <div class="flex justify-between gap-2"><dt class="text-secondary">Parts subtotal</dt><dd class="font-mono font-semibold text-on-surface">{{ currency(partsSubtotal) }}</dd></div>
              <div class="flex justify-between gap-2 border-t border-primary/15 pt-2"><dt class="font-semibold text-on-surface">Total</dt><dd class="font-mono text-label-lg font-bold text-primary">{{ currency(amendmentTotal) }}</dd></div>
            </dl>
            <p class="mt-space-sm text-label-sm text-secondary">Displayed totals are estimates. The backend calculates the persisted amount.</p>
          </section>

          <p v-if="saveError" class="rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">{{ saveError }}</p>
          <div class="flex flex-col gap-space-sm">
            <button class="inline-flex h-10 items-center justify-center gap-1.5 rounded-lg bg-primary px-space-md text-label-md font-semibold text-on-primary transition-colors hover:bg-primary-container disabled:cursor-not-allowed disabled:opacity-50" type="button" :disabled="saving || !selectedCount || !validQuantities || !canManage" @click="saveAmendment">
              <span v-if="saving" class="material-symbols-outlined animate-spin text-[18px]">progress_activity</span>
              <span v-else class="material-symbols-outlined text-[18px]">save</span>
              {{ saving ? 'Saving...' : isEditing ? 'Save Changes' : 'Create Amendment' }}
            </button>
            <button class="h-9 rounded-lg px-space-md text-label-md font-semibold text-on-surface transition-colors hover:bg-surface-container" type="button" :disabled="saving" @click="router.push({ name: 'repair-orders' })">Return to Repair Orders</button>
          </div>
        </aside>
      </div>
    </template>
  </section>
</template>

<script setup>
import { computed, onBeforeUnmount, onMounted, ref, watch } from 'vue'
import { RouterLink, useRoute, useRouter } from 'vue-router'
import { createRepairOrderAmendment, getRepairOrderAmendment, updateRepairOrderAmendment } from '../api/repairOrderAmendments.js'
import { getParts } from '../api/parts.js'
import { getRepairOrderById } from '../api/repairOrders.js'
import { getServices, searchServices } from '../api/services.js'
import { toast } from '../composables/useToast.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'
import { formatCurrency as formatConfiguredCurrency } from '../utils/format.js'
import { normalizeRepairOrderAmendmentReason, RepairOrderAmendmentReason, repairOrderAmendmentReasonOptions } from '../enums/repairOrderAmendmentReason.js'

const route = useRoute()
const router = useRouter()
const { hasPermission } = useCurrentUser()
const canManage = computed(() => hasPermission(PERMISSIONS.RepairOrderAmendmentsManage))
const canViewAmendments = computed(() => hasPermission(PERMISSIONS.RepairOrderAmendmentsView))
const canViewRepairOrders = computed(() => hasPermission(PERMISSIONS.RepairOrdersView))
const canViewServices = computed(() => hasPermission(PERMISSIONS.ServicesView))
const canViewParts = computed(() => hasPermission(PERMISSIONS.PartsView))
const pageSize = 10
const loading = ref(true)
const pageError = ref('')
const saveError = ref('')
const saving = ref(false)
const activeTab = ref(canViewServices.value ? 'services' : 'parts')
const repairOrder = ref(null)
const amendment = ref(null)
const reason = ref(null)
const notes = ref('')
const selectedServices = ref([])
const selectedParts = ref([])
const services = ref([])
const parts = ref([])
const serviceSearch = ref('')
const partSearch = ref('')
const serviceLoading = ref(false)
const partLoading = ref(false)
const serviceError = ref('')
const partError = ref('')
const serviceCount = ref(0)
const partCount = ref(0)
const servicePage = ref(1)
const partPage = ref(1)
let serviceRequestVersion = 0
let partRequestVersion = 0
let serviceSearchTimer
let partSearchTimer

const isEditing = computed(() => Boolean(route.params.amendmentId))
const repairOrderId = computed(() => Number(route.params.repairOrderId || amendment.value?.repairOrderId))
const draftKey = computed(() => `motora:repair-order-amendment:${route.params.repairOrderId}`)
const catalogLoading = computed(() => activeTab.value === 'services' ? serviceLoading.value : partLoading.value)
const catalogError = computed(() => activeTab.value === 'services' ? serviceError.value : partError.value)
const catalogItems = computed(() => activeTab.value === 'services' ? services.value : parts.value)
const catalogPage = computed(() => activeTab.value === 'services' ? servicePage.value : partPage.value)
const catalogPages = computed(() => Math.max(1, Math.ceil((activeTab.value === 'services' ? serviceCount.value : partCount.value) / pageSize)))
const selectedCount = computed(() => selectedServices.value.length + selectedParts.value.length)
const servicesSubtotal = computed(() => selectedServices.value.reduce((sum, item) => sum + lineTotal(item), 0))
const partsSubtotal = computed(() => selectedParts.value.reduce((sum, item) => sum + lineTotal(item), 0))
const amendmentTotal = computed(() => servicesSubtotal.value + partsSubtotal.value)
const validQuantities = computed(() => [...selectedServices.value, ...selectedParts.value]
  .every((item) => Number.isInteger(Number(item.quantity)) && Number(item.quantity) > 0))

function field(record, key) {
  if (!record) return undefined
  const camelKey = key.charAt(0).toLowerCase() + key.slice(1)
  return record[key] ?? record[camelKey]
}

function recordsFrom(response) {
  if (Array.isArray(response)) return response
  const records = field(response, 'Data') ?? field(response, 'Items') ?? field(response, 'Results')
  if (!Array.isArray(records)) throw new Error('The server returned an unexpected catalog response.')
  return records
}

function countFrom(response, fallback) {
  const count = Number(field(response, 'TotalCount'))
  return Number.isInteger(count) && count >= 0 ? count : fallback
}

function normalizeOrderStatus(value) {
  const status = String(value ?? '').toLowerCase().replace(/[\s_-]/g, '')
  return { '1': 'Approval Pending', approvalpending: 'Approval Pending', '2': 'Accepted', accepted: 'Accepted', '3': 'Rejected', rejected: 'Rejected', '4': 'Cancelled', cancelled: 'Cancelled' }[status] || 'Unknown'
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

function normalizeCatalogItem(record, kind) {
  return kind === 'services'
    ? {
        id: Number(field(record, 'Id')),
        name: field(record, 'Name') || 'Service',
        price: Number(field(record, 'Price')) || 0,
        standardLaborHours: field(record, 'StandardLaborHours') == null ? null : Number(field(record, 'StandardLaborHours')),
      }
    : {
        id: Number(field(record, 'Id')),
        name: field(record, 'Name') || 'Part',
        sku: field(record, 'Sku') || '',
        category: field(record, 'CategoryName') || '',
        price: Number(field(record, 'SellingPrice')) || 0,
        quantityInStock: Number(field(record, 'QuantityInStock')) || 0,
        quantity: 1,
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

function currency(value) {
  return formatConfiguredCurrency(Number(value) || 0)
}

function hours(value) {
  return `${Number(value || 0).toFixed(2)}H`
}

function restoreReason(value, currentNotes = '') {
  const parsedReason = normalizeRepairOrderAmendmentReason(value)
  reason.value = parsedReason ?? (typeof value === 'string' && value.trim()
    ? RepairOrderAmendmentReason.Other
    : null)
  notes.value = currentNotes
  if (parsedReason == null && typeof value === 'string' && value.trim()) {
    notes.value = [`Previous reason: ${value.trim()}`, currentNotes].filter(Boolean).join('\n').slice(0, 1000)
  }
}

function lineTotal(item) {
  return Number(item.quantity || 0) * Number(item.price || 0)
}

async function loadPage() {
  loading.value = true
  pageError.value = ''
  try {
    if (!canManage.value) throw new Error('You do not have permission to manage repair order amendments.')
    const id = Number(route.params.repairOrderId)
    if (!Number.isInteger(id) || id <= 0) throw new Error('The repair order ID is invalid.')

    if (isEditing.value) {
      if (!canViewAmendments.value) throw new Error('You do not have permission to view this amendment.')
      amendment.value = await getRepairOrderAmendment(route.params.amendmentId)
      if (Number(field(amendment.value, 'RepairOrderId')) !== id) throw new Error('This amendment does not belong to the selected repair order.')
      if (normalizeOrderStatus(field(amendment.value, 'Status')) !== 'Approval Pending') {
        throw new Error('Only pending amendments can be edited.')
      }
      restoreReason(field(amendment.value, 'Reason'), field(amendment.value, 'Notes') || '')
      selectedServices.value = (field(amendment.value, 'Services') || []).map((item) => ({
        id: Number(field(item, 'ServiceId')),
        name: field(item, 'ServiceName') || 'Service',
        quantity: Number(field(item, 'Quantity')) || 1,
        price: Number(field(item, 'UnitPrice')) || 0,
        standardLaborHours: null,
      }))
      selectedParts.value = (field(amendment.value, 'Parts') || []).map((item) => ({
        id: Number(field(item, 'PartId')),
        name: field(item, 'PartName') || 'Part',
        sku: '',
        quantity: Number(field(item, 'Quantity')) || 1,
        price: Number(field(item, 'UnitPrice')) || 0,
      }))
    } else {
      const savedDraft = sessionStorage.getItem(draftKey.value)
      if (!savedDraft) {
        await router.replace({ name: 'repair-order-amendment-create', params: { repairOrderId: id } })
        return
      }
      const draft = JSON.parse(savedDraft)
      restoreReason(draft.reason, typeof draft.notes === 'string' ? draft.notes : '')
    }

    const navigationOrder = window.history.state?.repairOrder
    let orderRecord
    if (Number(navigationOrder?.id) === id) {
      orderRecord = navigationOrder
    } else if (canViewRepairOrders.value) {
      orderRecord = await getRepairOrderById(id)
    } else {
      throw new Error('You do not have permission to view this repair order.')
    }
    if (!orderRecord) throw new Error('Repair order not found.')
    repairOrder.value = orderRecord.number ? orderRecord : normalizeRepairOrder(orderRecord)
    if (repairOrder.value.status !== 'Accepted') throw new Error('The amendment is no longer editable because the repair order is not accepted.')
    await Promise.all([loadServices(1), loadParts(1)])
  } catch (requestError) {
    pageError.value = `Unable to load amendment items: ${errorMessage(requestError)}`
  } finally {
    loading.value = false
  }
}

async function loadServices(targetPage = servicePage.value) {
  if (!canViewServices.value) {
    serviceRequestVersion += 1
    services.value = []
    serviceCount.value = 0
    serviceLoading.value = false
    serviceError.value = 'You do not have permission to view services.'
    return
  }
  const version = ++serviceRequestVersion
  serviceLoading.value = true
  serviceError.value = ''
  try {
    const term = serviceSearch.value.trim()
    const params = { Page: targetPage, PageSize: pageSize, IsActive: true }
    if (term) params.SearchTerm = term
    const response = term ? await searchServices(params) : await getServices(params)
    if (version !== serviceRequestVersion) return
    const rows = recordsFrom(response).filter((record) => field(record, 'IsActive') !== false)
      .map((record) => normalizeCatalogItem(record, 'services'))
      .filter((record) => Number.isInteger(record.id) && record.id > 0)
    services.value = rows
    serviceCount.value = countFrom(response, rows.length)
    servicePage.value = targetPage
  } catch (requestError) {
    if (version === serviceRequestVersion) serviceError.value = `Unable to load services: ${errorMessage(requestError)}`
  } finally {
    if (version === serviceRequestVersion) serviceLoading.value = false
  }
}

async function loadParts(targetPage = partPage.value) {
  if (!canViewParts.value) {
    partRequestVersion += 1
    parts.value = []
    partCount.value = 0
    partLoading.value = false
    partError.value = 'You do not have permission to view parts.'
    return
  }
  const version = ++partRequestVersion
  partLoading.value = true
  partError.value = ''
  try {
    const response = await getParts({
      PageNumber: targetPage,
      PageSize: pageSize,
      SearchTerm: partSearch.value.trim() || undefined,
      IncludeInactive: false,
    })
    if (version !== partRequestVersion) return
    const rows = recordsFrom(response).filter((record) => field(record, 'IsActive') !== false)
      .map((record) => normalizeCatalogItem(record, 'parts'))
      .filter((record) => Number.isInteger(record.id) && record.id > 0)
    parts.value = rows
    partCount.value = countFrom(response, rows.length)
    partPage.value = targetPage
  } catch (requestError) {
    if (version === partRequestVersion) partError.value = `Unable to load parts: ${errorMessage(requestError)}`
  } finally {
    if (version === partRequestVersion) partLoading.value = false
  }
}

function loadActiveCatalog() {
  if (activeTab.value === 'services') return loadServices(servicePage.value)
  return loadParts(partPage.value)
}

function changeCatalogPage(targetPage) {
  if (activeTab.value === 'services') loadServices(targetPage)
  else loadParts(targetPage)
}

function isSelected(id) {
  const items = activeTab.value === 'services' ? selectedServices.value : selectedParts.value
  return items.some((item) => item.id === id)
}

function validQuantity(value) {
  return Number.isInteger(Number(value)) && Number(value) > 0
}

function addItem(item) {
  if (activeTab.value === 'services') {
    if (selectedServices.value.some((selected) => selected.id === item.id)) return
    selectedServices.value.push({ ...item, quantity: 1 })
  } else {
    if (selectedParts.value.some((selected) => selected.id === item.id)) return
    if (!validQuantity(item.quantity)) return
    selectedParts.value.push({ ...item, quantity: Number(item.quantity) })
  }
}

function removeItem(kind, id) {
  if (kind === 'services') selectedServices.value = selectedServices.value.filter((item) => item.id !== id)
  else selectedParts.value = selectedParts.value.filter((item) => item.id !== id)
}

async function saveAmendment() {
  if (!canManage.value) {
    saveError.value = 'You do not have permission to manage repair order amendments.'
    return
  }
  saveError.value = ''
  const selectedReason = normalizeRepairOrderAmendmentReason(reason.value)
  if (selectedReason == null) {
    saveError.value = 'Select a reason for the amendment.'
    return
  }
  if (!selectedCount.value) {
    saveError.value = 'Add at least one service or part.'
    return
  }
  if (!validQuantities.value) {
    saveError.value = 'All quantities must be positive whole numbers.'
    return
  }
  saving.value = true
  let creationSucceeded = false
  try {
    const items = {
      Reason: selectedReason,
      Notes: notes.value.trim() || null,
      Services: selectedServices.value.map((item) => ({
        ServiceId: item.id,
        Quantity: Number(item.quantity),
      })),
      Parts: selectedParts.value.map((item) => ({
        PartId: item.id,
        Quantity: Number(item.quantity),
      })),
    }
    if (isEditing.value) {
      await updateRepairOrderAmendment(route.params.amendmentId, items)
      toast.success('Repair order amendment updated.')
      await router.push({
        name: 'repair-order-amendment-details',
        params: { id: route.params.amendmentId },
      })
      return
    }

    const created = await createRepairOrderAmendment({ RepairOrderId: repairOrderId.value, ...items })
    creationSucceeded = true
    toast.success('Repair order amendment created.')
    sessionStorage.removeItem(draftKey.value)
    const createdId = Number(field(created, 'Id') ?? field(created, 'AmendmentId'))
    if (Number.isInteger(createdId) && createdId > 0) {
      await router.push({
        name: 'repair-order-amendment-details',
        params: { id: createdId },
      })
    } else {
      await router.push({
        name: 'repair-order-amendments',
        params: { repairOrderId: repairOrderId.value },
      })
    }
  } catch (requestError) {
    saveError.value = creationSucceeded
      ? `Amendment created, but a follow-up operation failed: ${errorMessage(requestError)}`
      : `Unable to save amendment: ${errorMessage(requestError)}`
  } finally {
    saving.value = false
  }
}

watch(serviceSearch, () => {
  clearTimeout(serviceSearchTimer)
  serviceSearchTimer = setTimeout(() => loadServices(1), 250)
})
watch(partSearch, () => {
  clearTimeout(partSearchTimer)
  partSearchTimer = setTimeout(() => loadParts(1), 250)
})
onMounted(loadPage)
onBeforeUnmount(() => {
  clearTimeout(serviceSearchTimer)
  clearTimeout(partSearchTimer)
  serviceRequestVersion += 1
  partRequestVersion += 1
})
</script>
