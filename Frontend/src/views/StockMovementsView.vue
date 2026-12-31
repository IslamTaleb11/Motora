<template>
  <section class="mx-auto w-full max-w-[1680px] px-space-md pb-space-2xl pt-space-md sm:px-space-xl">
    <header class="mb-space-lg flex flex-col gap-space-md">
      <div class="flex flex-col gap-space-sm">
        <nav class="flex flex-wrap items-center gap-space-xs text-label-md text-on-surface-variant" aria-label="Breadcrumb">
          <span>Operations</span>
          <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
          <span>Inventory &amp; Management</span>
          <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
          <span class="font-semibold text-on-surface">Stock Movements</span>
        </nav>
        <div class="flex flex-col justify-between gap-space-md md:flex-row md:items-center">
          <div>
            <div class="flex flex-wrap items-center gap-space-sm">
              <h1 class="text-headline-xl font-semibold tracking-tight text-on-surface">Stock Movements</h1>
            </div>
          </div>
          <div class="flex flex-wrap items-center gap-space-sm">
            <button class="flex h-9 items-center gap-space-xs rounded-lg bg-surface-container-lowest px-space-sm text-label-lg text-on-surface-variant shadow-sm transition-colors hover:bg-surface-container hover:text-on-surface disabled:opacity-50" title="Refresh ledger" type="button" :disabled="loading || statsLoading" @click="refreshLedger">
              <span class="material-symbols-outlined text-[18px]" :class="{ 'animate-spin': loading || statsLoading }">sync</span>
              <span>Refresh</span>
            </button>
            <button v-if="canExport" class="flex h-9 items-center gap-space-xs rounded-lg bg-primary-container px-space-md text-label-lg font-medium text-on-primary shadow-sm transition-colors hover:bg-primary disabled:opacity-50" title="Export the current page of results" type="button" :disabled="!movements.length" @click="exportCsv">
              <span class="material-symbols-outlined text-[18px]">file_download</span>
              Export CSV
            </button>
          </div>
        </div>
      </div>

      <div v-if="loadError || statsError" class="flex flex-wrap items-center justify-between gap-space-sm rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
        <span>{{ loadError || statsError }}</span>
        <button class="rounded bg-surface-container-lowest px-space-sm py-1 text-label-md text-on-surface" type="button" @click="refreshLedger">Retry</button>
      </div>
    </header>

    <section class="mb-space-lg grid grid-cols-2 gap-space-md md:grid-cols-3 xl:grid-cols-6" aria-label="Movement statistics">
      <article v-for="card in statisticCards" :key="card.label" class="flex flex-col justify-between rounded-xl bg-surface-container-lowest p-space-md shadow-sm">
        <div class="mb-space-xs flex items-center justify-between text-label-sm font-semibold uppercase tracking-wider text-outline">
          <span>{{ card.label }}</span>
          <span class="flex h-7 w-7 items-center justify-center rounded-lg" :class="card.iconClass">
            <span class="material-symbols-outlined text-[16px]">{{ card.icon }}</span>
          </span>
        </div>
        <div>
          <p class="text-headline-lg font-semibold tracking-tight text-on-surface">{{ statsLoading ? '—' : card.value.toLocaleString() }}</p>
          <p class="mt-0.5 flex items-center gap-1 text-label-sm" :class="card.noteClass">
            <span class="material-symbols-outlined text-[13px]">{{ card.noteIcon }}</span>
            {{ card.note }}
          </p>
        </div>
      </article>
    </section>

    <section class="mb-space-md rounded-xl bg-surface-container-lowest p-space-md shadow-sm">
      <div class="flex flex-col items-stretch justify-between gap-space-md lg:flex-row lg:items-center">
        <label class="relative min-w-[260px] flex-1">
          <span class="material-symbols-outlined pointer-events-none absolute left-3 top-2.5 text-[18px] text-outline">search</span>
          <input v-model="searchTerm" class="h-9 w-full rounded-lg bg-surface-container-low pl-9 pr-3 font-mono text-body-sm text-on-surface placeholder:text-outline transition-all focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" placeholder="Search part name, SKU, reference ID, or reason..." type="search" aria-label="Search stock movements" />
        </label>
        <div class="flex flex-wrap items-center gap-space-xs">
          <input v-model.number="filters.partId" class="h-9 w-28 rounded-lg bg-surface-container-low px-space-sm text-label-lg text-on-surface placeholder:text-outline focus:outline-none focus:ring-2 focus:ring-primary/20" type="number" min="1" step="1" placeholder="Part ID" aria-label="Filter by part ID" />
          <input v-model.number="filters.referenceId" class="h-9 w-32 rounded-lg bg-surface-container-low px-space-sm text-label-lg text-on-surface placeholder:text-outline focus:outline-none focus:ring-2 focus:ring-primary/20" type="number" min="1" step="1" placeholder="Reference ID" aria-label="Filter by reference ID" />
          <select v-model="filters.type" class="h-9 rounded-lg bg-surface-container-low px-space-sm text-label-lg text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20" aria-label="Filter by movement type">
            <option value="">All Types</option>
            <option value="1">Purchase</option>
            <option value="2">Consumption</option>
            <option value="3">Return</option>
            <option value="4">Damage</option>
            <option value="5">Adjustment</option>
          </select>
          <select v-model="filters.reference" class="h-9 rounded-lg bg-surface-container-low px-space-sm text-label-lg text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20" aria-label="Filter by reference type">
            <option value="">All References</option>
            <option value="1">Parts Purchase</option>
            <option value="2">Repair Order</option>
            <option value="3">Supplier Return</option>
            <option value="4">Stock Adjustment</option>
          </select>
          <label class="flex h-9 items-center gap-1 rounded-lg bg-surface-container-low px-2 text-label-sm text-outline">
            <span class="sr-only">Start date</span>
            <input v-model="filters.dateFrom" class="w-32 bg-transparent text-label-sm text-on-surface focus:outline-none" type="date" aria-label="Start date" />
            <span>to</span>
            <span class="sr-only">End date</span>
            <input v-model="filters.dateTo" class="w-32 bg-transparent text-label-sm text-on-surface focus:outline-none" type="date" aria-label="End date" />
          </label>
          <button class="flex h-9 items-center gap-1 rounded-lg bg-surface-container-low px-space-sm text-label-lg text-on-surface-variant transition-colors hover:bg-surface-container-high hover:text-on-surface" title="Clear filters" type="button" @click="clearFilters">
            <span class="material-symbols-outlined text-[16px]">close</span>
            Reset
          </button>
        </div>
      </div>
      <div class="mt-space-sm flex flex-wrap items-center justify-between gap-space-sm border-t border-outline-variant/20 pt-space-sm text-label-sm text-outline">
        <div class="flex flex-wrap items-center gap-space-sm">
          <span>Showing <strong class="text-on-surface">{{ movements.length }}</strong> of <strong class="text-on-surface">{{ totalCount }}</strong> movements</span>
        </div>
        <span v-if="lastUpdated" class="font-mono">Updated {{ formatConfiguredTime(lastUpdated) }}</span>
      </div>
    </section>

    <div class="grid grid-cols-1 items-start gap-space-lg" :class="selectedMovement ? 'xl:grid-cols-12' : ''">
      <section class="min-w-0 rounded-xl bg-surface-container-lowest shadow-sm" :class="selectedMovement ? 'xl:col-span-8' : ''" aria-label="Stock movement records">
        <div v-if="loading && !movements.length" class="flex items-center justify-center gap-space-sm px-4 py-16 text-body-sm text-on-surface-variant">
          <span class="material-symbols-outlined animate-spin">progress_activity</span>
          Loading stock movements...
        </div>
        <div v-else-if="loadError && !movements.length" class="px-space-md py-space-2xl text-center text-body-sm text-on-error-container">
          {{ loadError }}
        </div>
        <ScrollableTable v-else-if="movements.length" scroll-class="movement-table-scroll w-full rounded-xl" role="region" aria-label="Stock movements table; scroll horizontally to see all columns" tabindex="0">
          <table class="w-full min-w-[1000px] text-left text-body-sm text-on-surface">
            <thead>
              <tr class="bg-surface-container-low text-label-sm font-semibold uppercase tracking-wider text-on-surface-variant">
                <th class="px-space-md py-3">Movement ID</th>
                <th class="px-space-sm py-3">Part / SKU</th>
                <th class="px-space-sm py-3">Type</th>
                <th class="px-space-sm py-3">Reference</th>
                <th class="px-space-sm py-3 text-right">Delta</th>
                <th class="px-space-sm py-3 text-right">Before / After</th>
                <th class="px-space-sm py-3">Timestamp</th>
                <th class="px-space-sm py-3">Actor</th>
                <th class="px-space-md py-3 text-right">Inspect</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-outline-variant/15">
              <tr v-for="movement in movements" :key="movement.id" class="group transition-colors hover:bg-surface-container-low" :class="{ 'bg-primary/5': selectedMovement?.id === movement.id }">
                <td class="whitespace-nowrap px-space-md py-3 font-mono font-semibold" :class="selectedMovement?.id === movement.id ? 'text-primary' : 'text-on-surface'">
                  <div class="flex items-center gap-1">
                    {{ movementLabel(movement) }}
                    <button class="rounded p-0.5 text-outline opacity-0 transition-opacity hover:text-on-surface group-hover:opacity-100 focus:opacity-100" type="button" title="Copy movement ID" :aria-label="`Copy ${movementLabel(movement)}`" @click="copyId(movementLabel(movement))">
                      <span class="material-symbols-outlined text-[13px]">content_copy</span>
                    </button>
                  </div>
                </td>
                <td class="px-space-sm py-3">
                  <div class="flex min-w-40 flex-col">
                    <span class="max-w-[190px] truncate font-semibold text-on-surface">{{ movement.partName }}</span>
                    <span class="mt-0.5 font-mono text-label-sm text-outline">{{ movement.sku }}</span>
                  </div>
                </td>
                <td class="whitespace-nowrap px-space-sm py-3">
                  <span class="inline-flex items-center gap-1 rounded-full px-2 py-0.5 text-label-sm font-semibold" :class="typeClass(movement.type)">
                    <span class="material-symbols-outlined text-[13px]">{{ typeIcon(movement.type) }}</span>
                    {{ movementTypeName(movement.type) }}
                  </span>
                </td>
                <td class="whitespace-nowrap px-space-sm py-3">
                  <div class="flex flex-col">
                    <span class="text-label-sm text-outline">{{ referenceTypeName(movement.referenceType) }}</span>
                    <span class="font-mono text-[11px] font-medium text-primary">{{ referenceLabel(movement) }}</span>
                  </div>
                </td>
                <td class="whitespace-nowrap px-space-sm py-3 text-right">
                  <span class="inline-flex items-center justify-end gap-0.5 font-mono font-bold" :class="movement.quantityDelta >= 0 ? 'text-tertiary' : 'text-error'">
                    <span class="material-symbols-outlined text-[14px]">{{ movement.quantityDelta >= 0 ? 'arrow_upward' : 'arrow_downward' }}</span>
                    {{ signedQuantity(movement) }}
                  </span>
                </td>
                <td class="whitespace-nowrap px-space-sm py-3 text-right font-mono text-[11px] text-outline">
                  {{ movement.quantityBefore }} <span class="mx-0.5 text-outline-variant">→</span>
                  <strong class="text-on-surface">{{ movement.quantityAfter }}</strong>
                </td>
                <td class="whitespace-nowrap px-space-sm py-3">
                  <div class="flex flex-col">
                    <span>{{ formatDate(movement.date) }}</span>
                    <span class="font-mono text-[11px] text-outline">{{ formatTime(movement.date) }}</span>
                  </div>
                </td>
                <td class="whitespace-nowrap px-space-sm py-3">
                  <div class="flex items-center gap-1.5">
                    <span class="flex h-5 w-5 items-center justify-center rounded-full bg-surface-container-highest text-[10px] font-bold text-on-surface-variant">{{ movement.actor.charAt(0) }}</span>
                    <span class="text-label-sm text-on-surface-variant">{{ movement.actor }}</span>
                  </div>
                </td>
                <td class="px-space-md py-3 text-right">
                  <button class="flex h-7 w-7 items-center justify-center rounded-lg bg-surface-container-low text-on-surface-variant transition-colors hover:bg-primary-container hover:text-on-primary" type="button" title="Inspect record" :aria-label="`Inspect ${movementLabel(movement)}`" @click.stop="selectMovement(movement)">
                    <span class="material-symbols-outlined text-[16px]">visibility</span>
                  </button>
                </td>
              </tr>
            </tbody>
          </table>
        </ScrollableTable>
        <div v-else class="flex flex-col items-center justify-center px-4 py-16 text-center">
          <span class="material-symbols-outlined mb-space-md flex h-12 w-12 items-center justify-center rounded-full bg-surface-container-low text-[24px] text-outline">filter_alt_off</span>
          <h2 class="text-headline-md font-semibold text-on-surface">No movements match these filters</h2>
          <p class="mt-1 max-w-md text-body-sm text-on-surface-variant">Try changing the search term, movement type, reference, or date range.</p>
          <button class="mt-space-md h-9 rounded-lg bg-surface-container-low px-space-md text-label-lg text-on-surface transition-colors hover:bg-surface-container-high" type="button" @click="clearFilters">Clear filters</button>
        </div>
        <footer v-if="movements.length" class="flex flex-col items-center justify-between gap-space-sm border-t border-outline-variant/20 px-space-md py-space-sm text-label-sm text-outline sm:flex-row">
          <div class="flex items-center gap-space-sm">
            <span>Showing {{ rangeStart }}–{{ rangeEnd }} of {{ totalCount }}</span>
            <label class="flex items-center gap-1.5">
              Per page
              <select v-model.number="pageSize" class="h-8 rounded-lg bg-surface-container-low px-2 text-label-sm text-on-surface" aria-label="Movements per page" @change="changePageSize">
                <option :value="10">10</option><option :value="20">20</option><option :value="50">50</option><option :value="100">100</option>
              </select>
            </label>
          </div>
          <div class="flex items-center gap-1">
            <button class="rounded-lg bg-surface-container-low px-space-sm py-1.5 text-on-surface disabled:opacity-50" type="button" aria-label="First stock movements page" :disabled="pageNumber <= 1 || loading" @click="changePage(1)">
              <span class="material-symbols-outlined text-[18px]">first_page</span>
            </button>
            <button class="rounded-lg bg-surface-container-low px-space-sm py-1.5 text-on-surface disabled:opacity-50" type="button" :disabled="pageNumber <= 1 || loading" @click="changePage(pageNumber - 1)">Previous</button>
            <span class="px-space-sm">Page {{ pageNumber }} of {{ totalPages }}</span>
            <button class="rounded-lg bg-surface-container-low px-space-sm py-1.5 text-on-surface disabled:opacity-50" type="button" :disabled="pageNumber >= totalPages || loading" @click="changePage(pageNumber + 1)">Next</button>
            <button class="rounded-lg bg-surface-container-low px-space-sm py-1.5 text-on-surface disabled:opacity-50" type="button" aria-label="Last stock movements page" :disabled="pageNumber >= totalPages || loading" @click="changePage(totalPages)">
              <span class="material-symbols-outlined text-[18px]">last_page</span>
            </button>
          </div>
        </footer>
      </section>

      <aside v-if="selectedMovement" class="overflow-hidden rounded-xl bg-surface-container-lowest shadow-sm xl:col-span-4" aria-label="Movement details">
        <header class="flex items-start justify-between gap-space-sm border-b border-outline-variant/20 px-space-md py-space-md">
          <div>
            <span class="text-label-sm font-semibold uppercase tracking-wider text-outline">Movement details</span>
            <h2 class="mt-1 font-mono text-headline-md font-semibold text-on-surface">{{ movementLabel(selectedMovement) }}</h2>
          </div>
          <button class="flex h-8 w-8 items-center justify-center rounded-lg text-outline transition-colors hover:bg-surface-container-low hover:text-on-surface" type="button" aria-label="Close movement details" @click="selectedMovement = null">
            <span class="material-symbols-outlined">close</span>
          </button>
        </header>
        <div v-if="detailsLoading" class="flex items-center justify-center gap-space-sm p-space-lg text-body-sm text-on-surface-variant"><span class="material-symbols-outlined animate-spin">progress_activity</span>Loading movement details...</div>
        <div v-if="detailsError" class="mx-space-md mt-space-md rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">{{ detailsError }}</div>
        <div class="max-h-[calc(100vh-13rem)] space-y-space-md overflow-y-auto p-space-md">
          <section>
            <span class="mb-space-sm block text-label-sm font-semibold uppercase tracking-wider text-outline">Quantity Delta Sequence</span>
            <div class="flex items-center justify-between gap-space-xs">
              <div class="flex-1 rounded-lg bg-surface-container-low p-space-sm text-center">
                <span class="block text-label-sm text-outline">Before</span>
                <span class="font-mono text-headline-md font-semibold text-secondary">{{ selectedMovement.quantityBefore }}</span>
              </div>
              <div class="flex flex-col items-center px-1">
                <span class="flex items-center gap-0.5 font-mono text-label-lg font-bold" :class="selectedMovement.quantityDelta >= 0 ? 'text-tertiary' : 'text-error'">
                  <span class="material-symbols-outlined text-[14px]">{{ selectedMovement.quantityDelta >= 0 ? 'arrow_forward' : 'arrow_back' }}</span>
                  {{ signedQuantity(selectedMovement) }}
                </span>
                <span class="text-label-sm uppercase text-outline">{{ selectedMovement.quantityDelta >= 0 ? 'Inbound' : 'Outbound' }}</span>
              </div>
              <div class="flex-1 rounded-lg bg-primary-container p-space-sm text-center text-on-primary">
                <span class="block text-label-sm text-on-primary/80">After</span>
                <span class="font-mono text-headline-md font-semibold">{{ selectedMovement.quantityAfter }}</span>
              </div>
            </div>
          </section>
          <section>
            <div class="mb-space-xs flex items-center justify-between">
              <span class="text-label-sm font-semibold uppercase tracking-wider text-outline">Part</span>
              <span class="font-mono text-label-sm text-primary">#{{ selectedMovement.partId }}</span>
            </div>
            <div class="rounded-lg bg-surface-container-low p-space-sm">
              <h3 class="font-semibold text-on-surface">{{ selectedMovement.partName }}</h3>
              <span class="font-mono text-label-sm text-on-surface-variant">{{ selectedMovement.sku }}</span>
            </div>
          </section>
          <section>
            <span class="mb-space-xs block text-label-sm font-semibold uppercase tracking-wider text-outline">Movement Audit Data</span>
            <dl class="space-y-2.5 rounded-lg bg-surface-container-low p-space-sm text-body-sm">
              <div class="flex items-center justify-between gap-space-sm"><dt class="text-outline">Movement Type</dt><dd class="font-semibold text-on-surface">{{ movementTypeName(selectedMovement.type) }}</dd></div>
              <div class="flex items-center justify-between gap-space-sm"><dt class="text-outline">Timestamp</dt><dd class="font-mono text-[11px] text-on-surface">{{ formatDate(selectedMovement.date) }} · {{ formatTime(selectedMovement.date) }}</dd></div>
              <div class="flex items-center justify-between gap-space-sm"><dt class="text-outline">Logged By</dt><dd class="text-right font-medium text-on-surface">{{ selectedMovement.actor }}</dd></div>
              <div class="flex flex-col gap-1 pt-1"><dt class="text-label-sm text-outline">Reason / Memo</dt><dd class="rounded bg-surface-container-lowest p-2 text-[11px] leading-relaxed text-on-surface">{{ selectedMovement.reason || 'No reason provided.' }}</dd></div>
            </dl>
          </section>
          <section>
            <span class="mb-space-xs block text-label-sm font-semibold uppercase tracking-wider text-outline">Reference</span>
            <div class="flex items-center justify-between gap-space-sm rounded-lg bg-surface-container-low p-space-sm text-label-sm">
              <span class="text-outline">{{ referenceTypeName(selectedMovement.referenceType) }}</span>
              <span class="font-mono font-semibold text-primary">{{ referenceLabel(selectedMovement) }}</span>
            </div>
          </section>
        </div>
      </aside>
    </div>
  </section>
