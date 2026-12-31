<template>
  <section class="mx-auto w-full max-w-[1680px] p-space-md sm:p-space-xl">
    <PageHeader
      title="Customers"
      description="Manage customer directory, contact details, and assigned fleet assets."
      :breadcrumbs="[{ label: 'Operations', to: '/dashboard' }, { label: 'Customers' }]"
    >
      <template #actions>
        <button v-if="canExport" class="motora-secondary-button" :disabled="isExporting" type="button" @click="exportCsv">
          <span class="material-symbols-outlined text-[18px]" :class="{ 'animate-spin': isExporting }">{{ isExporting ? 'progress_activity' : 'file_download' }}</span>
          {{ isExporting ? 'Exporting...' : 'Export CSV' }}
        </button>
        <button v-if="canManage" class="motora-primary-button" type="button" @click="openCreate">
          <span class="material-symbols-outlined text-[18px]">add</span>Add Customer
        </button>
      </template>
    </PageHeader>

    <div v-if="loading" class="mb-space-lg flex items-center gap-space-sm rounded-xl border border-outline-variant/40 bg-surface-container-lowest px-space-md py-3 text-body-sm text-secondary"><span class="material-symbols-outlined animate-spin text-headline-md text-primary">progress_activity</span>Loading customers...</div>
    <div v-else-if="loadError" class="mb-space-lg flex items-center justify-between gap-space-md rounded-xl border border-error/30 bg-error-container px-space-md py-3 text-body-sm text-on-error-container"><span>{{ loadError }}</span><button class="rounded-lg bg-surface-container-lowest px-space-md py-1.5 text-label-lg text-on-surface" type="button" @click="loadCustomers">Retry</button></div>
    <div class="mb-space-lg flex flex-col justify-between gap-space-md rounded-xl bg-surface-container-lowest p-space-md shadow-sm lg:flex-row lg:items-center">
      <div class="relative w-full max-w-xl"><span class="material-symbols-outlined absolute left-3 top-1/2 -translate-y-1/2 text-headline-md text-secondary">search</span><input v-model="query" class="h-10 w-full rounded-lg bg-surface-container-low pl-10 pr-4 text-body-sm text-on-surface placeholder:text-secondary focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" placeholder="Search by name, phone number, or customer code..." type="search" /></div>
      <div class="flex flex-wrap items-center gap-2"><div class="inline-flex rounded-lg bg-surface-container-low p-1"><button v-for="tab in tabs" :key="tab.value" class="rounded px-space-md py-1 text-label-md transition-colors" :class="filter === tab.value ? 'bg-surface-container-lowest font-semibold text-on-surface shadow-sm' : 'text-secondary hover:text-on-surface'" type="button" @click="filter = tab.value">{{ tab.label }}</button></div><div class="hidden h-6 w-px bg-surface-container-highest sm:block"></div><button class="flex h-9 items-center gap-1.5 rounded-lg bg-surface-container-low px-space-md text-label-lg text-on-surface hover:bg-surface-container" type="button" @click="advanced = !advanced"><span class="material-symbols-outlined text-headline-md text-secondary">tune</span>Advanced Filters</button></div>
    </div>
    <div v-if="advanced" class="mb-space-lg grid gap-space-md rounded-xl border border-outline-variant/40 bg-surface-container-lowest p-space-md sm:grid-cols-2"><label class="text-label-sm font-semibold uppercase tracking-wide text-secondary">Sort by<select v-model="sortBy" class="mt-1 block h-9 w-full rounded-lg bg-surface-container-low px-2 text-body-sm font-normal text-on-surface"><option value="id">Customer ID</option><option value="name">Name</option><option value="lastVisit">Last visit</option><option value="vehicles">Vehicles</option></select></label><div class="flex items-end"><button class="h-9 rounded-lg px-space-md text-label-lg text-secondary hover:bg-surface-container-low" type="button" @click="clearAdvanced">Clear filters</button></div></div>

    <div v-if="loading" class="overflow-hidden rounded-xl bg-surface-container-lowest shadow-sm" aria-label="Loading customers"><ScrollableTable><table class="w-full min-w-245 border-collapse text-left"><thead class="bg-surface-container-low text-label-md uppercase tracking-wider text-secondary"><tr><th v-for="heading in headings" :key="heading" class="px-space-md py-3 font-semibold first:pl-space-lg last:pr-space-lg" scope="col">{{ heading }}</th></tr></thead><tbody><tr v-for="row in 6" :key="row" class="border-t border-outline-variant/20"><td v-for="column in 8" :key="column" class="px-space-md py-4 first:pl-space-lg last:pr-space-lg"><div class="h-4 animate-pulse rounded bg-surface-container" :class="column === 1 ? 'w-40' : column === 4 ? 'w-32' : 'w-24'"></div></td></tr></tbody></table></ScrollableTable></div>
    <div v-else class="overflow-hidden rounded-xl bg-surface-container-lowest shadow-sm"><ScrollableTable><table class="w-full min-w-245 border-collapse text-left"><thead class="bg-surface-container-low text-label-md uppercase tracking-wider text-secondary"><tr><th v-for="heading in headings" :key="heading" class="px-space-md py-3 font-semibold first:pl-space-lg last:pr-space-lg" scope="col">{{ heading }}</th></tr></thead><tbody class="text-body-md text-on-surface"><tr v-for="customer in visibleCustomers" :key="customer.code" class="border-t border-outline-variant/20 transition-colors hover:bg-surface-container-low/70"><td class="px-space-lg py-3"><div class="flex items-center gap-3"><div class="flex h-9 w-9 shrink-0 items-center justify-center rounded-full text-label-lg font-semibold" :class="customer.avatar">{{ customer.initials }}</div><div class="min-w-0"><div class="truncate text-headline-sm font-semibold leading-tight">{{ customer.name }}</div><div class="font-mono text-body-sm text-secondary">{{ customer.code }}</div></div></div></td><td class="px-space-md py-3 font-mono text-body-sm text-secondary">{{ customer.code }}</td><td class="px-space-md py-3 font-mono text-body-sm">{{ customer.phone }}</td><td class="max-w-45 truncate px-space-md py-3 text-body-sm text-secondary">{{ customer.email }}</td><td class="px-space-md py-3"><span class="inline-flex items-center gap-1.5 rounded bg-surface-container px-2.5 py-1 text-label-sm font-medium"><span class="material-symbols-outlined text-headline-sm text-secondary">{{ customer.vehicles > 3 ? 'local_shipping' : 'directions_car' }}</span>{{ customer.vehicles }} {{ customer.vehicles === 1 ? 'vehicle' : 'vehicles' }}</span></td><td class="px-space-md py-3"><span class="block text-body-sm">{{ formatDateTime(customer.lastVisit, 'No visit recorded') }}</span><span class="text-label-sm text-secondary">{{ customer.visitNote }}</span></td>    <td class="px-space-md py-3"><StatusBadge :status="customer.active ? 'Active' : 'Inactive'" /></td><td class="px-space-lg py-3 text-right"><div class="inline-flex items-center gap-1"><button class="h-8 rounded bg-surface-container-low px-2.5 text-label-md font-medium hover:bg-surface-container" type="button" @click="openCustomer(customer)">View</button></div></td></tr><tr v-if="!visibleCustomers.length"><td class="px-space-lg py-10 text-center text-body-lg text-secondary" colspan="8">No customers match these filters.</td></tr></tbody></table></ScrollableTable><div class="flex flex-col items-center justify-between gap-4 bg-surface-container-lowest p-space-md sm:flex-row"><span class="text-body-sm text-secondary">Showing <strong class="text-on-surface">{{ visibleCustomers.length ? pageStart : 0 }}</strong> to <strong class="text-on-surface">{{ pageEnd }}</strong> of <strong class="text-on-surface">{{ totalCustomers }}</strong> customers</span><div class="flex flex-wrap items-center justify-center gap-2"><label class="flex items-center gap-2 text-label-md text-secondary">Rows per page<select v-model.number="pageSize" :disabled="totalCustomers === 0" class="h-8 rounded-lg bg-surface-container-low px-2 text-label-md text-on-surface disabled:cursor-not-allowed disabled:opacity-50"><option :value="5">5</option><option :value="10">10</option><option :value="20">20</option><option :value="25">25</option></select></label><div class="flex items-center gap-1"><button class="flex h-8 w-8 items-center justify-center rounded bg-surface-container-low px-1 text-secondary disabled:cursor-not-allowed disabled:opacity-50" :disabled="totalCustomers === 0 || currentPage === 1" type="button" aria-label="First customers page" @click="currentPage = 1"><span class="material-symbols-outlined text-headline-md">first_page</span></button><button class="flex h-8 items-center justify-center rounded bg-surface-container-low px-2.5 text-secondary disabled:cursor-not-allowed disabled:opacity-50" :disabled="totalCustomers === 0 || currentPage === 1" type="button" aria-label="Previous customers page" @click="currentPage--"><span class="material-symbols-outlined text-headline-md">chevron_left</span></button><template v-for="item in paginationItems" :key="item"><button v-if="typeof item === 'number'" class="h-8 w-8 rounded text-label-sm" :class="item === currentPage ? 'bg-primary font-semibold text-on-primary' : 'bg-surface-container-low text-on-surface hover:bg-surface-container'" type="button" @click="currentPage = item">{{ item }}</button><span v-else class="flex h-8 w-5 items-center justify-center text-label-sm text-secondary">...</span></template><button class="flex h-8 items-center justify-center rounded bg-surface-container-low px-2.5 text-label-sm text-on-surface disabled:cursor-not-allowed disabled:opacity-50" :disabled="totalCustomers === 0 || currentPage === totalPages" type="button" @click="currentPage++">Next <span class="material-symbols-outlined text-headline-md">chevron_right</span></button><button class="flex h-8 w-8 items-center justify-center rounded bg-surface-container-low px-1 text-secondary disabled:cursor-not-allowed disabled:opacity-50" :disabled="totalCustomers === 0 || currentPage === totalPages" type="button" aria-label="Last customers page" @click="currentPage = totalPages"><span class="material-symbols-outlined text-headline-md">last_page</span></button></div></div></div></div>
  </section>

  <div v-if="drawerOpen && canManage" class="fixed inset-0 z-60 flex justify-end" role="dialog" aria-modal="true" aria-labelledby="drawer-title"><button class="absolute inset-0 bg-inverse-surface/30 backdrop-blur-sm" aria-label="Close drawer" type="button" @click="drawerOpen = false"></button><form class="relative z-10 flex h-full w-full max-w-lg flex-col bg-surface-container-lowest shadow-2xl" @submit.prevent="createCustomer"><div class="flex items-start justify-between gap-4 bg-surface-container-low p-space-xl"><div><div class="mb-1 flex items-center gap-2"><span class="material-symbols-outlined text-headline-md text-primary">person_add</span><h2 id="drawer-title" class="text-headline-lg font-semibold tracking-tight text-on-surface">Add Customer</h2></div></div><button class="flex h-8 w-8 items-center justify-center rounded-lg bg-surface-container-lowest text-secondary hover:bg-surface-container" type="button" aria-label="Close drawer" @click="drawerOpen = false"><span class="material-symbols-outlined text-headline-md">close</span></button></div><div class="flex-1 space-y-space-lg overflow-y-auto p-space-xl"><fieldset class="space-y-space-md"><legend class="mb-3 text-label-md uppercase tracking-wider text-secondary">Identity &amp; Classification</legend><div class="grid grid-cols-2 gap-space-md"><label class="text-label-sm font-semibold text-on-surface">First name <span class="text-error">*</span><input v-model="form.firstName" required class="mt-1.5 h-9 w-full rounded-lg bg-surface-container-low px-3 text-body-sm font-normal focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" placeholder="e.g. Ahmed" type="text" /></label><label class="text-label-sm font-semibold text-on-surface">Last name <span class="text-error">*</span><input v-model="form.lastName" required class="mt-1.5 h-9 w-full rounded-lg bg-surface-container-low px-3 text-body-sm font-normal focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" placeholder="e.g. Benali" type="text" /></label></div></fieldset><fieldset class="space-y-space-md"><legend class="mb-3 text-label-md uppercase tracking-wider text-secondary">Direct Contact Channels</legend><label class="block text-label-sm font-semibold text-on-surface">Phone number <span class="text-error">*</span><span class="relative mt-1.5 block"><span class="material-symbols-outlined absolute left-3 top-1/2 -translate-y-1/2 text-headline-sm text-secondary">call</span><input v-model="form.phone" required class="h-9 w-full rounded-lg bg-surface-container-low pl-9 pr-3 text-body-sm font-normal focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" placeholder="e.g. 0555 12 34 56" type="tel" /></span></label><label class="block text-label-sm font-semibold text-on-surface">Secondary phone number<span class="relative mt-1.5 block"><span class="material-symbols-outlined absolute left-3 top-1/2 -translate-y-1/2 text-headline-sm text-secondary">phone_iphone</span><input v-model="form.secondaryPhone" class="h-9 w-full rounded-lg bg-surface-container-low pl-9 pr-3 text-body-sm font-normal focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" placeholder="Optional backup number" type="tel" /></span></label><label class="block text-label-sm font-semibold text-on-surface">Email<span class="relative mt-1.5 block"><span class="material-symbols-outlined absolute left-3 top-1/2 -translate-y-1/2 text-headline-sm text-secondary">mail</span><input v-model="form.email" class="h-9 w-full rounded-lg bg-surface-container-low pl-9 pr-3 text-body-sm font-normal focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" placeholder="e.g. customer@example.com" type="email" /></span></label></fieldset><fieldset class="space-y-space-md"><legend class="mb-3 text-label-md uppercase tracking-wider text-secondary">Physical Address &amp; Service Preferences</legend><label class="block text-label-sm font-semibold text-on-surface">Address<textarea v-model="form.address" class="mt-1.5 w-full resize-none rounded-lg bg-surface-container-low p-2.5 text-body-sm font-normal focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" rows="2" placeholder="e.g. Tlemcen, Algeria or 742 Industrial Pkwy"></textarea></label><label class="block text-label-sm font-semibold text-on-surface">Notes<textarea v-model="form.notes" class="mt-1.5 w-full resize-none rounded-lg bg-surface-container-low p-2.5 text-body-sm font-normal focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" rows="3" placeholder="Customer preferences or operational notes"></textarea></label></fieldset><label class="flex cursor-pointer items-start gap-3 rounded-xl bg-surface-container-low p-space-md"><input v-model="form.addVehicle" class="mt-0.5 h-4 w-4 accent-primary" type="checkbox" /><span><span class="block text-label-lg font-semibold leading-tight text-on-surface">Add a vehicle after creating this customer</span></span></label></div><div class="flex shrink-0 items-center justify-between gap-space-md bg-surface-container-low p-space-lg"><button class="h-9 rounded-lg bg-surface-container-lowest px-space-lg text-label-lg text-on-surface hover:bg-surface-container" type="button" @click="drawerOpen = false">Cancel</button><div class="flex items-center gap-space-sm"><button class="flex h-9 items-center gap-1.5 rounded-lg bg-primary px-space-xl text-label-lg font-medium text-on-primary shadow-sm hover:bg-primary-container" type="submit"><span class="material-symbols-outlined text-headline-md">check</span>Create Customer</button></div></div></form></div>
