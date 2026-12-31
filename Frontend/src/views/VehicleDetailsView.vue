<template>
  <section class="mx-auto w-full max-w-[1680px] space-y-space-lg p-space-md sm:p-space-xl">
    <div v-if="vehicleLoading" class="flex items-center gap-space-sm rounded-lg bg-surface-container-lowest px-space-md py-4 text-body-sm text-secondary" role="status">
      <span class="material-symbols-outlined animate-spin text-headline-md text-primary">progress_activity</span>
      Loading vehicle details...
    </div>
    <div v-else-if="vehicleError" class="flex items-center justify-between gap-space-md rounded-lg bg-error-container px-space-md py-4 text-body-sm text-on-error-container" role="alert">
      <span>{{ vehicleError }}</span>
      <button class="rounded bg-surface-container-lowest px-space-md py-2 text-label-lg text-on-surface" type="button" @click="loadVehicle">Retry</button>
    </div>

    <template v-if="vehicle">
      <PageHeader
        :title="vehicleName"
        :description="display(['modelName', 'ModelName', 'trim', 'Trim', 'description', 'Description']) || 'Vehicle details'"
        :breadcrumbs="[{ label: 'Operations', to: '/dashboard' }, { label: 'Vehicles', to: '/vehicles' }, { label: plateNumber || 'Vehicle Profile' }]"
      />
      <section class="motora-card flex flex-col gap-space-md p-space-lg lg:flex-row lg:items-center lg:justify-between">
        <div class="flex flex-wrap items-center gap-space-sm">
          <span class="inline-flex items-center gap-1.5 rounded-full px-2.5 py-1 text-label-sm font-semibold" :class="isActive ? 'bg-tertiary-fixed/50 text-on-tertiary-fixed-variant' : 'bg-surface-container text-secondary'">
            <span class="h-1.5 w-1.5 rounded-full" :class="isActive ? 'bg-tertiary' : 'bg-outline'"></span>
            {{ isActive ? 'Active' : 'Inactive' }}
          </span>
          <span class="inline-flex items-center gap-1.5 rounded-lg bg-surface-container-low px-space-sm py-1 text-label-sm text-on-surface-variant">
            <span class="material-symbols-outlined text-[16px]">event</span>
            {{ vehicleYear }}
          </span>
          <span class="inline-flex items-center gap-1.5 rounded-lg bg-surface-container-low px-space-sm py-1 text-label-sm text-on-surface-variant">
            <span class="material-symbols-outlined text-[16px]">local_gas_station</span>
            {{ fuelDisplay() }}
          </span>
        </div>

        <div class="flex items-center gap-space-sm">
          <button v-if="canManageVehicles" class="flex h-9 items-center gap-1.5 rounded-lg bg-surface-container-low text-on-surface transition-colors hover:bg-surface-container" type="button" @click="openEditVehicle">
            <span class="material-symbols-outlined text-headline-md text-secondary">edit</span>
            Edit Vehicle
          </button>
        </div>
      </section>

      <div v-if="canManageVehicles" class="flex items-center gap-space-sm overflow-x-auto pb-1 text-nowrap">
        <button class="h-8 rounded-lg bg-surface-container-lowest px-space-md text-label-sm text-on-surface shadow-sm transition-colors hover:bg-surface-container-low" type="button" @click="openLinkCustomer">
          <span class="material-symbols-outlined mr-1.5 text-[16px] text-primary">person_add</span>
          Add Associated Customers
        </button>
      </div>

      <div v-if="statisticsError" class="flex items-center justify-between gap-space-md rounded-lg bg-error-container px-space-md py-3 text-body-sm text-on-error-container" role="alert">
        <span>{{ statisticsError }}</span>
        <button class="shrink-0 rounded bg-surface-container-lowest px-space-md py-1.5 text-label-lg text-on-surface" type="button" @click="loadStatistics">Retry statistics</button>
      </div>

      <div class="grid grid-cols-2 gap-space-md md:grid-cols-3 lg:grid-cols-5">
        <template v-if="statisticsLoading">
          <article v-for="index in 5" :key="`stat-loading-${index}`" class="flex min-h-32 flex-col justify-between rounded-xl bg-surface-container-lowest p-space-md shadow-sm" aria-hidden="true">
            <div class="flex items-center justify-between">
              <div class="h-3 w-24 animate-pulse rounded bg-surface-container"></div>
              <div class="h-7 w-7 animate-pulse rounded-lg bg-surface-container"></div>
            </div>
            <div class="h-7 w-16 animate-pulse rounded bg-surface-container"></div>
            <div class="h-3 w-28 animate-pulse rounded bg-surface-container"></div>
          </article>
        </template>
        <template v-else>
          <article v-for="statistic in summaryStats" :key="statistic.key" class="flex min-h-32 flex-col justify-between rounded-xl bg-surface-container-lowest p-space-md shadow-sm">
            <div class="mb-space-xs flex items-center justify-between text-on-surface-variant">
              <span class="text-label-sm uppercase tracking-wider">{{ statistic.label }}</span>
              <span class="flex h-7 w-7 items-center justify-center rounded-lg bg-surface-container text-primary">
                <span class="material-symbols-outlined text-[18px]">{{ statistic.icon }}</span>
              </span>
            </div>
            <div class="flex items-baseline gap-1.5">
              <span class="text-headline-lg font-semibold text-on-surface">{{ statistic.value }}</span>
              <span v-if="statistic.unit" class="text-body-sm text-secondary">{{ statistic.unit }}</span>
            </div>
            <div class="mt-space-xs text-label-sm text-secondary">
              <span v-if="statistic.meta && statistic.meta !== 'Vehicle lifetime'">{{ statistic.meta }}</span>
              <span v-else>Vehicle lifetime</span>
            </div>
          </article>
          <div v-if="!summaryStats.length && !statisticsError" class="col-span-full rounded-xl bg-surface-container-lowest p-space-lg text-center text-body-sm text-secondary shadow-sm">
            No vehicle statistics are available.
          </div>
        </template>
      </div>

      <div class="grid grid-cols-1 items-start gap-space-lg lg:grid-cols-12">
        <div class="flex flex-col gap-space-lg lg:col-span-4">
          <section class="rounded-xl bg-surface-container-lowest p-space-lg shadow-sm">
            <h2 class="mb-space-md text-headline-sm font-semibold text-on-surface">Vehicle Information</h2>
            <dl v-if="vehicleInformation.length" class="grid grid-cols-1 gap-space-sm sm:grid-cols-2">
              <div v-for="field in vehicleInformation" :key="field.key" class="min-w-0 rounded-lg bg-surface-container-low p-space-sm">
                <dt class="text-label-sm uppercase tracking-wide text-secondary">{{ field.label }}</dt>
                <dd class="mt-0.5 wrap-break-word text-body-md font-medium text-on-surface">{{ field.value }}</dd>
              </div>
            </dl>
            <p v-else class="text-body-sm text-secondary">The vehicle endpoint returned no fields.</p>
          </section>

          <section class="max-h-[420px] space-y-space-md overflow-y-auto rounded-xl bg-surface-container-lowest p-space-lg shadow-sm">
            <div class="flex items-center justify-between">
              <div>
                <div class="flex items-center gap-2">
                  <h2 class="text-headline-sm font-semibold text-on-surface">Associated Customers</h2>
                  <span class="rounded-full bg-secondary-fixed px-2 py-0.5 text-label-sm font-bold text-on-secondary-fixed">{{ customers.length }}</span>
                </div>
                <p class="mt-0.5 text-body-sm text-secondary">Multiple entities associated for flexible invoicing</p>
              </div>
              <button v-if="canManageVehicles" class="flex h-8 items-center gap-1 rounded-lg bg-surface-container-low px-space-md text-label-md font-semibold text-primary transition-colors hover:bg-surface-container" type="button" @click="openLinkCustomer">
                <span class="material-symbols-outlined text-[16px]">person_add</span>
                Add
              </button>
            </div>

            <div v-if="associatedCustomersError" class="flex items-center justify-between gap-space-sm rounded-lg bg-error-container p-space-sm text-body-sm text-on-error-container" role="alert">
              <span>{{ associatedCustomersError }}</span>
              <button class="shrink-0 rounded bg-surface-container-lowest px-space-sm py-1 text-label-sm text-on-surface" type="button" @click="loadAssociatedCustomers">Retry</button>
            </div>
            <div v-else-if="associatedCustomersLoading" class="flex items-center gap-space-sm rounded-lg bg-surface-container-low p-space-md text-body-sm text-secondary" role="status">
              <span class="material-symbols-outlined animate-spin text-headline-md text-primary">progress_activity</span>
              Loading associated customers...
            </div>
            <div v-else-if="customers.length" class="space-y-space-sm">
              <article v-for="(customer, index) in customers" :key="customer.id || `${customer.name}-${index}`" class="rounded-xl bg-surface-container-low p-space-md transition-colors hover:bg-surface-container">
                <span class="text-label-lg font-semibold text-on-surface">{{ customer.name }}</span>
                <div class="mt-space-xs space-y-0.5 text-body-sm text-secondary">
                  <div class="flex items-center justify-between gap-2">
                    <span v-if="customer.code" class="font-mono text-[11px]">ID: {{ customer.code }}</span>
                    <span v-if="customer.phone" class="font-mono text-on-surface">{{ customer.phone }}</span>
                  </div>
                  <div v-if="customer.email" class="truncate text-on-surface-variant">{{ customer.email }}</div>
                </div>
                <div v-if="customer.id" class="mt-space-xs flex justify-end">
                  <RouterLink class="inline-flex items-center gap-1 text-label-sm font-semibold text-primary hover:underline" :to="{ name: 'customer-details', params: { id: customer.id } }">
                    View Customer <span class="material-symbols-outlined text-[14px]">arrow_forward</span>
                  </RouterLink>
                </div>
              </article>
            </div>
            <p v-else class="rounded-lg bg-surface-container-low p-space-md text-body-sm text-secondary">No associated customers were found.</p>
            <div class="flex items-start gap-2 rounded-lg bg-surface-container p-space-sm text-body-sm text-secondary">
              <span class="material-symbols-outlined mt-0.5 flex-shrink-0 text-[18px] text-primary">info</span>
              <span>No single owner restriction. Repair authorizations and invoices can be allocated to any associated client profile.</span>
            </div>
          </section>

        </div>

        <div class="flex flex-col gap-space-lg lg:col-span-8">
          <section class="rounded-xl bg-surface-container-lowest p-space-lg shadow-sm">
            <h2 class="text-headline-sm font-semibold text-on-surface">Recent Activity</h2>
            <div v-if="activitiesError" class="mt-space-md flex items-center justify-between gap-space-sm rounded-lg bg-error-container p-space-sm text-body-sm text-on-error-container" role="alert">
              <span>{{ activitiesError }}</span>
              <button class="shrink-0 rounded bg-surface-container-lowest px-space-sm py-1 text-label-sm text-on-surface" type="button" @click="loadActivities">Retry</button>
            </div>
            <div v-else-if="activitiesLoading" class="mt-space-md flex items-center gap-space-sm rounded-lg bg-surface-container-low p-space-md text-body-sm text-secondary" role="status">
              <span class="material-symbols-outlined animate-spin text-headline-md text-primary">progress_activity</span>
              Loading recent activity...
            </div>
            <div v-else-if="activities.length" class="relative mt-space-md space-y-space-md pl-6 before:absolute before:bottom-2 before:left-2 before:top-2 before:w-0.5 before:bg-surface-variant">
              <div v-for="(activity, index) in activities.slice(0, 5)" :key="activity.id || `${activity.title}-${index}`" class="relative">
                <span class="absolute -left-6 top-1 h-2.5 w-2.5 rounded-full ring-4 ring-surface-container-lowest" :class="index === 0 ? 'bg-primary' : 'bg-secondary'"></span>
                <div class="font-label-lg font-semibold text-on-surface">{{ activity.title }}</div>
                <div class="text-body-sm text-secondary">{{ [activity.status, activity.date].filter(Boolean).join(' · ') }}</div>
              </div>
            </div>
            <p v-else class="mt-space-md rounded-lg bg-surface-container-low p-space-md text-body-sm text-secondary">No recent activity is available for this vehicle.</p>
          </section>

          <section class="overflow-hidden rounded-xl bg-surface-container-lowest shadow-sm">
            <div class="flex flex-col justify-between gap-space-sm p-space-lg md:flex-row md:items-center">
              <div class="flex items-center gap-space-sm">
                <h2 class="text-headline-sm font-semibold text-on-surface">Repair History</h2>
                <span class="rounded bg-surface-container-high px-2 py-0.5 text-label-sm font-semibold text-on-surface">{{ repairHistoryCount }} Records Total</span>
              </div>
              <button class="h-8 rounded-lg bg-surface-container-low px-space-md text-label-sm text-on-surface transition-colors hover:bg-surface-container" type="button">Export</button>
            </div>

            <div class="px-space-lg pb-space-md">
              <div class="relative">
                <span class="material-symbols-outlined absolute left-3 top-2.5 text-[18px] text-secondary">search</span>
                <input class="h-9 w-full rounded-lg bg-surface-container-low pl-9 pr-3 text-body-sm text-on-surface placeholder:text-secondary outline-none" placeholder="Search RO#, technician, service description..." type="text" />
              </div>
            </div>

            <div v-if="repairHistoryError" class="flex items-center justify-between gap-space-md border-t border-outline-variant/20 bg-error-container px-space-lg py-space-md text-body-sm text-on-error-container" role="alert">
              <span>{{ repairHistoryError }}</span>
              <button class="shrink-0 rounded bg-surface-container-lowest px-space-md py-1.5 text-label-lg text-on-surface" type="button" @click="loadRepairHistory">Retry</button>
            </div>

            <div v-if="repairHistoryLoading" class="flex items-center gap-space-sm border-t border-outline-variant/20 px-space-lg py-space-xl text-body-sm text-secondary" role="status">
              <span class="material-symbols-outlined animate-spin text-headline-md text-primary">progress_activity</span>
              Loading repair history...
            </div>
            <ScrollableTable v-else-if="repairHistory.length">
              <table class="w-full min-w-[640px] border-collapse text-left text-body-sm">
                <thead>
                  <tr class="bg-surface-container-low text-label-sm uppercase tracking-wider text-secondary">
                    <th class="px-space-md py-3">RO Number</th>
                    <th class="px-space-sm py-3">Date</th>
                    <th class="px-space-sm py-3">Total</th>
                    <th class="px-space-sm py-3">Status</th>
                  </tr>
                </thead>
                <tbody>
                  <tr v-for="(record, index) in repairHistory" :key="record.id || record.number || index" class="border-t border-outline-variant/20 hover:bg-surface-container-low/60">
                    <td class="px-space-md py-3 font-mono font-semibold text-primary">{{ record.number || '—' }}</td>
                    <td class="px-space-sm py-3 whitespace-nowrap">{{ record.date || '—' }}</td>
                    <td class="px-space-sm py-3 whitespace-nowrap font-mono font-semibold">{{ record.total || '—' }}</td>
                    <td class="px-space-sm py-3">
                      <span class="rounded bg-surface-container px-2 py-0.5 text-label-sm font-semibold text-on-surface">{{ record.status || '—' }}</span>
                    </td>
                  </tr>
                </tbody>
              </table>
            </ScrollableTable>
            <p v-else-if="!repairHistoryError" class="border-t border-outline-variant/20 px-space-lg py-space-xl text-center text-body-sm text-secondary">No repair history is available for this vehicle.</p>
            <div v-if="repairHistoryCount > 0" class="flex flex-col items-center justify-between gap-space-sm bg-surface-container-low px-space-md py-3 text-label-sm text-secondary sm:flex-row">
              <span>Showing <strong class="font-medium text-on-surface">{{ repairHistoryStart }} - {{ repairHistoryEnd }}</strong> of <strong class="font-medium text-on-surface">{{ repairHistoryCount }}</strong> records</span>
              <div class="flex items-center gap-space-md">
                <label class="flex items-center gap-1.5">Rows per page:
                  <select v-model.number="repairHistoryPageSize" class="cursor-pointer rounded bg-surface-container-lowest py-1 pl-2 pr-5 font-medium text-on-surface focus:outline-none" @change="changeRepairHistoryPageSize">
                    <option :value="5">5</option><option :value="10">10</option><option :value="25">25</option>
                  </select>
                </label>
                <div class="inline-flex items-center gap-1">
                  <button class="flex h-7 w-7 items-center justify-center rounded hover:bg-surface-container-lowest disabled:opacity-40" :disabled="repairHistoryPage === 1 || repairHistoryLoading" aria-label="First repair history page" type="button" @click="changeRepairHistoryPage(1)"><span class="material-symbols-outlined text-headline-sm">first_page</span></button>
                  <button class="flex h-7 w-7 items-center justify-center rounded hover:bg-surface-container-lowest disabled:opacity-40" :disabled="repairHistoryPage === 1 || repairHistoryLoading" aria-label="Previous repair history page" type="button" @click="changeRepairHistoryPage(repairHistoryPage - 1)"><span class="material-symbols-outlined text-headline-sm">chevron_left</span></button>
                  <span class="px-2 text-label-sm text-on-surface">Page {{ repairHistoryPage }} of {{ repairHistoryTotalPages }}</span>
                  <button class="flex h-7 w-7 items-center justify-center rounded hover:bg-surface-container-lowest disabled:opacity-40" :disabled="repairHistoryPage >= repairHistoryTotalPages || repairHistoryLoading" aria-label="Next repair history page" type="button" @click="changeRepairHistoryPage(repairHistoryPage + 1)"><span class="material-symbols-outlined text-headline-sm">chevron_right</span></button>
                  <button class="flex h-7 w-7 items-center justify-center rounded hover:bg-surface-container-lowest disabled:opacity-40" :disabled="repairHistoryPage >= repairHistoryTotalPages || repairHistoryLoading" aria-label="Last repair history page" type="button" @click="changeRepairHistoryPage(repairHistoryTotalPages)"><span class="material-symbols-outlined text-headline-sm">last_page</span></button>
                </div>
              </div>
            </div>
          </section>

          <section class="overflow-hidden rounded-xl bg-surface-container-lowest shadow-sm">
            <div class="p-space-lg">
              <div class="flex items-center justify-between gap-space-sm">
                <div>
                  <h2 class="text-headline-sm font-semibold text-on-surface">Activity History</h2>
                  <p class="mt-0.5 text-body-sm text-secondary">Latest check-ins, inspections and repair orders</p>
                </div>
                <span class="shrink-0 rounded bg-surface-container-high px-2 py-0.5 text-label-sm font-semibold text-on-surface">Latest 5</span>
              </div>
            </div>
            <div v-if="activityFeedError" class="flex items-center justify-between gap-space-md border-t border-outline-variant/20 bg-error-container px-space-lg py-space-md text-body-sm text-on-error-container" role="alert">
              <span>{{ activityFeedError }}</span>
              <button class="shrink-0 rounded bg-surface-container-lowest px-space-md py-1.5 text-label-lg text-on-surface" type="button" @click="loadActivityFeed">Retry</button>
            </div>
            <div v-if="activityFeedLoading" class="flex items-center gap-space-sm border-t border-outline-variant/20 px-space-lg py-space-xl text-body-sm text-secondary" role="status">
              <span class="material-symbols-outlined animate-spin text-headline-md text-primary">progress_activity</span>
              Loading activity history...
            </div>
            <ScrollableTable v-else-if="activityFeed.length">
              <table class="w-full min-w-[640px] border-collapse text-left text-body-sm">
                <thead>
                  <tr class="bg-surface-container-low text-label-sm uppercase tracking-wider text-secondary">
                    <th class="px-space-md py-3">Date</th>
                    <th class="px-space-sm py-3">Activity</th>
                    <th class="px-space-sm py-3">Status</th>
                  </tr>
                </thead>
                <tbody>
                  <tr v-for="(record, index) in activityFeed" :key="record.key || index" class="border-t border-outline-variant/20 hover:bg-surface-container-low/60">
                    <td class="px-space-md py-3 whitespace-nowrap font-mono">{{ record.date || '—' }}</td>
                    <td class="px-space-sm py-3 whitespace-nowrap font-medium text-on-surface">{{ record.typeLabel || '—' }}</td>
                    <td class="px-space-sm py-3">
                      <span class="rounded bg-surface-container px-2 py-0.5 text-label-sm font-semibold text-on-surface">{{ record.status || '—' }}</span>
                    </td>
                  </tr>
                </tbody>
              </table>
            </ScrollableTable>
            <p v-else-if="!activityFeedError" class="border-t border-outline-variant/20 px-space-lg py-space-xl text-center text-body-sm text-secondary">No activity history is available for this vehicle.</p>
          </section>
        </div>
      </div>
    </template>
  </section>
  <VehicleFormDrawer
    :open="Boolean(editingVehicle) && canManageVehicles"
    :vehicle="editingVehicle"
    :vehicle-id="route.params.id"
    @close="closeEditVehicle"
    @saved="handleVehicleSaved"
  />
  <div v-if="linkCustomerModalOpen && canManageVehicles" class="fixed inset-0 z-[80] flex items-center justify-center bg-inverse-surface/40 p-4 backdrop-blur-sm" role="dialog" aria-modal="true" aria-labelledby="link-customer-title" @click.self="closeLinkCustomer">
    <section class="flex max-h-[90vh] w-full max-w-3xl flex-col overflow-hidden rounded-2xl bg-surface-container-lowest shadow-2xl">
      <header class="flex items-start justify-between gap-space-md border-b border-outline-variant/30 bg-surface-container-low p-space-lg">
        <div>
          <p class="mb-1 flex items-center gap-2 text-label-sm font-semibold uppercase tracking-widest text-primary">
            <span class="material-symbols-outlined text-headline-md">person_add</span>Vehicle relationship
          </p>
          <h2 id="link-customer-title" class="text-headline-lg font-semibold text-on-surface">Link customers</h2>
          <p class="mt-1 text-body-sm text-secondary">Choose customers to associate with {{ vehicleName }}.</p>
        </div>
        <button class="flex h-8 w-8 shrink-0 items-center justify-center rounded-lg text-secondary transition-colors hover:bg-surface-container hover:text-on-surface" aria-label="Close customer linking dialog" type="button" :disabled="linkingCustomer" @click="closeLinkCustomer">
          <span class="material-symbols-outlined">close</span>
        </button>
      </header>
      <div class="min-h-0 flex-1 overflow-y-auto p-space-lg">
        <CustomerPicker
          v-if="canViewCustomers"
          v-model="customerToLink"
          :exclude-ids="associatedCustomerIds"
        />
      </div>
      <footer class="flex items-center justify-end gap-space-sm border-t border-outline-variant/30 bg-surface-container-low p-space-lg">
        <button class="h-9 rounded-lg bg-surface-container-lowest px-space-lg text-label-lg text-on-surface transition-colors hover:bg-surface-container" type="button" :disabled="linkingCustomer" @click="closeLinkCustomer">Cancel</button>
        <button class="flex h-9 items-center gap-1.5 rounded-lg bg-primary px-space-lg text-label-lg font-semibold text-on-primary transition-colors hover:bg-primary-container disabled:cursor-not-allowed disabled:opacity-50" type="button" :disabled="linkingCustomer || !customerToLink.length" @click="linkSelectedCustomer">
          <span class="material-symbols-outlined text-headline-md" :class="{ 'animate-spin': linkingCustomer }">{{ linkingCustomer ? 'progress_activity' : 'link' }}</span>
          {{ linkingCustomer ? 'Linking...' : `Link ${customerToLink.length} ${customerToLink.length === 1 ? 'Customer' : 'Customers'}` }}
        </button>
      </footer>
    </section>
  </div>
