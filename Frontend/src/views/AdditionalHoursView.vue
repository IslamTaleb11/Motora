<template>
  <section class="mx-auto w-full max-w-[1600px] px-space-md pb-space-2xl pt-space-lg sm:px-space-xl">
    <header class="mb-space-lg flex flex-col gap-space-md xl:flex-row xl:items-center xl:justify-between">
      <div>
        <nav class="mb-1 flex flex-wrap items-center gap-space-xs text-label-md text-on-surface-variant" aria-label="Breadcrumb">
          <span>Operations</span>
          <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
          <span class="font-semibold text-on-surface">Additional Hours</span>
        </nav>
        <div class="flex flex-wrap items-center gap-space-sm">
          <h1 class="text-2xl font-semibold tracking-tight text-on-surface sm:text-headline-lg">Additional Hours Management</h1>
        </div>
        <p class="mt-1 max-w-3xl text-body-md text-secondary">Monitor additional employee working hours, request history, and approval totals.</p>
      </div>
      <div class="flex flex-wrap items-center gap-space-sm">
        <button v-if="canCreate" class="inline-flex h-9 items-center gap-1.5 rounded-lg bg-primary-container px-space-md text-label-lg font-semibold text-on-primary shadow-sm transition-colors hover:bg-primary" type="button" @click="openCreateModal">
          <span class="material-symbols-outlined text-[18px]">add_circle</span>Create Request
        </button>
      </div>
    </header>

    <div class="mb-space-md flex items-start gap-space-sm rounded-lg border border-primary/10 bg-primary-fixed/30 px-space-md py-space-sm text-body-sm text-on-surface-variant" role="note">
      <span class="material-symbols-outlined mt-0.5 text-[18px] text-primary">info</span>
      <p>Requests are loaded from the backend. New requests are submitted as Pending.</p>
    </div>

    <section class="mb-space-lg grid grid-cols-1 gap-space-sm sm:grid-cols-2 lg:grid-cols-3 2xl:grid-cols-5" aria-label="Additional hours statistics">
      <article v-for="card in summaryCards" :key="card.label" class="flex min-h-28 flex-col justify-between rounded-xl border border-outline-variant/30 bg-surface-container-lowest p-space-md shadow-sm">
        <div class="flex items-start justify-between gap-space-sm">
          <p class="text-label-md font-semibold uppercase tracking-wide text-secondary">{{ card.label }}</p>
          <span class="flex h-8 w-8 shrink-0 items-center justify-center rounded-lg" :class="card.iconClass">
            <span class="material-symbols-outlined text-[18px]">{{ card.icon }}</span>
          </span>
        </div>
        <div class="mt-space-sm flex flex-wrap items-baseline gap-space-xs">
          <span class="text-headline-xl font-semibold tracking-tight" :class="card.valueClass">{{ card.value }}</span>
          <span v-if="card.suffix" class="text-label-lg font-semibold text-secondary">{{ card.suffix }}</span>
        </div>
        <span v-if="card.caption" class="mt-space-xs text-body-sm text-outline">{{ card.caption }}</span>
      </article>
    </section>

    <div v-if="statisticsError" class="mb-space-md flex flex-wrap items-center justify-between gap-space-sm rounded-lg border border-error/20 bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
      <span>{{ statisticsError }}</span>
      <button class="font-semibold underline" type="button" @click="loadStatistics">Retry metrics</button>
    </div>

    <section class="mb-space-lg flex flex-col gap-space-sm rounded-xl border border-outline-variant/30 bg-surface-container-lowest p-space-md shadow-sm lg:flex-row lg:items-center lg:justify-between">
      <div class="flex min-w-0 flex-1 flex-col gap-space-sm sm:flex-row sm:items-center">
        <label class="relative sm:w-56">
          <span class="sr-only">Choose request type</span>
          <select v-model="requestType" class="h-9 w-full appearance-none rounded-lg bg-surface-container-low px-3 pr-8 text-body-sm text-on-surface focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" aria-label="Choose request type">
            <option value="normal">Repair-order requests</option>
            <option value="amendment">Amendment requests</option>
          </select>
          <span class="material-symbols-outlined pointer-events-none absolute right-2 top-2 text-[18px] text-outline">expand_more</span>
        </label>
        <label class="relative min-w-0 flex-1 sm:min-w-[220px]">
          <span class="material-symbols-outlined pointer-events-none absolute left-3 top-2.5 text-[18px] text-outline">search</span>
          <input v-model="searchTerm" class="h-9 w-full rounded-lg bg-surface-container-low pl-9 pr-3 text-body-sm text-on-surface placeholder:text-outline focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" placeholder="Search employee, RO number, or service..." type="search" aria-label="Search additional hours requests" />
        </label>
        <label class="relative sm:w-52">
          <span class="sr-only">Filter by status</span>
          <select v-model="statusFilter" class="h-9 w-full appearance-none rounded-lg bg-surface-container-low px-3 pr-8 text-body-sm text-on-surface focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20">
            <option value="all">All statuses</option>
            <option value="pending">Pending review</option>
            <option value="approved">Approved</option>
            <option value="partial">Partially approved</option>
            <option value="rejected">Rejected</option>
          </select>
          <span class="material-symbols-outlined pointer-events-none absolute right-2 top-2 text-[18px] text-outline">expand_more</span>
        </label>
        <div class="flex flex-wrap items-center gap-1.5 rounded-lg bg-surface-container-low px-3 py-1 text-body-sm text-on-surface-variant">
          <span class="material-symbols-outlined text-[16px] text-outline">calendar_today</span>
          <label class="sr-only" for="additional-hours-date-from">From date</label>
          <input id="additional-hours-date-from" v-model="dateFrom" class="h-7 w-32 bg-transparent text-body-sm focus:outline-none" type="date" />
          <span class="text-outline">to</span>
          <label class="sr-only" for="additional-hours-date-to">To date</label>
          <input id="additional-hours-date-to" v-model="dateTo" class="h-7 w-32 bg-transparent text-body-sm focus:outline-none" type="date" />
        </div>
      </div>
      <div class="flex flex-wrap items-center justify-between gap-space-sm sm:justify-end">
        <button class="inline-flex h-8 items-center gap-1 rounded-lg px-space-sm text-label-md font-semibold text-secondary transition-colors hover:bg-surface-container-low hover:text-on-surface" type="button" @click="clearFilters">
          <span class="material-symbols-outlined text-[16px]">restart_alt</span>Clear filters
        </button>
        <span class="text-body-sm text-outline">
          Showing <strong class="font-semibold text-on-surface">{{ rangeStart }}-{{ rangeEnd }}</strong>
          of <strong class="font-semibold text-on-surface">{{ requestsTotalCount }}</strong> requests
        </span>
      </div>
    </section>

    <div v-if="requestsError" class="mb-space-md flex flex-wrap items-center justify-between gap-space-sm rounded-lg border border-error/20 bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
      <span>{{ requestsError }}</span>
      <button class="font-semibold underline" type="button" @click="loadRequests">Retry</button>
    </div>
    <section aria-label="Additional hours requests">
      <div class="overflow-hidden rounded-xl border border-outline-variant/30 bg-surface-container-lowest shadow-sm">
        <div v-if="requestsLoading" class="flex min-h-36 items-center justify-center gap-2 text-body-sm text-secondary" role="status">
          <span class="material-symbols-outlined animate-spin text-[20px]">progress_activity</span>Loading {{ requestType === 'amendment' ? 'amendment' : 'repair-order' }} additional hours requests
        </div>
        <template v-else>
        <ScrollableTable>
          <table class="w-full min-w-[980px] border-collapse text-left text-body-sm text-on-surface">
            <thead class="bg-surface-container-low text-label-sm uppercase tracking-wide text-secondary">
              <tr>
                <th class="px-space-md py-3 font-semibold">Employee</th>
                <th class="px-space-md py-3 font-semibold">Repair order / vehicle</th>
                <th class="px-space-md py-3 font-semibold">Service</th>
                <th class="px-3 py-3 text-right font-semibold">Allocated</th>
                <th class="px-3 py-3 text-right font-semibold">Actual duration</th>
                <th class="px-3 py-3 text-right font-semibold">Requested</th>
                <th class="px-3 py-3 text-right font-semibold">Approved</th>
                <th class="px-space-md py-3 font-semibold">Status</th>
                <th class="px-space-md py-3 text-right font-semibold">Action</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-outline-variant/25">
              <tr
                v-for="request in pageRequests"
                :key="request.id"
                class="transition-colors hover:bg-surface-container-low/70"
              >
                <td class="whitespace-nowrap px-space-md py-3">
                  <div class="flex items-center gap-space-sm">
                    <span class="flex h-8 w-8 shrink-0 items-center justify-center rounded-full bg-primary-fixed text-label-md font-bold text-on-primary-fixed-variant">{{ initials(request.employee) }}</span>
                    <span class="flex min-w-0 flex-col">
                      <span class="text-label-lg font-semibold text-on-surface">{{ request.employee }}</span>
                    </span>
                  </div>
                </td>
                <td class="whitespace-nowrap px-space-md py-3">
                  <span class="flex flex-col">
                    <span class="font-mono text-label-md font-semibold text-primary">{{ request.repairOrder }}</span>
                    <span class="max-w-40 truncate text-body-sm text-secondary">{{ request.vehicle }}</span>
                  </span>
                </td>
                <td class="px-space-md py-3">
                  <span class="flex max-w-48 flex-col">
                    <span class="truncate text-label-md font-semibold text-on-surface">{{ request.service }}</span>
                  </span>
                </td>
                <td class="whitespace-nowrap px-3 py-3 text-right font-mono tabular-nums text-secondary">{{ hours(request.allocated) }}</td>
                <td class="whitespace-nowrap px-3 py-3 text-right font-mono font-semibold tabular-nums">{{ actualDuration(request.actual) }}</td>
                <td class="whitespace-nowrap px-3 py-3 text-right font-mono font-semibold tabular-nums" :class="request.status === 'pending' ? 'text-primary' : 'text-secondary'">{{ hours(request.requested) }}</td>
                <td class="whitespace-nowrap px-3 py-3 text-right font-mono font-semibold tabular-nums" :class="request.approved > 0 ? 'text-tertiary' : 'text-outline'">{{ request.approved > 0 ? hours(request.approved) : '-' }}</td>
                <td class="whitespace-nowrap px-space-md py-3">
                  <span class="inline-flex items-center gap-1.5 rounded-full px-2 py-1 text-label-sm font-semibold" :class="statusClass(request.status)">
                    <span class="h-1.5 w-1.5 rounded-full bg-current" :class="{ 'animate-pulse': request.status === 'pending' }"></span>{{ statusLabel(request.status) }}
                  </span>
                </td>
                <td class="whitespace-nowrap px-space-md py-3 text-right">
                  <button
                    v-if="canReview && request.status === 'pending'"
                    class="h-8 rounded-md bg-primary-container px-3 text-label-sm font-semibold text-on-primary transition-colors hover:bg-primary"
                    type="button"
                    @click="openReviewModal(request)"
                  >
                    Review
                  </button>
                  <span v-else class="text-label-sm text-outline">—</span>
                </td>
              </tr>
              <tr v-if="!pageRequests.length">
                <td colspan="9" class="px-space-md py-space-2xl text-center text-body-sm text-secondary">No requests match these filters.</td>
              </tr>
            </tbody>
          </table>
        </ScrollableTable>

        <footer class="flex flex-col items-center justify-between gap-space-sm border-t border-outline-variant/30 px-space-md py-space-sm sm:flex-row">
          <label class="flex items-center gap-space-sm text-body-sm text-secondary">
            Rows per page
            <select v-model.number="pageSize" class="h-8 rounded-md bg-surface-container-low px-2 text-body-sm text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20">
              <option :value="5">5</option><option :value="10">10</option><option :value="20">20</option>
            </select>
          </label>
          <nav class="flex items-center gap-1" aria-label="Request table pagination">
            <button class="flex h-8 w-8 items-center justify-center rounded-lg text-secondary transition-colors hover:bg-surface-container-low disabled:cursor-not-allowed disabled:opacity-40" type="button" aria-label="First request page" :disabled="currentPage <= 1 || requestsLoading" @click="loadRequests(1)">
              <span class="material-symbols-outlined text-[18px]">first_page</span>
            </button>
            <button class="flex h-8 w-8 items-center justify-center rounded-lg text-secondary transition-colors hover:bg-surface-container-low disabled:cursor-not-allowed disabled:opacity-40" type="button" aria-label="Previous page" :disabled="currentPage <= 1 || requestsLoading" @click="loadRequests(currentPage - 1)">
              <span class="material-symbols-outlined text-[18px]">chevron_left</span>
            </button>
            <button class="flex h-8 min-w-8 items-center justify-center rounded-lg bg-primary-container px-2 text-label-md font-semibold text-on-primary" type="button" aria-current="page">{{ currentPage }} / {{ totalPages }}</button>
            <button class="flex h-8 w-8 items-center justify-center rounded-lg text-secondary transition-colors hover:bg-surface-container-low disabled:cursor-not-allowed disabled:opacity-40" type="button" aria-label="Next page" :disabled="currentPage >= totalPages || requestsLoading" @click="loadRequests(currentPage + 1)">
              <span class="material-symbols-outlined text-[18px]">chevron_right</span>
            </button>
            <button class="flex h-8 w-8 items-center justify-center rounded-lg text-secondary transition-colors hover:bg-surface-container-low disabled:cursor-not-allowed disabled:opacity-40" type="button" aria-label="Last request page" :disabled="currentPage >= totalPages || requestsLoading" @click="loadRequests(totalPages)">
              <span class="material-symbols-outlined text-[18px]">last_page</span>
            </button>
          </nav>
        </footer>
        </template>
      </div>
    </section>

    <div v-if="createModalOpen && canCreate" class="fixed inset-0 z-[100] flex items-center justify-center bg-on-surface/40 p-space-md backdrop-blur-sm" role="dialog" aria-modal="true" aria-labelledby="create-request-title" @click.self="closeCreateModal" @keydown.esc.stop.prevent="closeCreateModal">
      <form class="flex max-h-[94vh] w-full max-w-7xl flex-col overflow-hidden rounded-xl bg-surface-container-lowest shadow-2xl" @submit.prevent="submitCreateRequest">
        <header class="flex items-start justify-between gap-space-md border-b border-outline-variant/30 bg-surface-container-low px-space-lg py-space-md">
          <div>
            <h2 id="create-request-title" class="text-headline-md font-bold text-on-surface">Create additional hours request</h2>
            <p class="mt-0.5 text-body-sm text-secondary">Request an adjustment for repair-order or amendment service labor.</p>
          </div>
          <button class="flex h-8 w-8 shrink-0 items-center justify-center rounded-lg text-secondary transition-colors hover:bg-surface-container" type="button" aria-label="Close dialog" @click="closeCreateModal">
            <span class="material-symbols-outlined">close</span>
          </button>
        </header>

        <div class="flex-1 space-y-space-md overflow-y-auto p-space-md sm:p-space-lg">
          <section class="overflow-hidden rounded-xl border border-outline-variant/30 bg-surface-container-lowest" aria-label="Select repair order">
            <header class="flex flex-col gap-space-sm border-b border-outline-variant/30 bg-surface-container-low px-space-md py-space-sm sm:flex-row sm:items-center sm:justify-between">
              <div>
                <h3 class="text-label-lg font-semibold text-on-surface">Select repair order</h3>
                <p class="text-body-sm text-secondary">Choose an order from the repair-order list.</p>
              </div>
              <div class="flex flex-wrap items-center gap-space-xs">
                <label class="relative min-w-48 flex-1 sm:flex-none">
                  <span class="material-symbols-outlined pointer-events-none absolute left-2.5 top-2 text-[17px] text-outline">search</span>
                  <input v-model="modalOrderSearch" class="h-8 w-full rounded-lg bg-surface-container-low pl-8 pr-2 text-body-sm focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20 sm:w-56" type="search" placeholder="Search repair orders..." aria-label="Search repair orders" />
                </label>
                <label>
                  <span class="sr-only">Filter repair orders by status</span>
                  <select v-model="modalOrderStatus" class="h-8 rounded-lg bg-surface-container-low px-2 text-body-sm text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20" aria-label="Filter repair orders by status">
                    <option value="">All statuses</option>
                    <option v-for="status in repairOrderStatuses" :key="status" :value="status">{{ status }}</option>
                  </select>
                </label>
              </div>
            </header>

            <div class="flex flex-wrap items-center justify-between gap-space-xs px-space-md py-2 text-label-sm text-outline">
              <span>Showing <strong class="text-on-surface">{{ modalOrderRange.first }} - {{ modalOrderRange.last }}</strong> of <strong class="text-on-surface">{{ modalOrderTotal }}</strong></span>
              <span v-if="selectedOrder" class="font-semibold text-primary">Selected: {{ selectedOrder.number }}</span>
            </div>

            <div v-if="modalOrdersLoading" class="flex min-h-40 items-center justify-center gap-2 text-body-sm text-secondary" role="status">
              <span class="material-symbols-outlined animate-spin text-[20px]">progress_activity</span>Loading repair orders
            </div>
            <div v-else-if="modalOrdersError" class="flex min-h-40 flex-col items-center justify-center gap-space-sm px-space-md text-center" role="alert">
              <p class="text-body-sm text-error">{{ modalOrdersError }}</p>
              <button class="text-label-md font-semibold text-primary hover:underline" type="button" @click="loadModalRepairOrders(modalOrderPage)">Retry</button>
            </div>
            <ScrollableTable v-else>
              <table class="w-full min-w-[1120px] border-collapse text-left text-body-md">
                <thead class="h-10 bg-surface-container-low text-label-md font-semibold uppercase tracking-wider text-on-surface-variant">
                  <tr>
                    <th class="px-space-md">Order Number</th>
                    <th class="px-space-md">Vehicle</th>
                    <th class="px-space-md">Customer</th>
                    <th class="px-space-md">Inspection</th>
                    <th class="px-space-md">Parts</th>
                    <th class="px-space-md">Services</th>
                    <th class="px-space-md">Damage Images</th>
                    <th class="px-space-md text-right">Total Price</th>
                    <th class="px-space-md">Status</th>
                    <th class="px-space-md">Created At</th>
                    <th class="px-space-md text-right">Action</th>
                  </tr>
                </thead>
                <tbody class="divide-y divide-surface-container-high text-on-surface">
                  <tr
                    v-for="order in modalOrders"
                    :key="order.id"
                    class="h-14 cursor-pointer transition-colors hover:bg-surface-container-low"
                    :class="{ 'bg-primary-fixed/30': selectedOrderId === order.id }"
                    @click="selectModalOrder(order)"
                  >
                    <td class="whitespace-nowrap px-space-md">
                      <span class="font-mono text-label-lg font-semibold text-primary">{{ order.number }}</span>
                    </td>
                    <td class="px-space-md">
                      <div class="flex min-w-48 flex-col">
                        <span class="font-mono text-label-sm text-secondary">{{ order.plate || 'Plate unavailable' }}</span>
                        <span class="whitespace-nowrap text-label-lg font-medium">{{ order.vehicle }}</span>
                      </div>
                    </td>
                    <td class="px-space-md">
                      <div class="flex min-w-40 flex-col">
                        <span class="whitespace-nowrap text-label-lg font-medium">{{ order.customer }}</span>
                        <span class="whitespace-nowrap text-label-sm text-secondary">{{ order.phone || 'Phone unavailable' }}</span>
                      </div>
                    </td>
                    <td class="px-space-md">
                      <span class="inline-flex items-center gap-1.5 whitespace-nowrap text-label-md text-on-surface-variant">
                        <span class="material-symbols-outlined text-[16px]" :class="order.inspectionLinked ? 'text-tertiary' : 'text-outline'">{{ order.inspectionLinked ? 'fact_check' : 'link_off' }}</span>
                        {{ order.inspection }}
                      </span>
                    </td>
                    <td class="whitespace-nowrap px-space-md text-label-md text-on-surface-variant">{{ order.parts }} {{ order.parts === 1 ? 'part' : 'parts' }}</td>
                    <td class="whitespace-nowrap px-space-md text-label-md text-on-surface-variant">{{ order.services }} {{ order.services === 1 ? 'service' : 'services' }}</td>
                    <td class="whitespace-nowrap px-space-md text-label-md text-on-surface-variant">{{ order.damageImages }} {{ order.damageImages === 1 ? 'image' : 'images' }}</td>
                    <td class="whitespace-nowrap px-space-md text-right font-mono text-label-lg font-medium">{{ order.total }}</td>
                    <td class="px-space-md">
                      <span class="inline-flex whitespace-nowrap rounded-full px-2 py-1 text-label-sm font-semibold" :class="repairOrderStatusClass(order.status)">{{ order.status }}</span>
                    </td>
                    <td class="whitespace-nowrap px-space-md text-label-md text-on-surface-variant">{{ order.createdAt }}</td>
                    <td class="px-space-md text-right">
                      <button class="h-8 min-w-16 rounded-lg px-2 text-label-sm font-semibold transition-colors" :class="selectedOrderId === order.id ? 'bg-primary-container text-on-primary' : 'bg-surface-container-low text-on-surface-variant hover:bg-surface-container-high'" type="button" @click.stop="selectModalOrder(order)">
                        {{ selectedOrderId === order.id ? 'Selected' : 'Select' }}
                      </button>
                    </td>
                  </tr>
                  <tr v-if="!modalOrders.length">
                    <td colspan="11" class="px-space-md py-space-xl text-center text-body-sm text-secondary">No repair orders match these filters.</td>
                  </tr>
                </tbody>
              </table>
            </ScrollableTable>

            <footer class="flex flex-col items-center justify-between gap-space-sm border-t border-outline-variant/30 px-space-md py-space-sm sm:flex-row">
              <label class="flex items-center gap-space-sm text-body-sm text-secondary">
                Rows per page
                <select v-model.number="modalOrderPageSize" class="h-8 rounded-md bg-surface-container-low px-2 text-body-sm text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20">
                  <option :value="5">5</option><option :value="8">8</option><option :value="20">20</option>
                </select>
              </label>
              <nav class="flex items-center gap-1" aria-label="Repair order table pagination">
                <button class="flex h-8 w-8 items-center justify-center rounded-lg text-secondary transition-colors hover:bg-surface-container-low disabled:cursor-not-allowed disabled:opacity-40" type="button" aria-label="First repair order page" :disabled="modalOrderPage <= 1 || modalOrdersLoading" @click="loadModalRepairOrders(1)">
                  <span class="material-symbols-outlined text-[18px]">first_page</span>
                </button>
                <button class="flex h-8 w-8 items-center justify-center rounded-lg text-secondary transition-colors hover:bg-surface-container-low disabled:cursor-not-allowed disabled:opacity-40" type="button" aria-label="Previous repair order page" :disabled="modalOrderPage <= 1 || modalOrdersLoading" @click="loadModalRepairOrders(modalOrderPage - 1)">
                  <span class="material-symbols-outlined text-[18px]">chevron_left</span>
                </button>
                <span class="flex h-8 min-w-8 items-center justify-center rounded-lg bg-primary-container px-2 text-label-md font-semibold text-on-primary">{{ modalOrderPage }} / {{ modalOrderPages }}</span>
                <button class="flex h-8 w-8 items-center justify-center rounded-lg text-secondary transition-colors hover:bg-surface-container-low disabled:cursor-not-allowed disabled:opacity-40" type="button" aria-label="Next repair order page" :disabled="modalOrderPage >= modalOrderPages || modalOrdersLoading" @click="loadModalRepairOrders(modalOrderPage + 1)">
                  <span class="material-symbols-outlined text-[18px]">chevron_right</span>
                </button>
                <button class="flex h-8 w-8 items-center justify-center rounded-lg text-secondary transition-colors hover:bg-surface-container-low disabled:cursor-not-allowed disabled:opacity-40" type="button" aria-label="Last repair order page" :disabled="modalOrderPage >= modalOrderPages || modalOrdersLoading" @click="loadModalRepairOrders(modalOrderPages)">
                  <span class="material-symbols-outlined text-[18px]">last_page</span>
                </button>
              </nav>
            </footer>
          </section>

          <div v-if="selectedOrder" class="grid grid-cols-1 gap-space-sm rounded-lg bg-surface-container-low p-space-sm text-body-sm sm:grid-cols-3">
            <div><span class="block text-label-sm text-outline">Selected repair order</span><strong class="font-mono text-primary">{{ selectedOrder.number }}</strong></div>
            <div><span class="block text-label-sm text-outline">Customer</span><strong class="text-on-surface">{{ selectedOrder.customer }}</strong></div>
            <div><span class="block text-label-sm text-outline">Vehicle</span><strong class="text-on-surface">{{ selectedOrder.vehicle }}</strong></div>
            <label class="space-y-1 text-label-sm font-semibold text-on-surface sm:col-span-3">
              Service item on selected order or amendment
              <select v-model="modalServiceId" class="h-9 w-full rounded-lg bg-surface-container-lowest px-3 text-body-sm font-normal focus:outline-none focus:ring-2 focus:ring-primary/20" :disabled="modalServicesLoading || !hasModalServices">
                <option value="" disabled>{{ modalServicesLoading ? 'Loading services...' : 'Select a service' }}</option>
                <optgroup v-if="modalServices.length" label="Repair-order services">
                  <option v-for="service in modalServices" :key="service.id" :value="service.id">
                    {{ service.name }}{{ service.standardLaborHours == null ? '' : ` - ${hours(service.standardLaborHours)} standard` }}
                  </option>
                </optgroup>
                <optgroup v-for="amendment in modalAmendments" :key="amendment.id" :label="`Amendment #${amendment.id} - ${amendment.reason}`">
                  <option v-for="service in amendment.services" :key="service.id" :value="service.id">
                    {{ service.name }}{{ service.standardLaborHours == null ? '' : ` - ${hours(service.standardLaborHours)} standard` }}
                  </option>
                </optgroup>
              </select>
              <span v-if="modalServicesLoading" class="flex items-center gap-1 text-label-sm font-normal text-secondary" role="status">
                <span class="material-symbols-outlined animate-spin text-[14px]">progress_activity</span>Loading services and accepted amendments
              </span>
              <span v-else-if="modalServicesError" class="flex flex-wrap items-center gap-2 text-label-sm font-normal text-error" role="alert">
                {{ modalServicesError }}
                <button class="font-semibold underline" type="button" @click="loadModalServices(selectedOrder)">Retry</button>
              </span>
              <span v-if="modalAmendmentsError" class="flex flex-wrap items-center gap-2 text-label-sm font-normal text-error" role="alert">
                {{ modalAmendmentsError }}
                <button class="font-semibold underline" type="button" @click="loadModalServices(selectedOrder)">Retry amendments</button>
              </span>
              <span v-if="!modalServicesLoading && !modalServicesError && !modalAmendmentsError && !hasModalServices" class="text-label-sm font-normal text-secondary">No services were returned for this repair order or its accepted amendments.</span>
            </label>
          </div>
          <div v-else class="rounded-lg bg-surface-container-low p-space-sm text-body-sm text-secondary">
            Select a repair order from the table to continue.
          </div>

          <section v-if="selectedService" class="space-y-space-sm rounded-xl border border-outline-variant/30 bg-surface-container-lowest p-space-md">
            <header class="flex flex-wrap items-start justify-between gap-space-sm">
              <div>
                <h3 class="text-label-lg font-semibold text-on-surface">{{ selectedService.name }}</h3>
                <p class="mt-0.5 text-body-sm text-secondary">
                  {{ selectedService.isAmendment ? `Amendment #${selectedService.amendmentId} · ${selectedService.amendmentReason}` : 'Repair-order service' }}
                  · Service employee and work-time details
                </p>
              </div>
              <span class="rounded-full bg-primary-fixed px-2.5 py-1 text-label-sm font-semibold text-on-primary-fixed-variant">
                Standard Labor: {{ selectedService.standardLaborHours == null ? 'Not configured' : hours(selectedService.standardLaborHours) }}
              </span>
            </header>

            <div class="grid grid-cols-2 gap-space-xs sm:grid-cols-3">
              <div class="rounded-lg bg-surface-container-low p-space-sm">
                <span class="block text-label-sm text-outline">Assigned employees</span>
                <strong class="text-label-lg text-on-surface">{{ selectedService.employees.length }}</strong>
              </div>
              <div class="rounded-lg bg-surface-container-low p-space-sm">
                <span class="block text-label-sm text-outline">Total allocated</span>
                <strong class="font-mono text-label-lg text-on-surface">{{ hours(totalAllocatedHours(selectedService)) }}</strong>
              </div>
              <div class="col-span-2 rounded-lg bg-surface-container-low p-space-sm sm:col-span-1">
                <span class="block text-label-sm text-outline">
                  {{ remainingServiceHours(selectedService) == null ? 'Standard hours remaining' : remainingServiceHours(selectedService) < 0 ? 'Hours over standard' : 'Remaining standard hours' }}
                </span>
                <strong class="font-mono text-label-lg" :class="remainingServiceHours(selectedService) == null ? 'text-secondary' : remainingServiceHours(selectedService) < 0 ? 'text-error' : 'text-tertiary'">
                  {{ remainingServiceHours(selectedService) == null ? 'Not configured' : hours(Math.abs(remainingServiceHours(selectedService))) }}
                </strong>
              </div>
            </div>

            <div v-if="selectedService.employees.length" class="space-y-space-xs">
              <h4 class="text-label-md font-semibold text-on-surface">Select an employee work session</h4>
              <p class="text-body-sm text-secondary">Only completed work sessions can be selected.</p>
              <article v-for="employee in selectedService.employees" :key="employee.id" class="rounded-lg border border-outline-variant/25 bg-surface-container-lowest p-space-sm" :class="{ 'border-primary bg-primary-fixed/20': selectedEmployeeId === employee.id, 'opacity-60': !isCompletedWorkSession(employee) }">
                <header class="flex flex-wrap items-center justify-between gap-space-xs">
                  <div class="flex min-w-0 items-center gap-space-sm">
                    <label class="flex shrink-0 cursor-pointer items-center gap-1.5 text-label-sm font-semibold text-primary">
                      <input v-model="selectedEmployeeId" class="h-4 w-4 accent-primary disabled:cursor-not-allowed" type="radio" name="employee-work-session" :value="employee.id" :disabled="!isCompletedWorkSession(employee)" :aria-label="`Select work session for ${employee.employeeName}`" />
                      <span>{{ !isCompletedWorkSession(employee) ? 'Incomplete' : selectedEmployeeId === employee.id ? 'Selected' : 'Select' }}</span>
                    </label>
                    <span class="flex h-8 w-8 shrink-0 items-center justify-center rounded-full bg-primary-fixed text-label-sm font-bold text-on-primary-fixed-variant">{{ initials(employee.employeeName) }}</span>
                    <div class="min-w-0">
                      <strong class="block truncate text-label-md text-on-surface">{{ employee.employeeName }}</strong>
                      <span class="text-label-sm text-outline">Assignment ID: {{ employee.id }}</span>
                    </div>
                    <span class="rounded-full px-2 py-0.5 text-label-sm font-semibold" :class="compensationBadgeClass(employee.compensationType)">
                      {{ compensationTypeLabel(employee.compensationType) }}
                    </span>
                  </div>
                  <span class="inline-flex items-center gap-1.5 rounded-full px-2 py-1 text-label-sm font-semibold" :class="workStatusClass(employee.workingStatus)">
                    <span class="h-1.5 w-1.5 rounded-full bg-current"></span>{{ workStatusLabel(employee.workingStatus) }}
                  </span>
                </header>
                <dl class="mt-space-sm grid grid-cols-2 gap-space-sm border-t border-outline-variant/20 pt-space-sm sm:grid-cols-4">
                  <div>
                    <dt class="text-label-sm text-outline">Compensation rate</dt>
                    <dd class="text-body-sm font-semibold text-on-surface">{{ employee.compensationRate == null ? 'Not configured' : money(employee.compensationRate) }}</dd>
                  </div>
                  <div>
                    <dt class="text-label-sm text-outline">Allocated hours</dt>
                    <dd class="font-mono text-body-sm font-semibold text-on-surface">{{ hours(employee.allocatedHours) }}</dd>
                  </div>
                  <div class="col-span-2 sm:col-span-2">
                    <dt class="text-label-sm text-outline">Working duration</dt>
                    <dd class="font-mono text-body-sm font-semibold text-on-surface">{{ formatWorkingDuration(employee.workingDuration) }}</dd>
                  </div>
                </dl>
              </article>
            </div>
            <div v-else class="rounded-lg bg-surface-container-low p-space-md text-center text-body-sm text-secondary">
              No employees are assigned to this service.
            </div>
          </section>

          <div v-if="selectedEmployee" class="flex flex-wrap items-center justify-between gap-space-sm rounded-lg bg-primary-fixed/40 px-space-md py-space-sm text-body-sm text-on-primary-fixed-variant" role="status">
            <span class="font-semibold">Selected work session: {{ selectedEmployee.employeeName }}</span>
            <span>{{ workStatusLabel(selectedEmployee.workingStatus) }} - {{ formatWorkingDuration(selectedEmployee.workingDuration) }}</span>
          </div>
          <p v-if="selectedEmployee && shouldShowAdditionalHoursNote(selectedEmployee)" class="flex items-start gap-1.5 text-label-sm font-medium text-error" role="note">
            <span class="material-symbols-outlined text-[16px]">warning</span>
            Work session duration must exceed the allocated hours to request additional hours.
          </p>

          <div class="grid grid-cols-1 gap-space-md sm:grid-cols-2">
            <label class="space-y-1 text-label-sm font-semibold text-on-surface" for="requested-hours">
              Requested additional hours <span class="text-error">*</span>
              <span class="relative block max-w-xs">
                <input id="requested-hours" v-model.number="createHours" class="h-9 w-full rounded-lg bg-surface-container-low px-3 pr-12 font-mono text-body-sm focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" type="number" min="0.01" step="0.01" required />
                <span class="pointer-events-none absolute right-3 top-2.5 font-mono text-label-sm text-outline">H</span>
              </span>
              <span class="block text-label-sm font-normal text-outline">The backend validates this request against the employee's completed work session.</span>
            </label>
            <label class="space-y-1 text-label-sm font-semibold text-on-surface" for="request-reason">
              Reason <span class="text-error">*</span>
              <select id="request-reason" v-model="createReason" class="h-9 w-full rounded-lg bg-surface-container-low px-3 text-body-sm font-normal focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" required>
                <option value="" disabled>Select a reason</option>
                <option v-for="reason in additionalHourReasons" :key="reason.value" :value="reason.value">{{ reason.label }}</option>
              </select>
            </label>
          </div>

          <div class="flex items-start gap-space-sm rounded-lg bg-surface-container-low p-space-sm text-body-sm leading-relaxed text-secondary">
            <span class="material-symbols-outlined mt-0.5 shrink-0 text-[18px] text-primary">info</span>
            <p><strong class="text-on-surface">Rule:</strong> New requests are submitted as Pending for manager review. Submitting does not alter the employee's work-session records.</p>
          </div>
        </div>

        <footer class="flex justify-end gap-space-sm border-t border-outline-variant/30 bg-surface-container-low px-space-md py-space-md sm:px-space-lg">
          <button class="h-9 rounded-lg px-space-md text-label-lg text-on-surface transition-colors hover:bg-surface-container disabled:cursor-not-allowed disabled:opacity-50" type="button" :disabled="isSubmitting" @click="closeCreateModal">Cancel</button>
          <button class="inline-flex h-9 items-center gap-1.5 rounded-lg bg-primary-container px-space-lg text-label-lg font-semibold text-on-primary transition-colors hover:bg-primary disabled:cursor-not-allowed disabled:opacity-50" type="submit" :disabled="isSubmitting">
            <span v-if="isSubmitting" class="material-symbols-outlined animate-spin text-[18px]">progress_activity</span>{{ isSubmitting ? 'Submitting...' : 'Create Request' }}
          </button>
        </footer>
      </form>
    </div>

    <div
      v-if="reviewModalOpen && reviewRequest && canReview"
      class="fixed inset-0 z-[110] flex items-center justify-center bg-on-surface/50 p-space-sm backdrop-blur-sm sm:p-space-md"
      role="dialog"
      aria-modal="true"
      aria-labelledby="review-request-title"
      aria-describedby="review-request-description"
      @click.self="closeReviewModal"
      @keydown.esc.stop.prevent="closeReviewModal"
    >
      <form class="flex max-h-[96vh] w-full max-w-5xl flex-col overflow-hidden rounded-2xl border border-outline-variant/30 bg-surface-container-lowest shadow-2xl" @submit.prevent="confirmReview">
        <header class="flex items-start justify-between gap-space-md border-b border-outline-variant/30 bg-surface-container-low px-space-md py-space-md sm:px-space-xl">
          <div class="min-w-0">
            <div class="mb-1.5 flex flex-wrap items-center gap-space-sm">
              <span class="flex h-9 w-9 items-center justify-center rounded-xl bg-primary-fixed text-primary">
                <span class="material-symbols-outlined">fact_check</span>
              </span>
              <h2 id="review-request-title" class="text-headline-sm font-bold text-on-surface sm:text-headline-md">Review Additional Hours Request</h2>
              <span class="inline-flex items-center gap-1.5 rounded-full bg-secondary-fixed px-2.5 py-1 text-label-sm font-semibold text-on-secondary-fixed-variant">
                <span class="h-1.5 w-1.5 rounded-full bg-current"></span>Pending Approval
              </span>
            </div>
            <p id="review-request-description" class="max-w-3xl text-body-sm text-secondary">Review the technician's request and decide how much additional time should be credited.</p>
          </div>
          <button class="flex h-8 w-8 shrink-0 items-center justify-center rounded-lg text-secondary transition-colors hover:bg-surface-container-high" type="button" aria-label="Close review modal" @click="closeReviewModal">
            <span class="material-symbols-outlined">close</span>
          </button>
        </header>

        <div class="flex-1 space-y-space-md overflow-y-auto p-space-md sm:space-y-space-lg sm:p-space-xl">
          <div class="flex items-start gap-2 rounded-lg border border-primary/10 bg-primary-fixed/25 px-space-md py-space-sm text-label-sm text-on-primary-fixed-variant" role="note">
            <span class="material-symbols-outlined mt-0.5 text-[16px]">info</span>
            <p>Review decisions are saved to the request.</p>
          </div>

          <section class="rounded-xl border border-outline-variant/30 bg-surface-container-lowest p-space-md" aria-labelledby="review-work-info-title">
            <div class="mb-space-sm flex items-center gap-2">
              <span class="material-symbols-outlined text-[18px] text-primary">badge</span>
              <h3 id="review-work-info-title" class="text-label-lg font-semibold text-on-surface">Employee &amp; work information</h3>
            </div>
            <div class="grid grid-cols-1 gap-space-sm sm:grid-cols-2 lg:grid-cols-4">
              <div class="flex items-center gap-space-sm rounded-lg bg-surface-container-low p-space-sm sm:col-span-2">
                <span class="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-primary text-label-md font-bold text-on-primary">{{ initials(reviewRequest.employee) }}</span>
                <div class="min-w-0">
                  <p class="truncate text-label-lg font-semibold text-on-surface">{{ reviewRequest.employee }}</p>
                  <p class="text-label-sm text-secondary">Technician</p>
                </div>
              </div>
              <div class="rounded-lg bg-surface-container-low p-space-sm">
                <p class="text-label-sm font-medium text-secondary">Repair order</p>
                <p class="mt-1 truncate font-mono text-label-md font-semibold text-primary">{{ reviewRequest.repairOrder }}</p>
              </div>
              <div class="rounded-lg bg-surface-container-low p-space-sm">
                <p class="text-label-sm font-medium text-secondary">Service</p>
                <p class="mt-1 truncate text-label-md font-semibold text-on-surface">{{ reviewRequest.service }}</p>
              </div>
              <div class="rounded-lg bg-surface-container-low p-space-sm sm:col-span-2">
                <p class="text-label-sm font-medium text-secondary">Submitted</p>
                <p class="mt-1 text-label-md font-semibold text-on-surface">{{ reviewRequest.submittedAt }}</p>
              </div>
              <div class="rounded-lg bg-surface-container-low p-space-sm">
                <p class="text-label-sm font-medium text-secondary">Allocated</p>
                <p class="mt-1 font-mono text-label-md font-semibold text-on-surface">{{ hours(reviewRequest.allocated) }}</p>
              </div>
              <div class="rounded-lg bg-surface-container-low p-space-sm">
                <p class="text-label-sm font-medium text-secondary">Actual worked</p>
                <p class="mt-1 font-mono text-label-md font-semibold text-on-surface">{{ actualDuration(reviewRequest.actual) }}</p>
              </div>
            </div>
          </section>

          <section class="rounded-xl border border-primary/20 bg-primary-fixed/20 p-space-md sm:p-space-lg" aria-labelledby="review-request-details-title">
            <div class="grid grid-cols-1 gap-space-md md:grid-cols-[minmax(0,0.8fr)_minmax(0,1.2fr)] md:items-center">
              <div>
                <h3 id="review-request-details-title" class="text-label-sm font-semibold uppercase tracking-wide text-on-primary-fixed-variant">Requested additional hours</h3>
                <p class="mt-1 font-mono text-headline-xl font-bold tracking-tight text-primary">{{ hours(reviewRequest.requested) }}</p>
                <span class="mt-2 inline-flex rounded-full bg-surface-container-lowest/80 px-2.5 py-1 text-label-sm font-semibold text-on-primary-fixed-variant">{{ reviewRequest.reasonLabel }}</span>
              </div>
              <div class="rounded-lg bg-surface-container-lowest/80 p-space-md">
                <h4 class="text-label-sm font-semibold uppercase tracking-wide text-secondary">Technician explanation</h4>
                <p class="mt-1.5 text-body-sm leading-relaxed text-on-surface-variant">{{ reviewRequest.explanation }}</p>
              </div>
            </div>
          </section>

          <section class="space-y-space-sm" aria-labelledby="manager-decision-title">
            <div>
              <h3 id="manager-decision-title" class="text-label-lg font-semibold text-on-surface">Manager decision</h3>
              <p class="text-body-sm text-secondary">Choose an outcome for this request.</p>
            </div>
            <div class="grid grid-cols-1 gap-space-sm md:grid-cols-3">
              <label class="flex cursor-pointer items-start gap-space-sm rounded-xl border p-space-md transition-colors" :class="reviewDecision === 'full' ? 'border-tertiary/50 bg-tertiary-fixed/40 ring-1 ring-tertiary/20' : 'border-outline-variant/40 bg-surface-container-lowest hover:bg-surface-container-low'">
                <input v-model="reviewDecision" class="mt-0.5 h-4 w-4 accent-tertiary" type="radio" name="review-decision" value="full" />
                <span>
                  <span class="flex items-center gap-1.5 text-label-md font-semibold text-on-surface"><span class="material-symbols-outlined text-[18px] text-tertiary">check_circle</span>Full approval</span>
                  <span class="mt-1 block text-body-sm text-secondary">Approve all {{ hours(reviewRequest.requested) }} requested.</span>
                </span>
              </label>
              <label class="flex cursor-pointer items-start gap-space-sm rounded-xl border p-space-md transition-colors" :class="reviewDecision === 'partial' ? 'border-primary/50 bg-primary-fixed/30 ring-1 ring-primary/20' : 'border-outline-variant/40 bg-surface-container-lowest hover:bg-surface-container-low'">
                <input v-model="reviewDecision" class="mt-0.5 h-4 w-4 accent-primary" type="radio" name="review-decision" value="partial" />
                <span>
                  <span class="flex items-center gap-1.5 text-label-md font-semibold text-on-surface"><span class="material-symbols-outlined text-[18px] text-primary">tune</span>Partial approval</span>
                  <span class="mt-1 block text-body-sm text-secondary">Set a reduced approved amount.</span>
                </span>
              </label>
              <label class="flex cursor-pointer items-start gap-space-sm rounded-xl border p-space-md transition-colors" :class="reviewDecision === 'reject' ? 'border-error/40 bg-error-container/40 ring-1 ring-error/15' : 'border-outline-variant/40 bg-surface-container-lowest hover:bg-surface-container-low'">
                <input v-model="reviewDecision" class="mt-0.5 h-4 w-4 accent-error" type="radio" name="review-decision" value="reject" />
                <span>
                  <span class="flex items-center gap-1.5 text-label-md font-semibold text-on-surface"><span class="material-symbols-outlined text-[18px] text-error">cancel</span>Reject request</span>
                  <span class="mt-1 block text-body-sm text-secondary">Approve no additional hours.</span>
                </span>
              </label>
            </div>

            <div v-if="reviewDecision === 'partial'" class="grid grid-cols-1 gap-space-sm rounded-xl border border-primary/15 bg-surface-container-low p-space-md sm:grid-cols-2">
              <div class="rounded-lg bg-surface-container-lowest p-space-sm">
                <p class="text-label-sm font-medium text-secondary">Requested hours</p>
                <p class="mt-1 font-mono text-headline-sm font-bold text-on-surface">{{ hours(reviewRequest.requested) }}</p>
              </div>
              <label class="rounded-lg bg-surface-container-lowest p-space-sm text-label-sm font-medium text-on-surface" for="partial-approved-hours">
                Approved hours
                <span class="relative mt-1 block">
                  <input id="partial-approved-hours" v-model="partialApprovedHours" class="h-10 w-full rounded-lg bg-surface-container-low px-3 pr-14 font-mono text-headline-sm font-bold text-primary focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" type="number" step="any" />
                  <span class="pointer-events-none absolute right-3 top-3 text-label-sm text-secondary">H</span>
                </span>
                <span class="mt-1 block font-normal text-secondary">The server will validate this amount when submitted.</span>
              </label>
            </div>
            <label v-if="reviewDecision !== 'reject'" class="block space-y-1.5 text-label-sm font-semibold text-on-surface" for="manager-review-notes">
              Manager notes <span class="font-normal text-secondary">(optional)</span>
              <textarea id="manager-review-notes" v-model="managerReviewNotes" maxlength="500" class="min-h-20 w-full resize-y rounded-lg bg-surface-container-low px-space-md py-space-sm text-body-sm font-normal text-on-surface placeholder:text-outline focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" placeholder="Add context for the approval record..."></textarea>
            </label>
            <label v-else class="block space-y-1.5 text-label-sm font-semibold text-on-surface" for="rejection-reason">
              Rejection reason <span class="text-error">*</span>
              <textarea id="rejection-reason" v-model="rejectionReason" maxlength="500" class="min-h-20 w-full resize-y rounded-lg bg-surface-container-low px-space-md py-space-sm text-body-sm font-normal text-on-surface placeholder:text-outline focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-error/20" placeholder="Explain why this request is being rejected..."></textarea>
            </label>

            <p v-if="reviewValidationError" class="text-body-sm font-medium text-error" role="alert">{{ reviewValidationError }}</p>
          </section>

          <section class="rounded-xl border border-outline-variant/30 bg-surface-container-low p-space-md" aria-labelledby="review-summary-title">
            <div class="mb-space-sm flex items-center gap-2">
              <span class="material-symbols-outlined text-[18px] text-primary">summarize</span>
              <h3 id="review-summary-title" class="text-label-lg font-semibold text-on-surface">Decision summary</h3>
            </div>
            <dl class="grid grid-cols-2 gap-space-sm lg:grid-cols-5">
              <div class="rounded-lg bg-surface-container-lowest p-space-sm">
                <dt class="text-label-sm text-secondary">Decision</dt>
                <dd class="mt-1 text-label-md font-semibold text-on-surface">{{ reviewDecisionLabel }}</dd>
              </div>
              <div class="rounded-lg bg-surface-container-lowest p-space-sm">
                <dt class="text-label-sm text-secondary">Requested</dt>
                <dd class="mt-1 font-mono text-label-md font-semibold text-on-surface">{{ hours(reviewRequest.requested) }}</dd>
              </div>
              <div class="rounded-lg bg-surface-container-lowest p-space-sm">
                <dt class="text-label-sm text-secondary">Approved</dt>
                <dd class="mt-1 font-mono text-label-md font-semibold text-tertiary">{{ hours(reviewApprovedHours) }}</dd>
              </div>
              <div class="rounded-lg bg-surface-container-lowest p-space-sm">
                <dt class="text-label-sm text-secondary">Rejected</dt>
                <dd class="mt-1 font-mono text-label-md font-semibold text-error">{{ hours(reviewRejectedHours) }}</dd>
              </div>
              <div class="col-span-2 rounded-lg bg-surface-container-lowest p-space-sm lg:col-span-1">
                <dt class="text-label-sm text-secondary">Final status</dt>
                <dd class="mt-1 text-label-md font-semibold" :class="reviewStatusClass">{{ reviewFinalStatus }}</dd>
              </div>
            </dl>
          </section>
        </div>

        <footer class="flex flex-col-reverse gap-space-sm border-t border-outline-variant/30 bg-surface-container-low px-space-md py-space-md sm:flex-row sm:items-center sm:justify-between sm:px-space-xl">
          <button class="h-9 rounded-lg px-space-md text-label-lg text-on-surface transition-colors hover:bg-surface-container disabled:opacity-50" type="button" :disabled="isReviewSubmitting" @click="closeReviewModal">Cancel</button>
          <button class="inline-flex h-10 items-center justify-center gap-1.5 rounded-lg px-space-lg text-label-md font-semibold shadow-sm transition-colors disabled:cursor-not-allowed disabled:opacity-60" :class="reviewConfirmClass" type="submit" :disabled="isReviewSubmitting">
            <span v-if="isReviewSubmitting" class="material-symbols-outlined animate-spin text-[18px]">progress_activity</span><span v-else class="material-symbols-outlined text-[18px]">{{ reviewDecision === 'reject' ? 'block' : 'check' }}</span>{{ isReviewSubmitting ? 'Saving...' : reviewConfirmLabel }}
          </button>
        </footer>
      </form>
    </div>
  </section>