</template>

<script setup>
import { computed, onBeforeUnmount, onMounted, reactive, ref, watch } from 'vue'
import {
  getStockMovement,
  getStockMovementStatistics,
  getStockMovements,
  searchStockMovements,
} from '../api/stockMovements.js'
import { toast } from '../composables/useToast.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'
import { csvFileName, downloadCsv } from '../utils/downloadCsv.js'
import {
  formatDate as formatConfiguredDate,
  formatTime as formatConfiguredTime,
} from '../utils/dateTime.js'

const { hasPermission } = useCurrentUser()
const canExport = computed(() => hasPermission(PERMISSIONS.StockMovementsExport))
const movements = ref([])
const selectedMovement = ref(null)
const searchTerm = ref('')
const filters = reactive({
  partId: null,
  referenceId: null,
  type: '',
  reference: '',
  dateFrom: '',
  dateTo: '',
})
const stats = ref({
  totalMovements: 0,
  purchaseMovements: 0,
  consumptionMovements: 0,
  returnMovements: 0,
  damageMovements: 0,
  adjustmentMovements: 0,
})
const pageNumber = ref(1)
const pageSize = ref(20)
const totalCount = ref(0)
const totalPages = ref(0)
const loading = ref(false)
const statsLoading = ref(false)
const detailsLoading = ref(false)
const loadError = ref('')
const statsError = ref('')
const detailsError = ref('')
const lastUpdated = ref(null)
const statisticCards = computed(() => [
  { label: 'Total Ledger', value: stats.value.totalMovements, icon: 'receipt_long', iconClass: 'bg-surface-container text-primary', noteIcon: 'check_circle', note: 'Movement records', noteClass: 'text-outline' },
  { label: 'Purchases', value: stats.value.purchaseMovements, icon: 'local_shipping', iconClass: 'bg-tertiary-fixed/40 text-tertiary', noteIcon: 'south_east', note: 'Purchase events', noteClass: 'font-medium text-tertiary' },
  { label: 'Consumption', value: stats.value.consumptionMovements, icon: 'build', iconClass: 'bg-primary-fixed text-primary', noteIcon: 'north_east', note: 'Consumption events', noteClass: 'text-on-surface-variant' },
  { label: 'Returns', value: stats.value.returnMovements, icon: 'assignment_return', iconClass: 'bg-tertiary-fixed/30 text-tertiary', noteIcon: 'undo', note: 'Return events', noteClass: 'font-medium text-tertiary' },
  { label: 'Damages', value: stats.value.damageMovements, icon: 'report_problem', iconClass: 'bg-error-container text-error', noteIcon: 'delete_sweep', note: 'Damage events', noteClass: 'font-medium text-error' },
  { label: 'Adjustments', value: stats.value.adjustmentMovements, icon: 'tune', iconClass: 'bg-secondary-container text-on-secondary-fixed', noteIcon: 'swap_horiz', note: 'Adjustment events', noteClass: 'text-outline' },
])

