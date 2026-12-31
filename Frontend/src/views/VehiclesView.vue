<template>
  <section class="mx-auto w-full max-w-[1680px] p-space-md sm:p-space-xl">
    <PageHeader
      title="Vehicles"
      description="Manage and track all vehicles registered in the workshop."
      :breadcrumbs="[{ label: 'Operations', to: '/dashboard' }, { label: 'Fleet & Assets' }, { label: 'Vehicles' }]"
    >
      <template #actions>
        <button v-if="canExport" class="motora-secondary-button" type="button" :disabled="exportLoading" @click="exportCsv">
          <span class="material-symbols-outlined text-headline-md text-secondary" :class="{ 'animate-spin': exportLoading }">{{ exportLoading ? 'progress_activity' : 'file_download' }}</span>{{ exportLoading ? 'Exporting...' : 'Export CSV' }}
        </button>
        <button v-if="canCreateVehicles" class="motora-primary-button" type="button" @click="openCreate">
          <span class="material-symbols-outlined text-headline-md">add</span>Add Vehicle
        </button>
      </template>
    </PageHeader>

    <div class="mb-space-lg grid grid-cols-1 gap-gutter md:grid-cols-2 xl:grid-cols-4">
      <MetricCard v-for="metric in metrics" :key="metric.label" :label="metric.label" :value="metric.value" :detail="metric.detail" :icon="metric.icon" :tone="metric.tone" />
    </div>

    <div class="overflow-hidden rounded-xl bg-surface-container-lowest shadow-sm">
      <div class="flex flex-col gap-space-md p-space-md">
        <div class="flex flex-col items-stretch justify-between gap-space-md lg:flex-row lg:items-center">
          <div class="relative w-full max-w-xl">
            <span class="material-symbols-outlined absolute left-3 top-1/2 -translate-y-1/2 text-headline-md text-secondary">search</span>
            <input
              ref="searchInput"
              v-model="search"
              class="h-9 w-full rounded-lg bg-surface-container-low pl-10 pr-10 text-body-sm text-on-surface placeholder:text-secondary transition-colors focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20"
              placeholder="Search by company, model, or plate number..."
              type="search"
              aria-label="Search vehicles"
            />
            <button v-if="search" class="absolute right-2.5 top-1/2 -translate-y-1/2 text-secondary hover:text-on-surface" aria-label="Clear search" type="button" @click="search = ''">
              <span class="material-symbols-outlined text-headline-md">close</span>
            </button>
          </div>
          <div class="flex flex-wrap items-center gap-space-sm">
            <label class="relative">
              <span class="sr-only">Filter by make</span>
              <select v-model="makeFilter" class="h-9 cursor-pointer appearance-none rounded-lg bg-surface-container-low pl-3 pr-8 text-body-sm text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20">
                <option value="">All Makes</option><option v-for="make in makes" :key="make" :value="make">{{ make }}</option>
              </select><span class="material-symbols-outlined pointer-events-none absolute right-2 top-1/2 -translate-y-1/2 text-headline-sm text-secondary">expand_more</span>
            </label>
            <label class="relative">
              <span class="sr-only">Filter by type</span>
              <select v-model="typeFilter" class="h-9 cursor-pointer appearance-none rounded-lg bg-surface-container-low pl-3 pr-8 text-body-sm text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20">
                <option value="">All Types</option><option v-for="type in types" :key="type" :value="type">{{ type }}</option>
              </select><span class="material-symbols-outlined pointer-events-none absolute right-2 top-1/2 -translate-y-1/2 text-headline-sm text-secondary">expand_more</span>
            </label>
            <label class="relative">
              <span class="sr-only">Filter by fuel</span>
              <select v-model="fuelFilter" class="h-9 cursor-pointer appearance-none rounded-lg bg-surface-container-low pl-3 pr-8 text-body-sm text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20">
                <option value="">All Fuels</option><option v-for="fuel in fuels" :key="fuel" :value="fuel">{{ fuel }}</option>
              </select><span class="material-symbols-outlined pointer-events-none absolute right-2 top-1/2 -translate-y-1/2 text-headline-sm text-secondary">expand_more</span>
            </label>
            <button class="flex h-9 items-center gap-1 rounded-lg px-space-sm text-label-md text-secondary transition-colors hover:bg-surface-container-low hover:text-on-surface" type="button" @click="resetFilters">
              <span class="material-symbols-outlined text-headline-md">restart_alt</span>Reset
            </button>
          </div>
        </div>
        <div class="flex flex-col justify-between gap-space-sm pt-space-xs sm:flex-row sm:items-center">
          <div class="inline-flex self-start rounded-lg bg-surface-container-low p-0.5" role="group" aria-label="Filter vehicle status">
            <button v-for="tab in statusTabs" :key="tab.value" class="rounded-lg px-space-md py-1 text-label-md transition-all" :class="statusFilter === tab.value ? 'bg-surface-container-lowest font-semibold text-on-surface shadow-sm' : 'text-secondary hover:text-on-surface'" type="button" @click="setStatus(tab.value)">
              {{ tab.label }}
            </button>
          </div>
        </div>
      </div>
      <div v-if="vehicleCountsError" class="flex items-center justify-between gap-space-sm border-t border-outline-variant/30 bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container">
        <span>{{ vehicleCountsError }}</span>
        <button class="rounded bg-surface-container-lowest px-space-sm py-1 text-label-md" type="button" @click="loadVehicleCounts">Retry counts</button>
      </div>

      <ScrollableTable scroll-class="w-full">
        <table class="w-full min-w-[1100px] border-collapse text-left">
          <thead class="bg-surface-container-low text-label-sm uppercase tracking-wider text-secondary">
            <tr><th v-for="heading in headings" :key="heading" class="px-space-md py-3 font-semibold first:pl-space-lg last:pr-space-lg" scope="col">{{ heading }}</th></tr>
          </thead>
          <tbody v-if="loadingVehicles" class="text-body-sm text-on-surface">
            <tr v-for="row in Math.min(pageSize, 5)" :key="row" class="border-t border-outline-variant/20">
              <td v-for="column in headings.length" :key="column" class="px-space-md py-4 first:pl-space-lg last:pr-space-lg"><div class="h-4 animate-pulse rounded bg-surface-container" :class="column === 1 ? 'w-40' : 'w-24'"></div></td>
            </tr>
          </tbody>
          <tbody v-else-if="!vehiclesError && visibleVehicles.length" class="text-body-sm text-on-surface">
            <tr v-for="vehicle in visibleVehicles" :key="vehicle.id" class="group border-t border-outline-variant/20 transition-colors hover:bg-surface-container-low/60">
              <td class="px-space-md py-3">
                <div class="flex items-center gap-space-sm">
                  <span class="flex h-8 w-8 shrink-0 items-center justify-center rounded-lg bg-surface-container-low text-primary transition-colors group-hover:bg-surface-container">
                    <span class="material-symbols-outlined text-headline-md">{{ vehicle.type === 'Truck' || vehicle.type === 'Van' ? 'local_shipping' : 'directions_car' }}</span>
                  </span>
                  <span><span class="block font-semibold text-on-surface">{{ vehicle.name }}</span><span class="text-label-sm text-secondary">{{ vehicle.description }}</span></span>
                </div>
              </td>
              <td class="px-space-md py-3"><span class="rounded bg-surface-container px-2 py-1 font-mono text-[12px] font-semibold tracking-wider">{{ vehicle.plate }}</span></td>
              <td class="px-space-md py-3 font-medium text-secondary">{{ vehicle.year }}</td>
              <td class="px-space-md py-3"><span class="rounded-full bg-surface-container px-2 py-0.5 text-label-sm">{{ vehicle.type }}</span></td>
              <td class="px-space-md py-3">
                <div class="flex flex-wrap gap-1">
                  <span v-for="fuel in vehicle.fuelTypes" :key="fuel.id || fuel.name" class="rounded-full px-2 py-0.5 text-label-sm" :class="fuel.name === 'Diesel' ? 'bg-surface-container-high' : 'bg-secondary-container text-on-secondary-fixed-variant'">{{ fuel.name }}</span>
                  <span v-if="!vehicle.fuelTypes.length" class="text-secondary">—</span>
                </div>
              </td>
              <td class="px-space-md py-3 font-mono font-medium">{{ formatConfiguredDistance(vehicle.mileage) }}</td>
              <td class="px-space-md py-3">
                <button class="inline-flex items-center gap-1.5 rounded bg-surface-container px-2.5 py-1 text-label-sm font-medium text-on-surface transition-colors hover:bg-surface-container-high" type="button" :aria-label="`View ${ownerCountFor(vehicle)} owners for ${vehicle.name}`" @click="selectedOwnersVehicle = vehicle">
                  <span class="material-symbols-outlined text-headline-sm text-secondary">group</span>
                  {{ ownerCountFor(vehicle) }} {{ ownerCountFor(vehicle) === 1 ? 'owner' : 'owners' }}
                </button>
              </td>
              <td class="px-space-md py-3"><span class="inline-flex items-center gap-1.5 rounded-full px-2 py-0.5 text-label-sm font-semibold" :class="vehicle.active ? 'bg-tertiary-fixed/40 text-on-tertiary-fixed-variant' : 'bg-surface-container text-secondary'"><span class="h-1.5 w-1.5 rounded-full" :class="vehicle.active ? 'bg-tertiary' : 'bg-outline'"></span>{{ vehicle.active ? 'Active' : 'Inactive' }}</span></td>
              <td class="px-space-md py-3 text-secondary">{{ formatDateTime(vehicle.lastVisit, '—') }}</td>
              <td class="px-space-md py-3 text-right">
                <div class="inline-flex items-center justify-end gap-1">
                  <button class="h-8 rounded bg-surface-container-low px-2.5 text-label-md font-medium transition-colors hover:bg-surface-container" type="button" @click="viewVehicle(vehicle)">View</button>
                  <button v-if="canManageVehicles" class="h-8 rounded px-2.5 text-label-md text-secondary transition-colors hover:bg-surface-container-low hover:text-on-surface" :aria-label="`Edit ${vehicle.name}`" title="Edit vehicle" type="button" @click="openEdit(vehicle)">Edit</button>
                  <div v-if="canManageVehicles" class="relative">
                    <div v-if="activeMenuVehicleId === vehicle.id" class="absolute right-0 top-full z-30 mt-1 w-48 overflow-hidden rounded-lg bg-surface-container-lowest py-1 shadow-xl ring-1 ring-outline-variant/30">
                      <button class="flex w-full items-center gap-2 px-3 py-2 text-left text-label-md transition-colors disabled:cursor-not-allowed disabled:opacity-50" :class="vehicle.active ? 'text-error hover:bg-error-container' : 'text-tertiary hover:bg-tertiary/10'" type="button" :disabled="deactivatingVehicleId === Number(vehicle.id)" @click="openDeactivateModal(vehicle)"><span class="material-symbols-outlined text-headline-md">{{ vehicle.active ? 'block' : 'check_circle' }}</span>{{ vehicle.active ? 'Deactivate vehicle' : 'Activate vehicle' }}</button>
                    </div>
                  </div>
                </div>
              </td>
            </tr>
          </tbody>
          <tbody v-else>
            <tr><td colspan="10" class="px-4 py-12 text-center">
              <template v-if="vehiclesError">
                <span class="mx-auto mb-3 flex h-12 w-12 items-center justify-center rounded-full bg-error-container text-error"><span class="material-symbols-outlined text-[24px]">error</span></span>
                <p class="text-headline-sm font-semibold text-on-surface">Unable to load vehicles</p>
                <p class="mt-1 text-body-sm text-secondary">{{ vehiclesError }}</p>
                <button class="mt-4 rounded-lg bg-primary px-4 py-2 text-label-lg font-medium text-on-primary" type="button" @click="loadVehicles">Retry</button>
              </template>
              <template v-else>
              <span class="mx-auto mb-3 flex h-12 w-12 items-center justify-center rounded-full bg-surface-container-low text-secondary"><span class="material-symbols-outlined text-[24px]">search_off</span></span>
              <p class="text-headline-sm font-semibold text-on-surface">No vehicles match your criteria</p>
              <p class="mt-1 text-body-sm text-secondary">Try adjusting your search terms or clearing active filters.</p>
              <button class="mt-4 rounded-lg bg-primary px-4 py-2 text-label-lg font-medium text-on-primary" type="button" @click="resetFilters">Clear All Filters</button>
              </template>
            </td></tr>
          </tbody>
        </table>
      </ScrollableTable>
      <div class="flex flex-col items-center justify-between gap-space-sm bg-surface-container-lowest px-space-md py-3 text-label-sm text-secondary sm:flex-row">
        <span>Showing <strong class="font-medium text-on-surface">{{ pageStart }} - {{ pageEnd }}</strong> of <strong class="font-medium text-on-surface">{{ paginationCount }}</strong> vehicles</span>
        <div class="flex items-center gap-space-md">
          <label class="flex items-center gap-1.5">Rows per page:
            <select v-model.number="pageSize" class="cursor-pointer rounded bg-surface-container-low py-1 pl-2 pr-5 font-medium text-on-surface focus:outline-none">
              <option :value="10">10</option><option :value="25">25</option><option :value="50">50</option>
            </select>
          </label>
          <div class="inline-flex items-center gap-1">
            <button class="flex h-7 w-7 items-center justify-center rounded hover:bg-surface-container-low disabled:opacity-40" :disabled="currentPage === 1" aria-label="First vehicles page" type="button" @click="currentPage = 1"><span class="material-symbols-outlined text-headline-sm">first_page</span></button>
            <button class="flex h-7 w-7 items-center justify-center rounded hover:bg-surface-container-low disabled:opacity-40" :disabled="currentPage === 1" aria-label="Previous page" type="button" @click="currentPage -= 1"><span class="material-symbols-outlined text-headline-sm">chevron_left</span></button>
            <template v-for="item in paginationItems" :key="item">
              <span v-if="typeof item === 'string'" class="px-1 text-secondary">...</span>
              <button v-else class="h-7 min-w-7 rounded px-1 text-label-sm font-medium transition-colors" :class="item === currentPage ? 'bg-primary font-semibold text-on-primary' : 'text-on-surface hover:bg-surface-container-low'" type="button" @click="currentPage = item">{{ item }}</button>
            </template>
            <button class="flex h-7 w-7 items-center justify-center rounded hover:bg-surface-container-low disabled:opacity-40" :disabled="currentPage >= totalPages" aria-label="Next page" type="button" @click="currentPage += 1"><span class="material-symbols-outlined text-headline-sm">chevron_right</span></button>
            <button class="flex h-7 w-7 items-center justify-center rounded hover:bg-surface-container-low disabled:opacity-40" :disabled="currentPage >= totalPages" aria-label="Last vehicles page" type="button" @click="currentPage = totalPages"><span class="material-symbols-outlined text-headline-sm">last_page</span></button>
          </div>
        </div>
      </div>
    </div>

    <VehicleFormDrawer
      :open="(isCreating && canCreateVehicles) || (Boolean(editingVehicle) && canManageVehicles)"
      :is-creating="isCreating"
      :vehicle="editingVehicle"
      :vehicles="vehicles"
      load-options-on-mount
      @close="closeForm"
      @saved="handleVehicleSaved"
      @options-loaded="handleVehicleOptionsLoaded"
    />

    <div v-if="vehicleToDeactivate && canManageVehicles" class="fixed inset-0 z-[70] flex items-center justify-center bg-inverse-surface/40 p-4 backdrop-blur-sm" role="dialog" aria-modal="true" aria-labelledby="deactivate-vehicle-title" @click.self="closeDeactivateModal">
      <section class="w-full max-w-md overflow-hidden rounded-2xl bg-surface-container-lowest shadow-2xl">
        <div class="flex items-start gap-space-md border-b border-outline-variant/30 bg-error-container/50 p-space-xl">
          <span class="flex h-12 w-12 shrink-0 items-center justify-center rounded-xl bg-error/10 text-error">
            <span class="material-symbols-outlined text-headline-lg">block</span>
          </span>
          <div class="min-w-0">
            <h2 id="deactivate-vehicle-title" class="text-headline-md font-semibold text-on-surface">{{ vehicleToDeactivate.active ? 'Deactivate vehicle?' : 'Activate vehicle?' }}</h2>
            <p class="mt-1 text-body-sm text-secondary">{{ vehicleToDeactivate.active ? 'This vehicle will remain in the registry but will no longer be active.' : 'This vehicle will become available as an active vehicle again.' }}</p>
          </div>
        </div>
        <div class="p-space-xl">
          <div class="rounded-xl bg-surface-container-low p-space-md">
            <p class="font-semibold text-on-surface">{{ vehicleToDeactivate.name }}</p>
            <p class="mt-1 font-mono text-body-sm text-secondary">{{ vehicleToDeactivate.plate }}</p>
          </div>
          <p class="mt-space-md text-body-sm text-secondary">{{ vehicleToDeactivate.active ? 'You can still find this vehicle by filtering the registry for inactive vehicles.' : 'This vehicle will appear in the active vehicle list.' }}</p>
        </div>
        <div class="flex items-center justify-end gap-space-sm border-t border-outline-variant/30 bg-surface-container-low px-space-xl py-space-lg">
          <button class="h-9 rounded-lg bg-surface-container-lowest px-space-md text-label-lg font-medium text-on-surface transition-colors hover:bg-surface-container" type="button" :disabled="deactivatingVehicleId !== null" @click="closeDeactivateModal">Cancel</button>
          <button class="flex h-9 items-center gap-1.5 rounded-lg px-space-md text-label-lg font-semibold transition-colors disabled:cursor-not-allowed disabled:opacity-60" :class="vehicleToDeactivate.active ? 'bg-error text-on-error hover:bg-error/90' : 'bg-tertiary text-on-tertiary hover:bg-tertiary/90'" type="button" :disabled="deactivatingVehicleId !== null" @click="confirmDeactivateVehicle">
            <span class="material-symbols-outlined text-headline-md" :class="{ 'animate-spin': deactivatingVehicleId !== null }">{{ deactivatingVehicleId !== null ? 'progress_activity' : vehicleToDeactivate.active ? 'block' : 'check_circle' }}</span>
            {{ deactivatingVehicleId !== null ? (vehicleToDeactivate.active ? 'Deactivating...' : 'Activating...') : (vehicleToDeactivate.active ? 'Deactivate vehicle' : 'Activate vehicle') }}
          </button>
        </div>
      </section>
    </div>

    <div v-if="selectedOwnersVehicle" class="fixed inset-0 z-[70] flex items-center justify-center bg-inverse-surface/40 p-4 backdrop-blur-sm" @click.self="selectedOwnersVehicle = null">
      <section class="w-full max-w-md overflow-hidden rounded-2xl bg-surface-container-lowest shadow-2xl" role="dialog" aria-modal="true" aria-labelledby="owners-dialog-title">
        <div class="flex items-start justify-between gap-space-md border-b border-outline-variant/30 bg-surface-container-low p-space-lg">
          <div>
            <div class="mb-1 flex items-center gap-2 text-label-sm font-semibold uppercase tracking-widest text-primary">
              <span class="material-symbols-outlined text-headline-md">group</span>Vehicle owners
            </div>
            <h2 id="owners-dialog-title" class="text-headline-lg font-semibold tracking-tight text-on-surface">{{ selectedOwnersVehicle.name }}</h2>
            <p class="mt-1 font-mono text-body-sm text-secondary">{{ selectedOwnersVehicle.plate }}</p>
          </div>
          <button class="flex h-8 w-8 shrink-0 items-center justify-center rounded-lg bg-surface-container-lowest text-secondary transition-colors hover:bg-surface-container hover:text-on-surface" aria-label="Close owners dialog" type="button" @click="selectedOwnersVehicle = null">
            <span class="material-symbols-outlined text-headline-md">close</span>
          </button>
        </div>
        <div class="p-space-lg">
          <p class="mb-space-md text-body-sm text-secondary">{{ ownerCountFor(selectedOwnersVehicle) }} registered {{ ownerCountFor(selectedOwnersVehicle) === 1 ? 'owner' : 'owners' }}</p>
          <ul v-if="ownersFor(selectedOwnersVehicle).length" class="space-y-space-sm">
          <li v-for="(owner, index) in ownersFor(selectedOwnersVehicle)" :key="`${owner}-${index}`" class="flex items-center gap-space-md rounded-xl border border-outline-variant/30 bg-surface-container-low p-space-md">
              <span class="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-primary/10 text-label-lg font-semibold text-primary">{{ ownerInitials(owner) }}</span>
              <span class="min-w-0 flex-1">
                <span class="block truncate text-body-md font-semibold text-on-surface">{{ owner }}</span>
                <span class="mt-0.5 block text-label-sm text-secondary">{{ index === 0 ? 'Primary owner' : 'Additional owner' }}</span>
              </span>
              <span class="material-symbols-outlined text-headline-md text-tertiary">verified</span>
            </li>
          </ul>
          <p v-else-if="ownerCountFor(selectedOwnersVehicle)" class="rounded-xl bg-surface-container-low p-space-md text-center text-body-sm text-secondary">Owner names are not included in this vehicle response.</p>
          <p v-else class="rounded-xl bg-surface-container-low p-space-md text-center text-body-sm text-secondary">No owners are associated with this vehicle.</p>
        </div>
        <div class="flex justify-end border-t border-outline-variant/30 bg-surface-container-low p-space-md">
          <button class="h-9 rounded-lg bg-primary px-space-lg text-label-lg font-medium text-on-primary transition-colors hover:bg-primary-container" type="button" @click="selectedOwnersVehicle = null">Done</button>
        </div>
      </section>
    </div>
  </section>
