<template>
  <section class="mx-auto w-full max-w-[1680px] p-space-md sm:p-space-xl">
    <div v-if="notice" class="mb-space-lg flex items-center justify-between gap-space-sm rounded-xl border border-outline-variant/40 bg-surface-container-lowest px-space-md py-space-sm shadow-sm" role="status">
      <div class="flex items-center gap-space-sm">
        <span class="material-symbols-outlined text-headline-md text-tertiary">check_circle</span>
        <p class="text-body-sm text-secondary">{{ notice }}</p>
      </div>
      <button class="rounded-lg p-1 text-secondary hover:text-on-surface" type="button" aria-label="Dismiss notification" @click="notice = ''">
        <span class="material-symbols-outlined text-headline-sm">close</span>
      </button>
    </div>

    <div class="mb-space-lg flex flex-col justify-between gap-space-md sm:flex-row sm:items-end">
      <div>
        <nav class="mb-1 flex flex-wrap items-center gap-1.5 text-label-md text-on-surface-variant" aria-label="Breadcrumb">
          <span>Operations</span>
          <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
          <span class="font-semibold text-on-surface">Intake &amp; Reception</span>
        </nav>
        <h1 class="text-headline-xl font-semibold tracking-tight text-on-surface">Vehicle Check-Ins</h1>
        <p class="mt-0.5 text-body-lg text-secondary">Manage vehicle arrivals, record initial conditions, and track check-in status across shop bays.</p>
      </div>
      <div class="flex shrink-0 items-center gap-space-sm self-start sm:self-auto">
        <button v-if="canExport" class="flex h-9 items-center gap-1.5 rounded-lg bg-surface-container-lowest px-space-md text-label-lg text-on-surface shadow-sm transition-colors hover:bg-surface-container-low disabled:cursor-not-allowed disabled:opacity-60" :disabled="exportLoading" type="button" @click="exportCsv">
          <span class="material-symbols-outlined text-headline-md text-secondary" :class="{ 'animate-spin': exportLoading }">{{ exportLoading ? 'progress_activity' : 'file_download' }}</span>{{ exportLoading ? 'Exporting...' : 'Export CSV' }}
        </button>
        <button v-if="canCreate" class="flex h-9 items-center gap-1.5 rounded-lg bg-primary px-space-lg text-label-lg font-medium text-on-primary shadow-sm transition-colors hover:bg-primary-container" type="button" @click="openCreate">
          <span class="material-symbols-outlined text-headline-md">add</span>+ New Check-In
        </button>
      </div>
    </div>

    <div class="mb-space-lg grid grid-cols-1 gap-gutter sm:grid-cols-2 lg:grid-cols-4">
      <MetricCard v-for="metric in metrics" :key="metric.label" :label="metric.label" :value="metric.value" :detail="metric.detail" :icon="metric.icon" :tone="metric.tone" />
    </div>

    <div class="mb-space-md rounded-xl bg-surface-container-lowest p-space-md shadow-sm">
      <div class="flex flex-col items-stretch justify-between gap-space-md lg:flex-row lg:items-center">
        <div class="relative flex-1 max-w-xl">
          <span class="material-symbols-outlined absolute left-3 top-1/2 -translate-y-1/2 text-headline-md text-secondary">search</span>
          <input
            ref="searchInput"
            v-model="search"
            class="h-9 w-full rounded-lg bg-surface-container-low pl-10 pr-10 text-body-sm text-on-surface placeholder:text-secondary transition-colors focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20"
            placeholder="Search check-in #, plate, customer, phone..."
            type="search"
            aria-label="Search check-ins"
          />
          <button v-if="search" class="absolute right-2.5 top-1/2 -translate-y-1/2 text-secondary hover:text-on-surface" type="button" aria-label="Clear search" @click="search = ''">
            <span class="material-symbols-outlined text-headline-md">close</span>
          </button>
        </div>
        <div class="flex flex-wrap items-center gap-space-sm">
          <select v-model="statusFilter" class="h-9 cursor-pointer appearance-none rounded-lg bg-surface-container-low pl-3 pr-8 text-body-sm text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20">
            <option value="">All Statuses</option>
            <option value="0">Awaiting</option>
            <option value="1">In Progress</option>
            <option value="2">Cancelled</option>
            <option value="3">Completed</option>
          </select>
          <select v-model="intakeTypeFilter" class="h-9 cursor-pointer appearance-none rounded-lg bg-surface-container-low pl-3 pr-8 text-body-sm text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20">
            <option value="">All Intake Types</option>
            <option value="0">Appointment</option>
            <option value="1">Walk-in</option>
          </select>
          <input v-model="dateFilter" class="h-9 rounded-lg bg-surface-container-low px-3 text-body-sm text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20" type="date" aria-label="Filter by date" />
          <button v-if="dateFilter" class="text-secondary hover:text-on-surface" type="button" aria-label="Clear date" @click="dateFilter = ''">
            <span class="material-symbols-outlined text-headline-md">close</span>
          </button>
          <button class="flex h-9 items-center gap-1 rounded-lg px-space-sm text-label-md text-secondary transition-colors hover:bg-surface-container-low hover:text-on-surface" type="button" @click="resetFilters">
            <span class="material-symbols-outlined text-headline-md">restart_alt</span>Reset
          </button>
        </div>
      </div>
    </div>

    <div class="overflow-hidden rounded-xl bg-surface-container-lowest shadow-sm">
      <div v-if="checkInsError" class="flex items-center justify-between gap-space-sm border-t border-outline-variant/30 bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container">
        <span>{{ checkInsError }}</span>
        <button class="rounded bg-surface-container-lowest px-space-sm py-1 text-label-md" type="button" @click="loadCheckIns">Retry</button>
      </div>

      <div class="relative">
        <div ref="tableScrollRef" class="table-scroll w-full overflow-x-auto" @scroll.passive="updateScrollState">
        <table class="w-full min-w-[1240px] border-collapse text-left">
          <thead class="bg-surface-container-low text-label-sm uppercase tracking-wider text-secondary">
            <tr>
              <th class="px-space-md py-3 font-semibold first:pl-space-lg">ID</th>
              <th class="px-space-md py-3 font-semibold">Vehicle</th>
              <th class="px-space-md py-3 font-semibold">License Plate</th>
              <th class="px-space-md py-3 font-semibold">Customer</th>
              <th class="px-space-md py-3 font-semibold">Mileage</th>
              <th class="px-space-md py-3 font-semibold">Fuel Tank</th>
              <th class="px-space-md py-3 font-semibold">Intake Source</th>
              <th class="px-space-md py-3 font-semibold">Received</th>
              <th class="px-space-md py-3 font-semibold">Completed</th>
              <th class="px-space-md py-3 font-semibold">Advisor</th>
              <th class="px-space-md py-3 font-semibold">Status</th>
              <th class="px-space-md py-3 text-right font-semibold last:pr-space-lg">Actions</th>
            </tr>
          </thead>
          <tbody v-if="loadingCheckIns" class="text-body-sm text-on-surface">
            <tr v-for="row in Math.min(pageSize, 5)" :key="row" class="border-t border-outline-variant/20">
              <td v-for="column in 12" :key="column" class="px-space-md py-4 first:pl-space-lg last:pr-space-lg">
                <div class="h-4 animate-pulse rounded bg-surface-container" :class="column === 1 ? 'w-40' : 'w-24'"></div>
              </td>
            </tr>
          </tbody>
          <tbody v-else-if="!checkInsError && visibleCheckIns.length" class="text-body-sm text-on-surface">
            <tr v-for="checkIn in visibleCheckIns" :key="checkIn.id" class="group border-t border-outline-variant/20 transition-colors hover:bg-surface-container-low/60">
              <td class="px-space-md py-3 first:pl-space-lg">
                <RouterLink class="font-headline-sm text-headline-sm text-primary-container hover:underline font-mono" :to="{ name: 'vehicle-check-in-details', params: { id: String(checkIn.id) } }">{{ checkIn.id }}</RouterLink>
              </td>
              <td class="px-space-md py-3">
                <div class="font-label-lg text-label-lg text-on-surface">{{ checkIn.vehicleName || '—' }}</div>
              </td>
              <td class="px-space-md py-3">
                <span class="rounded bg-surface-container px-2 py-1 font-mono text-[11px] font-semibold tracking-wider">{{ checkIn.licensePlate || '—' }}</span>
              </td>
              <td class="px-space-md py-3">
                <div class="font-label-lg text-label-lg">{{ checkIn.customerName || '—' }}</div>
                <div class="text-[11px] text-outline font-mono">{{ checkIn.customerPhone || '' }}</div>
              </td>
              <td class="px-space-md py-3 font-mono text-[12px] font-medium">{{ formatConfiguredDistance(checkIn.mileage) }}</td>
              <td class="px-space-md py-3">
                <span class="font-label-sm text-label-sm text-on-surface-variant font-medium">{{ fuelLevelLabel(checkIn.fuelLevel) }}</span>
              </td>
              <td class="px-space-md py-3">
                <span class="px-2 py-0.5 rounded-full text-label-sm font-medium" :class="checkIn.intakeType === 'Appointment' ? 'bg-primary-fixed text-on-primary-fixed' : 'bg-surface-container text-on-surface-variant'">{{ checkIn.intakeType }}</span>
              </td>
              <td class="px-space-md py-3 whitespace-nowrap text-on-surface-variant">{{ formatDateTime(checkIn.received) }}</td>
              <td class="px-space-md py-3 whitespace-nowrap">
                <span v-if="checkIn.completedAt" class="text-on-surface-variant">{{ formatDateTime(checkIn.completedAt) }}</span>
                <span v-else class="text-outline">—</span>
              </td>
              <td class="px-space-md py-3 whitespace-nowrap">
                <span class="font-label-sm text-label-sm">{{ checkIn.advisor || '—' }}</span>
              </td>
              <td class="px-space-md py-3">
                <span class="inline-flex items-center gap-1 px-2 py-0.5 rounded-full text-label-sm font-semibold" :class="statusClass(checkIn.status)">
                  {{ statusLabel(checkIn.status) }}
                </span>
              </td>
              <td class="px-space-md py-3 text-right last:pr-space-lg">
                <div class="flex items-center justify-end gap-1">
                  <button v-if="canEdit" class="px-2 py-1 rounded bg-primary-fixed text-on-primary-fixed hover:bg-primary-fixed-dim font-label-sm text-label-sm" type="button" @click="openEdit(checkIn)">Edit</button>
                  <button class="px-2 py-1 rounded bg-surface-container-high hover:bg-surface-container text-on-surface font-label-sm text-label-sm" type="button" @click="viewCheckIn(checkIn)">Details</button>
                </div>
              </td>
            </tr>
          </tbody>
          <tbody v-else>
            <tr><td colspan="12" class="px-4 py-12 text-center">
              <span class="mx-auto mb-3 flex h-12 w-12 items-center justify-center rounded-full bg-surface-container-low text-secondary"><span class="material-symbols-outlined text-[24px]">search_off</span></span>
              <p class="text-headline-sm font-semibold text-on-surface">No check-ins match your criteria</p>
              <p class="mt-1 text-body-sm text-secondary">Try adjusting your search terms or clearing active filters.</p>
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
        <span>Showing <strong class="font-medium text-on-surface">{{ checkIns.length ? (page - 1) * pageSize + 1 : 0 }} - {{ (page - 1) * pageSize + checkIns.length }}</strong> of <strong class="font-medium text-on-surface">{{ totalCount }}</strong> check-ins</span>
        <div class="flex items-center gap-space-md">
          <label class="flex items-center gap-1.5">Rows per page:
            <select v-model.number="pageSize" class="cursor-pointer rounded bg-surface-container-lowest py-1 pl-2 pr-5 font-medium text-on-surface focus:outline-none">
              <option :value="10">10</option><option :value="20">20</option><option :value="50">50</option>
            </select>
          </label>
          <div class="inline-flex items-center gap-1">
            <button class="flex h-7 w-7 items-center justify-center rounded hover:bg-surface-container-lowest disabled:opacity-40" :disabled="page <= 1" aria-label="First check-ins page" type="button" @click="page = 1"><span class="material-symbols-outlined text-headline-sm">first_page</span></button>
            <button class="flex h-7 w-7 items-center justify-center rounded hover:bg-surface-container-lowest disabled:opacity-40" :disabled="page <= 1" aria-label="Previous page" type="button" @click="page -= 1"><span class="material-symbols-outlined text-headline-sm">chevron_left</span></button>
            <span class="px-2 text-label-sm text-on-surface">Page {{ page }} of {{ totalPages }}</span>
            <button class="flex h-7 w-7 items-center justify-center rounded hover:bg-surface-container-lowest disabled:opacity-40" :disabled="page >= totalPages" aria-label="Next page" type="button" @click="page += 1"><span class="material-symbols-outlined text-headline-sm">chevron_right</span></button>
            <button class="flex h-7 w-7 items-center justify-center rounded hover:bg-surface-container-lowest disabled:opacity-40" :disabled="page >= totalPages" aria-label="Last check-ins page" type="button" @click="page = totalPages"><span class="material-symbols-outlined text-headline-sm">last_page</span></button>
          </div>
        </div>
      </div>
    </div>

    <!-- Create / Edit Check-In Modal -->
    <CheckInFormModal
      :open="formOpen && canManage"
      :check-in="editingCheckIn"
      @close="formOpen = false"
      @saved="handleSaved"
    />
  </section>