const rangeStart = computed(() => totalCount.value ? ((pageNumber.value - 1) * pageSize.value) + 1 : 0)
const rangeEnd = computed(() => Math.min(pageNumber.value * pageSize.value, totalCount.value))

let listRequestId = 0
let detailRequestId = 0
let searchTimer = null

function valueFrom(record, camelName, pascalName) {
  return record?.[camelName] ?? record?.[pascalName]
}

function normalizeMovement(record) {
  const quantityBefore = Number(valueFrom(record, 'quantityBefore', 'QuantityBefore')) || 0
  const quantityAfter = Number(valueFrom(record, 'quantityAfter', 'QuantityAfter')) || 0
  const type = Number(valueFrom(record, 'movementType', 'MovementType')) || 0
  let quantityDelta = quantityAfter - quantityBefore
  if (quantityDelta === 0) {
    const quantity = Math.abs(Number(valueFrom(record, 'quantity', 'Quantity')) || 0)
    quantityDelta = [2, 4].includes(type) ? -quantity : quantity
  }
  const movementDate = valueFrom(record, 'movementDate', 'MovementDate')
  const createdByName = valueFrom(record, 'createdByName', 'CreatedByName')

  return {
    id: Number(valueFrom(record, 'id', 'Id')),
    partId: Number(valueFrom(record, 'partId', 'PartId')),
    partName: String(valueFrom(record, 'partName', 'PartName') || 'Unknown part'),
    sku: String(valueFrom(record, 'sku', 'SKU') || '—'),
    type,
    referenceType: valueFrom(record, 'referenceType', 'ReferenceType') == null
      ? null
      : Number(valueFrom(record, 'referenceType', 'ReferenceType')),
    referenceId: valueFrom(record, 'referenceId', 'ReferenceId') == null
      ? null
      : Number(valueFrom(record, 'referenceId', 'ReferenceId')),
    quantity: Number(valueFrom(record, 'quantity', 'Quantity')) || Math.abs(quantityDelta),
    quantityBefore,
    quantityAfter,
    quantityDelta,
    date: movementDate,
    actor: String(createdByName || 'System'),
    reason: String(valueFrom(record, 'reason', 'Reason') || ''),
  }
}

