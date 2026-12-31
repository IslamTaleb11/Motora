<template>
  <section class="mx-auto w-full max-w-[1680px] p-space-md sm:p-space-xl">
    <div class="mb-space-xl flex flex-col gap-space-sm">
      <nav class="flex items-center gap-space-xs text-label-md text-on-surface-variant" aria-label="Breadcrumb">
        <RouterLink class="flex items-center gap-1 transition-colors hover:text-primary" to="/customers">
          <span class="material-symbols-outlined text-[15px]">home</span>
          Operations
        </RouterLink>
        <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
        <span>Settings</span>
        <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
        <span class="font-semibold text-on-surface">Payment Methods</span>
      </nav>

      <div class="flex flex-col justify-between gap-space-md md:flex-row md:items-center">
        <div>
          <h1 class="text-headline-xl font-semibold tracking-tight text-on-surface">Payment Methods</h1>
          <p class="mt-0.5 max-w-3xl text-body-md text-on-surface-variant">
            Configure tenders, settlement availability, and cashier-facing payment options for customer checkout.
          </p>
        </div>
        <div class="flex flex-wrap items-center gap-space-sm self-start md:self-auto">
          <button
            class="flex h-9 items-center gap-space-xs rounded-lg bg-surface-container-lowest px-space-md text-label-lg text-on-surface shadow-sm transition-colors hover:bg-surface-container-low disabled:cursor-not-allowed disabled:opacity-60"
            type="button"
            :disabled="exportLoading || !filteredPaymentMethods.length"
            @click="exportPaymentMethods"
          >
            <span class="material-symbols-outlined text-headline-md text-secondary" :class="{ 'animate-spin': exportLoading }">{{ exportLoading ? 'progress_activity' : 'file_download' }}</span>
            {{ exportLoading ? 'Exporting...' : 'Export Config' }}
          </button>
          <button v-if="canManage" class="flex h-9 items-center gap-space-xs rounded-lg bg-primary-container px-space-md text-label-lg text-on-primary shadow-sm transition-colors hover:bg-primary" type="button" @click="openCreate">
            <span class="material-symbols-outlined text-headline-md">add</span>
            Add Payment Method
          </button>
        </div>
      </div>
    </div>

    <div class="mb-space-xl grid grid-cols-1 gap-space-md md:grid-cols-3">
      <article v-for="metric in metrics" :key="metric.label" class="flex items-start justify-between rounded-xl bg-surface-container-lowest p-space-lg shadow-sm">
        <div class="flex flex-col gap-1">
          <span class="text-label-sm uppercase tracking-wider text-outline">{{ metric.label }}</span>
          <div class="flex items-baseline gap-2">
            <span class="text-headline-xl font-semibold tracking-tight text-on-surface">{{ metric.value }}</span>
            <span v-if="metric.badge" class="rounded-full px-2 py-0.5 text-label-sm font-semibold" :class="metric.badgeClass">{{ metric.badge }}</span>
          </div>
          <span class="text-body-sm text-on-surface-variant">{{ metric.detail }}</span>
        </div>
        <div class="flex h-10 w-10 items-center justify-center rounded-lg" :class="metric.iconClass">
          <span class="material-symbols-outlined text-[22px]" :style="metric.iconFill ? { fontVariationSettings: '\'FILL\' 1' } : undefined">{{ metric.icon }}</span>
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
          placeholder="Search payment method name or description..."
          type="search"
          aria-label="Search payment methods"
        />
        <kbd v-if="!search" class="absolute right-2 rounded bg-surface-container-highest px-1.5 py-0.5 text-label-sm text-outline">Ctrl K</kbd>
        <button v-else class="absolute right-2 rounded bg-surface-container-low px-1.5 py-1 text-secondary transition-colors hover:text-on-surface" type="button" aria-label="Clear search" @click="search = ''">
          <span class="material-symbols-outlined block text-[16px]">close</span>
        </button>
      </div>
      <div class="flex w-full flex-wrap items-center justify-end gap-space-sm lg:w-auto">
        <select v-model="statusFilter" class="h-9 cursor-pointer appearance-none rounded-lg bg-surface-container-low px-3 text-label-lg text-on-surface transition-colors focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" aria-label="Filter payment methods by status">
          <option value="all">Status: All</option>
          <option value="active">Status: Active</option>
          <option value="inactive">Status: Inactive</option>
        </select>
        <button
          class="flex h-9 items-center gap-1 rounded-lg bg-surface-container-low px-space-sm text-label-md text-on-surface-variant transition-colors hover:bg-surface-container-high hover:text-on-surface"
          type="button"
          title="Reset filters"
          @click="resetFilters"
        >
          <span class="material-symbols-outlined text-[16px]">restart_alt</span>
          Reset
        </button>
        <button class="flex h-9 w-9 items-center justify-center rounded-lg bg-surface-container-low text-on-surface-variant transition-colors hover:bg-surface-container-high disabled:opacity-60" title="Reload payment methods" aria-label="Reload payment methods" type="button" :disabled="loading" @click="loadPaymentMethods">
          <span class="material-symbols-outlined text-headline-md" :class="{ 'animate-spin': loading }">refresh</span>
        </button>
      </div>
    </div>

    <div class="mb-space-xl overflow-hidden rounded-xl bg-surface-container-lowest shadow-sm">
      <div class="flex flex-col gap-space-xs border-b border-outline-variant/20 bg-surface-container-low px-space-lg py-space-md sm:flex-row sm:items-center sm:justify-between">
        <div class="flex items-center gap-space-sm">
          <span class="text-headline-sm font-semibold text-on-surface">Configured Payment Tenders</span>
          <span class="rounded-full bg-surface-container-highest px-2 py-0.5 text-label-sm font-semibold text-on-surface-variant">{{ filteredPaymentMethods.length }} item{{ filteredPaymentMethods.length === 1 ? '' : 's' }}</span>
        </div>
      </div>

      <div v-if="loadError" class="flex items-center justify-between gap-space-sm bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
        <span>{{ loadError }}</span>
        <button class="shrink-0 rounded bg-surface-container-lowest px-space-sm py-1 text-label-md" type="button" :disabled="loading" @click="loadPaymentMethods">Retry</button>
      </div>

      <div v-if="loading && !paymentMethods.length" class="space-y-0 px-space-md py-2" aria-label="Loading payment methods" aria-live="polite">
        <div v-for="row in 6" :key="row" class="flex items-center gap-space-md border-b border-outline-variant/20 py-4">
          <div class="flex-1 space-y-2">
            <div class="h-4 w-56 animate-pulse rounded bg-surface-container"></div>
            <div class="h-3 w-24 animate-pulse rounded bg-surface-container-low"></div>
          </div>
          <div class="h-4 w-48 animate-pulse rounded bg-surface-container"></div>
          <div class="h-5 w-16 animate-pulse rounded-full bg-surface-container"></div>
        </div>
      </div>

      <ScrollableTable v-else scroll-class="w-full">
        <table class="w-full min-w-[980px] border-collapse text-left">
          <thead class="bg-surface-container-low text-label-sm uppercase tracking-wider text-secondary">
            <tr>
              <th class="px-space-lg py-3 font-semibold">Payment Tender</th>
              <th class="px-space-md py-3 font-semibold">Description</th>
              <th class="px-space-md py-3 text-center font-semibold">Status</th>
              <th class="hidden px-space-md py-3 font-semibold lg:table-cell">Created</th>
              <th class="hidden px-space-md py-3 font-semibold xl:table-cell">Updated</th>
              <th v-if="canManage" class="px-space-lg py-3 text-right font-semibold">Actions</th>
            </tr>
          </thead>
          <tbody v-if="filteredPaymentMethods.length && !loadError" class="text-body-sm text-on-surface">
            <tr
              v-for="method in filteredPaymentMethods"
              :key="method.id"
              class="border-t border-outline-variant/20 transition-colors hover:bg-surface-container-low/60"
              :class="{ 'opacity-75': !method.isActive }"
            >
              <td class="px-space-lg py-3">
                <div class="flex items-center gap-space-sm">
                  <div class="flex h-9 w-9 shrink-0 items-center justify-center rounded-lg bg-surface-container-low text-primary-container">
                    <span class="material-symbols-outlined text-[20px]">{{ paymentIcon(method.name) }}</span>
                  </div>
                  <div class="flex min-w-0 flex-col">
                    <span class="truncate text-label-lg font-semibold text-on-surface" :class="{ 'text-outline line-through': !method.isActive }">{{ method.name }}</span>
                    <span class="font-mono text-label-sm text-outline">{{ methodCode(method.id) }}</span>
                  </div>
                </div>
              </td>
              <td class="max-w-md px-space-md py-3">
                <p class="line-clamp-2 text-body-sm text-on-surface-variant">{{ method.description || 'No description provided.' }}</p>
              </td>
              <td class="px-space-md py-3 text-center">
                <span class="inline-flex items-center gap-1.5 rounded-full px-2.5 py-0.5 text-label-md font-medium" :class="method.isActive ? 'bg-tertiary-fixed text-on-tertiary-fixed-variant' : 'bg-secondary-container text-on-secondary-container'">
                  <span class="h-1.5 w-1.5 rounded-full" :class="method.isActive ? 'bg-tertiary' : 'bg-outline'"></span>
                  {{ method.isActive ? 'Active' : 'Inactive' }}
                </span>
              </td>
              <td class="hidden whitespace-nowrap px-space-md py-3 text-on-surface-variant lg:table-cell">{{ formatDate(method.createdAt) }}</td>
              <td class="hidden whitespace-nowrap px-space-md py-3 text-on-surface-variant xl:table-cell">{{ formatDate(method.updatedAt) }}</td>
              <td v-if="canManage" class="px-space-lg py-3 text-right">
                <div class="inline-flex items-center justify-end gap-1">
                  <button class="flex h-8 w-8 items-center justify-center rounded-lg text-on-surface-variant transition-colors hover:bg-surface-container hover:text-primary disabled:opacity-50" type="button" :disabled="detailLoadingId === method.id" :aria-label="`Edit ${method.name}`" title="Edit payment method" @click="openEdit(method)">
                    <span class="material-symbols-outlined text-[17px]" :class="{ 'animate-spin': detailLoadingId === method.id }">{{ detailLoadingId === method.id ? 'progress_activity' : 'edit' }}</span>
                  </button>
                  <button class="flex h-8 w-8 items-center justify-center rounded-lg transition-colors disabled:opacity-50" :class="method.isActive ? 'text-outline hover:bg-error-container hover:text-error' : 'text-tertiary hover:bg-tertiary-fixed'" type="button" :disabled="statusLoadingId === method.id" :aria-label="`${method.isActive ? 'Deactivate' : 'Activate'} ${method.name}`" :title="`${method.isActive ? 'Deactivate' : 'Activate'} payment method`" @click="requestStatusChange(method)">
                    <span class="material-symbols-outlined text-[17px]" :class="{ 'animate-spin': statusLoadingId === method.id }">{{ statusLoadingId === method.id ? 'progress_activity' : method.isActive ? 'block' : 'check_circle' }}</span>
                  </button>
                </div>
              </td>
            </tr>
          </tbody>
          <tbody v-else-if="!loading">
            <tr>
              <td :colspan="canManage ? 6 : 5" class="px-space-lg py-space-2xl text-center">
                <span class="material-symbols-outlined mb-2 text-3xl text-outline">{{ loadError ? 'cloud_off' : 'search_off' }}</span>
                <p class="text-headline-sm font-semibold text-on-surface">{{ loadError ? 'Payment methods could not be loaded' : 'No payment methods found' }}</p>
                <p class="mt-1 text-body-sm text-secondary">{{ loadError ? 'Check your connection and try again.' : 'Try a different search or status filter.' }}</p>
              </td>
            </tr>
          </tbody>
        </table>
      </ScrollableTable>
    </div>

    <div v-if="drawerOpen && canManage" class="fixed inset-0 z-[60] flex items-center justify-center p-space-md">
      <button class="absolute inset-0 h-full w-full cursor-default bg-on-surface/40 backdrop-blur-[2px]" aria-label="Close payment method editor" type="button" :disabled="saving" @click="closeDrawer"></button>
      <section class="relative flex max-h-[90vh] w-full max-w-xl flex-col overflow-hidden rounded-xl bg-surface-container-lowest shadow-2xl" role="dialog" aria-modal="true" aria-labelledby="payment-method-dialog-title">
        <header class="flex items-center justify-between bg-surface-container-lowest px-space-xl py-space-md shadow-sm">
          <div class="flex items-center gap-space-sm">
            <div class="flex h-8 w-8 items-center justify-center rounded-lg bg-primary-fixed text-primary-container">
              <span class="material-symbols-outlined text-[18px]">payments</span>
            </div>
            <div>
              <h2 id="payment-method-dialog-title" class="text-headline-sm font-semibold text-on-surface">{{ editingMethod ? 'Edit Payment Method' : 'Add New Payment Method' }}</h2>
              <p class="text-label-sm text-on-surface-variant">Configure a tender accepted at customer invoice settlement.</p>
            </div>
          </div>
          <button class="flex h-8 w-8 items-center justify-center rounded-lg text-on-surface-variant transition-colors hover:bg-surface-container disabled:opacity-50" type="button" aria-label="Close payment method editor" :disabled="saving" @click="closeDrawer">
            <span class="material-symbols-outlined text-[20px]">close</span>
          </button>
        </header>

        <form class="flex min-h-0 flex-1 flex-col" @submit.prevent="savePaymentMethod">
          <div class="flex-1 space-y-space-md overflow-y-auto p-space-xl">
            <div>
              <label class="mb-1 block text-label-md font-semibold uppercase tracking-wider text-on-surface" for="payment-method-name">Payment Method Name <span class="text-error">*</span></label>
              <input
                id="payment-method-name"
                ref="nameInput"
                v-model="form.name"
                class="h-9 w-full rounded-lg bg-surface-container-low px-3 text-body-sm text-on-surface placeholder:text-outline transition-all focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20"
                :class="{ 'ring-2 ring-error/30': formError }"
                maxlength="50"
                placeholder="e.g., Cash, Credit Card, Bank Transfer"
                required
                :disabled="saving"
                :aria-invalid="Boolean(formError)"
                @input="formError = ''"
              />
              <p v-if="formError" class="mt-1 text-label-sm text-error" role="alert">{{ formError }}</p>
              <p v-else class="mt-1 text-label-sm text-outline">Must be unique across all workshop payment tenders.</p>
            </div>

            <div>
              <div class="mb-1 flex items-center justify-between">
                <label class="block text-label-md font-semibold uppercase tracking-wider text-on-surface" for="payment-method-description">Cashier Guidance Description</label>
                <span class="text-label-sm text-outline">{{ (form.description || '').length }} / 500</span>
              </div>
              <textarea
                id="payment-method-description"
                v-model="form.description"
                class="w-full rounded-lg bg-surface-container-low p-space-sm text-body-sm text-on-surface placeholder:text-outline transition-all focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20"
                rows="4"
                maxlength="500"
                placeholder="Enter instructions or details displayed to service advisors during checkout..."
                :disabled="saving"
              ></textarea>
              <p class="mt-1 text-label-sm text-outline">Optional. Helps staff choose the correct tender at settlement.</p>
            </div>

            <div>
              <span class="mb-2 block text-label-md font-semibold uppercase tracking-wider text-on-surface">Tender Availability</span>
              <div class="grid grid-cols-1 gap-space-sm sm:grid-cols-2">
                <label class="flex cursor-pointer items-start gap-2.5 rounded-lg bg-surface-container-low p-space-sm transition-colors hover:bg-surface-container">
                  <input v-model="form.isActive" class="mt-0.5 text-primary-container focus:ring-0" type="radio" :value="true" :disabled="saving" />
                  <span class="flex flex-col">
                    <span class="flex items-center gap-1 text-headline-sm text-on-surface"><span class="h-1.5 w-1.5 rounded-full bg-tertiary"></span>Active</span>
                    <span class="text-label-sm leading-tight text-outline">Available immediately in payment selection.</span>
                  </span>
                </label>
                <label class="flex cursor-pointer items-start gap-2.5 rounded-lg bg-surface-container-low p-space-sm transition-colors hover:bg-surface-container">
                  <input v-model="form.isActive" class="mt-0.5 text-primary-container focus:ring-0" type="radio" :value="false" :disabled="saving" />
                  <span class="flex flex-col">
                    <span class="flex items-center gap-1 text-headline-sm text-on-surface"><span class="h-1.5 w-1.5 rounded-full bg-outline"></span>Inactive</span>
                    <span class="text-label-sm leading-tight text-outline">Hidden from cashier settlement options.</span>
                  </span>
                </label>
              </div>
            </div>

            <div class="flex items-start gap-space-sm rounded-lg bg-surface-container-low p-space-sm text-label-sm text-on-surface-variant">
              <span class="material-symbols-outlined mt-0.5 shrink-0 text-[16px] text-primary-container">info</span>
              <span>Deactivating a payment method preserves historical invoices and ledger records. Duplicate names are rejected.</span>
            </div>
          </div>

          <footer class="flex items-center justify-end gap-space-sm border-t border-outline-variant/20 bg-surface-container-low px-space-xl py-space-md">
            <button class="h-9 rounded-lg px-space-md text-label-lg text-on-surface transition-colors hover:bg-surface-container disabled:opacity-60" type="button" :disabled="saving" @click="closeDrawer">Cancel</button>
            <button class="flex h-9 items-center gap-1.5 rounded-lg bg-primary-container px-space-lg text-label-lg text-on-primary shadow-sm transition-colors hover:bg-primary disabled:opacity-60" type="submit" :disabled="saving">
              <span class="material-symbols-outlined text-headline-md" :class="{ 'animate-spin': saving }">{{ saving ? 'progress_activity' : 'save' }}</span>
              {{ saving ? 'Saving...' : editingMethod ? 'Update Payment Method' : 'Save Payment Method' }}
            </button>
          </footer>
        </form>
      </section>
    </div>

    <div v-if="pendingStatusChange && canManage" class="fixed inset-0 z-[70] flex items-center justify-center p-space-md">
      <button class="absolute inset-0 h-full w-full cursor-default bg-on-surface/30 backdrop-blur-[2px]" aria-label="Cancel status change" type="button" :disabled="confirmationLoading" @click="cancelStatusChange"></button>
      <section class="relative flex w-full max-w-md flex-col gap-space-md rounded-xl bg-surface-container-lowest p-space-xl shadow-2xl" role="alertdialog" aria-modal="true" aria-labelledby="payment-method-status-title">
        <div class="mb-space-sm flex h-10 w-10 items-center justify-center rounded-full" :class="pendingStatusChange.activate ? 'bg-tertiary-fixed text-on-tertiary-fixed-variant' : 'bg-error-container text-on-error-container'">
          <span class="material-symbols-outlined text-[22px]">{{ pendingStatusChange.activate ? 'check_circle' : 'pause_circle' }}</span>
        </div>
        <h2 id="payment-method-status-title" class="text-headline-md font-semibold text-on-surface">{{ pendingStatusChange.activate ? 'Activate Payment Method' : 'Deactivate Payment Method' }}</h2>
        <p class="text-body-sm leading-relaxed text-on-surface-variant">
          Are you sure you want to {{ pendingStatusChange.activate ? 'activate' : 'deactivate' }}
          <strong class="text-on-surface">“{{ pendingStatusChange.method.name }}”</strong>?
          {{ pendingStatusChange.activate ? 'It will be available for new payments.' : 'It will no longer appear in cashier payment selection. Historical records will remain intact.' }}
        </p>
        <div class="flex items-center justify-end gap-space-sm">
          <button class="h-9 rounded-lg px-space-md text-label-lg text-on-surface transition-colors hover:bg-surface-container disabled:opacity-60" type="button" :disabled="confirmationLoading" @click="cancelStatusChange">Cancel</button>
          <button class="flex h-9 items-center gap-1 rounded-lg px-space-md text-label-lg shadow-sm transition-colors disabled:opacity-60" :class="pendingStatusChange.activate ? 'bg-tertiary text-on-tertiary hover:opacity-90' : 'bg-error text-on-error hover:opacity-90'" type="button" :disabled="confirmationLoading" @click="confirmStatusChange">
            <span class="material-symbols-outlined text-headline-sm" :class="{ 'animate-spin': confirmationLoading }">{{ confirmationLoading ? 'progress_activity' : pendingStatusChange.activate ? 'check' : 'block' }}</span>
            {{ confirmationLoading ? 'Updating...' : pendingStatusChange.activate ? 'Activate' : 'Deactivate' }}
          </button>
        </div>
      </section>
    </div>
  </section>
