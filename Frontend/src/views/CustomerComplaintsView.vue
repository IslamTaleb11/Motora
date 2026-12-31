<template>
  <section class="mx-auto w-full max-w-[1680px] p-space-md sm:p-space-xl">
    <div v-if="notice" class="mb-space-lg flex items-center justify-between gap-space-sm rounded-lg border border-outline-variant/50 bg-surface-container-lowest px-space-md py-space-sm shadow-sm" role="status">
      <div class="flex items-center gap-space-sm">
        <span class="material-symbols-outlined flex h-6 w-6 items-center justify-center rounded-full bg-tertiary-fixed text-[16px] text-on-tertiary-fixed">check_circle</span>
        <p class="text-body-sm text-secondary"><strong class="font-semibold text-on-surface">Catalog updated:</strong> {{ notice }}</p>
      </div>
      <button class="rounded-lg p-1 text-secondary hover:text-on-surface" type="button" aria-label="Dismiss notification" @click="notice = ''"><span class="material-symbols-outlined text-headline-sm">close</span></button>
    </div>

    <div class="mb-space-lg flex flex-col justify-between gap-space-md pb-space-sm md:flex-row md:items-end">
      <div>
        <nav class="mb-1 flex flex-wrap items-center gap-space-xs text-label-md text-on-surface-variant" aria-label="Breadcrumb">
          <span>Operations</span><span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
          <span>Master Catalog</span><span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
          <span class="font-semibold text-on-surface">Customer Complaints</span>
        </nav>
        <h1 class="text-headline-xl font-semibold tracking-tight text-on-surface">Customer Complaints</h1>
        <p class="mt-1 text-body-lg text-secondary">Manage and track standard customer complaint templates for intake and diagnostic tagging.</p>
      </div>
      <div class="flex shrink-0 items-center gap-space-sm">
        <button v-if="canExport" class="flex h-9 items-center gap-1.5 rounded-lg border border-outline-variant/60 bg-surface-container-lowest px-space-md text-label-lg font-medium text-on-surface shadow-sm transition-colors hover:bg-surface-container disabled:cursor-not-allowed disabled:opacity-60" :disabled="exportLoading" type="button" @click="exportCsv">
          <span class="material-symbols-outlined text-headline-md text-secondary" :class="{ 'animate-spin': exportLoading }">{{ exportLoading ? 'progress_activity' : 'download' }}</span>{{ exportLoading ? 'Exporting...' : 'Export CSV' }}
        </button>
        <button v-if="canCreate" class="flex h-9 items-center gap-1.5 rounded-lg bg-primary px-space-md text-label-lg font-medium text-on-primary shadow-sm transition-colors hover:bg-primary-container" type="button" @click="openCreate">
          <span class="material-symbols-outlined text-headline-md">add</span>Add Complaint
        </button>
      </div>
    </div>

    <div class="mb-space-lg flex flex-col gap-space-lg rounded-xl bg-surface-container-lowest p-space-lg shadow-sm sm:flex-row sm:items-center sm:justify-between">
      <div class="flex items-center gap-space-md">
        <span class="material-symbols-outlined flex h-10 w-10 shrink-0 items-center justify-center rounded-xl bg-primary-fixed/40 text-primary">rule_folder</span>
        <div>
          <p class="text-label-sm font-semibold uppercase tracking-wider text-secondary">Complaint catalog</p>
          <p class="mt-0.5 text-body-sm text-secondary">Templates available for customer intake</p>
        </div>
      </div>
      <div class="grid grid-cols-3 gap-space-md sm:min-w-[420px] sm:gap-space-lg">
        <div class="border-l border-outline-variant/40 pl-space-md">
          <p class="text-label-sm font-semibold uppercase tracking-wider text-secondary">Total</p>
          <p class="mt-0.5 text-headline-lg font-semibold tracking-tight text-on-surface">{{ countDisplay(counts.all) }}</p>
        </div>
        <div class="border-l border-outline-variant/40 pl-space-md">
          <p class="text-label-sm font-semibold uppercase tracking-wider text-secondary">Active</p>
          <p class="mt-0.5 text-headline-lg font-semibold tracking-tight text-tertiary">{{ countDisplay(counts.active) }}</p>
        </div>
        <div class="border-l border-outline-variant/40 pl-space-md">
          <p class="text-label-sm font-semibold uppercase tracking-wider text-secondary">Archived</p>
          <p class="mt-0.5 text-headline-lg font-semibold tracking-tight text-on-surface">{{ countDisplay(counts.inactive) }}</p>
        </div>
      </div>
      <div class="min-w-36 sm:max-w-44 sm:flex-1">
        <div class="mb-1.5 flex items-center justify-between text-label-sm">
          <span class="font-medium text-secondary">Active availability</span>
          <span class="font-semibold text-primary">{{ counts.all === null ? '—' : `${availability}%` }}</span>
        </div>
        <div class="h-2 overflow-hidden rounded-full bg-surface-container">
          <div class="h-full rounded-full bg-primary transition-[width]" :style="{ width: `${availability}%` }"></div>
        </div>
      </div>
    </div>

    <div class="mb-space-lg flex flex-col items-stretch justify-between gap-space-md rounded-xl bg-surface-container-lowest p-space-md shadow-sm lg:flex-row lg:items-center">
      <div class="flex flex-col gap-space-sm sm:flex-row sm:items-center">
        <div class="relative w-full sm:w-[min(32rem,48vw)]">
          <span class="material-symbols-outlined absolute left-3 top-1/2 -translate-y-1/2 text-headline-md text-secondary">search</span>
          <input ref="searchInput" v-model="search" class="h-9 w-full rounded-lg border border-outline-variant/40 bg-surface-container-low pl-9 pr-14 text-body-sm text-on-surface placeholder:text-secondary transition-all focus:border-primary focus:outline-none focus:ring-1 focus:ring-primary" placeholder="Search complaints by name or description..." type="search" aria-label="Search complaints" />
          <kbd class="absolute right-2.5 top-1/2 -translate-y-1/2 rounded border border-outline-variant/50 bg-surface-container-lowest px-1.5 py-0.5 text-label-sm text-secondary shadow-sm">/</kbd>
        </div>
        <div class="inline-flex self-start rounded-lg border border-outline-variant/40 bg-surface-container-low p-0.5" role="group" aria-label="Filter complaints by status">
          <button v-for="tab in statusTabs" :key="tab.value" class="rounded px-space-md py-1 text-label-md transition-colors" :class="statusFilter === tab.value ? 'bg-surface-container-lowest font-semibold text-primary shadow-sm' : 'font-medium text-secondary hover:text-on-surface'" type="button" @click="setStatus(tab.value)">{{ tab.label }} ({{ countDisplay(tab.count) }})</button>
        </div>
      </div>
      <button class="flex h-8 shrink-0 items-center justify-center gap-1 rounded-lg px-space-sm text-label-md font-medium text-secondary transition-colors hover:bg-surface-container-low hover:text-on-surface" type="button" @click="resetFilters"><span class="material-symbols-outlined text-[16px]">restart_alt</span>Reset Filters</button>
    </div>

    <div v-if="loadError || countError" class="mb-space-md flex items-center justify-between gap-space-md rounded-xl border border-error/30 bg-error-container px-space-md py-3 text-body-sm text-on-error-container" role="alert">
      <span>{{ loadError || countError }}</span>
      <button class="shrink-0 rounded-lg bg-surface-container-lowest px-space-md py-1.5 text-label-lg text-on-surface" type="button" @click="loadPageData">Retry</button>
    </div>

    <div class="overflow-hidden rounded-xl bg-surface-container-lowest shadow-sm">
      <div v-if="loading" class="flex items-center justify-center gap-space-sm px-space-lg py-space-xl text-body-sm text-secondary" role="status">
        <span class="material-symbols-outlined animate-spin text-headline-md text-primary">progress_activity</span>Loading complaints...
      </div>
      <ScrollableTable v-else-if="visibleComplaints.length">
        <table class="w-full min-w-[760px] border-collapse text-left">
          <thead>
            <tr class="border-b border-outline-variant/30 bg-surface-container-low/70 text-label-sm uppercase tracking-wider text-secondary">
              <th class="w-28 px-space-lg py-3 font-semibold">ID</th>
              <th class="w-72 px-space-lg py-3 font-semibold">Complaint Name</th>
              <th class="px-space-lg py-3 font-semibold">Description</th>
              <th class="w-32 px-space-lg py-3 font-semibold">Status</th>
              <th v-if="canManage" class="w-24 px-space-lg py-3 text-right font-semibold">Actions</th>
            </tr>
          </thead>
          <tbody class="divide-y divide-outline-variant/20 text-body-sm text-on-surface">
            <tr v-for="complaint in visibleComplaints" :key="complaint.id" class="group transition-colors hover:bg-surface-container-low/50">
              <td class="whitespace-nowrap px-space-lg py-3.5"><span class="rounded border border-outline-variant/40 bg-surface-container-high/50 px-2 py-0.5 font-mono text-[11px] font-medium text-secondary">{{ complaint.id }}</span></td>
              <td class="px-space-lg py-3.5"><span class="text-headline-sm font-semibold tracking-tight text-on-surface">{{ complaint.name }}</span></td>
              <td class="max-w-md px-space-lg py-3.5 text-on-surface-variant">
                <div class="flex items-start gap-2">
                  <span :class="expandedIds.has(complaint.id) ? '' : 'line-clamp-1'">{{ complaint.description }}</span>
                  <button class="shrink-0 font-label-sm text-label-sm font-semibold text-primary hover:underline" type="button" :aria-expanded="expandedIds.has(complaint.id)" @click="toggleDescription(complaint.id)">{{ expandedIds.has(complaint.id) ? 'Less' : 'View' }}</button>
                </div>
              </td>
              <td class="whitespace-nowrap px-space-lg py-3.5">
                <span class="inline-flex items-center gap-1.5 rounded-full border px-2 py-0.5 text-label-md font-semibold" :class="complaint.active ? 'border-tertiary/20 bg-tertiary-fixed/30 text-tertiary' : 'border-outline-variant/40 bg-surface-container text-secondary'">
                  <span class="h-1.5 w-1.5 rounded-full" :class="complaint.active ? 'bg-tertiary' : 'bg-secondary'"></span>{{ complaint.active ? 'Active' : 'Inactive' }}
                </span>
              </td>
              <td v-if="canManage" class="whitespace-nowrap px-space-lg py-3.5 text-right">
                <div class="flex items-center justify-end gap-1">
                  <button class="rounded-lg p-1.5 text-secondary transition-colors hover:bg-surface-container hover:text-primary" type="button" :aria-label="`Edit ${complaint.name}`" title="Edit Complaint" @click="openEdit(complaint)"><span class="material-symbols-outlined text-headline-md">edit</span></button>
                  <button v-if="complaint.active" class="rounded-lg p-1.5 text-secondary transition-colors hover:bg-error-container/40 hover:text-error" type="button" :aria-label="`Deactivate ${complaint.name}`" title="Deactivate Complaint" @click="openDeactivate(complaint)"><span class="material-symbols-outlined text-headline-md">block</span></button>
                  <button v-else class="rounded-lg p-1.5 text-secondary transition-colors hover:bg-tertiary-fixed/30 hover:text-tertiary" type="button" :aria-label="`Reactivate ${complaint.name}`" title="Reactivate Complaint" @click="activateComplaint(complaint)"><span class="material-symbols-outlined text-headline-md">check_circle</span></button>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </ScrollableTable>
      <div v-else-if="!loading && !loadError" class="flex flex-col items-center justify-center px-space-lg py-16 text-center">
        <div class="mb-3 flex h-12 w-12 items-center justify-center rounded-full bg-surface-container-low text-secondary"><span class="material-symbols-outlined text-[24px]">search_off</span></div>
        <h2 class="mb-1 text-headline-sm font-semibold text-on-surface">No complaints match your search</h2>
        <p class="mb-space-md max-w-sm text-body-md text-secondary">No complaint catalog items match the query. Try adjusting keywords or clearing active filters.</p>
        <button class="h-8 rounded-lg bg-surface-container px-space-md text-label-lg font-medium text-on-surface transition-colors hover:bg-surface-container-high" type="button" @click="resetFilters">Clear All Filters</button>
      </div>

      <div class="flex flex-col items-center justify-between gap-space-sm border-t border-outline-variant/30 bg-surface-container-low/40 px-space-lg py-space-sm text-label-md text-secondary sm:flex-row">
        <div class="flex items-center gap-space-md">
          <span>Showing <strong class="font-semibold text-on-surface">{{ displayStart }}–{{ displayEnd }}</strong> of <strong class="font-semibold text-on-surface">{{ countDisplay(resultCount) }}</strong> complaints</span>
          <label class="hidden items-center gap-1.5 sm:flex">Rows per page:
            <select v-model.number="pageSize" class="h-7 rounded border border-outline-variant/50 bg-surface-container-lowest px-1.5 text-label-md text-on-surface focus:border-primary focus:outline-none">
              <option :value="10">10</option><option :value="25">25</option><option :value="50">50</option>
            </select>
          </label>
        </div>
        <div class="flex items-center gap-1">
          <button class="flex h-8 w-8 items-center justify-center rounded border border-outline-variant/40 bg-surface-container-lowest text-secondary transition-colors hover:bg-surface-container hover:text-on-surface disabled:opacity-40" type="button" aria-label="First complaints page" :disabled="page === 1" @click="page = 1"><span class="material-symbols-outlined text-headline-sm">first_page</span></button>
          <button class="h-8 rounded border border-outline-variant/40 bg-surface-container-lowest px-2.5 text-label-md font-medium text-secondary transition-colors hover:bg-surface-container hover:text-on-surface disabled:opacity-40" type="button" :disabled="page === 1" @click="page -= 1">Previous</button>
          <button v-for="pageNumber in totalPages" :key="pageNumber" class="h-8 w-8 rounded text-center font-medium transition-colors" :class="page === pageNumber ? 'bg-primary text-on-primary' : 'border border-outline-variant/40 bg-surface-container-lowest text-on-surface hover:bg-surface-container'" type="button" :aria-label="`Page ${pageNumber}`" :aria-current="page === pageNumber ? 'page' : undefined" @click="page = pageNumber">{{ pageNumber }}</button>
          <button class="h-8 rounded border border-outline-variant/40 bg-surface-container-lowest px-2.5 text-label-md font-medium text-on-surface transition-colors hover:bg-surface-container disabled:opacity-40" type="button" :disabled="page >= totalPages" @click="page += 1">Next</button>
          <button class="flex h-8 w-8 items-center justify-center rounded border border-outline-variant/40 bg-surface-container-lowest text-secondary transition-colors hover:bg-surface-container hover:text-on-surface disabled:opacity-40" type="button" aria-label="Last complaints page" :disabled="page >= totalPages" @click="page = totalPages"><span class="material-symbols-outlined text-headline-sm">last_page</span></button>
        </div>
      </div>
    </div>

    <div v-if="formModalOpen && canManage" class="fixed inset-0 z-[80] flex items-center justify-center bg-inverse-surface/40 p-4 backdrop-blur-sm" role="dialog" aria-modal="true" aria-labelledby="complaint-modal-title" @click.self="closeForm">
      <section class="flex max-h-[90vh] w-full max-w-lg flex-col overflow-hidden rounded-xl border border-outline-variant/50 bg-surface-container-lowest shadow-xl">
        <header class="flex items-center justify-between gap-space-md border-b border-outline-variant/30 px-space-lg py-space-md">
          <div><h2 id="complaint-modal-title" class="text-headline-md font-semibold text-on-surface">{{ editingId ? 'Edit Complaint' : 'Add Complaint' }}</h2><p class="mt-0.5 text-body-sm text-secondary">Create a standard complaint catalog item for repair order intake.</p></div>
          <button class="rounded-lg p-1 text-secondary transition-colors hover:bg-surface-container hover:text-on-surface disabled:opacity-50" type="button" aria-label="Close dialog" :disabled="savingComplaint" @click="closeForm"><span class="material-symbols-outlined">close</span></button>
        </header>
        <form class="space-y-space-md overflow-y-auto p-space-lg" @submit.prevent="saveComplaint">
          <p v-if="formError" class="rounded-lg bg-error-container px-space-md py-2 text-body-sm text-on-error-container" role="alert">{{ formError }}</p>
          <label class="block text-label-md font-semibold uppercase tracking-wider text-on-surface" for="complaint-name">Complaint name <span class="text-error">*</span>
            <input id="complaint-name" v-model.trim="form.name" class="mt-1.5 h-10 w-full rounded-lg border border-outline-variant/50 bg-surface-container-low px-space-md text-body-md font-normal normal-case tracking-normal text-on-surface outline-none focus:border-primary focus:ring-1 focus:ring-primary disabled:opacity-60" :disabled="savingComplaint" maxlength="120" required placeholder="e.g. Brake Squeal on Deceleration" />
          </label>
          <label class="block text-label-md font-semibold uppercase tracking-wider text-on-surface" for="complaint-description">Description <span class="font-normal normal-case tracking-normal text-secondary">(optional)</span>
            <textarea id="complaint-description" v-model.trim="form.description" class="mt-1.5 min-h-28 w-full resize-y rounded-lg border border-outline-variant/50 bg-surface-container-low p-space-md text-body-md font-normal normal-case tracking-normal text-on-surface outline-none focus:border-primary focus:ring-1 focus:ring-primary disabled:opacity-60" :disabled="savingComplaint" maxlength="1000" placeholder="Describe the symptoms reported by the customer..."></textarea>
          </label>
          <div class="flex justify-end gap-space-sm border-t border-outline-variant/30 pt-space-md">
            <button class="h-9 rounded-lg bg-surface-container-low px-space-md text-label-lg text-on-surface hover:bg-surface-container disabled:opacity-50" :disabled="savingComplaint" type="button" @click="closeForm">Cancel</button>
            <button class="flex h-9 items-center gap-1.5 rounded-lg bg-primary px-space-lg text-label-lg font-semibold text-on-primary hover:bg-primary-container disabled:cursor-not-allowed disabled:opacity-60" :disabled="savingComplaint" type="submit"><span class="material-symbols-outlined text-headline-sm" :class="{ 'animate-spin': savingComplaint }">{{ savingComplaint ? 'progress_activity' : 'save' }}</span>{{ savingComplaint ? 'Saving...' : editingId ? 'Save Changes' : 'Save Complaint' }}</button>
          </div>
        </form>
      </section>
    </div>

    <div v-if="complaintToDeactivate && canEdit" class="fixed inset-0 z-[80] flex items-center justify-center bg-inverse-surface/40 p-4 backdrop-blur-sm" role="dialog" aria-modal="true" aria-labelledby="deactivate-title" @click.self="closeDeactivate">
      <section class="w-full max-w-md rounded-xl border border-outline-variant/50 bg-surface-container-lowest p-space-lg shadow-xl">
        <div class="flex items-start gap-space-md">
          <span class="material-symbols-outlined flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-error-container text-error">warning</span>
          <div><h2 id="deactivate-title" class="text-headline-md font-semibold text-on-surface">Inactivate Complaint?</h2><p class="mt-1 text-body-md text-secondary">“{{ complaintToDeactivate.name }}” will no longer be available for new customer intake. Existing repair-order records will be retained.</p></div>
        </div>
        <p v-if="deleteError" class="mt-space-md rounded-lg bg-error-container px-space-md py-2 text-body-sm text-on-error-container" role="alert">{{ deleteError }}</p>
        <div class="mt-space-lg flex justify-end gap-space-sm">
          <button class="h-9 rounded-lg bg-surface-container-low px-space-md text-label-lg text-on-surface hover:bg-surface-container disabled:opacity-50" :disabled="deletingComplaint" type="button" @click="closeDeactivate">Cancel</button>
          <button class="flex h-9 items-center gap-1.5 rounded-lg bg-error px-space-md text-label-lg font-semibold text-on-error hover:opacity-90 disabled:cursor-not-allowed disabled:opacity-60" :disabled="deletingComplaint" type="button" @click="deactivateComplaint"><span class="material-symbols-outlined text-headline-sm" :class="{ 'animate-spin': deletingComplaint }">{{ deletingComplaint ? 'progress_activity' : 'block' }}</span>{{ deletingComplaint ? 'Inactivating...' : 'Inactivate Complaint' }}</button>
        </div>
      </section>
    </div>
  </section>
