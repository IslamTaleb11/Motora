<template>
  <div class="space-y-space-sm">
    <div class="flex flex-col gap-space-sm sm:flex-row sm:items-center sm:justify-between">
      <p class="text-body-sm text-secondary">Search and select customers to associate with this vehicle.</p>
      <div class="inline-flex self-start rounded-lg bg-surface-container-low p-0.5" role="group" aria-label="Filter customers by status">
        <button v-for="tab in statusTabs" :key="tab.value" class="rounded px-space-sm py-1 text-label-sm transition-colors" :class="statusFilter === tab.value ? 'bg-surface-container-lowest font-semibold text-on-surface shadow-sm' : 'text-secondary hover:text-on-surface'" type="button" @click="setStatus(tab.value)">{{ tab.label }} ({{ formatCount(displayedCounts[tab.value]) }})</button>
      </div>
    </div>
    <p v-if="countsError" class="text-label-sm text-error">{{ countsError }}</p>

    <div class="relative">
      <span class="material-symbols-outlined absolute left-2.5 top-1/2 -translate-y-1/2 text-headline-sm text-secondary">search</span>
      <input v-model="search" class="h-9 w-full rounded-lg bg-surface-container-low pl-9 pr-3 text-body-sm text-on-surface placeholder:text-secondary focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" type="search" placeholder="Search by name, phone, or customer code..." aria-label="Search customers" />
    </div>

    <div class="overflow-hidden rounded-lg border border-outline-variant/30">
      <div v-if="loading" class="flex items-center justify-center gap-2 px-3 py-8 text-body-sm text-secondary"><span class="material-symbols-outlined animate-spin text-headline-md text-primary">progress_activity</span>Loading customers...</div>
      <div v-else-if="loadError" class="flex flex-col items-center gap-2 px-3 py-6 text-center">
        <p class="text-body-sm text-error">{{ loadError }}</p>
        <button class="rounded-lg bg-surface-container-low px-3 py-1.5 text-label-md text-on-surface hover:bg-surface-container" type="button" @click="loadCustomers">Retry</button>
      </div>
      <ScrollableTable v-else scroll-class="max-h-64 overflow-y-auto" role="region" aria-label="Customer results; scroll horizontally to see all columns" tabindex="0">
        <table class="w-full min-w-[440px] border-collapse text-left">
          <thead class="sticky top-0 bg-surface-container-low text-label-sm uppercase tracking-wider text-secondary">
            <tr><th class="px-2.5 py-2 font-semibold">Customer</th><th class="px-2.5 py-2 font-semibold">Phone</th><th class="px-2.5 py-2 font-semibold">Vehicles</th><th class="px-2.5 py-2 font-semibold">Status</th><th class="px-2.5 py-2 text-right font-semibold">Select</th></tr>
          </thead>
          <tbody>
            <tr v-for="customer in customers" :key="customer.id" class="border-t border-outline-variant/20 transition-colors hover:bg-surface-container-low/60" :class="{ 'bg-primary/5': isSelected(customer) }">
              <td class="px-2.5 py-2">
                <span class="block text-body-sm font-semibold text-on-surface">{{ customer.name }}</span>
                <span class="font-mono text-label-sm text-secondary">{{ customer.code }}</span>
              </td>
              <td class="px-2.5 py-2 text-body-sm text-secondary">{{ customer.phone }}</td>
              <td class="px-2.5 py-2 text-body-sm">{{ customer.vehicles }}</td>
              <td class="px-2.5 py-2"><span class="inline-flex items-center gap-1 rounded px-1.5 py-0.5 text-label-sm font-semibold" :class="customer.active ? 'bg-tertiary-fixed/30 text-on-tertiary-fixed-variant' : 'bg-surface-container text-secondary'"><span class="h-1.5 w-1.5 rounded-full" :class="customer.active ? 'bg-tertiary' : 'bg-outline'"></span>{{ customer.active ? 'Active' : 'Inactive' }}</span></td>
              <td class="px-2.5 py-2 text-right">
                <button class="rounded-lg px-2 py-1 text-label-sm font-semibold transition-colors disabled:cursor-not-allowed disabled:opacity-50" :class="isSelected(customer) ? 'bg-primary text-on-primary' : 'bg-surface-container-low text-primary hover:bg-surface-container'" :disabled="isUnavailable(customer)" type="button" @click="toggleCustomer(customer)">{{ isUnavailable(customer) ? 'Already linked' : isSelected(customer) ? 'Selected' : 'Select' }}</button>
              </td>
            </tr>
            <tr v-if="!customers.length"><td colspan="5" class="px-3 py-8 text-center text-body-sm text-secondary">No customers found. Try another search or status filter.</td></tr>
          </tbody>
        </table>
      </ScrollableTable>

      <div class="flex flex-col gap-2 border-t border-outline-variant/20 bg-surface-container-lowest px-2.5 py-2 text-label-sm text-secondary sm:flex-row sm:items-center sm:justify-between">
        <div>
          <span>Showing <strong class="font-medium text-on-surface">{{ pageStart }}-{{ pageEnd }}</strong> of <strong class="font-medium text-on-surface">{{ totalCountLabel }}</strong></span>
          <span class="ml-1.5 text-secondary">{{ loading ? '(Loading records...)' : `(${remainingCount.toLocaleString()} ${remainingCount === 1 ? 'record' : 'records'} left)` }}</span>
        </div>
        <div class="flex w-full flex-col items-end gap-2">
          <div class="flex flex-wrap items-center justify-end gap-1">
            <button class="flex h-7 w-7 items-center justify-center rounded text-label-sm text-on-surface hover:bg-surface-container-low disabled:opacity-40" :disabled="currentPage <= 1 || loading" aria-label="First customer page" title="First page" type="button" @click="goToPage(1)"><span class="material-symbols-outlined text-headline-sm">first_page</span></button>
            <button class="flex h-7 w-7 items-center justify-center rounded hover:bg-surface-container-low disabled:opacity-40" :disabled="currentPage <= 1 || loading" aria-label="Previous customer page" type="button" @click="goToPage(currentPage - 1)"><span class="material-symbols-outlined text-headline-sm">chevron_left</span></button>
            <template v-for="item in pageNumbers" :key="item">
              <span v-if="typeof item === 'string'" class="px-1 text-secondary">...</span>
              <button v-else class="h-7 min-w-7 rounded px-1 text-label-sm transition-colors" :class="item === currentPage ? 'bg-primary font-semibold text-on-primary' : 'text-on-surface hover:bg-surface-container-low'" :aria-label="`Customer page ${item}`" :aria-current="item === currentPage ? 'page' : undefined" :disabled="loading" type="button" @click="goToPage(item)">{{ item }}</button>
            </template>
            <button class="flex h-7 w-7 items-center justify-center rounded hover:bg-surface-container-low disabled:opacity-40" :disabled="!hasNextPage || loading" aria-label="Next customer page" type="button" @click="goToPage(currentPage + 1)"><span class="material-symbols-outlined text-headline-sm">chevron_right</span></button>
            <button class="flex h-7 w-7 items-center justify-center rounded text-label-sm text-on-surface hover:bg-surface-container-low disabled:opacity-40" :disabled="!totalCountKnown || currentPage >= totalPages || loading" aria-label="Last customer page" title="Last page" type="button" @click="goToPage(totalPages)"><span class="material-symbols-outlined text-headline-sm">last_page</span></button>
          </div>
          <div class="flex items-center justify-end gap-2">
            <label class="flex items-center gap-1.5 whitespace-nowrap text-label-sm text-secondary">
              <span>Go to page</span>
              <input v-model="pageInput" class="h-8 w-14 rounded-lg border border-outline-variant/40 bg-surface-container-low px-2 text-center text-body-sm text-on-surface focus:border-primary focus:outline-none focus:ring-1 focus:ring-primary" type="number" min="1" :max="totalCountKnown ? totalPages : undefined" aria-label="Jump to customer page" @keyup.enter="jumpToPage" />
            </label>
            <button class="h-8 rounded-lg bg-primary px-3 text-label-md font-medium text-on-primary transition-colors hover:bg-primary-container disabled:cursor-not-allowed disabled:opacity-40" :disabled="loading || (!totalCountKnown && !hasNextPage)" type="button" @click="jumpToPage">Go</button>
          </div>
        </div>
      </div>
    </div>

    <div v-if="selectedCustomers.length" class="rounded-lg bg-tertiary-fixed/25 p-2.5 text-body-sm text-on-tertiary-fixed-variant">
      <p class="mb-2 flex items-center gap-1.5 font-semibold"><span class="material-symbols-outlined text-headline-sm">check_circle</span>{{ selectedCustomers.length }} {{ selectedCustomers.length === 1 ? 'customer' : 'customers' }} selected</p>
      <ul class="flex flex-wrap gap-1.5">
        <li v-for="customer in selectedCustomers" :key="selectionKey(customer)" class="inline-flex max-w-full items-center gap-1 rounded-full bg-surface-container-lowest px-2 py-1 text-label-sm text-on-surface">
          <span class="truncate">{{ customer.name }}</span>
          <span v-if="customer.code" class="font-mono text-secondary">{{ customer.code }}</span>
          <button class="ml-0.5 flex h-5 w-5 shrink-0 items-center justify-center rounded-full text-secondary hover:bg-error-container hover:text-error" type="button" :aria-label="`Remove ${customer.name}`" @click="removeCustomer(customer)"><span class="material-symbols-outlined text-[14px]">close</span></button>
        </li>
      </ul>
    </div>
    <p v-else class="text-label-sm text-error">Select at least one customer to continue.</p>
  </div>