</template>

<script setup>
import { computed, onBeforeUnmount, onMounted, ref, watch } from 'vue'
import { useRouter } from 'vue-router'
import http from '../api/http.js'
import { toErrorMessage } from '../api/auth.js'
import MetricCard from '../components/ui/MetricCard.vue'
import PageHeader from '../components/ui/PageHeader.vue'
import VehicleFormDrawer from '../components/vehicles/VehicleFormDrawer.vue'
import { toast } from '../composables/useToast.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'
import { formatDateTime } from '../utils/dateTime.js'
import { formatDistance as formatConfiguredDistance } from '../utils/format.js'

const headings = ['Vehicle', 'Plate Number', 'Year', 'Type', 'Fuel', 'Mileage', 'Customer / Owner', 'Status', 'Last Visit', 'Actions']
const router = useRouter()
const { hasPermission } = useCurrentUser()
const canCreateVehicles = computed(() => hasPermission(PERMISSIONS.CustomerVehiclesManage))
const canManageVehicles = computed(() => hasPermission(PERMISSIONS.VehiclesManage))
const canExport = computed(() => hasPermission(PERMISSIONS.VehiclesExport))
const vehicleCompanies = ref([])
const vehicleModels = ref([])
const vehicleTypes = ref([])
const fuelTypes = ref([])
const vehicles = ref([])
const totalCount = ref(0)
const totalVehicleCount = ref(null)
const vehicleCounts = ref({ all: null, active: null, inactive: null })
const vehicleCountsError = ref('')
let vehicleCountsRequestId = 0
let vehicleCountsQueryKey = null
let pendingVehicleCountsQueryKey = null
const loadingVehicles = ref(false)
const vehiclesError = ref('')
let vehiclesRequestId = 0
const search = ref('')
const makeFilter = ref('')
const typeFilter = ref('')
const fuelFilter = ref('')
const statusFilter = ref('all')
const currentPage = ref(1)
const pageSize = ref(10)
const searchInput = ref(null)
let searchTimer = null
const isCreating = ref(false)
const editingVehicle = ref(null)
const vehicleToDeactivate = ref(null)
const selectedOwnersVehicle = ref(null)
const activeMenuVehicleId = ref(null)
const deactivatingVehicleId = ref(null)
const exportLoading = ref(false)
const makes = computed(() => vehicleCompanies.value.map((company) => optionName(company, 'company')).filter(Boolean))
const types = computed(() => vehicleTypes.value.map((type) => optionName(type, 'type')).filter(Boolean))
const fuels = computed(() => fuelTypes.value.map((fuel) => optionName(fuel, 'fuel')).filter(Boolean))