</template>

<script setup>
import { computed, onBeforeUnmount, onMounted, reactive, ref, watch } from 'vue'
import http from '../api/http.js'
import { toErrorMessage } from '../api/auth.js'
import { toast } from '../composables/useToast.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'

const { hasPermission } = useCurrentUser()
const canCreate = computed(() => hasPermission(PERMISSIONS.CustomerComplaintsCreate))
const canEdit = computed(() => hasPermission(PERMISSIONS.CustomerComplaintsEdit))
const canManage = computed(() => canCreate.value || canEdit.value)
const canExport = computed(() => hasPermission(PERMISSIONS.CustomerComplaintsExport))
const complaints = ref([])
const search = ref('')
const searchInput = ref(null)
const statusFilter = ref('all')
const page = ref(1)
const pageSize = ref(10)
const searchResultCount = ref(null)
const exportLoading = ref(false)
const counts = ref({ all: null, active: null, inactive: null })
const loading = ref(false)
const loadError = ref('')
const countError = ref('')
const formModalOpen = ref(false)
const savingComplaint = ref(false)
const formError = ref('')
const editingId = ref('')
const complaintToDeactivate = ref(null)
const deletingComplaint = ref(false)
const deleteError = ref('')
const notice = ref('')
const expandedIds = ref(new Set())
const form = reactive({ name: '', description: '' })
let complaintsRequestId = 0
let searchLoadTimer = null