</template>

<script setup>
import { computed, nextTick, onMounted, onUnmounted, reactive, ref, watch } from 'vue'
import {
  createPaymentMethod,
  getPaymentMethod,
  getPaymentMethodStatistics,
  getPaymentMethods,
  updatePaymentMethod,
  updatePaymentMethodStatus,
} from '../api/paymentMethods.js'
import { toErrorMessage } from '../api/auth.js'
import { toast } from '../composables/useToast.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'
import { csvFileName, downloadCsv } from '../utils/downloadCsv.js'
import { formatDate as formatConfiguredDate } from '../utils/dateTime.js'

const { hasPermission } = useCurrentUser()
const canManage = computed(() => hasPermission(PERMISSIONS.PaymentMethodsManage))
const paymentMethods = ref([])
const stats = reactive({ total: 0, active: 0, inactive: 0 })
const loading = ref(false)
const loadError = ref('')
const saving = ref(false)
const exportLoading = ref(false)
const detailLoadingId = ref(null)
const statusLoadingId = ref(null)
const confirmationLoading = ref(false)
const search = ref('')
const statusFilter = ref('all')
const drawerOpen = ref(false)
const editingMethod = ref(null)
const pendingStatusChange = ref(null)
const formError = ref('')
const searchInput = ref(null)
const nameInput = ref(null)
const form = reactive({ name: '', description: '', isActive: true })
let requestId = 0

