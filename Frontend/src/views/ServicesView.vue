<template>
  <section class="mx-auto w-full max-w-[1680px] p-space-md sm:p-space-xl">
    <div class="mb-space-xl flex flex-col gap-space-sm">
      <nav class="flex items-center gap-space-xs text-label-md text-on-surface-variant" aria-label="Breadcrumb">
        <RouterLink class="flex items-center gap-1 transition-colors hover:text-primary" to="/customers">
          <span class="material-symbols-outlined text-[15px]">home</span>
          Operations
        </RouterLink>
        <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
        <span>Workshop Services</span>
        <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
        <span class="font-semibold text-on-surface">Services</span>
      </nav>

      <div class="flex flex-col justify-between gap-space-md md:flex-row md:items-center">
        <div>
          <h1 class="text-headline-xl font-semibold tracking-tight text-on-surface">Services</h1>
          <p class="mt-0.5 max-w-3xl text-body-md text-on-surface-variant">Manage the standardized labor packages, diagnostic procedures, and billable services offered by your workshop.</p>
        </div>
        <div class="flex items-center gap-space-sm self-start md:self-auto">
          <button
            v-if="canExport"
            class="flex h-9 items-center gap-space-xs rounded-lg bg-surface-container-lowest px-space-md text-label-lg text-on-surface shadow-sm transition-colors hover:bg-surface-container-low disabled:cursor-not-allowed disabled:opacity-60"
            type="button"
            :disabled="exportLoading || !totalCount"
            @click="exportServices"
          >
            <span class="material-symbols-outlined text-headline-md text-secondary" :class="{ 'animate-spin': exportLoading }">{{ exportLoading ? 'progress_activity' : 'download' }}</span>
            {{ exportLoading ? 'Exporting...' : 'Export Services' }}
          </button>
          <button v-if="canManage" class="flex h-9 items-center gap-space-xs rounded-lg bg-primary-container px-space-md text-label-lg text-on-primary shadow-sm transition-colors hover:bg-primary" type="button" @click="openCreate">
            <span class="material-symbols-outlined text-headline-md">add</span>
            Add Service
          </button>
        </div>
      </div>
    </div>

    <div class="mb-space-xl grid grid-cols-1 gap-space-md md:grid-cols-3">
      <article v-for="metric in metrics" :key="metric.label" class="flex items-center justify-between rounded-xl bg-surface-container-lowest p-space-lg shadow-sm">
        <div class="flex flex-col">
          <span class="text-label-sm uppercase tracking-wider text-outline">{{ metric.label }}</span>
          <div class="mt-1 flex items-baseline gap-space-xs">
            <span class="text-headline-xl font-semibold tracking-tight text-on-surface">{{ metric.value }}</span>
            <span class="text-label-md" :class="metric.valueClass">{{ metric.detail }}</span>
          </div>
        </div>
        <div class="flex h-12 w-12 items-center justify-center rounded-xl" :class="metric.iconClass">
          <span class="material-symbols-outlined text-[26px]">{{ metric.icon }}</span>
        </div>
      </article>
    </div>

    <div class="mb-space-md flex flex-col items-center justify-between gap-space-md rounded-xl bg-surface-container-lowest p-space-md shadow-sm lg:flex-row">
      <div class="relative flex w-full flex-1 items-center lg:max-w-md">
        <span class="material-symbols-outlined pointer-events-none absolute left-3 text-headline-md text-outline">search</span>
        <input
          ref="searchInput"
          v-model="search"
          class="h-9 w-full rounded-lg bg-surface-container-low pl-9 pr-20 text-body-sm text-on-surface placeholder:text-outline transition-all focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20"
          placeholder="Search services by name..."
          type="search"
          aria-label="Search services by name"
        />
        <kbd v-if="!search" class="absolute right-2 rounded bg-surface-container-highest px-1.5 py-0.5 text-label-sm text-outline">Ctrl K</kbd>
        <button v-else class="absolute right-2 rounded bg-surface-container-low px-1.5 py-1 text-secondary transition-colors hover:text-on-surface" type="button" aria-label="Clear search" @click="search = ''">
          <span class="material-symbols-outlined block text-[16px]">close</span>
        </button>
      </div>
      <div class="flex w-full flex-wrap items-center justify-end gap-space-sm lg:w-auto">
        <select v-model="statusFilter" class="h-9 cursor-pointer appearance-none rounded-lg bg-surface-container-low px-3 text-label-lg text-on-surface transition-colors focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" aria-label="Filter services by status">
          <option value="all">Status: All</option>
          <option value="active">Status: Active</option>
          <option value="inactive">Status: Inactive</option>
        </select>
        <select v-model="sortBy" class="h-9 cursor-pointer appearance-none rounded-lg bg-surface-container-low px-3 text-label-lg text-on-surface transition-colors focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" aria-label="Sort services">
          <option value="name">Sort: Name (A to Z)</option>
          <option value="price-desc">Sort: Price (High to Low)</option>
          <option value="price-asc">Sort: Price (Low to High)</option>
          <option value="created">Sort: Date Created</option>
        </select>
        <button class="flex h-9 w-9 items-center justify-center rounded-lg bg-surface-container-low text-on-surface-variant transition-colors hover:bg-surface-container-high disabled:opacity-60" title="Reload services" aria-label="Reload services" type="button" :disabled="loading" @click="loadServices">
          <span class="material-symbols-outlined text-headline-md" :class="{ 'animate-spin': loading }">refresh</span>
        </button>
      </div>
    </div>

    <div class="mb-space-xl overflow-hidden rounded-xl bg-surface-container-lowest shadow-sm">
      <div v-if="loadError" class="flex items-center justify-between gap-space-sm bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
        <span>{{ loadError }}</span>
        <button class="shrink-0 rounded bg-surface-container-lowest px-space-sm py-1 text-label-md" type="button" :disabled="loading" @click="loadServices">Retry</button>
      </div>

      <div v-if="loading && !services.length" class="space-y-0 px-space-md py-2" aria-label="Loading services" aria-live="polite">
        <div v-for="row in 6" :key="row" class="flex items-center gap-space-md border-b border-outline-variant/20 py-4">
          <div class="flex-1 space-y-2">
            <div class="h-4 w-56 animate-pulse rounded bg-surface-container"></div>
            <div class="h-3 w-24 animate-pulse rounded bg-surface-container-low"></div>
          </div>
          <div class="h-5 w-20 animate-pulse rounded bg-surface-container"></div>
          <div class="h-5 w-16 animate-pulse rounded-full bg-surface-container"></div>
        </div>
      </div>

      <ScrollableTable v-else scroll-class="w-full">
        <table class="w-full min-w-[900px] border-collapse text-left">
          <thead class="bg-surface-container-low text-label-sm uppercase tracking-wider text-secondary">
            <tr>
              <th class="px-space-lg py-3 font-semibold">Service Name</th>
              <th class="px-space-md py-3 text-right font-semibold">Standard Rate</th>
              <th class="px-space-md py-3 text-right font-semibold">Standard Labor Hours</th>
              <th class="px-space-md py-3 text-center font-semibold">Status</th>
              <th class="hidden px-space-md py-3 font-semibold lg:table-cell">Created Date</th>
              <th v-if="canManage" class="px-space-lg py-3 text-right font-semibold">Actions</th>
            </tr>
          </thead>
          <tbody v-if="sortedServices.length && !loadError" class="text-body-sm text-on-surface">
            <tr v-for="service in sortedServices" :key="service.id" class="border-t border-outline-variant/20 transition-colors hover:bg-surface-container-low/60" :class="{ 'opacity-75': !service.isActive }">
              <td class="px-space-lg py-3">
                <div class="flex min-w-0 flex-col">
                  <span class="truncate text-label-lg font-semibold text-on-surface" :class="{ 'text-outline line-through': !service.isActive }">{{ service.name }}</span>
                  <span class="font-mono text-label-sm text-outline">{{ serviceCode(service.id) }}</span>
                </div>
              </td>
              <td class="whitespace-nowrap px-space-md py-3 text-right font-mono font-medium text-on-surface">{{ formatCurrency(service.price) }}</td>
              <td class="whitespace-nowrap px-space-md py-3 text-right font-mono text-on-surface">{{ formatStandardLaborHours(service.standardLaborHours) }}</td>
              <td class="px-space-md py-3 text-center">
                <span class="inline-flex items-center gap-1.5 rounded-full px-2.5 py-0.5 text-label-md font-medium" :class="service.isActive ? 'bg-tertiary-fixed text-on-tertiary-fixed-variant' : 'bg-secondary-container text-on-secondary-container'">
                  <span class="h-1.5 w-1.5 rounded-full" :class="service.isActive ? 'bg-tertiary' : 'bg-outline'"></span>
                  {{ service.isActive ? 'Active' : 'Inactive' }}
                </span>
              </td>
              <td class="hidden whitespace-nowrap px-space-md py-3 text-on-surface-variant lg:table-cell">{{ formatDate(service.createdAt) }}</td>
              <td v-if="canManage" class="px-space-lg py-3 text-right">
                <div class="inline-flex items-center justify-end gap-1">
                  <button class="flex h-8 w-8 items-center justify-center rounded-lg text-on-surface-variant transition-colors hover:bg-surface-container hover:text-primary disabled:opacity-50" type="button" :disabled="detailLoadingId === service.id" :aria-label="`Edit ${service.name}`" title="Edit service" @click="openEdit(service)">
                    <span class="material-symbols-outlined text-[17px]" :class="{ 'animate-spin': detailLoadingId === service.id }">{{ detailLoadingId === service.id ? 'progress_activity' : 'edit' }}</span>
                  </button>
                  <button class="flex h-8 w-8 items-center justify-center rounded-lg transition-colors disabled:opacity-50" :class="service.isActive ? 'text-outline hover:bg-error-container hover:text-error' : 'text-tertiary hover:bg-tertiary-fixed'" type="button" :disabled="statusLoadingId === service.id" :aria-label="`${service.isActive ? 'Deactivate' : 'Activate'} ${service.name}`" :title="`${service.isActive ? 'Deactivate' : 'Activate'} service`" @click="requestStatusChange(service)">
                    <span class="material-symbols-outlined text-[17px]" :class="{ 'animate-spin': statusLoadingId === service.id }">{{ statusLoadingId === service.id ? 'progress_activity' : service.isActive ? 'block' : 'check_circle' }}</span>
                  </button>
                </div>
              </td>
            </tr>
          </tbody>
          <tbody v-else-if="!loading">
            <tr>
              <td :colspan="canManage ? 6 : 5" class="px-space-lg py-space-2xl text-center">
                <span class="material-symbols-outlined mb-2 text-3xl text-outline">{{ loadError ? 'cloud_off' : 'search_off' }}</span>
                <p class="text-headline-sm font-semibold text-on-surface">{{ loadError ? 'Services could not be loaded' : 'No services found' }}</p>
                <p class="mt-1 text-body-sm text-secondary">{{ loadError ? 'Check your connection and try again.' : 'Try a different search or status filter.' }}</p>
              </td>
            </tr>
          </tbody>
        </table>
      </ScrollableTable>

      <div class="flex flex-col items-center justify-between gap-space-md border-t border-outline-variant/20 bg-surface-container-low/40 p-space-md sm:flex-row">
        <div class="flex items-center gap-space-md text-label-md text-on-surface-variant">
          <span>Showing <strong class="font-semibold text-on-surface">{{ rangeStart }}–{{ rangeEnd }}</strong> of <strong class="font-semibold text-on-surface">{{ totalCount }}</strong> services</span>
          <label class="hidden items-center gap-1.5 sm:flex">
            <span>Rows per page:</span>
            <select v-model.number="pageSize" class="rounded border-0 bg-surface-container-lowest px-2 py-0.5 text-label-sm text-on-surface focus:outline-none focus:ring-1 focus:ring-primary/20" aria-label="Rows per page">
              <option :value="10">10</option>
              <option :value="25">25</option>
              <option :value="50">50</option>
              <option :value="100">100</option>
            </select>
          </label>
        </div>
        <div class="flex items-center gap-1 text-label-md">
          <button class="flex h-8 w-8 items-center justify-center rounded-lg px-2.5 py-1.5 text-on-surface-variant transition-colors hover:bg-surface-container disabled:cursor-not-allowed disabled:opacity-40" type="button" aria-label="First services page" :disabled="currentPage <= 1 || loading" @click="currentPage = 1">
            <span class="material-symbols-outlined text-[16px]">first_page</span>
          </button>
          <button class="flex items-center gap-1 rounded-lg px-2.5 py-1.5 text-on-surface-variant transition-colors hover:bg-surface-container disabled:cursor-not-allowed disabled:opacity-40" type="button" :disabled="currentPage <= 1 || loading" @click="currentPage -= 1">
            <span class="material-symbols-outlined text-[16px]">chevron_left</span>
            Previous
          </button>
          <span class="rounded-lg bg-primary-container px-2.5 py-1.5 font-semibold text-on-primary">{{ currentPage }} / {{ pageCount }}</span>
          <button class="flex items-center gap-1 rounded-lg px-2.5 py-1.5 text-on-surface-variant transition-colors hover:bg-surface-container hover:text-on-surface disabled:cursor-not-allowed disabled:opacity-40" type="button" :disabled="currentPage >= pageCount || loading" @click="currentPage += 1">
            Next
            <span class="material-symbols-outlined text-[16px]">chevron_right</span>
          </button>
          <button class="flex h-8 w-8 items-center justify-center rounded-lg px-2.5 py-1.5 text-on-surface-variant transition-colors hover:bg-surface-container disabled:cursor-not-allowed disabled:opacity-40" type="button" aria-label="Last services page" :disabled="currentPage >= pageCount || loading" @click="currentPage = pageCount">
            <span class="material-symbols-outlined text-[16px]">last_page</span>
          </button>
        </div>
      </div>
    </div>

    <div v-if="drawerOpen && canManage" class="fixed inset-0 z-[60] flex items-center justify-center p-space-md">
      <button class="absolute inset-0 h-full w-full cursor-default bg-on-surface/40 backdrop-blur-[2px]" aria-label="Close service editor" type="button" :disabled="savingService" @click="closeDrawer"></button>
      <section class="relative flex max-h-[90vh] w-full max-w-xl flex-col overflow-hidden rounded-xl bg-surface-container-lowest shadow-2xl" role="dialog" aria-modal="true" aria-labelledby="service-dialog-title">
        <header class="flex items-center justify-between bg-surface-container-lowest px-space-xl py-space-md shadow-sm">
          <div class="flex items-center gap-space-sm">
            <div class="flex h-8 w-8 items-center justify-center rounded-lg bg-primary-fixed text-primary-container">
              <span class="material-symbols-outlined text-[18px]">build</span>
            </div>
            <div>
              <h2 id="service-dialog-title" class="text-headline-sm font-semibold text-on-surface">{{ editingService ? 'Edit Service' : 'Add New Service' }}</h2>
              <p class="text-label-sm text-on-surface-variant">Define a standardized service and rate</p>
            </div>
          </div>
          <button class="flex h-8 w-8 items-center justify-center rounded-lg text-on-surface-variant transition-colors hover:bg-surface-container disabled:opacity-50" type="button" aria-label="Close service editor" :disabled="savingService" @click="closeDrawer">
            <span class="material-symbols-outlined text-[20px]">close</span>
          </button>
        </header>

        <form class="flex min-h-0 flex-1 flex-col" @submit.prevent="saveService">
          <div class="flex-1 space-y-space-md overflow-y-auto p-space-xl">
            <div>
              <label class="mb-1 block text-label-md font-semibold uppercase tracking-wider text-on-surface" for="service-name">Service Name <span class="text-error">*</span></label>
              <input
                id="service-name"
                ref="nameInput"
                v-model="form.name"
                class="h-9 w-full rounded-lg bg-surface-container-low px-3 text-body-sm text-on-surface placeholder:text-outline transition-all focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20"
                :class="{ 'ring-2 ring-error/30': formError }"
                maxlength="255"
                placeholder="e.g., Synthetic Differential Fluid Replacement"
                required
                :disabled="savingService"
                :aria-invalid="Boolean(formError)"
                @input="formError = ''"
              />
              <p v-if="formError" class="mt-1 text-label-sm text-error" role="alert">{{ formError }}</p>
            </div>
            <div>
              <label class="mb-1 block text-label-md font-semibold uppercase tracking-wider text-on-surface" for="service-price">Standard Rate <span class="text-error">*</span></label>
              <div class="relative flex items-center">
                <span class="absolute left-3 font-mono text-body-sm text-outline">{{ currencySymbol }}</span>
                <input
                  id="service-price"
                  v-model="form.price"
                  class="h-9 w-full rounded-lg bg-surface-container-low pl-7 pr-3 font-mono text-body-sm text-on-surface placeholder:text-outline transition-all focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20"
                  type="number"
                  min="0"
                  step="0.01"
                  placeholder="145.00"
                  required
                  :disabled="savingService"
                  :aria-invalid="Boolean(priceError)"
                  @input="priceError = ''"
                />
              </div>
              <p v-if="priceError" class="mt-1 text-label-sm text-error" role="alert">{{ priceError }}</p>
            </div>
            <div>
              <label class="mb-1 block text-label-md font-semibold uppercase tracking-wider text-on-surface" for="service-standard-labor-hours">Standard Labor Hours <span class="text-error">*</span></label>
              <div class="relative flex items-center">
                <input
                  id="service-standard-labor-hours"
                  v-model="form.standardLaborHours"
                  class="h-9 w-full rounded-lg bg-surface-container-low px-3 pr-16 font-mono text-body-sm text-on-surface placeholder:text-outline transition-all focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20"
                  type="number"
                  min="0"
                  step="0.01"
                  placeholder="1.50"
                  required
                  :disabled="savingService"
                  :aria-invalid="Boolean(standardLaborHoursError)"
                  @input="standardLaborHoursError = ''"
                />
                <span class="pointer-events-none absolute right-3 text-label-sm text-outline">hours</span>
              </div>
              <p v-if="standardLaborHoursError" class="mt-1 text-label-sm text-error" role="alert">{{ standardLaborHoursError }}</p>
            </div>
            <div class="flex items-start gap-space-sm rounded-lg bg-surface-container-low p-space-sm text-label-sm text-on-surface-variant">
              <span class="material-symbols-outlined mt-0.5 shrink-0 text-[16px] text-primary-container">info</span>
              <span>Once saved, this service can be added to new repair orders and customer estimates. Past invoices and historical records remain intact if deactivated.</span>
            </div>
          </div>

          <footer class="flex items-center justify-end gap-space-sm border-t border-outline-variant/20 bg-surface-container-low px-space-xl py-space-md">
            <button class="h-9 rounded-lg px-space-md text-label-lg text-on-surface transition-colors hover:bg-surface-container disabled:opacity-60" type="button" :disabled="savingService" @click="closeDrawer">Cancel</button>
            <button class="flex h-9 items-center gap-1.5 rounded-lg bg-primary-container px-space-lg text-label-lg text-on-primary shadow-sm transition-colors hover:bg-primary disabled:opacity-60" type="submit" :disabled="savingService">
              <span class="material-symbols-outlined text-headline-md" :class="{ 'animate-spin': savingService }">{{ savingService ? 'progress_activity' : 'save' }}</span>
              {{ savingService ? 'Saving...' : editingService ? 'Update Service' : 'Save Service' }}
            </button>
          </footer>
        </form>
      </section>
    </div>

    <div v-if="pendingStatusChange && canManage" class="fixed inset-0 z-[70] flex items-center justify-center p-space-md">
      <button class="absolute inset-0 h-full w-full cursor-default bg-on-surface/30 backdrop-blur-[2px]" aria-label="Cancel service status change" type="button" :disabled="confirmationLoading" @click="cancelStatusChange"></button>
      <section class="relative flex w-full max-w-md flex-col gap-space-md rounded-xl bg-surface-container-lowest p-space-xl shadow-2xl" role="alertdialog" aria-modal="true" aria-labelledby="service-status-title">
        <div class="mb-space-sm flex h-10 w-10 items-center justify-center rounded-full" :class="pendingStatusChange.activate ? 'bg-tertiary-fixed text-on-tertiary-fixed-variant' : 'bg-error-container text-on-error-container'">
          <span class="material-symbols-outlined text-[22px]">{{ pendingStatusChange.activate ? 'check_circle' : 'pause_circle' }}</span>
        </div>
        <h2 id="service-status-title" class="text-headline-md font-semibold text-on-surface">{{ pendingStatusChange.activate ? 'Activate Service' : 'Deactivate Service' }}</h2>
        <p class="text-body-sm leading-relaxed text-on-surface-variant">
          Are you sure you want to {{ pendingStatusChange.activate ? 'activate' : 'deactivate' }}
          <strong class="text-on-surface">“{{ pendingStatusChange.service.name }}”</strong>?
          {{ pendingStatusChange.activate ? 'It will be available for new repair orders.' : 'It will no longer appear for new repair orders. Past invoices and historical records will remain intact.' }}
        </p>
        <div class="flex items-center justify-end gap-space-sm">
          <button class="h-9 rounded-lg px-space-md text-label-lg text-on-surface transition-colors hover:bg-surface-container disabled:opacity-60" type="button" :disabled="confirmationLoading" @click="cancelStatusChange">Cancel</button>
          <button class="flex h-9 items-center gap-1 rounded-lg px-space-md text-label-lg shadow-sm transition-colors disabled:opacity-60" :class="pendingStatusChange.activate ? 'bg-tertiary text-on-tertiary hover:opacity-90' : 'bg-error text-on-error hover:opacity-90'" type="button" :disabled="confirmationLoading" @click="confirmStatusChange">
            <span class="material-symbols-outlined text-headline-sm" :class="{ 'animate-spin': confirmationLoading }">{{ confirmationLoading ? 'progress_activity' : pendingStatusChange.activate ? 'check' : 'block' }}</span>
            {{ confirmationLoading ? 'Updating...' : pendingStatusChange.activate ? 'Activate Service' : 'Deactivate Service' }}
          </button>
        </div>
      </section>
    </div>
  </section>