const metrics = computed(() => [
  { label: 'Total Vehicles', value: totalVehicleCount.value === null ? 'N/A' : totalVehicleCount.value.toLocaleString(), detail: 'All vehicles in the system', icon: 'garage', tone: 'blue' },
  { label: 'Active in Service', value: vehicleCounts.value.active === null ? 'N/A' : vehicleCounts.value.active.toLocaleString(), detail: 'Currently active fleet', icon: 'build', tone: 'green' },
  { label: 'Inactive Vehicles', value: vehicleCounts.value.inactive === null ? 'N/A' : vehicleCounts.value.inactive.toLocaleString(), detail: 'Awaiting service or hold', icon: 'notifications_paused', tone: 'slate' },
  { label: 'Fleet Associated', value: totalCount.value === 0 ? 'N/A' : totalCount.value.toLocaleString(), detail: 'Visible in current filter set', icon: 'domain', tone: 'blue' },
])

const filteredVehicles = computed(() => vehicles.value.filter((vehicle) => {
  const searchText = search.value.trim().toLowerCase()
  const searchable = [vehicle.name, vehicle.description, vehicle.plate, vehicle.owner, vehicle.customerCode, vehicle.make, vehicle.type, vehicle.fuel].join(' ').toLowerCase()
  return (!searchText || searchable.includes(searchText))
    && (!makeFilter.value || vehicle.make === makeFilter.value)
    && (!typeFilter.value || vehicle.type === typeFilter.value)
    && (!fuelFilter.value || vehicle.fuelTypes.some((fuel) => fuel.name === fuelFilter.value))
    && (statusFilter.value === 'all' || vehicle.active === (statusFilter.value === 'active'))
}))
const hasSearchTerm = computed(() => Boolean(search.value.trim()))
const visibleVehicles = computed(() => filteredVehicles.value)
const paginationCount = computed(() => vehicleCounts.value[statusFilter.value] ?? totalCount.value)
const totalPages = computed(() => Math.max(1, Math.ceil(paginationCount.value / pageSize.value)))
const pageStart = computed(() => paginationCount.value ? (currentPage.value - 1) * pageSize.value + 1 : 0)
const pageEnd = computed(() => Math.min((currentPage.value - 1) * pageSize.value + (hasSearchTerm.value ? visibleVehicles.value.length : vehicles.value.length), paginationCount.value))
const paginationItems = computed(() => {
  if (totalPages.value <= 7) return Array.from({ length: totalPages.value }, (_, index) => index + 1)
  const items = [1]
  if (currentPage.value > 3) items.push('ellipsis-start')
  for (let page = Math.max(2, currentPage.value - 1); page <= Math.min(totalPages.value - 1, currentPage.value + 1); page += 1) items.push(page)
  if (currentPage.value < totalPages.value - 2) items.push('ellipsis-end')
  items.push(totalPages.value)
  return [...new Set(items)]
})
const statusTabs = computed(() => [
  { label: `All (${(vehicleCounts.value.all ?? totalCount.value).toLocaleString()})`, value: 'all' },
  { label: `Active (${(vehicleCounts.value.active ?? 0).toLocaleString()})`, value: 'active' },
  { label: `Inactive (${(vehicleCounts.value.inactive ?? 0).toLocaleString()})`, value: 'inactive' },
])