const filteredPaymentMethods = computed(() => {
  const term = search.value.trim().toLowerCase()
  return paymentMethods.value.filter((method) => {
    if (!term) return true
    return method.name.toLowerCase().includes(term)
      || (method.description || '').toLowerCase().includes(term)
      || methodCode(method.id).toLowerCase().includes(term)
  })
})

const metrics = computed(() => [
  {
    label: 'Total Payment Methods',
    value: stats.total,
    detail: 'Configured tenders in registry',
    icon: 'credit_card',
    iconClass: 'bg-surface-container-high text-primary-container',
  },
  {
    label: 'Active Methods',
    value: stats.active,
    badge: stats.total ? `${Math.round((stats.active / stats.total) * 100)}% Available` : '0% Available',
    badgeClass: 'bg-surface-container-high text-tertiary',
    detail: 'Available at cashier terminal & invoices',
    icon: 'check_circle',
    iconFill: true,
    iconClass: 'bg-surface-container-high text-tertiary',
  },
  {
    label: 'Inactive / Suspended',
    value: stats.inactive,
    badge: 'Preserved',
    badgeClass: 'bg-surface-container-high text-secondary',
    detail: 'Suspended from checkout tender selection',
    icon: 'pause_circle',
    iconClass: 'bg-surface-container-high text-secondary',
  },
])