</template>

<script setup>
import { computed, ref, watch } from 'vue'
import { useRoute } from 'vue-router'
import http from '../api/http.js'
import { toErrorMessage } from '../api/auth.js'
import { toast } from '../composables/useToast.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'
import {
  formatDate as formatConfiguredDate,
  formatDateTime as formatConfiguredDateTime,
} from '../utils/dateTime.js'
import {
  formatCurrency as formatConfiguredCurrency,
  formatDistance as formatConfiguredDistance,
} from '../utils/format.js'
import CustomerPicker from '../components/customers/CustomerPicker.vue'
import VehicleFormDrawer from '../components/vehicles/VehicleFormDrawer.vue'
import PageHeader from '../components/ui/PageHeader.vue'

const route = useRoute()
const { hasPermission } = useCurrentUser()
const canManageVehicles = computed(() => hasPermission(PERMISSIONS.VehiclesManage))
const canViewCustomers = computed(() => hasPermission(PERMISSIONS.CustomersView))
const vehicle = ref(null)
const vehicleLoading = ref(false)
const vehicleError = ref('')
const editingVehicle = ref(null)
const linkCustomerModalOpen = ref(false)
const customerToLink = ref([])
const linkingCustomer = ref(false)
const associatedCustomersData = ref([])
const associatedCustomersLoading = ref(false)
const associatedCustomersError = ref('')
const activities = ref([])
const activitiesLoading = ref(false)
const activitiesError = ref('')
const statistics = ref([])
const statisticsLoading = ref(false)
const statisticsError = ref('')
const repairHistory = ref([])
const repairHistoryCount = ref(0)
const repairHistoryLoading = ref(false)
const repairHistoryError = ref('')
const repairHistoryPage = ref(1)
const repairHistoryPageSize = ref(5)
const activityFeed = ref([])
const activityFeedLoading = ref(false)
const activityFeedError = ref('')
let vehicleRequestId = 0
let associatedCustomersRequestId = 0
let activitiesRequestId = 0
let statisticsRequestId = 0
let repairHistoryRequestId = 0
let activityFeedRequestId = 0