watch([makeFilter, typeFilter, fuelFilter], () => {
  vehicleCountsRequestId += 1
  pendingVehicleCountsQueryKey = null
  currentPage.value = 1
})
watch(statusFilter, () => { currentPage.value = 1 })
watch(search, () => {
  vehiclesRequestId += 1
  vehicleCountsRequestId += 1
  pendingVehicleCountsQueryKey = null
  loadingVehicles.value = true
  if (searchTimer) clearTimeout(searchTimer)
  searchTimer = setTimeout(() => {
    searchTimer = null
    if (currentPage.value !== 1) currentPage.value = 1
    else loadVehicles()
  }, 300)
})
watch([currentPage, pageSize, statusFilter, makeFilter, typeFilter, fuelFilter], () => {
  if (searchTimer) {
    clearTimeout(searchTimer)
    searchTimer = null
  }
  loadVehicles()
}, { immediate: true })
watch(totalPages, (pages) => {
  if (currentPage.value > pages) currentPage.value = pages
})

function valueFrom(record, keys, fallback = '') {
  for (const key of keys) {
    const value = record?.[key]
    if (value !== null && value !== undefined && value !== '') return value
  }
  return fallback
}

function optionId(record, kind) {
  const keys = kind === 'company'
    ? ['companyId', 'CompanyId', 'vehicleCompanyId', 'VehicleCompanyId', 'id', 'Id']
    : kind === 'model'
      ? ['modelId', 'ModelId', 'vehicleModelId', 'VehicleModelId', 'id', 'Id']
      : kind === 'type'
        ? ['vehicleTypeId', 'VehicleTypeId', 'typeId', 'TypeId', 'id', 'Id']
        : ['fuelTypeId', 'FuelTypeId', 'id', 'Id']
  return valueFrom(record, keys, '')
}

