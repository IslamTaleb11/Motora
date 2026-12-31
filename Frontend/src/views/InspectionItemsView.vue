<template>
  <section class="mx-auto w-full max-w-[1680px] p-space-md sm:p-space-xl">
    <div class="mb-space-lg flex flex-col gap-space-sm">
      <nav class="flex items-center gap-space-xs text-label-md text-on-surface-variant" aria-label="Breadcrumb">
        <span>Operations</span>
        <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
        <span>Vehicle Inspections</span>
        <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
        <span class="font-semibold text-on-surface">Inspection Items</span>
      </nav>

      <div class="flex flex-col justify-between gap-space-md pt-space-xs md:flex-row md:items-center">
        <div>
          <h1 class="text-headline-xl font-semibold tracking-tight text-on-surface">Inspection Items</h1>
          <p class="mt-0.5 text-body-md text-on-surface-variant">Manage the predefined items used during vehicle inspections.</p>
        </div>
        <div class="flex items-center gap-space-sm self-start md:self-auto">
          <button
            v-if="canExport"
            class="flex h-9 items-center gap-space-xs rounded-lg bg-surface-container-lowest px-space-md text-label-lg text-on-surface shadow-sm transition-colors hover:bg-surface-container-low disabled:cursor-not-allowed disabled:opacity-60"
            type="button"
            :disabled="exportLoading || !totalCount"
            @click="exportCsv"
          >
            <span class="material-symbols-outlined text-headline-md text-secondary" :class="{ 'animate-spin': exportLoading }">{{ exportLoading ? 'progress_activity' : 'file_download' }}</span>
            {{ exportLoading ? 'Exporting...' : 'Export Checklist' }}
          </button>
          <button v-if="canCreate" class="flex h-9 items-center gap-space-xs rounded-lg bg-primary-container px-space-md text-label-lg text-on-primary shadow-sm transition-colors hover:bg-primary" type="button" @click="openCreate">
            <span class="material-symbols-outlined text-headline-md">add</span>
            Add Inspection Item
          </button>
        </div>
      </div>
    </div>

    <div class="mb-space-lg grid grid-cols-1 gap-space-md md:grid-cols-3">
      <div v-for="metric in metrics" :key="metric.label" class="flex items-center justify-between rounded-xl bg-surface-container-lowest p-space-md shadow-sm">
        <div class="flex flex-col gap-0.5">
          <span class="text-label-sm uppercase tracking-wider text-outline">{{ metric.label }}</span>
          <div class="flex items-baseline gap-space-sm">
            <span class="text-headline-xl font-semibold text-on-surface">{{ metric.value }}</span>
            <span class="rounded-full px-2 py-0.5 text-label-sm font-medium" :class="metric.badgeClass">{{ metric.detail }}</span>
          </div>
        </div>
        <div class="flex h-10 w-10 items-center justify-center rounded-lg" :class="metric.iconClass">
          <span class="material-symbols-outlined text-[20px]">{{ metric.icon }}</span>
        </div>
      </div>
    </div>

    <div class="mb-space-lg flex flex-col items-stretch justify-between gap-space-md rounded-xl bg-surface-container-lowest p-space-md shadow-sm lg:flex-row lg:items-center">
      <div class="flex flex-1 flex-wrap items-center gap-space-sm">
        <div class="relative min-w-[min(100%,280px)] max-w-lg flex-1">
          <span class="material-symbols-outlined pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-headline-md text-outline">search</span>
          <input
            ref="searchInput"
            v-model="search"
            class="h-9 w-full rounded-lg bg-surface-container-low pl-9 pr-14 text-body-sm text-on-surface shadow-inner placeholder:text-outline transition-all focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20"
            placeholder="Search by inspection item name..."
            type="search"
            aria-label="Search inspection items"
          />
          <kbd v-if="!search" class="pointer-events-none absolute right-2.5 top-1/2 -translate-y-1/2 rounded bg-surface-container-highest px-1.5 py-0.5 text-label-sm text-outline">Ctrl K</kbd>
          <button v-if="search" class="absolute right-2.5 top-1/2 -translate-y-1/2 rounded bg-surface-container-low px-1.5 py-1 text-secondary transition-colors hover:text-on-surface" type="button" aria-label="Clear search" @click="search = ''">
            <span class="material-symbols-outlined block text-[16px]">close</span>
          </button>
        </div>
        <select v-model="statusFilter" class="h-9 cursor-pointer appearance-none rounded-lg bg-surface-container-low px-3 text-label-lg text-on-surface transition-colors hover:bg-surface-container-high focus:outline-none focus:ring-2 focus:ring-primary/20" aria-label="Filter by status">
          <option value="all">Status: All</option>
          <option value="active">Active</option>
          <option value="inactive">Inactive</option>
        </select>
      </div>
      <div class="flex items-center justify-between gap-space-md lg:justify-end">
        <span class="text-body-sm text-secondary">{{ totalCount }} {{ totalCount === 1 ? 'item' : 'items' }}</span>
        <button class="flex h-9 w-9 items-center justify-center rounded-lg bg-surface-container-low text-on-surface-variant transition-colors hover:bg-surface-container-high disabled:opacity-60" title="Reload item registry" aria-label="Reload item registry" type="button" :disabled="loading" @click="loadItems">
          <span class="material-symbols-outlined text-headline-md" :class="{ 'animate-spin': loading }">refresh</span>
        </button>
      </div>
    </div>

    <div class="mb-space-xl overflow-hidden rounded-xl bg-surface-container-lowest shadow-sm">
      <div v-if="loadError" class="flex items-center justify-between gap-space-sm bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
        <span>{{ loadError }}</span>
        <button class="rounded bg-surface-container-lowest px-space-sm py-1 text-label-md" type="button" :disabled="loading" @click="loadItems">Retry</button>
      </div>

      <div v-if="loading && !items.length" class="space-y-0 px-space-md py-2" aria-label="Loading inspection items" aria-live="polite">
        <div v-for="row in 6" :key="row" class="flex items-center gap-space-md border-b border-outline-variant/20 py-3.5">
          <div class="h-4 w-4 animate-pulse rounded bg-surface-container"></div>
          <div class="h-8 w-8 animate-pulse rounded-lg bg-surface-container"></div>
          <div class="flex-1 space-y-2">
            <div class="h-4 w-48 animate-pulse rounded bg-surface-container"></div>
            <div class="h-3 w-16 animate-pulse rounded bg-surface-container-low"></div>
          </div>
          <div class="h-5 w-16 animate-pulse rounded-full bg-surface-container"></div>
        </div>
      </div>

      <ScrollableTable v-else scroll-class="w-full">
        <table class="w-full min-w-[680px] border-collapse text-left" aria-label="Inspection items">
          <thead class="bg-surface-container-low">
            <tr class="h-10 select-none">
              <th class="min-w-[320px] px-space-md py-2 text-label-sm uppercase tracking-wider text-outline">Inspection Item Name</th>
              <th class="w-32 px-space-md py-2 text-label-sm uppercase tracking-wider text-outline">Item ID</th>
              <th class="w-36 px-space-md py-2 text-label-sm uppercase tracking-wider text-outline">Status</th>
              <th class="w-28 px-space-md py-2 text-right text-label-sm uppercase tracking-wider text-outline">Actions</th>
            </tr>
          </thead>
          <tbody v-if="items.length && !loadError" class="text-body-md text-on-surface">
            <tr v-for="item in items" :key="item.id" class="group border-t border-outline-variant/20 transition-colors hover:bg-surface-container-low/70" :class="{ 'opacity-80': !item.isActive }">
              <td class="px-space-md py-3">
                <div class="flex items-center gap-space-sm">
                  <span class="flex h-8 w-8 shrink-0 items-center justify-center rounded-lg bg-surface-container text-label-md font-semibold text-primary-container">{{ initials(item.name) }}</span>
                  <p class="text-headline-sm font-semibold text-on-surface" :class="{ 'text-outline line-through': !item.isActive }">{{ item.name }}</p>
                </div>
              </td>
              <td class="px-space-md py-3 font-mono text-body-sm text-secondary">#{{ item.id }}</td>
              <td class="px-space-md py-3">
                <span class="inline-flex items-center gap-1.5 rounded-full px-2.5 py-1 text-label-md" :class="item.isActive ? 'bg-tertiary-fixed text-on-tertiary-fixed-variant' : 'bg-surface-container-highest text-secondary'">
                  <span class="h-1.5 w-1.5 rounded-full" :class="item.isActive ? 'bg-tertiary' : 'bg-outline'"></span>
                  {{ item.isActive ? 'Active' : 'Inactive' }}
                </span>
              </td>
              <td class="px-space-md py-3">
                <div class="flex items-center justify-end gap-1">
                  <button v-if="canEdit" class="rounded-lg p-1.5 text-on-surface-variant transition-colors hover:bg-surface-container-high hover:text-primary disabled:opacity-50" type="button" :disabled="detailLoadingId === item.id" :aria-label="`Edit ${item.name}`" title="Edit item" @click="openEdit(item)">
                    <span class="material-symbols-outlined text-headline-md" :class="{ 'animate-spin': detailLoadingId === item.id }">{{ detailLoadingId === item.id ? 'progress_activity' : 'edit' }}</span>
                  </button>
                  <button v-if="canEdit" class="rounded-lg p-1.5 text-on-surface-variant transition-colors disabled:opacity-50" :class="item.isActive ? 'hover:bg-error-container hover:text-error' : 'hover:bg-tertiary-fixed hover:text-tertiary'" type="button" :disabled="statusLoadingId === item.id" :aria-label="`${item.isActive ? 'Deactivate' : 'Activate'} ${item.name}`" :title="item.isActive ? 'Deactivate item' : 'Activate item'" @click="requestStatusChange(item)">
                    <span class="material-symbols-outlined text-headline-md" :class="{ 'animate-spin': statusLoadingId === item.id }">{{ statusLoadingId === item.id ? 'progress_activity' : item.isActive ? 'block' : 'check_circle' }}</span>
                  </button>
                </div>
              </td>
            </tr>
          </tbody>
          <tbody v-else-if="!loading">
            <tr>
              <td colspan="4" class="px-space-lg py-space-2xl text-center">
                <span class="material-symbols-outlined mb-2 text-3xl text-outline">{{ loadError ? 'cloud_off' : 'search_off' }}</span>
                <p class="text-headline-sm font-semibold text-on-surface">{{ loadError ? 'Inspection items could not be loaded' : 'No inspection items found' }}</p>
                <p class="mt-1 text-body-sm text-secondary">{{ loadError ? 'Check your connection and try again.' : 'Try another search or change the status filter.' }}</p>
              </td>
            </tr>
          </tbody>
        </table>
      </ScrollableTable>

      <div class="flex flex-wrap items-center justify-between gap-space-sm border-t border-outline-variant/20 px-space-lg py-space-sm text-label-sm text-secondary">
        <span>Showing {{ rangeStart }}–{{ rangeEnd }} of {{ totalCount }} inspection items</span>
        <div class="flex items-center gap-space-sm">
          <label class="flex items-center gap-1.5">
            <span>Rows</span>
            <select v-model.number="pageSize" class="rounded bg-surface-container-low px-1.5 py-1 text-label-sm text-on-surface" aria-label="Rows per page">
              <option :value="10">10</option>
              <option :value="20">20</option>
              <option :value="50">50</option>
              <option :value="100">100</option>
            </select>
          </label>
          <button class="flex h-8 w-8 items-center justify-center rounded-lg px-space-sm text-label-md transition-colors hover:bg-surface-container-low disabled:cursor-not-allowed disabled:opacity-40" type="button" aria-label="First inspection items page" :disabled="currentPage <= 1 || loading" @click="currentPage = 1">
            <span class="material-symbols-outlined text-headline-sm">first_page</span>
          </button>
          <button class="flex h-8 items-center gap-1 rounded-lg px-space-sm text-label-md transition-colors hover:bg-surface-container-low disabled:cursor-not-allowed disabled:opacity-40" type="button" :disabled="currentPage <= 1 || loading" @click="currentPage -= 1">
            <span class="material-symbols-outlined text-headline-sm">chevron_left</span>
            Previous
          </button>
          <span class="whitespace-nowrap">Page {{ currentPage }} of {{ pageCount }}</span>
          <button class="flex h-8 items-center gap-1 rounded-lg px-space-sm text-label-md transition-colors hover:bg-surface-container-low disabled:cursor-not-allowed disabled:opacity-40" type="button" :disabled="currentPage >= pageCount || loading" @click="currentPage += 1">
            Next
            <span class="material-symbols-outlined text-headline-sm">chevron_right</span>
          </button>
          <button class="flex h-8 w-8 items-center justify-center rounded-lg px-space-sm text-label-md transition-colors hover:bg-surface-container-low disabled:cursor-not-allowed disabled:opacity-40" type="button" aria-label="Last inspection items page" :disabled="currentPage >= pageCount || loading" @click="currentPage = pageCount">
            <span class="material-symbols-outlined text-headline-sm">last_page</span>
          </button>
        </div>
      </div>
    </div>

    <div v-if="drawerOpen && canEdit" class="fixed inset-0 z-[60] bg-inverse-surface/30 backdrop-blur-[2px]" @click.self="closeDrawer">
      <aside class="absolute inset-y-0 right-0 flex w-full max-w-lg flex-col justify-between bg-surface-container-lowest shadow-2xl" aria-labelledby="drawerTitle" role="dialog" aria-modal="true">
        <div class="flex items-start justify-between bg-surface-container-low px-space-xl py-space-lg">
          <div>
            <div class="mb-1 flex items-center gap-space-xs">
              <span class="material-symbols-outlined text-[20px] text-primary-container">rule_folder</span>
              <h2 id="drawerTitle" class="text-headline-md font-semibold text-on-surface">{{ editingItem ? 'Edit Inspection Item' : 'Add Inspection Item' }}</h2>
            </div>
            <p class="text-body-sm text-on-surface-variant">{{ editingItem ? 'Update the inspection checklist item name.' : 'Add an item to technician vehicle inspection checklists.' }}</p>
          </div>
          <button class="flex h-8 w-8 items-center justify-center rounded-lg text-on-surface-variant transition-colors hover:bg-surface-container-high disabled:opacity-50" type="button" aria-label="Close panel" :disabled="savingItem" @click="closeDrawer">
            <span class="material-symbols-outlined text-[20px]">close</span>
          </button>
        </div>

        <form class="flex min-h-0 flex-1 flex-col" @submit.prevent="saveItem">
          <div class="flex-1 space-y-space-lg overflow-y-auto px-space-xl py-space-lg">
            <div class="flex flex-col gap-1.5">
              <label for="inspectionName" class="flex items-center justify-between text-label-lg text-on-surface">
                <span>Inspection Item Name <span class="font-bold text-error">*</span></span>
                <span class="text-label-sm text-outline">{{ form.name.length }}/255</span>
              </label>
              <input
                id="inspectionName"
                ref="nameInput"
                v-model="form.name"
                maxlength="255"
                required
                class="h-9 rounded-lg bg-surface-container-low px-3 text-body-md text-on-surface placeholder:text-outline focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20"
                :class="{ 'ring-2 ring-error/30': formError }"
                placeholder="e.g. Brake Pads & Rotor Surfaces"
                :disabled="savingItem"
                :aria-invalid="Boolean(formError)"
                @input="formError = ''"
              />
              <p class="text-label-sm text-outline">Names must be unique within the inspection catalog.</p>
              <p v-if="formError" class="text-label-sm text-error" role="alert">{{ formError }}</p>
            </div>

            <div class="flex items-start gap-space-sm rounded-xl bg-surface-container p-space-md">
              <span class="material-symbols-outlined mt-0.5 text-[20px] text-primary">info</span>
              <p class="text-body-sm leading-relaxed text-on-surface-variant"><strong class="font-semibold text-on-surface">Non-Destructive Safeguard:</strong> Deactivating an item hides it from new inspection sheets while preserving historical inspection records.</p>
            </div>
          </div>

          <div class="flex items-center justify-end gap-space-sm bg-surface-container-low px-space-xl py-space-md">
            <button class="h-9 rounded-lg bg-surface-container-lowest px-space-md text-label-lg text-on-surface shadow-sm transition-colors hover:bg-surface-container-high disabled:opacity-60" type="button" :disabled="savingItem" @click="closeDrawer">Cancel</button>
            <button class="flex h-9 items-center gap-space-xs rounded-lg bg-primary-container px-space-lg text-label-lg text-on-primary shadow-sm transition-colors hover:bg-primary disabled:opacity-60" type="submit" :disabled="savingItem">
              <span class="material-symbols-outlined text-headline-md" :class="{ 'animate-spin': savingItem }">{{ savingItem ? 'progress_activity' : 'check' }}</span>
              {{ savingItem ? 'Saving...' : editingItem ? 'Update Item' : 'Save Inspection Item' }}
            </button>
          </div>
        </form>
      </aside>
    </div>

    <div v-if="pendingStatusChange && canEdit" class="fixed inset-0 z-[70] flex items-center justify-center p-space-md">
      <button class="absolute inset-0 h-full w-full cursor-default bg-on-surface/30 backdrop-blur-[2px]" aria-label="Cancel status change" type="button" :disabled="confirmationLoading" @click="cancelStatusChange"></button>
      <section class="relative flex w-full max-w-md flex-col gap-space-md rounded-xl bg-surface-container-lowest p-space-xl shadow-2xl" role="dialog" aria-modal="true" aria-labelledby="status-confirmation-title">
        <div class="flex items-start gap-space-md">
          <div class="flex h-10 w-10 shrink-0 items-center justify-center rounded-lg" :class="pendingStatusChange.activate ? 'bg-tertiary-fixed text-on-tertiary-fixed-variant' : 'bg-error-container text-on-error-container'">
            <span class="material-symbols-outlined text-[22px]">{{ pendingStatusChange.activate ? 'check_circle' : 'warning' }}</span>
          </div>
          <div>
            <h2 id="status-confirmation-title" class="text-headline-md leading-tight text-on-surface">
              {{ pendingStatusChange.activate ? 'Activate inspection item?' : 'Deactivate inspection item?' }}
            </h2>
            <p class="mt-1 text-body-sm text-on-surface-variant">
              <strong class="font-semibold text-on-surface">“{{ pendingStatusChange.item.name }}”</strong>
              will be {{ pendingStatusChange.activate ? 'included in' : 'removed from' }} new inspection checklists.
            </p>
          </div>
        </div>
        <div class="flex items-start gap-space-xs rounded-lg bg-surface-container-low p-space-sm text-body-sm text-on-surface-variant">
          <span class="material-symbols-outlined mt-0.5 text-[16px] text-outline">info</span>
          <span>Existing inspection records and historical reports will not be changed.</span>
        </div>
        <div class="flex items-center justify-end gap-space-sm pt-space-xs">
          <button class="h-9 rounded-lg bg-surface-container px-space-md text-label-lg text-on-surface transition-colors hover:bg-surface-container-high disabled:opacity-60" type="button" :disabled="confirmationLoading" @click="cancelStatusChange">
            Cancel
          </button>
          <button
            class="flex h-9 items-center gap-space-xs rounded-lg px-space-md text-label-lg shadow-sm transition-colors disabled:cursor-not-allowed disabled:opacity-60"
            :class="pendingStatusChange.activate ? 'bg-tertiary text-on-tertiary hover:opacity-90' : 'bg-error text-on-error hover:opacity-90'"
            type="button"
            :disabled="confirmationLoading"
            @click="confirmStatusChange"
          >
            <span class="material-symbols-outlined text-headline-md" :class="{ 'animate-spin': confirmationLoading }">{{ confirmationLoading ? 'progress_activity' : pendingStatusChange.activate ? 'check' : 'block' }}</span>
            {{ confirmationLoading ? 'Updating...' : pendingStatusChange.activate ? 'Activate Item' : 'Deactivate Item' }}
          </button>
        </div>
      </section>
    </div>
  </section>
