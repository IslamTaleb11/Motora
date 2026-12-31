<template>
  <section class="mx-auto w-full max-w-[1680px] p-space-md sm:p-space-xl">
    <PageHeader
      title="Suppliers"
      description="Manage verified procurement vendors, direct OEM partners, and payment accounts."
      :breadcrumbs="[{ label: 'Operations', to: '/dashboard' }, { label: 'Inventory', to: '/parts' }, { label: 'Suppliers' }]"
    >
      <template #actions>
        <button v-if="canExport" class="motora-secondary-button" :disabled="exportLoading || !totalCount" type="button" @click="exportCsv">
          <span class="material-symbols-outlined text-headline-md text-secondary" :class="{ 'animate-spin': exportLoading }">{{ exportLoading ? 'progress_activity' : 'file_download' }}</span>{{ exportLoading ? 'Exporting...' : 'Export CSV' }}
        </button>
        <button v-if="canCreate" class="motora-primary-button" type="button" @click="openCreate">
          <span class="material-symbols-outlined text-headline-md">add</span>Add Supplier
        </button>
      </template>
    </PageHeader>

    <div class="mb-space-lg grid grid-cols-1 gap-gutter sm:grid-cols-2 lg:grid-cols-3">
      <MetricCard v-for="metric in metrics" :key="metric.label" :label="metric.label" :value="metric.value" :change="metric.change" :detail="metric.detail" :icon="metric.icon" :tone="metric.tone" />
    </div>

    <div class="mb-space-md rounded-xl bg-surface-container-lowest p-space-md shadow-sm">
      <div class="flex flex-col items-stretch justify-between gap-space-md lg:flex-row lg:items-center">
        <div class="relative max-w-xl flex-1">
          <span class="material-symbols-outlined absolute left-3 top-1/2 -translate-y-1/2 text-headline-md text-secondary">search</span>
          <input
            v-model="search"
            class="h-9 w-full rounded-lg bg-surface-container-low pl-10 pr-10 text-body-sm text-on-surface placeholder:text-secondary transition-colors focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20"
            placeholder="Search by name, phone, email, or tax number..."
            type="search"
            aria-label="Search suppliers"
          />
          <button v-if="search" class="absolute right-2.5 top-1/2 -translate-y-1/2 text-secondary hover:text-on-surface" type="button" aria-label="Clear search" @click="search = ''">
            <span class="material-symbols-outlined text-headline-md">close</span>
          </button>
        </div>
        <div class="flex flex-wrap items-center gap-space-sm">
          <select v-model="statusFilter" class="h-9 cursor-pointer appearance-none rounded-lg bg-surface-container-low pl-3 pr-8 text-body-sm text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20" aria-label="Filter by status">
            <option value="">{{ countLabel('All statuses', counts.all) }}</option>
            <option value="Active">{{ countLabel('Active', counts.active) }}</option>
            <option value="Inactive">{{ countLabel('Inactive', counts.inactive) }}</option>
          </select>
          <button class="flex h-9 items-center gap-1 rounded-lg px-space-sm text-label-md text-secondary transition-colors hover:bg-surface-container-low hover:text-on-surface" type="button" @click="resetFilters">
            <span class="material-symbols-outlined text-headline-md">restart_alt</span>Reset
          </button>
        </div>
      </div>
    </div>

    <div class="overflow-hidden rounded-xl bg-surface-container-lowest shadow-sm">
      <div v-if="suppliersError" class="flex items-center justify-between gap-space-sm border-t border-outline-variant/30 bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
        <span>{{ suppliersError }}</span>
        <button class="shrink-0 rounded bg-surface-container-lowest px-space-sm py-1 text-label-md text-on-surface" type="button" @click="loadSuppliers">Retry</button>
      </div>

      <div class="relative">
        <div ref="tableScrollRef" class="table-scroll w-full overflow-x-auto" @scroll.passive="updateScrollState">
          <table class="w-full min-w-[1180px] border-collapse text-left">
            <thead class="bg-surface-container-low text-label-sm uppercase tracking-wider text-secondary">
              <tr>
                <th class="px-space-md py-3 font-semibold first:pl-space-lg">Supplier name</th>
                <th class="px-space-md py-3 font-semibold">Phone</th>
                <th class="px-space-md py-3 font-semibold">Email</th>
                <th class="px-space-md py-3 font-semibold">Address</th>
                <th class="px-space-md py-3 font-semibold">Tax number</th>
                <th class="px-space-md py-3 text-center font-semibold">Status</th>
                <th class="px-space-md py-3 font-semibold">Created at</th>
                <th class="px-space-md py-3 text-right font-semibold last:pr-space-lg">Actions</th>
              </tr>
            </thead>
            <tbody v-if="loadingSuppliers" class="text-body-sm text-on-surface">
              <tr v-for="row in Math.min(pageSize, 6)" :key="row" class="border-t border-outline-variant/20">
                <td v-for="column in 8" :key="column" class="px-space-md py-4 first:pl-space-lg last:pr-space-lg">
                  <div class="h-4 animate-pulse rounded bg-surface-container" :class="column === 1 ? 'w-40' : 'w-24'"></div>
                </td>
              </tr>
            </tbody>
            <tbody v-else-if="!suppliersError && suppliers.length" class="text-body-sm text-on-surface">
              <tr v-for="supplier in suppliers" :key="supplier.id" class="group border-t border-outline-variant/20 transition-colors hover:bg-surface-container-low/60" :class="{ 'opacity-75': !supplier.isActive }">
                <td class="px-space-md py-3 first:pl-space-lg">
                  <div class="flex items-center gap-space-sm">
                    <div class="flex h-9 w-9 shrink-0 items-center justify-center rounded-lg text-headline-sm font-bold" :class="avatarTone(supplier.id)">{{ initials(supplier.name) }}</div>
                    <div class="flex min-w-0 flex-col">
                      <button class="truncate text-left text-headline-sm text-on-surface transition-colors group-hover:text-primary-container" type="button" @click="openDrawer('view', supplier)">{{ supplier.name || '—' }}</button>
                      <span class="font-mono text-label-sm text-secondary">{{ supplierCode(supplier.id) }}</span>
                    </div>
                  </div>
                </td>
                <td class="whitespace-nowrap px-space-md py-3">
                  <a v-if="supplier.phone" class="flex items-center gap-1.5 text-body-sm text-on-surface hover:text-primary-container" :href="`tel:${supplier.phone}`">
                    <span class="material-symbols-outlined text-[16px] text-secondary">call</span>
                    <span>{{ supplier.phone }}</span>
                  </a>
                  <span v-else class="text-secondary">—</span>
                </td>
                <td class="whitespace-nowrap px-space-md py-3">
                  <a v-if="supplier.email" class="flex items-center gap-1.5 text-body-sm text-on-surface-variant hover:text-primary-container" :href="`mailto:${supplier.email}`">
                    <span class="material-symbols-outlined text-[16px] text-secondary">mail</span>
                    <span>{{ supplier.email }}</span>
                  </a>
                  <span v-else class="text-secondary">—</span>
                </td>
                <td class="max-w-xs px-space-md py-3">
                  <div class="flex items-start gap-1.5">
                    <span class="material-symbols-outlined mt-0.5 shrink-0 text-[16px] text-secondary">location_on</span>
                    <span class="truncate text-body-sm text-on-surface-variant" :title="supplier.address || ''">{{ supplier.address || '—' }}</span>
                  </div>
                </td>
                <td class="whitespace-nowrap px-space-md py-3">
                  <span class="rounded bg-surface-container px-2 py-0.5 font-mono text-label-sm font-semibold text-on-surface-variant">{{ supplier.taxNumber || '—' }}</span>
                </td>
                <td class="whitespace-nowrap px-space-md py-3 text-center">
                  <span class="inline-flex items-center gap-1.5 rounded-full px-2.5 py-0.5 text-label-sm font-semibold" :class="statusClass(supplier.isActive)">
                    <span class="h-1.5 w-1.5 rounded-full" :class="supplier.isActive ? 'bg-tertiary' : 'bg-secondary'"></span>
                    {{ supplier.isActive ? 'Active' : 'Inactive' }}
                  </span>
                </td>
                <td class="whitespace-nowrap px-space-md py-3 text-body-sm text-secondary">{{ formatDate(supplier.createdAt) }}</td>
                <td class="px-space-md py-3 text-right last:pr-space-lg">
                  <button class="inline-flex h-8 w-8 items-center justify-center rounded-lg text-on-surface-variant transition-colors hover:bg-surface-container-high hover:text-on-surface disabled:cursor-not-allowed disabled:opacity-50" :class="{ 'bg-surface-container text-primary-container': openMenuId === supplier.id }" type="button" aria-label="Supplier actions" :aria-expanded="openMenuId === supplier.id" :disabled="statusBusyId === supplier.id" @click.stop="toggleMenu(supplier, $event)">
                    <span class="material-symbols-outlined text-[18px]" :class="{ 'animate-spin': statusBusyId === supplier.id }">{{ statusBusyId === supplier.id ? 'progress_activity' : 'more_vert' }}</span>
                  </button>
                </td>
              </tr>
            </tbody>
            <tbody v-else>
              <tr><td colspan="8" class="px-4 py-12 text-center">
                <span class="mx-auto mb-3 flex h-12 w-12 items-center justify-center rounded-full bg-surface-container-low text-secondary"><span class="material-symbols-outlined text-[24px]">{{ hasFilters ? 'search_off' : 'local_shipping' }}</span></span>
                <p class="text-headline-sm font-semibold text-on-surface">{{ hasFilters ? 'No suppliers match your criteria' : 'No suppliers yet' }}</p>
                <p class="mt-1 text-body-sm text-secondary">{{ hasFilters ? 'Try adjusting your search terms or clearing active filters.' : 'Add your first procurement vendor to start tracking suppliers.' }}</p>
                <button v-if="!hasFilters && canCreate" class="mt-3 inline-flex h-8 items-center gap-1 rounded-lg bg-primary px-space-md text-label-md font-medium text-on-primary hover:bg-primary-container" type="button" @click="openCreate">
                  <span class="material-symbols-outlined text-[16px]">add</span>Add Supplier
                </button>
              </td></tr>
            </tbody>
          </table>
        </div>
        <button v-show="canScrollLeft" class="absolute left-2 top-1/2 z-10 flex h-8 w-8 -translate-y-1/2 items-center justify-center rounded-full bg-surface-container-lowest/95 text-on-surface shadow-md ring-1 ring-outline-variant/40 transition-colors hover:bg-surface-container" type="button" aria-label="Scroll table left" @click="scrollTable(-1)">
          <span class="material-symbols-outlined text-headline-sm">chevron_left</span>
        </button>
        <button v-show="canScrollRight" class="absolute right-2 top-1/2 z-10 flex h-8 w-8 -translate-y-1/2 items-center justify-center rounded-full bg-surface-container-lowest/95 text-on-surface shadow-md ring-1 ring-outline-variant/40 transition-colors hover:bg-surface-container" type="button" aria-label="Scroll table right" @click="scrollTable(1)">
          <span class="material-symbols-outlined text-headline-sm">chevron_right</span>
        </button>
      </div>

      <div class="flex flex-col items-center justify-between gap-space-sm bg-surface-container-low px-space-md py-3 text-label-sm text-secondary sm:flex-row">
        <span>Showing <strong class="font-medium text-on-surface">{{ suppliers.length ? (page - 1) * pageSize + 1 : 0 }} - {{ (page - 1) * pageSize + suppliers.length }}</strong> of <strong class="font-medium text-on-surface">{{ totalCount }}</strong> suppliers</span>
        <div class="flex flex-wrap items-center justify-center gap-space-md">
          <label class="flex items-center gap-1.5">Rows per page:
            <select v-model.number="pageSize" class="cursor-pointer rounded bg-surface-container-lowest py-1 pl-2 pr-5 font-medium text-on-surface focus:outline-none">
              <option :value="10">10</option><option :value="20">20</option><option :value="50">50</option>
            </select>
          </label>
          <div class="inline-flex items-center gap-1">
            <button class="flex h-7 w-7 items-center justify-center rounded hover:bg-surface-container-lowest disabled:opacity-40" :disabled="page <= 1" aria-label="First suppliers page" type="button" @click="goToPage(1)">
              <span class="material-symbols-outlined text-headline-sm">first_page</span>
            </button>
            <button class="flex h-7 w-7 items-center justify-center rounded hover:bg-surface-container-lowest disabled:opacity-40" :disabled="page <= 1" aria-label="Previous page" type="button" @click="goToPage(page - 1)">
              <span class="material-symbols-outlined text-headline-sm">chevron_left</span>
            </button>
            <template v-for="(entry, index) in visiblePages" :key="typeof entry === 'number' ? entry : `gap-${index}`">
              <span v-if="typeof entry !== 'number'" class="px-1 text-secondary">...</span>
              <button v-else class="flex h-7 w-7 items-center justify-center rounded px-1.5 text-label-md font-medium transition-colors" :class="entry === page ? 'bg-primary text-on-primary' : 'text-on-surface hover:bg-surface-container-lowest'" type="button" :aria-current="entry === page ? 'page' : undefined" @click="goToPage(entry)">{{ entry }}</button>
            </template>
            <button class="flex h-7 w-7 items-center justify-center rounded hover:bg-surface-container-lowest disabled:opacity-40" :disabled="page >= totalPages" aria-label="Next page" type="button" @click="goToPage(page + 1)">
              <span class="material-symbols-outlined text-headline-sm">chevron_right</span>
            </button>
            <button class="flex h-7 w-7 items-center justify-center rounded hover:bg-surface-container-lowest disabled:opacity-40" :disabled="page >= totalPages" aria-label="Last suppliers page" type="button" @click="goToPage(totalPages)">
              <span class="material-symbols-outlined text-headline-sm">last_page</span>
            </button>
          </div>
        </div>
      </div>
    </div>

    <Teleport to="body">
      <div v-if="menuSupplier" class="fixed z-[90] w-48 overflow-hidden rounded-xl bg-surface-container-lowest py-1.5 shadow-xl ring-1 ring-outline-variant/40" :style="{ top: `${menuPosition.top}px`, left: `${menuPosition.left}px` }" role="menu" @click.stop>
        <button class="flex w-full items-center gap-2 px-3.5 py-2 text-left text-label-lg text-on-surface transition-colors hover:bg-surface-container-low" type="button" role="menuitem" @click="openDrawer('view', menuSupplier)">
          <span class="material-symbols-outlined text-[17px] text-secondary">visibility</span>
          <span>View details</span>
        </button>
        <template v-if="canEdit">
          <button class="flex w-full items-center gap-2 px-3.5 py-2 text-left text-label-lg text-on-surface transition-colors hover:bg-surface-container-low" type="button" role="menuitem" @click="openDrawer('edit', menuSupplier)">
            <span class="material-symbols-outlined text-[17px] text-secondary">edit</span>
            <span>Edit supplier</span>
          </button>
          <div class="my-1 h-px bg-surface-container"></div>
          <button class="flex w-full items-center gap-2 px-3.5 py-2 text-left text-label-lg transition-colors" :class="menuSupplier.isActive ? 'text-error hover:bg-error-container/20' : 'text-tertiary hover:bg-tertiary-fixed/20'" type="button" role="menuitem" @click="toggleActive(menuSupplier)">
            <span class="material-symbols-outlined text-[17px]">{{ menuSupplier.isActive ? 'toggle_off' : 'toggle_on' }}</span>
            <span>{{ menuSupplier.isActive ? 'Deactivate' : 'Activate' }}</span>
          </button>
        </template>
      </div>
    </Teleport>

    <SupplierDrawer
      :open="drawerOpen && (drawerMode === 'view' || (drawerMode === 'create' ? canCreate : canEdit))"
      :mode="drawerMode"
      :supplier="drawerSupplier"
      @close="drawerOpen = false"
      @saved="handleDrawerSaved"
    />
  </section>
