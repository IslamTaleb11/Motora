<template>
  <section class="mx-auto w-full max-w-[1680px] px-space-md pb-space-2xl pt-space-md sm:px-space-xl">
    <PageHeader
      title="Repair Orders"
      description="Manage repair orders, track requested work, and monitor repair progress across active shop bays."
      :breadcrumbs="[{ label: 'Operations', to: '/dashboard' }, { label: 'Workshop', to: '/appointments' }, { label: 'Repair Orders' }]"
    >
      <template #actions>
          <button v-if="canExport" class="motora-secondary-button" type="button" :disabled="!filteredOrders.length" @click="exportOrders">
            <span class="material-symbols-outlined text-[18px]">file_download</span>
            Export Orders
          </button>
          <button v-if="canCreate" class="motora-primary-button" type="button" @click="openCreateOrder">
            <span class="material-symbols-outlined text-[18px]">add</span>
            New Repair Order
          </button>
      </template>
    </PageHeader>

    <section class="mb-space-lg grid grid-cols-2 gap-space-md md:grid-cols-3 xl:grid-cols-5" aria-label="Repair order statistics">
      <article
        v-for="card in statisticCards"
        :key="card.label"
        class="flex min-h-32 flex-col justify-between rounded-xl bg-surface-container-lowest p-space-md shadow-sm"
      >
        <div class="mb-space-xs flex items-center justify-between gap-space-xs text-label-sm font-semibold uppercase tracking-wider text-outline">
          <span>{{ card.label }}</span>
          <span class="flex h-7 w-7 shrink-0 items-center justify-center rounded-lg" :class="card.iconClass">
            <span class="material-symbols-outlined text-[16px]">{{ card.icon }}</span>
          </span>
        </div>
        <div>
          <p class="text-headline-lg font-semibold tracking-tight text-on-surface">{{ card.value }}</p>
          <p class="mt-0.5 text-label-sm text-secondary">{{ card.note }}</p>
        </div>
      </article>
      <p v-if="statisticsError" class="col-span-full flex flex-wrap items-center gap-space-sm text-body-sm text-error" role="alert">
        {{ statisticsError }}
        <button class="font-semibold underline" type="button" :disabled="statisticsLoading" @click="loadRepairOrderStatistics">Retry</button>
      </p>
    </section>

    <section class="mb-space-md rounded-xl bg-surface-container-lowest p-space-md shadow-sm" aria-label="Filter repair orders">
      <div class="flex flex-col items-stretch justify-between gap-space-md lg:flex-row lg:items-center">
        <label class="relative min-w-0 flex-1 lg:min-w-[280px]">
          <span class="material-symbols-outlined pointer-events-none absolute left-3 top-2.5 text-[18px] text-outline">search</span>
          <input
            v-model="searchTerm"
            class="h-9 w-full rounded-lg bg-surface-container-low pl-9 pr-3 text-body-sm text-on-surface placeholder:text-outline transition-all focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20"
            placeholder="Search order number, license plate, vehicle, or customer..."
            type="search"
            aria-label="Search repair orders"
          />
        </label>

        <div class="flex flex-wrap items-center gap-space-xs">
          <label class="relative">
            <span class="sr-only">Filter by status</span>
            <select
              v-model="statusFilter"
              class="h-9 min-w-36 appearance-none rounded-lg bg-surface-container-low py-0 pl-space-sm pr-8 text-label-lg text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20"
              aria-label="Filter by status"
            >
              <option value="">All statuses</option>
              <option v-for="status in statuses" :key="status" :value="status">{{ status }}</option>
            </select>
            <span class="material-symbols-outlined pointer-events-none absolute right-2 top-1/2 -translate-y-1/2 text-[18px] text-secondary">unfold_more</span>
          </label>

          <label class="flex h-9 items-center gap-1 rounded-lg bg-surface-container-low px-2 text-label-sm text-outline">
            <span class="material-symbols-outlined text-[16px]">calendar_today</span>
            <span class="sr-only">Created from</span>
            <input v-model="dateFrom" class="w-28 bg-transparent text-label-sm text-on-surface focus:outline-none" type="date" aria-label="Created from" />
            <span aria-hidden="true">→</span>
            <span class="sr-only">Created through</span>
            <input v-model="dateTo" class="w-28 bg-transparent text-label-sm text-on-surface focus:outline-none" type="date" aria-label="Created through" />
          </label>

          <button
            class="flex h-9 items-center gap-1 rounded-lg bg-surface-container-low px-space-sm text-label-lg text-on-surface-variant transition-colors hover:bg-surface-container-high hover:text-on-surface"
            title="Clear filters"
            type="button"
            @click="clearFilters"
          >
            <span class="material-symbols-outlined text-[16px]">restart_alt</span>
            Clear Filters
          </button>
        </div>
      </div>
      <div class="mt-space-sm flex flex-wrap items-center justify-between gap-space-sm border-t border-outline-variant/20 pt-space-sm text-label-sm text-outline">
        <span>
          Showing <strong class="text-on-surface">{{ visibleOrderRange.first }} - {{ visibleOrderRange.last }}</strong>
          of <strong class="text-on-surface">{{ ordersTotalCount }}</strong>
        </span>
        <span v-if="hasFilters" class="text-secondary">Filtered repair orders</span>
      </div>
    </section>

    <section class="overflow-hidden rounded-xl bg-surface-container-lowest shadow-sm" aria-label="Repair order list">
      <div v-if="ordersLoading" class="flex min-h-56 items-center justify-center gap-2 text-body-sm text-secondary" role="status">
        <span class="material-symbols-outlined animate-spin text-[20px]">progress_activity</span>
        Loading repair orders
      </div>
      <div v-else-if="ordersError" class="flex min-h-56 flex-col items-center justify-center px-space-md text-center" role="alert">
        <span class="material-symbols-outlined mb-space-sm text-3xl text-error">cloud_off</span>
        <p class="text-body-sm text-error">{{ ordersError }}</p>
        <button class="mt-space-md text-label-lg font-medium text-primary hover:underline" type="button" @click="loadRepairOrders()">Retry</button>
      </div>
      <ScrollableTable v-else-if="filteredOrders.length">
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
              <th class="px-space-md text-right">Actions</th>
            </tr>
          </thead>
          <tbody class="divide-y divide-surface-container-high text-on-surface">
            <tr v-for="order in filteredOrders" :key="order.id || order.number" class="h-14 transition-colors hover:bg-surface-container-low">
              <td class="px-space-md">
                <button
                  v-if="order.status === 'Accepted' && !order.isCompleted && canEdit"
                  class="whitespace-nowrap rounded font-mono text-label-lg font-semibold text-primary underline decoration-primary/30 underline-offset-4 transition-colors hover:text-primary-container focus:outline-none focus:ring-2 focus:ring-primary/30"
                  type="button"
                  :aria-label="`Assign employees for ${order.number}`"
                  @click.stop="openAssignmentPage(order)"
                >{{ order.number }}</button>
                <span v-else class="whitespace-nowrap font-mono text-label-lg font-semibold text-primary">{{ order.number }}</span>
              </td>
              <td class="px-space-md">
                <div class="flex min-w-48 flex-col">
                  <span class="font-mono text-label-sm text-secondary">{{ order.plate }}</span>
                  <span class="whitespace-nowrap text-label-lg font-medium">{{ order.vehicle }}</span>
                </div>
              </td>
              <td class="px-space-md">
                <div class="flex min-w-40 flex-col">
                  <span class="whitespace-nowrap text-label-lg font-medium">{{ order.customer }}</span>
                  <span class="whitespace-nowrap text-label-sm text-secondary">{{ order.phone }}</span>
                </div>
              </td>
              <td class="px-space-md">
                <span class="inline-flex items-center gap-1.5 whitespace-nowrap text-label-md text-on-surface-variant">
                  <span class="material-symbols-outlined text-[16px]" :class="order.inspectionLinked ? 'text-tertiary' : 'text-outline'">{{ order.inspectionLinked ? 'fact_check' : 'link_off' }}</span>
                  {{ order.inspection }}
                </span>
              </td>
              <td class="px-space-md whitespace-nowrap text-label-md text-on-surface-variant">
                <button
                  class="rounded px-1 py-0.5 underline decoration-outline-variant underline-offset-2 transition-colors hover:bg-primary-fixed/30 hover:text-primary disabled:cursor-default disabled:no-underline disabled:hover:bg-transparent disabled:hover:text-on-surface-variant"
                  type="button"
                  :disabled="!order.partItems.length"
                  :aria-label="`View ${order.parts} parts for ${order.number}`"
                  @click.stop="openLineItems(order, 'parts')"
                >{{ order.parts }} {{ order.parts === 1 ? 'part' : 'parts' }}</button>
              </td>
              <td class="px-space-md whitespace-nowrap text-label-md text-on-surface-variant">
                <button
                  class="rounded px-1 py-0.5 underline decoration-outline-variant underline-offset-2 transition-colors hover:bg-primary-fixed/30 hover:text-primary disabled:cursor-default disabled:no-underline disabled:hover:bg-transparent disabled:hover:text-on-surface-variant"
                  type="button"
                  :disabled="!order.serviceItems.length"
                  :aria-label="`View ${order.services} services for ${order.number}`"
                  @click.stop="openLineItems(order, 'services')"
                >{{ order.services }} {{ order.services === 1 ? 'service' : 'services' }}</button>
              </td>
              <td class="px-space-md whitespace-nowrap text-label-md text-on-surface-variant">
                <button
                  class="rounded px-1 py-0.5 underline decoration-outline-variant underline-offset-2 transition-colors hover:bg-primary-fixed/30 hover:text-primary disabled:cursor-default disabled:no-underline disabled:hover:bg-transparent disabled:hover:text-on-surface-variant"
                  type="button"
                  :disabled="!order.damageImages.length"
                  :aria-label="`View ${order.damageImages.length} damage images for ${order.number}`"
                  @click.stop="openDamageImages(order)"
                >{{ order.damageImages.length }} {{ order.damageImages.length === 1 ? 'image' : 'images' }}</button>
              </td>
              <td class="px-space-md text-right font-mono text-label-lg font-medium">{{ order.total }}</td>
              <td class="px-space-md">
                <span class="inline-flex whitespace-nowrap rounded-full px-2 py-1 text-label-sm font-semibold" :class="statusClass(order.status)">{{ order.status }}</span>
              </td>
              <td class="px-space-md whitespace-nowrap text-label-md text-on-surface-variant">{{ order.createdAt }}</td>
              <td class="px-space-md">
                <div class="flex flex-wrap items-center justify-end gap-1">
                  <button
                    v-if="order.isCompleted && order.invoiceId && canViewInvoice"
                    class="flex h-8 w-8 items-center justify-center rounded-lg text-on-surface-variant transition-colors hover:bg-surface-container-high disabled:cursor-not-allowed disabled:opacity-50"
                    :disabled="invoiceLoadingOrderId === order.id"
                    :title="`View invoice for ${order.number}`"
                    :aria-label="`View invoice for ${order.number}`"
                    type="button"
                    @click.stop="openRepairOrderInvoice(order)"
                  >
                    <span v-if="invoiceLoadingOrderId === order.id" class="material-symbols-outlined animate-spin text-[18px]">progress_activity</span>
                    <span v-else class="material-symbols-outlined text-[18px]">receipt_long</span>
                  </button>
                  <template v-else>
                  <RouterLink
                    v-if="order.status === 'Accepted'"
                    class="inline-flex h-9 items-center gap-1.5 rounded-lg border border-primary/15 bg-primary-fixed/40 px-2.5 text-label-sm font-semibold text-primary transition-colors hover:border-primary/30 hover:bg-primary-fixed focus:outline-none focus:ring-2 focus:ring-primary/30"
                    :to="{ name: 'repair-order-assignment', params: { id: order.id } }"
                    :title="`View services and assigned employees for ${order.number}`"
                    :aria-label="`View services and assigned employees for ${order.number}`"
                    @click.stop
                  >
                    <span class="material-symbols-outlined text-[19px]">groups</span>
                    <span>Service Team</span>
                  </RouterLink>
                  <RouterLink
                    v-if="order.status === 'Accepted'"
                    class="inline-flex h-9 items-center gap-1.5 rounded-lg border border-secondary/20 bg-secondary-fixed/40 px-2.5 text-label-sm font-semibold text-on-secondary-fixed-variant transition-colors hover:border-secondary/35 hover:bg-secondary-fixed focus:outline-none focus:ring-2 focus:ring-secondary/30"
                    :to="{ name: 'repair-order-amendments', params: { repairOrderId: order.id } }"
                    :title="`View or manage amendments for ${order.number}`"
                    :aria-label="`View or manage amendments for ${order.number}`"
                    @click.stop
                  >
                    <span class="material-symbols-outlined text-[19px]">post_add</span>
                    Amendments
                  </RouterLink>
                  <button
                    v-if="order.status === 'Approval Pending' && canEdit"
                    class="flex h-8 w-8 items-center justify-center rounded-lg text-tertiary transition-colors hover:bg-tertiary-fixed/40 disabled:cursor-not-allowed disabled:opacity-40"
                    :disabled="statusChange !== null"
                    :title="`Accept ${order.number}`"
                    :aria-label="`Accept ${order.number}`"
                    type="button"
                    @click.stop="requestStatusChange(order, 2)"
                  >
                    <span v-if="statusChange?.orderId === order.id && statusChange.status === 2" class="material-symbols-outlined animate-spin text-[18px]">progress_activity</span>
                    <span v-else class="material-symbols-outlined text-[18px]">check</span>
                  </button>
                  <button
                    v-if="order.status === 'Approval Pending' && canEdit"
                    class="flex h-8 w-8 items-center justify-center rounded-lg text-error transition-colors hover:bg-error-container disabled:cursor-not-allowed disabled:opacity-40"
                    :disabled="statusChange !== null"
                    :title="`Reject ${order.number}`"
                    :aria-label="`Reject ${order.number}`"
                    type="button"
                    @click.stop="requestStatusChange(order, 3)"
                  >
                    <span v-if="statusChange?.orderId === order.id && statusChange.status === 3" class="material-symbols-outlined animate-spin text-[18px]">progress_activity</span>
                    <span v-else class="material-symbols-outlined text-[18px]">close</span>
                  </button>
                  <button
                    v-if="order.status === 'Approval Pending' && canEdit"
                    class="flex h-8 w-8 items-center justify-center rounded-lg text-on-surface-variant transition-colors hover:bg-surface-container-high disabled:cursor-not-allowed disabled:opacity-40"
                    :disabled="statusChange !== null"
                    :title="`Cancel ${order.number}`"
                    :aria-label="`Cancel ${order.number}`"
                    type="button"
                    @click.stop="requestStatusChange(order, 4)"
                  >
                    <span v-if="statusChange?.orderId === order.id && statusChange.status === 4" class="material-symbols-outlined animate-spin text-[18px]">progress_activity</span>
                    <span v-else class="material-symbols-outlined text-[18px]">cancel</span>
                  </button>
                  <button
                    v-if="order.status === 'Approval Pending' && canEdit"
                    class="flex h-8 w-8 items-center justify-center rounded-lg text-on-surface-variant transition-colors hover:bg-surface-container-high"
                    title="Edit Order"
                    type="button"
                    @click.stop="openEditOrder(order)"
                  >
                    <span class="material-symbols-outlined text-[18px]">edit</span>
                  </button>
                  <button
                    v-else-if="order.status === 'Accepted' && (completedRepairOrderIds.has(order.id) ? canViewInvoice : canCompleteRepair)"
                    class="flex h-8 w-8 items-center justify-center rounded-lg text-on-surface-variant transition-colors hover:bg-surface-container-high disabled:cursor-not-allowed disabled:opacity-50"
                    :disabled="completionSubmitting || invoiceLoadingOrderId === order.id"
                    :title="completedRepairOrderIds.has(order.id) ? `View invoice for ${order.number}` : `Complete repair and create invoice for ${order.number}`"
                    :aria-label="completedRepairOrderIds.has(order.id) ? `View invoice for ${order.number}` : `Complete repair and create invoice for ${order.number}`"
                    type="button"
                    @click.stop="completedRepairOrderIds.has(order.id) ? openRepairOrderInvoice(order) : openCompletionConfirmation(order)"
                  >
                    <span v-if="invoiceLoadingOrderId === order.id" class="material-symbols-outlined animate-spin text-[18px]">progress_activity</span>
                    <span v-else class="material-symbols-outlined text-[18px]">{{ completedRepairOrderIds.has(order.id) ? 'receipt_long' : 'print' }}</span>
                  </button>
                  </template>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </ScrollableTable>
      <div v-else class="flex min-h-56 flex-col items-center justify-center px-space-md text-center">
        <span class="material-symbols-outlined mb-space-sm text-3xl text-outline">search_off</span>
        <h2 class="text-headline-md font-semibold text-on-surface">No repair orders found</h2>
        <p class="mt-1 text-body-sm text-secondary">Try changing your search or clearing the filters.</p>
        <button v-if="hasFilters" class="mt-space-md text-label-lg font-medium text-primary hover:underline" type="button" @click="clearFilters">Clear filters</button>
      </div>

      <footer class="flex flex-col justify-between gap-space-md border-t border-outline-variant/20 bg-surface-container-lowest p-space-md sm:flex-row sm:items-center">
        <div class="flex flex-wrap items-center gap-space-md text-body-sm text-on-surface-variant">
          <span>Showing <strong class="text-on-surface">{{ visibleOrderRange.first }} - {{ visibleOrderRange.last }}</strong> of <strong class="text-on-surface">{{ ordersTotalCount }}</strong></span>
          <span class="hidden h-4 w-px bg-surface-container-highest sm:block"></span>
          <label class="flex items-center gap-space-xs">
            <span>Rows per page:</span>
            <select v-model.number="pageSize" class="rounded bg-surface-container-low px-2 py-1 text-label-md text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20" aria-label="Rows per page">
              <option :value="8">8</option>
              <option :value="16">16</option>
              <option :value="32">32</option>
            </select>
          </label>
        </div>
        <nav class="flex items-center gap-1" aria-label="Pagination">
          <button class="flex h-8 w-8 items-center justify-center rounded-lg bg-surface-container-low text-outline transition-colors hover:bg-surface-container-high disabled:opacity-40" type="button" aria-label="First repair orders page" :disabled="pageNumber <= 1 || ordersLoading" @click="loadRepairOrders(1)">
            <span class="material-symbols-outlined text-[18px]">first_page</span>
          </button>
          <button class="flex h-8 w-8 items-center justify-center rounded-lg bg-surface-container-low text-outline transition-colors hover:bg-surface-container-high disabled:opacity-40" type="button" aria-label="Previous page" :disabled="pageNumber <= 1 || ordersLoading" @click="loadRepairOrders(pageNumber - 1)">
            <span class="material-symbols-outlined text-[18px]">chevron_left</span>
          </button>
          <template v-for="item in paginationItems" :key="item.type === 'page' ? item.value : item.key">
            <button
              v-if="item.type === 'page'"
              class="flex h-8 w-8 items-center justify-center rounded-lg text-label-md transition-colors disabled:opacity-50"
              :class="item.value === pageNumber ? 'bg-primary-container font-semibold text-on-primary shadow-sm' : 'bg-surface-container-low text-on-surface hover:bg-surface-container-high'"
              type="button"
              :aria-current="item.value === pageNumber ? 'page' : undefined"
              :disabled="ordersLoading"
              @click="loadRepairOrders(item.value)"
            >{{ item.value }}</button>
            <span v-else class="px-1 text-secondary" aria-hidden="true">…</span>
          </template>
          <button class="flex h-8 w-8 items-center justify-center rounded-lg bg-surface-container-low text-on-surface transition-colors hover:bg-surface-container-high disabled:opacity-40" type="button" aria-label="Next page" :disabled="pageNumber >= totalPages || ordersLoading" @click="loadRepairOrders(pageNumber + 1)">
            <span class="material-symbols-outlined text-[18px]">chevron_right</span>
          </button>
          <button class="flex h-8 w-8 items-center justify-center rounded-lg bg-surface-container-low text-on-surface transition-colors hover:bg-surface-container-high disabled:opacity-40" type="button" aria-label="Last repair orders page" :disabled="pageNumber >= totalPages || ordersLoading" @click="loadRepairOrders(totalPages)">
            <span class="material-symbols-outlined text-[18px]">last_page</span>
          </button>
        </nav>
      </footer>
    </section>

    <Teleport to="body">
      <div
        v-if="assignmentOrder && canEdit"
        class="fixed inset-0 z-[100] flex items-center justify-center bg-on-surface/40 p-space-md backdrop-blur-sm"
        role="dialog"
        aria-modal="true"
        aria-labelledby="repair-order-assignment-title"
        @click.self="closeServiceAssignment"
        @keydown.esc.stop.prevent="closeServiceAssignment"
      >
        <section class="flex max-h-[90vh] w-full max-w-2xl flex-col overflow-hidden rounded-xl bg-surface-container-lowest shadow-2xl">
          <header class="border-b border-outline-variant/30 px-space-lg py-space-md">
            <div class="mb-space-sm flex h-11 w-11 items-center justify-center rounded-full bg-tertiary-fixed/60 text-tertiary">
              <span class="material-symbols-outlined">group_add</span>
            </div>
            <h2 id="repair-order-assignment-title" class="text-headline-md font-semibold text-on-surface">
              {{ assignmentOrder.serviceItems.length ? 'Assign employees before accepting' : 'Accept this repair order?' }}
            </h2>
            <p class="mt-1 text-body-sm text-secondary">
              {{ assignmentOrder.serviceItems.length
                ? `${assignmentOrder.number} · Assign at least one active employee to every service.`
                : `${assignmentOrder.number} · This repair order has no services to assign. Confirm to accept it.` }}
            </p>
          </header>

          <div class="space-y-space-md overflow-y-auto p-space-lg">
            <div v-if="assignmentError" class="flex items-center justify-between gap-space-sm rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
              <span>{{ assignmentError }}</span>
              <button class="shrink-0 font-semibold underline" type="button" :disabled="assignmentLoading || statusChange" @click="loadAssignmentEmployees">Retry</button>
            </div>
            <p v-if="acceptError" class="rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">{{ acceptError }}</p>
            <div v-if="assignmentLoading || assignmentServicesLoading" class="flex min-h-28 items-center justify-center gap-2 text-body-sm text-secondary" role="status">
              <span class="material-symbols-outlined animate-spin">progress_activity</span>Loading employees and service labor hours...
            </div>
            <template v-else-if="assignmentOrder.serviceItems.length">
              <p v-if="!assignmentEmployees.length && !assignmentError" class="rounded-lg bg-surface-container-low p-space-md text-body-sm text-secondary">
                No active employees are available to assign.
              </p>
              <article v-for="service in assignmentOrder.serviceItems" :key="service.id" class="rounded-lg border border-outline-variant/40 bg-surface-container-low p-space-md">
                <div class="flex flex-col justify-between gap-space-sm sm:flex-row sm:items-start">
                  <div>
                    <h3 class="text-label-lg font-semibold text-on-surface">{{ service.name }} <span class="font-normal text-secondary">× {{ service.quantity }}</span></h3>
                    <p class="mt-1 text-label-md text-secondary">
                      Standard labor hours:
                      <strong v-if="service.standardLaborHours != null" class="font-mono text-on-surface">{{ formatAssignmentHours(service.standardLaborHours) }} h</strong>
                      <strong v-else class="font-medium text-error">Unavailable</strong>
                    </p>
                  </div>
                  <span v-if="service.standardLaborHours != null" class="rounded-full px-2 py-1 text-label-sm font-semibold" :class="serviceAssignmentTotal(service) >= service.standardLaborHours ? 'bg-tertiary-fixed/50 text-tertiary' : 'bg-secondary-container text-on-secondary-fixed'">
                    {{ serviceAssignmentTotal(service) >= service.standardLaborHours ? 'Fully allocated' : `${formatAssignmentHours(serviceRemainingHours(service))} hours remaining` }}
                  </span>
                </div>

                <div class="mt-space-md space-y-space-sm">
                  <div v-for="(assignment, index) in serviceEmployeeAssignments[service.id]" :key="assignment.key" class="grid grid-cols-1 items-end gap-space-sm rounded-lg bg-surface-container-lowest p-space-sm sm:grid-cols-[minmax(0,1fr)_8rem_auto]">
                    <label class="text-label-md font-medium text-on-surface">
                      Employee
                      <select v-model.number="assignment.employeeId" class="mt-1 h-9 w-full rounded-lg border border-outline-variant/40 bg-surface-container-low px-2 text-body-sm focus:outline-none focus:ring-2 focus:ring-primary/20" :aria-label="`Employee ${index + 1} for ${service.name}`" @change="setAssignmentEmployee(assignment); validateAssignmentService(service)">
                        <option :value="null" disabled>Select an employee</option>
                        <option v-for="employee in availableAssignmentEmployees(service, assignment)" :key="employee.id" :value="employee.id">{{ employee.name }} · {{ employee.role }}</option>
                      </select>
                      <span v-if="assignment.employeeId" class="mt-1 block text-label-sm text-secondary">{{ employeeCompensation(assignment) }}</span>
                    </label>
                    <label class="text-label-md font-medium text-on-surface">
                      Allocated hours
                      <input v-model.number="assignment.hours" class="mt-1 h-9 w-full rounded-lg border border-outline-variant/40 bg-surface-container-low px-2 font-mono text-body-sm focus:outline-none focus:ring-2 focus:ring-primary/20" type="number" min="0.01" step="0.01" :max="service.standardLaborHours || undefined" :aria-label="`Allocated hours for employee ${index + 1} on ${service.name}`" @input="validateAssignmentService(service)" />
                    </label>
                    <button class="flex h-9 items-center justify-center rounded-lg px-2 text-error transition-colors hover:bg-error-container" type="button" :aria-label="`Remove employee ${index + 1} from ${service.name}`" @click="removeServiceEmployee(service, index)">
                      <span class="material-symbols-outlined text-[18px]">delete</span>
                    </button>
                  </div>
                  <p v-if="service.assignmentError" class="text-label-md text-error" role="alert">{{ service.assignmentError }}</p>
                  <button class="inline-flex items-center gap-1 text-label-md font-semibold text-primary hover:text-primary-container disabled:cursor-not-allowed disabled:opacity-50" type="button" :disabled="assignmentLoading || !assignmentEmployees.length || service.standardLaborHours == null || serviceAssignmentTotal(service) >= service.standardLaborHours" @click="addServiceEmployee(service)">
                    <span class="material-symbols-outlined text-[18px]">person_add</span>Add employee to this service
                  </button>
                </div>
              </article>
              <p class="rounded-lg bg-secondary-container/40 px-space-md py-space-sm text-body-sm text-on-surface-variant">
                Allocate service hours across employees. An employee cannot be assigned twice to the same service, and total allocated hours cannot exceed the service standard.
              </p>
            </template>
          </div>

          <footer class="flex flex-col-reverse justify-end gap-space-sm border-t border-outline-variant/30 bg-surface-container-low p-space-md sm:flex-row">
            <button class="h-10 rounded-lg bg-surface-container-lowest px-space-md text-label-lg font-semibold text-on-surface hover:bg-surface-container-high disabled:opacity-50" type="button" :disabled="Boolean(statusChange)" @click="closeServiceAssignment">Cancel</button>
            <button class="inline-flex h-10 items-center justify-center gap-1.5 rounded-lg bg-tertiary px-space-md text-label-lg font-semibold text-on-tertiary disabled:cursor-not-allowed disabled:opacity-50" type="button" :disabled="Boolean(statusChange) || assignmentLoading || assignmentServicesLoading || Boolean(assignmentError) || !allServicesAssigned || (assignmentOrder.serviceItems.length > 0 && !assignmentEmployees.length)" @click="confirmAssignmentAccept">
              <span v-if="statusChange" class="material-symbols-outlined animate-spin text-[18px]">progress_activity</span>
              {{ statusChange ? 'Accepting...' : 'Accept Repair Order' }}
            </button>
          </footer>
        </section>
      </div>
    </Teleport>

    <Teleport to="body">
      <div
        v-if="statusConfirmation && canEdit"
        class="fixed inset-0 z-[100] flex items-center justify-center bg-inverse-surface/50 p-4 backdrop-blur-sm"
        role="dialog"
        aria-modal="true"
        aria-labelledby="repair-order-status-confirmation-title"
        aria-describedby="repair-order-status-confirmation-description"
        tabindex="-1"
        @click.self="closeStatusConfirmation"
        @keydown.esc.stop.prevent="closeStatusConfirmation"
      >
        <section class="w-full max-w-md rounded-xl bg-surface-container-lowest p-space-lg shadow-2xl">
          <div class="mb-space-md flex h-11 w-11 items-center justify-center rounded-full bg-error-container text-error">
            <span class="material-symbols-outlined">warning</span>
          </div>
          <h2 id="repair-order-status-confirmation-title" class="text-headline-md font-semibold text-on-surface">
            Confirm {{ normalizeOrderStatus(statusConfirmation.status) }}?
          </h2>
          <p id="repair-order-status-confirmation-description" class="mt-space-sm text-body-md text-secondary">
            You are about to {{ statusConfirmation.status === 2 ? 'accept' : statusConfirmation.status === 3 ? 'reject' : 'cancel' }}
            <strong class="text-on-surface">{{ statusConfirmation.orderNumber }}</strong>.
            This action cannot be undone.
          </p>
          <div class="mt-space-lg flex flex-col-reverse justify-end gap-space-sm sm:flex-row">
            <button
              class="h-10 rounded-lg bg-surface-container-low px-space-md text-label-lg font-semibold text-on-surface transition-colors hover:bg-surface-container-high disabled:opacity-50"
              type="button"
              :disabled="statusChange !== null"
              @click="closeStatusConfirmation"
            >Go back</button>
            <button
              class="h-10 rounded-lg bg-error px-space-md text-label-lg font-semibold text-on-error transition-colors hover:opacity-90 disabled:cursor-not-allowed disabled:opacity-50"
              type="button"
              :disabled="statusChange !== null"
              @click="confirmStatusChange"
            >{{ statusChange ? 'Updating...' : 'Yes, proceed' }}</button>
          </div>
        </section>
      </div>
    </Teleport>

    <Teleport to="body">
      <div
        v-if="completionConfirmation && canCompleteRepair"
        class="fixed inset-0 z-[110] flex items-center justify-center bg-inverse-surface/50 p-4 backdrop-blur-sm"
        role="dialog"
        aria-modal="true"
        aria-labelledby="repair-order-completion-title"
        aria-describedby="repair-order-completion-description"
        tabindex="-1"
        @click.self="closeCompletionConfirmation"
        @keydown.esc.stop.prevent="closeCompletionConfirmation"
      >
        <section class="w-full max-w-lg rounded-xl bg-surface-container-lowest p-space-lg shadow-2xl">
          <div class="mb-space-md flex h-11 w-11 items-center justify-center rounded-full bg-primary-fixed text-primary">
            <span class="material-symbols-outlined">receipt_long</span>
          </div>
          <h2 id="repair-order-completion-title" class="text-headline-md font-semibold text-on-surface">
            {{ completionConfirmation.invoiceCreated ? 'Load printable invoice?' : completionConfirmation.compensationFinalized ? 'Create invoice?' : completionConfirmation.repairCompleted ? 'Finalize employee compensation?' : 'Complete this repair order?' }}
          </h2>
          <p id="repair-order-completion-description" class="mt-space-sm text-body-md text-secondary">
            <template v-if="completionConfirmation.invoiceCreated">
              The invoice for <strong class="text-on-surface">{{ completionConfirmation.orderNumber }}</strong> has been created.
              Load its details to view and print it.
            </template>
            <template v-else-if="completionConfirmation.compensationFinalized">
              The repair is complete and employee compensation is finalized. Create the invoice for
              <strong class="text-on-surface">{{ completionConfirmation.orderNumber }}</strong>.
            </template>
            <template v-else-if="completionConfirmation.repairCompleted">
              The repair for <strong class="text-on-surface">{{ completionConfirmation.orderNumber }}</strong> is complete.
              Continue to finalize employee compensation.
            </template>
            <template v-else>
              Complete <strong class="text-on-surface">{{ completionConfirmation.orderNumber }}</strong>, finalize employee compensation,
              then create its invoice. This action cannot be undone.
            </template>
          </p>
          <p class="mt-space-sm rounded-lg bg-surface-container-low px-space-md py-space-sm text-body-sm text-secondary">
            Completion requires no active work sessions, pending additional-hours requests, or active stock reservations.
          </p>
          <p v-if="completionError" class="mt-space-md rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
            {{ completionError }}
          </p>
          <div class="mt-space-lg flex flex-col-reverse justify-end gap-space-sm sm:flex-row">
            <button
              class="h-10 rounded-lg bg-surface-container-low px-space-md text-label-lg font-semibold text-on-surface transition-colors hover:bg-surface-container-high disabled:opacity-50"
              type="button"
              :disabled="completionSubmitting"
              @click="closeCompletionConfirmation"
            >{{ completionError ? 'Close' : 'Go back' }}</button>
            <button
              class="inline-flex h-10 items-center justify-center gap-1.5 rounded-lg bg-primary-container px-space-md text-label-lg font-semibold text-on-primary transition-colors hover:bg-primary disabled:cursor-not-allowed disabled:opacity-50"
              type="button"
              :disabled="completionSubmitting"
              @click="confirmRepairOrderCompletion"
            >
              <span v-if="completionSubmitting" class="material-symbols-outlined animate-spin text-[18px]">progress_activity</span>
              {{ completionSubmitting ? 'Processing...' : completionConfirmation.invoiceCreated ? 'Load invoice' : completionConfirmation.compensationFinalized ? 'Create invoice' : completionConfirmation.repairCompleted ? 'Finalize compensation' : 'Complete, finalize & invoice' }}
            </button>
          </div>
        </section>
      </div>
    </Teleport>

    <Teleport to="body">
      <div
        v-if="invoiceDetails && canViewInvoice"
        class="repair-invoice-print-backdrop fixed inset-0 z-[120] flex items-start justify-center overflow-y-auto bg-inverse-surface/50 p-4 backdrop-blur-sm sm:p-8"
        role="dialog"
        aria-modal="true"
        aria-labelledby="repair-invoice-title"
        @click.self="closeRepairOrderInvoice"
        @keydown.esc.stop.prevent="closeRepairOrderInvoice"
      >
        <article class="repair-invoice-print relative my-auto w-full max-w-4xl rounded-xl bg-white p-6 text-slate-900 shadow-2xl sm:p-10">
          <div class="repair-invoice-no-print mb-6 flex justify-end gap-3">
            <button
              class="inline-flex h-10 items-center gap-2 rounded-lg bg-surface-container-low px-4 text-label-lg font-semibold text-on-surface hover:bg-surface-container-high"
              type="button"
              @click="closeRepairOrderInvoice"
            >
              <span class="material-symbols-outlined text-[18px]">close</span>
              Close
            </button>
            <button
              class="inline-flex h-10 items-center gap-2 rounded-lg bg-primary-container px-4 text-label-lg font-semibold text-on-primary hover:bg-primary"
              type="button"
              @click="printRepairOrderInvoice"
            >
              <span class="material-symbols-outlined text-[18px]">print</span>
              Print invoice
            </button>
          </div>

          <header class="flex flex-col justify-between gap-6 border-b border-slate-200 pb-6 sm:flex-row">
            <div class="flex items-start gap-4">
              <img
                v-if="invoiceDetails.workshopLogoUrl"
                :src="invoiceDetails.workshopLogoUrl"
                :alt="`${invoiceDetails.workshopName} logo`"
                class="h-16 w-16 rounded-lg object-contain"
              >
              <div>
                <h1 class="text-2xl font-bold">{{ invoiceDetails.workshopName }}</h1>
                <p v-if="invoiceDetails.workshopAddress" class="mt-1 text-sm text-slate-600">{{ invoiceDetails.workshopAddress }}</p>
                <p v-if="invoiceDetails.workshopPhoneNumber" class="text-sm text-slate-600">{{ invoiceDetails.workshopPhoneNumber }}</p>
              </div>
            </div>
            <div class="sm:text-right">
              <h2 id="repair-invoice-title" class="text-3xl font-bold uppercase tracking-wide">Invoice</h2>
              <p class="mt-2 text-sm"><span class="font-semibold">Invoice #:</span> {{ invoiceDetails.invoiceNumber }}</p>
              <p class="text-sm"><span class="font-semibold">Date:</span> {{ formatInvoiceDate(invoiceDetails.invoiceDate) }}</p>
              <p class="text-sm"><span class="font-semibold">Status:</span> {{ invoiceStatusLabel(invoiceDetails.status) }}</p>
            </div>
          </header>

          <section class="grid gap-6 border-b border-slate-200 py-6 sm:grid-cols-2">
            <div>
              <h3 class="mb-2 text-xs font-bold uppercase tracking-wider text-slate-500">Bill to</h3>
              <p class="font-semibold">{{ invoiceDetails.customerName }}</p>
              <p class="text-sm text-slate-600">{{ invoiceDetails.customerPhoneNumber }}</p>
              <p v-if="invoiceDetails.customerAddress" class="text-sm text-slate-600">{{ invoiceDetails.customerAddress }}</p>
            </div>
            <div>
              <h3 class="mb-2 text-xs font-bold uppercase tracking-wider text-slate-500">Vehicle</h3>
              <p class="font-semibold">{{ invoiceDetails.vehicleMake }} {{ invoiceDetails.vehicleModel }}</p>
              <p class="text-sm text-slate-600">Registration: {{ invoiceDetails.registrationNumber }}</p>
              <p v-if="invoiceDetails.vin" class="text-sm text-slate-600">VIN: {{ invoiceDetails.vin }}</p>
              <p v-if="invoiceDetails.mileageAtCheckIn != null" class="text-sm text-slate-600">Mileage: {{ formatConfiguredDistance(invoiceDetails.mileageAtCheckIn) }}</p>
            </div>
          </section>

          <template v-for="group in invoiceLineGroups" :key="group.title">
            <section v-if="group.lines.length" class="py-5">
              <h3 class="mb-3 text-base font-bold">{{ group.title }}</h3>
              <div class="overflow-x-auto">
                <table class="w-full border-collapse text-sm">
                  <thead>
                    <tr class="border-b border-slate-300 text-left text-slate-500">
                      <th class="py-2">Description</th>
                      <th class="py-2 text-right">Qty</th>
                      <th class="py-2 text-right">Unit price</th>
                      <th class="py-2 text-right">Total</th>
                    </tr>
                  </thead>
                  <tbody>
                    <tr v-for="(line, index) in group.lines" :key="`${group.title}-${index}`" class="border-b border-slate-100">
                      <td class="py-2">{{ line.description }}</td>
                      <td class="py-2 text-right">{{ line.quantity }}</td>
                      <td class="py-2 text-right">{{ formatCurrency(line.unitPrice) }}</td>
                      <td class="py-2 text-right">{{ formatCurrency(line.total) }}</td>
                    </tr>
                  </tbody>
                </table>
              </div>
            </section>
          </template>

          <section
            v-for="(amendment, amendmentIndex) in invoiceDetails.additionalAmendments || []"
            :key="`amendment-${amendmentIndex}`"
            class="border-t border-slate-200 py-5"
          >
            <h3 class="mb-1 text-base font-bold">Additional work</h3>
            <p v-if="amendment.reasonOrDescription" class="mb-3 text-sm text-slate-600">{{ amendment.reasonOrDescription }}</p>
            <template v-for="group in [{ title: 'Services', lines: amendment.services || [] }, { title: 'Parts', lines: amendment.parts || [] }]" :key="group.title">
              <div v-if="group.lines.length" class="mb-4 overflow-x-auto">
                <h4 class="mb-2 text-sm font-semibold">{{ group.title }}</h4>
                <table class="w-full border-collapse text-sm">
                  <thead>
                    <tr class="border-b border-slate-300 text-left text-slate-500">
                      <th class="py-2">Description</th>
                      <th class="py-2 text-right">Qty</th>
                      <th class="py-2 text-right">Unit price</th>
                      <th class="py-2 text-right">Total</th>
                    </tr>
                  </thead>
                  <tbody>
                    <tr v-for="(line, index) in group.lines" :key="`${group.title}-${index}`" class="border-b border-slate-100">
                      <td class="py-2">{{ line.description }}</td>
                      <td class="py-2 text-right">{{ line.quantity }}</td>
                      <td class="py-2 text-right">{{ formatCurrency(line.unitPrice) }}</td>
                      <td class="py-2 text-right">{{ formatCurrency(line.total) }}</td>
                    </tr>
                  </tbody>
                </table>
              </div>
            </template>
            <p class="mt-3 text-right text-sm font-semibold">Additional work subtotal: {{ formatCurrency(amendment.subtotal) }}</p>
          </section>

          <section class="ml-auto mt-6 w-full max-w-sm border-t border-slate-300 pt-4 text-sm">
            <div class="flex justify-between py-1"><span>Original services</span><span>{{ formatCurrency(invoiceDetails.originalServicesTotal) }}</span></div>
            <div class="flex justify-between py-1"><span>Original parts</span><span>{{ formatCurrency(invoiceDetails.originalPartsTotal) }}</span></div>
            <div class="flex justify-between py-1"><span>Additional services</span><span>{{ formatCurrency(invoiceDetails.additionalServicesTotal) }}</span></div>
            <div class="flex justify-between py-1"><span>Additional parts</span><span>{{ formatCurrency(invoiceDetails.additionalPartsTotal) }}</span></div>
            <div class="mt-2 flex justify-between border-t border-slate-300 pt-3 text-lg font-bold"><span>Total</span><span>{{ formatCurrency(invoiceDetails.totalAmount) }}</span></div>
            <div class="flex justify-between py-1"><span>Amount paid</span><span>{{ formatCurrency(invoiceDetails.amountPaid) }}</span></div>
            <div class="flex justify-between py-1 font-semibold"><span>Balance due</span><span>{{ formatCurrency(invoiceDetails.totalAmount - invoiceDetails.amountPaid) }}</span></div>
          </section>
          <p class="mt-8 border-t border-slate-200 pt-4 text-center text-xs text-slate-500">Thank you for choosing {{ invoiceDetails.workshopName }}.</p>
        </article>
      </div>
    </Teleport>

    <Teleport to="body">
      <div
        v-if="lineItemsModal"
        class="fixed inset-0 z-[90] flex items-center justify-center bg-inverse-surface/40 p-4 backdrop-blur-sm"
        role="dialog"
        aria-modal="true"
        aria-labelledby="repair-order-items-title"
        tabindex="-1"
        @click.self="closeLineItems"
        @keydown.esc.stop.prevent="closeLineItems"
      >
        <section class="flex max-h-[85vh] w-full max-w-xl flex-col overflow-hidden rounded-xl bg-surface-container-lowest shadow-2xl">
          <header class="flex items-center justify-between gap-space-md border-b border-outline-variant/30 bg-surface-container-low p-space-lg">
            <div>
              <h2 id="repair-order-items-title" class="text-headline-md font-semibold text-on-surface">{{ lineItemsModal.title }}</h2>
              <p class="mt-0.5 text-body-sm text-secondary">{{ lineItemsModal.orderNumber }}</p>
            </div>
            <button class="rounded-lg p-1 text-secondary transition-colors hover:bg-surface-container hover:text-on-surface" type="button" aria-label="Close item details" @click="closeLineItems">
              <span class="material-symbols-outlined">close</span>
            </button>
          </header>
          <div class="overflow-y-auto p-space-lg">
            <div v-if="lineItemsModal.items.length" class="space-y-space-sm">
              <article v-for="item in lineItemsModal.items" :key="item.id" class="rounded-lg bg-surface-container-low p-space-md">
                <div class="flex flex-wrap items-start justify-between gap-space-sm">
                  <div>
                    <h3 class="text-label-lg font-semibold text-on-surface">{{ lineItemName(item, lineItemsModal.type) }}</h3>
                    <p class="mt-0.5 text-label-sm text-secondary">Quantity: {{ item.quantity }}</p>
                  </div>
                  <span class="font-mono text-label-lg font-semibold text-on-surface">{{ formatCurrency(item.totalPrice) }}</span>
                </div>
                <p class="mt-space-sm text-label-sm text-secondary">Unit price: {{ formatCurrency(item.unitPrice) }}</p>
              </article>
            </div>
            <p v-else class="py-space-lg text-center text-body-sm text-secondary">No {{ lineItemsModal.type }} on this repair order.</p>
          </div>
          <footer class="flex items-center justify-between border-t border-outline-variant/30 bg-surface-container-low px-space-lg py-space-md">
            <span class="text-label-md text-secondary">{{ lineItemsModal.items.length }} {{ lineItemsModal.items.length === 1 ? 'item' : 'items' }}</span>
            <span class="font-mono text-label-lg font-semibold text-on-surface">Total: {{ formatCurrency(lineItemsTotal) }}</span>
          </footer>
        </section>
      </div>
    </Teleport>

    <Teleport to="body">
      <div
        v-if="damageImagesModal"
        class="fixed inset-0 z-[90] flex items-center justify-center bg-inverse-surface/40 p-4 backdrop-blur-sm"
        role="dialog"
        aria-modal="true"
        aria-labelledby="repair-order-damage-images-title"
        tabindex="-1"
        @click.self="closeDamageImages"
        @keydown.esc.stop.prevent="closeDamageImages"
      >
        <section class="flex max-h-[85vh] w-full max-w-3xl flex-col overflow-hidden rounded-xl bg-surface-container-lowest shadow-2xl">
          <header class="flex items-center justify-between gap-space-md border-b border-outline-variant/30 bg-surface-container-low p-space-lg">
            <div>
              <h2 id="repair-order-damage-images-title" class="text-headline-md font-semibold text-on-surface">Damage Images ({{ damageImagesModal.images.length }})</h2>
              <p class="mt-0.5 text-body-sm text-secondary">{{ damageImagesModal.orderNumber }}</p>
            </div>
            <button class="rounded-lg p-1 text-secondary transition-colors hover:bg-surface-container hover:text-on-surface" type="button" aria-label="Close damage images" @click="closeDamageImages">
              <span class="material-symbols-outlined">close</span>
            </button>
          </header>
          <div class="overflow-y-auto p-space-lg">
            <div v-if="damageImagesModal.images.length" class="grid grid-cols-2 gap-space-sm sm:grid-cols-3">
              <a
                v-for="(image, index) in damageImagesModal.images"
                :key="image.url"
                class="group aspect-square overflow-hidden rounded-lg bg-surface-container-low ring-1 ring-outline-variant/40"
                :href="image.url"
                target="_blank"
                rel="noopener noreferrer"
                :aria-label="`Open damage image ${index + 1} in a new tab`"
              >
                <img :src="image.url" :alt="`Damage image ${index + 1}`" class="h-full w-full object-cover transition-transform duration-200 group-hover:scale-105" loading="lazy" />
              </a>
            </div>
            <p v-else class="py-space-lg text-center text-body-sm text-secondary">No damage images on this repair order.</p>
          </div>
        </section>
      </div>
    </Teleport>

    <Teleport to="body">
      <div v-if="createOpen && (isEditing ? canEdit : canCreate)" class="fixed inset-0 z-[80] flex items-center justify-center bg-slate-900/50 p-2 backdrop-blur-[2px] sm:p-5" @click.self="closeCreateOrder">
        <section class="flex max-h-[calc(100vh-1rem)] w-full max-w-6xl flex-col overflow-hidden rounded-2xl border border-slate-200 bg-surface-container-lowest shadow-2xl sm:max-h-[calc(100vh-2.5rem)]" role="dialog" aria-modal="true" aria-labelledby="create-order-title">
          <header class="flex items-center justify-between border-b border-outline-variant/30 bg-surface-container-low px-space-md py-space-md sm:px-space-xl">
            <div class="min-w-0">
              <p class="text-label-sm font-semibold uppercase tracking-wider text-primary">Workshop</p>
              <h2 id="create-order-title" class="text-headline-md font-semibold text-on-surface">{{ isEditing ? `Edit ${editingOrder.number}` : 'New Repair Order' }}</h2>
              <p class="text-body-sm text-secondary">{{ isEditing ? 'Update parts and services. The vehicle inspection cannot be changed.' : 'Choose an inspection, confirm the work, and review the estimate.' }}</p>
            </div>
            <button class="flex h-9 w-9 shrink-0 items-center justify-center rounded-lg text-secondary transition-colors hover:bg-surface-container" type="button" aria-label="Close repair order form" :disabled="savingOrder" @click="closeCreateOrder">
              <span class="material-symbols-outlined">close</span>
            </button>
          </header>

          <nav class="flex items-center gap-space-sm overflow-x-auto border-b border-outline-variant/30 px-space-md py-space-md sm:px-space-xl" aria-label="Repair order steps">
            <template v-for="(step, index) in orderSteps" :key="step">
              <button
                class="flex shrink-0 items-center gap-space-xs text-label-md font-semibold transition-colors"
                :class="wizardStep === index + 1 ? 'text-primary' : wizardStep > index + 1 ? 'text-tertiary' : 'text-outline'"
                type="button"
                :disabled="index + 1 >= wizardStep || savingOrder || (isEditing && index === 0)"
                @click="wizardStep = index + 1"
              >
                <span class="flex h-6 w-6 items-center justify-center rounded-full text-label-sm" :class="wizardStep === index + 1 ? 'bg-primary text-on-primary' : wizardStep > index + 1 ? 'bg-tertiary-fixed text-on-tertiary-fixed-variant' : 'bg-surface-container-high text-secondary'">
                  {{ wizardStep > index + 1 ? '✓' : index + 1 }}
                </span>
                {{ step }}
              </button>
              <span v-if="index < orderSteps.length - 1" class="h-px min-w-4 flex-1 bg-outline-variant/50"></span>
            </template>
          </nav>

          <div class="flex-1 space-y-space-md overflow-y-auto p-space-md sm:p-space-xl">
            <p v-if="formError" class="rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">{{ formError }}</p>
            <p v-if="inspectionError || catalogError" class="flex flex-wrap items-center justify-between gap-space-sm rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
              <span>{{ inspectionError || catalogError }}</span>
              <button v-if="wizardStep === 1" class="shrink-0 font-semibold underline" type="button" :disabled="inspectionsLoading || inspectionDetailsLoading" @click="retryInspection">Retry</button>
              <button v-else class="shrink-0 font-semibold underline" type="button" :disabled="catalogLoading" @click="retryCatalog">Retry</button>
            </p>

            <template v-if="wizardStep === 1">
              <div>
                <h3 class="text-headline-sm font-semibold text-on-surface">Select a vehicle inspection</h3>
                <p class="mt-1 text-body-sm text-secondary">Search and select the inspection this repair order will be based on.</p>
              </div>
              <label class="relative block">
                <span class="material-symbols-outlined pointer-events-none absolute left-3 top-2.5 text-[18px] text-outline">search</span>
                <input
                  v-model="inspectionSearch"
                  class="h-9 w-full rounded-lg bg-surface-container-low pl-9 pr-3 text-body-sm text-on-surface placeholder:text-outline focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20"
                  type="search"
                  placeholder="Search inspection ID, vehicle, plate, customer, or mechanic..."
                  aria-label="Search vehicle inspections"
                />
              </label>
              <div class="overflow-hidden rounded-lg border border-outline-variant/40">
                <VehicleInspectionsTable
                  :inspections="orderInspections"
                  :loading="inspectionsLoading"
                  :selectable="true"
                  :selected-id="selectedInspection?.id || 0"
                  :page="inspectionPage"
                  :page-size="inspectionPageSize"
                  :page-size-options="[8, 20, 50]"
                  :total-count="inspectionTotalCount"
                  @select="selectOrderInspection"
                  @page-change="loadInspectionPage"
                  @page-size-change="setInspectionPageSize"
                />
              </div>

              <div v-if="selectedInspection" class="space-y-space-md rounded-xl border border-primary/20 bg-primary-fixed/20 p-space-md">
                <div class="flex flex-wrap items-start justify-between gap-space-md">
                  <div>
                    <p class="text-label-sm font-semibold uppercase tracking-wider text-primary">Selected inspection</p>
                    <h3 class="mt-1 text-headline-sm font-semibold text-on-surface">{{ selectedInspection.displayId }} · {{ selectedInspection.vehicle }}</h3>
                    <p class="mt-0.5 text-body-sm text-secondary">{{ selectedInspection.plate || 'Plate unavailable' }} · {{ selectedInspection.customer }} · {{ selectedInspection.dateLabel }} {{ selectedInspection.time }}</p>
                  </div>
                  <span v-if="inspectionDetailsLoading" class="inline-flex items-center gap-1.5 text-label-md text-primary">
                    <span class="material-symbols-outlined animate-spin text-[18px]">progress_activity</span>Loading inspection details
                  </span>
                </div>

                <div v-if="!inspectionDetailsLoading" class="grid gap-space-md lg:grid-cols-2">
                  <section class="rounded-lg bg-surface-container-lowest p-space-md">
                    <div class="mb-space-sm flex items-center justify-between">
                      <h4 class="flex items-center gap-1.5 text-label-lg font-semibold"><span class="material-symbols-outlined text-[18px] text-primary">inventory_2</span>Recommended parts</h4>
                      <span class="text-label-sm text-secondary">{{ selectedOrderParts.length }} selected</span>
                    </div>
                    <div v-if="selectedOrderParts.length" class="divide-y divide-outline-variant/30">
                      <div v-for="part in selectedOrderParts" :key="part.id" class="flex items-center justify-between gap-space-sm py-space-sm first:pt-0 last:pb-0">
                        <div class="min-w-0">
                          <span class="block truncate text-label-lg font-medium">{{ part.name }}</span>
                          <span class="text-label-sm text-secondary">{{ part.sku || `Part #${part.id}` }} · Qty {{ part.quantity }} · {{ formatCurrency(part.price) }} each</span>
                        </div>
                        <div class="flex shrink-0 items-center gap-space-sm">
                          <span class="font-mono text-label-md font-semibold">{{ formatCurrency(part.price * part.quantity) }}</span>
                          <button class="flex h-8 w-8 items-center justify-center rounded-lg text-error transition-colors hover:bg-error-container" type="button" :aria-label="`Remove ${part.name}`" @click="removeOrderPart(part.id)">
                            <span class="material-symbols-outlined text-[18px]">delete</span>
                          </button>
                        </div>
                      </div>
                    </div>
                    <p v-else class="text-body-sm text-secondary">No parts are recommended for this inspection.</p>
                  </section>

                  <section class="rounded-lg bg-surface-container-lowest p-space-md">
                    <div class="mb-space-sm flex items-center justify-between">
                      <h4 class="flex items-center gap-1.5 text-label-lg font-semibold"><span class="material-symbols-outlined text-[18px] text-primary">build</span>Recommended services</h4>
                      <span class="text-label-sm text-secondary">{{ selectedOrderServices.length }} selected</span>
                    </div>
                    <div v-if="selectedOrderServices.length" class="divide-y divide-outline-variant/30">
                      <div v-for="service in selectedOrderServices" :key="service.id" class="flex items-center justify-between gap-space-sm py-space-sm first:pt-0 last:pb-0">
                        <div class="min-w-0">
                          <span class="block truncate text-label-lg font-medium">{{ service.name }}</span>
                          <span class="font-mono text-label-sm text-secondary">SVC-{{ String(service.id).padStart(4, '0') }}</span>
                          <span v-if="service.standardLaborHours != null" class="block text-label-sm text-secondary">{{ service.standardLaborHours.toFixed(2) }} standard labor hours</span>
                        </div>
                        <div class="flex shrink-0 items-center gap-space-sm">
                          <span class="font-mono text-label-md font-semibold">{{ formatCurrency(service.price) }}</span>
                          <button class="flex h-8 w-8 items-center justify-center rounded-lg text-error transition-colors hover:bg-error-container" type="button" :aria-label="`Remove ${service.name}`" @click="removeOrderService(service.id)">
                            <span class="material-symbols-outlined text-[18px]">delete</span>
                          </button>
                        </div>
                      </div>
                    </div>
                    <p v-else class="text-body-sm text-secondary">No services are recommended for this inspection.</p>
                  </section>
                </div>
              </div>
            </template>

            <template v-else-if="wizardStep === 2">
              <div class="flex flex-wrap items-end justify-between gap-space-sm">
                <div>
                  <h3 class="text-headline-sm font-semibold text-on-surface">Select parts</h3>
                  <p class="mt-1 text-body-sm text-secondary">Add inventory parts to the inspection recommendations, or continue without adding any.</p>
                </div>
                <span class="rounded-full bg-primary-fixed/50 px-2.5 py-1 text-label-sm font-semibold text-primary">{{ selectedOrderParts.length }} selected</span>
              </div>
              <label class="relative block">
                <span class="material-symbols-outlined pointer-events-none absolute left-3 top-2.5 text-[18px] text-outline">search</span>
                <input v-model="partSearch" class="h-9 w-full rounded-lg bg-surface-container-low pl-9 pr-3 text-body-sm focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" type="search" placeholder="Search parts by name, SKU, or brand..." aria-label="Search parts" />
              </label>
              <div class="overflow-hidden rounded-lg border border-outline-variant/40">
                <InspectionPartsTable :parts="availableParts" :selections="partSelections" :loading="partsLoading" :compact="true" @toggle="setPartSelected" @quantity-change="setPartQuantity" />
                <div class="flex flex-col gap-space-sm border-t border-outline-variant/30 bg-surface-container-low px-space-md py-space-sm text-label-sm text-secondary sm:flex-row sm:items-center sm:justify-between">
                  <span>Showing {{ partsTotalCount ? (partsPage - 1) * catalogPageSize + 1 : 0 }}–{{ Math.min(partsPage * catalogPageSize, partsTotalCount) }} of {{ partsTotalCount }} parts</span>
                  <div class="flex items-center gap-space-sm">
                    <button class="font-medium text-primary disabled:opacity-40" type="button" aria-label="First parts page" :disabled="partsLoading || partsPage <= 1" @click="loadPartsPage(1)"><span class="material-symbols-outlined text-[18px]">first_page</span></button>
                    <button class="font-medium text-primary disabled:opacity-40" type="button" :disabled="partsLoading || partsPage <= 1" @click="loadPartsPage(partsPage - 1)">Previous</button>
                    <span>{{ partsPage }} / {{ partsPageCount }}</span>
                    <button class="font-medium text-primary disabled:opacity-40" type="button" :disabled="partsLoading || partsPage >= partsPageCount" @click="loadPartsPage(partsPage + 1)">Next</button>
                    <button class="font-medium text-primary disabled:opacity-40" type="button" aria-label="Last parts page" :disabled="partsLoading || partsPage >= partsPageCount" @click="loadPartsPage(partsPageCount)"><span class="material-symbols-outlined text-[18px]">last_page</span></button>
                  </div>
                </div>
              </div>
              <section class="rounded-xl border border-outline-variant/40 bg-surface-container-lowest p-space-md">
                <div class="mb-space-sm flex items-center justify-between">
                  <h4 class="text-label-lg font-semibold text-on-surface">Selected parts</h4>
                  <span class="text-label-sm text-secondary">{{ selectedOrderParts.length }} selected</span>
                </div>
                <div v-if="selectedOrderParts.length" class="divide-y divide-outline-variant/30">
                  <div v-for="part in selectedOrderParts" :key="part.id" class="flex flex-wrap items-center justify-between gap-space-sm py-space-sm first:pt-0 last:pb-0">
                    <div class="min-w-0">
                      <span class="block truncate text-label-lg font-medium">{{ part.name }}</span>
                      <span class="text-label-sm text-secondary">{{ formatCurrency(part.price) }} each</span>
                    </div>
                    <div class="flex items-center gap-space-sm">
                      <label class="flex items-center gap-1 text-label-sm text-secondary">
                        Qty
                        <input
                          class="w-16 rounded-lg bg-surface-container-low px-2 py-1 text-right text-label-md text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20"
                          type="number"
                          min="1"
                          :value="part.quantity"
                          :aria-label="`Quantity for ${part.name}`"
                          @input="setPartQuantity(part.id, $event.target.value)"
                        />
                      </label>
                      <span class="min-w-20 text-right font-mono text-label-md font-semibold">{{ formatCurrency(part.price * part.quantity) }}</span>
                      <button class="flex h-8 w-8 items-center justify-center rounded-lg text-error transition-colors hover:bg-error-container" type="button" :aria-label="`Remove ${part.name}`" @click="removeOrderPart(part.id)">
                        <span class="material-symbols-outlined text-[18px]">delete</span>
                      </button>
                    </div>
                  </div>
                </div>
                <p v-else class="text-body-sm text-secondary">No parts selected.</p>
              </section>
            </template>

            <template v-else-if="wizardStep === 3">
              <div class="flex flex-wrap items-end justify-between gap-space-sm">
                <div>
                  <h3 class="text-headline-sm font-semibold text-on-surface">Select services</h3>
                  <p class="mt-1 text-body-sm text-secondary">Choose additional workshop services, or continue without adding any.</p>
                </div>
                <span class="rounded-full bg-primary-fixed/50 px-2.5 py-1 text-label-sm font-semibold text-primary">{{ selectedOrderServices.length }} selected</span>
              </div>
              <label class="relative block">
                <span class="material-symbols-outlined pointer-events-none absolute left-3 top-2.5 text-[18px] text-outline">search</span>
                <input v-model="serviceSearch" class="h-9 w-full rounded-lg bg-surface-container-low pl-9 pr-3 text-body-sm focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" type="search" placeholder="Search services..." aria-label="Search services" />
              </label>
              <div class="overflow-hidden rounded-lg border border-outline-variant/40">
                <InspectionServicesTable :services="availableServices" :selections="serviceSelections" :loading="servicesLoading" :compact="true" @toggle="toggleOrderService" />
                <div class="flex flex-col gap-space-sm border-t border-outline-variant/30 bg-surface-container-low px-space-md py-space-sm text-label-sm text-secondary sm:flex-row sm:items-center sm:justify-between">
                  <span>Showing {{ servicesTotalCount ? (servicesPage - 1) * catalogPageSize + 1 : 0 }}–{{ Math.min(servicesPage * catalogPageSize, servicesTotalCount) }} of {{ servicesTotalCount }} services</span>
                  <div class="flex items-center gap-space-sm">
                    <button class="font-medium text-primary disabled:opacity-40" type="button" aria-label="First services page" :disabled="servicesLoading || servicesPage <= 1" @click="loadServicesPage(1)"><span class="material-symbols-outlined text-[18px]">first_page</span></button>
                    <button class="font-medium text-primary disabled:opacity-40" type="button" :disabled="servicesLoading || servicesPage <= 1" @click="loadServicesPage(servicesPage - 1)">Previous</button>
                    <span>{{ servicesPage }} / {{ servicesPageCount }}</span>
                    <button class="font-medium text-primary disabled:opacity-40" type="button" :disabled="servicesLoading || servicesPage >= servicesPageCount" @click="loadServicesPage(servicesPage + 1)">Next</button>
                    <button class="font-medium text-primary disabled:opacity-40" type="button" aria-label="Last services page" :disabled="servicesLoading || servicesPage >= servicesPageCount" @click="loadServicesPage(servicesPageCount)"><span class="material-symbols-outlined text-[18px]">last_page</span></button>
                  </div>
                </div>
              </div>
              <section class="rounded-xl border border-outline-variant/40 bg-surface-container-lowest p-space-md">
                <div class="mb-space-sm flex items-center justify-between">
                  <h4 class="text-label-lg font-semibold text-on-surface">Selected services</h4>
                  <span class="text-label-sm text-secondary">{{ selectedOrderServices.length }} selected</span>
                </div>
                <div v-if="selectedOrderServices.length" class="divide-y divide-outline-variant/30">
                  <div v-for="service in selectedOrderServices" :key="service.id" class="flex flex-wrap items-center justify-between gap-space-sm py-space-sm first:pt-0 last:pb-0">
                    <div class="min-w-0">
                      <span class="block truncate text-label-lg font-medium">{{ service.name }}</span>
                      <span class="text-label-sm text-secondary">{{ formatCurrency(service.price) }} each</span>
                    </div>
                    <div class="flex items-center gap-space-sm">
                      <label class="flex items-center gap-1 text-label-sm text-secondary">
                        Qty
                        <input
                          class="w-16 rounded-lg bg-surface-container-low px-2 py-1 text-right text-label-md text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20"
                          type="number"
                          min="1"
                          :value="service.quantity"
                          :aria-label="`Quantity for ${service.name}`"
                          @input="setServiceQuantity(service.id, $event.target.value)"
                        />
                      </label>
                      <span class="min-w-20 text-right font-mono text-label-md font-semibold">{{ formatCurrency(service.price * service.quantity) }}</span>
                      <button class="flex h-8 w-8 items-center justify-center rounded-lg text-error transition-colors hover:bg-error-container" type="button" :aria-label="`Remove ${service.name}`" @click="removeOrderService(service.id)">
                        <span class="material-symbols-outlined text-[18px]">delete</span>
                      </button>
                    </div>
                  </div>
                </div>
                <p v-else class="text-body-sm text-secondary">No services selected.</p>
              </section>
            </template>

            <template v-else>
              <div>
                <h3 class="text-headline-sm font-semibold text-on-surface">Review repair order</h3>
                <p class="mt-1 text-body-sm text-secondary">Confirm the inspection, selected work, and estimated total before creating the order.</p>
              </div>
              <div v-if="selectedInspection" class="rounded-xl border border-outline-variant/40 bg-surface-container-low p-space-md">
                <p class="text-label-sm font-semibold uppercase tracking-wider text-outline">Vehicle inspection</p>
                <div class="mt-1 flex flex-wrap items-center justify-between gap-space-sm">
                  <div>
                    <p class="font-label-lg font-semibold">{{ selectedInspection.displayId }} · {{ selectedInspection.vehicle }}</p>
                    <p class="text-body-sm text-secondary">{{ selectedInspection.plate || 'Plate unavailable' }} · {{ selectedInspection.customer }} · {{ selectedInspection.dateLabel }}</p>
                  </div>
                  <button v-if="!isEditing" class="text-label-md font-semibold text-primary hover:underline" type="button" @click="wizardStep = 1">Change</button>
                </div>
              </div>
              <div class="grid gap-space-md lg:grid-cols-2">
                <section class="overflow-hidden rounded-xl border border-outline-variant/40">
                  <h4 class="bg-surface-container-low px-space-md py-space-sm text-label-lg font-semibold">Parts</h4>
                  <div v-if="selectedOrderParts.length" class="divide-y divide-outline-variant/30">
                    <div v-for="part in selectedOrderParts" :key="part.id" class="flex items-center justify-between gap-space-sm px-space-md py-space-sm text-body-sm">
                      <span>{{ part.name }} <span class="text-secondary">× {{ part.quantity }}</span></span>
                      <span class="font-mono font-medium">{{ formatCurrency(part.price * part.quantity) }}</span>
                    </div>
                  </div>
                  <p v-else class="px-space-md py-space-md text-body-sm text-secondary">No parts selected.</p>
                  <div class="flex justify-between border-t border-outline-variant/30 px-space-md py-space-sm text-label-md font-semibold">
                    <span>Parts subtotal</span><span class="font-mono">{{ formatCurrency(partsSubtotal) }}</span>
                  </div>
                </section>
                <section class="overflow-hidden rounded-xl border border-outline-variant/40">
                  <h4 class="bg-surface-container-low px-space-md py-space-sm text-label-lg font-semibold">Services</h4>
                  <div v-if="selectedOrderServices.length" class="divide-y divide-outline-variant/30">
                    <div v-for="service in selectedOrderServices" :key="service.id" class="flex items-center justify-between gap-space-sm px-space-md py-space-sm text-body-sm">
                      <span>{{ service.name }} <span class="text-secondary">× {{ service.quantity }}</span></span><span class="font-mono font-medium">{{ formatCurrency(service.price * service.quantity) }}</span>
                    </div>
                  </div>
                  <p v-else class="px-space-md py-space-md text-body-sm text-secondary">No services selected.</p>
                  <div class="flex justify-between border-t border-outline-variant/30 px-space-md py-space-sm text-label-md font-semibold">
                    <span>Services subtotal</span><span class="font-mono">{{ formatCurrency(servicesSubtotal) }}</span>
                  </div>
                </section>
              </div>
              <div class="flex items-center justify-between rounded-xl bg-primary px-space-md py-space-md text-on-primary">
                <span class="text-label-lg font-semibold">Estimated total</span>
                <span class="font-mono text-headline-md font-semibold">{{ formatCurrency(orderTotal) }}</span>
              </div>
            </template>
          </div>

          <footer class="flex flex-col-reverse justify-between gap-space-sm border-t border-outline-variant/30 bg-surface-container-low px-space-md py-space-md sm:flex-row sm:items-center sm:px-space-xl">
            <button class="h-9 rounded-lg px-space-md text-label-lg font-medium text-secondary transition-colors hover:bg-surface-container disabled:opacity-40" type="button" :disabled="wizardStep === 1 || (isEditing && wizardStep === 2) || savingOrder" @click="wizardStep -= 1">
              Back
            </button>
            <div class="flex flex-col-reverse gap-space-sm sm:flex-row">
              <button class="h-9 rounded-lg bg-surface-container-lowest px-space-md text-label-lg font-medium text-on-surface transition-colors hover:bg-surface-container disabled:opacity-50" type="button" :disabled="savingOrder" @click="closeCreateOrder">Cancel</button>
              <button
                v-if="wizardStep < orderSteps.length"
                class="flex h-9 items-center justify-center gap-space-xs rounded-lg bg-primary-container px-space-md text-label-lg font-semibold text-on-primary transition-colors hover:bg-primary disabled:cursor-not-allowed disabled:opacity-50"
                type="button"
                :disabled="savingOrder || inspectionDetailsLoading || (wizardStep === 1 && (!selectedInspection || !inspectionDetailsReady))"
                @click="advanceOrderWizard"
              >
                Continue<span class="material-symbols-outlined text-[18px]">arrow_forward</span>
              </button>
              <button
                v-else
                class="flex h-9 items-center justify-center gap-space-xs rounded-lg bg-primary-container px-space-md text-label-lg font-semibold text-on-primary transition-colors hover:bg-primary disabled:cursor-not-allowed disabled:opacity-50"
                type="button"
                :disabled="savingOrder || !selectedInspection"
                @click="submitRepairOrder"
              >
                <span v-if="savingOrder" class="material-symbols-outlined animate-spin text-[18px]">progress_activity</span>
                <span v-else class="material-symbols-outlined text-[18px]">add_task</span>
                {{ savingOrder ? (isEditing ? 'Updating...' : 'Creating...') : (isEditing ? 'Save Changes' : 'Create Repair Order') }}
              </button>
            </div>
          </footer>
        </section>
      </div>
    </Teleport>
  </section>