</template>

<script setup>
import { computed, nextTick, onMounted, onUnmounted, reactive, ref, watch } from 'vue'
import {
  activateInspectionItem,
  createInspectionItem,
  deactivateInspectionItem,
  getInspectionItem,
  getInspectionItems,
  searchInspectionItems,
  updateInspectionItem,
} from '../api/inspectionItems.js'
import { toErrorMessage } from '../api/auth.js'
import { toast } from '../composables/useToast.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'
import { csvFileName, downloadCsv } from '../utils/downloadCsv.js'

const { hasPermission } = useCurrentUser()
const canCreate = computed(() => hasPermission(PERMISSIONS.InspectionItemsCreate))
const canEdit = computed(() => hasPermission(PERMISSIONS.InspectionItemsEdit))
const canManage = computed(() => canCreate.value || canEdit.value)
const canExport = computed(() => hasPermission(PERMISSIONS.InspectionItemsExport))
const items = ref([])
const totalCount = ref(0)
const activeCount = ref(0)
const inactiveCount = ref(0)
const loading = ref(false)
const loadError = ref('')
const savingItem = ref(false)
const exportLoading = ref(false)
const detailLoadingId = ref(null)
const statusLoadingId = ref(null)
const pendingStatusChange = ref(null)
const confirmationLoading = ref(false)
const search = ref('')
const statusFilter = ref('active')
const pageSize = ref(10)
const currentPage = ref(1)
const drawerOpen = ref(false)
const editingItem = ref(null)
const formError = ref('')
const searchInput = ref(null)
const nameInput = ref(null)
const form = reactive({ name: '' })
let requestId = 0
let searchTimer = null
let searchDebouncePending = false