const activeCount = computed(() => counts.value.active)
const inactiveCount = computed(() => counts.value.inactive)
const availability = computed(() => counts.value.all > 0 && counts.value.active !== null
  ? Math.round(counts.value.active / counts.value.all * 100)
  : 0)
const statusTabs = computed(() => [
  { label: 'All', value: 'all', count: counts.value.all },
  { label: 'Active', value: 'active', count: activeCount.value },
  { label: 'Inactive', value: 'inactive', count: inactiveCount.value },
])
const filteredComplaints = computed(() => {
  const query = search.value.trim().toLocaleLowerCase()
  return complaints.value.filter((complaint) => !query
    || `${complaint.id} ${complaint.name} ${complaint.description}`.toLocaleLowerCase().includes(query))
})
const selectedCount = computed(() => statusFilter.value === 'active'
  ? counts.value.active
  : statusFilter.value === 'inactive'
    ? counts.value.inactive
    : counts.value.all)
const resultCount = computed(() => search.value.trim() && searchResultCount.value !== null
  ? searchResultCount.value
  : selectedCount.value)
const totalPages = computed(() => Math.max(1, Math.ceil((resultCount.value ?? 0) / pageSize.value)))
const visibleComplaints = computed(() => filteredComplaints.value)
const displayStart = computed(() => visibleComplaints.value.length ? (page.value - 1) * pageSize.value + 1 : 0)
const displayEnd = computed(() => visibleComplaints.value.length ? displayStart.value + visibleComplaints.value.length - 1 : 0)