</template>

<script setup>
import { computed, onBeforeUnmount, onMounted, ref, watch } from 'vue'
import {
  createAdditionalHoursRequest,
  getAdditionalHoursRequests,
  getAdditionalHoursStatistics,
  reviewAdditionalHoursRequest,
} from '../api/additionalHours.js'
import {
  createRepairOrderAmendmentAdditionalHours,
  getRepairOrderAmendmentAdditionalHoursRequests,
  getRepairOrderAmendmentAdditionalHoursStatistics,
  getRepairOrderAmendmentWorkSessions,
  getRepairOrderAmendmentsByRepairOrder,
  reviewRepairOrderAmendmentAdditionalHours,
} from '../api/repairOrderAmendments.js'
import { getRepairOrderServices, getRepairOrders, searchRepairOrders } from '../api/repairOrders.js'
import { toast } from '../composables/useToast.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'
import { formatDateTime as formatConfiguredDateTime, workshopWallClockToUtc } from '../utils/dateTime.js'
import { formatCurrency as formatConfiguredCurrency } from '../utils/format.js'

const additionalHourReasons = [
  { value: 1, label: 'Unexpected technical issue' },
  { value: 2, label: 'Complex repair' },
  { value: 3, label: 'Additional work required' },
  { value: 4, label: 'Incorrect initial diagnosis' },
  { value: 5, label: 'Difficult vehicle condition' },
  { value: 6, label: 'Parts-related delay' },
  { value: 7, label: 'Rework required' },
  { value: 8, label: 'Other' },
]