const pageCount = computed(() => Math.max(1, Math.ceil(totalCount.value / pageSize.value)))
const rangeStart = computed(() => totalCount.value ? (currentPage.value - 1) * pageSize.value + 1 : 0)
const rangeEnd = computed(() => Math.min(currentPage.value * pageSize.value, totalCount.value))
const metrics = computed(() => [
  { label: 'Total Inspection Items', value: activeCount.value + inactiveCount.value, detail: 'Catalog items', icon: 'checklist', badgeClass: 'bg-surface-container-low text-on-surface-variant', iconClass: 'bg-surface-container text-primary-container' },
  { label: 'Active Items', value: activeCount.value, detail: 'In active inspections', icon: 'check_circle', badgeClass: 'bg-tertiary-fixed text-on-tertiary-fixed-variant', iconClass: 'bg-tertiary-fixed text-tertiary' },
  { label: 'Inactive Items', value: inactiveCount.value, detail: 'Archived / deactivated', icon: 'archive', badgeClass: 'bg-surface-container-highest text-secondary', iconClass: 'bg-surface-container-highest text-secondary' },
])

watch([search, statusFilter, currentPage, pageSize], (values, previous) => {
  const searchChanged = values[0] !== previous[0]
  const statusChanged = values[1] !== previous[1]
  if (searchDebouncePending && !searchChanged) return
  if (searchChanged) {
    currentPage.value = 1
    searchDebouncePending = true
    if (searchTimer) clearTimeout(searchTimer)
    searchTimer = setTimeout(() => {
      searchDebouncePending = false
      loadItems()
    }, 350)
    return
  }
  if (statusChanged && currentPage.value !== 1) {
    currentPage.value = 1
    return
  }
  loadItems()
})