function normalizeStatistics(record) {
  return {
    totalMovements: Number(valueFrom(record, 'totalMovements', 'TotalMovements')) || 0,
    purchaseMovements: Number(valueFrom(record, 'purchaseMovements', 'PurchaseMovements')) || 0,
    consumptionMovements: Number(valueFrom(record, 'consumptionMovements', 'ConsumptionMovements')) || 0,
    returnMovements: Number(valueFrom(record, 'returnMovements', 'ReturnMovements')) || 0,
    damageMovements: Number(valueFrom(record, 'damageMovements', 'DamageMovements')) || 0,
    adjustmentMovements: Number(valueFrom(record, 'adjustmentMovements', 'AdjustmentMovements')) || 0,
  }
}

function queryParams() {
  const params = {
    PageNumber: pageNumber.value,
    PageSize: pageSize.value,
  }
  const partId = Number(filters.partId)
  if (Number.isInteger(partId) && partId > 0) params.PartId = partId
  const referenceId = Number(filters.referenceId)
  if (Number.isInteger(referenceId) && referenceId > 0) params.ReferenceId = referenceId
  if (filters.type) params.MovementType = Number(filters.type)
  if (filters.reference) params.ReferenceType = Number(filters.reference)
  if (filters.dateFrom) params.DateFrom = filters.dateFrom
  if (filters.dateTo) params.DateTo = filters.dateTo
  return params
}