</template>

<script setup>
import { computed, onMounted, reactive, ref, toRaw, watch } from 'vue'
import { useRouter } from 'vue-router'
import PageHeader from '../components/ui/PageHeader.vue'
import StatusBadge from '../components/ui/StatusBadge.vue'
import http from '../api/http.js'
import { toErrorMessage } from '../api/auth.js'
import { toast } from '../composables/useToast.js'
import { formatDateTime } from '../utils/dateTime.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'

const { hasPermission } = useCurrentUser()
const canManage = computed(() => hasPermission(PERMISSIONS.CustomersCreate))
const canExport = computed(() => hasPermission(PERMISSIONS.CustomersExport))
const query = ref('')
const router = useRouter()
const filter = ref('all')
const advanced = ref(false)
const sortBy = ref('id')
const drawerOpen = ref(false)
const isCreatingCustomer = ref(false)
const isExporting = ref(false)
const loading = ref(false)
const loadError = ref('')
const pageSize = ref(20)
const currentPage = ref(1)
const customerCounts = ref({ all: 0, active: 0, inactive: 0 })
const searchCounts = ref(null)
const resultTotal = ref(null)
let customerRequestId = 0
let customerSearchTimer = null
const displayedCustomerCounts = computed(() => query.value.trim() && searchCounts.value ? searchCounts.value : customerCounts.value)
const tabs = computed(() => [
  { label: `All (${displayedCustomerCounts.value.all})`, value: 'all' },
  { label: `Active (${displayedCustomerCounts.value.active})`, value: 'active' },
  { label: `Inactive (${displayedCustomerCounts.value.inactive})`, value: 'inactive' },
])
const headings = ['Customer', 'Customer Code', 'Phone', 'Email', 'Vehicles', 'Last Visit', 'Status', 'Actions']
const customers = ref([])
const form = reactive({ firstName: '', lastName: '', phone: '', secondaryPhone: '', email: '', address: '', notes: '', addVehicle: true })