</template>

<script setup>
import { computed, nextTick, onBeforeUnmount, onMounted, reactive, ref, watch } from 'vue'
import http from '../api/http.js'
import { toErrorMessage } from '../api/auth.js'
import { toast } from '../composables/useToast.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'
import { formatDate as formatConfiguredDate, todayDateKey } from '../utils/dateTime.js'
import MetricCard from '../components/ui/MetricCard.vue'
import PageHeader from '../components/ui/PageHeader.vue'
import SupplierDrawer from '../components/suppliers/SupplierDrawer.vue'

const { hasPermission } = useCurrentUser()
const canCreate = computed(() => hasPermission(PERMISSIONS.SuppliersCreate))
const canEdit = computed(() => hasPermission(PERMISSIONS.SuppliersEdit))
const canManage = computed(() => canCreate.value || canEdit.value)
const canExport = computed(() => hasPermission(PERMISSIONS.SuppliersExport))
const suppliers = ref([])
const loadingSuppliers = ref(false)
const suppliersError = ref('')
const search = ref('')
const statusFilter = ref('')
const page = ref(1)
const pageSize = ref(10)
const totalCount = ref(0)
const counts = reactive({ all: null, active: null, inactive: null })
const exportLoading = ref(false)
const statusBusyId = ref(null)
const drawerOpen = ref(false)
const drawerMode = ref('create')
const drawerSupplier = ref(null)