</template>

<script setup>
import { computed, nextTick, onMounted, onUnmounted, reactive, ref, watch } from 'vue'
import {
  activateService,
  createService,
  deactivateService,
  getService,
  getServiceStatistics,
  getServices,
  searchServices,
  updateService,
} from '../api/services.js'
import { toErrorMessage } from '../api/auth.js'
import { toast } from '../composables/useToast.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'
import { csvFileName, downloadCsv } from '../utils/downloadCsv.js'
import { formatDate as formatConfiguredDate } from '../utils/dateTime.js'
import { formatCurrency as formatConfiguredCurrency, getCurrencySymbol } from '../utils/format.js'

const { hasPermission } = useCurrentUser()
const canManage = computed(() => hasPermission(PERMISSIONS.ServicesManage))
const canExport = computed(() => hasPermission(PERMISSIONS.ServicesExport))
const services = ref([])
const totalCount = ref(0)
const stats = reactive({ total: 0, active: 0, inactive: 0 })
const loading = ref(false)
const loadError = ref('')
const savingService = ref(false)
const exportLoading = ref(false)
const detailLoadingId = ref(null)
const statusLoadingId = ref(null)
const confirmationLoading = ref(false)
const search = ref('')
const statusFilter = ref('active')
const sortBy = ref('name')
const pageSize = ref(10)
const currentPage = ref(1)
const drawerOpen = ref(false)
const editingService = ref(null)
const pendingStatusChange = ref(null)
const formError = ref('')
const priceError = ref('')
const standardLaborHoursError = ref('')
const searchInput = ref(null)
const nameInput = ref(null)
const form = reactive({ name: '', price: '', standardLaborHours: '' })
const currencySymbol = computed(() => getCurrencySymbol())
let requestId = 0
let searchTimer = null
let searchPending = false