</template>

<script setup>
import { computed, onBeforeUnmount, onMounted, ref, watch } from 'vue'
import http from '../../api/http.js'
import { toErrorMessage } from '../../api/auth.js'

const props = defineProps({
  modelValue: { type: Array, default: () => [] },
  excludeIds: { type: Array, default: () => [] },
})
const emit = defineEmits(['update:modelValue'])
const search = ref('')
const statusFilter = ref('all')
const currentPage = ref(1)
const pageInput = ref('1')
const pageSize = 5
const customers = ref([])
const totalCount = ref(0)
const totalCountKnown = ref(false)
const hasNextPage = ref(false)
const counts = ref({ all: null, active: null, inactive: null })
const searchCounts = ref(null)
const loading = ref(false)
const loadError = ref('')
const countsError = ref('')
let requestId = 0
let searchTimer = null

const selectedCustomers = computed(() => Array.isArray(props.modelValue) ? props.modelValue : [])
const displayedCounts = computed(() => search.value.trim() && searchCounts.value ? searchCounts.value : counts.value)
const statusTabs = [
  { value: 'all' },
  { value: 'active' },
  { value: 'inactive' },
]
const totalPages = computed(() => totalCountKnown.value
  ? Math.max(1, Math.ceil(totalCount.value / pageSize))
  : Math.max(currentPage.value, currentPage.value + Number(hasNextPage.value)))