const tableScrollRef = ref(null)
const canScrollLeft = ref(false)
const canScrollRight = ref(false)

const openMenuId = ref(null)
const menuPosition = ref({ top: 0, left: 0 })

let suppliersRequestId = 0
let summaryRequestId = 0
let searchTimer = null

const hasFilters = computed(() => Boolean(search.value.trim()) || statusFilter.value !== '')
const totalPages = computed(() => Math.max(1, Math.ceil(totalCount.value / pageSize.value)))
const activePercent = computed(() => {
  if (!counts.all) return null
  return Math.round((counts.active / counts.all) * 100)
})

const metrics = computed(() => [
  {
    label: 'Total Suppliers',
    value: counts.all === null ? '—' : counts.all,
    change: '',
    detail: 'Registered procurement vendors',
    icon: 'corporate_fare',
    tone: 'blue',
  },
  {
    label: 'Active Suppliers',
    value: counts.active === null ? '—' : counts.active,
    change: activePercent.value === null ? '' : `${activePercent.value}%`,
    detail: 'Eligible for purchase orders',
    icon: 'check_circle',
    tone: 'green',
  },
  {
    label: 'Inactive Suppliers',
    value: counts.inactive === null ? '—' : counts.inactive,
    change: '',
    detail: 'Archived or under review',
    icon: 'pause_circle',
    tone: 'slate',
  },
])