const vehicleName = computed(() => {
  const make = valueFrom(vehicle.value, ['companyName', 'CompanyName', 'make', 'Make', 'brand', 'Brand'], '')
  const model = valueFrom(vehicle.value, ['modelName', 'ModelName', 'vehicleModelName', 'VehicleModelName', 'model', 'Model'], '')
  const listName = String(route.query.vehicleName ?? route.query.name ?? '').trim()
  if (listName) return listName
  return valueFrom(
    vehicle.value,
    ['name', 'Name', 'modelCompany', 'ModelCompany'],
    `${make} ${model}`.trim() || `Vehicle #${route.params.id}`,
  )
})
const vehicleInformation = computed(() => flattenVehicleFields(vehicle.value))
const plateNumber = computed(() => display(['plateNumber', 'PlateNumber', 'registrationNumber', 'RegistrationNumber', 'licensePlate', 'LicensePlate']))
const isActive = computed(() => {
  const active = valueFrom(vehicle.value, ['isActive', 'IsActive', 'active', 'Active'], null)
  if (typeof active === 'boolean') return active
  if (active !== null) return ['true', '1', 'active'].includes(String(active).toLowerCase())
  const statusValue = valueFrom(vehicle.value, ['status', 'Status'], null)
  if (statusValue !== null) {
    const status = String(statusValue).toLowerCase()
    return status !== 'inactive' && status !== 'deactivated'
  }
  return true
})
const customers = computed(() => associatedCustomersData.value.map(normalizeCustomer).filter((customer) => customer.name))
const associatedCustomerIds = computed(() => customers.value.map((customer) => customer.id).filter((id) => id !== null && id !== undefined))