watch([page, pageSize, statusFilter], scheduleLoadComplaints)
watch(search, (nextSearch, previousSearch) => {
  searchResultCount.value = null
  if (page.value !== 1) page.value = 1
  if (previousSearch.trim() && !nextSearch.trim()) loadCounts()
  scheduleLoadComplaints()
})
watch(totalPages, (lastPage) => { if (page.value > lastPage) page.value = lastPage })

function countDisplay(count) {
  return count === null || count === undefined ? '—' : Number(count).toLocaleString()
}

function unwrapPayload(data) {
  let payload = data
  for (let depth = 0; depth < 3 && payload && !Array.isArray(payload); depth += 1) {
    const nested = payload.Data ?? payload.data
    if (!nested || typeof nested !== 'object') break
    payload = nested
  }
  return payload
}

function getRecords(payload) {
  if (Array.isArray(payload)) return payload
  for (const key of ['items', 'Items', 'complaints', 'Complaints', 'records', 'Records', 'results', 'Results']) {
    if (Array.isArray(payload?.[key])) return payload[key]
  }
  return null
}

function getValue(record, keys, fallback = null) {
  for (const key of keys) {
    if (record?.[key] !== null && record?.[key] !== undefined) return record[key]
  }
  return fallback
}

function normalizeComplaint(record, index) {
  const rawActive = getValue(record, ['isActive', 'IsActive', 'active', 'Active'], null)
  const rawStatus = getValue(record, ['status', 'Status'], '')
  const active = typeof rawActive === 'boolean'
    ? rawActive
    : rawActive !== null
      ? ['true', '1', 'active'].includes(String(rawActive).toLowerCase())
      : !['inactive', 'deactivated', '0', 'false'].includes(String(rawStatus).toLowerCase())
  return {
    id: String(getValue(record, ['customerComplaintId', 'CustomerComplaintId', 'complaintId', 'ComplaintId', 'complaintID', 'ComplaintID', 'id', 'Id'], `CMP-${String(index + 1).padStart(3, '0')}`)),
    name: String(getValue(record, ['complaintName', 'ComplaintName', 'name', 'Name', 'title', 'Title'], 'Unnamed complaint')),
    description: String(getValue(record, ['description', 'Description', 'complaintDescription', 'ComplaintDescription'], '')),
    active,
  }
}

