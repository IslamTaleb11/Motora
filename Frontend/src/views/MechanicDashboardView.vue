<template>
  <section class="mx-auto w-full max-w-[1680px] p-space-md sm:p-space-xl">
    <!-- Welcome Header -->
    <div class="mb-space-xl flex flex-col gap-space-md sm:flex-row sm:items-end sm:justify-between">
      <div>
        <nav class="mb-space-sm flex items-center gap-space-xs text-label-md text-on-surface-variant" aria-label="Breadcrumb">
          <span class="flex items-center gap-1 font-semibold text-on-surface">
            <span class="material-symbols-outlined text-[15px]">dashboard</span>
            Dashboard
          </span>
        </nav>
        <p class="text-label-md font-medium uppercase tracking-wider text-secondary">{{ headerDate }}</p>
        <h1 class="mt-0.5 text-headline-xl font-semibold tracking-tight text-on-surface">
          {{ greeting }}, Mechanic
        </h1>
        <p class="mt-1 text-body-md text-on-surface-variant">Your assigned repair orders and progress for today.</p>
      </div>
      <button
        type="button"
        class="inline-flex h-9 items-center gap-1.5 self-start rounded-lg border border-outline-variant/50 bg-surface-container-lowest px-space-md text-label-lg font-medium text-on-surface shadow-sm transition-colors hover:bg-surface-container-low disabled:cursor-not-allowed disabled:opacity-60 sm:self-auto"
        :disabled="loading"
        @click="loadAll"
      >
        <span class="material-symbols-outlined text-[18px]" :class="{ 'animate-spin': loading }">
          {{ loading ? 'progress_activity' : 'refresh' }}
        </span>
        {{ loading ? 'Refreshing...' : 'Refresh' }}
      </button>
    </div>

    <!-- Stats load error -->
    <div
      v-if="statsError"
      role="alert"
      class="mb-space-lg flex flex-wrap items-center justify-between gap-space-md rounded-xl border border-error/30 bg-error-container px-space-lg py-space-md text-body-md text-on-error-container"
    >
      <span class="flex items-center gap-space-sm">
        <span class="material-symbols-outlined text-[20px]">error_outline</span>
        {{ statsError }}
      </span>
      <button
        type="button"
        class="h-8 rounded-lg bg-surface-container-lowest px-space-md text-label-lg font-semibold text-on-surface hover:bg-surface-container"
        @click="loadStats"
      >
        Retry
      </button>
    </div>

    <!-- Summary Cards -->
    <div class="mb-space-xl grid grid-cols-1 gap-space-md sm:grid-cols-2 xl:grid-cols-4">
      <template v-if="loading && !stats">
        <div v-for="n in 4" :key="n" class="motora-card flex items-center justify-between p-space-lg">
          <div class="w-full space-y-2">
            <div class="h-3 w-28 animate-pulse rounded bg-surface-container-high"></div>
            <div class="h-7 w-14 animate-pulse rounded bg-surface-container-high"></div>
            <div class="h-3 w-36 animate-pulse rounded bg-surface-container"></div>
          </div>
          <div class="h-11 w-11 animate-pulse rounded-xl bg-surface-container"></div>
        </div>
      </template>
      <MetricCard
        v-for="card in summaryCards"
        v-else
        :key="card.label"
        :label="card.label"
        :value="card.value"
        :detail="card.detail"
        :icon="card.icon"
        :tone="card.tone"
      />
    </div>

    <!-- Active Repair Orders -->
    <section class="motora-card overflow-hidden" aria-labelledby="mechanic-active-orders">
      <header class="flex flex-wrap items-center justify-between gap-space-sm border-b border-outline-variant/30 px-space-lg py-space-md">
        <div class="flex items-center gap-space-sm">
          <span class="flex h-9 w-9 items-center justify-center rounded-lg bg-primary-container text-primary">
            <span class="material-symbols-outlined text-[20px]">build</span>
          </span>
          <div>
            <h2 id="mechanic-active-orders" class="text-headline-md font-semibold text-on-surface">Active Repair Orders</h2>
            <p class="text-body-sm text-secondary">Orders currently assigned to you, ordered by creation date</p>
          </div>
        </div>
        <span
          v-if="!ordersLoading && !ordersError"
          class="rounded-full bg-surface-container px-space-sm py-1 text-label-md font-semibold text-on-surface-variant"
        >
          {{ activeOrders.length }} {{ activeOrders.length === 1 ? 'order' : 'orders' }}
        </span>
      </header>

      <div v-if="ordersError" role="alert" class="m-space-lg flex flex-wrap items-center justify-between gap-space-sm rounded-lg border border-error/30 bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container">
        <span class="flex items-center gap-space-xs">
          <span class="material-symbols-outlined text-[18px]">error_outline</span>
          {{ ordersError }}
        </span>
        <button type="button" class="h-8 rounded-lg bg-surface-container-lowest px-space-md text-label-md font-semibold text-on-surface hover:bg-surface-container" @click="loadActiveOrders">
          Retry
        </button>
      </div>

      <div v-else-if="ordersLoading" class="space-y-3 p-space-lg">
        <div v-for="n in 4" :key="n" class="h-14 animate-pulse rounded-lg bg-surface-container"></div>
      </div>

      <div v-else-if="!activeOrders.length" class="flex flex-col items-center justify-center px-space-lg py-space-2xl text-center">
        <span class="flex h-12 w-12 items-center justify-center rounded-full bg-surface-container text-secondary">
          <span class="material-symbols-outlined text-[24px]">build_off</span>
        </span>
        <h3 class="mt-space-sm text-headline-sm font-semibold text-on-surface">No active repair orders</h3>
        <p class="mt-1 max-w-md text-body-sm text-on-surface-variant">
          You have no active repair orders assigned right now.
        </p>
      </div>

      <template v-else>
        <!-- Desktop table -->
        <div class="hidden overflow-x-auto md:block">
          <table class="w-full border-collapse text-left">
            <thead>
              <tr class="border-b border-outline-variant/30 bg-surface-container-low/60 text-label-md uppercase tracking-wider text-secondary">
                <th class="px-space-lg py-space-sm font-semibold">Order #</th>
                <th class="px-space-lg py-space-sm font-semibold">Vehicle</th>
                <th class="px-space-lg py-space-sm font-semibold">License Plate</th>
                <th class="px-space-lg py-space-sm font-semibold">Assigned Services</th>
                <th class="px-space-lg py-space-sm font-semibold">Status</th>
                <th class="px-space-lg py-space-sm font-semibold">Date Assigned</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-outline-variant/30">
              <tr v-for="order in activeOrders" :key="order.repairOrderId" class="transition-colors hover:bg-surface-container-low/50">
                <td class="px-space-lg py-space-md">
                  <RouterLink
                    :to="repairOrderLink(order.repairOrderId)"
                    class="font-semibold text-primary hover:underline"
                  >{{ order.orderNumber || '—' }}</RouterLink>
                </td>
                <td class="px-space-lg py-space-md font-medium text-on-surface">{{ vehicleLabel(order) }}</td>
                <td class="px-space-lg py-space-md">
                  <span class="rounded bg-surface-container px-2 py-0.5 font-mono text-label-md text-on-surface-variant">
                    {{ order.plateNumber || '—' }}
                  </span>
                </td>
                <td class="px-space-lg py-space-md">
                  <div class="flex flex-wrap gap-1">
                    <span
                      v-for="(name, index) in serviceNames(order)"
                      :key="`${order.repairOrderId}-${name}-${index}`"
                      class="rounded-full bg-primary-container/60 px-2.5 py-0.5 text-label-md font-medium text-on-primary-container"
                    >{{ name }}</span>
                    <span v-if="!serviceNames(order).length" class="text-body-sm text-on-surface-variant">—</span>
                  </div>
                </td>
                <td class="px-space-lg py-space-md"><StatusBadge :status="statusLabel(order.status)" /></td>
                <td class="px-space-lg py-space-md text-body-sm text-on-surface-variant">{{ formatDateTime(order.dateAssigned) }}</td>
              </tr>
            </tbody>
          </table>
        </div>

        <!-- Mobile cards -->
        <ul class="divide-y divide-outline-variant/30 md:hidden">
          <li v-for="order in activeOrders" :key="order.repairOrderId" class="space-y-space-sm px-space-lg py-space-md">
            <div class="flex items-start justify-between gap-space-sm">
              <div>
                <RouterLink
                  :to="repairOrderLink(order.repairOrderId)"
                  class="text-label-lg font-semibold text-primary hover:underline"
                >{{ order.orderNumber || '—' }}</RouterLink>
                <p class="font-medium text-on-surface">{{ vehicleLabel(order) }}</p>
                <p class="font-mono text-label-md text-on-surface-variant">{{ order.plateNumber || '—' }}</p>
              </div>
              <StatusBadge :status="statusLabel(order.status)" />
            </div>
            <div class="flex flex-wrap gap-1">
              <span
                v-for="(name, index) in serviceNames(order)"
                :key="`${order.repairOrderId}-${name}-${index}`"
                class="rounded-full bg-primary-container/60 px-2.5 py-0.5 text-label-md font-medium text-on-primary-container"
              >{{ name }}</span>
            </div>
            <p class="text-label-sm text-secondary">Assigned {{ formatDateTime(order.dateAssigned) }}</p>
          </li>
        </ul>
      </template>
    </section>
  </section>