function errorMessage(error, fallback) {
  return error?.response?.data?.message
    || error?.response?.data?.Message
    || error?.message
    || fallback
}

async function loadMovements() {
  const requestId = ++listRequestId
  loadError.value = ''
  if (filters.dateFrom && filters.dateTo && filters.dateFrom > filters.dateTo) {
    loadError.value = 'Start date cannot be later than end date.'
    loading.value = false
    movements.value = []
    totalCount.value = 0
    totalPages.value = 0
    selectedMovement.value = null
    return
  }

  loading.value = true
  try {
    const params = queryParams()
    const term = searchTerm.value.trim()
    const response = term
      ? await searchStockMovements({ ...params, SearchTerm: term })
      : await getStockMovements(params)
    if (requestId !== listRequestId) return

    const records = valueFrom(response, 'items', 'Items')
    if (!Array.isArray(records)) throw new Error('The stock movements endpoint returned an invalid response.')

    movements.value = records.map(normalizeMovement)
    totalCount.value = Number(valueFrom(response, 'totalCount', 'TotalCount')) || 0
    totalPages.value = Number(valueFrom(response, 'totalPages', 'TotalPages')) || 0
    pageNumber.value = Number(valueFrom(response, 'pageNumber', 'PageNumber')) || pageNumber.value
    lastUpdated.value = new Date()
    selectedMovement.value = null
  } catch (error) {
    if (requestId === listRequestId) {
      loadError.value = errorMessage(error, 'Unable to load stock movements.')
    }
  } finally {
    if (requestId === listRequestId) loading.value = false
  }
}