function optionName(record, kind) {
  const keys = kind === 'company'
    ? ['companyName', 'CompanyName', 'vehicleCompanyName', 'VehicleCompanyName', 'name', 'Name']
    : kind === 'model'
      ? ['modelName', 'ModelName', 'vehicleModelName', 'VehicleModelName', 'name', 'Name']
      : kind === 'type'
        ? ['name', 'Name', 'typeName', 'TypeName', 'vehicleTypeName', 'VehicleTypeName']
        : ['fuelTypeName', 'FuelTypeName', 'name', 'Name', 'typeName', 'TypeName']
  return valueFrom(record, keys, '')
}

function responseRecords(response, keys) {
  let payload = response
  for (let depth = 0; depth < 3 && payload && !Array.isArray(payload); depth += 1) {
    if (Array.isArray(payload)) return payload
    for (const key of keys) {
      const records = payload[key] ?? payload[key[0].toUpperCase() + key.slice(1)]
      if (Array.isArray(records)) return records
    }
    const nested = payload.Data ?? payload.data
    if (!nested || typeof nested !== 'object') break
    payload = nested
  }
  return Array.isArray(payload) ? payload : []
}

function viewVehicle(vehicle) {
  const vehicleId = String(vehicle?.id ?? '').trim()
  if (!vehicleId || /^vehicle-\d+$/i.test(vehicleId)) {
    toast.error('Unable to view this vehicle because its ID is invalid.')
    return
  }
  router.push({
    name: 'vehicle-details',
    params: { id: vehicleId },
    query: { vehicleName: vehicle.name },
  })
}