const { hasPermission } = useCurrentUser()
const canView = computed(() => hasPermission(PERMISSIONS.ExtraHoursView))
const canCreate = computed(() => hasPermission(PERMISSIONS.ExtraHoursCreate))
const canReview = computed(() => hasPermission(PERMISSIONS.ExtraHoursReview))
const canViewRepairOrders = computed(() => hasPermission(PERMISSIONS.RepairOrdersView))
const canViewAmendments = computed(() => hasPermission(PERMISSIONS.RepairOrderAmendmentsView))
const canViewWorkSessions = computed(() => hasPermission(PERMISSIONS.WorkSessionsView))

const requests = ref([])
const requestsTotalCount = ref(0)
const requestsLoading = ref(false)
const requestsError = ref('')
const statisticsError = ref('')
const statistics = ref({
  pendingRequests: 0,
  approvedRequests: 0,
  partiallyApprovedRequests: 0,
  rejectedRequests: 0,
  approvedAdditionalHours: 0,
})

const searchTerm = ref('')
const requestType = ref('normal')
const statusFilter = ref('all')
const dateFrom = ref('')
const dateTo = ref('')
const pageSize = ref(10)
const currentPage = ref(1)
const createModalOpen = ref(false)
const reviewModalOpen = ref(false)
const reviewRequest = ref(null)
const reviewDecision = ref('full')
const partialApprovedHours = ref(0)
const managerReviewNotes = ref('')
const rejectionReason = ref('')
const reviewValidationError = ref('')
const isReviewSubmitting = ref(false)
const modalOrders = ref([])
const modalOrdersLoading = ref(false)
const modalOrdersError = ref('')
const modalOrderTotal = ref(0)
const modalOrderPage = ref(1)
const modalOrderPageSize = ref(8)
const modalOrderSearch = ref('')
const modalOrderStatus = ref('')
const selectedOrderId = ref(null)
const selectedOrder = ref(null)
const modalServiceId = ref('')
const selectedEmployeeId = ref('')
const modalServices = ref([])
const modalAmendments = ref([])
const modalServicesLoading = ref(false)
const modalServicesError = ref('')
const modalAmendmentsError = ref('')
const createHours = ref(0)
const createReason = ref('')
const isSubmitting = ref(false)
const repairOrderStatuses = ['Approval Pending', 'Accepted', 'Rejected', 'Cancelled']
let modalOrderRequestVersion = 0
let modalServiceRequestVersion = 0
let modalOrderSearchTimer
let requestSearchTimer
let requestLoadVersion = 0
let statisticsLoadVersion = 0