const visiblePages = computed(() => {
  const total = totalPages.value
  const current = page.value
  if (total <= 7) return Array.from({ length: total }, (_, index) => index + 1)

  const entries = [1]
  const start = Math.max(2, current - 1)
  const end = Math.min(total - 1, current + 1)
  if (start > 2) entries.push('gap-start')
  for (let value = start; value <= end; value += 1) entries.push(value)
  if (end < total - 1) entries.push('gap-end')
  entries.push(total)
  return entries
})

const menuSupplier = computed(() => suppliers.value.find((supplier) => supplier.id === openMenuId.value) ?? null)

watch(pageSize, () => {
  if (page.value === 1) loadSuppliers()
  else page.value = 1
})

watch(page, () => loadSuppliers())

watch(statusFilter, () => {
  closeMenu()
  if (page.value === 1) loadSuppliers()
  else page.value = 1
})

watch(search, () => {
  if (searchTimer) clearTimeout(searchTimer)
  searchTimer = setTimeout(() => {
    if (page.value === 1) loadSuppliers()
    else page.value = 1
  }, 350)
})

function countLabel(label, value) {
  return value === null || value === undefined ? label : `${label} (${value})`
}

function supplierCode(id) {
  if (id === null || id === undefined || id === '') return 'SUP-—'
  return `SUP-${String(id).padStart(3, '0')}`
}