</template>

<script setup>
import { computed, onBeforeUnmount, onMounted, reactive, ref, watch } from 'vue'
import { RouterLink, useRoute, useRouter } from 'vue-router'
import { getEmployees } from '../api/employees.js'
import { getInspectionParts, getVehicleInspection, getVehicleInspections, searchVehicleInspections } from '../api/vehicleInspections.js'
import { createRepairOrder, getRepairOrders, getRepairOrderStatistics, searchRepairOrders, updateRepairOrder, updateRepairOrderStatus } from '../api/repairOrders.js'
import {
  createRepairOrderInvoice,
  getRepairOrderInvoiceDetails,
  getRepairOrderInvoiceDetailsByRepairOrderId,
} from '../api/repairOrderInvoices.js'
import { getServices, searchServices } from '../api/services.js'
import { completeVehicleRepair, finalizeRepairOrderCompensation } from '../api/vehicleRepairs.js'
import InspectionPartsTable from '../components/inspections/InspectionPartsTable.vue'
import InspectionServicesTable from '../components/inspections/InspectionServicesTable.vue'
import VehicleInspectionsTable from '../components/inspections/VehicleInspectionsTable.vue'
import { toast } from '../composables/useToast.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'
import { downloadCsv } from '../utils/downloadCsv.js'
import {
  currentYearInTimeZone,
  dateKeyFromValue,
  formatDate as formatConfiguredDate,
  formatDateTime as formatConfiguredDateTime,
  formatTime as formatConfiguredTime,
  formatYear as formatConfiguredYear,
} from '../utils/dateTime.js'
import { formatCurrency as formatConfiguredCurrency, formatDistance as formatConfiguredDistance } from '../utils/format.js'
import PageHeader from '../components/ui/PageHeader.vue'