function normalizeCustomer(customer, index) {
  const firstName = customer.firstName ?? customer.FirstName ?? ''
  const lastName = customer.lastName ?? customer.LastName ?? ''
  const fallbackName = `${firstName} ${lastName}`.trim()
  const name = customer.name ?? customer.fullName ?? customer.FullName ?? (fallbackName || 'Unnamed customer')
  const vehicles = customer.vehicles ?? customer.vehicleCount ?? customer.VehicleCount ?? customer.vehiclesCount ?? 0
  const statusActive = customer.status?.toLowerCase() === 'active'
  const active = customer.active ?? customer.isActive ?? customer.IsActive ?? statusActive
  const initials = name.split(/\s+/).filter(Boolean).map((part) => part[0]).join('').slice(0, 2).toUpperCase()
  return {
    id: Number(customer.id ?? customer.Id ?? customer.customerId ?? customer.CustomerId ?? index),
    name,
    initials: customer.initials ?? initials,
    code: customer.code ?? customer.customerCode ?? customer.CustomerCode ?? `CUS-${String(index + 1).padStart(6, '0')}`,
    phone: customer.phone ?? customer.Phone ?? customer.phoneNumber ?? customer.PhoneNumber ?? '—',
    email: customer.email ?? customer.Email ?? '—',
    vehicles: Number(vehicles) || 0,
    lastVisit: customer.lastVisit ?? customer.LastVisit ?? 'No visit recorded',
    visitNote: customer.visitNote ?? customer.VisitNote ?? '',
    active: Boolean(active),
    avatar: index % 3 === 1 ? 'bg-surface-container text-on-surface' : 'bg-primary/10 text-primary',
  }
}