const pageStart = computed(() => customers.value.length ? (currentPage.value - 1) * pageSize + 1 : 0)
const pageEnd = computed(() => customers.value.length ? pageStart.value + customers.value.length - 1 : 0)
const totalCountLabel = computed(() => totalCountKnown.value ? totalCount.value.toLocaleString() : hasNextPage.value ? `${totalCount.value.toLocaleString()}+` : totalCount.value.toLocaleString())
const remainingCount = computed(() => totalCountKnown.value ? Math.max(0, totalCount.value - pageEnd.value) : hasNextPage.value ? pageSize : 0)
const pageNumbers = computed(() => {
  if (!totalCountKnown.value) return [currentPage.value]
  if (totalPages.value <= 5) return Array.from({ length: totalPages.value }, (_, index) => index + 1)
  const pages = new Set([1, totalPages.value, currentPage.value, currentPage.value - 1, currentPage.value + 1])
  const ordered = [...pages].filter((page) => page >= 1 && page <= totalPages.value).sort((a, b) => a - b)
  const result = []
  ordered.forEach((page, index) => {
    if (index && page - ordered[index - 1] > 1) result.push(`ellipsis-${page}`)
    result.push(page)
  })
  return result
})

function unwrapPayload(responseData) {
  let payload = responseData
  const envelopes = [responseData]
  for (let level = 0; level < 3 && payload && !Array.isArray(payload); level += 1) {
    const nested = payload.Data ?? payload.data
    if (!nested || typeof nested !== 'object') break
    payload = nested
    envelopes.push(payload)
  }
  return { payload, envelopes }
}

function findRecords(payload) {
  if (Array.isArray(payload)) return payload
  for (const key of ['items', 'Items', 'customers', 'Customers', 'records', 'Records', 'results', 'Results']) {
    if (Array.isArray(payload?.[key])) return payload[key]
  }
  return null
}