const route = useRoute()
const router = useRouter()
const { hasPermission } = useCurrentUser()
const canViewOrders = computed(() => hasPermission(PERMISSIONS.RepairOrdersView))
const canExport = computed(() => hasPermission(PERMISSIONS.RepairOrdersView))
const canCreate = computed(() => hasPermission(PERMISSIONS.RepairOrdersCreate))
const canEdit = computed(() => hasPermission(PERMISSIONS.RepairOrdersUpdate))
const canManageRepairs = computed(() => hasPermission(PERMISSIONS.VehicleRepairsManage))
const canCreateInvoice = computed(() => hasPermission(PERMISSIONS.InvoicesCreate))
const canViewInvoice = computed(() => hasPermission(PERMISSIONS.InvoicesView))
const canCompleteRepair = computed(() => canManageRepairs.value && canCreateInvoice.value)
const canViewEmployees = computed(() => hasPermission(PERMISSIONS.EmployeesView))
const canViewServices = computed(() => hasPermission(PERMISSIONS.ServicesView))
const canViewInspections = computed(() => hasPermission(PERMISSIONS.InspectionsView))
const canViewParts = computed(() => hasPermission(PERMISSIONS.PartsView))
const orderSteps = ['Inspection', 'Parts', 'Services', 'Review']
const createOpen = ref(false)
const editingOrder = ref(null)
const wizardStep = ref(1)
const savingOrder = ref(false)
const formError = ref('')
const inspectionError = ref('')
const partsError = ref('')
const servicesError = ref('')
const inspectionsLoading = ref(false)
const inspectionDetailsLoading = ref(false)
const inspectionDetailsReady = ref(false)
const partsLoading = ref(false)
const servicesLoading = ref(false)
const orderInspections = ref([])
const inspectionTotalCount = ref(0)
const inspectionPage = ref(1)
const inspectionPageSize = ref(8)
const inspectionSearch = ref('')
const selectedInspection = ref(null)
const availableParts = ref([])
const availableServices = ref([])
const partSelections = reactive({})
const serviceSelections = reactive({})
const partsPage = ref(1)
const partsTotalCount = ref(0)
const partSearch = ref('')
const servicesPage = ref(1)
const servicesTotalCount = ref(0)
const serviceSearch = ref('')
const catalogPageSize = 8
let inspectionRequestVersion = 0
let detailRequestVersion = 0
let partsRequestVersion = 0
let servicesRequestVersion = 0
let ordersRequestVersion = 0
let orderSearchTimer
let inspectionSearchTimer
let partSearchTimer
let serviceSearchTimer

