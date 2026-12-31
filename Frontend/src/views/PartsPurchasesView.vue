<template>
  <section class="mx-auto w-full max-w-[1680px] px-space-md pb-space-2xl pt-space-md sm:px-space-xl">
    <header class="mb-space-lg flex flex-col justify-between gap-space-md sm:flex-row sm:items-end">
      <div>
        <nav class="mb-1 flex flex-wrap items-center gap-1.5 text-label-md text-on-surface-variant" aria-label="Breadcrumb">
          <span>Operations</span>
          <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
          <span>Inventory &amp; Management</span>
          <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
          <span class="font-semibold text-on-surface">Part Purchases</span>
        </nav>
        <h1 class="text-headline-xl font-semibold tracking-tight text-on-surface">Part Purchases</h1>
        <p class="mt-1 text-body-sm text-on-surface-variant">Track purchase orders, monitor payment status, and receive stock into inventory.</p>
      </div>
      <div class="flex shrink-0 items-center gap-space-sm self-start sm:self-auto">
        <button
          v-if="canExport"
          class="flex h-9 items-center gap-1.5 rounded-lg border border-outline-variant/50 bg-surface-container-lowest px-space-md text-label-lg font-medium text-on-surface shadow-sm transition-colors hover:bg-surface-container-low disabled:opacity-50"
          type="button"
          :disabled="exportLoading"
          @click="exportPurchases"
        >
          <span class="material-symbols-outlined text-headline-md text-secondary" :class="{ 'animate-spin': exportLoading }">{{ exportLoading ? 'progress_activity' : 'file_download' }}</span>
          {{ exportLoading ? 'Exporting...' : 'Export CSV' }}
        </button>
        <RouterLink
          v-if="canCreate"
          class="flex h-9 items-center gap-1.5 rounded-lg bg-primary px-space-md text-label-lg font-medium text-on-primary shadow-sm transition-colors hover:bg-primary-container"
          to="/parts/purchases/new"
        >
          <span class="material-symbols-outlined text-headline-md">add</span>
          New Purchase
        </RouterLink>
      </div>
    </header>

    <div v-if="statsError" class="mb-space-md flex items-center justify-between gap-space-sm rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
      <span>{{ statsError }}</span>
      <button class="rounded bg-surface-container-lowest px-space-sm py-1 text-label-md text-on-surface" type="button" @click="loadStatistics">Retry</button>
    </div>

    <section class="mb-space-md grid grid-cols-1 gap-space-md sm:grid-cols-2 xl:grid-cols-5" aria-label="Purchase statistics">
      <article v-for="card in statisticCards" :key="card.label" class="rounded-xl bg-surface-container-lowest p-space-md shadow-sm">
        <div class="flex items-start justify-between gap-space-sm">
          <div>
            <p class="text-label-sm font-semibold uppercase tracking-wide text-outline">{{ card.label }}</p>
            <p class="mt-2 text-headline-lg font-bold tracking-tight text-on-surface">{{ card.value }}</p>
          </div>
          <span class="material-symbols-outlined flex h-9 w-9 items-center justify-center rounded-lg bg-surface-container-low text-primary">{{ card.icon }}</span>
        </div>
      </article>
    </section>

    <section class="mb-space-md rounded-xl bg-surface-container-lowest p-space-md shadow-sm">
      <div class="grid grid-cols-1 items-center gap-space-sm lg:grid-cols-12">
        <label class="relative flex items-center lg:col-span-5">
          <span class="material-symbols-outlined pointer-events-none absolute left-3 text-[18px] text-outline">search</span>
          <input
            v-model="searchTerm"
            class="h-9 w-full rounded-lg bg-surface-container-low pl-9 pr-9 text-body-sm text-on-surface placeholder:text-outline transition-colors focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20"
            placeholder="Search by purchase ID or supplier name..."
            type="search"
            aria-label="Search purchases by ID or supplier"
          />
          <button v-if="searchTerm" class="absolute right-2 rounded p-1 text-outline hover:text-on-surface" type="button" aria-label="Clear search" @click="searchTerm = ''">
            <span class="material-symbols-outlined block text-[16px]">close</span>
          </button>
        </label>

        <select v-model="filters.supplierId" class="h-9 rounded-lg bg-surface-container-low px-space-sm text-body-sm text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20 lg:col-span-3" aria-label="Filter by supplier">
          <option value="">All suppliers</option>
          <option v-for="supplier in suppliers" :key="supplier.id" :value="String(supplier.id)">{{ supplier.name }}</option>
        </select>
        <select v-model="filters.status" class="h-9 rounded-lg bg-surface-container-low px-space-sm text-body-sm text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20 lg:col-span-2" aria-label="Filter by purchase status">
          <option value="">All purchase statuses</option>
          <option value="1">Pending</option>
          <option value="2">Received</option>
          <option value="3">Cancelled</option>
        </select>
        <select v-model="filters.paymentStatus" class="h-9 rounded-lg bg-surface-container-low px-space-sm text-body-sm text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20 lg:col-span-2" aria-label="Filter by payment status">
          <option value="">All payment statuses</option>
          <option value="1">Unpaid</option>
          <option value="2">Partially Paid</option>
          <option value="3">Paid</option>
        </select>
      </div>

      <div class="mt-space-sm flex flex-wrap items-end justify-between gap-space-sm border-t border-outline-variant/30 pt-space-sm">
        <div class="flex flex-wrap items-end gap-space-sm">
          <label class="flex flex-col gap-1 text-label-sm text-outline">
            Date from
            <input v-model="filters.dateFrom" class="h-8 rounded-lg bg-surface-container-low px-space-sm text-body-sm text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20" type="date" />
          </label>
          <label class="flex flex-col gap-1 text-label-sm text-outline">
            Date to
            <input v-model="filters.dateTo" class="h-8 rounded-lg bg-surface-container-low px-space-sm text-body-sm text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20" type="date" />
          </label>
          <button v-if="hasFilters" class="flex h-8 items-center gap-1 rounded-lg px-space-sm text-label-md text-outline transition-colors hover:bg-surface-container-low hover:text-on-surface" type="button" @click="clearFilters">
            <span class="material-symbols-outlined text-[16px]">filter_alt_off</span>
            Clear filters
          </button>
        </div>
        <span class="text-label-sm text-outline">
          {{ loading ? 'Updating purchases...' : `Showing ${rangeStart}-${rangeEnd} of ${totalCount} purchases` }}
        </span>
      </div>
    </section>

    <section class="overflow-hidden rounded-xl bg-surface-container-lowest shadow-sm">
      <div v-if="loadError" class="flex items-center justify-between gap-space-sm bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
        <span>{{ loadError }}</span>
        <button class="shrink-0 rounded bg-surface-container-lowest px-space-sm py-1 text-label-md text-on-surface" type="button" :disabled="loading" @click="loadPurchases">Retry</button>
      </div>

      <div v-if="loading && !purchases.length" class="space-y-0 px-space-md py-2" aria-label="Loading purchases" aria-live="polite">
        <div v-for="row in 6" :key="row" class="flex items-center gap-space-md border-b border-outline-variant/20 py-4">
          <div class="h-8 w-8 animate-pulse rounded-lg bg-surface-container"></div>
          <div class="h-4 w-40 animate-pulse rounded bg-surface-container"></div>
          <div class="ml-auto h-4 w-24 animate-pulse rounded bg-surface-container"></div>
        </div>
      </div>

      <ScrollableTable v-else-if="purchases.length" scroll-class="w-full">
        <table class="w-full min-w-[1050px] border-collapse text-left">
          <thead class="bg-surface-container-low text-label-md uppercase tracking-wider text-on-surface-variant">
            <tr>
              <th class="px-space-md py-3 font-semibold" scope="col">Purchase Number</th>
              <th class="px-space-md py-3 font-semibold" scope="col">Supplier</th>
              <th class="px-space-md py-3 font-semibold" scope="col">Purchase date</th>
              <th class="px-space-md py-3 font-semibold" scope="col">Items / quantity</th>
              <th class="px-space-md py-3 text-right font-semibold" scope="col">Total amount</th>
              <th class="px-space-md py-3 font-semibold" scope="col">Purchase status</th>
              <th class="px-space-md py-3 font-semibold" scope="col">Payment status</th>
              <th class="px-space-md py-3 text-right font-semibold" scope="col">Actions</th>
            </tr>
          </thead>
          <tbody class="divide-y divide-outline-variant/20 text-body-md">
            <tr v-for="purchase in purchases" :key="purchase.id" class="transition-colors hover:bg-surface-container-low/60" :class="{ 'opacity-70': purchase.status === 3 }">
              <td class="whitespace-nowrap px-space-md py-3">
                <button class="font-mono text-headline-sm font-semibold text-primary-container hover:underline" type="button" @click="openDetails(purchase.id)">
                  {{ displayPurchaseNumber(purchase) }}
                </button>
                <span v-if="invoiceReference(purchase.notes)" class="block max-w-[180px] truncate font-mono text-label-sm text-outline" :title="invoiceReference(purchase.notes)">
                  {{ invoiceReference(purchase.notes) }}
                </span>
              </td>
              <td class="whitespace-nowrap px-space-md py-3">
                <div class="flex items-center gap-space-sm">
                  <span class="flex h-8 w-8 shrink-0 items-center justify-center rounded-lg bg-surface-container-high text-label-md font-bold text-primary-container">{{ monogram(purchase.supplierName) }}</span>
                  <span class="font-semibold text-on-surface">{{ purchase.supplierName }}</span>
                </div>
              </td>
              <td class="whitespace-nowrap px-space-md py-3 text-on-surface">{{ formatDate(purchase.purchaseDate) }}</td>
              <td class="whitespace-nowrap px-space-md py-3">
                <button
                  class="rounded bg-surface-container-low px-2 py-1 text-label-sm text-primary-container transition-colors hover:bg-surface-container-high hover:underline"
                  type="button"
                  :aria-label="`Show ${purchase.numberOfItems} items in ${displayPurchaseNumber(purchase)}`"
                  @click="openPurchaseItems(purchase)"
                >
                  {{ purchase.numberOfItems }} items
                </button>
                <span class="ml-1 font-mono text-label-sm text-outline">{{ purchase.totalQuantity }} pcs</span>
              </td>
              <td class="whitespace-nowrap px-space-md py-3 text-right font-mono font-bold text-on-surface">{{ money(purchase.totalAmount) }}</td>
              <td class="whitespace-nowrap px-space-md py-3">
                <span class="inline-flex items-center gap-1.5 rounded-md px-2.5 py-1 text-label-sm font-semibold" :class="purchaseStatusClass(purchase.status)">
                  <span class="h-1.5 w-1.5 rounded-full" :class="purchaseDotClass(purchase.status)"></span>
                  {{ purchaseStatusName(purchase.status) }}
                </span>
              </td>
              <td class="whitespace-nowrap px-space-md py-3">
                <span class="inline-flex items-center gap-1.5 rounded-md px-2.5 py-1 text-label-sm font-semibold" :class="paymentStatusClass(purchase.paymentStatus)">
                  <span class="h-1.5 w-1.5 rounded-full" :class="paymentDotClass(purchase.paymentStatus)"></span>
                  {{ paymentStatusName(purchase.paymentStatus, purchase.status) }}
                </span>
              </td>
              <td class="whitespace-nowrap px-space-md py-3 text-right">
                <div class="inline-flex items-center justify-end gap-1">
                  <button class="flex h-7 items-center gap-1 rounded bg-surface-container-low px-2 text-label-sm text-on-surface transition-colors hover:bg-surface-container-high" type="button" title="View details" @click="openDetails(purchase.id)">
                    <span class="material-symbols-outlined text-[15px]">visibility</span>
                    <span>Details</span>
                  </button>
                  <button v-if="canApprove && purchase.status === 1" class="flex h-7 items-center gap-1 rounded bg-primary-container px-2 text-label-sm text-on-primary transition-colors hover:bg-primary disabled:opacity-50" type="button" :disabled="busyPurchaseId === purchase.id" title="Receive purchase" @click="openReceiveConfirmation(purchase)">
                    <span class="material-symbols-outlined text-[15px]">move_to_inbox</span>
                    <span>{{ busyPurchaseId === purchase.id ? 'Saving...' : 'Receive' }}</span>
                  </button>
                  <button v-if="canCancel && purchase.status === 1" class="flex h-7 w-7 items-center justify-center rounded text-outline transition-colors hover:bg-error-container hover:text-error disabled:opacity-50" type="button" :disabled="busyPurchaseId === purchase.id" title="Cancel purchase" :aria-label="`Cancel purchase ${purchase.id}`" @click="openCancelConfirmation(purchase)">
                    <span class="material-symbols-outlined text-[16px]">cancel</span>
                  </button>
                  <button v-if="canEdit && purchase.status !== 3 && !(purchase.status === 2 && purchase.paymentStatus === 3)" class="flex h-7 w-7 items-center justify-center rounded text-outline transition-colors hover:bg-surface-container-high hover:text-primary disabled:opacity-50" type="button" :disabled="busyPurchaseId === purchase.id" title="Edit purchase" :aria-label="`Edit purchase ${purchase.id}`" @click="openEdit(purchase)">
                    <span class="material-symbols-outlined text-[16px]">edit</span>
                  </button>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </ScrollableTable>

      <div v-else-if="!loading && !loadError" class="flex flex-col items-center justify-center px-4 py-16 text-center">
        <div class="mb-space-sm flex h-12 w-12 items-center justify-center rounded-full bg-surface-container-low text-outline">
          <span class="material-symbols-outlined text-[24px]">receipt_long</span>
        </div>
        <p class="text-headline-sm text-on-surface">{{ hasFilters ? 'No purchases match these filters' : 'No purchases yet' }}</p>
        <p class="mt-1 max-w-md text-body-sm text-on-surface-variant">Purchases created from the new purchase form will appear here.</p>
        <RouterLink v-if="!hasFilters && canCreate" class="mt-space-md flex h-9 items-center gap-1.5 rounded-lg bg-primary-container px-space-md text-label-lg text-on-primary transition-colors hover:bg-primary" to="/parts/purchases/new">
          <span class="material-symbols-outlined text-[18px]">add</span>
          Create purchase
        </RouterLink>
      </div>

      <footer v-if="purchases.length" class="flex flex-col items-center justify-between gap-space-md border-t border-outline-variant/20 px-space-md py-space-md sm:flex-row">
        <div class="flex items-center gap-space-md text-body-sm text-on-surface-variant">
          <span>Showing <strong>{{ rangeStart }}–{{ rangeEnd }}</strong> of <strong>{{ totalCount }}</strong> purchases</span>
          <label class="flex items-center gap-1.5 text-label-sm text-outline">
            Per page
            <select v-model.number="pageSize" class="h-8 rounded-lg bg-surface-container-low px-2 text-body-sm text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20">
              <option :value="8">8</option>
              <option :value="10">10</option>
              <option :value="20">20</option>
              <option :value="50">50</option>
              <option :value="100">100</option>
            </select>
          </label>
        </div>
        <div class="flex items-center gap-1">
          <button class="flex h-8 items-center justify-center rounded-lg bg-surface-container-low px-space-sm text-label-md text-on-surface transition-colors hover:bg-surface-container-high disabled:cursor-not-allowed disabled:opacity-50" type="button" aria-label="First purchases page" :disabled="pageNumber <= 1 || loading" @click="goToPage(1)">
            <span class="material-symbols-outlined text-[16px]">first_page</span>
          </button>
          <button class="flex h-8 items-center gap-1 rounded-lg bg-surface-container-low px-space-sm text-label-md text-on-surface transition-colors hover:bg-surface-container-high disabled:cursor-not-allowed disabled:opacity-50" type="button" :disabled="pageNumber <= 1 || loading" @click="goToPage(pageNumber - 1)">
            <span class="material-symbols-outlined text-[16px]">chevron_left</span>
            Previous
          </button>
          <button v-for="page in visiblePages" :key="page" class="h-8 min-w-8 rounded-lg px-2 text-label-md transition-colors" :class="page === pageNumber ? 'bg-primary-container font-semibold text-on-primary' : 'bg-surface-container-low text-on-surface hover:bg-surface-container-high'" type="button" :aria-current="page === pageNumber ? 'page' : undefined" @click="goToPage(page)">
            {{ page }}
          </button>
          <button class="flex h-8 items-center gap-1 rounded-lg bg-surface-container-low px-space-sm text-label-md text-on-surface transition-colors hover:bg-surface-container-high disabled:cursor-not-allowed disabled:opacity-50" type="button" :disabled="pageNumber >= totalPages || loading" @click="goToPage(pageNumber + 1)">
            Next
            <span class="material-symbols-outlined text-[16px]">chevron_right</span>
          </button>
          <button class="flex h-8 items-center justify-center rounded-lg bg-surface-container-low px-space-sm text-label-md text-on-surface transition-colors hover:bg-surface-container-high disabled:cursor-not-allowed disabled:opacity-50" type="button" aria-label="Last purchases page" :disabled="pageNumber >= totalPages || loading" @click="goToPage(totalPages)">
            <span class="material-symbols-outlined text-[16px]">last_page</span>
          </button>
        </div>
      </footer>
    </section>

    <div class="mt-space-md flex items-start gap-space-sm rounded-xl bg-surface-container-low p-space-md text-body-sm text-on-surface-variant">
      <span class="material-symbols-outlined text-[18px] text-primary">info</span>
      <p>Pending purchases can be received or cancelled. Receiving a pending purchase adds its quantities to inventory. Received purchases marked Paid and cancelled purchases cannot be edited.</p>
    </div>

    <div v-if="receiveModalOpen && canApprove" class="fixed inset-0 z-[70] flex items-center justify-center bg-on-surface/40 p-4" role="presentation" @click.self="closeReceiveConfirmation">
      <section class="w-full max-w-md overflow-hidden rounded-2xl bg-surface-container-lowest shadow-2xl" role="alertdialog" aria-modal="true" aria-labelledby="receive-purchase-title" aria-describedby="receive-purchase-description">
        <div class="flex flex-col items-center px-space-xl pb-space-lg pt-space-xl text-center">
          <div class="mb-space-md flex h-14 w-14 items-center justify-center rounded-2xl bg-primary-fixed text-primary-container">
            <span class="material-symbols-outlined text-[30px]">inventory_2</span>
          </div>
          <p class="text-label-sm font-semibold uppercase tracking-widest text-primary">Inventory update</p>
          <h2 id="receive-purchase-title" class="mt-1 text-headline-lg font-semibold text-on-surface">Receive this purchase?</h2>
          <p id="receive-purchase-description" class="mt-space-sm max-w-sm text-body-sm leading-relaxed text-on-surface-variant">
            Confirm receipt of {{ receiveTarget ? displayPurchaseNumber(receiveTarget) : 'this purchase' }} from {{ receiveTarget?.supplierName || 'the supplier' }}. Its quantities will be added to inventory.
          </p>
        </div>

        <div v-if="receiveTarget" class="mx-space-lg mb-space-md grid grid-cols-2 gap-space-sm rounded-xl bg-surface-container-low p-space-md">
          <div>
            <p class="text-label-sm uppercase tracking-wide text-outline">Line items</p>
            <p class="mt-1 text-headline-sm font-semibold text-on-surface">{{ receiveTarget.numberOfItems }}</p>
          </div>
          <div>
            <p class="text-label-sm uppercase tracking-wide text-outline">Total units</p>
            <p class="mt-1 text-headline-sm font-semibold text-on-surface">{{ receiveTarget.totalQuantity }}</p>
          </div>
          <div class="col-span-2 flex items-center justify-between border-t border-outline-variant/30 pt-space-sm">
            <span class="text-label-lg text-on-surface-variant">Purchase total</span>
            <span class="font-mono text-headline-sm font-bold text-on-surface">{{ money(receiveTarget.totalAmount) }}</span>
          </div>
        </div>

        <p v-if="receiveError" class="mx-space-lg mb-space-md rounded-lg bg-error-container px-space-md py-space-sm text-left text-body-sm text-on-error-container" role="alert">
          {{ receiveError }}
        </p>

        <footer class="flex justify-end gap-space-sm border-t border-outline-variant/30 bg-surface-container-low/50 px-space-lg py-space-md">
          <button class="h-10 rounded-lg bg-surface-container-low px-space-md text-label-lg font-medium text-on-surface transition-colors hover:bg-surface-container-high disabled:opacity-50" type="button" :disabled="Boolean(busyPurchaseId)" @click="closeReceiveConfirmation">
            Not yet
          </button>
          <button class="flex h-10 items-center gap-1.5 rounded-lg bg-primary-container px-space-md text-label-lg font-semibold text-on-primary shadow-sm transition-colors hover:bg-primary disabled:cursor-not-allowed disabled:opacity-60" type="button" :disabled="Boolean(busyPurchaseId)" @click="receivePurchase">
            <span class="material-symbols-outlined text-[18px]" :class="{ 'animate-spin': Boolean(busyPurchaseId) }">{{ busyPurchaseId ? 'progress_activity' : 'move_to_inbox' }}</span>
            {{ busyPurchaseId ? 'Receiving...' : 'Confirm & receive' }}
          </button>
        </footer>
      </section>
    </div>

    <div v-if="cancelModalOpen && canCancel" class="fixed inset-0 z-[70] flex items-center justify-center bg-on-surface/40 p-4" role="presentation" @click.self="closeCancelConfirmation">
      <section class="w-full max-w-md overflow-hidden rounded-2xl bg-surface-container-lowest shadow-2xl" role="alertdialog" aria-modal="true" aria-labelledby="cancel-purchase-title" aria-describedby="cancel-purchase-description">
        <div class="flex flex-col items-center px-space-xl pb-space-lg pt-space-xl text-center">
          <div class="mb-space-md flex h-14 w-14 items-center justify-center rounded-2xl bg-error-container text-error">
            <span class="material-symbols-outlined text-[30px]">warning</span>
          </div>
          <p class="text-label-sm font-semibold uppercase tracking-widest text-error">Purchase cancellation</p>
          <h2 id="cancel-purchase-title" class="mt-1 text-headline-lg font-semibold text-on-surface">Cancel this purchase?</h2>
          <p id="cancel-purchase-description" class="mt-space-sm max-w-sm text-body-sm leading-relaxed text-on-surface-variant">
            {{ cancelTarget ? displayPurchaseNumber(cancelTarget) : 'This purchase' }} from {{ cancelTarget?.supplierName || 'the supplier' }} will be marked cancelled. This action cannot be undone.
          </p>
        </div>

        <div v-if="cancelTarget" class="mx-space-lg mb-space-md flex items-center justify-between gap-space-sm rounded-xl bg-surface-container-low p-space-md">
          <div>
            <p class="text-label-sm uppercase tracking-wide text-outline">Purchase total</p>
            <p class="mt-1 font-mono text-headline-sm font-bold text-on-surface">{{ money(cancelTarget.totalAmount) }}</p>
          </div>
          <div class="text-right">
            <p class="text-label-sm uppercase tracking-wide text-outline">Stock impact</p>
            <p class="mt-1 text-label-lg font-semibold text-on-surface">No inventory added</p>
          </div>
        </div>

        <p v-if="cancelError" class="mx-space-lg mb-space-md rounded-lg bg-error-container px-space-md py-space-sm text-left text-body-sm text-on-error-container" role="alert">
          {{ cancelError }}
        </p>

        <footer class="flex justify-end gap-space-sm border-t border-outline-variant/30 bg-surface-container-low/50 px-space-lg py-space-md">
          <button class="h-10 rounded-lg bg-surface-container-low px-space-md text-label-lg font-medium text-on-surface transition-colors hover:bg-surface-container-high disabled:opacity-50" type="button" :disabled="Boolean(busyPurchaseId)" @click="closeCancelConfirmation">
            Keep purchase
          </button>
          <button class="flex h-10 items-center gap-1.5 rounded-lg bg-error px-space-md text-label-lg font-semibold text-on-error shadow-sm transition-colors hover:bg-error/90 disabled:cursor-not-allowed disabled:opacity-60" type="button" :disabled="Boolean(busyPurchaseId)" @click="cancelPurchase">
            <span class="material-symbols-outlined text-[18px]" :class="{ 'animate-spin': Boolean(busyPurchaseId) }">{{ busyPurchaseId ? 'progress_activity' : 'cancel' }}</span>
            {{ busyPurchaseId ? 'Cancelling...' : 'Yes, cancel purchase' }}
          </button>
        </footer>
      </section>
    </div>

    <div v-if="itemsModalOpen" class="fixed inset-0 z-[70] flex items-center justify-center bg-on-surface/40 p-4" role="presentation" @click.self="closePurchaseItems">
      <section class="flex max-h-[90vh] w-full max-w-4xl flex-col overflow-hidden rounded-xl bg-surface-container-lowest shadow-2xl" role="dialog" aria-modal="true" aria-labelledby="purchase-items-title">
        <header class="flex shrink-0 items-start justify-between gap-space-md border-b border-outline-variant/30 px-space-lg py-space-md">
          <div>
            <p class="text-label-sm font-semibold uppercase tracking-wide text-outline">Purchase line items</p>
            <h2 id="purchase-items-title" class="mt-1 text-headline-lg font-semibold text-on-surface">
              {{ itemsPurchase ? displayPurchaseNumber(itemsPurchase) : 'Loading items...' }}
            </h2>
            <p v-if="itemsPurchase" class="mt-1 text-body-sm text-on-surface-variant">
              {{ itemsPurchase.supplierName }} · {{ formatDate(itemsPurchase.purchaseDate) }}
            </p>
          </div>
          <button class="flex h-8 w-8 shrink-0 items-center justify-center rounded-lg text-outline hover:bg-surface-container-low hover:text-on-surface" type="button" aria-label="Close purchase items" @click="closePurchaseItems">
            <span class="material-symbols-outlined">close</span>
          </button>
        </header>

        <div v-if="itemsLoading" class="flex min-h-40 items-center justify-center gap-space-sm text-body-sm text-outline" aria-live="polite">
          <span class="material-symbols-outlined animate-spin">progress_activity</span>
          Loading purchase items...
        </div>
        <div v-else-if="itemsError" class="m-space-md rounded-lg bg-error-container p-space-md text-body-sm text-on-error-container" role="alert">
          <p>{{ itemsError }}</p>
          <button class="mt-space-sm rounded bg-surface-container-lowest px-space-sm py-1 text-label-md text-on-surface" type="button" @click="itemsPurchase && openPurchaseItems(itemsPurchase)">Retry</button>
        </div>
        <ScrollableTable v-else-if="purchaseItems.length" scroll-class="min-h-0 min-w-0 flex-1 overflow-y-auto overscroll-contain" role="region" aria-label="Purchase line items; scroll horizontally to see all columns" tabindex="0">
          <table class="w-full min-w-[680px] border-collapse text-left text-body-sm">
            <thead class="sticky top-0 bg-surface-container-low text-label-sm uppercase tracking-wide text-on-surface-variant">
              <tr>
                <th class="px-space-md py-3 font-semibold" scope="col">Part</th>
                <th class="px-space-md py-3 font-semibold" scope="col">Category / brand</th>
                <th class="px-space-md py-3 text-right font-semibold" scope="col">Quantity</th>
                <th class="px-space-md py-3 text-right font-semibold" scope="col">Unit cost</th>
                <th class="px-space-md py-3 text-right font-semibold" scope="col">Total</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-outline-variant/20">
              <tr v-for="item in purchaseItems" :key="item.id" class="hover:bg-surface-container-low/60">
                <td class="px-space-md py-3">
                  <span class="block font-semibold text-on-surface">{{ item.partName }}</span>
                  <span class="font-mono text-label-sm text-outline">{{ item.sku }}</span>
                </td>
                <td class="px-space-md py-3 text-on-surface-variant">{{ item.categoryName }} / {{ item.brandName }}</td>
                <td class="px-space-md py-3 text-right font-mono text-on-surface">{{ item.quantity }}</td>
                <td class="px-space-md py-3 text-right font-mono text-on-surface">{{ money(item.unitCost) }}</td>
                <td class="px-space-md py-3 text-right font-mono font-semibold text-on-surface">{{ money(item.totalPrice) }}</td>
              </tr>
            </tbody>
            <tfoot v-if="itemsPurchase" class="sticky bottom-0 bg-surface-container-low">
              <tr>
                <td class="px-space-md py-3 font-semibold text-on-surface" colspan="4">Purchase total</td>
                <td class="px-space-md py-3 text-right font-mono font-bold text-primary">{{ money(itemsPurchase.totalAmount) }}</td>
              </tr>
            </tfoot>
          </table>
        </ScrollableTable>
        <div v-else class="flex min-h-40 items-center justify-center p-space-lg text-center text-body-sm text-outline">
          No items were returned for this purchase.
        </div>
        <footer class="flex shrink-0 justify-end border-t border-outline-variant/30 px-space-lg py-space-md">
          <button class="h-9 rounded-lg bg-surface-container-low px-space-md text-label-lg text-on-surface hover:bg-surface-container-high" type="button" @click="closePurchaseItems">Close</button>
        </footer>
      </section>
    </div>

    <div v-if="detailsOpen" class="fixed inset-0 z-[70] flex items-center justify-center bg-on-surface/40 p-4" role="presentation" @click.self="closeDetails">
      <section class="max-h-[90vh] w-full max-w-3xl overflow-y-auto rounded-xl bg-surface-container-lowest shadow-2xl" role="dialog" aria-modal="true" aria-labelledby="purchase-details-title">
        <header class="sticky top-0 z-10 flex items-start justify-between gap-space-md border-b border-outline-variant/30 bg-surface-container-lowest px-space-lg py-space-md">
          <div>
            <p class="text-label-sm font-semibold uppercase tracking-wide text-outline">Purchase details</p>
            <h2 id="purchase-details-title" class="mt-1 text-headline-lg font-semibold text-on-surface">{{ detail ? displayPurchaseNumber(detail) : 'Loading purchase...' }}</h2>
          </div>
          <button class="flex h-8 w-8 items-center justify-center rounded-lg text-outline hover:bg-surface-container-low hover:text-on-surface" type="button" aria-label="Close details" @click="closeDetails">
            <span class="material-symbols-outlined">close</span>
          </button>
        </header>
        <div v-if="detailLoading" class="p-space-xl text-center text-body-sm text-outline">Loading purchase details...</div>
        <div v-else-if="detailError" class="m-space-md rounded-lg bg-error-container p-space-md text-body-sm text-on-error-container" role="alert">{{ detailError }}</div>
        <template v-else-if="detail">
          <div class="grid grid-cols-1 gap-space-md p-space-lg sm:grid-cols-2">
            <div class="rounded-lg bg-surface-container-low p-space-md"><p class="text-label-sm uppercase text-outline">Supplier</p><p class="mt-1 font-semibold text-on-surface">{{ detail.supplierName }}</p></div>
            <div class="rounded-lg bg-surface-container-low p-space-md"><p class="text-label-sm uppercase text-outline">Purchase date</p><p class="mt-1 font-semibold text-on-surface">{{ formatDate(detail.purchaseDate) }}</p></div>
            <div class="rounded-lg bg-surface-container-low p-space-md"><p class="text-label-sm uppercase text-outline">Purchase status</p><p class="mt-1 font-semibold text-on-surface">{{ purchaseStatusName(detail.status) }}</p></div>
            <div class="rounded-lg bg-surface-container-low p-space-md"><p class="text-label-sm uppercase text-outline">Payment status</p><p class="mt-1 font-semibold text-on-surface">{{ paymentStatusName(detail.paymentStatus, detail.status) }}</p></div>
            <div class="rounded-lg bg-surface-container-low p-space-md sm:col-span-2"><p class="text-label-sm uppercase text-outline">Notes</p><p class="mt-1 whitespace-pre-wrap text-body-sm text-on-surface">{{ detail.notes || 'No notes recorded.' }}</p></div>
          </div>
          <div class="px-space-lg pb-space-lg">
            <h3 class="mb-space-sm text-headline-sm text-on-surface">Line items ({{ detail.items.length }})</h3>
            <ScrollableTable v-if="detail.items.length" scroll-class="rounded-lg border border-outline-variant/30">
              <table class="w-full min-w-[600px] text-left text-body-sm">
                <thead class="bg-surface-container-low text-label-sm uppercase text-outline"><tr><th class="px-space-sm py-2">Part</th><th class="px-space-sm py-2">Category / brand</th><th class="px-space-sm py-2 text-right">Qty</th><th class="px-space-sm py-2 text-right">Unit cost</th><th class="px-space-sm py-2 text-right">Total</th></tr></thead>
                <tbody class="divide-y divide-outline-variant/20">
                  <tr v-for="item in detail.items" :key="item.id">
                    <td class="px-space-sm py-2"><span class="block font-semibold text-on-surface">{{ item.partName }}</span><span class="font-mono text-label-sm text-outline">{{ item.sku }}</span></td>
                    <td class="px-space-sm py-2 text-on-surface-variant">{{ item.categoryName }} / {{ item.brandName }}</td>
                    <td class="px-space-sm py-2 text-right font-mono">{{ item.quantity }}</td>
                    <td class="px-space-sm py-2 text-right font-mono">{{ money(item.unitCost) }}</td>
                    <td class="px-space-sm py-2 text-right font-mono font-semibold">{{ money(item.totalPrice) }}</td>
                  </tr>
                </tbody>
                <tfoot class="bg-surface-container-low"><tr><td class="px-space-sm py-3 font-semibold text-on-surface" colspan="4">Purchase total</td><td class="px-space-sm py-3 text-right font-mono font-bold text-primary">{{ money(detail.totalAmount) }}</td></tr></tfoot>
              </table>
            </ScrollableTable>
            <p v-else class="rounded-lg bg-surface-container-low p-space-md text-body-sm text-outline">No line items returned for this purchase.</p>
          </div>
          <footer class="flex justify-end border-t border-outline-variant/30 px-space-lg py-space-md">
            <button class="h-9 rounded-lg bg-surface-container-low px-space-md text-label-lg text-on-surface hover:bg-surface-container-high" type="button" @click="closeDetails">Close</button>
          </footer>
        </template>
      </section>
    </div>

    <div v-if="editOpen && canEdit" class="fixed inset-0 z-[70] flex items-center justify-center bg-on-surface/40 p-4" role="presentation" @click.self="closeEdit">
      <form class="w-full max-w-xl rounded-xl bg-surface-container-lowest shadow-2xl" role="dialog" aria-modal="true" aria-labelledby="edit-purchase-title" @submit.prevent="saveEdit">
        <header class="flex items-start justify-between gap-space-md border-b border-outline-variant/30 px-space-lg py-space-md">
          <div><p class="text-label-sm font-semibold uppercase tracking-wide text-outline">Purchase details</p><h2 id="edit-purchase-title" class="mt-1 text-headline-lg font-semibold text-on-surface">Edit {{ editForm.id ? displayPurchaseNumber(editForm) : 'purchase' }}</h2></div>
          <button class="flex h-8 w-8 items-center justify-center rounded-lg text-outline hover:bg-surface-container-low hover:text-on-surface" type="button" aria-label="Close edit form" @click="closeEdit"><span class="material-symbols-outlined">close</span></button>
        </header>
        <div class="space-y-space-md p-space-lg">
          <p v-if="editError" class="rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">{{ editError }}</p>
          <label class="flex flex-col gap-1.5 text-label-lg text-on-surface">Supplier
            <select v-model.number="editForm.supplierId" class="h-10 rounded-lg bg-surface-container-low px-3 text-body-sm focus:outline-none focus:ring-2 focus:ring-primary/20" required>
              <option :value="0" disabled>Select active supplier</option>
              <option v-for="supplier in suppliers" :key="supplier.id" :value="supplier.id">{{ supplier.name }}</option>
            </select>
          </label>
          <label class="flex flex-col gap-1.5 text-label-lg text-on-surface">Purchase date
            <input v-model="editForm.purchaseDate" class="h-10 rounded-lg bg-surface-container-low px-3 text-body-sm focus:outline-none focus:ring-2 focus:ring-primary/20" type="date" required />
          </label>
          <label class="flex flex-col gap-1.5 text-label-lg text-on-surface">Payment status
            <select v-model.number="editForm.paymentStatus" class="h-10 rounded-lg bg-surface-container-low px-3 text-body-sm focus:outline-none focus:ring-2 focus:ring-primary/20" required>
              <option :value="1">Unpaid</option><option :value="2">Partially Paid</option><option :value="3">Paid</option>
            </select>
          </label>
          <label class="flex flex-col gap-1.5 text-label-lg text-on-surface">Notes
            <textarea v-model="editForm.notes" class="min-h-24 resize-y rounded-lg bg-surface-container-low px-3 py-2 text-body-sm focus:outline-none focus:ring-2 focus:ring-primary/20" maxlength="4000" placeholder="Optional purchase notes"></textarea>
            <span class="text-right text-label-sm text-outline">{{ editForm.notes.length }}/4000</span>
          </label>
        </div>
        <footer class="flex justify-end gap-space-sm border-t border-outline-variant/30 px-space-lg py-space-md">
          <button class="h-9 rounded-lg bg-surface-container-low px-space-md text-label-lg text-on-surface hover:bg-surface-container-high" type="button" :disabled="editSaving" @click="closeEdit">Cancel</button>
          <button class="flex h-9 items-center gap-1.5 rounded-lg bg-primary-container px-space-md text-label-lg text-on-primary hover:bg-primary disabled:opacity-50" type="submit" :disabled="editSaving || !suppliers.length">
            <span class="material-symbols-outlined text-[18px]">{{ editSaving ? 'progress_activity' : 'save' }}</span>
            {{ editSaving ? 'Saving...' : 'Save changes' }}
          </button>
        </footer>
      </form>
    </div>
  </section>