function parseCount(value, label) {
  const count = Number(value)
  if (!Number.isFinite(count) || count < 0) throw new Error(`The ${label} complaint count was invalid.`)
  return Math.trunc(count)
}

function updateCountsFromPayload(payload, responseData) {
  const sources = [payload, responseData]
  const all = getValueFromSources(sources, ['all', 'All', 'total', 'Total', 'totalCount', 'TotalCount'])
  const active = getValueFromSources(sources, ['active', 'Active', 'activeCount', 'ActiveCount'])
  const inactive = getValueFromSources(sources, ['inactive', 'Inactive', 'inactiveCount', 'InactiveCount'])

  if (all === null && active === null && inactive === null) return
  counts.value = {
    all: all === null ? counts.value.all : parseCount(all, 'all'),
    active: active === null ? counts.value.active : parseCount(active, 'active'),
    inactive: inactive === null ? counts.value.inactive : parseCount(inactive, 'inactive'),
  }
  countError.value = ''
}

function getValueFromSources(sources, keys) {
  for (const source of sources) {
    const value = getValue(source, keys)
    if (value !== null) return value
  }
  return null
}

async function loadCounts() {
  countError.value = ''
  try {
    const response = await http.get('/customercomplaints/count')
    const payload = unwrapPayload(response.data)
    counts.value = {
      all: parseCount(getValue(payload, ['all', 'All', 'total', 'Total', 'totalCount', 'TotalCount']), 'all'),
      active: parseCount(getValue(payload, ['active', 'Active', 'activeCount', 'ActiveCount']), 'active'),
      inactive: parseCount(getValue(payload, ['inactive', 'Inactive', 'inactiveCount', 'InactiveCount']), 'inactive'),
    }
  } catch (error) {
    countError.value = toErrorMessage(error, 'Unable to load customer complaint counts.')
  }
}