const summaryStats = computed(() => statistics.value)
const repairHistoryTotalPages = computed(() => Math.max(1, Math.ceil(repairHistoryCount.value / repairHistoryPageSize.value)))
const repairHistoryStart = computed(() => repairHistoryCount.value ? (repairHistoryPage.value - 1) * repairHistoryPageSize.value + 1 : 0)
const repairHistoryEnd = computed(() => Math.min(repairHistoryPage.value * repairHistoryPageSize.value, repairHistoryCount.value))

function valueFrom(record, keys, fallback = null) {
  const containers = ['data', 'Data', 'result', 'Result', 'value', 'Value', 'item', 'Item', 'details', 'Details', 'vehicle', 'Vehicle']
  const seen = new Set()

  function resolve(node) {
    if (!node || typeof node !== 'object') return fallback

    for (const key of keys) {
      const value = node?.[key]
      if (value !== null && value !== undefined && value !== '') return value
    }

    if (Array.isArray(node)) {
      for (const item of node) {
        const value = resolve(item)
        if (value !== null && value !== undefined && value !== '') return value
      }
      return fallback
    }

    for (const key of containers) {
      const nested = node?.[key]
      if (nested && typeof nested === 'object' && !seen.has(nested)) {
        seen.add(nested)
        const value = resolve(nested)
        if (value !== null && value !== undefined && value !== '') return value
      }
    }

    for (const [key, value] of Object.entries(node)) {
      if (value && typeof value === 'object' && !seen.has(value)) {
        seen.add(value)
        const resolved = resolve(value)
        if (resolved !== null && resolved !== undefined && resolved !== '') return resolved
      }
    }

    return fallback
  }

  const resolved = resolve(record)
  return resolved === fallback ? fallback : resolved
}