const summaryCards = computed(() => [
  { label: 'Pending requests', value: statistics.value.pendingRequests, caption: 'Awaiting manager review', icon: 'pending_actions', iconClass: 'bg-surface-container-high text-primary', valueClass: 'text-on-surface' },
  { label: 'Approved', value: statistics.value.approvedRequests, caption: 'Fully approved requests', icon: 'check_circle', iconClass: 'bg-tertiary-fixed text-on-tertiary-fixed-variant', valueClass: 'text-on-surface' },
  { label: 'Partially approved', value: statistics.value.partiallyApprovedRequests, caption: 'Adjusted requests', icon: 'call_split', iconClass: 'bg-secondary-fixed text-on-secondary-fixed-variant', valueClass: 'text-on-surface' },
  { label: 'Rejected requests', value: statistics.value.rejectedRequests, caption: '', icon: 'block', iconClass: 'bg-error-container text-on-error-container', valueClass: 'text-on-surface' },
  { label: 'Approved additional', value: Number(statistics.value.approvedAdditionalHours).toFixed(2), suffix: 'H', caption: 'Approved additional time', icon: 'schedule', iconClass: 'bg-surface-container text-primary', valueClass: 'text-primary' },
])
const totalPages = computed(() => Math.max(1, Math.ceil(requestsTotalCount.value / pageSize.value)))
const pageRequests = computed(() => requests.value)
const reviewRequestedHours = computed(() => Number(reviewRequest.value?.requested) || 0)
const reviewApprovedHours = computed(() => {
  if (reviewDecision.value === 'full') return reviewRequestedHours.value
  if (reviewDecision.value !== 'partial') return 0
  const enteredHours = Number(partialApprovedHours.value)
  return Number.isFinite(enteredHours) ? enteredHours : 0
})
const reviewRejectedHours = computed(() => Math.max(0, reviewRequestedHours.value - reviewApprovedHours.value))
const reviewDecisionLabel = computed(() => ({
  full: 'Full approval',
  partial: 'Partial approval',
  reject: 'Rejection',
}[reviewDecision.value]))
const reviewFinalStatus = computed(() => ({
  full: 'Approved',
  partial: 'Partially Approved',
  reject: 'Rejected',
}[reviewDecision.value]))
const reviewStatusClass = computed(() => ({
  full: 'text-tertiary',
  partial: 'text-primary',
  reject: 'text-error',
}[reviewDecision.value]))
const reviewConfirmLabel = computed(() => ({
  full: 'Confirm Approval',
  partial: 'Confirm Partial Approval',
  reject: 'Confirm Rejection',
}[reviewDecision.value]))
const reviewConfirmClass = computed(() => ({
  full: 'bg-tertiary hover:bg-tertiary-container text-on-tertiary',
  partial: 'bg-primary-container hover:bg-primary text-on-primary',
  reject: 'bg-error hover:bg-error/90 text-on-error',
}[reviewDecision.value]))
const rangeStart = computed(() => requestsTotalCount.value ? (currentPage.value - 1) * pageSize.value + 1 : 0)
const rangeEnd = computed(() => Math.min(currentPage.value * pageSize.value, requestsTotalCount.value))
const modalOrderPages = computed(() => Math.max(1, Math.ceil(modalOrderTotal.value / modalOrderPageSize.value)))
const modalOrderRange = computed(() => {
  const first = modalOrderTotal.value ? (modalOrderPage.value - 1) * modalOrderPageSize.value + 1 : 0
  return { first, last: first ? first + modalOrders.value.length - 1 : 0 }
})
const allModalServices = computed(() => [
  ...modalServices.value,
  ...modalAmendments.value.flatMap((amendment) => amendment.services),
])
const hasModalServices = computed(() => allModalServices.value.length > 0)
const selectedService = computed(() => allModalServices.value.find((service) => service.id === modalServiceId.value) || null)
const selectedEmployee = computed(() => {
  const employee = selectedService.value?.employees.find((item) => item.id === selectedEmployeeId.value)
  return employee && isCompletedWorkSession(employee) ? employee : null
})