</template>

<script setup>
import { computed, onMounted, onUnmounted, reactive, ref, watch } from 'vue'
import { RouterLink } from 'vue-router'
import {
  cancelPartsPurchase,
  getActiveSuppliers,
  getPartsPurchase,
  getPartsPurchaseItems,
  getPartsPurchaseStatistics,
  getPartsPurchases,
  receivePartsPurchase,
  searchPartsPurchases,
  updatePartsPurchase,
} from '../api/partsPurchases.js'
import { toErrorMessage } from '../api/auth.js'
import { toast } from '../composables/useToast.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'
import { csvFileName, downloadCsv } from '../utils/downloadCsv.js'
import { formatDate as formatConfiguredDate } from '../utils/dateTime.js'
import { formatCurrency as formatConfiguredCurrency } from '../utils/format.js'

const { hasPermission } = useCurrentUser()
const canCreate = computed(() => hasPermission(PERMISSIONS.PartsPurchasesCreate))
const canEdit = computed(() => hasPermission(PERMISSIONS.PartsPurchasesEdit))
const canApprove = computed(() => hasPermission(PERMISSIONS.PartsPurchasesApprove))
const canCancel = computed(() => hasPermission(PERMISSIONS.PartsPurchasesDelete))
const canManage = computed(() => canCreate.value || canEdit.value || canApprove.value || canCancel.value)
const canExport = computed(() => hasPermission(PERMISSIONS.PartsPurchasesExport))
const canViewSuppliers = computed(() => hasPermission(PERMISSIONS.SuppliersView))
const purchases = ref([])
const suppliers = ref([])
const loading = ref(false)
const exportLoading = ref(false)
const statsLoading = ref(false)
const loadError = ref('')
const statsError = ref('')
const statistics = ref({ totalPurchases: 0, pendingPurchases: 0, receivedPurchases: 0, cancelledPurchases: 0, totalPurchaseAmount: 0 })
const totalCount = ref(0)
const pageNumber = ref(1)
const pageSize = ref(8)
const searchTerm = ref('')
const filters = reactive({ supplierId: '', status: '', paymentStatus: '', dateFrom: '', dateTo: '' })
const busyPurchaseId = ref(null)
const receiveModalOpen = ref(false)
const receiveTarget = ref(null)
const receiveError = ref('')
const cancelModalOpen = ref(false)
const cancelTarget = ref(null)
const cancelError = ref('')
const itemsModalOpen = ref(false)
const itemsLoading = ref(false)
const itemsError = ref('')
const itemsPurchase = ref(null)
const purchaseItems = ref([])
const detailsOpen = ref(false)
const detailLoading = ref(false)
const detailError = ref('')
const detail = ref(null)
const editOpen = ref(false)
const editSaving = ref(false)
const editError = ref('')
const editForm = reactive({ id: 0, purchaseNumber: '', supplierId: 0, purchaseDate: '', paymentStatus: 1, notes: '' })
let requestId = 0
let itemsRequestId = 0
let searchTimer