async function loadStatistics() {
  statsLoading.value = true
  statsError.value = ''
  try {
    stats.value = normalizeStatistics(await getStockMovementStatistics())
  } catch (error) {
    statsError.value = errorMessage(error, 'Unable to load stock movement statistics.')
  } finally {
    statsLoading.value = false
  }
}

async function refreshLedger() {
  await Promise.all([loadMovements(), loadStatistics()])
}

async function selectMovement(movement) {
  selectedMovement.value = movement
}

watch(() => selectedMovement.value?.id, async (movementId) => {
  const requestId = ++detailRequestId
  detailsError.value = ''
  if (!movementId) {
    detailsLoading.value = false
    return
  }

  detailsLoading.value = true
  try {
    const detail = normalizeMovement(await getStockMovement(movementId))
    if (requestId === detailRequestId && selectedMovement.value?.id === movementId) {
      selectedMovement.value = detail
    }
  } catch (error) {
    if (requestId === detailRequestId) {
      detailsError.value = errorMessage(error, 'Unable to load this movement’s details.')
    }
  } finally {
    if (requestId === detailRequestId) detailsLoading.value = false
  }
})

function scheduleLoad() {
  clearTimeout(searchTimer)
  searchTimer = setTimeout(() => {
    pageNumber.value = 1
    loadMovements()
  }, 300)
}