function getField(record, camelName, pascalName) {
  return record?.[camelName] ?? record?.[pascalName]
}

function normalizeItem(record) {
  const id = Number(getField(record, 'id', 'Id'))
  const name = getField(record, 'name', 'Name')
  const isActive = getField(record, 'isActive', 'IsActive')
  if (!Number.isInteger(id) || typeof name !== 'string' || typeof isActive !== 'boolean') {
    throw new Error('The inspection items endpoint returned an invalid item.')
  }
  return { id, name, isActive }
}

function normalizePage(payload) {
  const records = getField(payload, 'data', 'Data')
  const count = Number(getField(payload, 'totalCount', 'TotalCount'))
  if (!Array.isArray(records) || !Number.isFinite(count)) {
    throw new Error('The inspection items endpoint returned an invalid page.')
  }
  return { items: records.map(normalizeItem), totalCount: count }
}

function currentStatusFilter() {
  if (statusFilter.value === 'all') return undefined
  return statusFilter.value === 'active'
}

function listParams(page = currentPage.value, size = pageSize.value) {
  const params = { Page: page, PageSize: size }
  const isActive = currentStatusFilter()
  if (isActive !== undefined) params.IsActive = isActive
  return params
}

function fetchItems(params, term = search.value.trim()) {
  return term
    ? searchInspectionItems({ ...params, SearchTerm: term })
    : getInspectionItems(params)
}