const hasFilters = computed(() => Boolean(
  searchTerm.value.trim() || filters.supplierId || filters.status || filters.paymentStatus || filters.dateFrom || filters.dateTo,
))
const totalPages = computed(() => Math.max(1, Math.ceil(totalCount.value / pageSize.value)))
const rangeStart = computed(() => totalCount.value ? (pageNumber.value - 1) * pageSize.value + 1 : 0)
const rangeEnd = computed(() => Math.min(pageNumber.value * pageSize.value, totalCount.value))
const visiblePages = computed(() => {
  const first = Math.max(1, Math.min(pageNumber.value - 2, totalPages.value - 4))
  const last = Math.min(totalPages.value, first + 4)
  return Array.from({ length: last - first + 1 }, (_, index) => first + index)
})
const statisticCards = computed(() => [
  { label: 'Total purchases', value: statsLoading.value || statsError.value ? '—' : statistics.value.totalPurchases.toLocaleString(), icon: 'receipt_long' },
  { label: 'Pending delivery', value: statsLoading.value || statsError.value ? '—' : statistics.value.pendingPurchases.toLocaleString(), icon: 'pending_actions' },
  { label: 'Received', value: statsLoading.value || statsError.value ? '—' : statistics.value.receivedPurchases.toLocaleString(), icon: 'inventory' },
  { label: 'Cancelled', value: statsLoading.value || statsError.value ? '—' : statistics.value.cancelledPurchases.toLocaleString(), icon: 'block' },
  { label: 'Paid', value: statsLoading.value || statsError.value ? '—' : money(statistics.value.totalPurchaseAmount), icon: 'payments' },
])