function normalizeVehicle(record, index) {
  const companyModel = valueFrom(record, ['modelCompany', 'ModelCompany'], '')
  const companyModelParts = companyModel.split(' - ')
  const company = record?.company ?? record?.Company ?? record?.vehicleCompany ?? record?.VehicleCompany
  const model = record?.model ?? record?.Model ?? record?.vehicleModel ?? record?.VehicleModel
  const make = valueFrom(record, ['companyName', 'CompanyName', 'make', 'Make', 'brand', 'Brand'], valueFrom(company, ['name', 'Name', 'companyName', 'CompanyName'], companyModelParts[0] || ''))
  const modelName = valueFrom(record, ['modelName', 'ModelName', 'vehicleName', 'VehicleName'], valueFrom(model, ['name', 'Name', 'modelName', 'ModelName'], companyModelParts.slice(1).join(' - ')))
  const name = valueFrom(record, ['name', 'Name', 'modelCompany', 'ModelCompany'], `${make} ${modelName}`.trim() || 'Vehicle')
  const owners = valueFrom(record, ['customers', 'Customers', 'owners', 'Owners'], [])
  const ownerRecords = Array.isArray(owners) ? owners : owners ? [owners] : []
  const ownerNamesList = ownerRecords.map((owner) => {
    if (typeof owner === 'string') return owner.trim()
    const firstName = valueFrom(owner, ['firstName', 'FirstName'], '')
    const lastName = valueFrom(owner, ['lastName', 'LastName'], '')
    return valueFrom(owner, ['fullName', 'FullName', 'customerName', 'CustomerName', 'name', 'Name'], `${firstName} ${lastName}`.trim())
  }).filter(Boolean)
  if (!ownerNamesList.length) {
    const singleOwnerName = valueFrom(record, ['customerName', 'CustomerName', 'ownerName', 'OwnerName'], '')
    if (singleOwnerName) ownerNamesList.push(singleOwnerName)
  }
  const ownerNames = ownerNamesList.join(', ')
  const ownerCount = ownerNamesList.length
  const customerName = valueFrom(record, ['customerName', 'CustomerName', 'ownerName', 'OwnerName'], ownerNames || '—')
  const directCustomerId = valueFrom(record, ['customerId', 'CustomerId'], null)
  const rawCustomerIds = valueFrom(record, ['customerIds', 'CustomerIds'], ownerRecords.map((owner) => valueFrom(owner, ['customerId', 'CustomerId', 'id', 'Id'], null)))
  const customerIds = Array.isArray(rawCustomerIds) ? rawCustomerIds : rawCustomerIds === null || rawCustomerIds === '' ? [] : [rawCustomerIds]
  if (!customerIds.length && directCustomerId !== null) customerIds.push(directCustomerId)
  const rawCustomerCodes = valueFrom(record, ['customerCodes', 'CustomerCodes'], ownerRecords.map((owner) => valueFrom(owner, ['customerCode', 'CustomerCode', 'code', 'Code'], '')))
  const customerCodes = Array.isArray(rawCustomerCodes) ? rawCustomerCodes : rawCustomerCodes ? [rawCustomerCodes] : []
  const directCustomerCode = valueFrom(record, ['customerCode', 'CustomerCode'], '')
  if (!customerCodes.length && directCustomerCode) customerCodes.push(directCustomerCode)
  const customerCode = valueFrom(record, ['customerCode', 'CustomerCode'], customerCodes.filter(Boolean).join(', ') || '—')
  const status = valueFrom(record, ['status', 'Status'], '')
  const active = valueFrom(record, ['isActive', 'IsActive', 'active', 'Active'], status ? String(status).toLowerCase() === 'active' : true)
  const year = valueFrom(record, ['year', 'Year'], '—')
  const normalizedFuels = normalizeFuelTypes(record)
  const fuel = normalizedFuels.map((item) => item.name).join(', ') || '—'
  const typeRecord = record?.vehicleType ?? record?.VehicleType ?? record?.type ?? record?.Type ?? model?.vehicleType ?? model?.VehicleType ?? model?.type ?? model?.Type
  const type = typeof typeRecord === 'object'
    ? valueFrom(typeRecord, ['name', 'Name', 'typeName', 'TypeName', 'vehicleTypeName', 'VehicleTypeName'], '—')
    : valueFrom(record, ['vehicleTypeName', 'VehicleTypeName', 'typeName', 'TypeName', 'vehicleType', 'VehicleType', 'type', 'Type'], '—')
  const mileageRaw = valueFrom(record, ['mileage', 'Mileage', 'odometer', 'Odometer'], 0)
  const mileageParsed = Number(String(mileageRaw).replace(/[^\d.-]/g, ''))
  const mileage = Number.isFinite(mileageParsed) ? mileageParsed : 0
  const lastVisit = valueFrom(record, ['lastVisit', 'LastVisit', 'lastServiceDate', 'LastServiceDate'], '—')
  const id = valueFrom(record, ['id', 'Id', 'vehicleId', 'VehicleId'], `vehicle-${index}`)
  return {
    ...record,
    id,
    name,
    make,
    companyId: valueFrom(record, ['companyId', 'CompanyId', 'vehicleCompanyId', 'VehicleCompanyId'], valueFrom(company, ['companyId', 'CompanyId', 'vehicleCompanyId', 'VehicleCompanyId', 'id', 'Id'], '')),
    modelId: valueFrom(record, ['modelId', 'ModelId', 'vehicleModelId', 'VehicleModelId'], valueFrom(model, ['modelId', 'ModelId', 'vehicleModelId', 'VehicleModelId', 'id', 'Id'], '')),
    typeId: valueFrom(record, ['vehicleTypeId', 'VehicleTypeId', 'typeId', 'TypeId'], ''),
    fuelTypeId: normalizedFuels[0]?.id ?? valueFrom(record, ['fuelTypeId', 'FuelTypeId'], ''),
    fuelTypeIds: normalizedFuels.map((item) => item.id).filter(Boolean),
    fuelTypes: normalizedFuels,
    modelName,
    description: valueFrom(record, ['description', 'Description', 'trim', 'Trim'], [type, make, modelName].filter(Boolean).join(' • ')),
    plate: valueFrom(record, ['plateNumber', 'PlateNumber', 'registrationNumber', 'RegistrationNumber', 'licensePlate', 'LicensePlate'], '—'),
    year,
    type,
    fuel,
    mileage,
    owner: customerName,
    customerCode,
    owners: ownerNamesList,
    ownerCount,
    customerIds,
    customerCodes,
    customerId: directCustomerId ?? customerIds[0] ?? null,
    active: active === true || String(active).toLowerCase() === 'true',
    lastVisit,
  }
}