</template>

<script setup>
import { computed, nextTick, onBeforeUnmount, onMounted, ref, watch } from 'vue'
import { useRouter } from 'vue-router'
import http from '../api/http.js'
import { toErrorMessage } from '../api/auth.js'
import { toast } from '../composables/useToast.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'
import { formatDateTime as formatConfiguredDateTime } from '../utils/dateTime.js'
import { formatDistance as formatConfiguredDistance } from '../utils/format.js'
import MetricCard from '../components/ui/MetricCard.vue'
import CheckInFormModal from '../components/checkins/CheckInFormModal.vue'

const notice = ref('')
const router = useRouter()
const { hasPermission } = useCurrentUser()
const canExport = computed(() => hasPermission(PERMISSIONS.VehicleCheckInsExport))
const canCreate = computed(() => hasPermission(PERMISSIONS.VehicleCheckInsCreate))
const canEdit = computed(() => hasPermission(PERMISSIONS.VehicleCheckInsEdit))
const canManage = computed(() => canCreate.value || canEdit.value)
const checkIns = ref([])
const loadingCheckIns = ref(false)
const checkInsError = ref('')
const stats = ref({ totalCheckIns: 0, todayCheckIns: 0, awaitingCheckIns: 0, completedToday: 0 })
const search = ref('')
const statusFilter = ref('')
const intakeTypeFilter = ref('')
const dateFilter = ref('')
const page = ref(1)
const pageSize = ref(10)
const totalCount = ref(0)
const formOpen = ref(false)
const editingCheckIn = ref(null)
const exportLoading = ref(false)