function initials(name) {
  const letters = String(name || '')
    .trim()
    .split(/\s+/)
    .filter(Boolean)
    .slice(0, 2)
    .map((word) => word[0])
    .join('')
    .toUpperCase()
  return letters || '?'
}

const avatarTones = [
  'bg-surface-container-high text-primary-container',
  'bg-tertiary-fixed text-tertiary',
  'bg-secondary-container text-on-secondary-fixed',
  'bg-primary-fixed text-on-primary-fixed-variant',
]

function avatarTone(id) {
  const numeric = Number(id)
  const index = Number.isFinite(numeric) ? Math.abs(numeric) : 0
  return avatarTones[index % avatarTones.length]
}

function statusClass(isActive) {
  return isActive
    ? 'bg-tertiary-fixed text-on-tertiary-fixed-variant'
    : 'bg-secondary-fixed text-on-secondary-fixed'
}

function formatDate(value) {
  return formatConfiguredDate(value)
}

function updateScrollState() {
  const element = tableScrollRef.value
  if (!element) {
    canScrollLeft.value = false
    canScrollRight.value = false
    return
  }
  canScrollLeft.value = element.scrollLeft > 4
  canScrollRight.value = element.scrollLeft + element.clientWidth < element.scrollWidth - 4
}

function scrollTable(direction) {
  const element = tableScrollRef.value
  if (!element) return
  element.scrollTo({ left: direction < 0 ? 0 : element.scrollWidth, behavior: 'smooth' })
}