function valueFrom(record, lower, upper) {
  return record?.[lower] ?? record?.[upper]
}

function normalizePurchase(record) {
  return {
    id: Number(valueFrom(record, 'id', 'Id')),
    purchaseNumber: String(valueFrom(record, 'purchaseNumber', 'PurchaseNumber') || ''),
    supplierId: Number(valueFrom(record, 'supplierId', 'SupplierId')),
    supplierName: String(valueFrom(record, 'supplierName', 'SupplierName') || 'Unknown supplier'),
    purchaseDate: valueFrom(record, 'purchaseDate', 'PurchaseDate'),
    numberOfItems: Number(valueFrom(record, 'numberOfItems', 'NumberOfItems')) || 0,
    totalQuantity: Number(valueFrom(record, 'totalQuantity', 'TotalQuantity')) || 0,
    totalAmount: Number(valueFrom(record, 'totalAmount', 'TotalAmount')) || 0,
    status: Number(valueFrom(record, 'status', 'Status')),
    paymentStatus: Number(valueFrom(record, 'paymentStatus', 'PaymentStatus')),
    notes: String(valueFrom(record, 'notes', 'Notes') || ''),
  }
}

function normalizeDetail(record) {
  const items = valueFrom(record, 'items', 'Items')
  return {
    ...normalizePurchase(record),
    createdAt: valueFrom(record, 'createdAt', 'CreatedAt'),
    updatedAt: valueFrom(record, 'updatedAt', 'UpdatedAt'),
    items: Array.isArray(items) ? items.map(normalizePurchaseItem) : [],
  }
}