function getField(record, camelName, pascalName) {
  return record?.[camelName] ?? record?.[pascalName]
}

function normalizePaymentMethod(record) {
  const id = Number(getField(record, 'id', 'Id'))
  const name = getField(record, 'name', 'Name')
  const description = getField(record, 'description', 'Description')
  const isActive = getField(record, 'isActive', 'IsActive')
  const createdAt = getField(record, 'createdAt', 'CreatedAt')
  const updatedAt = getField(record, 'updatedAt', 'UpdatedAt')
  if (!Number.isInteger(id) || typeof name !== 'string' || typeof isActive !== 'boolean' || !createdAt) {
    throw new Error('The payment methods endpoint returned an invalid payment method.')
  }
  return {
    id,
    name,
    description: typeof description === 'string' ? description : '',
    isActive,
    createdAt,
    updatedAt: updatedAt || null,
  }
}

function normalizeStatistics(payload) {
  const total = Number(getField(payload, 'totalPaymentMethods', 'TotalPaymentMethods'))
  const active = Number(getField(payload, 'activePaymentMethods', 'ActivePaymentMethods'))
  const inactive = Number(getField(payload, 'inactivePaymentMethods', 'InactivePaymentMethods'))
  if (![total, active, inactive].every(Number.isFinite)) {
    throw new Error('The payment method statistics endpoint returned an invalid response.')
  }
  return { total, active, inactive }
}