async function loadItems() {
  const currentRequestId = ++requestId
  loading.value = true
  loadError.value = ''
  try {
    const params = listParams()
    const term = search.value.trim()
    const [pageResponse, activeResponse, inactiveResponse] = await Promise.all([
      fetchItems(params, term),
      getInspectionItems({ Page: 1, PageSize: 1, IsActive: true }),
      getInspectionItems({ Page: 1, PageSize: 1, IsActive: false }),
    ])
    const page = normalizePage(pageResponse)
    const activePage = normalizePage(activeResponse)
    const inactivePage = normalizePage(inactiveResponse)
    if (currentRequestId !== requestId) return

    const lastPage = Math.max(1, Math.ceil(page.totalCount / pageSize.value))
    if (currentPage.value > lastPage) {
      currentPage.value = lastPage
      return
    }

    items.value = page.items
    totalCount.value = page.totalCount
    activeCount.value = activePage.totalCount
    inactiveCount.value = inactivePage.totalCount
  } catch (error) {
    if (currentRequestId !== requestId) return
    items.value = []
    totalCount.value = 0
    loadError.value = toErrorMessage(error, 'Unable to load inspection items.')
  } finally {
    if (currentRequestId === requestId) loading.value = false
  }
}

function initials(name) {
  return String(name).trim().split(/[\s-]+/).filter(Boolean).slice(0, 2).map((part) => part[0]).join('').toUpperCase() || '—'
}