function normalizePurchaseItem(item) {
  return {
    id: Number(valueFrom(item, 'id', 'Id')),
    partId: Number(valueFrom(item, 'partId', 'PartId')),
    sku: String(valueFrom(item, 'sku', 'SKU') || ''),
    partName: String(valueFrom(item, 'partName', 'PartName') || ''),
    categoryName: String(valueFrom(item, 'categoryName', 'CategoryName') || ''),
    brandName: String(valueFrom(item, 'brandName', 'BrandName') || ''),
    quantity: Number(valueFrom(item, 'quantity', 'Quantity')) || 0,
    unitCost: Number(valueFrom(item, 'unitCost', 'UnitCost')) || 0,
    totalPrice: Number(valueFrom(item, 'totalPrice', 'TotalPrice')) || 0,
  }
}

function normalizeStatistics(record) {
  return {
    totalPurchases: Number(valueFrom(record, 'totalPurchases', 'TotalPurchases')) || 0,
    pendingPurchases: Number(valueFrom(record, 'pendingPurchases', 'PendingPurchases')) || 0,
    receivedPurchases: Number(valueFrom(record, 'receivedPurchases', 'ReceivedPurchases')) || 0,
    cancelledPurchases: Number(valueFrom(record, 'cancelledPurchases', 'CancelledPurchases')) || 0,
    totalPurchaseAmount: Number(valueFrom(record, 'totalPurchaseAmount', 'TotalPurchaseAmount')) || 0,
  }
}