function statusParam() {
  if (statusFilter.value === 'all') return undefined
  return statusFilter.value === 'active'
}

async function loadPaymentMethods() {
  const currentRequestId = ++requestId
  loading.value = true
  loadError.value = ''
  try {
    const params = {}
    const isActive = statusParam()
    if (isActive !== undefined) params.isActive = isActive
    const [listResponse, statisticsResponse] = await Promise.all([
      getPaymentMethods(params),
      getPaymentMethodStatistics(),
    ])
    if (!Array.isArray(listResponse)) {
      throw new Error('The payment methods endpoint returned an invalid response.')
    }
    const normalized = listResponse.map(normalizePaymentMethod)
    const normalizedStats = normalizeStatistics(statisticsResponse)
    if (currentRequestId !== requestId) return
    paymentMethods.value = normalized
    Object.assign(stats, normalizedStats)
  } catch (error) {
    if (currentRequestId !== requestId) return
    paymentMethods.value = []
    Object.assign(stats, { total: 0, active: 0, inactive: 0 })
    loadError.value = toErrorMessage(error, 'Unable to load payment methods.')
  } finally {
    if (currentRequestId === requestId) loading.value = false
  }
}

function formatDate(value) {
  return formatConfiguredDate(value)
}

function methodCode(id) {
  return `PM-${String(id).padStart(4, '0')}`
}