const tableScrollRef = ref(null)
const canScrollLeft = ref(false)
const canScrollRight = ref(false)

function updateScrollState() {
  const el = tableScrollRef.value
  if (!el) {
    canScrollLeft.value = false
    canScrollRight.value = false
    return
  }
  canScrollLeft.value = el.scrollLeft > 4
  canScrollRight.value = el.scrollLeft + el.clientWidth < el.scrollWidth - 4
}

function scrollTable(direction) {
  const el = tableScrollRef.value
  if (!el) return
  el.scrollTo({ left: direction < 0 ? 0 : el.scrollWidth, behavior: 'smooth' })
}

const metrics = computed(() => [
  { label: 'Total Check-Ins', value: stats.value.totalCheckIns, detail: 'Across all dates', icon: 'assignment', tone: 'blue' },
  { label: 'Awaiting Inspection', value: stats.value.awaitingCheckIns, detail: 'In queue', icon: 'schedule', tone: 'slate' },
  { label: 'Completed Today', value: stats.value.completedToday, detail: 'Dispatched today', icon: 'check_circle', tone: 'green' },
  { label: 'Today Check-Ins', value: stats.value.todayCheckIns, detail: 'Received today', icon: 'today', tone: 'blue' },
])

const visibleCheckIns = computed(() => checkIns.value)
const totalPages = computed(() => Math.max(1, Math.ceil(totalCount.value / pageSize.value)))