async function openCreate() {
  if (!canCreate.value) return
  editingItem.value = null
  form.name = ''
  formError.value = ''
  drawerOpen.value = true
  await nextTick()
  nameInput.value?.focus()
}

async function openEdit(item) {
  if (!canEdit.value || detailLoadingId.value !== null) return
  detailLoadingId.value = item.id
  try {
    editingItem.value = normalizeItem(await getInspectionItem(item.id))
    form.name = editingItem.value.name
    formError.value = ''
    drawerOpen.value = true
    await nextTick()
    nameInput.value?.focus()
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to load this inspection item.'))
  } finally {
    detailLoadingId.value = null
  }
}

function closeDrawer() {
  if (savingItem.value) return
  drawerOpen.value = false
  formError.value = ''
}

async function saveItem() {
  if (!(editingItem.value ? canEdit.value : canCreate.value)) return
  const name = form.name.trim()
  if (!name) {
    formError.value = 'Inspection item name cannot be blank.'
    nameInput.value?.focus()
    return
  }
  if (savingItem.value) return

  savingItem.value = true
  formError.value = ''
  try {
    if (editingItem.value) {
      await updateInspectionItem(editingItem.value.id, name)
      toast.success(`Inspection item "${name}" updated.`)
    } else {
      await createInspectionItem(name)
      toast.success(`Inspection item "${name}" created.`)
    }
    drawerOpen.value = false
    if (!editingItem.value) currentPage.value = 1
    await loadItems()
  } catch (error) {
    if (error?.response?.status === 400 || error?.response?.status === 409) {
      formError.value = toErrorMessage(error, 'The inspection item name could not be saved.')
    } else {
      toast.error(toErrorMessage(error, 'Unable to save the inspection item.'))
    }
  } finally {
    savingItem.value = false
  }
}