function findValue(records, keys) {
  for (const record of records) {
    for (const key of keys) {
      if (record?.[key] !== null && record?.[key] !== undefined && record?.[key] !== '') return record[key]
    }
  }
  return undefined
}

function parseCount(value) {
  if (value === null || value === undefined || value === '') return null
  const count = Number(value)
  return Number.isFinite(count) ? Math.max(0, Math.trunc(count)) : null
}

function formatCount(value) {
  return value === null || value === undefined ? '—' : value.toLocaleString()
}

function normalizeCustomer(customer, index) {
  const firstName = customer.firstName ?? customer.FirstName ?? ''
  const lastName = customer.lastName ?? customer.LastName ?? ''
  const fallbackName = `${firstName} ${lastName}`.trim()
  const name = customer.name ?? customer.fullName ?? customer.FullName ?? (fallbackName || 'Unnamed customer')
  const statusActive = customer.status?.toLowerCase() === 'active'
  const active = customer.active ?? customer.isActive ?? customer.IsActive ?? statusActive
  return {
    id: Number(customer.id ?? customer.Id ?? customer.customerId ?? customer.CustomerId ?? index),
    name,
    code: customer.code ?? customer.customerCode ?? customer.CustomerCode ?? `CUS-${String(index + 1).padStart(6, '0')}`,
    phone: customer.phone ?? customer.Phone ?? customer.phoneNumber ?? customer.PhoneNumber ?? '—',
    vehicles: Number(customer.vehicles ?? customer.vehicleCount ?? customer.VehicleCount ?? customer.vehiclesCount ?? 0) || 0,
    active: Boolean(active),
  }
}

function selectionKey(customer) {
  return customer.code || (customer.id !== null && customer.id !== undefined
    ? `id-${customer.id}`
    : `name-${customer.name.trim().toLowerCase()}`)
}

function sameCustomerSelection(first, second) {
  if (first.id !== null && first.id !== undefined && second.id !== null && second.id !== undefined) {
    return String(first.id) === String(second.id)
  }
  return first.name.trim().toLowerCase() === second.name.trim().toLowerCase()
}

function isSelected(customer) {
  return selectedCustomers.value.some((selected) => sameCustomerSelection(selected, customer))
}

function isUnavailable(customer) {
  return props.excludeIds.some((id) => String(id) === String(customer.id))
}

function toggleCustomer(customer) {
  if (isUnavailable(customer)) return
  const next = isSelected(customer)
    ? selectedCustomers.value.filter((selected) => !sameCustomerSelection(selected, customer))
    : [...selectedCustomers.value, customer]
  emit('update:modelValue', next)
}

function removeCustomer(customer) {
  emit('update:modelValue', selectedCustomers.value.filter((selected) => !sameCustomerSelection(selected, customer)))
}

function goToPage(page) {
  const targetPage = Math.trunc(Number(page))
  if (!Number.isFinite(targetPage) || targetPage < 1 || loading.value) return
  if (totalCountKnown.value && targetPage > totalPages.value) return
  if (!totalCountKnown.value && targetPage > currentPage.value + Number(hasNextPage.value)) return
  currentPage.value = targetPage
}

function jumpToPage() {
  const requestedPage = Math.trunc(Number(pageInput.value))
  if (!Number.isFinite(requestedPage) || requestedPage < 1) {
    pageInput.value = String(currentPage.value)
    return
  }
  if (totalCountKnown.value) {
    goToPage(Math.min(requestedPage, totalPages.value))
    return
  }
  goToPage(requestedPage)
}