function display(keys) {
  const value = valueFrom(vehicle.value, keys, '—')
  if (typeof value === 'boolean') return value ? 'Active' : 'Inactive'
  if (value === null || value === undefined || value === '') return '—'
  if (typeof value === 'object') {
    return String(valueFrom(value, ['name', 'Name', 'typeName', 'TypeName', 'companyName', 'CompanyName', 'make', 'Make', 'brand', 'Brand', 'title', 'Title'], '—'))
  }
  return String(value)
}

function flattenVehicleFields(record) {
  const fields = []

  function formatFieldValue(key, value) {
    if (value === null || value === undefined || value === '') return '—'
    const name = String(key ?? '')
    if (/(At|Time|Timestamp|lastVisit|lastService)$/i.test(name)) {
      return formatConfiguredDateTime(value, String(value))
    }
    if (/Date$/i.test(name)) {
      return formatConfiguredDate(value, String(value))
    }
    if (/mileage|odometer|distance/i.test(name) && Number.isFinite(Number(value))) {
      return formatConfiguredDistance(Number(value), undefined, String(value))
    }
    return String(value)
  }

  function formatLabel(key) {
    return String(key)
      .replace(/([a-z0-9])([A-Z])/g, '$1 $2')
      .replace(/[_-]+/g, ' ')
      .replace(/\s+/g, ' ')
      .trim()
      .replace(/\b\w/g, (character) => character.toUpperCase())
  }

  function visit(value, path = []) {
    if (Array.isArray(value)) {
      if (!value.length) {
        fields.push({ key: path.join('.'), label: path.map(formatLabel).join(' / '), value: '—' })
        return
      }
      if (value.every((item) => item === null || typeof item !== 'object')) {
        fields.push({
          key: path.join('.'),
          label: path.map(formatLabel).join(' / '),
          value: value.map((item) => item === null ? '—' : formatFieldValue(path[path.length - 1], item)).join(', '),
        })
        return
      }
      value.forEach((item, index) => visit(item, [...path, String(index + 1)]))
      return
    }

    if (value && typeof value === 'object') {
      const entries = Object.entries(value)
      if (!entries.length && path.length) {
        fields.push({ key: path.join('.'), label: path.map(formatLabel).join(' / '), value: '—' })
        return
      }
      entries.forEach(([key, nestedValue]) => visit(nestedValue, [...path, key]))
      return
    }

    if (!path.length) return
    fields.push({
      key: path.join('.'),
      label: path.map(formatLabel).join(' / '),
      value: formatFieldValue(path[path.length - 1], value),
    })
  }

  visit(record)
  return fields
}