function paymentIcon(name = '') {
  const n = String(name).toLowerCase()
  if (n.includes('cash')) return 'payments'
  if (n.includes('bank') || n.includes('wire') || n.includes('transfer')) return 'account_balance'
  if (n.includes('debit')) return 'pin'
  if (n.includes('credit') || n.includes('card') || n.includes('visa') || n.includes('master')) return 'credit_card'
  if (n.includes('mobile') || n.includes('wallet') || n.includes('qr') || n.includes('baridi')) return 'qr_code_scanner'
  if (n.includes('check') || n.includes('cheque') || n.includes('ccp') || n.includes('postal')) return 'receipt_long'
  if (n.includes('fleet') || n.includes('corporate') || n.includes('voucher')) return 'badge'
  return 'account_balance_wallet'
}

async function openCreate() {
  if (!canManage.value) return
  editingMethod.value = null
  form.name = ''
  form.description = ''
  form.isActive = true
  formError.value = ''
  drawerOpen.value = true
  await nextTick()
  nameInput.value?.focus()
}

async function openEdit(method) {
  if (!canManage.value || detailLoadingId.value !== null) return
  detailLoadingId.value = method.id
  try {
    const record = normalizePaymentMethod(await getPaymentMethod(method.id))
    editingMethod.value = record
    form.name = record.name
    form.description = record.description || ''
    form.isActive = record.isActive
    formError.value = ''
    drawerOpen.value = true
    await nextTick()
    nameInput.value?.focus()
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to load this payment method.'))
  } finally {
    detailLoadingId.value = null
  }
}

