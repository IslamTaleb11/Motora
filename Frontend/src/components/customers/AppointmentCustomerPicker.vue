<template>
  <div class="space-y-space-sm">
    <div class="relative">
      <span class="material-symbols-outlined absolute left-2.5 top-1/2 -translate-y-1/2 text-headline-sm text-secondary">search</span>
      <input v-model="search" class="h-9 w-full rounded-lg bg-surface-container-low pl-9 pr-3 text-body-sm text-on-surface placeholder:text-secondary focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20 disabled:cursor-not-allowed disabled:opacity-60" type="search" placeholder="Search by name, phone, or customer code..." aria-label="Search customers" :disabled="disabled" />
    </div>

    <div class="overflow-hidden rounded-lg border border-outline-variant/30" :class="{ 'opacity-60': disabled }">
      <div v-if="loading" class="flex items-center justify-center gap-2 px-3 py-8 text-body-sm text-secondary">
        <span class="material-symbols-outlined animate-spin text-headline-md text-primary">progress_activity</span>Loading customers...
      </div>
      <div v-else-if="loadError" class="flex flex-col items-center gap-2 px-3 py-6 text-center">
        <p class="text-body-sm text-error">{{ loadError }}</p>
        <button class="rounded-lg bg-surface-container-low px-3 py-1.5 text-label-md text-on-surface hover:bg-surface-container" type="button" @click="loadCustomers">Retry</button>
      </div>
      <ScrollableTable v-else scroll-class="max-h-64 overflow-y-auto" role="region" aria-label="Customer results; scroll horizontally to see all columns" tabindex="0">
        <table class="w-full min-w-[360px] border-collapse text-left">
          <thead class="sticky top-0 bg-surface-container-low text-label-sm uppercase tracking-wider text-secondary">
            <tr>
              <th class="px-2.5 py-2 font-semibold">Customer</th>
              <th class="px-2.5 py-2 font-semibold">Phone</th>
              <th class="px-2.5 py-2 text-right font-semibold">Select</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="customer in customers" :key="customer.id" class="border-t border-outline-variant/20 transition-colors hover:bg-surface-container-low/60" :class="{ 'bg-primary/5': isSelected(customer) }">
              <td class="px-2.5 py-2">
                <span class="block text-body-sm font-semibold text-on-surface">{{ customer.name }}</span>
                <span class="font-mono text-label-sm text-secondary">{{ customer.code }}</span>
              </td>
              <td class="px-2.5 py-2 text-body-sm text-secondary">{{ customer.phone }}</td>
              <td class="px-2.5 py-2 text-right">
                <button class="rounded-lg px-2 py-1 text-label-sm font-semibold transition-colors disabled:cursor-not-allowed disabled:opacity-50" :class="isSelected(customer) ? 'bg-primary text-on-primary' : 'bg-surface-container-low text-primary hover:bg-surface-container'" type="button" :disabled="disabled" @click="selectCustomer(customer)">{{ isSelected(customer) ? 'Selected' : 'Select' }}</button>
              </td>
            </tr>
            <tr v-if="!customers.length">
              <td colspan="3" class="px-3 py-8 text-center text-body-sm text-secondary">No customers found. Try another search.</td>
            </tr>
          </tbody>
        </table>
      </ScrollableTable>
      <div class="flex items-center justify-between border-t border-outline-variant/20 bg-surface-container-lowest px-2.5 py-2 text-label-sm text-secondary">
        <span>Page {{ currentPage }}{{ totalCountKnown ? ` of ${totalPages}` : '' }}</span>
        <div class="flex gap-2">
          <button v-if="totalCountKnown" class="rounded px-2 py-1 text-label-sm text-on-surface hover:bg-surface-container-low disabled:opacity-40" type="button" aria-label="First customer page" :disabled="currentPage <= 1 || loading || disabled" @click="goToPage(1)"><span class="material-symbols-outlined text-[16px]">first_page</span></button>
          <button class="rounded px-2 py-1 text-label-sm text-on-surface hover:bg-surface-container-low disabled:opacity-40" type="button" :disabled="currentPage <= 1 || loading || disabled" @click="goToPage(currentPage - 1)">Previous</button>
          <button class="rounded px-2 py-1 text-label-sm text-on-surface hover:bg-surface-container-low disabled:opacity-40" type="button" :disabled="!hasNextPage || loading || disabled" @click="goToPage(currentPage + 1)">Next</button>
          <button v-if="totalCountKnown" class="rounded px-2 py-1 text-label-sm text-on-surface hover:bg-surface-container-low disabled:opacity-40" type="button" aria-label="Last customer page" :disabled="currentPage >= totalPages || loading || disabled" @click="goToPage(totalPages)"><span class="material-symbols-outlined text-[16px]">last_page</span></button>
        </div>
      </div>
    </div>

    <p v-if="modelValue" class="rounded-lg bg-tertiary-fixed/25 px-2.5 py-2 text-body-sm text-on-tertiary-fixed-variant">
      Selected: <strong>{{ modelValue.name }}</strong><span v-if="modelValue.phone"> · {{ modelValue.phone }}</span>
    </p>
  </div>
</template>

<script setup>
import { computed, onBeforeUnmount, onMounted, ref, watch } from 'vue'
import http from '../../api/http.js'
import { toErrorMessage } from '../../api/auth.js'