const statuses = ['Approval Pending', 'Accepted', 'Rejected', 'Cancelled']
const searchTerm = ref('')
const statusFilter = ref('')
const dateFrom = ref('')
const dateTo = ref('')
const pageSize = ref(8)
const pageNumber = ref(1)
const orders = ref([])
const ordersTotalCount = ref(0)
const ordersLoading = ref(false)
const ordersError = ref('')
const statistics = ref(null)
const statisticsLoading = ref(false)
const statisticsError = ref('')
const lineItemsModal = ref(null)
const damageImagesModal = ref(null)
const statusConfirmation = ref(null)
const statusChange = ref(null)
const completionConfirmation = ref(null)
const completionSubmitting = ref(false)
const completionError = ref('')
const invoiceDetails = ref(null)
const invoiceLoadingOrderId = ref(null)
const invoiceLineGroups = computed(() => {
  const invoice = invoiceDetails.value
  if (!invoice) return []
  return [
    { title: 'Original services', lines: invoice.originalServices || [] },
    { title: 'Original parts', lines: invoice.originalParts || [] },
  ]
})
const repairCompletedRepairOrderIds = ref(new Set())
const compensationFinalizedRepairOrderIds = ref(new Set())
const invoiceCreatedRepairOrderIds = ref(new Set())
const completedRepairOrderIds = ref(new Set())
const assignmentOrder = ref(null)
const assignmentEmployees = ref([])
const assignmentLoading = ref(false)
const assignmentError = ref('')
const assignmentServicesLoading = ref(false)
const acceptError = ref('')
const serviceEmployeeAssignments = reactive({})
let assignmentRequestVersion = 0
const isEditing = computed(() => Boolean(editingOrder.value))
const partsPageCount = computed(() => Math.max(1, Math.ceil(partsTotalCount.value / catalogPageSize)))
const servicesPageCount = computed(() => Math.max(1, Math.ceil(servicesTotalCount.value / catalogPageSize)))
const catalogLoading = computed(() => partsLoading.value || servicesLoading.value)
const catalogError = computed(() => wizardStep.value === 2 ? partsError.value : wizardStep.value === 3 ? servicesError.value : '')
const selectedOrderParts = computed(() => Object.values(partSelections)
  .filter((selection) => selection.selected && selection.part)
  .map((selection) => ({ ...selection.part, quantity: Number(selection.quantity) })))