const pageCount = computed(() => Math.max(1, Math.ceil(totalCount.value / pageSize.value)))
const rangeStart = computed(() => totalCount.value ? (currentPage.value - 1) * pageSize.value + 1 : 0)
const rangeEnd = computed(() => Math.min(currentPage.value * pageSize.value, totalCount.value))
const sortedServices = computed(() => services.value.slice().sort((a, b) => {
  if (sortBy.value === 'price-desc') return b.price - a.price || a.name.localeCompare(b.name)
  if (sortBy.value === 'price-asc') return a.price - b.price || a.name.localeCompare(b.name)
  if (sortBy.value === 'created') return new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime()
  return a.name.localeCompare(b.name)
}))
const metrics = computed(() => [
  {
    label: 'Total Services',
    value: stats.total,
    detail: 'Catalog items',
    icon: 'layers',
    iconClass: 'bg-surface-container text-primary-container',
  },
  {
    label: 'Active Services',
    value: stats.active,
    detail: `${stats.total ? ((stats.active / stats.total) * 100).toFixed(1) : '0.0'}% of catalog`,
    valueClass: 'text-tertiary',
    icon: 'verified',
    iconClass: 'bg-tertiary-fixed/30 text-tertiary',
  },
  {
    label: 'Inactive Services',
    value: stats.inactive,
    detail: 'Kept for reference',
    valueClass: 'text-on-surface-variant',
    icon: 'inventory_2',
    iconClass: 'bg-secondary-container/50 text-secondary',
  },
])