watch(requestType, () => {
  currentPage.value = 1
  clearTimeout(requestSearchTimer)
  loadRequests(1)
  loadStatistics()
})
watch([searchTerm, statusFilter, dateFrom, dateTo], () => {
  currentPage.value = 1
  clearTimeout(requestSearchTimer)
  requestSearchTimer = setTimeout(() => loadRequests(1), 300)
})
watch(pageSize, () => {
  currentPage.value = 1
  loadRequests(1)
})
watch(reviewDecision, () => { reviewValidationError.value = '' })
watch([modalOrderSearch, modalOrderStatus, modalOrderPageSize], () => {
  if (!createModalOpen.value) return
  clearTimeout(modalOrderSearchTimer)
  modalOrderPage.value = 1
  modalOrderSearchTimer = setTimeout(() => loadModalRepairOrders(1), 300)
})
watch(selectedService, () => {
  selectedEmployeeId.value = ''
  createHours.value = 0
  createReason.value = ''
})

onMounted(() => {
  if (!canView.value) return
  loadRequests()
  loadStatistics()
})

onBeforeUnmount(() => {
  clearTimeout(modalOrderSearchTimer)
  clearTimeout(requestSearchTimer)
  requestLoadVersion += 1
  statisticsLoadVersion += 1
  modalOrderRequestVersion += 1
  modalServiceRequestVersion += 1
})