const selectedOrderServices = computed(() => Object.values(serviceSelections)
  .filter((selection) => selection.selected && selection.service)
  .map((selection) => ({ ...selection.service, quantity: Number(selection.quantity) })))
const allServicesAssigned = computed(() => assignmentOrder.value?.serviceItems.every((service) => {
  const assignments = serviceEmployeeAssignments[service.id] || []
  return assignments.length > 0 && !serviceAssignmentError(service)
}) ?? false)
const partsSubtotal = computed(() => selectedOrderParts.value.reduce((sum, part) => sum + part.price * part.quantity, 0))
const servicesSubtotal = computed(() => selectedOrderServices.value.reduce((sum, service) => sum + service.price * service.quantity, 0))
const orderTotal = computed(() => partsSubtotal.value + servicesSubtotal.value)
const totalPages = computed(() => Math.max(1, Math.ceil(ordersTotalCount.value / pageSize.value)))
const visibleOrderRange = computed(() => {
  const first = ordersTotalCount.value ? (pageNumber.value - 1) * pageSize.value + 1 : 0
  return { first, last: first ? first + orders.value.length - 1 : 0 }
})
const paginationItems = computed(() => {
  const pages = [...new Set([1, pageNumber.value - 1, pageNumber.value, pageNumber.value + 1, totalPages.value])]
    .filter((page) => page >= 1 && page <= totalPages.value)
    .sort((left, right) => left - right)

  return pages.reduce((items, page, index) => {
    if (index && page - pages[index - 1] > 1) items.push({ type: 'ellipsis', key: `ellipsis-${pages[index - 1]}` })
    items.push({ type: 'page', value: page })
    return items
  }, [])
})
const hasFilters = computed(() => Boolean(searchTerm.value.trim() || statusFilter.value || dateFrom.value || dateTo.value))
const filteredOrders = computed(() => orders.value)
const lineItemsTotal = computed(() => lineItemsModal.value?.items.reduce((sum, item) => sum + item.totalPrice, 0) || 0)