function queryParams() {
  const params = { PageNumber: pageNumber.value, PageSize: pageSize.value }
  if (filters.supplierId) params.SupplierId = Number(filters.supplierId)
  if (filters.status) params.Status = Number(filters.status)
  if (filters.paymentStatus) params.PaymentStatus = Number(filters.paymentStatus)
  if (filters.dateFrom) params.DateFrom = filters.dateFrom
  if (filters.dateTo) params.DateTo = filters.dateTo
  return params
}

async function loadPurchases() {
  const currentRequestId = ++requestId
  loading.value = true
  loadError.value = ''
  try {
    const params = queryParams()
    const term = searchTerm.value.trim()
    const response = term
      ? await searchPartsPurchases({ ...params, SearchTerm: term })
      : await getPartsPurchases(params)
    if (currentRequestId !== requestId) return
    const records = valueFrom(response, 'items', 'Items')
    if (!Array.isArray(records)) throw new Error('The parts purchases endpoint returned an invalid response.')
    purchases.value = records.map(normalizePurchase)
    totalCount.value = Number(valueFrom(response, 'totalCount', 'TotalCount')) || 0
    const responsePage = Number(valueFrom(response, 'pageNumber', 'PageNumber'))
    if (responsePage > 0) pageNumber.value = responsePage
    if (pageNumber.value > totalPages.value) {
      pageNumber.value = totalPages.value
      await loadPurchases()
    }
  } catch (error) {
    if (currentRequestId !== requestId) return
    loadError.value = toErrorMessage(error, 'Unable to load parts purchases.')
  } finally {
    if (currentRequestId === requestId) loading.value = false
  }
}