function initials(name) {
  return name.split(/\s+/).slice(0, 2).map((part) => part.charAt(0)).join('').toUpperCase()
}
function hours(value) {
  return `${Number(value || 0).toFixed(2)}H`
}
function actualDuration(value) {
  const totalSeconds = Math.max(0, Math.floor(Number(value) || 0))
  const days = Math.floor(totalSeconds / 86400)
  const hours = Math.floor((totalSeconds % 86400) / 3600)
  const minutes = Math.floor((totalSeconds % 3600) / 60)
  const seconds = totalSeconds % 60
  const time = [hours, minutes, seconds].map((part) => String(part).padStart(2, '0')).join(':')
  return days ? `${days}.${time}` : time
}
function requiredDurationSeconds(record, key) {
  const value = field(record, key)
  if (value == null) throw new Error(`The server returned an invalid ${key} value.`)

  if (typeof value === 'number' && Number.isFinite(value) && value >= 0) {
    return Math.round(value * 3600)
  }

  if (typeof value === 'string') {
    const timeSpanMatch = value.match(/^(-)?(?:(\d+)\.)?(\d+):([0-5]?\d):([0-5]?\d)(?:\.(\d{1,7}))?$/)
    if (timeSpanMatch) {
      const [, sign, daysValue, hoursValue, minutesValue, secondsValue, fractionValue] = timeSpanMatch
      const seconds = (Number(daysValue || 0) * 86400)
        + (Number(hoursValue) * 3600)
        + (Number(minutesValue) * 60)
        + Number(secondsValue)
        + Number(fractionValue ? `0.${fractionValue}` : 0)
      if (!sign && Number.isFinite(seconds)) return Math.round(seconds)
    }

    const decimalHours = Number(value)
    if (Number.isFinite(decimalHours) && decimalHours >= 0) {
      return Math.round(decimalHours * 3600)
    }
  }

  throw new Error(`The server returned an invalid ${key} value.`)
}
function money(value) {
  return formatConfiguredCurrency(Number(value || 0))
}
function totalAllocatedHours(service) {
  return service.employees.reduce((total, employee) => total + employee.allocatedHours, 0)
}
function remainingServiceHours(service) {
  if (service.standardLaborHours == null) return null
  return service.standardLaborHours - totalAllocatedHours(service)
}
function compensationTypeLabel(value) {
  return {
    1: 'Hourly',
    2: 'Flat Rate',
    3: 'Salary',
  }[String(value)] || String(value || 'Not configured')
}
function compensationBadgeClass(value) {
  return {
    Hourly: 'bg-primary-fixed text-on-primary-fixed-variant',
    'Flat Rate': 'bg-secondary-fixed text-on-secondary-fixed-variant',
    Salary: 'bg-tertiary-fixed text-on-tertiary-fixed-variant',
  }[compensationTypeLabel(value)] || 'bg-surface-container-high text-on-surface-variant'
}
function workStatusLabel(value) {
  return {
    1: 'Not Started',
    2: 'In Progress',
    3: 'Paused',
    4: 'Completed',
  }[String(value)] || String(value || 'Unknown')
}
function workStatusClass(value) {
  return {
    'Not Started': 'bg-surface-container-high text-on-surface-variant',
    'In Progress': 'bg-tertiary-fixed text-on-tertiary-fixed-variant',
    Paused: 'bg-secondary-fixed text-on-secondary-fixed-variant',
    Completed: 'bg-primary-fixed text-on-primary-fixed-variant',
  }[workStatusLabel(value)] || 'bg-surface-container-high text-on-surface-variant'
}
function isCompletedWorkSession(employee) {
  return workStatusLabel(employee.workingStatus) === 'Completed'
}
function shouldShowAdditionalHoursNote(employee) {
  const workingDuration = Number(employee.workingDuration)
  const allocatedHours = Number(employee.allocatedHours)
  return Number.isFinite(workingDuration)
    && Number.isFinite(allocatedHours)
    && workingDuration <= allocatedHours
}
function formatWorkingDuration(value) {
  if (value == null || value === '') return 'Not available'
  const duration = Number(value)
  if (!Number.isFinite(duration) || duration < 0) return 'Not available'
  return hours(duration)
}
function elapsedSecondsFromTimestamps(session) {
  const startedAt = utcTimestamp(field(session, 'StartedAt'))
  const endedAtValue = field(session, 'EndedAt')
  const endedAt = endedAtValue == null ? Date.now() : utcTimestamp(endedAtValue)
  return Number.isFinite(startedAt) && Number.isFinite(endedAt)
    ? Math.max(0, (endedAt - startedAt) / 1000)
    : 0
}
function utcTimestamp(value) {
  if (!value) return Number.NaN
  const date = workshopWallClockToUtc(value)
  return date ? date.getTime() : Number.NaN
}
function amendmentReasonLabel(value) {
  const reason = String(value ?? '').toLowerCase().replace(/[\s_-]/g, '')
  return {
    '1': 'Additional damage discovered',
    additionaldamagediscovered: 'Additional damage discovered',
    '2': 'Additional repair required',
    additionalrepairrequired: 'Additional repair required',
    '3': 'Incorrect initial diagnosis',
    incorrectinitialdiagnosis: 'Incorrect initial diagnosis',
    '4': 'Customer-requested additional work',
    customerrequestedadditionalwork: 'Customer-requested additional work',
    '5': 'Other',
    other: 'Other',
  }[reason] || 'Reason unavailable'
}
function statusLabel(status) {
  return {
    pending: 'Pending',
    approved: 'Approved',
    partial: 'Partially approved',
    rejected: 'Rejected',
  }[status] || status
}
function normalizeAdditionalHoursStatus(value) {
  const status = String(value ?? '').toLowerCase().replace(/[\s_-]/g, '')
  return {
    '1': 'pending',
    pending: 'pending',
    '2': 'approved',
    approved: 'approved',
    '3': 'partial',
    partiallyapproved: 'partial',
    partial: 'partial',
    '4': 'rejected',
    rejected: 'rejected',
  }[status] || 'unknown'
}
function statusClass(status) {
  return {
    pending: 'bg-surface-container-high text-on-primary-fixed-variant',
    approved: 'bg-tertiary-fixed text-on-tertiary-fixed-variant',
    partial: 'bg-secondary-fixed text-on-secondary-fixed-variant',
    rejected: 'bg-error-container text-on-error-container',
  }[status] || 'bg-surface-container-highest text-on-surface-variant'
}
function clearFilters() {
  searchTerm.value = ''
  statusFilter.value = 'all'
  dateFrom.value = ''
  dateTo.value = ''
  currentPage.value = 1
}
function openReviewModal(request) {
  if (!canReview.value || request.status !== 'pending') return
  reviewRequest.value = {
    ...request,
    explanation: 'No additional technician explanation was provided.',
  }
  reviewDecision.value = 'full'
  partialApprovedHours.value = Number((request.requested / 2).toFixed(2))
  managerReviewNotes.value = ''
  rejectionReason.value = ''
  reviewValidationError.value = ''
  reviewModalOpen.value = true
}
function closeReviewModal() {
  if (isReviewSubmitting.value) return
  reviewModalOpen.value = false
  reviewRequest.value = null
  reviewValidationError.value = ''
}
async function confirmReview() {
  if (!canReview.value) {
    reviewValidationError.value = 'You do not have permission to review additional hours requests.'
    return
  }
  if (!reviewRequest.value || reviewRequest.value.status !== 'pending') {
    reviewValidationError.value = 'Only pending requests can be reviewed.'
    return
  }
  if (!Number.isInteger(reviewRequest.value.id) || reviewRequest.value.id <= 0) {
    reviewValidationError.value = 'This request is missing a valid request ID and cannot be reviewed.'
    return
  }
  if (!Number.isInteger(reviewRequest.value.reason) || reviewRequest.value.reason < 1 || reviewRequest.value.reason > 8) {
    reviewValidationError.value = 'This request is missing a valid reason and cannot be reviewed.'
    return
  }
  if (reviewDecision.value === 'reject' && !rejectionReason.value.trim()) {
    reviewValidationError.value = 'Enter a reason for rejecting this request.'
    return
  }
  const statusByDecision = { full: 2, partial: 3, reject: 4 }
  const reviewNotes = reviewDecision.value === 'reject'
    ? rejectionReason.value.trim()
    : managerReviewNotes.value.trim()
  const payload = {
    Reason: reviewRequest.value.reason,
    Status: statusByDecision[reviewDecision.value],
    ReviewNotes: reviewNotes || null,
    ApprovedHours: reviewDecision.value === 'reject' ? null : reviewApprovedHours.value,
  }
  const requestId = reviewRequest.value.id
  const sourceType = reviewRequest.value.sourceType

  isReviewSubmitting.value = true
  reviewValidationError.value = ''
  try {
    if (sourceType === 'amendment') {
      await reviewRepairOrderAmendmentAdditionalHours(requestId, {
        ...payload,
        RequestId: requestId,
      })
    } else {
      await reviewAdditionalHoursRequest(requestId, {
        ...payload,
        AdditionalHoursRequestId: requestId,
      })
    }
    toast.success('Additional hours request reviewed successfully.')
    isReviewSubmitting.value = false
    closeReviewModal()
    await Promise.all([loadRequests(), loadStatistics()])
  } catch (error) {
    reviewValidationError.value = `Unable to save review: ${errorMessage(error)}`
  } finally {
    isReviewSubmitting.value = false
  }
}
async function loadRequests(targetPage = currentPage.value) {
  if (!canView.value) {
    requests.value = []
    requestsTotalCount.value = 0
    requestsLoading.value = false
    return
  }
  const requestVersion = ++requestLoadVersion
  const params = {
    Page: targetPage,
    PageSize: pageSize.value,
  }
  const term = searchTerm.value.trim()
  const statusValues = { pending: 1, approved: 2, partial: 3, rejected: 4 }
  if (term) params.SearchTerm = term
  if (statusFilter.value !== 'all') params.Status = statusValues[statusFilter.value]
  if (dateFrom.value) params.DateFrom = dateFrom.value
  if (dateTo.value) params.DateTo = dateTo.value

  requestsLoading.value = true
  requestsError.value = ''
  try {
    const response = requestType.value === 'amendment'
      ? await getRepairOrderAmendmentAdditionalHoursRequests(params)
      : await getAdditionalHoursRequests(params)
    if (requestVersion !== requestLoadVersion) return
    const records = additionalHoursRecordsFrom(response)
    requests.value = records.map((record) => normalizeAdditionalHoursRequest(record, requestType.value))
    requestsTotalCount.value = additionalHoursCountFrom(response, records.length)
    currentPage.value = Number(field(response, 'Page')) || targetPage
  } catch (error) {
    if (requestVersion === requestLoadVersion) {
      requestsError.value = `Unable to load additional hours requests: ${errorMessage(error)}`
    }
  } finally {
    if (requestVersion === requestLoadVersion) requestsLoading.value = false
  }
}
async function loadStatistics() {
  if (!canView.value) {
    statisticsError.value = ''
    return
  }
  const requestVersion = ++statisticsLoadVersion
  statisticsError.value = ''
  try {
    const response = requestType.value === 'amendment'
      ? await getRepairOrderAmendmentAdditionalHoursStatistics()
      : await getAdditionalHoursStatistics()
    if (requestVersion !== statisticsLoadVersion) return
    statistics.value = {
      pendingRequests: requiredNumber(response, 'PendingRequests'),
      approvedRequests: requiredNumber(response, 'ApprovedRequests'),
      partiallyApprovedRequests: requiredNumber(response, 'PartiallyApprovedRequests'),
      rejectedRequests: requiredNumber(response, 'RejectedRequests'),
      approvedAdditionalHours: requiredNumber(response, 'ApprovedAdditionalHours'),
    }
  } catch (error) {
    if (requestVersion === statisticsLoadVersion) {
      statisticsError.value = `Unable to load additional hours metrics: ${errorMessage(error)}`
    }
  }
}
function additionalHoursRecordsFrom(response) {
  if (Array.isArray(response)) return response
  const records = field(response, 'Data') ?? field(response, 'Items') ?? field(response, 'Results')
  if (!Array.isArray(records)) throw new Error('The server returned an unexpected additional-hours list.')
  return records
}
function additionalHoursCountFrom(response, fallback) {
  if (Array.isArray(response)) return fallback
  const totalCount = Number(field(response, 'TotalCount'))
  if (!Number.isInteger(totalCount) || totalCount < 0) {
    throw new Error('The server returned an invalid additional-hours total count.')
  }
  return totalCount
}
function normalizeAdditionalHoursRequest(record, sourceType) {
  const company = field(record, 'VehicleCompany')
  const model = field(record, 'VehicleModel')
  const plate = field(record, 'PlateNumber')
  return {
    id: requiredNumber(record, 'Id'),
    sourceType,
    employee: field(record, 'EmployeeName') || 'Employee unavailable',
    repairOrder: field(record, 'RepairOrderNumber') || 'Order unavailable',
    vehicle: [company, model, plate].filter(Boolean).join(' - ') || 'Vehicle unavailable',
    service: field(record, 'ServiceName') || 'Service unavailable',
    allocated: requiredNumber(record, 'AllocatedHours'),
    actual: requiredDurationSeconds(record, 'ActualWorkingHours'),
    requested: requiredNumber(record, 'RequestedHours'),
    approved: optionalNumber(record, 'ApprovedHours'),
    status: normalizeAdditionalHoursStatus(field(record, 'Status')),
    reason: requiredNumber(record, 'Reason'),
    reasonLabel: additionalHourReasons.find((reason) => reason.value === Number(field(record, 'Reason')))?.label || 'Reason unavailable',
    submittedAt: formatSubmittedAt(field(record, 'RequestedAt')),
  }
}
function formatSubmittedAt(value) {
  return formatConfiguredDateTime(value, 'Date unavailable')
}
function requiredNumber(record, key) {
  const value = field(record, key)
  const number = Number(value)
  if (value == null || !Number.isFinite(number)) {
    throw new Error(`The server returned an invalid ${key} value.`)
  }
  return number
}
function optionalNumber(record, key) {
  const value = field(record, key)
  if (value == null) return 0
  const number = Number(value)
  if (!Number.isFinite(number)) {
    throw new Error(`The server returned an invalid ${key} value.`)
  }
  return number
}
function openCreateModal() {
  if (!canCreate.value) return
  modalServiceRequestVersion += 1
  selectedOrderId.value = null
  selectedOrder.value = null
  modalServiceId.value = ''
  selectedEmployeeId.value = ''
  modalServices.value = []
  modalAmendments.value = []
  modalServicesLoading.value = false
  modalServicesError.value = ''
  modalAmendmentsError.value = ''
  modalOrderSearch.value = ''
  modalOrderStatus.value = ''
  modalOrderPage.value = 1
  modalOrdersError.value = ''
  createModalOpen.value = true
  loadModalRepairOrders(1)
}
function closeCreateModal() {
  createModalOpen.value = false
  modalOrderRequestVersion += 1
  modalServiceRequestVersion += 1
  clearTimeout(modalOrderSearchTimer)
}
function selectModalOrder(order) {
  selectedOrderId.value = order.id
  selectedOrder.value = order
  modalServiceId.value = ''
  selectedEmployeeId.value = ''
  modalServices.value = []
  modalAmendments.value = []
  modalServicesError.value = ''
  modalAmendmentsError.value = ''
  loadModalServices(order)
}
async function loadModalServices(order) {
  if (!order?.id) {
    modalServicesError.value = 'The selected repair order has no valid ID.'
    return
  }
  const requestVersion = ++modalServiceRequestVersion
  modalServicesLoading.value = true
  modalServicesError.value = ''
  modalAmendmentsError.value = ''
  const [servicesResult, amendmentsResult] = await Promise.allSettled([
    canViewRepairOrders.value ? getRepairOrderServices(order.id) : Promise.resolve([]),
    loadModalAmendments(order.id),
  ])
  if (requestVersion !== modalServiceRequestVersion) return

  if (servicesResult.status === 'fulfilled') {
    try {
      const serviceRows = serviceRecordsFrom(servicesResult.value)
      modalServices.value = serviceRows.map((service, index) => {
        const nestedService = field(service, 'Service')
        const serviceIdValue = field(service, 'ServiceId') ?? field(nestedService, 'Id')
        const id = field(service, 'RepairOrderServiceId') ?? field(service, 'Id') ?? serviceIdValue ?? `service-${index}`
        const serviceId = Number(serviceIdValue ?? id)
        const employeeRecords = field(service, 'Employees')
        return {
          id: `repair-order-service:${id}`,
          isAmendment: false,
          serviceId,
          name: field(service, 'ServiceName') ?? field(service, 'Name') ?? field(nestedService, 'Name') ?? 'Service',
          standardLaborHours: (field(service, 'StandardLaborHours') ?? field(nestedService, 'StandardLaborHours')) == null
            ? null
            : Number(field(service, 'StandardLaborHours') ?? field(nestedService, 'StandardLaborHours')),
          employees: (Array.isArray(employeeRecords) ? employeeRecords : []).map((employee, employeeIndex) => ({
            id: String(field(employee, 'Id') ?? `employee-${employeeIndex}`),
            employeeName: field(employee, 'EmployeeName') ?? field(employee, 'FullName') ?? 'Employee',
            compensationType: field(employee, 'CompensationType'),
            compensationRate: field(employee, 'CompensationRate') == null ? null : Number(field(employee, 'CompensationRate')),
            allocatedHours: Number(field(employee, 'AllocatedHours')) || 0,
            workingStatus: field(employee, 'WorkingStatus'),
            workingDuration: field(employee, 'WorkingDuration') == null ? null : Number(field(employee, 'WorkingDuration')),
          })),
        }
      })
    } catch (error) {
      modalServicesError.value = `Unable to load services for ${order.number}: ${errorMessage(error)}`
    }
  } else {
    modalServicesError.value = `Unable to load services for ${order.number}: ${errorMessage(servicesResult.reason)}`
  }

  if (amendmentsResult.status === 'fulfilled') {
    modalAmendments.value = amendmentsResult.value
  } else {
    modalAmendments.value = []
    modalAmendmentsError.value = `Unable to load amendments for ${order.number}: ${errorMessage(amendmentsResult.reason)}`
  }

  if (!allModalServices.value.some((service) => service.id === modalServiceId.value)) {
    modalServiceId.value = allModalServices.value[0]?.id ?? ''
  }
  modalServicesLoading.value = false
}
async function loadModalAmendments(repairOrderId) {
  if (!canViewAmendments.value) return []
  const pageSize = 100
  const amendments = []
  let totalPages = 1

  for (let page = 1; page <= totalPages; page += 1) {
    const response = await getRepairOrderAmendmentsByRepairOrder(repairOrderId, page, pageSize)
    if (Array.isArray(response)) {
      amendments.push(...response)
      break
    }

    const records = field(response, 'Data') ?? field(response, 'Items') ?? field(response, 'Results')
    if (!Array.isArray(records)) {
      throw new Error('The server returned an unexpected repair-order amendments response.')
    }
    amendments.push(...records)

    const returnedPages = Number(field(response, 'TotalPages'))
    if (Number.isInteger(returnedPages) && returnedPages >= 0) {
      totalPages = Math.max(1, returnedPages)
    } else {
      const totalCount = Number(field(response, 'TotalCount'))
      if (!Number.isInteger(totalCount) || totalCount < 0) {
        throw new Error('The server returned an invalid repair-order amendments page count.')
      }
      totalPages = Math.max(1, Math.ceil(totalCount / pageSize))
    }
  }

  const acceptedAmendments = amendments.filter((amendment) => normalizeRepairOrderStatus(field(amendment, 'Status')) === 'Accepted')
  return Promise.all(acceptedAmendments.map(async (amendment) => {
    const amendmentId = requiredNumber(amendment, 'Id')
    const serviceRows = field(amendment, 'Services')
    if (!Array.isArray(serviceRows)) {
      throw new Error(`Amendment #${amendmentId} returned an invalid services list.`)
    }

    const services = await Promise.all(serviceRows.map(async (service) => {
      const serviceId = requiredNumber(service, 'Id')
      const assignments = field(service, 'Employees')
      if (!Array.isArray(assignments)) {
        throw new Error(`A service in amendment #${amendmentId} returned an invalid employee list.`)
      }

      const employees = await Promise.all(assignments.map(async (assignment) => {
        const assignmentId = requiredNumber(assignment, 'Id')
        const sessionsResponse = canViewWorkSessions.value
          ? await getRepairOrderAmendmentWorkSessions(assignmentId)
          : []
        if (!Array.isArray(sessionsResponse)) {
          throw new Error(`The server returned an unexpected work-session list for assignment ${assignmentId}.`)
        }
        const elapsedSeconds = sessionsResponse.reduce((total, session) => {
          const value = field(session, 'ElapsedSeconds')
          const seconds = Number(value)
          return total + (value != null && Number.isFinite(seconds) && seconds >= 0
            ? seconds
            : elapsedSecondsFromTimestamps(session))
        }, 0)

        return {
          id: String(assignmentId),
          employeeName: field(assignment, 'EmployeeName') ?? 'Employee',
          compensationType: field(assignment, 'CompensationType'),
          compensationRate: field(assignment, 'CompensationRate') == null ? null : Number(field(assignment, 'CompensationRate')),
          allocatedHours: Number(field(assignment, 'AllocatedStandardLaborHours')) || 0,
          workingStatus: field(assignment, 'WorkStatus'),
          workingDuration: elapsedSeconds / 3600,
        }
      }))

      return {
        id: `amendment-service:${amendmentId}:${serviceId}`,
        isAmendment: true,
        amendmentId,
        amendmentReason: amendmentReasonLabel(field(amendment, 'Reason')),
        serviceId: Number(field(service, 'ServiceId')),
        name: field(service, 'ServiceName') ?? 'Service',
        standardLaborHours: null,
        employees,
      }
    }))

    return {
      id: amendmentId,
      reason: amendmentReasonLabel(field(amendment, 'Reason')),
      services,
    }
  }))
}
async function loadModalRepairOrders(targetPage = modalOrderPage.value) {
  if (!canViewRepairOrders.value) {
    modalOrders.value = []
    modalOrderTotal.value = 0
    modalOrdersLoading.value = false
    modalOrdersError.value = 'You do not have permission to view repair orders.'
    return
  }
  const requestVersion = ++modalOrderRequestVersion
  const search = modalOrderSearch.value.trim()
  const params = {
    PageNumber: targetPage,
    PageSize: modalOrderPageSize.value,
  }
  const statusValues = {
    'Approval Pending': 1,
    Accepted: 2,
    Rejected: 3,
    Cancelled: 4,
  }
  if (modalOrderStatus.value) params.Status = statusValues[modalOrderStatus.value]

  modalOrdersLoading.value = true
  modalOrdersError.value = ''
  try {
    const response = search
      ? await searchRepairOrders({ ...params, SearchTerm: search })
      : await getRepairOrders(params)
    if (requestVersion !== modalOrderRequestVersion) return
    const rows = recordsFrom(response)
    modalOrders.value = rows.map(normalizePickerOrder)
    modalOrderTotal.value = countFrom(response, rows.length)
    modalOrderPage.value = targetPage
  } catch (error) {
    if (requestVersion === modalOrderRequestVersion) {
      modalOrdersError.value = `Unable to load repair orders: ${errorMessage(error)}`
    }
  } finally {
    if (requestVersion === modalOrderRequestVersion) modalOrdersLoading.value = false
  }
}
async function submitCreateRequest() {
  if (!canCreate.value) {
    toast.error('You do not have permission to create additional hours requests.')
    return
  }
  if (!selectedOrder.value || !modalServiceId.value) {
    toast.error('Select a repair order and service.')
    return
  }
  if (!selectedEmployee.value) {
    toast.error('Select an employee work session for this service.')
    return
  }
  if (!Number.isFinite(createHours.value) || createHours.value <= 0 || !createReason.value) {
    toast.error('Enter a positive number of additional hours and a justification reason.')
    return
  }
  const assignmentId = Number(selectedEmployee.value.id)
  const reason = Number(createReason.value)
  if (!Number.isInteger(assignmentId) || assignmentId <= 0) {
    toast.error('The selected employee work session has an invalid assignment ID.')
    return
  }
  if (!additionalHourReasons.some((option) => option.value === reason)) {
    toast.error('Select a valid reason for the additional hours request.')
    return
  }

  isSubmitting.value = true
  try {
    if (selectedService.value.isAmendment) {
      await createRepairOrderAmendmentAdditionalHours({
        AmendmentServiceEmployeeId: assignmentId,
        RequestedHours: createHours.value,
        Reason: reason,
      })
    } else {
      await createAdditionalHoursRequest({
        RepairOrderServiceEmployeeId: assignmentId,
        RequestedHours: createHours.value,
        Reason: reason,
        Status: 1,
      })
    }
    toast.success('Additional hours request submitted for manager review.')
    closeCreateModal()
    await Promise.all([loadRequests(1), loadStatistics()])
  } catch (error) {
    toast.error(`Unable to create additional hours request: ${errorMessage(error)}`)
  } finally {
    isSubmitting.value = false
  }
}