function dateValue(record, keys) {
  const value = valueFrom(record, keys, null)
  return formatConfiguredDate(value, String(value ?? ''))
}

function dateTimeValue(record, keys) {
  const value = valueFrom(record, keys, null)
  return formatConfiguredDateTime(value, String(value ?? ''))
}

function fuelDisplay() {
  const fuels = valueFrom(vehicle.value, ['fuelTypes', 'FuelTypes', 'fuels', 'Fuels', 'fuelType', 'FuelType', 'fuelTypeName', 'FuelTypeName'], null)
  if (Array.isArray(fuels)) {
    const names = fuels.map((fuel) => typeof fuel === 'object'
      ? valueFrom(fuel, ['fuelTypeName', 'FuelTypeName', 'fuelName', 'FuelName', 'name', 'Name'], '')
      : fuel).filter(Boolean)
    if (names.length) return names.join(', ')
  }
  const fuel = display(['fuelTypeName', 'FuelTypeName', 'fuel', 'Fuel', 'fuelType', 'FuelType', 'fuelName', 'FuelName'])
  return fuel === '—' ? '' : fuel
}

function arrayValue(keys) {
  const value = valueFrom(vehicle.value, keys, [])
  return Array.isArray(value) ? value : []
}

function openLinkCustomer() {
  if (!canManageVehicles.value || !canViewCustomers.value) return
  customerToLink.value = []
  linkCustomerModalOpen.value = true
}

function closeLinkCustomer() {
  if (linkingCustomer.value) return
  linkCustomerModalOpen.value = false
  customerToLink.value = []
}

async function linkSelectedCustomer() {
  if (!canManageVehicles.value || linkingCustomer.value) return
  const selectedCustomers = customerToLink.value
  const customerIds = [...new Set(selectedCustomers.map((customer) => Number(customer.id)))]
  const vehicleId = Number(route.params.id)
  if (!customerIds.length || customerIds.some((customerId) => !Number.isSafeInteger(customerId) || customerId < 1) || !Number.isSafeInteger(vehicleId) || vehicleId < 1) {
    toast.error('Unable to link these customers because a customer or vehicle ID is invalid.')
    return
  }

  linkingCustomer.value = true
  try {
    await http.post('/vehicles/link-customer', { customerIds, vehicleId })
    await loadAssociatedCustomers()
    linkCustomerModalOpen.value = false
    customerToLink.value = []
    toast.success(`${customerIds.length} ${customerIds.length === 1 ? 'customer' : 'customers'} linked to this vehicle.`)
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to link these customers to the vehicle.'))
  } finally {
    linkingCustomer.value = false
  }
}

async function loadAssociatedCustomers() {
  const requestId = ++associatedCustomersRequestId
  const vehicleId = String(route.params.id ?? '').trim()
  associatedCustomersLoading.value = true
  associatedCustomersError.value = ''
  try {
    if (!vehicleId) throw new Error('The vehicle ID is missing.')
    const response = await http.get(`/vehicles/${encodeURIComponent(vehicleId)}/associated-customers`)
    const payload = unwrapResponse(response.data)
    let records = Array.isArray(payload) ? payload : null
    if (!records && payload && typeof payload === 'object') {
      records = valueFrom(payload, [
        'items', 'Items', 'records', 'Records', 'customers', 'Customers',
        'associatedCustomers', 'AssociatedCustomers', 'results', 'Results',
      ], null)
    }
    if (!Array.isArray(records)) {
      throw new Error('The associated customers response was not a list.')
    }
    if (requestId === associatedCustomersRequestId) associatedCustomersData.value = records
  } catch (error) {
    if (requestId === associatedCustomersRequestId) {
      associatedCustomersData.value = []
      associatedCustomersError.value = toErrorMessage(error, 'Unable to load associated customers.')
    }
  } finally {
    if (requestId === associatedCustomersRequestId) associatedCustomersLoading.value = false
  }
}

function normalizeCustomer(record) {
  const firstName = valueFrom(record, ['firstName', 'FirstName'], '')
  const lastName = valueFrom(record, ['lastName', 'LastName'], '')
  const activeValue = valueFrom(record, ['active', 'Active', 'isActive', 'IsActive'], null)
  const statusValue = valueFrom(record, ['status', 'Status'], null)
  const active = typeof activeValue === 'boolean'
    ? activeValue
    : activeValue !== null
      ? ['true', '1', 'active'].includes(String(activeValue).toLowerCase())
      : statusValue === null || !['inactive', 'deactivated'].includes(String(statusValue).toLowerCase())
  return {
    id: valueFrom(record, ['ownerId', 'OwnerId', 'customerId', 'CustomerId', 'id', 'Id'], null),
    name: valueFrom(record, ['customerName', 'CustomerName', 'fullName', 'FullName', 'name', 'Name'], `${firstName} ${lastName}`.trim()),
    code: valueFrom(record, ['customerCode', 'CustomerCode', 'code', 'Code'], ''),
    phone: valueFrom(record, ['phoneNumber', 'PhoneNumber', 'phone', 'Phone'], ''),
    email: valueFrom(record, ['email', 'Email'], ''),
    role: valueFrom(record, ['role', 'Role', 'relationship', 'Relationship'], ''),
    vehicles: Number(valueFrom(record, ['vehicles', 'Vehicles', 'vehicleCount', 'VehicleCount', 'vehiclesCount', 'VehiclesCount'], 0)) || 0,
    active,
  }
}

function normalizeActivity(record) {
  return {
    id: valueFrom(record, ['id', 'Id'], null),
    title: activityTypeLabel(valueFrom(record, ['type', 'Type'], '')),
    status: valueFrom(record, ['status', 'Status'], ''),
    date: dateTimeValue(record, ['timestamp', 'Timestamp', 'date', 'Date']),
  }
}

function activityTypeLabel(rawType) {
  const type = String(rawType ?? '').toLowerCase()
  if (type.includes('check')) return 'Check-in'
  if (type.includes('inspection')) return 'Inspection'
  if (type.includes('repair')) return 'Repair order'
  return 'Activity'
}