watch([search, statusFilter, currentPage, pageSize], (values, previous) => {
  const searchChanged = values[0] !== previous[0]
  const statusChanged = values[1] !== previous[1]
  if (searchPending && !searchChanged) return
  if (searchChanged) {
    if (currentPage.value !== 1) currentPage.value = 1
    searchPending = true
    if (searchTimer) clearTimeout(searchTimer)
    searchTimer = setTimeout(() => {
      searchPending = false
      loadServices()
    }, 350)
    return
  }
  if (statusChanged && currentPage.value !== 1) {
    currentPage.value = 1
    return
  }
  loadServices()
})

function getField(record, camelName, pascalName) {
  return record?.[camelName] ?? record?.[pascalName]
}

function normalizeService(record) {
  const id = Number(getField(record, 'id', 'Id'))
  const name = getField(record, 'name', 'Name')
  const price = Number(getField(record, 'price', 'Price'))
  const standardLaborHours = Number(getField(record, 'standardLaborHours', 'StandardLaborHours'))
  const isActive = getField(record, 'isActive', 'IsActive')
  const createdAt = getField(record, 'createdAt', 'CreatedAt')
  if (!Number.isInteger(id) || typeof name !== 'string' || !Number.isFinite(price) || !Number.isFinite(standardLaborHours) || typeof isActive !== 'boolean' || !createdAt) {
    throw new Error('The services endpoint returned an invalid service.')
  }
  return { id, name, price, standardLaborHours, isActive, createdAt }
}