async function loadCustomers() {
  const requestId = ++customerRequestId
  loading.value = true
  loadError.value = ''
  try {
    const searchItem = query.value.trim()
    const params = {
      page: currentPage.value,
      pageSize: pageSize.value,
      filter: filter.value === 'active' ? 1 : filter.value === 'inactive' ? 2 : 0,
      sort: { id: 0, name: 1, lastVisit: 2, vehicles: 3 }[sortBy.value],
    }
    if (searchItem) params.searchTerm = searchItem
    const response = await http.get(searchItem ? '/customers/search' : '/customers', { params })
    const payload = response.data
    const records = Array.isArray(payload) ? payload : payload?.Data ?? payload?.data ?? payload?.items ?? payload?.customers ?? []
    if (!Array.isArray(records)) throw new Error('The customers response was not a list.')
    if (requestId !== customerRequestId) return
    const total = payload?.totalCount ?? payload?.TotalCount ?? payload?.totalItems ?? payload?.TotalItems ?? payload?.totalRecords ?? payload?.TotalRecords ?? payload?.total ?? payload?.Total
    const parsedTotal = Number(total)
    resultTotal.value = searchItem && total != null && Number.isFinite(parsedTotal)
      ? Math.max(0, Math.trunc(parsedTotal))
      : null
    if (searchItem && resultTotal.value !== null) {
      const activeCount = Number(payload?.activeCount ?? payload?.ActiveCount)
      const inactiveCount = Number(payload?.inactiveCount ?? payload?.InactiveCount)
      searchCounts.value = {
        all: resultTotal.value,
        active: Number.isFinite(activeCount) ? Math.max(0, Math.trunc(activeCount)) : customerCounts.value.active,
        inactive: Number.isFinite(inactiveCount) ? Math.max(0, Math.trunc(inactiveCount)) : customerCounts.value.inactive,
      }
    }
    if (searchItem && resultTotal.value !== null) {
      const lastPage = Math.max(1, Math.ceil(resultTotal.value / pageSize.value))
      if (currentPage.value > lastPage) {
        currentPage.value = lastPage
        return
      }
    }
    customers.value = records.map(normalizeCustomer)
  } catch (error) {
    if (requestId !== customerRequestId) return
    loadError.value = toErrorMessage(error, 'Unable to load customers from the server.')
  } finally {
    loading.value = false
  }
}