watch([page, pageSize, statusFilter, intakeTypeFilter, dateFilter], () => {
  loadCheckIns()
})
watch(search, () => {
  page.value = 1
  loadCheckIns()
})

function fuelLevelLabel(level) {
  return { 0: 'Empty', 1: '1/4', 2: '1/2', 3: '3/4', 4: 'Full' }[level] ?? level
}

function statusLabel(status) {
  return { 0: 'Awaiting', 1: 'In Progress', 2: 'Cancelled', 3: 'Completed' }[status] ?? status
}

function statusClass(status) {
  if (status === 3) return 'bg-tertiary-fixed text-on-tertiary-fixed'
  if (status === 1) return 'bg-primary-fixed text-primary'
  if (status === 2) return 'bg-error-container text-on-error-container'
  return 'bg-secondary-fixed-dim text-on-secondary-fixed'
}

function formatDateTime(value) {
  return formatConfiguredDateTime(value)
}

async function loadStats() {
  try {
    const response = await http.get('/vehicle-check-ins/stats')
    const payload = response.data?.Data ?? response.data?.data ?? response.data
    stats.value = {
      totalCheckIns: payload?.totalCheckIns ?? payload?.TotalCheckIns ?? 0,
      todayCheckIns: payload?.todayCheckIns ?? payload?.TodayCheckIns ?? 0,
      awaitingCheckIns: payload?.awaitingCheckIns ?? payload?.AwaitingCheckIns ?? 0,
      completedToday: payload?.completedToday ?? payload?.CompletedToday ?? 0,
    }
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to load stats.'))
  }
}