function normalizePage(payload) {
  const records = getField(payload, 'data', 'Data')
  const count = Number(getField(payload, 'totalCount', 'TotalCount'))
  if (!Array.isArray(records) || !Number.isFinite(count)) {
    throw new Error('The services endpoint returned an invalid page.')
  }
  return { services: records.map(normalizeService), totalCount: count }
}

function normalizeStatistics(payload) {
  const total = Number(getField(payload, 'totalServices', 'TotalServices'))
  const active = Number(getField(payload, 'activeServices', 'ActiveServices'))
  const inactive = Number(getField(payload, 'inactiveServices', 'InactiveServices'))
  if (![total, active, inactive].every(Number.isFinite)) {
    throw new Error('The services statistics endpoint returned an invalid response.')
  }
  return { total, active, inactive }
}

function statusParam() {
  if (statusFilter.value === 'all') return undefined
  return statusFilter.value === 'active'
}

function queryParams(page = currentPage.value, size = pageSize.value) {
  const params = { Page: page, PageSize: size }
  const isActive = statusParam()
  if (isActive !== undefined) params.IsActive = isActive
  return params
}

function fetchServices(params, term = search.value.trim()) {
  return term
    ? searchServices({ ...params, SearchTerm: term })
    : getServices(params)
}

async function loadServices() {
  const currentRequestId = ++requestId
  loading.value = true
  loadError.value = ''
  try {
    const [pageResponse, statisticsResponse] = await Promise.all([
      fetchServices(queryParams()),
      getServiceStatistics(),
    ])
    const page = normalizePage(pageResponse)
    const statistics = normalizeStatistics(statisticsResponse)
    if (currentRequestId !== requestId) return

    const lastPage = Math.max(1, Math.ceil(page.totalCount / pageSize.value))
    if (currentPage.value > lastPage) {
      currentPage.value = lastPage
      return
    }

    services.value = page.services
    totalCount.value = page.totalCount
    Object.assign(stats, statistics)
  } catch (error) {
    if (currentRequestId !== requestId) return
    services.value = []
    totalCount.value = 0
    loadError.value = toErrorMessage(error, 'Unable to load services.')
  } finally {
    if (currentRequestId === requestId) loading.value = false
  }
}