async function loadComplaints() {
  const requestId = ++complaintsRequestId
  loading.value = true
  loadError.value = ''
  try {
    const filter = { all: 0, active: 1, inactive: 2 }[statusFilter.value]
    const searchTerm = search.value.trim()
    const params = searchTerm
      ? { SearchTerm: searchTerm, Filter: filter, Page: page.value, PageSize: pageSize.value }
      : { Page: page.value, PageSize: pageSize.value, Filter: filter }
    const response = await http.get(searchTerm ? '/customercomplaints/search' : '/CustomerComplaints', { params })
    const payload = unwrapPayload(response.data)
    const records = getRecords(payload)
    if (!records) throw new Error('The customer complaints response was not a list.')
    if (requestId !== complaintsRequestId) return
    complaints.value = records.map(normalizeComplaint)
    if (searchTerm) updateCountsFromPayload(payload, response.data)
    const totalKeys = ['totalCount', 'TotalCount', 'totalItems', 'TotalItems', 'totalRecords', 'TotalRecords', 'total', 'Total']
    const countValue = getValue(payload, totalKeys) ?? getValue(response.data, totalKeys)
    const parsedCount = countValue === null ? null : Number(countValue)
    const pageKeys = ['totalPages', 'TotalPages', 'pageCount', 'PageCount']
    const pagesValue = getValue(payload, pageKeys) ?? getValue(response.data, pageKeys)
    const parsedPages = pagesValue === null ? null : Number(pagesValue)
    searchResultCount.value = searchTerm && parsedCount !== null && Number.isFinite(parsedCount) && parsedCount >= 0
      ? Math.trunc(parsedCount)
      : searchTerm && parsedPages !== null && Number.isFinite(parsedPages) && parsedPages >= 0
        ? Math.trunc(parsedPages) * pageSize.value
        : null
    const lastPage = Math.max(1, searchResultCount.value !== null
      ? Math.ceil(searchResultCount.value / pageSize.value)
      : Math.ceil((selectedCount.value ?? records.length) / pageSize.value))
    if (page.value > lastPage) page.value = lastPage
  } catch (error) {
    if (requestId === complaintsRequestId) {
      complaints.value = []
      loadError.value = toErrorMessage(error, 'Unable to load customer complaints.')
    }
  } finally {
    if (requestId === complaintsRequestId) loading.value = false
  }
}