async function loadStatistics() {
  statsError.value = ''
  statsLoading.value = true
  try {
    statistics.value = normalizeStatistics(await getPartsPurchaseStatistics())
  } catch (error) {
    statsError.value = toErrorMessage(error, 'Unable to load purchase statistics.')
  } finally {
    statsLoading.value = false
  }
}

async function loadSuppliers() {
  if (!canViewSuppliers.value) return
  try {
    const pageSize = 100
    const first = await getActiveSuppliers({ pageNumber: 1, pageSize })
    const firstItems = valueFrom(first, 'data', 'Data')
    if (!Array.isArray(firstItems)) throw new Error('The suppliers endpoint returned an invalid response.')
    const allItems = [...firstItems]
    const total = Number(valueFrom(first, 'totalCount', 'TotalCount'))
    const pages = Number.isFinite(total) ? Math.ceil(total / pageSize) : 1
    for (let page = 2; page <= pages; page += 1) {
      const response = await getActiveSuppliers({ pageNumber: page, pageSize })
      const records = valueFrom(response, 'data', 'Data')
      if (!Array.isArray(records)) throw new Error('The suppliers endpoint returned an invalid response.')
      allItems.push(...records)
    }
    suppliers.value = allItems.map((record) => ({
      id: Number(valueFrom(record, 'id', 'Id')),
      name: String(valueFrom(record, 'name', 'Name') || ''),
    })).filter((supplier) => supplier.id > 0 && supplier.name)
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to load suppliers for purchase filters.'))
  }
}

async function refreshData() {
  await Promise.all([loadPurchases(), loadStatistics()])
}

function goToPage(page) {
  if (page < 1 || page > totalPages.value || page === pageNumber.value) return
  pageNumber.value = page
  loadPurchases()
}

function clearFilters() {
  searchTerm.value = ''
  filters.supplierId = ''
  filters.status = ''
  filters.paymentStatus = ''
  filters.dateFrom = ''
  filters.dateTo = ''
}

function displayPurchaseNumber(purchase) {
  return purchase?.purchaseNumber || `PP-${String(purchase?.id).padStart(6, '0')}`
}

function invoiceReference(notes) {
  const match = String(notes || '').match(/^Invoice \/ Ref No\.: (.+)$/mi)
  return match?.[1]?.trim() || ''
}

function monogram(name) {
  return String(name || '?').trim().split(/\s+/).slice(0, 2).map((part) => part[0] || '').join('').toUpperCase()
}

function money(value) {
  return formatConfiguredCurrency(Number(value) || 0)
}

function formatDate(value) {
  return formatConfiguredDate(value)
}

function purchaseStatusName(status) {
  return ({ 1: 'Pending', 2: 'Received', 3: 'Cancelled' })[Number(status)] || 'Unknown'
}

function paymentStatusName(status, purchaseStatus = 0) {
  if (Number(purchaseStatus) === 3) return `Voided (${({ 1: 'Unpaid', 2: 'Partially paid', 3: 'Paid' })[Number(status)] || 'Unknown'})`
  return ({ 1: 'Unpaid', 2: 'Partially paid', 3: 'Paid' })[Number(status)] || 'Unknown'
}