watch(
  [searchTerm, () => filters.partId, () => filters.referenceId, () => filters.type, () => filters.reference, () => filters.dateFrom, () => filters.dateTo],
  scheduleLoad,
)

function changePage(page) {
  pageNumber.value = page
  loadMovements()
}

function changePageSize() {
  pageNumber.value = 1
  loadMovements()
}

function clearFilters() {
  const hasFilters = Boolean(
    searchTerm.value || filters.partId || filters.referenceId || filters.type || filters.reference || filters.dateFrom || filters.dateTo,
  )
  clearTimeout(searchTimer)
  searchTerm.value = ''
  filters.partId = null
  filters.referenceId = null
  filters.type = ''
  filters.reference = ''
  filters.dateFrom = ''
  filters.dateTo = ''
  pageNumber.value = 1
  if (!hasFilters) loadMovements()
}

function movementTypeName(type) {
  return ({ 1: 'Purchase', 2: 'Consumption', 3: 'Return', 4: 'Damage', 5: 'Adjustment' })[Number(type)] || 'Unknown'
}

function referenceTypeName(type) {
  return ({ 1: 'Parts Purchase', 2: 'Repair Order', 3: 'Supplier Return', 4: 'Stock Adjustment' })[Number(type)] || (type == null ? 'No reference' : 'Unknown reference')
}

