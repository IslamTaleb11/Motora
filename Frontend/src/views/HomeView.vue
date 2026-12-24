<template>
  <section class="mx-auto w-full max-w-[1680px] p-space-md sm:p-space-xl">
    <!-- Header -->
    <div class="mb-space-xl flex flex-col gap-space-md lg:flex-row lg:items-end lg:justify-between">
      <div>
        <nav class="mb-space-sm flex items-center gap-space-xs text-label-md text-on-surface-variant" aria-label="Breadcrumb">
          <span class="flex items-center gap-1 font-semibold text-on-surface">
            <span class="material-symbols-outlined text-[15px]">dashboard</span>
            Dashboard
          </span>
        </nav>
        <h1 class="text-headline-xl font-semibold tracking-tight text-on-surface">Dashboard</h1>
        <p class="mt-0.5 max-w-3xl text-body-md text-on-surface-variant">
          Overview of your workshop's performance and operations.
        </p>
      </div>

      <div class="flex flex-wrap items-center gap-space-sm self-start lg:self-auto">
        <div class="flex items-center rounded-lg bg-surface-container-lowest p-1 shadow-sm">
          <button
            v-for="option in periodOptions"
            :key="option.value"
            type="button"
            class="h-8 rounded-md px-3 text-label-md transition-colors"
            :class="selectedPeriod === option.value ? 'bg-primary-container text-on-primary shadow-sm' : 'text-on-surface-variant hover:bg-surface-container-low hover:text-on-surface'"
            @click="selectPeriod(option.value)"
          >
            {{ option.label }}
          </button>
        </div>

        <div v-if="selectedPeriod === 'custom'" class="flex flex-wrap items-center gap-space-xs rounded-lg bg-surface-container-lowest px-space-sm py-1 shadow-sm">
          <label class="flex items-center gap-1 text-label-sm text-on-surface-variant">
            From
            <input v-model="customFrom" type="date" class="h-8 rounded bg-surface-container-low px-2 text-body-sm text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20" />
          </label>
          <label class="flex items-center gap-1 text-label-sm text-on-surface-variant">
            To
            <input v-model="customTo" type="date" class="h-8 rounded bg-surface-container-low px-2 text-body-sm text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20" />
          </label>
          <button type="button" class="h-8 rounded-md bg-surface-container-low px-3 text-label-md text-on-surface hover:bg-surface-container" @click="applyCustomRange">Apply</button>
        </div>

        <button
          type="button"
          class="flex h-9 items-center gap-space-xs rounded-lg bg-surface-container-lowest px-space-md text-label-lg text-on-surface shadow-sm transition-colors hover:bg-surface-container-low disabled:cursor-not-allowed disabled:opacity-60"
          :disabled="loading"
          @click="refresh"
        >
          <span class="material-symbols-outlined text-headline-md text-secondary" :class="{ 'animate-spin': loading }">{{ loading ? 'progress_activity' : 'refresh' }}</span>
          {{ loading ? 'Refreshing...' : 'Refresh' }}
        </button>
      </div>
    </div>

    <!-- Error banner -->
    <div v-if="loadError" class="mb-space-lg flex items-start justify-between gap-space-sm rounded-xl bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
      <div class="flex items-start gap-space-sm">
        <span class="material-symbols-outlined mt-0.5 text-[18px]">error</span>
        <span>{{ loadError }}</span>
      </div>
      <button type="button" class="shrink-0 font-semibold underline" @click="refresh">Retry</button>
    </div>

    <!-- Main statistics -->
    <div
      v-if="canViewFinancial || canViewOperations"
      class="mb-space-xl grid grid-cols-1 gap-space-md sm:grid-cols-2 xl:grid-cols-4"
    >
      <MetricCard
        v-if="canViewFinancial"
        label="Total Revenue"
        :value="loading && !hasLoadedOnce ? '-' : formatCurrency(summary.totalRevenue)"
        :detail="revenueDetail"
        :change="revenueChangeLabel"
        icon="payments"
        :tone="revenueTone"
      />
      <MetricCard
        v-if="canViewFinancial"
        label="Outstanding Invoices"
        :value="loading && !hasLoadedOnce ? '-' : formatCurrency(summary.outstandingInvoicesAmount)"
        :detail="outstandingDetail"
        icon="receipt_long"
        tone="slate"
      />
      <MetricCard
        v-if="canViewOperations"
        label="Active Repairs"
        :value="loading && !hasLoadedOnce ? '-' : formatNumber(summary.activeRepairsCount)"
        detail="Vehicles currently being repaired"
        icon="build_circle"
        tone="blue"
      />
      <MetricCard
        v-if="canViewOperations"
        label="Pending Approvals"
        :value="loading && !hasLoadedOnce ? '-' : formatNumber(summary.pendingApprovalsCount)"
        detail="Repair orders awaiting customer approval"
        icon="rule"
        :tone="summary.pendingApprovalsCount > 0 ? 'blue' : 'green'"
      />
    </div>

    <div
      v-if="canViewOperations || canViewFinancial || canViewStock || canViewPurchases"
      class="grid grid-cols-1 gap-space-lg xl:grid-cols-12"
    >
      <!-- Repair Operations -->
      <section v-if="canViewOperations" class="rounded-xl bg-surface-container-lowest p-space-lg shadow-sm xl:col-span-7">
        <div class="mb-space-md flex items-start justify-between gap-space-sm">
          <div>
            <h2 class="text-headline-sm font-semibold text-on-surface">Repair Operations</h2>
            <p class="mt-0.5 text-body-sm text-on-surface-variant">Current repair pipeline and workshop flow.</p>
          </div>
          <span class="rounded bg-surface-container px-2 py-0.5 text-label-sm font-semibold uppercase tracking-wider text-secondary">{{ periodLabel }}</span>
        </div>

        <div class="grid grid-cols-1 gap-space-sm sm:grid-cols-2 xl:grid-cols-4">
          <button type="button" class="rounded-lg bg-surface-container-low p-space-md text-left transition-colors hover:bg-surface-container" @click="go('/repair-orders')">
            <div class="flex items-center justify-between gap-2">
              <span class="text-label-sm font-semibold uppercase tracking-wider text-outline">Awaiting Approval</span>
              <span class="material-symbols-outlined text-[18px] text-secondary">rule</span>
            </div>
            <div class="mt-2 text-headline-lg font-semibold text-on-surface">{{ displayCount(ops.awaitingApproval) }}</div>
          </button>

          <button type="button" class="rounded-lg bg-surface-container-low p-space-md text-left transition-colors hover:bg-surface-container" @click="go('/repair-orders')">
            <div class="flex items-center justify-between gap-2">
              <span class="text-label-sm font-semibold uppercase tracking-wider text-outline">Accepted / Awaiting Work</span>
              <span class="material-symbols-outlined text-[18px] text-secondary">assignment_turned_in</span>
            </div>
            <div class="mt-2 text-headline-lg font-semibold text-on-surface">{{ displayCount(ops.acceptedAwaitingWork) }}</div>
          </button>

          <button type="button" class="rounded-lg bg-surface-container-low p-space-md text-left transition-colors hover:bg-surface-container" @click="go('/repair-orders')">
            <div class="flex items-center justify-between gap-2">
              <span class="text-label-sm font-semibold uppercase tracking-wider text-outline">In Progress</span>
              <span class="material-symbols-outlined text-[18px] text-primary">manufacturing</span>
            </div>
            <div class="mt-2 text-headline-lg font-semibold text-on-surface">{{ displayCount(ops.inProgress) }}</div>
          </button>

          <button type="button" class="rounded-lg bg-surface-container-low p-space-md text-left transition-colors hover:bg-surface-container" @click="go('/repair-orders')">
            <div class="flex items-center justify-between gap-2">
              <span class="text-label-sm font-semibold uppercase tracking-wider text-outline">Completed</span>
              <span class="material-symbols-outlined text-[18px] text-tertiary">task_alt</span>
            </div>
            <div class="mt-2 text-headline-lg font-semibold text-on-surface">{{ displayCount(ops.completed) }}</div>
          </button>
        </div>

        <div class="mt-space-md grid grid-cols-1 gap-space-sm border-t border-outline-variant/20 pt-space-md sm:grid-cols-2">
          <div class="flex items-center gap-space-sm rounded-lg bg-surface-container-low/60 p-space-sm">
            <span class="flex h-9 w-9 items-center justify-center rounded-lg bg-surface-container text-secondary"><span class="material-symbols-outlined text-[20px]">login</span></span>
            <div>
              <div class="text-label-sm uppercase tracking-wider text-outline">Vehicles Checked</div>
              <div class="text-headline-sm font-semibold text-on-surface">{{ displayCount(ops.vehiclesCheckedInToday) }}</div>
            </div>
          </div>
          <div class="flex items-center gap-space-sm rounded-lg bg-surface-container-low/60 p-space-sm">
            <span class="flex h-9 w-9 items-center justify-center rounded-lg bg-primary-fixed/30 text-primary"><span class="material-symbols-outlined text-[20px]">local_shipping</span></span>
            <div>
              <div class="text-label-sm uppercase tracking-wider text-outline">Vehicles Awaiting Delivery</div>
              <div class="text-headline-sm font-semibold text-on-surface">{{ displayCount(ops.vehiclesAwaitingDelivery) }}</div>
            </div>
          </div>
        </div>

        <p v-if="opsNote" class="mt-space-sm text-label-sm text-outline">{{ opsNote }}</p>
      </section>

      <!-- Financial Summary -->
      <section v-if="canViewFinancial" class="rounded-xl bg-surface-container-lowest p-space-lg shadow-sm xl:col-span-5">
        <div class="mb-space-md flex items-start justify-between gap-space-sm">
          <div>
            <h2 class="text-headline-sm font-semibold text-on-surface">Financial Summary</h2>
            <p class="mt-0.5 text-body-sm text-on-surface-variant">Customer revenue vs. employee payroll obligations.</p>
          </div>
        </div>

        <div class="space-y-space-sm">
          <div class="flex items-center justify-between gap-space-sm rounded-lg bg-surface-container-low p-space-md">
            <div class="flex items-center gap-space-sm">
              <span class="flex h-9 w-9 items-center justify-center rounded-lg bg-tertiary-fixed/40 text-tertiary"><span class="material-symbols-outlined text-[20px]">south_west</span></span>
              <div class="text-label-sm uppercase tracking-wider text-outline">Total Payments Received</div>
            </div>
            <div class="text-right">
              <div class="font-mono text-headline-sm font-semibold text-on-surface">{{ displayMoney(financial.totalPaymentsReceived) }}</div>
            </div>
          </div>

          <div class="flex items-center justify-between gap-space-sm rounded-lg bg-surface-container-low p-space-md">
            <div class="flex items-center gap-space-sm">
              <span class="flex h-9 w-9 items-center justify-center rounded-lg bg-error-container/40 text-error"><span class="material-symbols-outlined text-[20px]">receipt_long</span></span>
              <div class="text-label-sm uppercase tracking-wider text-outline">Outstanding Customer Invoices</div>
            </div>
            <div class="text-right">
              <div class="font-mono text-headline-sm font-semibold text-on-surface">{{ displayMoney(financial.outstandingCustomerInvoices) }}</div>
            </div>
          </div>

          <div class="my-space-xs border-t border-outline-variant/20"></div>

          <div class="flex items-center justify-between gap-space-sm rounded-lg bg-surface-container-low p-space-md">
            <div class="flex items-center gap-space-sm">
              <span class="flex h-9 w-9 items-center justify-center rounded-lg bg-secondary-container text-on-secondary-fixed"><span class="material-symbols-outlined text-[20px]">badge</span></span>
              <div class="text-label-sm uppercase tracking-wider text-outline">Total Employee Payroll</div>
            </div>
            <div class="text-right">
              <div class="font-mono text-headline-sm font-semibold text-on-surface">{{ displayMoney(financial.totalEmployeePayroll) }}</div>
            </div>
          </div>

          <div class="flex items-center justify-between gap-space-sm rounded-lg bg-surface-container-low p-space-md">
            <div class="flex items-center gap-space-sm">
              <span class="flex h-9 w-9 items-center justify-center rounded-lg bg-primary-fixed/30 text-primary"><span class="material-symbols-outlined text-[20px]">account_balance_wallet</span></span>
              <div class="text-label-sm uppercase tracking-wider text-outline">Remaining Employee Payroll</div>
            </div>
            <div class="text-right">
              <div class="font-mono text-headline-sm font-semibold text-on-surface">{{ displayMoney(financial.remainingEmployeePayroll) }}</div>
            </div>
          </div>
        </div>

        <p v-if="financialNote" class="mt-space-sm text-label-sm text-outline">{{ financialNote }}</p>
      </section>
    </div>

    <!-- Revenue chart + Inventory -->
    <div v-if="canViewFinancial || canViewStock || canViewPurchases" class="mt-space-lg grid grid-cols-1 gap-space-lg">
      <section v-if="canViewFinancial" class="rounded-xl bg-surface-container-lowest p-space-lg shadow-sm">
        <div class="mb-space-md flex flex-col gap-space-sm sm:flex-row sm:items-start sm:justify-between">
          <div>
            <h2 class="text-headline-sm font-semibold text-on-surface">Revenue Chart</h2>
            <p class="mt-0.5 text-body-sm text-on-surface-variant">Actual customer payments received over time.</p>
          </div>
          <div class="text-right text-label-sm text-outline">
            <div>{{ periodLabel }}</div>
            <div v-if="revenueRangeLabel">{{ revenueRangeLabel }}</div>
          </div>
        </div>

        <div v-if="revenueSeries.length" class="rounded-lg bg-surface-container-low/50 p-space-md">
          <div class="space-y-space-md">
            <div
              v-for="(row, rowIndex) in revenueChartRows"
              :key="rowIndex"
              class="space-y-space-sm"
            >
              <p v-if="selectedPeriod === 'month' && revenueChartRows.length > 1" class="text-label-sm font-medium text-on-surface-variant">
                Days {{ row[0]?.label }} - {{ row[row.length - 1]?.label }}
              </p>
              <div
                class="flex items-stretch gap-1 sm:gap-2"
                :class="revenueChartRows.length > 1 ? 'h-48 sm:h-56' : 'h-72'"
              >
                <div
                  v-for="(point, index) in row"
                  :key="`${rowIndex}-${index}`"
                  class="group flex min-w-0 flex-1 flex-col items-center gap-1"
                >
                  <div class="relative flex h-full w-full items-end">
                    <div
                      class="w-full rounded-t-md bg-primary-container/80 transition-colors group-hover:bg-primary-container"
                      :style="{ height: barHeight(point.amount) }"
                      :title="`${point.label}: ${formatCurrency(point.amount)}`"
                    ></div>
                    <div class="pointer-events-none absolute -top-7 left-1/2 hidden -translate-x-1/2 whitespace-nowrap rounded bg-inverse-surface px-2 py-1 text-label-sm text-inverse-on-surface shadow-sm group-hover:block">
                      {{ formatCurrency(point.amount) }}
                    </div>
                  </div>
                  <div class="w-full text-center text-[10px] leading-none text-outline sm:text-[11px]">{{ point.label }}</div>
                </div>
              </div>
            </div>
          </div>
          <div class="mt-space-sm flex items-center justify-between border-t border-outline-variant/20 pt-space-sm text-label-sm text-on-surface-variant">
            <span>Total: <strong class="font-mono text-on-surface">{{ formatCurrency(revenueSeriesTotal) }}</strong></span>
            <span>{{ revenueSeries.length }} data point{{ revenueSeries.length === 1 ? '' : 's' }}</span>
          </div>
        </div>

        <div v-else class="flex min-h-64 flex-col items-center justify-center rounded-lg bg-surface-container-low/50 p-space-xl text-center">
          <span class="mb-space-sm flex h-12 w-12 items-center justify-center rounded-full bg-surface-container text-outline">
            <span class="material-symbols-outlined text-[24px]">bar_chart</span>
          </span>
          <p class="text-body-md font-medium text-on-surface">Revenue chart data unavailable</p>
          <p class="mt-1 max-w-md text-body-sm text-on-surface-variant">
            No revenue data was returned for the selected period.
          </p>
          <p v-if="revenueError" class="mt-space-sm text-label-sm text-outline">{{ revenueError }}</p>
        </div>
      </section>

      <section v-if="canViewStock || canViewPurchases" class="rounded-xl bg-surface-container-lowest p-space-lg shadow-sm">
        <div class="mb-space-md">
          <h2 class="text-headline-sm font-semibold text-on-surface">Inventory Overview</h2>
          <p class="mt-0.5 text-body-sm text-on-surface-variant">Stock health and purchasing status.</p>
        </div>

        <div class="space-y-space-sm">
          <component
            :is="routes.parts && canViewStock ? 'RouterLink' : 'div'"
            v-if="canViewStock"
            :to="routes.parts ? '/parts' : undefined"
            class="flex items-center justify-between gap-space-sm rounded-lg bg-surface-container-low p-space-md"
            :class="routes.parts ? 'transition-colors hover:bg-surface-container cursor-pointer' : ''"
          >
            <div class="flex items-center gap-space-sm">
              <span class="flex h-10 w-10 items-center justify-center rounded-lg bg-error-container/40 text-error">
                <span class="material-symbols-outlined text-[20px]">inventory</span>
              </span>
              <div>
                <div class="text-label-md font-semibold text-on-surface">Low Stock Parts</div>
                <div class="text-body-sm text-on-surface-variant">Items below minimum level</div>
              </div>
            </div>
            <span class="font-mono text-headline-sm font-semibold text-on-surface">{{ displayCount(inventory.lowStockParts) }}</span>
          </component>

          <RouterLink v-if="canViewStock" to="/parts" class="flex items-center justify-between gap-space-sm rounded-lg bg-surface-container-low p-space-md transition-colors hover:bg-surface-container">
            <div class="flex items-center gap-space-sm">
              <span class="flex h-10 w-10 items-center justify-center rounded-lg bg-secondary-container text-on-secondary-fixed">
                <span class="material-symbols-outlined text-[20px]">remove_shopping_cart</span>
              </span>
              <div>
                <div class="text-label-md font-semibold text-on-surface">Out of Stock Parts</div>
                <div class="text-body-sm text-on-surface-variant">Items unavailable for repairs</div>
              </div>
            </div>
            <span class="font-mono text-headline-sm font-semibold text-on-surface">{{ displayCount(inventory.outOfStockParts) }}</span>
          </RouterLink>

          <RouterLink v-if="canViewPurchases && routes.partsPurchases" to="/parts/purchases" class="flex items-center justify-between gap-space-sm rounded-lg bg-surface-container-low p-space-md transition-colors hover:bg-surface-container">
            <div class="flex items-center gap-space-sm">
              <span class="flex h-10 w-10 items-center justify-center rounded-lg bg-primary-fixed/30 text-primary">
                <span class="material-symbols-outlined text-[20px]">local_mall</span>
              </span>
              <div>
                <div class="text-label-md font-semibold text-on-surface">Pending Purchases</div>
                <div class="text-body-sm text-on-surface-variant">Purchase orders awaiting receipt</div>
              </div>
            </div>
            <span class="font-mono text-headline-sm font-semibold text-on-surface">{{ displayCount(inventory.pendingPurchases) }}</span>
          </RouterLink>
        </div>

        <p v-if="inventoryNote" class="mt-space-sm text-label-sm text-outline">{{ inventoryNote }}</p>
      </section>
    </div>

    <!-- Recent Activity + Requires Attention -->
    <div class="mt-space-lg grid grid-cols-1 gap-space-lg xl:grid-cols-12">
      <section class="rounded-xl bg-surface-container-lowest p-space-lg shadow-sm xl:col-span-7">
        <div class="mb-space-md flex items-start justify-between gap-space-sm">
          <div>
            <h2 class="text-headline-sm font-semibold text-on-surface">Recent Activity</h2>
            <p class="mt-0.5 text-body-sm text-on-surface-variant">Latest workshop events and updates.</p>
          </div>
        </div>

        <div v-if="recentActivity.length" class="divide-y divide-outline-variant/10">
          <div v-for="item in recentActivity" :key="item.id" class="flex items-start gap-space-sm py-space-sm">
            <span class="mt-0.5 flex h-9 w-9 shrink-0 items-center justify-center rounded-lg" :class="activityIconClass(item.type)">
              <span class="material-symbols-outlined text-[18px]">{{ activityIcon(item.type) }}</span>
            </span>
            <div class="min-w-0 flex-1">
              <div class="flex flex-wrap items-center gap-x-2 gap-y-1">
                <p class="text-body-sm font-medium text-on-surface">{{ item.description }}</p>
                <span v-if="item.reference" class="rounded bg-surface-container px-1.5 py-0.5 font-mono text-label-sm text-on-surface-variant">{{ item.reference }}</span>
              </div>
              <div class="mt-0.5 flex flex-wrap items-center gap-x-2 gap-y-0.5 text-label-sm text-outline">
                <span v-if="item.user">{{ item.user }}</span>
                <span v-if="item.user && item.occurredAt">·</span>
                <span v-if="item.occurredAt">{{ formatDateTime(item.occurredAt) }}</span>
              </div>
            </div>
            <button
              v-if="item.route"
              type="button"
              class="shrink-0 rounded-lg p-2 text-secondary hover:bg-surface-container-low hover:text-on-surface"
              :title="`Open ${item.reference || 'item'}`"
              @click="go(item.route)"
            >
              <span class="material-symbols-outlined text-[18px]">arrow_forward</span>
            </button>
          </div>
        </div>

        <div v-else class="flex min-h-48 flex-col items-center justify-center rounded-lg bg-surface-container-low/50 p-space-xl text-center">
          <span class="mb-space-sm flex h-12 w-12 items-center justify-center rounded-full bg-surface-container text-outline">
            <span class="material-symbols-outlined text-[24px]">history</span>
          </span>
          <p class="text-body-md font-medium text-on-surface">No recent activity to show</p>
          <p class="mt-1 max-w-md text-body-sm text-on-surface-variant">
            Activity will appear here when dashboard data is available.
          </p>
          <p v-if="activityError" class="mt-space-sm text-label-sm text-outline">{{ activityError }}</p>
        </div>
      </section>

      <section class="rounded-xl bg-surface-container-lowest p-space-lg shadow-sm xl:col-span-5">
        <div class="mb-space-md flex items-start justify-between gap-space-sm">
          <div>
            <h2 class="text-headline-sm font-semibold text-on-surface">Requires Attention</h2>
            <p class="mt-0.5 text-body-sm text-on-surface-variant">Items that may need action now.</p>
          </div>
          <span v-if="attentionTotal > 0" class="rounded-full bg-error-container px-2 py-0.5 text-label-sm font-semibold text-on-error-container">{{ attentionTotal }}</span>
        </div>

        <div class="space-y-space-sm">
          <div
            v-for="item in attentionItems"
            :key="item.key"
            class="flex items-center justify-between gap-space-sm rounded-lg bg-surface-container-low p-space-md"
          >
            <div class="flex min-w-0 items-start gap-space-sm">
              <span class="mt-0.5 flex h-9 w-9 shrink-0 items-center justify-center rounded-lg" :class="item.iconClass">
                <span class="material-symbols-outlined text-[18px]">{{ item.icon }}</span>
              </span>
              <div class="min-w-0">
                <div class="flex items-center gap-2">
                  <p class="text-label-md font-semibold text-on-surface">{{ item.title }}</p>
                  <span class="rounded-full px-2 py-0.5 text-label-sm font-semibold" :class="item.badgeClass">{{ displayCount(item.count) }}</span>
                </div>
                <p class="mt-0.5 text-body-sm text-on-surface-variant">{{ item.description }}</p>
              </div>
            </div>
            <button
              v-if="item.route"
              type="button"
              class="shrink-0 rounded-lg bg-surface-container-lowest px-3 py-1.5 text-label-md font-medium text-on-surface shadow-sm transition-colors hover:bg-surface-container"
              @click="go(item.route)"
            >
              {{ item.actionLabel || 'Open' }}
            </button>
          </div>

          <div v-if="!attentionItems.length" class="flex min-h-48 flex-col items-center justify-center rounded-lg bg-surface-container-low/50 p-space-xl text-center">
            <span class="mb-space-sm flex h-12 w-12 items-center justify-center rounded-full bg-tertiary-fixed/40 text-tertiary">
              <span class="material-symbols-outlined text-[24px]">check_circle</span>
            </span>
            <p class="text-body-md font-medium text-on-surface">Nothing needs attention</p>
            <p class="mt-1 text-body-sm text-on-surface-variant">All tracked items are clear for now.</p>
          </div>
        </div>
      </section>
    </div>
  </section>