async function loadCheckIns() {
  loadingCheckIns.value = true
  checkInsError.value = ''
  try {
    const params = {
      page: page.value,
      pageSize: pageSize.value,
    }
    if (statusFilter.value !== '') params.status = Number(statusFilter.value)
    if (intakeTypeFilter.value !== '') params.intakeType = Number(intakeTypeFilter.value)
    if (dateFilter.value) params.date = dateFilter.value
    const searchTerm = search.value.trim()
    if (searchTerm) params.searchTerm = searchTerm

    const endpoint = searchTerm ? '/vehicle-check-ins/search' : '/vehicle-check-ins'
    const response = await http.get(endpoint, { params })
    const payload = response.data?.Data ?? response.data?.data ?? response.data
    const records = Array.isArray(payload) ? payload : (payload?.data ?? payload?.Data ?? [])
    checkIns.value = records
    totalCount.value = response.data?.TotalCount ?? response.data?.totalCount ?? records.length
    await nextTick()
    updateScrollState()
  } catch (error) {
    checkIns.value = []
    totalCount.value = 0
    checkInsError.value = toErrorMessage(error, 'Unable to load check-ins.')
  } finally {
    loadingCheckIns.value = false
  }
}

function resetFilters() {
  search.value = ''
  statusFilter.value = ''
  intakeTypeFilter.value = ''
  dateFilter.value = ''
  page.value = 1
}

function openCreate() {
  if (!canManage.value) return
  editingCheckIn.value = null
  formOpen.value = true
}

function openEdit(checkIn) {
  if (!canManage.value) return
  editingCheckIn.value = checkIn
  formOpen.value = true
}

async function handleSaved() {
  await Promise.all([loadCheckIns(), loadStats()])
}

function viewCheckIn(checkIn) {
  const id = checkIn?.id ?? checkIn?.Id
  if (!id) return
  router.push({ name: 'vehicle-check-in-details', params: { id: String(id) } })
}

async function exportCsv() {
  if (!canExport.value || exportLoading.value) return
  exportLoading.value = true
  try {
    const params = {}
    if (statusFilter.value !== '') params.status = Number(statusFilter.value)
    if (intakeTypeFilter.value !== '') params.intakeType = Number(intakeTypeFilter.value)
    if (dateFilter.value) params.date = dateFilter.value
    const searchTerm = search.value.trim()
    if (searchTerm) params.searchTerm = searchTerm

    const response = await http.get('/vehicle-check-ins/export/csv', { params, responseType: 'blob' })
    const contentDisposition = response.headers['content-disposition'] || ''
    const fileNameMatch = contentDisposition.match(/filename\*?=(?:UTF-8''|")?([^";]+)"?/i)
    const fileName = fileNameMatch?.[1] ? decodeURIComponent(fileNameMatch[1]) : 'vehicle-check-ins.csv'
    const url = URL.createObjectURL(response.data)
    const link = document.createElement('a')
    link.href = url
    link.download = fileName
    document.body.appendChild(link)
    link.click()
    link.remove()
    URL.revokeObjectURL(url)
    toast.success('Check-ins exported.')
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to export check-ins.'))
  } finally {
    exportLoading.value = false
  }
}

onMounted(async () => {
  loadStats()
  window.addEventListener('resize', updateScrollState)
  await loadCheckIns()
})

onBeforeUnmount(() => {
  window.removeEventListener('resize', updateScrollState)
})
</script>