async function loadActivities() {
  const requestId = ++activitiesRequestId
  const vehicleId = String(route.params.id ?? '').trim()
  activitiesLoading.value = true
  activitiesError.value = ''
  try {
    if (!vehicleId) throw new Error('The vehicle ID is missing.')
    const response = await http.get(`/vehicles/${encodeURIComponent(vehicleId)}/activity-feed`, {
      params: { page: 1, pageSize: 5 },
    })
    const payload = response.data?.Data ?? response.data?.data ?? response.data
    let records = Array.isArray(payload) ? payload : null
    if (!records && payload && typeof payload === 'object') {
      records = valueFrom(payload, [
        'items', 'Items', 'data', 'Data', 'records', 'Records',
        'activityFeed', 'ActivityFeed', 'results', 'Results',
      ], null)
    }
    if (!Array.isArray(records)) {
      throw new Error('The activities response was not a list.')
    }
    if (requestId === activitiesRequestId) activities.value = records.slice(0, 5).map(normalizeActivity)
  } catch (error) {
    if (requestId === activitiesRequestId) {
      activities.value = []
      activitiesError.value = toErrorMessage(error, 'Unable to load vehicle activity.')
    }
  } finally {
    if (requestId === activitiesRequestId) activitiesLoading.value = false
  }
}

function normalizeHistoryRecord(record) {
  const total = valueFrom(record, ['totalCost', 'TotalCost', 'total', 'Total', 'totalAmount', 'TotalAmount'], null)
  const orderNumber = valueFrom(record, ['orderNumber', 'OrderNumber', 'repairOrderNumber', 'RepairOrderNumber', 'number', 'Number'], '')
  return {
    id: valueFrom(record, ['repairOrderId', 'RepairOrderId', 'id', 'Id'], null),
    number: orderNumber === null || orderNumber === undefined ? '' : String(orderNumber),
    date: dateValue(record, ['inspectedAt', 'InspectedAt', 'createdAt', 'CreatedAt', 'date', 'Date']),
    total: total === null ? '' : (Number.isFinite(Number(total)) ? formatConfiguredCurrency(Number(total)) : String(total)),
    status: valueFrom(record, ['status', 'Status'], ''),
  }
}

function unwrapResponse(data) {
  const payload = data?.Data ?? data?.data ?? data
  if (!payload || typeof payload !== 'object') return payload

  const nested = valueFrom(payload, ['vehicle', 'Vehicle', 'record', 'Record', 'result', 'Result', 'item', 'Item', 'details', 'Details'])
  return nested && typeof nested === 'object' && !Array.isArray(nested) ? nested : payload
}

function statisticCards(payload) {
  const cards = []
  const add = (rawLabel, rawValue, detail = '') => {
    if (rawValue === null || rawValue === undefined || rawValue === '' || typeof rawValue === 'boolean') return
    const label = String(rawLabel)
      .replace(/([a-z0-9])([A-Z])/g, '$1 $2')
      .replace(/[_-]+/g, ' ')
      .replace(/\s+/g, ' ')
      .trim()
      .replace(/\b\w/g, (character) => character.toUpperCase())
    if (!label) return
    const numericValue = typeof rawValue === 'number' || (typeof rawValue === 'string' && Number.isFinite(Number(rawValue)))
    const isMoneyLabel = /spent|cost|amount|paid|outstanding|balance|price|revenue/i.test(label)
    const isDistanceLabel = /mileage|odometer|distance/i.test(label)
    const value = numericValue
      ? (isMoneyLabel
        ? formatConfiguredCurrency(Number(rawValue))
        : isDistanceLabel
          ? formatConfiguredDistance(Number(rawValue))
          : Number(rawValue).toLocaleString())
      : String(rawValue)
    const icon = /repair|service|order|work/i.test(label) ? 'build'
      : /visit|check.?in|intake/i.test(label) ? 'calendar_month'
        : /spent|cost|amount|paid|outstanding|balance/i.test(label) ? 'payments'
          : /last|date/i.test(label) ? 'check_circle'
            : /mileage|odometer|distance/i.test(label) ? 'speed'
              : 'bar_chart'
    const unit = /repair|order|visit|intake/i.test(label) ? (/visit|intake/i.test(label) ? 'visits' : 'orders') : ''
    cards.push({ key: `${label}-${cards.length}`, label, value, detail: String(detail || ''), icon, unit, meta: detail || 'Vehicle lifetime' })
  }
  const visit = (record, prefix = '') => {
    if (Array.isArray(record)) {
      record.forEach((item, index) => {
        if (item && typeof item === 'object') {
          const label = valueFrom(item, ['label', 'Label', 'name', 'Name', 'title', 'Title'], `${prefix} ${index + 1}`.trim())
          const value = valueFrom(item, ['value', 'Value', 'count', 'Count', 'total', 'Total'], null)
          add(label, value)
          if (value === null) visit(item, String(label))
        } else {
          add(`${prefix} ${index + 1}`.trim(), item)
        }
      })
      return
    }
    if (!record || typeof record !== 'object') return
    for (const [key, value] of Object.entries(record)) {
      if (/id$/i.test(key)) continue
      const label = `${prefix} ${key}`.trim()
      if (value && typeof value === 'object') visit(value, label)
      else add(label, value)
    }
  }
  visit(payload)
  return cards.slice(0, 5)
}

function closeEditVehicle() {
  editingVehicle.value = null
}

function openEditVehicle() {
  if (!canManageVehicles.value) return
  editingVehicle.value = vehicle.value
}

async function handleVehicleSaved() {
  closeEditVehicle()
  await Promise.all([loadVehicle(), loadAssociatedCustomers()])
}

async function copyValue(value, label) {
  if (!value || value === '—') {
    toast.error(`${label} is not available to copy.`)
    return
  }
  try {
    await navigator.clipboard.writeText(value)
    toast.success(`${label} copied.`)
  } catch (error) {
    toast.error(toErrorMessage(error, `Unable to copy ${label.toLowerCase()}.`))
  }
}