async function loadCustomerCounts() {
  try {
    const response = await http.get('/customers/counts')
    const payload = response.data?.Data ?? response.data?.data ?? response.data
    customerCounts.value = {
      all: Number(payload?.all ?? payload?.All ?? payload?.total ?? payload?.TotalCount ?? 0),
      active: Number(payload?.active ?? payload?.Active ?? payload?.activeCount ?? payload?.ActiveCount ?? 0),
      inactive: Number(payload?.inactive ?? payload?.Inactive ?? payload?.inactiveCount ?? payload?.InactiveCount ?? 0),
    }
  } catch {
    // The customer table remains usable if the optional count request fails.
  }
}

const filteredCustomers = computed(() => {
  return [...customers.value].sort((a, b) => sortBy.value === 'id' ? a.id - b.id : sortBy.value === 'vehicles' ? b.vehicles - a.vehicles : sortBy.value === 'lastVisit' ? b.lastVisit.localeCompare(a.lastVisit) : a.name.localeCompare(b.name))
})
const totalCustomers = computed(() => {
  if (resultTotal.value !== null) return resultTotal.value
  if (query.value.trim()) return customers.value.length
  if (filter.value === 'active') return customerCounts.value.active
  if (filter.value === 'inactive') return customerCounts.value.inactive
  return customerCounts.value.all
})
const totalPages = computed(() => Math.ceil(totalCustomers.value / pageSize.value))
const paginationItems = computed(() => {
  const pageCount = totalPages.value
  const current = currentPage.value
  if (pageCount <= 7) return Array.from({ length: pageCount }, (_, index) => index + 1)

  const items = [1]
  if (current > 3) items.push('ellipsis-start')
  for (let page = Math.max(2, current - 1); page <= Math.min(pageCount - 1, current + 1); page += 1) {
    items.push(page)
  }
  if (current < pageCount - 2) items.push('ellipsis-end')
  items.push(pageCount)
  return [...new Set(items)]
})
const visibleCustomers = computed(() => filteredCustomers.value)
const pageStart = computed(() => totalCustomers.value === 0 ? 0 : (currentPage.value - 1) * pageSize.value + 1)
const pageEnd = computed(() => Math.min(currentPage.value * pageSize.value, totalCustomers.value))