</template>

<script setup>
import { computed, onMounted, ref } from 'vue'
import MetricCard from '../components/ui/MetricCard.vue'
import StatusBadge from '../components/ui/StatusBadge.vue'
import { getMechanicActiveRepairOrders, getMechanicDashboardStats } from '../api/mechanicDashboard.js'
import { useGeneralSettingsStore } from '../stores/generalSettings.js'
import { formatDate, formatDateTime, nowDateParts } from '../utils/dateTime.js'

const generalSettings = useGeneralSettingsStore()

const stats = ref(null)
const activeOrders = ref([])
const loading = ref(false)
const statsError = ref('')
const ordersError = ref('')

const headerDate = computed(() => formatDate(new Date()))
const greeting = computed(() => {
  const hour = nowDateParts().hour
  if (hour < 12) return 'Good morning'
  if (hour < 18) return 'Good afternoon'
  return 'Good evening'
})

const summaryCards = computed(() => [
  {
    label: 'Assigned Repair Orders',
    value: stats.value?.totalAssignedRepairOrders ?? 0,
    detail: 'Repair orders assigned to you',
    icon: 'assignment',
    tone: 'blue',
  },
  {
    label: 'In Progress',
    value: stats.value?.totalRepairOrdersInProgress ?? 0,
    detail: 'Currently being worked on',
    icon: 'engineering',
    tone: 'green',
  },
  {
    label: 'Pending Tasks',
    value: stats.value?.totalPendingTasks ?? 0,
    detail: 'Assigned services awaiting work',
    icon: 'pending_actions',
    tone: 'slate',
  },
  {
    label: 'Completed Today',
    value: stats.value?.totalCompletedRepairOrdersToday ?? 0,
    detail: 'Repair orders finished today',
    icon: 'task_alt',
    tone: 'green',
  },
])