async function loadSuppliers() {
  const requestId = ++suppliersRequestId
  loadingSuppliers.value = true
  suppliersError.value = ''
  try {
    const params = { pageNumber: page.value, pageSize: pageSize.value }
    if (statusFilter.value) params.status = statusFilter.value
    const term = search.value.trim()
    if (term) params.searchTerm = term

    const response = await http.get('/suppliers', { params })
    if (requestId !== suppliersRequestId) return
    const records = response.data?.data ?? response.data?.Data ?? []
    const total = response.data?.totalCount ?? response.data?.TotalCount ?? 0
    suppliers.value = Array.isArray(records) ? records : []

    if (page.value > 1 && total > 0 && page.value > Math.ceil(total / pageSize.value)) {
      page.value = Math.max(1, Math.ceil(total / pageSize.value))
      return
    }

    totalCount.value = Number(total) || 0
    await nextTick()
    updateScrollState()
  } catch (error) {
    if (requestId !== suppliersRequestId) return
    suppliers.value = []
    totalCount.value = 0
    suppliersError.value = toErrorMessage(error, 'Unable to load suppliers.')
  } finally {
    if (requestId === suppliersRequestId) loadingSuppliers.value = false
  }
}

async function loadSummary() {
  const requestId = ++summaryRequestId
  try {
    const response = await http.get('/suppliers/count')
    if (requestId !== summaryRequestId) return

    counts.all = Number(response.data?.total ?? response.data?.Total ?? 0) || 0
    counts.active = Number(response.data?.active ?? response.data?.Active ?? 0) || 0
    counts.inactive = Number(response.data?.inactive ?? response.data?.Inactive ?? 0) || 0
  } catch (error) {
    if (requestId !== summaryRequestId) return
    toast.error(toErrorMessage(error, 'Unable to load supplier metrics.'))
  }
}