function purchaseStatusClass(status) {
  return ({ 1: 'bg-secondary-container text-on-secondary-fixed', 2: 'bg-tertiary-fixed text-on-tertiary-fixed-variant', 3: 'bg-error-container text-on-error-container' })[Number(status)] || 'bg-surface-container text-outline'
}

function purchaseDotClass(status) {
  return ({ 1: 'bg-secondary', 2: 'bg-tertiary', 3: 'bg-error' })[Number(status)] || 'bg-outline'
}

function paymentStatusClass(status) {
  return ({ 1: 'bg-error-container text-on-error-container', 2: 'bg-secondary-container text-on-secondary-fixed', 3: 'bg-tertiary-fixed text-on-tertiary-fixed-variant' })[Number(status)] || 'bg-surface-container text-outline'
}

function paymentDotClass(status) {
  return ({ 1: 'bg-error', 2: 'bg-secondary', 3: 'bg-tertiary' })[Number(status)] || 'bg-outline'
}

async function openDetails(id) {
  detailsOpen.value = true
  detailLoading.value = true
  detailError.value = ''
  detail.value = null
  try {
    const record = await getPartsPurchase(id)
    const purchaseNumber = valueFrom(record, 'purchaseNumber', 'PurchaseNumber')
      || purchases.value.find((purchase) => purchase.id === id)?.purchaseNumber
    detail.value = normalizeDetail({ ...record, purchaseNumber })
  } catch (error) {
    detailError.value = toErrorMessage(error, 'Unable to load purchase details.')
  } finally {
    detailLoading.value = false
  }
}

async function openPurchaseItems(purchase) {
  const currentRequestId = ++itemsRequestId
  itemsPurchase.value = purchase
  purchaseItems.value = []
  itemsError.value = ''
  itemsLoading.value = true
  itemsModalOpen.value = true
  try {
    const records = await getPartsPurchaseItems(purchase.id)
    if (currentRequestId !== itemsRequestId) return
    if (!Array.isArray(records)) throw new Error('The purchase items endpoint returned an invalid response.')
    purchaseItems.value = records.map(normalizePurchaseItem)
  } catch (error) {
    if (currentRequestId !== itemsRequestId) return
    itemsError.value = toErrorMessage(error, 'Unable to load items for this purchase.')
  } finally {
    if (currentRequestId === itemsRequestId) itemsLoading.value = false
  }
}

function closePurchaseItems() {
  itemsRequestId += 1
  itemsModalOpen.value = false
  itemsLoading.value = false
}

function closeDetails() {
  detailsOpen.value = false
}

async function openEdit(purchase) {
  if (!canEdit.value) return
  editError.value = ''
  try {
    const record = normalizeDetail(await getPartsPurchase(purchase.id))
    Object.assign(editForm, {
      id: record.id,
      purchaseNumber: record.purchaseNumber || purchase.purchaseNumber,
      supplierId: record.supplierId,
      purchaseDate: String(record.purchaseDate || '').slice(0, 10),
      paymentStatus: record.paymentStatus,
      notes: record.notes || '',
    })
    editOpen.value = true
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to load this purchase for editing.'))
  }
}

function closeEdit() {
  if (editSaving.value) return
  editOpen.value = false
  editError.value = ''
}

async function saveEdit() {
  if (!canEdit.value || editSaving.value || !editForm.id) return
  editSaving.value = true
  editError.value = ''
  try {
    await updatePartsPurchase(editForm.id, {
      SupplierId: Number(editForm.supplierId),
      PurchaseDate: `${editForm.purchaseDate}T00:00:00`,
      PaymentStatus: Number(editForm.paymentStatus),
      Notes: editForm.notes.trim() || null,
    })
    toast.success(`${displayPurchaseNumber(editForm)} updated.`)
    editOpen.value = false
    await refreshData()
  } catch (error) {
    editError.value = toErrorMessage(error, 'Unable to update this purchase.')
  } finally {
    editSaving.value = false
  }
}

function openReceiveConfirmation(purchase) {
  if (!canApprove.value) return
  receiveTarget.value = purchase
  receiveError.value = ''
  receiveModalOpen.value = true
}

function closeReceiveConfirmation() {
  if (busyPurchaseId.value) return
  receiveModalOpen.value = false
  receiveTarget.value = null
  receiveError.value = ''
}

async function receivePurchase() {
  if (!canApprove.value) return
  const purchase = receiveTarget.value
  if (!purchase || busyPurchaseId.value) return
  busyPurchaseId.value = purchase.id
  receiveError.value = ''
  try {
    await receivePartsPurchase(purchase.id)
    toast.success(`${displayPurchaseNumber(purchase)} received and inventory updated.`)
    receiveModalOpen.value = false
    receiveTarget.value = null
    await refreshData()
  } catch (error) {
    receiveError.value = toErrorMessage(error, 'Unable to receive this purchase.')
  } finally {
    busyPurchaseId.value = null
  }
}

function openCancelConfirmation(purchase) {
  if (!canCancel.value) return
  cancelTarget.value = purchase
  cancelError.value = ''
  cancelModalOpen.value = true
}

function closeCancelConfirmation() {
  if (busyPurchaseId.value) return
  cancelModalOpen.value = false
  cancelTarget.value = null
  cancelError.value = ''
}

async function cancelPurchase() {
  if (!canCancel.value) return
  const purchase = cancelTarget.value
  if (!purchase || busyPurchaseId.value) return
  busyPurchaseId.value = purchase.id
  cancelError.value = ''
  try {
    await cancelPartsPurchase(purchase.id)
    toast.success(`${displayPurchaseNumber(purchase)} cancelled.`)
    cancelModalOpen.value = false
    cancelTarget.value = null
    await refreshData()
  } catch (error) {
    cancelError.value = toErrorMessage(error, 'Unable to cancel this purchase.')
  } finally {
    busyPurchaseId.value = null
  }
}

function handleEscape(event) {
  if (event.key !== 'Escape') return
  if (editOpen.value) closeEdit()
  else if (cancelModalOpen.value) closeCancelConfirmation()
  else if (receiveModalOpen.value) closeReceiveConfirmation()
  else if (itemsModalOpen.value) closePurchaseItems()
  else if (detailsOpen.value) closeDetails()
}

watch([searchTerm, () => filters.supplierId, () => filters.status, () => filters.paymentStatus, () => filters.dateFrom, () => filters.dateTo], () => {
  pageNumber.value = 1
  clearTimeout(searchTimer)
  searchTimer = setTimeout(loadPurchases, searchTerm.value.trim() ? 300 : 0)
})

watch(pageSize, () => {
  pageNumber.value = 1
  loadPurchases()
})

async function exportPurchases() {
  if (!canExport.value || exportLoading.value) return
  exportLoading.value = true
  try {
    await downloadCsv('/parts-purchases/export/csv', csvFileName('parts-purchases'))
    toast.success('Parts purchases exported')
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to export parts purchases.'))
  } finally {
    exportLoading.value = false
  }
}

onMounted(() => {
  window.addEventListener('keydown', handleEscape)
  refreshData()
  loadSuppliers()
})

onUnmounted(() => {
  window.removeEventListener('keydown', handleEscape)
  clearTimeout(searchTimer)
  requestId += 1
  itemsRequestId += 1
})
</script>