function formatCurrency(value) {
  return formatConfiguredCurrency(value)
}

function formatStandardLaborHours(value) {
  return `${Number(value).toFixed(2)} hrs`
}

function formatDate(value) {
  return formatConfiguredDate(value)
}

function serviceCode(id) {
  return `SVC-${String(id).padStart(4, '0')}`
}

async function openCreate() {
  if (!canManage.value) return
  editingService.value = null
  form.name = ''
  form.price = ''
  form.standardLaborHours = ''
  formError.value = ''
  priceError.value = ''
  standardLaborHoursError.value = ''
  drawerOpen.value = true
  await nextTick()
  nameInput.value?.focus()
}

async function openEdit(service) {
  if (!canManage.value || detailLoadingId.value !== null) return
  detailLoadingId.value = service.id
  try {
    const record = normalizeService(await getService(service.id))
    editingService.value = record
    form.name = record.name
    form.price = record.price.toFixed(2)
    form.standardLaborHours = record.standardLaborHours.toFixed(2)
    formError.value = ''
    priceError.value = ''
    standardLaborHoursError.value = ''
    drawerOpen.value = true
    await nextTick()
    nameInput.value?.focus()
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to load this service.'))
  } finally {
    detailLoadingId.value = null
  }
}

function closeDrawer() {
  if (savingService.value) return
  drawerOpen.value = false
  formError.value = ''
  priceError.value = ''
  standardLaborHoursError.value = ''
}