async function loadPageData() {
  await loadCounts()
  await loadComplaints()
}

function scheduleLoadComplaints() {
  if (searchLoadTimer) clearTimeout(searchLoadTimer)
  searchLoadTimer = setTimeout(() => {
    searchLoadTimer = null
    loadComplaints()
  }, search.value.trim() ? 300 : 0)
}

function setStatus(status) {
  statusFilter.value = status
  page.value = 1
}

function resetFilters() {
  search.value = ''
  statusFilter.value = 'all'
  page.value = 1
}

function openCreate() {
  if (!canEdit.value) return
  editingId.value = ''
  formError.value = ''
  Object.assign(form, { name: '', description: '' })
  formModalOpen.value = true
}

function openEdit(complaint) {
  if (!canEdit.value) return
  editingId.value = complaint.id
  formError.value = ''
  Object.assign(form, { name: complaint.name, description: complaint.description })
  formModalOpen.value = true
}

function closeForm() {
  if (savingComplaint.value) return
  formModalOpen.value = false
}

async function saveComplaint() {
  if (!(editingId.value ? canEdit.value : canCreate.value)) return
  const name = form.name.trim()
  const description = form.description.trim()
  if (!name) return

  if (!editingId.value) {
    savingComplaint.value = true
    formError.value = ''
    try {
      const payload = { name }
      if (description) payload.description = description
      await http.post('/customercomplaints', payload)
      formModalOpen.value = false
      notice.value = `Complaint ${name} was created successfully.`
      await loadCounts()
      await loadComplaints()
    } catch (error) {
      formError.value = toErrorMessage(error, 'Unable to create the complaint.')
    } finally {
      savingComplaint.value = false
    }
    return
  }

  const id = Number(editingId.value)
  if (!Number.isSafeInteger(id) || id < 1) {
    formError.value = 'Unable to update this complaint because its ID is invalid.'
    return
  }

  savingComplaint.value = true
  formError.value = ''
  try {
    const payload = { Id: id, name }
    if (description) payload.description = description
    await http.put(`/customercomplaints/${encodeURIComponent(id)}`, payload)
    formModalOpen.value = false
    notice.value = `Complaint ${editingId.value}: ${name} was updated.`
    await loadCounts()
    await loadComplaints()
  } catch (error) {
    formError.value = toErrorMessage(error, 'Unable to update the complaint.')
  } finally {
    savingComplaint.value = false
  }
}