</template>

<script setup>
import { computed, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import MetricCard from '../components/ui/MetricCard.vue'
import { getDashboardChartsActivity, getDashboardSummary } from '../api/dashboard.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'
import {
  dateKeyFromValue,
  formatDate as formatConfiguredDate,
  formatDateTime as formatConfiguredDateTime,
  formatDay as formatConfiguredDay,
  formatMonth as formatConfiguredMonth,
} from '../utils/dateTime.js'
import { formatCurrency as formatConfiguredCurrency } from '../utils/format.js'

const router = useRouter()
const { hasPermission, hasAnyPermission } = useCurrentUser()

const canViewOperations = computed(() => hasAnyPermission([
  PERMISSIONS.DashboardFull,
  PERMISSIONS.DashboardReception,
  PERMISSIONS.DashboardOwn,
]))
const canViewFinancial = computed(() => hasAnyPermission([
  PERMISSIONS.DashboardFull,
  PERMISSIONS.DashboardFinancial,
]))
const canViewStock = computed(() => hasAnyPermission([
  PERMISSIONS.DashboardFull,
  PERMISSIONS.DashboardReception,
]))
const canViewPurchases = computed(() => hasAnyPermission([
  PERMISSIONS.DashboardFull,
  PERMISSIONS.DashboardFinancial,
]))

const periodOptions = [
  { value: 'today', label: 'Today' },
  { value: 'week', label: 'This Week' },
  { value: 'month', label: 'This Month' },
  { value: 'year', label: 'This Year' },
  { value: 'custom', label: 'Custom Range' },
]

const selectedPeriod = ref('month')
const customFrom = ref('')
const customTo = ref('')
const appliedCustomFrom = ref('')
const appliedCustomTo = ref('')

const loading = ref(false)
const hasLoadedOnce = ref(false)
const loadError = ref('')
const revenueError = ref('')
const activityError = ref('')

const summary = ref({
  totalRevenue: null,
  previousTotalRevenue: null,
  outstandingInvoicesAmount: null,
  outstandingInvoicesCount: null,
  activeRepairsCount: null,
  pendingApprovalsCount: null,
})

const ops = ref({
  awaitingApproval: null,
  acceptedAwaitingWork: null,
  inProgress: null,
  completed: null,
  vehiclesCheckedInToday: null,
  vehiclesAwaitingDelivery: null,
})
const opsNote = ref('')

const financial = ref({
  totalPaymentsReceived: null,
  outstandingCustomerInvoices: null,
  totalEmployeePayroll: null,
  remainingEmployeePayroll: null,
})
const financialNote = ref('')

const inventory = ref({
  lowStockParts: null,
  outOfStockParts: null,
  pendingPurchases: null,
})
const inventoryNote = ref('')

const revenueSeries = ref([])
const revenueRange = ref({ startDate: null, endDate: null })
const revenueRangeLabel = computed(() => {
  if (!revenueRange.value.startDate || !revenueRange.value.endDate) return ''
  return `${formatRevenueLabel(revenueRange.value.startDate)} - ${formatRevenueLabel(revenueRange.value.endDate)}`
})
const recentActivity = ref([])

const routes = computed(() => ({
  repairOrders: hasPermission(PERMISSIONS.RepairOrdersView),
  payments: hasPermission(PERMISSIONS.RepairOrderPaymentsView),
  parts: hasPermission(PERMISSIONS.PartsView),
  partsPurchases: hasPermission(PERMISSIONS.PartsPurchasesView),
  checkIns: hasPermission(PERMISSIONS.VehicleCheckInsView),
}))

const periodLabel = computed(() => {
  const found = periodOptions.find((option) => option.value === selectedPeriod.value)
  if (selectedPeriod.value === 'custom') {
    if (appliedCustomFrom.value && appliedCustomTo.value) return `${appliedCustomFrom.value} to ${appliedCustomTo.value}`
    return 'Custom range'
  }
  return found?.label || 'This Month'
})

const revenueSeriesTotal = computed(() => revenueSeries.value.reduce((sum, point) => sum + Number(point.amount || 0), 0))

const revenueChartRows = computed(() => {
  const points = revenueSeries.value
  if (selectedPeriod.value !== 'month' || points.length <= 15) return [points]

  return [points.slice(0, 15), points.slice(15)]
})

const revenueChangeLabel = computed(() => {
  const current = Number(summary.value.totalRevenue)
  const previous = Number(summary.value.previousTotalRevenue)
  if (!Number.isFinite(current) || !Number.isFinite(previous) || previous === 0) return '—'
  const delta = ((current - previous) / Math.abs(previous)) * 100
  const sign = delta > 0 ? '+' : ''
  return `${sign}${delta.toFixed(1)}%`
})

const revenueTone = computed(() => {
  const label = revenueChangeLabel.value
  if (label.startsWith('+')) return 'green'
  if (label.startsWith('-')) return 'slate'
  return 'blue'
})

const revenueDetail = computed(() => {
  if (summary.value.totalRevenue == null) return 'Revenue data is unavailable for this period'
  return `Customer payments received (${periodLabel.value.toLowerCase()})`
})

const outstandingDetail = computed(() => {
  const count = summary.value.outstandingInvoicesCount
  if (count == null) return 'Outstanding invoice data unavailable'
  return `${formatNumber(count)} unpaid invoice${Number(count) === 1 ? '' : 's'}`
})

const attentionItems = computed(() => {
  const items = []
  const push = (item) => {
    if (item.count == null) return
    items.push(item)
  }

  if (canViewOperations.value && hasPermission(PERMISSIONS.RepairOrdersView)) {
    push({
      key: 'approvals',
      title: 'Repair orders awaiting customer approval',
      description: 'Orders waiting for customer decision before work can continue.',
      count: ops.value.awaitingApproval,
      route: '/repair-orders',
      actionLabel: 'Review',
      icon: 'rule',
      iconClass: 'bg-primary-fixed/30 text-primary',
      badgeClass: Number(ops.value.awaitingApproval) > 0 ? 'bg-error-container text-on-error-container' : 'bg-surface-container text-on-surface-variant',
    })
  }
  if (canViewFinancial.value && hasPermission(PERMISSIONS.RepairOrderPaymentsView)) {
    push({
      key: 'unpaid-invoices',
      title: 'Unpaid customer invoices',
      description: 'Completed repairs with outstanding customer balance.',
      count: summary.value.outstandingInvoicesCount,
      route: '/payments',
      actionLabel: 'Open',
      icon: 'receipt_long',
      iconClass: 'bg-error-container/40 text-error',
      badgeClass: Number(summary.value.outstandingInvoicesCount) > 0 ? 'bg-error-container text-on-error-container' : 'bg-surface-container text-on-surface-variant',
    })
  }
  if (canViewOperations.value && hasPermission(PERMISSIONS.RepairOrdersView)) {
    push({
      key: 'awaiting-delivery',
      title: 'Vehicles ready for delivery',
      description: 'Completed repairs waiting for customer pickup/delivery.',
      count: ops.value.vehiclesAwaitingDelivery,
      route: '/repair-orders',
      actionLabel: 'Open',
      icon: 'local_shipping',
      iconClass: 'bg-tertiary-fixed/40 text-tertiary',
      badgeClass: Number(ops.value.vehiclesAwaitingDelivery) > 0 ? 'bg-primary-fixed/40 text-primary' : 'bg-surface-container text-on-surface-variant',
    })
  }

  return items
})

const attentionTotal = computed(() => attentionItems.value.reduce((sum, item) => sum + (Number(item.count) || 0), 0))

function errorMessage(error) {
  return error?.response?.data?.message
    || error?.response?.data?.Message
    || error?.response?.data?.title
    || error?.message
    || 'Unexpected error.'
}

function formatCurrency(value) {
  const amount = Number(value)
  if (!Number.isFinite(amount)) return '—'
  return formatConfiguredCurrency(amount)
}

function formatNumber(value) {
  const amount = Number(value)
  if (!Number.isFinite(amount)) return '—'
  return new Intl.NumberFormat('en-US').format(amount)
}

function formatDateTime(value) {
  return formatConfiguredDateTime(value)
}

function displayCount(value) {
  return value == null ? '—' : formatNumber(value)
}

function displayMoney(value) {
  return value == null ? '—' : formatCurrency(value)
}

function barHeight(amount) {
  const max = Math.max(...revenueSeries.value.map((point) => Number(point.amount || 0)), 0)
  if (!max) return '2px'
  const value = Number(amount || 0)
  if (value <= 0) return '2px'
  const pct = (value / max) * 100
  return `${Math.max(2, pct)}%`
}

function go(path) {
  if (!path) return
  router.push(path)
}

function selectPeriod(value) {
  selectedPeriod.value = value
  if (value !== 'custom') refresh()
}

function applyCustomRange() {
  if (!customFrom.value || !customTo.value) return
  appliedCustomFrom.value = customFrom.value
  appliedCustomTo.value = customTo.value
  refresh()
}

function summaryStatsParams() {
  const typeMap = { today: 'Today', week: 'ThisWeek', month: 'ThisMonth', year: 'ThisYear', custom: 'Custom' }
  const params = { Type: typeMap[selectedPeriod.value] || 'ThisMonth' }
  if (selectedPeriod.value === 'custom' && appliedCustomFrom.value && appliedCustomTo.value) {
    params.StartDate = appliedCustomFrom.value
    params.EndDate = appliedCustomTo.value
  }
  return params
}

function pick(obj, ...keys) {
  for (const key of keys) {
    if (obj && obj[key] !== undefined && obj[key] !== null) return obj[key]
  }
  return null
}

function normalizeDashboardSummary(payload) {
  const statistics = pick(payload, 'summaryStatistics', 'SummaryStatistics') || {}
  const repairOperations = pick(payload, 'repairOperationsStatistics', 'RepairOperationsStatistics') || {}
  const financialSummary = pick(payload, 'financialSummary', 'FinancialSummary') || {}
  const inventoryOverview = pick(payload, 'inventoryOverview', 'InventoryOverview') || {}
  const requiresAttention = pick(payload, 'requiresAttention', 'RequiresAttention') || {}

  return {
    summary: {
      totalRevenue: pick(statistics, 'totalRevenue', 'TotalRevenue'),
      previousTotalRevenue: null,
      outstandingInvoicesAmount: pick(statistics, 'totalOutstandingInvoices', 'TotalOutstandingInvoices'),
      outstandingInvoicesCount: pick(requiresAttention, 'unpaidCustomerInvoicesCount', 'UnpaidCustomerInvoicesCount'),
      activeRepairsCount: pick(statistics, 'totalActiveRepairs', 'TotalActiveRepairs'),
      pendingApprovalsCount: pick(statistics, 'pendingApprovals', 'PendingApprovals'),
    },
    operations: {
      awaitingApproval: pick(repairOperations, 'awaitingApprovalCount', 'AwaitingApprovalCount'),
      acceptedAwaitingWork: pick(repairOperations, 'acceptedAwaitingWorkCount', 'AcceptedAwaitingWorkCount'),
      inProgress: pick(repairOperations, 'inProgressCount', 'InProgressCount'),
      completed: pick(repairOperations, 'completedCount', 'CompletedCount'),
      vehiclesCheckedInToday: pick(repairOperations, 'vehiclesCheckedCount', 'VehiclesCheckedCount'),
      vehiclesAwaitingDelivery: pick(repairOperations, 'vehiclesAwaitingDeliveryCount', 'VehiclesAwaitingDeliveryCount'),
    },
    financial: {
      totalPaymentsReceived: pick(financialSummary, 'totalPaymentsReceived', 'TotalPaymentsReceived'),
      outstandingCustomerInvoices: pick(financialSummary, 'outstandingCustomerInvoices', 'OutstandingCustomerInvoices'),
      totalEmployeePayroll: pick(financialSummary, 'totalEmployeePayroll', 'TotalEmployeePayroll'),
      remainingEmployeePayroll: pick(financialSummary, 'remainingEmployeePayroll', 'RemainingEmployeePayroll'),
    },
    inventory: {
      lowStockParts: pick(inventoryOverview, 'lowStockPartsCount', 'LowStockPartsCount'),
      outOfStockParts: pick(inventoryOverview, 'outOfStockPartsCount', 'OutOfStockPartsCount'),
      pendingPurchases: pick(inventoryOverview, 'pendingPurchasesCount', 'PendingPurchasesCount'),
    },
  }
}

function normalizeRevenueSeries(payload, range = {}, period = '') {
  const list = Array.isArray(payload) ? payload : (payload?.data ?? payload?.Data ?? payload?.items ?? payload?.Items)
  if (!Array.isArray(list)) return []

  const points = list.map((item) => {
    const rawDate = pick(item, 'date', 'Date', 'label', 'Label', 'name', 'Name')
    const amount = Number(pick(item, 'revenue', 'Revenue', 'amount', 'Amount', 'total', 'Total', 'value', 'Value') ?? 0)
    return {
      key: toDateKey(rawDate),
      label: formatRevenueLabel(rawDate, period),
      amount,
    }
  }).filter((item) => item.label)

  if (period !== 'year') {
    const startKey = toDateKey(range.startDate)
    const endKey = toDateKey(range.endDate)

    if (startKey && !points.some((point) => point.key === startKey)) {
      points.unshift({ key: startKey, label: formatRevenueLabel(range.startDate, period), amount: 0 })
    }
    if (endKey && !points.some((point) => point.key === endKey)) {
      points.push({ key: endKey, label: formatRevenueLabel(range.endDate, period), amount: 0 })
    }
  }

  points.sort((a, b) => (a.key || '').localeCompare(b.key || ''))
  return points.map(({ label, amount }) => ({ label, amount }))
}

function toDateKey(value) {
  if (!value) return ''
  return dateKeyFromValue(value) || String(value)
}

function formatRevenueLabel(value, period = '') {
  if (!value) return ''
  if (period === 'year') {
    return formatConfiguredMonth(value)
  }
  if (period === 'month') {
    return formatConfiguredDay(value)
  }
  return formatConfiguredDate(value)
}

function normalizeActivity(payload) {
  const list = Array.isArray(payload) ? payload : (payload?.data ?? payload?.Data ?? payload?.items ?? payload?.Items)
  if (!Array.isArray(list)) return []
  return list.map((item, index) => {
    const rawType = pick(item, 'activityType', 'ActivityType', 'type', 'Type')
    const relatedEntityType = pick(item, 'relatedEntityType', 'RelatedEntityType')
    const relatedEntityId = pick(item, 'relatedEntityId', 'RelatedEntityId')
    return {
      id: pick(item, 'id', 'Id') ?? `${rawType ?? 'activity'}-${relatedEntityId ?? index}-${index}`,
      type: normalizeActivityType(rawType),
      description: String(pick(item, 'description', 'Description', 'message', 'Message') ?? ''),
      reference: pick(item, 'reference', 'Reference', 'referenceNumber', 'ReferenceNumber'),
      user: pick(item, 'user', 'User', 'userName', 'UserName', 'performedBy', 'PerformedBy'),
      occurredAt: pick(item, 'occurredAt', 'OccurredAt', 'createdAt', 'CreatedAt'),
      route: pick(item, 'route', 'Route', 'url', 'Url') ?? activityRoute(relatedEntityType, relatedEntityId),
    }
  }).filter((item) => item.description)
}

function normalizeActivityType(value) {
  const map = {
    0: 'vehicle-checked-in',
    1: 'repair-order-created',
    2: 'repair-order-accepted',
    3: 'vehicle-repair-started',
    4: 'vehicle-repair-completed',
    5: 'invoice-paid',
    6: 'parts-purchase-received',
    7: 'employee-payment-recorded',
    VehicleCheckedInForInspection: 'vehicle-checked-in',
    RepairOrderCreatedFromInspection: 'repair-order-created',
    CustomerApprovedRepairEstimate: 'repair-order-accepted',
    TechnicianStartedRepairWork: 'vehicle-repair-started',
    RepairCompleted: 'vehicle-repair-completed',
    CustomerInvoicePaidInFull: 'invoice-paid',
    PartsPurchaseReceivedIntoStock: 'parts-purchase-received',
    EmployeePayrollPaymentRecorded: 'employee-payment-recorded',
  }
  if (value === null || value === undefined) return 'info'
  return map[value] ?? map[String(value)] ?? String(value)
}

function canAccessRoute(path) {
  const permissions = {
    '/vehicle-check-ins': PERMISSIONS.VehicleCheckInsView,
    '/repair-orders': PERMISSIONS.RepairOrdersView,
    '/payments': PERMISSIONS.RepairOrderPaymentsView,
    '/parts/purchases': PERMISSIONS.PartsPurchasesView,
    '/payroll': PERMISSIONS.PayrollView,
  }
  const permission = permissions[path]
  return !permission || hasPermission(permission)
}

function activityRoute(relatedEntityType, relatedEntityId) {
  const type = String(relatedEntityType ?? '')
  const routes = {
    0: '/vehicle-check-ins',
    1: '/repair-orders',
    2: '/repair-orders',
    3: '/payments',
    4: '/parts/purchases',
    5: '/payroll',
    VehicleCheckIn: '/vehicle-check-ins',
    RepairOrder: '/repair-orders',
    VehicleRepair: '/repair-orders',
    RepairOrderInvoice: '/payments',
    PartsPurchase: '/parts/purchases',
    EmployeePayment: '/payroll',
  }
  const route = routes[relatedEntityType] ?? routes[type] ?? null
  return route && canAccessRoute(route) ? route : null
}

async function refresh() {
  if (selectedPeriod.value === 'custom' && (!appliedCustomFrom.value || !appliedCustomTo.value)) {
    loadError.value = 'Select and apply both dates for a custom range.'
    return
  }

  loading.value = true
  loadError.value = ''
  revenueError.value = ''
  activityError.value = ''

  const errors = []
  const params = summaryStatsParams()
  const [summaryRes, chartsActivityRes] = await Promise.allSettled([
    getDashboardSummary(params),
    getDashboardChartsActivity(params),
  ])

  if (summaryRes.status === 'fulfilled') {
    const dashboard = normalizeDashboardSummary(summaryRes.value)
    summary.value = dashboard.summary
    ops.value = dashboard.operations
    financial.value = dashboard.financial
    inventory.value = dashboard.inventory
    opsNote.value = ''
    financialNote.value = ''
    inventoryNote.value = ''
  } else {
    summary.value = {
      totalRevenue: null,
      previousTotalRevenue: null,
      outstandingInvoicesAmount: null,
      outstandingInvoicesCount: null,
      activeRepairsCount: null,
      pendingApprovalsCount: null,
    }
    ops.value = {
      awaitingApproval: null,
      acceptedAwaitingWork: null,
      inProgress: null,
      completed: null,
      vehiclesCheckedInToday: null,
      vehiclesAwaitingDelivery: null,
    }
    financial.value = {
      totalPaymentsReceived: null,
      outstandingCustomerInvoices: null,
      totalEmployeePayroll: null,
      remainingEmployeePayroll: null,
    }
    inventory.value = {
      lowStockParts: null,
      outOfStockParts: null,
      pendingPurchases: null,
    }
    opsNote.value = 'Dashboard summary endpoint unavailable.'
    financialNote.value = 'Dashboard summary endpoint unavailable.'
    inventoryNote.value = 'Dashboard summary endpoint unavailable.'
    errors.push(`Dashboard summary unavailable (${errorMessage(summaryRes.reason)}).`)
  }

  if (chartsActivityRes.status === 'fulfilled') {
    const payload = chartsActivityRes.value || {}
    const chart = pick(payload, 'revenueChart', 'RevenueChart') || {}
    revenueRange.value = {
      startDate: pick(chart, 'startDate', 'StartDate'),
      endDate: pick(chart, 'endDate', 'EndDate'),
    }
    revenueSeries.value = normalizeRevenueSeries(chart, revenueRange.value, selectedPeriod.value)
    recentActivity.value = normalizeActivity(pick(payload, 'recentActivities', 'RecentActivities') || [])
  } else {
    revenueSeries.value = []
    revenueRange.value = { startDate: null, endDate: null }
    recentActivity.value = []
    revenueError.value = `Dashboard chart unavailable (${errorMessage(chartsActivityRes.reason)}).`
    activityError.value = `Dashboard activity unavailable (${errorMessage(chartsActivityRes.reason)}).`
    errors.push(`Dashboard charts/activity unavailable (${errorMessage(chartsActivityRes.reason)}).`)
  }

  loadError.value = errors.join(' ')
  hasLoadedOnce.value = true
  loading.value = false
}

function activityIcon(type) {
  const map = {
    'vehicle-checked-in': 'login',
    'repair-order-created': 'assignment_add',
    'repair-order-accepted': 'assignment_turned_in',
    'vehicle-repair-started': 'manufacturing',
    'vehicle-repair-completed': 'task_alt',
    'invoice-paid': 'payments',
    'parts-purchase-received': 'inventory_2',
    'employee-payment-recorded': 'badge',
  }
  return map[type] || 'info'
}

function activityIconClass(type) {
  const map = {
    'vehicle-checked-in': 'bg-surface-container text-secondary',
    'repair-order-created': 'bg-primary-fixed/30 text-primary',
    'repair-order-accepted': 'bg-secondary-container text-on-secondary-fixed',
    'vehicle-repair-started': 'bg-primary-fixed/30 text-primary',
    'vehicle-repair-completed': 'bg-tertiary-fixed/40 text-tertiary',
    'invoice-paid': 'bg-tertiary-fixed/40 text-tertiary',
    'parts-purchase-received': 'bg-secondary-container text-on-secondary-fixed',
    'employee-payment-recorded': 'bg-primary-fixed/30 text-primary',
  }
  return map[type] || 'bg-surface-container text-secondary'
}

onMounted(refresh)
</script>