async function saveService() {
  if (!canManage.value) return
  const name = form.name.trim()
  const price = Number(form.price)
  const standardLaborHours = Number(form.standardLaborHours)
  formError.value = ''
  priceError.value = ''
  standardLaborHoursError.value = ''

  if (!name) {
    formError.value = 'Service name cannot be blank.'
    nameInput.value?.focus()
    return
  }
  if (!Number.isFinite(price) || price < 0) {
    priceError.value = 'Enter a valid rate of zero or greater.'
    return
  }
  if (String(form.standardLaborHours).trim() === '' || !Number.isFinite(standardLaborHours) || standardLaborHours < 0) {
    standardLaborHoursError.value = 'Enter valid standard labor hours of zero or greater.'
    return
  }
  if (savingService.value) return

  savingService.value = true
  try {
    if (editingService.value) {
      await updateService(editingService.value.id, { name, price, standardLaborHours })
      toast.success(`Service "${name}" updated.`)
    } else {
      await createService({ name, price, standardLaborHours })
      toast.success(`Service "${name}" created.`)
    }
    drawerOpen.value = false
    if (!editingService.value) currentPage.value = 1
    await loadServices()
  } catch (error) {
    if (error?.response?.status === 400 || error?.response?.status === 409) {
      const message = toErrorMessage(error, 'The service could not be saved.')
      if (error?.response?.status === 409) formError.value = message
      else if (/price/i.test(message)) priceError.value = message
      else if (/standard labor hours/i.test(message)) standardLaborHoursError.value = message
      else formError.value = message
    } else {
      toast.error(toErrorMessage(error, 'Unable to save the service.'))
    }
  } finally {
    savingService.value = false
  }
}