function closeDrawer() {
  if (saving.value) return
  drawerOpen.value = false
  formError.value = ''
}

async function savePaymentMethod() {
  if (!canManage.value) return
  const name = form.name.trim()
  const description = form.description.trim()
  formError.value = ''
  if (!name) {
    formError.value = 'Payment method name cannot be blank.'
    nameInput.value?.focus()
    return
  }
  if (saving.value) return

  saving.value = true
  try {
    const payload = { name, description, isActive: form.isActive }
    if (editingMethod.value) {
      await updatePaymentMethod(editingMethod.value.id, payload)
      toast.success(`Payment method "${name}" updated.`)
    } else {
      await createPaymentMethod(payload)
      toast.success(`Payment method "${name}" created.`)
    }
    drawerOpen.value = false
    await loadPaymentMethods()
  } catch (error) {
    if (error?.response?.status === 400 || error?.response?.status === 409) {
      formError.value = toErrorMessage(error, 'The payment method could not be saved.')
    } else {
      toast.error(toErrorMessage(error, 'Unable to save the payment method.'))
    }
  } finally {
    saving.value = false
  }
}

function requestStatusChange(method) {
  if (!canManage.value || statusLoadingId.value !== null || confirmationLoading.value) return
  pendingStatusChange.value = { method, activate: !method.isActive }
}