function typeIcon(type) {
  return ({ 1: 'add', 2: 'remove', 3: 'undo', 4: 'warning', 5: 'tune' })[Number(type)] || 'swap_horiz'
}

function typeClass(type) {
  if ([1, 3].includes(Number(type))) return 'bg-tertiary-fixed text-on-tertiary-fixed-variant'
  if (Number(type) === 4) return 'bg-error-container text-on-error-container'
  return 'bg-secondary-container text-on-secondary-fixed'
}

function movementLabel(movement) {
  return `SM-${String(movement.id).padStart(6, '0')}`
}

function referenceLabel(movement) {
  if (movement.referenceId == null) return '—'
  const prefix = ({ 1: 'PO', 2: 'RO', 3: 'SR', 4: 'ADJ' })[Number(movement.referenceType)] || 'REF'
  return `${prefix}-${movement.referenceId}`
}

function signedQuantity(movement) {
  const delta = Number(movement.quantityDelta) || 0
  return `${delta > 0 ? '+' : delta < 0 ? '−' : ''}${Math.abs(delta)}`
}

function formatDate(value) {
  return formatConfiguredDate(value)
}

function formatTime(value) {
  return formatConfiguredTime(value)
}

async function copyId(id) {
  try {
    await navigator.clipboard.writeText(id)
    toast.success('Movement ID copied.')
  } catch {
    toast.error('Unable to copy the movement ID.')
  }
}

async function exportCsv() {
  if (!canExport.value) return
  try {
    await downloadCsv('/stock-movements/export/csv', csvFileName('stock-movements'))
    toast.success('Stock movements exported')
  } catch (error) {
    toast.error(`Unable to export stock movements: ${error?.message || 'Unexpected error.'}`)
  }
}

onMounted(() => {
  loadMovements()
  loadStatistics()
})

onBeforeUnmount(() => {
  clearTimeout(searchTimer)
  listRequestId += 1
  detailRequestId += 1
})
</script>

<style scoped>
.movement-table-scroll {
  scrollbar-color: #737686 #eff4ff;
  scrollbar-width: thin;
}

.movement-table-scroll::-webkit-scrollbar {
  display: block;
  height: 10px;
}

.movement-table-scroll::-webkit-scrollbar-track {
  background: #eff4ff;
  border-radius: 9999px;
}

.movement-table-scroll::-webkit-scrollbar-thumb {
  background: #a4a8ba;
  border: 2px solid #eff4ff;
  border-radius: 9999px;
}

.movement-table-scroll::-webkit-scrollbar-thumb:hover {
  background: #737686;
}

.movement-table-scroll:focus-visible {
  outline: 2px solid #004ac6;
  outline-offset: 2px;
}
</style>