function requestStatusChange(service) {
  if (!canManage.value || statusLoadingId.value !== null || confirmationLoading.value) return
  pendingStatusChange.value = { service, activate: !service.isActive }
}

function cancelStatusChange() {
  if (confirmationLoading.value) return
  pendingStatusChange.value = null
}

async function confirmStatusChange() {
  const change = pendingStatusChange.value
  if (!canManage.value || !change || confirmationLoading.value) return
  confirmationLoading.value = true
  statusLoadingId.value = change.service.id
  try {
    if (change.activate) {
      await activateService(change.service.id)
      toast.success(`Service "${change.service.name}" activated.`)
    } else {
      await deactivateService(change.service.id)
      toast.success(`Service "${change.service.name}" deactivated.`)
    }
    pendingStatusChange.value = null
    await loadServices()
  } catch (error) {
    toast.error(toErrorMessage(error, `Unable to update "${change.service.name}".`))
  } finally {
    statusLoadingId.value = null
    confirmationLoading.value = false
  }
}

async function exportServices() {
  if (!canExport.value || exportLoading.value || !totalCount.value) return
  exportLoading.value = true
  try {
    await downloadCsv('/services/export/csv', csvFileName('services'))
    toast.success('Services exported successfully.')
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to export services.'))
  } finally {
    exportLoading.value = false
  }
}

function resetFilters() {
  const unchanged = !search.value
    && statusFilter.value === 'active'
    && sortBy.value === 'name'
    && pageSize.value === 10
    && currentPage.value === 1
  search.value = ''
  statusFilter.value = 'active'
  sortBy.value = 'name'
  pageSize.value = 10
  currentPage.value = 1
  if (unchanged) loadServices()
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
  loadServices()
})

onUnmounted(() => {
  window.removeEventListener('keydown', handleKeydown)
  if (searchTimer) clearTimeout(searchTimer)
  requestId += 1
})
</script>