function resetFilters() {
  search.value = ''
  statusFilter.value = ''
  page.value = 1
}

function goToPage(target) {
  const next = Math.min(Math.max(1, target), totalPages.value)
  if (next === page.value) return
  page.value = next
}

function openCreate() {
  if (!canCreate.value) return
  closeMenu()
  drawerMode.value = 'create'
  drawerSupplier.value = null
  drawerOpen.value = true
}

function openDrawer(mode, supplier) {
  if (mode !== 'view' && !(mode === 'create' ? canCreate.value : canEdit.value)) return
  closeMenu()
  drawerMode.value = mode
  drawerSupplier.value = supplier
  drawerOpen.value = true
}

function handleDrawerSaved() {
  loadSuppliers()
  loadSummary()
}

function toggleMenu(supplier, event) {
  if (openMenuId.value === supplier.id) {
    closeMenu()
    return
  }
  const rect = event.currentTarget.getBoundingClientRect()
  const width = 192
  const estimatedHeight = 150
  menuPosition.value = {
    top: Math.max(8, Math.min(rect.bottom + 4, window.innerHeight - estimatedHeight - 8)),
    left: Math.max(8, Math.min(rect.right - width, window.innerWidth - width - 8)),
  }
  openMenuId.value = supplier.id
}

function closeMenu() {
  openMenuId.value = null
}

async function toggleActive(supplier) {
  if (!canEdit.value) return
  closeMenu()
  if (statusBusyId.value !== null) return
  const activating = !supplier.isActive
  statusBusyId.value = supplier.id
  try {
    const response = await http.patch(`/suppliers/${encodeURIComponent(supplier.id)}/${activating ? 'activate' : 'deactivate'}`)
    const message = response.data?.message ?? response.data?.Message ?? ''
    toast.success(message || `Supplier ${activating ? 'activated' : 'deactivated'}.`)
    await Promise.all([loadSuppliers(), loadSummary()])
  } catch (error) {
    toast.error(toErrorMessage(error, activating ? 'Unable to activate supplier.' : 'Unable to deactivate supplier.'))
  } finally {
    statusBusyId.value = null
  }
}

async function exportCsv() {
  if (!canExport.value || exportLoading.value) return
  exportLoading.value = true
  try {
    const params = {}
    if (statusFilter.value) params.status = statusFilter.value
    const term = search.value.trim()
    if (term) params.searchTerm = term

    const response = await http.get('/suppliers/export/csv', { params, responseType: 'blob' })
    const blob = new Blob([response.data], { type: 'text/csv;charset=utf-8;' })
    const url = URL.createObjectURL(blob)
    const link = document.createElement('a')
    link.href = url
    link.download = `suppliers-${todayDateKey()}.csv`
    document.body.appendChild(link)
    link.click()
    link.remove()
    URL.revokeObjectURL(url)
    toast.success('Suppliers exported successfully.')
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to export suppliers.'))
  } finally {
    exportLoading.value = false
  }
}

function handleDocumentClick() {
  closeMenu()
}

function handleKeydown(event) {
  if (event.key === 'Escape') {
    closeMenu()
  }
}

onMounted(() => {
  window.addEventListener('resize', updateScrollState)
  window.addEventListener('scroll', closeMenu, true)
  document.addEventListener('click', handleDocumentClick)
  document.addEventListener('keydown', handleKeydown)
  loadSuppliers()
  loadSummary()
})

onBeforeUnmount(() => {
  if (searchTimer) clearTimeout(searchTimer)
  suppliersRequestId += 1
  summaryRequestId += 1
  window.removeEventListener('resize', updateScrollState)
  window.removeEventListener('scroll', closeMenu, true)
  document.removeEventListener('click', handleDocumentClick)
  document.removeEventListener('keydown', handleKeydown)
})
</script>