const statisticCards = computed(() => [
  { label: 'Total Orders', value: statistics.value ? statistics.value.totalOrders : '—', note: 'All-time shop records', icon: 'assignment', iconClass: 'bg-primary-fixed/40 text-primary' },
  { label: 'Approval Pending', value: statistics.value ? statistics.value.approvalPending : '—', note: 'Awaiting customer sign-off', icon: 'hourglass_top', iconClass: 'bg-secondary-container text-on-secondary-fixed' },
  { label: 'Accepted', value: statistics.value ? statistics.value.accepted : '—', note: 'Approved & scheduled work', icon: 'check_circle', iconClass: 'bg-tertiary-fixed/60 text-tertiary' },
  { label: 'Rejected', value: statistics.value ? statistics.value.rejected : '—', note: 'Customer declined estimate', icon: 'cancel', iconClass: 'bg-error-container text-on-error-container' },
  { label: 'Cancelled', value: statistics.value ? statistics.value.cancelled : '—', note: 'Voided before execution', icon: 'do_not_disturb_on', iconClass: 'bg-surface-container-highest text-on-surface-variant' },
])

watch(inspectionSearch, () => {
  clearTimeout(inspectionSearchTimer)
  inspectionSearchTimer = setTimeout(() => {
    inspectionPage.value = 1
    loadInspectionPage(1)
  }, 300)
})
watch(partSearch, () => {
  if (!createOpen.value || wizardStep.value !== 2) return
  clearTimeout(partSearchTimer)
  partSearchTimer = setTimeout(() => {
    partsPage.value = 1
    loadPartsPage(1)
  }, 300)
})
watch(serviceSearch, () => {
  if (!createOpen.value || wizardStep.value !== 3) return
  clearTimeout(serviceSearchTimer)
  serviceSearchTimer = setTimeout(() => {
    servicesPage.value = 1
    loadServicesPage(1)
  }, 300)
})
watch([searchTerm, statusFilter, dateFrom, dateTo, pageSize], () => {
  clearTimeout(orderSearchTimer)
  pageNumber.value = 1
  orderSearchTimer = setTimeout(() => loadRepairOrders(1), 300)
})
watch(() => route.query.create, (value) => {
  if (String(value) !== '1') return
  openCreateOrder()
  const query = { ...route.query }
  delete query.create
  router.replace({ path: route.path, query })
}, { immediate: true })
onMounted(() => {
  if (!canViewOrders.value) return
  loadRepairOrders(1)
  loadRepairOrderStatistics()
})
onBeforeUnmount(() => {
  clearTimeout(orderSearchTimer)
  clearTimeout(inspectionSearchTimer)
  clearTimeout(partSearchTimer)
  clearTimeout(serviceSearchTimer)
  assignmentRequestVersion += 1
})

function field(record, key) {
  if (!record) return undefined
  const camelKey = key.charAt(0).toLowerCase() + key.slice(1)
  return record[key] ?? record[camelKey]
}

function recordsFrom(response) {
  if (Array.isArray(response)) return response
  const records = field(response, 'Data') ?? field(response, 'Items') ?? field(response, 'Results')
  if (!Array.isArray(records)) throw new Error('The server returned an unexpected list response.')
  return records
}

function countFrom(response, fallback = 0) {
  const total = Number(field(response, 'TotalCount') ?? field(response, 'Count'))
  return Number.isFinite(total) ? total : fallback
}

async function loadAssignmentEmployees() {
  if (!canViewEmployees.value) {
    assignmentRequestVersion += 1
    assignmentEmployees.value = []
    assignmentLoading.value = false
    assignmentError.value = ''
    return
  }
  const requestVersion = ++assignmentRequestVersion
  assignmentLoading.value = true
  assignmentError.value = ''
  try {
    const employees = []
    const pageSize = 100
    let expectedCount = 0
    for (let pageNumber = 1; employees.length < expectedCount || pageNumber === 1; pageNumber += 1) {
      const response = await getEmployees({ PageNumber: pageNumber, PageSize: pageSize, Status: 1 })
      if (requestVersion !== assignmentRequestVersion) return
      const rows = recordsFrom(response)
      if (pageNumber === 1) expectedCount = countFrom(response, rows.length)
      if (!rows.length && employees.length < expectedCount) {
        throw new Error('The active employee list changed while additional pages were loading.')
      }
      employees.push(...rows)
      if (!expectedCount || employees.length >= expectedCount) break
    }

    if (requestVersion !== assignmentRequestVersion) return
    assignmentEmployees.value = employees
      .map((employee) => {
        const compensation = field(employee, 'Compensation')
        return {
          id: Number(field(employee, 'EmployeeId') ?? field(employee, 'Id')),
          name: String(field(employee, 'FullName') ?? '').trim(),
          role: String(field(employee, 'RoleName') ?? 'Employee'),
          compensationType: normalizeCompensationType(field(compensation, 'CompensationType')),
          compensationRate: field(compensation, 'Amount') == null ? null : Number(field(compensation, 'Amount')),
        }
      })
      .filter((employee) => employee.id > 0 && employee.name)
  } catch (error) {
    if (requestVersion === assignmentRequestVersion) {
      assignmentError.value = `Unable to load active employees: ${errorMessage(error)}`
    }
  } finally {
    if (requestVersion === assignmentRequestVersion) assignmentLoading.value = false
  }
}

async function loadAssignmentServiceHours() {
  if (!canViewServices.value) {
    assignmentOrder.value?.serviceItems.forEach((service) => {
      service.standardLaborHours = null
      service.assignmentError = 'Standard labor hours are unavailable for this service.'
    })
    assignmentServicesLoading.value = false
    return
  }
  assignmentServicesLoading.value = true
  try {
    const response = await getServices({ Page: 1, PageSize: 100, IsActive: true })
    if (!assignmentOrder.value) return
    const services = recordsFrom(response)
    const hoursByServiceId = new Map(services.map((service) => [
      Number(field(service, 'Id')),
      Number(field(service, 'StandardLaborHours')),
    ]))
    assignmentOrder.value?.serviceItems.forEach((service) => {
      service.standardLaborHours = hoursByServiceId.get(service.serviceId) ?? null
      service.assignmentError = service.standardLaborHours == null
        ? 'Standard labor hours are unavailable for this service.'
        : ''
    })
  } catch (error) {
    if (assignmentOrder.value) {
      assignmentError.value = `Unable to load service labor hours: ${errorMessage(error)}`
    }
  } finally {
    assignmentServicesLoading.value = false
  }
}

function normalizeCompensationType(value) {
  const type = String(value ?? '').toLowerCase().replace(/[\s_-]/g, '')
  return ({ '1': 1, hourly: 1, '2': 2, flatrate: 2, '3': 3, salary: 3, monthlysalary: 3 })[type] || null
}

function formatAssignmentHours(value) {
  return Number(value || 0).toFixed(2)
}

function employeeCompensation(assignment) {
  if (!assignment.compensationType || assignment.compensationRate == null) return 'Compensation not configured'
  const labels = { 1: 'Hourly', 2: 'Flat Rate', 3: 'Monthly Salary' }
  return `${labels[assignment.compensationType]} · ${formatCurrency(assignment.compensationRate)}`
}

function setAssignmentEmployee(assignment) {
  const employee = assignmentEmployees.value.find((item) => item.id === Number(assignment.employeeId))
  assignment.compensationType = employee?.compensationType ?? null
  assignment.compensationRate = employee?.compensationRate ?? null
}

function serviceAssignmentTotal(service) {
  return (serviceEmployeeAssignments[service.id] || [])
    .reduce((total, assignment) => total + (Number(assignment.hours) || 0), 0)
}

function serviceRemainingHours(service) {
  return Math.max(0, Number(service.standardLaborHours || 0) - serviceAssignmentTotal(service))
}

function serviceAssignmentError(service) {
  const assignments = serviceEmployeeAssignments[service.id] || []
  if (!Number.isFinite(Number(service.standardLaborHours)) || Number(service.standardLaborHours) < 0) {
    return 'Standard labor hours are unavailable for this service.'
  }
  if (!assignments.length) return 'Assign at least one employee.'
  if (assignments.some((assignment) => !Number.isInteger(Number(assignment.employeeId)))) {
    return 'Select an employee for every assignment.'
  }
  if (assignments.some((assignment) => !Number.isFinite(Number(assignment.hours)) || Number(assignment.hours) <= 0)) {
    return 'Allocated hours must be greater than zero.'
  }
  if (new Set(assignments.map((assignment) => Number(assignment.employeeId))).size !== assignments.length) {
    return 'The same employee cannot be added twice to the same service.'
  }
  if (serviceAssignmentTotal(service) > Number(service.standardLaborHours)) {
    return `Allocated hours cannot exceed ${formatAssignmentHours(service.standardLaborHours)} standard hours.`
  }
  return ''
}

function validateAssignmentService(service) {
  service.assignmentError = serviceAssignmentError(service)
}

function availableAssignmentEmployees(service, assignment) {
  const selectedIds = new Set((serviceEmployeeAssignments[service.id] || [])
    .filter((item) => item !== assignment)
    .map((item) => Number(item.employeeId)))
  return assignmentEmployees.value.filter((employee) => !selectedIds.has(employee.id))
}

function addServiceEmployee(service) {
  if (!serviceEmployeeAssignments[service.id]) serviceEmployeeAssignments[service.id] = []
  serviceEmployeeAssignments[service.id].push({
    key: `${service.id}-${Date.now()}-${serviceEmployeeAssignments[service.id].length}`,
    employeeId: null,
    hours: null,
  })
  validateAssignmentService(service)
}

function removeServiceEmployee(service, index) {
  serviceEmployeeAssignments[service.id].splice(index, 1)
  validateAssignmentService(service)
}

function errorMessage(error) {
  const data = error?.response?.data
  if (typeof data === 'string' && data.trim()) return data
  const message = field(data, 'Message') ?? field(data, 'Title')
  if (typeof message === 'string') return message
  if (data?.errors && typeof data.errors === 'object') return Object.values(data.errors).flat().join(' ')
  return error?.message || 'An unexpected error occurred.'
}