function openDeactivate(complaint) {
  if (!canEdit.value) return
  deleteError.value = ''
  complaintToDeactivate.value = complaint
}

function closeDeactivate() {
  if (deletingComplaint.value) return
  complaintToDeactivate.value = null
  deleteError.value = ''
}

async function deactivateComplaint() {
  if (!canEdit.value || !complaintToDeactivate.value) return
  if (deletingComplaint.value) return
  const complaint = complaintToDeactivate.value
  const id = Number(complaint.id)
  if (!Number.isSafeInteger(id) || id < 1) {
    deleteError.value = 'Unable to delete this complaint because its ID is invalid.'
    return
  }

  deletingComplaint.value = true
  deleteError.value = ''
  try {
    await http.put(`/customercomplaints/${encodeURIComponent(id)}/inactivate`)
    complaintToDeactivate.value = null
    notice.value = `Complaint ${complaint.id}: ${complaint.name} was inactivated.`
    await loadCounts()
    await loadComplaints()
  } catch (error) {
    deleteError.value = toErrorMessage(error, 'Unable to inactivate the complaint.')
  } finally {
    deletingComplaint.value = false
  }
}

async function activateComplaint(complaint) {
  if (!canEdit.value || deletingComplaint.value) return
  const id = Number(complaint.id)
  if (!Number.isSafeInteger(id) || id < 1) {
    toast.error('Unable to activate this complaint because its ID is invalid.')
    return
  }
  deletingComplaint.value = true
  try {
    await http.put(`/customercomplaints/${encodeURIComponent(id)}/activate`)
    notice.value = `Complaint ${complaint.id}: ${complaint.name} was activated.`
    await loadCounts()
    await loadComplaints()
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to activate the complaint.'))
  } finally {
    deletingComplaint.value = false
  }
}

function toggleDescription(id) {
  const next = new Set(expandedIds.value)
  if (next.has(id)) next.delete(id)
  else next.add(id)
  expandedIds.value = next
}

async function exportCsv() {
  if (!canExport.value || exportLoading.value) return
  exportLoading.value = true
  try {
    const response = await http.get('/customercomplaints/export/csv', { responseType: 'blob' })
    const contentDisposition = response.headers['content-disposition'] || ''
    const fileNameMatch = contentDisposition.match(/filename\*?=(?:UTF-8''|")?([^";]+)"?/i)
    const fileName = fileNameMatch?.[1] ? decodeURIComponent(fileNameMatch[1]) : 'customer-complaints.csv'
    const url = URL.createObjectURL(response.data)
    const link = document.createElement('a')
    link.href = url
    link.download = fileName
    link.click()
    URL.revokeObjectURL(url)
    toast.success('Customer complaints exported.')
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to export customer complaints.'))
  } finally {
    exportLoading.value = false
  }
}

function handleKeyboard(event) {
  const target = event.target
  const isTyping = target instanceof HTMLElement
    && (target.isContentEditable || ['INPUT', 'TEXTAREA', 'SELECT'].includes(target.tagName))
  if (event.key === '/' && !isTyping && !formModalOpen.value) {
    event.preventDefault()
    searchInput.value?.focus()
  }
  if ((event.ctrlKey || event.metaKey) && event.key.toLowerCase() === 'k') {
    event.preventDefault()
    searchInput.value?.focus()
  }
  if (event.key === 'Escape') {
    formModalOpen.value = false
    closeDeactivate()
  }
}

onMounted(() => {
  window.addEventListener('keydown', handleKeyboard)
  loadCounts()
  loadComplaints()
})
onBeforeUnmount(() => {
  complaintsRequestId += 1
  if (searchLoadTimer) clearTimeout(searchLoadTimer)
  window.removeEventListener('keydown', handleKeyboard)
})
</script>