watch(query, () => {
  currentPage.value = 1
  resultTotal.value = null
  searchCounts.value = null
  clearTimeout(customerSearchTimer)
  customerSearchTimer = setTimeout(() => {
    customerSearchTimer = null
    loadCustomers()
  }, 300)
})
watch(sortBy, () => {
  const shouldReload = currentPage.value === 1
  currentPage.value = 1
  if (shouldReload && !customerSearchTimer) loadCustomers()
})
watch([currentPage, pageSize, filter], ([page, , status], previous) => {
  if (customerSearchTimer) return
  if (status !== previous[2]) {
    resultTotal.value = null
    searchCounts.value = null
    if (page !== 1) {
      currentPage.value = 1
      return
    }
  }
  loadCustomers()
})


function openCustomer(customer) {
  router.push({
    name: 'customer-details',
    params: { id: customer.id },
    state: { customer: { ...toRaw(customer) } },
  })
}
function clearAdvanced() { sortBy.value = 'id' }
function openCreate() {
  if (!canManage.value) return
  drawerOpen.value = true
}
async function createCustomer() {
  if (!canManage.value || isCreatingCustomer.value) return

  const firstName = form.firstName.trim()
  const lastName = form.lastName.trim()
  const name = `${firstName} ${lastName}`.trim()
  const payload = {
    FirstName: firstName,
    LastName: lastName,
    PhoneNumber: form.phone.trim(),
    SecondaryPhoneNumber: form.secondaryPhone.trim() || null,
    Email: form.email.trim() || null,
    Address: form.address.trim() || null,
    Notes: form.notes.trim() || null,
  }

  isCreatingCustomer.value = true
  try {
    await http.post('/customers', payload)
    drawerOpen.value = false
    toast.success(`${name} was added to customers`)
    Object.assign(form, { firstName: '', lastName: '', phone: '', secondaryPhone: '', email: '', address: '', notes: '', addVehicle: true })
    await Promise.all([loadCustomerCounts(), loadCustomers()])
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to create customer.'))
  } finally {
    isCreatingCustomer.value = false
  }
}
async function exportCsv() {
  if (!canExport.value || isExporting.value) return

  isExporting.value = true
  try {
    const response = await http.get('/customers/export/csv', { responseType: 'blob' })
    const url = URL.createObjectURL(response.data)
    const link = document.createElement('a')
    link.href = url
    link.download = 'customers.csv'
    link.click()
    URL.revokeObjectURL(url)
    toast.success('Customer list exported')
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to export customers.'))
  } finally {
    isExporting.value = false
  }
}

onMounted(() => {
  loadCustomerCounts()
  loadCustomers()
})
</script>