function cancelStatusChange() {
  if (confirmationLoading.value) return
  pendingStatusChange.value = null
}

async function confirmStatusChange() {
  const change = pendingStatusChange.value
  if (!canManage.value || !change || confirmationLoading.value) return
  confirmationLoading.value = true
  statusLoadingId.value = change.method.id
  try {
    await updatePaymentMethodStatus(change.method.id, change.activate)
    toast.success(`Payment method "${change.method.name}" ${change.activate ? 'activated' : 'deactivated'}.`)
    pendingStatusChange.value = null
    await loadPaymentMethods()
  } catch (error) {
    toast.error(toErrorMessage(error, `Unable to update "${change.method.name}".`))
  } finally {
    statusLoadingId.value = null
    confirmationLoading.value = false
  }
}

async function exportPaymentMethods() {
  if (exportLoading.value || !filteredPaymentMethods.value.length) return
  exportLoading.value = true
  try {
    await downloadCsv('/payment-methods/export/csv', csvFileName('payment-methods'))
    toast.success('Payment methods exported successfully.')
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to export payment methods.'))
  } finally {
    exportLoading.value = false
  }
}

function resetFilters() {
  search.value = ''
  statusFilter.value = 'all'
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

function handleStatusFilterChange() {
  loadPaymentMethods()
}

onMounted(() => {
  window.addEventListener('keydown', handleKeydown)
  loadPaymentMethods()
})

onUnmounted(() => {
  window.removeEventListener('keydown', handleKeydown)
  requestId += 1
})

watch(statusFilter, () => {
  handleStatusFilterChange()
})
</script>