const props = defineProps({
  modelValue: { type: Object, default: null },
  initialSearch: { type: String, default: '' },
  initialSelectionName: { type: String, default: '' },
  disabled: { type: Boolean, default: false },
})
const emit = defineEmits(['update:modelValue'])

const search = ref(props.initialSearch)
const currentPage = ref(1)
const pageSize = 5
const customers = ref([])
const totalCount = ref(0)
const totalCountKnown = ref(false)
const hasNextPage = ref(false)
const loading = ref(false)
const loadError = ref('')
let requestId = 0
let searchTimer = null

const totalPages = computed(() => Math.max(1, Math.ceil(totalCount.value / pageSize)))

function unwrapPayload(data) {
  let payload = data
  for (let depth = 0; depth < 3 && payload && !Array.isArray(payload); depth += 1) {
    const nested = payload.Data ?? payload.data
    if (!nested || typeof nested !== 'object') break
    payload = nested
  }
  return payload
}

function findRecords(payload) {
  if (Array.isArray(payload)) return payload
  for (const key of ['items', 'Items', 'customers', 'Customers', 'records', 'Records', 'results', 'Results']) {
    if (Array.isArray(payload?.[key])) return payload[key]
  }
  return null
}

function valueFrom(record, keys, fallback = null) {
  for (const key of keys) {
    if (record?.[key] !== null && record?.[key] !== undefined && record[key] !== '') return record[key]
  }
  return fallback
}

function normalizeCustomer(record, index) {
  const firstName = valueFrom(record, ['firstName', 'FirstName'], '')
  const lastName = valueFrom(record, ['lastName', 'LastName'], '')
  return {
    id: valueFrom(record, ['id', 'Id', 'customerId', 'CustomerId'], index),
    name: valueFrom(record, ['name', 'fullName', 'FullName', 'customerName', 'CustomerName'], `${firstName} ${lastName}`.trim() || 'Unnamed customer'),
    code: valueFrom(record, ['code', 'customerCode', 'CustomerCode'], ''),
    phone: valueFrom(record, ['phone', 'Phone', 'phoneNumber', 'PhoneNumber'], '—'),
    vehicleCount: Number(valueFrom(record, ['vehicles', 'Vehicles', 'vehicleCount', 'VehicleCount', 'vehiclesCount', 'VehiclesCount'], 0)) || 0,
  }
}

function isSelected(customer) {
  return props.modelValue && String(props.modelValue.id) === String(customer.id)
}

function selectCustomer(customer) {
  if (props.disabled) return
  emit('update:modelValue', isSelected(customer) ? null : customer)
}

function goToPage(page) {
  const target = Math.trunc(Number(page))
  if (!Number.isFinite(target) || target < 1 || loading.value) return
  if (totalCountKnown.value && target > totalPages.value) return
  if (!totalCountKnown.value && target > currentPage.value + Number(hasNextPage.value)) return
  currentPage.value = target
}

async function loadCustomers() {
  const currentRequest = ++requestId
  loading.value = true
  loadError.value = ''
  try {
    const searchTerm = search.value.trim()
    const params = { page: currentPage.value, pageSize, filter: 0, sort: 0 }
    if (searchTerm) params.searchTerm = searchTerm
    const response = await http.get(searchTerm ? '/customers/search' : '/customers', { params })
    const payload = unwrapPayload(response.data)
    const records = findRecords(payload)
    if (!records) throw new Error('The customers response was not a list.')
    if (currentRequest !== requestId) return
    customers.value = records.map(normalizeCustomer)
    const total = valueFrom(payload, ['totalCount', 'TotalCount', 'totalItems', 'TotalItems', 'totalRecords', 'TotalRecords', 'total', 'Total'])
      ?? valueFrom(response.data, ['totalCount', 'TotalCount', 'totalItems', 'TotalItems', 'totalRecords', 'TotalRecords', 'total', 'Total'])
    const parsedTotal = Number(total)
    totalCountKnown.value = total !== null && Number.isFinite(parsedTotal) && parsedTotal >= 0
    totalCount.value = totalCountKnown.value ? Math.trunc(parsedTotal) : (currentPage.value - 1) * pageSize + records.length
    const pages = valueFrom(payload, ['totalPages', 'TotalPages', 'pageCount', 'PageCount'])
      ?? valueFrom(response.data, ['totalPages', 'TotalPages', 'pageCount', 'PageCount'])
    hasNextPage.value = pages !== null && Number.isFinite(Number(pages))
      ? currentPage.value < Number(pages)
      : totalCountKnown.value
        ? currentPage.value * pageSize < totalCount.value
        : records.length === pageSize
    if (props.initialSelectionName && !props.modelValue) {
      const match = customers.value.find((customer) => customer.name.trim().toLowerCase() === props.initialSelectionName.trim().toLowerCase())
      if (match) emit('update:modelValue', match)
    }
  } catch (error) {
    if (currentRequest === requestId) {
      customers.value = []
      hasNextPage.value = false
      loadError.value = toErrorMessage(error, 'Unable to load customers.')
    }
  } finally {
    if (currentRequest === requestId) loading.value = false
  }
}

watch(search, () => {
  currentPage.value = 1
  if (searchTimer) clearTimeout(searchTimer)
  searchTimer = setTimeout(loadCustomers, 300)
})
watch(currentPage, loadCustomers)
onMounted(loadCustomers)
onBeforeUnmount(() => {
  if (searchTimer) clearTimeout(searchTimer)
  requestId += 1
})
</script>