function normalizeOrderStatus(value) {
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

function normalizeRepairOrder(record) {
  const createdAtValue = field(record, 'CreatedAt')
  const inspectionId = Number(field(record, 'VehicleInspectionId'))
  const partItems = (field(record, 'Parts') || []).map((item) => ({
    id: Number(field(item, 'Id')) || Number(field(item, 'PartId')),
    partId: Number(field(item, 'PartId')),
    name: field(item, 'PartName'),
    quantity: Number(field(item, 'Quantity')) || 0,
    unitPrice: Number(field(item, 'UnitPrice')) || 0,
    totalPrice: Number(field(item, 'TotalPrice')) || 0,
  }))
  const serviceItems = (field(record, 'Services') || []).map((item) => ({
    id: Number(field(item, 'Id')) || Number(field(item, 'ServiceId')),
    serviceId: Number(field(item, 'ServiceId')),
    name: field(item, 'ServiceName'),
    quantity: Number(field(item, 'Quantity')) || 0,
    standardLaborHours: null,
    assignmentError: '',
    unitPrice: Number(field(item, 'UnitPrice')) || 0,
    totalPrice: Number(field(item, 'TotalPrice')) || 0,
  }))
  const damageImages = (field(record, 'DamageImages') || [])
    .map((image) => ({ url: field(image, 'ImageUrl') }))
    .filter((image) => typeof image.url === 'string' && image.url.length > 0)

  return {
    id: Number(field(record, 'Id')),
    number: field(record, 'OrderNumber') || 'Order number unavailable',
    inspectionId,
    plate: field(record, 'VehiclePlateNumber') || '',
    vehicle: [field(record, 'VehicleCompanyName'), field(record, 'VehicleModelName')].filter(Boolean).join(' ') || 'Vehicle unavailable',
    customer: field(record, 'CustomerName') || 'Customer unavailable',
    phone: field(record, 'CustomerPhone') || '',
    inspection: inspectionId ? `INS-${inspectionId}` : 'Unavailable',
    inspectionLinked: Boolean(inspectionId),
    partItems,
    serviceItems,
    damageImages,
    parts: partItems.length,
    services: serviceItems.length,
    total: formatCurrency(field(record, 'TotalPrice')),
    status: normalizeOrderStatus(field(record, 'Status')),
    isCompleted: field(record, 'IsCompleted') === true,
    invoiceId: Number(field(record, 'InvoiceId')) || null,
    date: dateKeyFromValue(createdAtValue),
    createdAt: formatConfiguredDateTime(createdAtValue, 'Date unavailable'),
  }
}

function lineItemName(item, type) {
  const id = type === 'parts' ? item.partId : item.serviceId
  return item.name || `${type === 'parts' ? 'Part' : 'Service'} #${id}`
}

function openLineItems(order, type) {
  const items = type === 'parts' ? order.partItems : order.serviceItems
  lineItemsModal.value = {
    type,
    title: type === 'parts' ? 'Parts' : 'Services',
    orderNumber: order.number,
    items,
  }
}

function closeLineItems() {
  lineItemsModal.value = null
}

function openDamageImages(order) {
  damageImagesModal.value = {
    orderNumber: order.number,
    images: order.damageImages,
  }
}

function closeDamageImages() {
  damageImagesModal.value = null
}

function openAssignmentPage(order) {
  if (!canEdit.value || order.status !== 'Accepted') return
  router.push({ name: 'repair-order-assignment', params: { id: order.id } })
}

async function loadRepairOrders(targetPage = pageNumber.value) {
  if (!canViewOrders.value) {
    orders.value = []
    ordersTotalCount.value = 0
    ordersLoading.value = false
    ordersError.value = ''
    return
  }
  const requestVersion = ++ordersRequestVersion
  const search = searchTerm.value.trim()
  const params = {
    PageNumber: targetPage,
    PageSize: pageSize.value,
  }
  const statusValues = {
    'Approval Pending': 1,
    Accepted: 2,
    Rejected: 3,
    Cancelled: 4,
  }
  if (statusFilter.value) params.Status = statusValues[statusFilter.value]
  if (dateFrom.value) params.StartDate = dateFrom.value
  if (dateTo.value) params.EndDate = dateTo.value

  ordersLoading.value = true
  ordersError.value = ''
  try {
    const response = search
      ? await searchRepairOrders({ ...params, SearchTerm: search })
      : await getRepairOrders(params)
    if (requestVersion !== ordersRequestVersion) return
    const rows = recordsFrom(response)
    orders.value = rows.map(normalizeRepairOrder)
    ordersTotalCount.value = countFrom(response, rows.length)
    pageNumber.value = targetPage
  } catch (error) {
    if (requestVersion === ordersRequestVersion) {
      ordersError.value = `Unable to load repair orders: ${errorMessage(error)}`
    }
  } finally {
    if (requestVersion === ordersRequestVersion) ordersLoading.value = false
  }
}

async function loadRepairOrderStatistics() {
  if (!canViewOrders.value) {
    statistics.value = null
    statisticsLoading.value = false
    statisticsError.value = ''
    return
  }
  statisticsLoading.value = true
  statisticsError.value = ''
  try {
    const response = await getRepairOrderStatistics()
    const values = {
      totalOrders: field(response, 'TotalOrders'),
      approvalPending: field(response, 'ApprovalPending'),
      accepted: field(response, 'Accepted'),
      rejected: field(response, 'Rejected'),
      cancelled: field(response, 'Cancelled'),
    }
    if (Object.values(values).some((value) => !Number.isFinite(Number(value)))) {
      throw new Error('The server returned unexpected repair order statistics.')
    }
    statistics.value = Object.fromEntries(
      Object.entries(values).map(([key, value]) => [key, Number(value)]),
    )
  } catch (error) {
    statisticsError.value = `Unable to load repair order statistics: ${errorMessage(error)}`
  } finally {
    statisticsLoading.value = false
  }
}

function requestStatusChange(order, status) {
  if (!canEdit.value || statusChange.value || assignmentOrder.value) return
  if (status === 2) {
    assignmentOrder.value = order
    assignmentError.value = ''
    acceptError.value = ''
    assignmentEmployees.value = []
    assignmentServicesLoading.value = false
    Object.keys(serviceEmployeeAssignments).forEach((id) => delete serviceEmployeeAssignments[id])
    order.serviceItems.forEach((service) => {
      service.standardLaborHours = null
      service.assignmentError = ''
      serviceEmployeeAssignments[service.id] = []
    })
    if (order.serviceItems.length) {
      loadAssignmentEmployees()
      loadAssignmentServiceHours()
    }
    return
  }
  statusConfirmation.value = { orderId: order.id, orderNumber: order.number, status }
}

function closeServiceAssignment() {
  if (statusChange.value) return
  assignmentRequestVersion += 1
  assignmentLoading.value = false
  assignmentOrder.value = null
  assignmentError.value = ''
  acceptError.value = ''
  assignmentServicesLoading.value = false
  Object.keys(serviceEmployeeAssignments).forEach((id) => delete serviceEmployeeAssignments[id])
}

async function confirmAssignmentAccept() {
  const order = assignmentOrder.value
  if (!canEdit.value || !order || statusChange.value || assignmentLoading.value || assignmentServicesLoading.value) return
  if (order.serviceItems.length) {
    order.serviceItems.forEach(validateAssignmentService)
    if (!allServicesAssigned.value) return
  }

  acceptError.value = ''
  statusChange.value = { orderId: order.id, status: 2 }
  try {
    await updateRepairOrderStatus(order.id, 2, buildServiceEmployeeAssignments(order))
    toast.success(`${order.number} marked accepted`)
    assignmentOrder.value = null
    assignmentError.value = ''
    acceptError.value = ''
    assignmentEmployees.value = []
    Object.keys(serviceEmployeeAssignments).forEach((id) => delete serviceEmployeeAssignments[id])
    await Promise.all([
      loadRepairOrders(pageNumber.value),
      loadRepairOrderStatistics(),
    ])
  } catch (error) {
    acceptError.value = `Unable to accept repair order: ${errorMessage(error)}`
  } finally {
    statusChange.value = null
  }
}

function closeStatusConfirmation() {
  if (statusChange.value) return
  statusConfirmation.value = null
}

function openCompletionConfirmation(order) {
  if (!canCompleteRepair.value || completionSubmitting.value || order.status !== 'Accepted' || completedRepairOrderIds.value.has(order.id)) return
  completionError.value = ''
  completionConfirmation.value = {
    orderId: order.id,
    orderNumber: order.number,
    repairCompleted: repairCompletedRepairOrderIds.value.has(order.id),
    compensationFinalized: compensationFinalizedRepairOrderIds.value.has(order.id),
    invoiceCreated: invoiceCreatedRepairOrderIds.value.has(order.id),
  }
}

function closeCompletionConfirmation() {
  if (completionSubmitting.value) return
  completionConfirmation.value = null
  completionError.value = ''
}

async function confirmRepairOrderCompletion() {
  const confirmation = completionConfirmation.value
  if (!confirmation || completionSubmitting.value) return
  if (!canViewInvoice.value) return
  if ((!confirmation.repairCompleted || !confirmation.compensationFinalized) && !canManageRepairs.value) return
  if (!confirmation.invoiceCreated && !canCreateInvoice.value) return
  const repairOrderId = Number(confirmation.orderId)
  if (!Number.isInteger(repairOrderId) || repairOrderId <= 0) {
    completionError.value = 'Cannot complete this repair: the repair order ID is invalid.'
    return
  }

  completionSubmitting.value = true
  completionError.value = ''
  try {
    if (!confirmation.repairCompleted) {
      await completeVehicleRepair(repairOrderId)
      repairCompletedRepairOrderIds.value.add(repairOrderId)
      confirmation.repairCompleted = true
    }

    if (!confirmation.compensationFinalized) {
      await finalizeRepairOrderCompensation(repairOrderId)
      compensationFinalizedRepairOrderIds.value.add(repairOrderId)
      confirmation.compensationFinalized = true
    }

    if (!confirmation.invoiceCreated) {
      await createRepairOrderInvoice(repairOrderId)
      invoiceCreatedRepairOrderIds.value.add(repairOrderId)
      confirmation.invoiceCreated = true
    }

    invoiceDetails.value = await getRepairOrderInvoiceDetailsByRepairOrderId(repairOrderId)
    completedRepairOrderIds.value.add(repairOrderId)
    completionConfirmation.value = null
    toast.success(`Repair ${confirmation.orderNumber} completed. Invoice is ready to print.`)
    await Promise.all([
      loadRepairOrders(pageNumber.value),
      loadRepairOrderStatistics(),
    ])
  } catch (error) {
    if (confirmation.invoiceCreated) {
      completionError.value = `The invoice was created, but its details could not be loaded: ${errorMessage(error)}`
    } else if (confirmation.compensationFinalized) {
      completionError.value = `Repair completion and compensation finalization succeeded, but invoice creation failed: ${errorMessage(error)}`
    } else if (confirmation.repairCompleted) {
      completionError.value = `The repair was completed, but employee compensation finalization failed: ${errorMessage(error)}`
    } else {
      completionError.value = `Unable to complete the repair: ${errorMessage(error)}`
    }
  } finally {
    completionSubmitting.value = false
  }
}

async function openRepairOrderInvoice(order) {
  if (!canViewInvoice.value || invoiceLoadingOrderId.value !== null || !order.invoiceId) return
  invoiceLoadingOrderId.value = order.id
  try {
    invoiceDetails.value = await getRepairOrderInvoiceDetails(order.invoiceId)
  } catch (error) {
    toast.error(`Unable to load invoice for ${order.number}: ${errorMessage(error)}`)
  } finally {
    invoiceLoadingOrderId.value = null
  }
}

function closeRepairOrderInvoice() {
  invoiceDetails.value = null
}

function printRepairOrderInvoice() {
  window.print()
}

function formatInvoiceDate(value) {
  return formatConfiguredDate(value, String(value ?? ''))
}

function invoiceStatusLabel(status) {
  const labels = { 1: 'Unpaid', 2: 'Paid', 3: 'Canceled', Unpaid: 'Unpaid', Paid: 'Paid', Canceled: 'Canceled' }
  return labels[status] || String(status ?? 'Unknown')
}

async function confirmStatusChange() {
  if (!canEdit.value) return
  const confirmation = statusConfirmation.value
  if (!confirmation || statusChange.value) return
  statusConfirmation.value = null
  await changeRepairOrderStatus(confirmation, confirmation.status)
}

function buildServiceEmployeeAssignments(order) {
  return order.serviceItems.map((service) => ({
    RepairOrderServiceId: service.id,
    Employees: Object.fromEntries(
      serviceEmployeeAssignments[service.id].map((assignment) => [
        Number(assignment.employeeId),
        Number(assignment.hours),
      ]),
    ),
  }))
}

async function changeRepairOrderStatus(order, status, services = []) {
  if (!canEdit.value || statusChange.value) return false

  const orderId = order.id ?? order.orderId
  const orderNumber = order.number ?? order.orderNumber
  if (!Number.isInteger(Number(orderId)) || Number(orderId) <= 0) {
    toast.error('Unable to change repair order status: the repair order ID is missing.')
    return false
  }

  statusChange.value = { orderId, status }
  try {
    await updateRepairOrderStatus(orderId, status, services)
    const statusName = normalizeOrderStatus(status)
    toast.success(`${orderNumber} marked ${statusName.toLowerCase()}`)
    await Promise.all([
      loadRepairOrders(pageNumber.value),
      loadRepairOrderStatistics(),
    ])
    return true
  } catch (error) {
    toast.error(`Unable to change repair order status: ${errorMessage(error)}`)
    return false
  } finally {
    statusChange.value = null
  }
}

function displayInspectionId(id, date) {
  const currentYear = String(currentYearInTimeZone())
  const year = date ? formatConfiguredYear(date, currentYear) : currentYear
  return `INS-${year}-${String(id).padStart(3, '0')}`
}

function normalizeOrderInspection(record) {
  const vehicleRecord = field(record, 'Vehicle')
  const vehicle = typeof vehicleRecord === 'string'
    ? vehicleRecord
    : [field(vehicleRecord, 'Make'), field(vehicleRecord, 'Model')].filter(Boolean).join(' ')
  const customerRecord = field(record, 'Customer')
  const inspectedAt = field(record, 'InspectionDate') || field(record, 'InspectedAt')
  const hasInspectedAt = Boolean(dateKeyFromValue(inspectedAt))
  const id = Number(field(record, 'Id') ?? field(record, 'VehicleInspectionId'))
  const statusValue = String(field(record, 'Status') ?? '').toLowerCase().replace(/[\s_-]/g, '')
  const status = ['4', 'completed'].includes(statusValue)
    ? 'completed'
    : ['2', 'inprogress'].includes(statusValue)
      ? 'inProgress'
      : ['3', 'cancelled', 'canceled'].includes(statusValue)
        ? 'cancelled'
        : statusValue === '1' || statusValue === 'pending'
          ? 'pending'
          : 'unknown'

  return {
    id,
    displayId: displayInspectionId(id, inspectedAt),
    checkInDisplayId: `CHK-${Number(field(record, 'VehicleCheckInId')) || 0}`,
    plate: field(record, 'LicensePlate') || field(vehicleRecord, 'PlateNumber') || '',
    vehicle: vehicle || 'Vehicle unavailable',
    customer: typeof customerRecord === 'string' ? customerRecord : field(customerRecord, 'Name') || field(record, 'CustomerName') || 'Customer unavailable',
    phone: field(record, 'CustomerPhone') || field(customerRecord, 'Phone') || '',
    mileage: field(record, 'Mileage'),
    mechanic: field(record, 'AssignedEmployee') || field(record, 'MechanicName') || 'Unassigned',
    dateLabel: hasInspectedAt ? formatConfiguredDate(inspectedAt) : 'Date unavailable',
    time: hasInspectedAt ? formatConfiguredTime(inspectedAt) : '',
    status,
    inspectedAt,
  }
}

function normalizePart(record) {
  return {
    id: Number(field(record, 'Id')),
    name: field(record, 'Name') || 'Part',
    sku: field(record, 'Sku') || field(record, 'SKU') || '',
    categoryName: field(record, 'CategoryName') || '',
    brandName: field(record, 'BrandName') || '',
    costPrice: Number(field(record, 'CostPrice')) || 0,
    price: Number(field(record, 'SellingPrice') ?? field(record, 'Price')) || 0,
    quantityInStock: Number(field(record, 'QuantityInStock')) || 0,
    minimumStock: Number(field(record, 'MinimumStock')) || 0,
    location: field(record, 'Location') || '',
    barcode: field(record, 'Barcode') || '',
    description: field(record, 'Description') || '',
    isActive: field(record, 'IsActive') !== false,
    createdAt: field(record, 'CreatedAt'),
    updatedAt: field(record, 'UpdatedAt'),
    suppliers: (field(record, 'Suppliers') || []).map((supplier) => field(supplier, 'SupplierName')).filter(Boolean).join(', '),
  }
}

function normalizeService(record) {
  return {
    id: Number(field(record, 'Id')),
    name: field(record, 'Name') || 'Service',
    price: Number(field(record, 'Price')) || 0,
    standardLaborHours: field(record, 'StandardLaborHours') == null ? null : Number(field(record, 'StandardLaborHours')),
    isActive: field(record, 'IsActive') !== false,
    createdAt: field(record, 'CreatedAt'),
  }
}

function resetSelections() {
  Object.keys(partSelections).forEach((id) => delete partSelections[id])
  Object.keys(serviceSelections).forEach((id) => delete serviceSelections[id])
}

function resetOrderWizard() {
  editingOrder.value = null
  wizardStep.value = 1
  formError.value = ''
  inspectionError.value = ''
  partsError.value = ''
  servicesError.value = ''
  selectedInspection.value = null
  inspectionDetailsReady.value = false
  resetSelections()
  inspectionPage.value = 1
  inspectionTotalCount.value = 0
  inspectionSearch.value = ''
  partSearch.value = ''
  serviceSearch.value = ''
  partsPage.value = 1
  partsTotalCount.value = 0
  availableParts.value = []
  servicesPage.value = 1
  servicesTotalCount.value = 0
  availableServices.value = []
  orderInspections.value = []
}

function openCreateOrder() {
  if (!canCreate.value) return
  resetOrderWizard()
  createOpen.value = true
  loadInspectionPage(1)
  loadPartsPage(1)
  loadServicesPage(1)
}

function openEditOrder(order) {
  if (!canEdit.value) return
  resetOrderWizard()
  editingOrder.value = order
  wizardStep.value = 2
  createOpen.value = true
  selectedInspection.value = {
    id: order.inspectionId,
    displayId: order.inspection,
    vehicle: order.vehicle,
    plate: order.plate,
    customer: order.customer,
    dateLabel: order.createdAt,
    time: '',
  }
  inspectionDetailsReady.value = true

  for (const item of order.partItems) {
    const part = normalizePart({ Id: item.partId, Name: item.name, SellingPrice: item.unitPrice })
    partSelections[item.partId] = {
      selected: true,
      quantity: item.quantity,
      part: { ...part, price: item.unitPrice },
    }
  }
  for (const item of order.serviceItems) {
    const service = normalizeService({ Id: item.serviceId, Name: item.name, Price: item.unitPrice })
    serviceSelections[item.serviceId] = {
      selected: true,
      quantity: item.quantity,
      service: { ...service, price: item.unitPrice },
    }
  }

  loadPartsPage(1)
  loadServicesPage(1)
}

function closeCreateOrder(force = false) {
  if (savingOrder.value && !force) return
  createOpen.value = false
  editingOrder.value = null
  inspectionRequestVersion += 1
  detailRequestVersion += 1
  partsRequestVersion += 1
  servicesRequestVersion += 1
}

async function loadInspectionPage(targetPage) {
  if (!canViewInspections.value) {
    orderInspections.value = []
    inspectionTotalCount.value = 0
    inspectionsLoading.value = false
    inspectionError.value = ''
    return
  }
  if (!createOpen.value) return
  const requestVersion = ++inspectionRequestVersion
  inspectionsLoading.value = true
  inspectionError.value = ''
  try {
    const params = {
      Page: targetPage,
      PageSize: inspectionPageSize.value,
      SearchTerm: inspectionSearch.value.trim() || undefined,
    }
    const response = params.SearchTerm
      ? await searchVehicleInspections(params)
      : await getVehicleInspections(params)
    if (requestVersion !== inspectionRequestVersion) return
    const rows = recordsFrom(response).map(normalizeOrderInspection)
    orderInspections.value = rows
    inspectionTotalCount.value = countFrom(response, rows.length)
    inspectionPage.value = targetPage
  } catch (error) {
    if (requestVersion === inspectionRequestVersion) {
      inspectionError.value = `Unable to load vehicle inspections: ${errorMessage(error)}`
    }
  } finally {
    if (requestVersion === inspectionRequestVersion) inspectionsLoading.value = false
  }
}

function setInspectionPageSize(value) {
  if (!canViewInspections.value) return
  inspectionPageSize.value = value
  inspectionPage.value = 1
  loadInspectionPage(1)
}

async function selectOrderInspection(inspection) {
  if (!canViewInspections.value) return
  const requestVersion = ++detailRequestVersion
  selectedInspection.value = inspection
  inspectionDetailsReady.value = false
  inspectionDetailsLoading.value = true
  inspectionError.value = ''
  formError.value = ''
  resetSelections()

  try {
    const response = await getVehicleInspection(inspection.id)
    if (requestVersion !== detailRequestVersion) return
    const record = field(response, 'Data') || response
    const parts = field(record, 'Parts') || field(record, 'InspectionParts') || []
    const services = field(record, 'Services') || field(record, 'InspectionServices') || []

    for (const item of parts) {
      const nestedPart = field(item, 'Part') || item
      const id = Number(field(item, 'PartId') ?? field(nestedPart, 'Id'))
      if (!id) continue
      const catalogPart = availableParts.value.find((part) => part.id === id)
      const price = Number(
        field(item, 'SellingPrice')
        ?? field(item, 'Price')
        ?? field(nestedPart, 'SellingPrice')
        ?? field(nestedPart, 'Price')
        ?? catalogPart?.price,
      ) || 0
      const part = {
        ...(catalogPart || normalizePart({ ...nestedPart, Id: id })),
        id,
        name: field(item, 'Name') || field(nestedPart, 'Name') || catalogPart?.name || `Part #${id}`,
        sku: field(item, 'Sku') || field(nestedPart, 'Sku') || catalogPart?.sku || '',
        price,
      }
      partSelections[id] = { selected: true, quantity: Math.max(1, Number(field(item, 'Quantity')) || 1), part }
    }

    for (const item of services) {
      const nestedService = field(item, 'Service') || item
      const id = Number(field(item, 'ServiceId') ?? field(nestedService, 'Id'))
      if (!id) continue
      const catalogService = availableServices.value.find((service) => service.id === id)
      const service = {
        ...(catalogService || normalizeService({ ...nestedService, Id: id })),
        id,
        name: field(item, 'Name') || field(nestedService, 'Name') || catalogService?.name || `Service #${id}`,
        price: Number(field(item, 'Price') ?? field(nestedService, 'Price') ?? catalogService?.price) || 0,
      }
      serviceSelections[id] = {
        selected: true,
        quantity: Math.max(1, Number(field(item, 'Quantity')) || 1),
        service,
      }
    }

    inspectionDetailsReady.value = true
  } catch (error) {
    if (requestVersion === detailRequestVersion) {
      inspectionError.value = `Unable to load inspection details: ${errorMessage(error)}`
    }
  } finally {
    if (requestVersion === detailRequestVersion) inspectionDetailsLoading.value = false
  }
}

async function loadPartsPage(targetPage) {
  if (!canViewParts.value) {
    availableParts.value = []
    partsTotalCount.value = 0
    partsLoading.value = false
    partsError.value = ''
    return
  }
  const requestVersion = ++partsRequestVersion
  partsLoading.value = true
  partsError.value = ''
  try {
    const response = await getInspectionParts({
      PageNumber: targetPage,
      PageSize: catalogPageSize,
      SearchTerm: partSearch.value.trim() || undefined,
    })
    if (requestVersion !== partsRequestVersion) return
    const rows = recordsFrom(response).filter((record) => field(record, 'IsActive') !== false).map(normalizePart)
    availableParts.value = rows
    rows.forEach((part) => {
      const existing = partSelections[part.id]
      const selectedPart = isEditing.value && existing?.selected
        ? { ...part, price: existing.part.price }
        : part
      partSelections[part.id] = {
        selected: Boolean(existing?.selected),
        quantity: existing?.quantity || 1,
        part: selectedPart,
      }
    })
    partsTotalCount.value = countFrom(response, rows.length)
    partsPage.value = targetPage
  } catch (error) {
    if (requestVersion === partsRequestVersion) partsError.value = `Unable to load parts: ${errorMessage(error)}`
  } finally {
    if (requestVersion === partsRequestVersion) partsLoading.value = false
  }
}

async function loadServicesPage(targetPage) {
  if (!canViewServices.value) {
    availableServices.value = []
    servicesTotalCount.value = 0
    servicesLoading.value = false
    servicesError.value = ''
    return
  }
  const requestVersion = ++servicesRequestVersion
  servicesLoading.value = true
  servicesError.value = ''
  try {
    const params = { Page: targetPage, PageSize: catalogPageSize, IsActive: true, SearchTerm: serviceSearch.value.trim() || undefined }
    const response = params.SearchTerm ? await searchServices(params) : await getServices(params)
    if (requestVersion !== servicesRequestVersion) return
    const rows = recordsFrom(response).filter((record) => field(record, 'IsActive') !== false).map(normalizeService)
    availableServices.value = rows
    rows.forEach((service) => {
      const existing = serviceSelections[service.id]
      const selectedService = isEditing.value && existing?.selected
        ? { ...service, price: existing.service.price }
        : service
      serviceSelections[service.id] = {
        selected: Boolean(existing?.selected),
        quantity: existing?.quantity || 1,
        service: selectedService,
      }
    })
    servicesTotalCount.value = countFrom(response, rows.length)
    servicesPage.value = targetPage
  } catch (error) {
    if (requestVersion === servicesRequestVersion) servicesError.value = `Unable to load services: ${errorMessage(error)}`
  } finally {
    if (requestVersion === servicesRequestVersion) servicesLoading.value = false
  }
}

function retryCatalog() {
  if (wizardStep.value === 2 && canViewParts.value) loadPartsPage(partsPage.value)
  if (wizardStep.value === 3 && canViewServices.value) loadServicesPage(servicesPage.value)
}

function retryInspection() {
  if (!canViewInspections.value) return
  if (selectedInspection.value && !inspectionDetailsReady.value) {
    selectOrderInspection(selectedInspection.value)
    return
  }
  loadInspectionPage(inspectionPage.value)
}

async function advanceOrderWizard() {
  if (!(isEditing.value ? canEdit.value : canCreate.value)) return
  formError.value = ''
  if (wizardStep.value === 1 && (!selectedInspection.value || !inspectionDetailsReady.value)) {
    formError.value = 'Select an inspection and wait for its details before continuing.'
    return
  }
  if (wizardStep.value === 2 && selectedOrderParts.value.some((part) => !Number.isInteger(part.quantity) || part.quantity < 1)) {
    formError.value = 'Part quantities must be positive whole numbers.'
    return
  }
  if (wizardStep.value === 3 && selectedOrderServices.value.some((service) => !Number.isInteger(service.quantity) || service.quantity < 1)) {
    formError.value = 'Service quantities must be positive whole numbers.'
    return
  }
  wizardStep.value += 1
  if (wizardStep.value === 2 && !availableParts.value.length && !partsLoading.value) await loadPartsPage(1)
  if (wizardStep.value === 3 && !availableServices.value.length && !servicesLoading.value) await loadServicesPage(1)
}

function setPartSelected(id, selected) {
  const part = availableParts.value.find((item) => item.id === id) || partSelections[id]?.part
  if (!part) return
  partSelections[id] = { selected, quantity: partSelections[id]?.quantity || 1, part }
}

function setPartQuantity(id, value) {
  const selection = partSelections[id]
  if (selection) selection.quantity = Number(value)
}

function toggleOrderService(id) {
  const service = availableServices.value.find((item) => item.id === id) || serviceSelections[id]?.service
  if (!service) return
  serviceSelections[id] = {
    selected: !serviceSelections[id]?.selected,
    quantity: serviceSelections[id]?.quantity || 1,
    service,
  }
}

function setServiceQuantity(id, value) {
  const selection = serviceSelections[id]
  if (selection) selection.quantity = Number(value)
}

function removeOrderPart(id) {
  if (partSelections[id]) partSelections[id].selected = false
}

function removeOrderService(id) {
  if (serviceSelections[id]) serviceSelections[id].selected = false
}

function formatCurrency(value) {
  return formatConfiguredCurrency(Number(value) || 0)
}

async function submitRepairOrder() {
  if (!(isEditing.value ? canEdit.value : canCreate.value)) return
  if (!selectedInspection.value || !inspectionDetailsReady.value) {
    formError.value = 'Choose a vehicle inspection before creating the repair order.'
    wizardStep.value = 1
    return
  }
  if (selectedOrderParts.value.some((part) => !Number.isInteger(part.quantity) || part.quantity < 1)) {
    formError.value = 'Part quantities must be positive whole numbers.'
    wizardStep.value = 2
    return
  }
  if (selectedOrderServices.value.some((service) => !Number.isInteger(service.quantity) || service.quantity < 1)) {
    formError.value = 'Service quantities must be positive whole numbers.'
    wizardStep.value = 3
    return
  }

  savingOrder.value = true
  formError.value = ''
  try {
    const request = {
      VehicleInspectionId: selectedInspection.value.id,
      Parts: selectedOrderParts.value.map((part) => ({
        PartId: part.id,
        Quantity: part.quantity,
        UnitPrice: part.price,
      })),
      Services: selectedOrderServices.value.map((service) => ({
        ServiceId: service.id,
        Quantity: service.quantity,
        UnitPrice: service.price,
      })),
    }
    const wasEditing = isEditing.value
    const targetPage = wasEditing ? pageNumber.value : 1
    if (wasEditing) {
      await updateRepairOrder(editingOrder.value.id, request)
    } else {
      await createRepairOrder(request)
    }
    toast.success(wasEditing ? 'Repair order updated successfully' : 'Repair order created successfully')
    closeCreateOrder(true)
    pageNumber.value = targetPage
    await Promise.all([
      loadRepairOrders(targetPage),
      ...(wasEditing ? [] : [loadRepairOrderStatistics()]),
    ])
  } catch (error) {
    formError.value = `Unable to ${isEditing.value ? 'update' : 'create'} repair order: ${errorMessage(error)}`
  } finally {
    savingOrder.value = false
  }
}

function statusClass(status) {
  return {
    'Approval Pending': 'bg-secondary-container text-on-secondary-fixed',
    Accepted: 'bg-tertiary-fixed/60 text-on-tertiary-fixed-variant',
    Rejected: 'bg-error-container text-on-error-container',
    Cancelled: 'bg-surface-container-high text-on-surface-variant',
  }[status]
}

function clearFilters() {
  searchTerm.value = ''
  statusFilter.value = ''
  dateFrom.value = ''
  dateTo.value = ''
}

async function exportOrders() {
  if (!canExport.value) return
  try {
    await downloadCsv('/repair-orders/export/csv', 'repair-orders.csv')
    toast.success('Repair orders exported')
  } catch (error) {
    toast.error(`Unable to export repair orders: ${error?.message || 'Unexpected error.'}`)
  }
}
</script>

<style>
@media print {
  body * {
    visibility: hidden !important;
  }

  .repair-invoice-print,
  .repair-invoice-print * {
    visibility: visible !important;
  }

  .repair-invoice-print-backdrop {
    position: static !important;
    display: block !important;
    overflow: visible !important;
    padding: 0 !important;
    background: white !important;
    backdrop-filter: none !important;
  }

  .repair-invoice-print {
    position: absolute !important;
    inset: 0 !important;
    width: 100% !important;
    max-width: none !important;
    max-height: none !important;
    margin: 0 !important;
    overflow: visible !important;
    border-radius: 0 !important;
    padding: 0 !important;
    box-shadow: none !important;
  }

  .repair-invoice-no-print {
    display: none !important;
  }

  .repair-invoice-print tr {
    break-inside: avoid;
  }
}
</style>