async function loadVehicle() {
  const requestId = ++vehicleRequestId
  const vehicleId = String(route.params.id ?? '').trim()
  vehicleLoading.value = true
  vehicleError.value = ''
  try {
    if (!vehicleId) throw new Error('The vehicle ID is missing.')
    const response = await http.get(`/vehicles/${encodeURIComponent(vehicleId)}`)
    const payload = unwrapResponse(response.data)
    if (!payload || typeof payload !== 'object' || Array.isArray(payload)) {
      throw new Error('The vehicle response was not a details record.')
    }
    if (requestId === vehicleRequestId) vehicle.value = payload
  } catch (error) {
    if (requestId === vehicleRequestId) {
      vehicle.value = null
      vehicleError.value = toErrorMessage(error, 'Unable to load vehicle details.')
    }
  } finally {
    if (requestId === vehicleRequestId) vehicleLoading.value = false
  }
}

async function loadStatistics() {
  const requestId = ++statisticsRequestId
  const vehicleId = String(route.params.id ?? '').trim()
  statisticsLoading.value = true
  statisticsError.value = ''
  statistics.value = []
  try {
    if (!vehicleId) throw new Error('The vehicle ID is missing.')
    const response = await http.get(`/vehicles/${encodeURIComponent(vehicleId)}/statistics`)
    const payload = unwrapResponse(response.data)
    const cards = statisticCards(payload)
    if (!cards.length) throw new Error('The statistics response did not include displayable values.')
    if (requestId === statisticsRequestId) statistics.value = cards
  } catch (error) {
    if (requestId === statisticsRequestId) {
      statisticsError.value = toErrorMessage(error, 'Unable to load vehicle statistics.')
    }
  } finally {
    if (requestId === statisticsRequestId) statisticsLoading.value = false
  }
}

async function loadRepairHistory() {
  const requestId = ++repairHistoryRequestId
  const vehicleId = String(route.params.id ?? '').trim()
  repairHistoryLoading.value = true
  repairHistoryError.value = ''
  try {
    if (!vehicleId) throw new Error('The vehicle ID is missing.')
    const [historyResponse, countResponse] = await Promise.all([
      http.get(`/vehicles/${encodeURIComponent(vehicleId)}/repair/history`, {
        params: { page: repairHistoryPage.value, pageSize: repairHistoryPageSize.value },
      }),
      http.get(`/vehicles/${encodeURIComponent(vehicleId)}/repair/history/count`),
    ])

    const historyPayload = unwrapResponse(historyResponse.data)
    let records = Array.isArray(historyPayload) ? historyPayload : null
    if (!records && historyPayload && typeof historyPayload === 'object') {
      records = valueFrom(historyPayload, [
        'items', 'Items', 'records', 'Records', 'repairHistory', 'RepairHistory',
        'repairOrders', 'RepairOrders', 'results', 'Results',
      ], null)
    }
    if (!Array.isArray(records)) {
      throw new Error('The repair history response was not a list.')
    }

    let countPayload = unwrapResponse(countResponse.data)
    for (let depth = 0; depth < 3 && countPayload && typeof countPayload === 'object'; depth += 1) {
      countPayload = valueFrom(countPayload, [
        'count', 'Count', 'totalCount', 'TotalCount', 'totalRecords', 'TotalRecords',
        'total', 'Total', 'value', 'Value',
      ], null) ?? countPayload.Data ?? countPayload.data
    }
    const parsedCount = Number(countPayload)
    if (!Number.isSafeInteger(parsedCount) || parsedCount < 0) {
      throw new Error('The repair history count response was invalid.')
    }
    if (requestId === repairHistoryRequestId) {
      repairHistory.value = records.map(normalizeHistoryRecord)
      repairHistoryCount.value = parsedCount
    }
  } catch (error) {
    if (requestId === repairHistoryRequestId) {
      repairHistory.value = []
      repairHistoryError.value = toErrorMessage(error, 'Unable to load repair history.')
    }
  } finally {
    if (requestId === repairHistoryRequestId) repairHistoryLoading.value = false
  }
}

function normalizeActivityFeedRecord(record) {
  const typeLabel = activityTypeLabel(valueFrom(record, ['type', 'Type'], ''))
  return {
    key: `${valueFrom(record, ['id', 'Id'], '')}-${typeLabel}-${valueFrom(record, ['timestamp', 'Timestamp'], '')}`,
    date: dateTimeValue(record, ['timestamp', 'Timestamp', 'date', 'Date']),
    typeLabel,
    status: valueFrom(record, ['status', 'Status'], ''),
  }
}

async function loadActivityFeed() {
  const requestId = ++activityFeedRequestId
  const vehicleId = String(route.params.id ?? '').trim()
  activityFeedLoading.value = true
  activityFeedError.value = ''
  try {
    if (!vehicleId) throw new Error('The vehicle ID is missing.')
    const response = await http.get(`/vehicles/${encodeURIComponent(vehicleId)}/activity-feed`, {
      params: { page: 1, pageSize: 5 },
    })

    const payload = response.data?.Data ?? response.data?.data ?? response.data
    let records = Array.isArray(payload) ? payload : null
    if (!records && payload && typeof payload === 'object') {
      records = valueFrom(payload, [
        'items', 'Items', 'data', 'Data', 'records', 'Records',
        'activityFeed', 'ActivityFeed', 'results', 'Results',
      ], null)
    }
    if (!Array.isArray(records)) {
      throw new Error('The activity history response was not a list.')
    }
    if (requestId === activityFeedRequestId) {
      activityFeed.value = records.map(normalizeActivityFeedRecord)
    }
  } catch (error) {
    if (requestId === activityFeedRequestId) {
      activityFeed.value = []
      activityFeedError.value = toErrorMessage(error, 'Unable to load activity history.')
    }
  } finally {
    if (requestId === activityFeedRequestId) activityFeedLoading.value = false
  }
}

function changeRepairHistoryPage(page) {
  if (page < 1 || page > repairHistoryTotalPages.value || page === repairHistoryPage.value) return
  repairHistoryPage.value = page
  loadRepairHistory()
}

function changeRepairHistoryPageSize() {
  repairHistoryPage.value = 1
  loadRepairHistory()
}

function loadPage() {
  vehicle.value = null
  associatedCustomersData.value = []
  repairHistoryPage.value = 1
  repairHistory.value = []
  repairHistoryCount.value = 0
  activityFeed.value = []
  activities.value = []
  loadVehicle()
  loadAssociatedCustomers()
  loadActivities()
  loadStatistics()
  loadRepairHistory()
  loadActivityFeed()
}

watch(() => route.params.id, loadPage, { immediate: true })
</script>