function normalizeFuelTypes(record) {
  const keys = [
    'fuelTypes', 'FuelTypes', 'fuelTypeNames', 'FuelTypeNames',
    'fuelTypeName', 'FuelTypeName', 'fuelType', 'FuelType',
  ]
  const source = keys.map((key) => record?.[key]).find((value) => Array.isArray(value) ? value.length : value !== '' && value !== null && value !== undefined) ?? []
  const entries = Array.isArray(source) ? source : source === '' || source === null || source === undefined ? [] : [source]
  const primaryId = valueFrom(record, ['fuelTypeId', 'FuelTypeId'], '')
  const normalized = entries.map((entry, index) => {
    const id = entry && typeof entry === 'object'
      ? valueFrom(entry, ['fuelTypeId', 'FuelTypeId', 'id', 'Id'], index === 0 ? primaryId : '')
      : typeof entry === 'number' ? entry : index === 0 ? primaryId : ''
    const name = entry && typeof entry === 'object'
      ? valueFrom(entry, ['fuelTypeName', 'FuelTypeName', 'name', 'Name', 'typeName', 'TypeName'], '')
      : typeof entry === 'number' ? '' : String(entry ?? '').trim()
    const lookup = fuelTypes.value.find((fuel) => (
      id && String(optionId(fuel, 'fuel')) === String(id)
    ) || (
      name && optionName(fuel, 'fuel').trim().toLowerCase() === String(name).trim().toLowerCase()
    ))
    return {
      id: id || (lookup ? optionId(lookup, 'fuel') : ''),
      name: name || (lookup ? optionName(lookup, 'fuel') : id ? String(id) : ''),
    }
  }).filter((fuel) => fuel.name)
  return normalized.filter((fuel, index) => normalized.findIndex((item) => (
    fuel.id && item.id ? String(item.id) === String(fuel.id) : item.name.toLowerCase() === fuel.name.toLowerCase()
  )) === index)
}

async function loadVehicles() {
  const requestId = ++vehiclesRequestId
  loadingVehicles.value = true
  vehiclesError.value = ''
  try {
    const searchTerm = search.value.trim()
    const params = searchTerm
      ? {
        SearchTerm: searchTerm,
        Page: currentPage.value,
        PageSize: pageSize.value,
        Filter: statusFilter.value === 'active' ? 1 : statusFilter.value === 'inactive' ? 2 : 0,
        Make: makeFilter.value || undefined,
        VehicleType: typeFilter.value || undefined,
        FuelType: fuelFilter.value || undefined,
      }
      : {
        page: currentPage.value,
        pageSize: pageSize.value,
        filter: statusFilter.value === 'active' ? 1 : statusFilter.value === 'inactive' ? 2 : 0,
        make: makeFilter.value || '',
        vehicleType: typeFilter.value || '',
        fuelType: fuelFilter.value || '',
      }
    const response = await http.get(searchTerm ? '/vehicles/search' : '/vehicles/paged', { params })
    const envelope = response.data
    const payload = envelope?.Data ?? envelope?.data ?? envelope
    const records = Array.isArray(payload)
      ? payload
      : payload?.items ?? payload?.Items ?? payload?.vehicles ?? payload?.Vehicles ?? payload?.records ?? payload?.Records
    if (!Array.isArray(records)) throw new Error(`The ${searchTerm ? 'vehicle search' : 'paged vehicles'} response was not a list.`)
    if (requestId !== vehiclesRequestId) return
    vehicles.value = records.map(normalizeVehicle)
    const countValue = valueFrom(payload, ['totalCount', 'TotalCount', 'totalItems', 'TotalItems', 'totalRecords', 'TotalRecords', 'total', 'Total'], valueFrom(envelope, ['totalCount', 'TotalCount', 'totalItems', 'TotalItems', 'totalRecords', 'TotalRecords', 'total', 'Total'], records.length))
    const parsedCount = Number(countValue)
    totalCount.value = Number.isFinite(parsedCount) ? Math.max(0, Math.trunc(parsedCount)) : records.length
    await loadVehicleCounts(searchTerm)
    if (requestId !== vehiclesRequestId) return
    const lastPage = Math.max(1, Math.ceil(paginationCount.value / pageSize.value))
    if (currentPage.value > lastPage) {
      currentPage.value = lastPage
      return
    }
  } catch (error) {
    if (requestId === vehiclesRequestId) {
      vehicles.value = []
      totalCount.value = 0
      vehiclesError.value = toErrorMessage(error, 'Unable to load vehicles.')
      toast.error(vehiclesError.value, {
        title: searchTerm ? 'Vehicle search failed' : 'Unable to load vehicles',
        duration: 7000,
      })
    }
  } finally {
    if (requestId === vehiclesRequestId) loadingVehicles.value = false
  }
}

async function loadVehicleCounts(searchTerm = search.value.trim()) {
  const queryKey = JSON.stringify([makeFilter.value, typeFilter.value, fuelFilter.value, searchTerm])
  if (vehicleCountsQueryKey === queryKey || pendingVehicleCountsQueryKey === queryKey) return

  const requestId = ++vehicleCountsRequestId
  pendingVehicleCountsQueryKey = queryKey
  vehicleCountsError.value = ''
  try {
    const response = await http.get('/vehicles/table/counts', {
      params: {
        Make: makeFilter.value || undefined,
        VehicleType: typeFilter.value || undefined,
        FuelType: fuelFilter.value || undefined,
        SearchTerm: searchTerm || undefined,
      },
    })
    const payload = response.data?.Data ?? response.data?.data ?? response.data
    const readCount = (keys) => {
      const value = valueFrom(payload, keys, null)
      const count = Number(value)
      return value !== null && Number.isSafeInteger(count) && count >= 0 ? count : null
    }
    const counts = {
      all: readCount(['all', 'All', 'total', 'Total', 'totalCount', 'TotalCount', 'totalVehicles', 'TotalVehicles']),
      active: readCount(['active', 'Active', 'activeCount', 'ActiveCount', 'activeVehicles', 'ActiveVehicles']),
      inactive: readCount(['inactive', 'Inactive', 'inactiveCount', 'InactiveCount', 'inactiveVehicles', 'InactiveVehicles']),
    }
    if (Object.values(counts).some((count) => count === null)) {
      throw new Error('The vehicle counts response did not include valid total, active, and inactive counts.')
    }
    if (requestId !== vehicleCountsRequestId) return
    vehicleCounts.value = counts
    vehicleCountsQueryKey = queryKey
  } catch (error) {
    if (requestId === vehicleCountsRequestId) {
      vehicleCountsError.value = toErrorMessage(error, 'Unable to load vehicle counts.')
      toast.error(vehicleCountsError.value, { title: 'Unable to load vehicle counts', duration: 7000 })
    }
  } finally {
    if (pendingVehicleCountsQueryKey === queryKey) pendingVehicleCountsQueryKey = null
  }
}