async function loadCustomers() {
  const currentRequest = ++requestId
  loading.value = true
  loadError.value = ''
  try {
    const searchTerm = search.value.trim()
    const params = {
      page: currentPage.value,
      pageSize,
      filter: statusFilter.value === 'active' ? 1 : statusFilter.value === 'inactive' ? 2 : 0,
      sort: 0,
    }
    if (searchTerm) params.searchTerm = searchTerm
    const response = await http.get(searchTerm ? '/customers/search' : '/customers', { params })
    const { payload, envelopes } = unwrapPayload(response.data)
    const records = findRecords(payload)
    if (!records) throw new Error('The customers response was not a list.')
    if (currentRequest !== requestId) return
    customers.value = records.map(normalizeCustomer)
    const resolvedSelections = selectedCustomers.value.map((selected) => {
      if (selected.id !== null && selected.id !== undefined) return selected
      return customers.value.find((customer) => sameCustomerSelection(selected, customer)) ?? selected
    })
    if (resolvedSelections.some((customer, index) => customer !== selectedCustomers.value[index])) {
      emit('update:modelValue', resolvedSelections)
    }
    const metadataRecords = envelopes
    const countValue = findValue(metadataRecords, ['totalCount', 'TotalCount', 'totalItems', 'TotalItems', 'totalRecords', 'TotalRecords', 'total', 'Total'])
    const parsedCount = parseCount(countValue)
    const activeCount = parseCount(findValue(metadataRecords, ['activeCount', 'ActiveCount', 'activeCustomersCount', 'ActiveCustomersCount']))
    const inactiveCount = parseCount(findValue(metadataRecords, ['inactiveCount', 'InactiveCount', 'inactiveCustomersCount', 'InactiveCustomersCount']))
    if (searchTerm) {
      searchCounts.value = {
        all: parsedCount,
        active: activeCount,
        inactive: inactiveCount,
      }
    } else {
      searchCounts.value = null
    }
    const statusCount = counts.value[statusFilter.value]
    totalCountKnown.value = parsedCount !== null || (!searchTerm && statusCount !== null)
    const totalPagesValue = Number(findValue(metadataRecords, ['totalPages', 'TotalPages', 'pageCount', 'PageCount']))
    if (parsedCount !== null) {
      totalCount.value = parsedCount
      hasNextPage.value = currentPage.value < Math.ceil(totalCount.value / pageSize)
    } else if (Number.isFinite(totalPagesValue) && totalPagesValue > 0) {
      totalCount.value = Math.max(0, Math.trunc(totalPagesValue)) * pageSize
      totalCountKnown.value = true
      hasNextPage.value = currentPage.value < totalPagesValue
    } else if (!searchTerm && statusCount !== null) {
      totalCount.value = statusCount
      hasNextPage.value = currentPage.value < Math.ceil(totalCount.value / pageSize)
    } else {
      hasNextPage.value = records.length === pageSize
      totalCount.value = (currentPage.value - 1) * pageSize + records.length
    }
    const lastPage = Math.max(1, totalCountKnown.value ? Math.ceil(totalCount.value / pageSize) : currentPage.value)
    if (currentPage.value > lastPage) {
      currentPage.value = lastPage
      return
    }
  } catch (error) {
    if (currentRequest === requestId) {
      customers.value = []
      loadError.value = toErrorMessage(error, 'Unable to load customers.')
    }
  } finally {
    if (currentRequest === requestId) loading.value = false
  }
}

async function loadCustomerCounts() {
  countsError.value = ''
  try {
    const response = await http.get('/customers/counts')
    const { payload } = unwrapPayload(response.data)
    const values = {
      all: payload?.all ?? payload?.All ?? payload?.total ?? payload?.TotalCount,
      active: payload?.active ?? payload?.Active ?? payload?.activeCount ?? payload?.ActiveCount,
      inactive: payload?.inactive ?? payload?.Inactive ?? payload?.inactiveCount ?? payload?.InactiveCount,
    }
    counts.value = Object.fromEntries(Object.entries(values).map(([key, value]) => {
      return [key, parseCount(value)]
    }))
    if (!search.value.trim() && !totalCountKnown.value && counts.value[statusFilter.value] !== null) {
      totalCount.value = counts.value[statusFilter.value]
      totalCountKnown.value = true
      hasNextPage.value = currentPage.value < Math.ceil(totalCount.value / pageSize)
    }
  } catch (error) {
    counts.value = { all: null, active: null, inactive: null }
    countsError.value = toErrorMessage(error, 'Unable to load customer counts.')
  }
}

function setStatus(status) {
  statusFilter.value = status
  currentPage.value = 1
}
function selectCustomer(customer) {
  emit('update:modelValue', customer)
}

watch(search, () => {
  currentPage.value = 1
  searchCounts.value = search.value.trim()
    ? { all: null, active: null, inactive: null }
    : null
  requestId += 1
  clearTimeout(searchTimer)
  searchTimer = setTimeout(loadCustomers, 300)
})
watch(currentPage, (page) => {
  pageInput.value = String(page)
  loadCustomers()
})
watch(statusFilter, () => loadCustomers())
onMounted(() => {
  loadCustomerCounts()
  loadCustomers()
})
onBeforeUnmount(() => {
  clearTimeout(searchTimer)
  requestId += 1
})
</script>