function errorMessage(error, fallback) {
  const data = error?.response?.data
  return data?.message || data?.Message || data?.title || error?.message || fallback
}

function vehicleLabel(order) {
  return [order?.vehicleMake, order?.vehicleModel].filter(Boolean).join(' ') || 'Vehicle'
}

function serviceNames(order) {
  const services = order?.assignedServices
  if (!Array.isArray(services)) return []
  return services
    .map((service) => (typeof service === 'string' ? service : service?.serviceName || service?.ServiceName))
    .filter(Boolean)
}

function statusLabel(value) {
  const key = String(value ?? '')
  return key.replace(/([a-z])([A-Z])/g, '$1 $2')
}

function repairOrderLink(repairOrderId) {
  return repairOrderId ? `/repair-orders/${repairOrderId}/assign` : '/repair-orders'
}

async function loadStats() {
  statsError.value = ''
  try {
    stats.value = await getMechanicDashboardStats()
  } catch (error) {
    stats.value = null
    statsError.value = errorMessage(error, 'Unable to load your dashboard stats.')
  }
}

async function loadActiveOrders() {
  ordersError.value = ''
  try {
    const response = await getMechanicActiveRepairOrders()
    activeOrders.value = Array.isArray(response) ? response : []
  } catch (error) {
    activeOrders.value = []
    ordersError.value = errorMessage(error, 'Unable to load your active repair orders.')
  }
}

async function loadAll() {
  if (loading.value) return
  loading.value = true
  await Promise.all([loadStats(), loadActiveOrders()])
  loading.value = false
}

onMounted(() => {
  generalSettings.loadGeneralSettings()
  loadAll()
})
</script>