async function loadTotalVehicleCount() {
  try {
    const response = await http.get('/vehicles/count')
    const payload = response.data?.Data ?? response.data?.data ?? response.data
    const value = typeof payload === 'object' && payload !== null
      ? valueFrom(payload, ['count', 'Count', 'total', 'Total', 'totalCount', 'TotalCount', 'totalVehicles', 'TotalVehicles'], null)
      : payload
    const count = Number(value)
    if (!Number.isSafeInteger(count) || count < 0) {
      throw new Error('The total vehicle count response was invalid.')
    }
    totalVehicleCount.value = count
  } catch (error) {
    totalVehicleCount.value = null
    toast.error(toErrorMessage(error, 'Unable to load the total vehicle count.'), { title: 'Vehicle count unavailable' })
  }
}

function setStatus(status) {
  statusFilter.value = status
}
function resetFilters() {
  search.value = ''
  makeFilter.value = ''
  typeFilter.value = ''
  fuelFilter.value = ''
  statusFilter.value = 'all'
  currentPage.value = 1
}
function openCreate() {
  if (!canCreateVehicles.value) return
  editingVehicle.value = null
  isCreating.value = true
}
function openEdit(vehicle) {
  if (!canManageVehicles.value) return
  isCreating.value = false
  editingVehicle.value = vehicle
}
function closeForm() {
  isCreating.value = false
  editingVehicle.value = null
}

function openDeactivateModal(vehicle) {
  if (!canManageVehicles.value) return
  activeMenuVehicleId.value = null
  vehicleToDeactivate.value = vehicle
}

function closeDeactivateModal() {
  if (deactivatingVehicleId.value === null) vehicleToDeactivate.value = null
}

async function confirmDeactivateVehicle() {
  if (!canManageVehicles.value) return
  if (vehicleToDeactivate.value) await deactivateVehicle(vehicleToDeactivate.value)
  if (deactivatingVehicleId.value === null) vehicleToDeactivate.value = null
}

async function handleVehicleSaved({ isCreating: created }) {
  closeForm()
  vehicleCountsQueryKey = null
  if (created && currentPage.value !== 1) currentPage.value = 1
  else await loadVehicles()
  await Promise.all([loadVehicleCounts(), loadTotalVehicleCount()])
}

function handleVehicleOptionsLoaded({ companies, models, fuels, types }) {
  vehicleCompanies.value = companies
  vehicleModels.value = models
  fuelTypes.value = fuels
  vehicleTypes.value = types
}
async function deactivateVehicle(vehicle) {
  if (!canManageVehicles.value || deactivatingVehicleId.value !== null) return

  const vehicleId = Number(vehicle.id)
  const isActive = vehicle.active
  if (!Number.isSafeInteger(vehicleId) || vehicleId < 1) {
    toast.error(`Unable to ${isActive ? 'deactivate' : 'activate'} this vehicle because its ID is invalid.`)
    return
  }
  deactivatingVehicleId.value = vehicleId
  try {
    const endpoint = isActive ? `/vehicles/${encodeURIComponent(vehicleId)}/deactivate` : `/vehicles/${encodeURIComponent(vehicleId)}/activate`
    const request = http.put(endpoint)
    await request
    vehicleCountsQueryKey = null
    await Promise.all([loadVehicles(), loadVehicleCounts()])
    await loadTotalVehicleCount()
    toast.success(`${vehicle.name} was ${isActive ? 'deactivated' : 'activated'}.`)
  } catch (error) {
    toast.error(toErrorMessage(error, `Unable to ${isActive ? 'deactivate' : 'activate'} vehicle.`))
  } finally {
    deactivatingVehicleId.value = null
  }
}
function ownerInitials(owner) {
  return owner.split(/\s+/).filter(Boolean).map((part) => part[0]).join('').slice(0, 2).toUpperCase()
}
function ownersFor(vehicle) {
  if (Array.isArray(vehicle?.owners)) return vehicle.owners.filter(Boolean)
  return []
}
function ownerCountFor(vehicle) {
  return ownersFor(vehicle).length
}
async function exportCsv() {
  if (!canExport.value || exportLoading.value) return

  exportLoading.value = true
  try {
    const response = await http.get('/vehicles/export/csv', {
      params: {
        SearchTerm: search.value.trim() || undefined,
        Make: makeFilter.value || undefined,
        VehicleType: typeFilter.value || undefined,
        FuelType: fuelFilter.value || undefined,
        Filter: statusFilter.value === 'active' ? 1 : statusFilter.value === 'inactive' ? 2 : 0,
      },
      responseType: 'blob',
    })
    const contentDisposition = response.headers['content-disposition'] || ''
    const fileNameMatch = contentDisposition.match(/filename\*?=(?:UTF-8''|")?([^";]+)"?/i)
    const fileName = fileNameMatch?.[1] ? decodeURIComponent(fileNameMatch[1]) : 'vehicles.csv'
    const url = URL.createObjectURL(response.data)
    const link = document.createElement('a')
    link.href = url
    link.download = fileName
    link.click()
    URL.revokeObjectURL(url)
    toast.success('Vehicle list exported')
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to export vehicle list.'))
  } finally {
    exportLoading.value = false
  }
}
function handleShortcut(event) {
  if (event.key === '/' && !['INPUT', 'TEXTAREA', 'SELECT'].includes(document.activeElement?.tagName)) {
    event.preventDefault()
    searchInput.value?.focus()
  }
  if (event.key === 'Escape') {
    closeForm()
    selectedOwnersVehicle.value = null
  }
}

onMounted(() => {
  window.addEventListener('keydown', handleShortcut)
  loadTotalVehicleCount()
})
onBeforeUnmount(() => {
  window.removeEventListener('keydown', handleShortcut)
  if (searchTimer) clearTimeout(searchTimer)
  vehiclesRequestId += 1
})
</script>