function field(record, key) {
  if (!record) return undefined
  const camelKey = key.charAt(0).toLowerCase() + key.slice(1)
  return record[key] ?? record[camelKey]
}
function recordsFrom(response) {
  if (Array.isArray(response)) return response
  const records = field(response, 'Data') ?? field(response, 'Items') ?? field(response, 'Results')
  if (!Array.isArray(records)) throw new Error('The server returned an unexpected repair-order list.')
  return records
}
function serviceRecordsFrom(response) {
  if (Array.isArray(response)) return response
  const records = field(response, 'Services')
    ?? field(response, 'Data')
    ?? field(response, 'Items')
    ?? field(response, 'Results')
  if (!Array.isArray(records)) throw new Error('The server returned an unexpected services response.')
  return records
}
function countFrom(response, fallback = 0) {
  const total = Number(field(response, 'TotalCount') ?? field(response, 'Count'))
  return Number.isFinite(total) ? total : fallback
}
function normalizePickerOrder(record) {
  const createdAtValue = field(record, 'CreatedAt')
  const inspectionId = Number(field(record, 'VehicleInspectionId'))
  const partItems = field(record, 'Parts') || []
  const serviceItems = (field(record, 'Services') || []).map((item) => {
    const serviceId = Number(field(item, 'ServiceId'))
    return {
      id: Number(field(item, 'Id')) || serviceId,
      serviceId,
      name: field(item, 'ServiceName') || `Service #${serviceId}`,
    }
  })

  return {
    id: Number(field(record, 'Id')),
    number: field(record, 'OrderNumber') || 'Order number unavailable',
    plate: field(record, 'VehiclePlateNumber') || '',
    vehicle: [field(record, 'VehicleCompanyName'), field(record, 'VehicleModelName')].filter(Boolean).join(' ') || 'Vehicle unavailable',
    customer: field(record, 'CustomerName') || 'Customer unavailable',
    phone: field(record, 'CustomerPhone') || '',
    inspection: inspectionId ? `INS-${inspectionId}` : 'Unavailable',
    inspectionLinked: Boolean(inspectionId),
    parts: partItems.length,
    services: serviceItems.length,
    serviceItems,
    damageImages: (field(record, 'DamageImages') || []).length,
    total: formatConfiguredCurrency(Number(field(record, 'TotalPrice')) || 0),
    status: normalizeRepairOrderStatus(field(record, 'Status')),
    createdAt: formatConfiguredDateTime(createdAtValue, 'Date unavailable'),
  }
}
function normalizeRepairOrderStatus(value) {
  const status = String(value ?? '').toLowerCase().replace(/[\s_-]/g, '')
  return {
    '1': 'Approval Pending',
    approvalpending: 'Approval Pending',
    '2': 'Accepted',
    accepted: 'Accepted',
    '3': 'Rejected',
    rejected: 'Rejected',
    '4': 'Cancelled',
    cancelled: 'Cancelled',
    canceled: 'Cancelled',
  }[status] || 'Unknown'
}
function repairOrderStatusClass(status) {
  return {
    'Approval Pending': 'bg-secondary-container text-on-secondary-fixed',
    Accepted: 'bg-tertiary-fixed/60 text-on-tertiary-fixed-variant',
    Rejected: 'bg-error-container text-on-error-container',
    Cancelled: 'bg-surface-container-high text-on-surface-variant',
  }[status] || 'bg-surface-container-high text-on-surface-variant'
}
function errorMessage(error) {
  const data = error?.response?.data
  if (typeof data === 'string' && data.trim()) return data
  const message = field(data, 'Message') ?? field(data, 'Title')
  if (typeof message === 'string') return message
  if (data?.errors && typeof data.errors === 'object') return Object.values(data.errors).flat().join(' ')
  return error?.message || 'An unexpected error occurred.'
}
</script>