function requestStatusChange(item) {
  if (!canEdit.value || statusLoadingId.value !== null || confirmationLoading.value) return
  pendingStatusChange.value = { kind: 'single', item, activate: !item.isActive }
}

function cancelStatusChange() {
  if (confirmationLoading.value) return
  pendingStatusChange.value = null
}

async function confirmStatusChange() {
  if (!canEdit.value) return
  const change = pendingStatusChange.value
  if (!change || confirmationLoading.value) return

  confirmationLoading.value = true
  try {
    statusLoadingId.value = change.item.id
    if (change.activate) {
      await activateInspectionItem(change.item.id)
      toast.success(`Inspection item "${change.item.name}" activated.`)
    } else {
      await deactivateInspectionItem(change.item.id)
      toast.success(`Inspection item "${change.item.name}" deactivated.`)
    }
    await loadItems()
  } catch (error) {
    toast.error(toErrorMessage(error, `Unable to update "${change.item.name}".`))
  } finally {
    pendingStatusChange.value = null
    statusLoadingId.value = null
    confirmationLoading.value = false
  }
}

async function exportCsv() {
  if (!canExport.value || exportLoading.value || !totalCount.value) return
  exportLoading.value = true
  try {
    await downloadCsv('/inspection-items/export/csv', csvFileName('inspection-items'))
    toast.success('Inspection items exported successfully.')
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to export inspection items.'))
  } finally {
    exportLoading.value = false
  }
}

function handleKeydown(event) {
  if ((event.metaKey || event.ctrlKey) && event.key.toLowerCase() === 'k') {
    event.preventDefault()
    searchInput.value?.focus()
  }
  if (event.key === 'Escape') {
    if (pendingStatusChange.value) cancelStatusChange()
    else if (drawerOpen.value) closeDrawer()
  }
}

onMounted(() => {
  window.addEventListener('keydown', handleKeydown)
  loadItems()
})

onUnmounted(() => {
  window.removeEventListener('keydown', handleKeydown)
  if (searchTimer) clearTimeout(searchTimer)
  requestId += 1
})
</script>
