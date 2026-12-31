<template>
  <section class="mx-auto w-full max-w-[1680px] px-gutter-lg py-space-lg">
    <div class="mb-space-lg flex flex-col gap-space-xs">
      <nav class="mb-1 flex flex-wrap items-center gap-space-xs text-label-md text-on-surface-variant" aria-label="Breadcrumb">
        <span>Operations</span>
        <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
        <span class="font-semibold text-on-surface">Completed Repairs &amp; Payments</span>
      </nav>
      <div class="flex flex-col justify-between gap-space-md lg:flex-row lg:items-center">
        <div>
          <h1 class="text-headline-lg font-semibold tracking-tight text-on-surface">Completed Repairs &amp; Payments</h1>
          <p class="mt-0.5 text-body-md text-on-surface-variant">Review completed repair invoices and record customer payments.</p>
        </div>
        <div class="flex flex-wrap items-center gap-space-sm">
          <button
            v-if="canExport"
            class="inline-flex h-9 items-center gap-space-xs rounded-lg bg-surface-container-lowest px-space-md text-label-lg text-on-surface shadow-sm transition-colors hover:bg-surface-container-low"
            type="button"
            @click="exportLedger"
          >
            <span class="material-symbols-outlined text-[16px] text-secondary">file_download</span>
            Export Ledger
          </button>
        </div>
      </div>
    </div>

    <div class="mb-space-lg grid grid-cols-1 gap-space-md sm:grid-cols-2 lg:grid-cols-4">
      <article class="flex flex-col justify-between rounded-xl bg-surface-container-lowest p-space-md shadow-sm">
        <div class="mb-space-xs flex items-center justify-between">
          <span class="text-label-md font-semibold uppercase tracking-wider text-outline">Total Completed Repairs</span>
          <span class="flex h-8 w-8 items-center justify-center rounded-lg bg-surface-container-low text-primary">
            <span class="material-symbols-outlined text-[18px]">verified</span>
          </span>
        </div>
        <div>
          <div class="text-headline-xl font-semibold tracking-tight text-on-surface">{{ statisticsLoading ? '…' : formatNumber(statistics?.totalCompletedRepairs) }}</div>
          <div class="mt-1 flex items-center gap-space-xs">
            <span class="rounded bg-surface-container px-1.5 py-0.5 text-label-sm font-semibold text-primary">All time</span>
          </div>
        </div>
      </article>
      <article class="flex flex-col justify-between rounded-xl bg-surface-container-lowest p-space-md shadow-sm">
        <div class="mb-space-xs flex items-center justify-between">
          <span class="text-label-md font-semibold uppercase tracking-wider text-outline">Unpaid Invoices</span>
          <span class="flex h-8 w-8 items-center justify-center rounded-lg bg-amber-50 text-amber-700">
            <span class="material-symbols-outlined text-[18px]">pending_actions</span>
          </span>
        </div>
        <div>
          <div class="text-headline-xl font-semibold tracking-tight text-on-surface">{{ statisticsLoading ? '…' : formatNumber(statistics?.unpaidInvoicesCount) }}</div>
        </div>
      </article>
      <article class="flex flex-col justify-between rounded-xl bg-surface-container-lowest p-space-md shadow-sm">
        <div class="mb-space-xs flex items-center justify-between">
          <span class="text-label-md font-semibold uppercase tracking-wider text-outline">Paid Invoices</span>
          <span class="flex h-8 w-8 items-center justify-center rounded-lg bg-emerald-50 text-emerald-700">
            <span class="material-symbols-outlined text-[18px]">check_circle</span>
          </span>
        </div>
        <div>
          <div class="text-headline-xl font-semibold tracking-tight text-on-surface">{{ statisticsLoading ? '…' : formatNumber(statistics?.paidInvoicesCount) }}</div>
          <div class="mt-1 flex items-center gap-space-xs">
            <span class="rounded bg-emerald-100 px-1.5 py-0.5 text-label-sm font-semibold text-emerald-900">{{ paidRate }}% rate</span>
          </div>
        </div>
      </article>
      <article class="flex flex-col justify-between rounded-xl bg-surface-container-lowest p-space-md shadow-sm">
        <div class="mb-space-xs flex items-center justify-between">
          <span class="text-label-md font-semibold uppercase tracking-wider text-outline">Total Outstanding</span>
          <span class="flex h-8 w-8 items-center justify-center rounded-lg bg-surface-container-high text-primary-container">
            <span class="material-symbols-outlined text-[18px]">payments</span>
          </span>
        </div>
        <div>
          <div class="font-mono text-headline-xl font-semibold tracking-tight text-on-surface">{{ statisticsLoading ? '…' : formatCurrency(statistics?.totalOutstandingAmount) }}</div>
        </div>
      </article>
    </div>
    <p v-if="statisticsError" class="mb-space-md rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
      {{ statisticsError }}
      <button class="ml-2 font-semibold underline" type="button" @click="loadStatistics">Retry</button>
    </p>

    <div class="mb-space-md rounded-xl bg-surface-container-lowest p-space-md shadow-sm">
      <div class="flex flex-col items-stretch justify-between gap-space-md lg:flex-row lg:items-center">
        <label class="relative block min-w-[280px] flex-1">
          <span class="material-symbols-outlined pointer-events-none absolute left-3 top-2.5 text-[18px] text-outline">search</span>
          <input
            v-model="searchTerm"
            class="h-9 w-full rounded-lg bg-surface-container-low pl-9 pr-3 text-body-sm text-on-surface placeholder:text-outline transition-all focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary-container/20"
            placeholder="Search invoice, repair order, customer, or plate..."
            type="search"
            aria-label="Search completed invoices"
          >
        </label>
        <div class="flex flex-wrap items-center gap-space-sm">
          <label class="relative">
            <span class="sr-only">Payment status</span>
            <select v-model="statusFilter" class="h-9 appearance-none rounded-lg bg-surface-container-low pl-space-sm pr-8 text-label-lg text-on-surface focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary-container/20">
              <option value="">Payment Status: All</option>
              <option value="Unpaid">Status: Unpaid</option>
              <option value="Paid">Status: Paid</option>
              <option value="Cancelled">Status: Cancelled</option>
            </select>
            <span class="material-symbols-outlined pointer-events-none absolute right-2 top-2.5 text-[18px] text-outline">expand_more</span>
          </label>
          <div class="flex h-9 items-center gap-1 rounded-lg bg-surface-container-low px-space-sm">
            <span class="material-symbols-outlined text-[16px] text-outline">date_range</span>
            <label>
              <span class="sr-only">From date</span>
              <input v-model="dateFrom" class="w-[122px] bg-transparent font-mono text-body-sm text-on-surface focus:outline-none" type="date" aria-label="Completion date from">
            </label>
            <span class="text-outline">→</span>
            <label>
              <span class="sr-only">To date</span>
              <input v-model="dateTo" class="w-[122px] bg-transparent font-mono text-body-sm text-on-surface focus:outline-none" type="date" aria-label="Completion date to">
            </label>
          </div>
          <label v-if="paymentMethodsReady" class="relative">
            <span class="sr-only">Payment method</span>
            <select v-model="methodFilter" class="h-9 appearance-none rounded-lg bg-surface-container-low pl-space-sm pr-8 text-label-lg text-on-surface focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary-container/20">
              <option value="">Method: All</option>
              <option v-for="method in paymentMethods" :key="method.id" :value="String(method.id)">{{ method.name }}</option>
            </select>
            <span class="material-symbols-outlined pointer-events-none absolute right-2 top-2.5 text-[18px] text-outline">expand_more</span>
          </label>
          <button
            class="inline-flex h-9 items-center gap-space-xs px-space-sm text-label-lg text-outline transition-colors hover:text-error"
            title="Reset filters"
            type="button"
            @click="resetFilters"
          >
            <span class="material-symbols-outlined text-[18px]">restart_alt</span>
            <span class="hidden sm:inline">Reset</span>
          </button>
        </div>
      </div>
    </div>

    <div class="mb-space-lg w-full overflow-hidden rounded-xl bg-surface-container-lowest shadow-sm">
      <ScrollableTable>
        <table class="w-full min-w-[1120px] border-collapse text-left">
          <thead>
            <tr class="select-none bg-surface-container-low text-label-sm font-semibold uppercase tracking-wider text-on-surface-variant">
              <th class="px-space-md py-3">Invoice #</th>
              <th class="px-space-md py-3">Repair Order</th>
              <th class="px-space-md py-3">Customer Profile</th>
              <th class="px-space-md py-3">Vehicle &amp; Plate</th>
              <th class="px-space-md py-3">Completed</th>
              <th class="px-space-md py-3 text-right">Invoice Total</th>
              <th class="px-space-md py-3 text-center">Status</th>
              <th class="px-space-md py-3">Payment Method</th>
              <th class="px-space-md py-3 text-right">Actions</th>
            </tr>
          </thead>
          <tbody class="divide-y divide-surface-container text-body-sm text-on-surface">
            <tr v-if="invoicesError">
              <td colspan="9" class="px-space-md py-space-lg text-center text-error">
                {{ invoicesError }}
                <button class="ml-2 font-semibold underline" type="button" @click="loadInvoices(pageNumber)">Retry</button>
              </td>
            </tr>
            <tr v-else-if="invoicesLoading && !invoices.length">
              <td colspan="9" class="px-space-md py-space-lg text-center text-secondary">Loading completed invoices…</td>
            </tr>
            <tr
              v-for="invoice in pagedInvoices"
              :key="invoice.invoiceId"
              class="cursor-pointer transition-colors hover:bg-surface-container-low/60"
              :class="selectedInvoice?.invoiceId === invoice.invoiceId ? 'bg-primary-fixed/70 hover:bg-primary-fixed/70' : ''"
              @click="selectInvoice(invoice)"
            >
              <td class="whitespace-nowrap px-space-md py-3 font-mono font-semibold text-primary">
                <button class="inline-flex items-center gap-1 hover:underline" type="button" @click.stop="selectInvoice(invoice)">
                  {{ invoice.invoiceNumber }}
                  <span v-if="selectedInvoice?.invoiceId === invoice.invoiceId" class="material-symbols-outlined text-[14px]">open_in_new</span>
                </button>
              </td>
              <td class="px-space-md py-3 font-mono text-on-surface-variant">
                <span class="rounded bg-surface-container-low px-1.5 py-0.5">{{ invoice.repairOrderNumber }}</span>
              </td>
              <td class="px-space-md py-3">
                <div class="flex min-w-40 flex-col">
                  <span class="font-headline-sm font-semibold leading-snug text-on-surface">{{ invoice.customerName }}</span>
                  <span class="font-mono text-label-sm text-outline">{{ invoice.customerPhone }}</span>
                </div>
              </td>
              <td class="px-space-md py-3">
                <div class="flex min-w-52 items-center gap-space-xs">
                  <span class="whitespace-nowrap text-label-lg text-on-surface">{{ invoice.vehicle }}</span>
                  <span class="whitespace-nowrap rounded bg-surface-container-highest px-1.5 py-0.5 font-mono text-label-sm font-bold text-on-surface">{{ invoice.plate }}</span>
                </div>
              </td>
              <td class="whitespace-nowrap px-space-md py-3 font-mono text-on-surface-variant">{{ formatDateTime(invoice.completedAt) }}</td>
              <td class="whitespace-nowrap px-space-md py-3 text-right font-mono font-bold text-on-surface">{{ formatCurrency(invoice.total) }}</td>
              <td class="px-space-md py-3 text-center">
                <span class="inline-flex items-center gap-1 rounded px-2 py-0.5 text-label-md font-semibold" :class="statusClass(invoice.status)">
                  <span v-if="invoice.status === 'Paid'" class="material-symbols-outlined text-[12px]">done</span>
                  <span v-else-if="invoice.status === 'Cancelled'" class="material-symbols-outlined text-[12px]">block</span>
                  <span v-else class="h-1.5 w-1.5 rounded-full bg-amber-500"></span>
                  {{ invoice.status }}
                </span>
              </td>
              <td class="px-space-md py-3">
                <div v-if="invoice.method" class="flex items-center gap-1 font-mono text-label-sm text-on-surface-variant">
                  <span class="material-symbols-outlined text-[14px]" :class="methodIconClass(invoice.method)">{{ methodIcon(invoice.method) }}</span>
                  {{ invoice.method }}
                </div>
                <span v-else class="text-label-sm italic text-outline">— {{ invoice.methodNote }}</span>
              </td>
              <td class="px-space-md py-3 text-right">
                <div class="flex items-center justify-end gap-space-xs">
                  <button
                    v-if="invoice.status === 'Unpaid' && canRecordPayment"
                    class="inline-flex h-7 items-center gap-1 rounded bg-primary-container px-space-sm text-label-md text-on-primary shadow-sm transition-colors hover:bg-primary"
                    type="button"
                    @click.stop="selectInvoice(invoice)"
                  >
                    <span class="material-symbols-outlined text-[14px]">point_of_sale</span>
                    Record Payment
                  </button>
                  <button
                    v-else-if="invoice.status === 'Unpaid' || invoice.status === 'Cancelled'"
                    class="inline-flex h-7 items-center gap-1 rounded bg-surface-container px-space-sm text-label-md text-on-surface-variant transition-colors hover:bg-surface-container-high"
                    type="button"
                    @click.stop="selectInvoice(invoice)"
                  >
                    <span class="material-symbols-outlined text-[14px]">info</span>
                    View Details
                  </button>
                  <button
                    v-else
                    class="inline-flex h-7 items-center gap-1 rounded bg-surface-container px-space-sm text-label-md text-on-surface transition-colors hover:bg-surface-container-high"
                    type="button"
                    @click.stop="openInvoiceModal(invoice)"
                  >
                    <span class="material-symbols-outlined text-[14px]">receipt_long</span>
                    Invoice
                  </button>
                  <button
                    class="flex h-7 w-7 items-center justify-center rounded text-outline transition-colors hover:bg-surface-container-high"
                    :title="`Invoice summary for ${invoice.invoiceNumber}`"
                    type="button"
                    @click.stop="selectInvoice(invoice)"
                  >
                    <span class="material-symbols-outlined text-[16px]">visibility</span>
                  </button>
                </div>
              </td>
            </tr>
            <tr v-if="!invoicesError && !invoicesLoading && !pagedInvoices.length">
              <td colspan="9" class="px-space-md py-space-2xl text-center text-body-sm text-secondary">
                No completed invoices match the selected filters.
              </td>
            </tr>
          </tbody>
        </table>
      </ScrollableTable>
      <footer class="flex flex-col items-center justify-between gap-space-md bg-surface-container-low p-space-md sm:flex-row">
        <div class="flex flex-wrap items-center gap-space-md text-body-sm text-on-surface-variant">
          <span>Showing <strong class="text-on-surface">{{ visibleStart }}–{{ visibleEnd }}</strong> of <strong class="text-on-surface">{{ totalRecords }}</strong> invoices</span>
          <span class="hidden h-4 w-px bg-surface-container-highest sm:inline-block"></span>
          <label class="flex items-center gap-1 text-label-sm text-outline">
            Rows:
            <select v-model.number="pageSize" class="h-7 cursor-pointer rounded bg-surface-container-lowest px-1.5 text-label-md text-on-surface focus:outline-none">
              <option :value="5">5</option>
              <option :value="8">8</option>
              <option :value="20">20</option>
            </select>
          </label>
        </div>
        <div class="flex items-center gap-1">
          <button class="flex h-8 w-8 items-center justify-center rounded bg-surface-container-lowest text-outline transition-colors hover:bg-surface-container-high hover:text-on-surface disabled:opacity-40" type="button" :disabled="pageNumber <= 1 || invoicesLoading" aria-label="Previous page" @click="changePage(pageNumber - 1)">
            <span class="material-symbols-outlined text-[18px]">chevron_left</span>
          </button>
          <span class="px-2 text-label-md text-on-surface">Page {{ pageNumber }} of {{ pageCount }}</span>
          <button class="flex h-8 w-8 items-center justify-center rounded bg-surface-container-lowest text-outline transition-colors hover:bg-surface-container-high hover:text-on-surface disabled:opacity-40" type="button" :disabled="pageNumber >= pageCount || invoicesLoading" aria-label="Next page" @click="changePage(pageNumber + 1)">
            <span class="material-symbols-outlined text-[18px]">chevron_right</span>
          </button>
        </div>
      </footer>
    </div>

    <div class="mb-space-lg grid grid-cols-1 gap-space-lg xl:grid-cols-12">
      <section v-if="canRecordPayment" class="flex flex-col overflow-hidden rounded-xl bg-surface-container-lowest shadow-md xl:col-span-6">
        <header class="flex items-center justify-between gap-space-sm bg-surface-container-low p-space-md">
          <div class="flex items-center gap-space-sm">
            <span class="flex h-8 w-8 items-center justify-center rounded bg-primary-container text-on-primary">
              <span class="material-symbols-outlined text-[18px]">payments</span>
            </span>
            <div>
              <h2 class="text-headline-sm font-semibold text-on-surface">Record Customer Payment</h2>
              <p class="text-label-sm text-outline">Full invoice settlement</p>
            </div>
          </div>
          <span class="rounded bg-primary-fixed px-2 py-0.5 text-label-sm font-semibold text-on-primary-fixed-variant">WORKBENCH</span>
        </header>
        <div v-if="selectedInvoice" class="flex flex-1 flex-col gap-space-md p-space-lg">
          <div class="flex flex-col justify-between gap-space-sm rounded-lg bg-surface-container-low p-space-md sm:flex-row sm:items-center">
            <div>
              <div class="flex flex-wrap items-center gap-2">
                <span class="font-mono text-headline-sm font-bold text-primary">{{ selectedInvoice.invoiceNumber }}</span>
                <span class="rounded bg-surface-container-high px-1.5 py-0.5 font-mono text-label-sm text-on-secondary-fixed">{{ selectedInvoice.repairOrderNumber }}</span>
              </div>
              <p class="mt-1 text-body-sm text-on-surface">
                Customer: <strong>{{ selectedInvoice.customerName }}</strong> ·
                <span class="font-mono text-on-surface-variant">{{ selectedInvoice.vehicle }} ({{ selectedInvoice.plate }})</span>
              </p>
            </div>
            <div class="flex flex-col sm:items-end">
              <span class="text-label-sm uppercase tracking-wider text-outline">Balance Due</span>
              <span class="font-mono text-headline-lg font-semibold leading-none text-primary-container">{{ formatCurrency(balanceDue(selectedInvoice)) }}</span>
            </div>
          </div>

          <fieldset>
            <legend class="mb-1.5 text-label-md font-semibold text-on-surface">Payment Method Tendered</legend>
            <div class="grid grid-cols-1 gap-space-sm sm:grid-cols-3">
              <button
                v-for="method in paymentMethods"
                :key="method.id ?? method.name"
                class="flex h-10 items-center justify-center gap-1.5 rounded-lg text-label-lg transition-colors"
                :class="paymentMethod === method.id ? 'bg-primary-container font-semibold text-on-primary shadow-sm' : 'bg-surface-container-low text-on-surface hover:bg-surface-container'"
                type="button"
                :disabled="method.id == null || paymentSubmitting"
                :aria-pressed="paymentMethod === method.id"
                :title="method.id == null ? 'Payment method ID is not available yet' : method.name"
                @click="paymentMethod = method.id"
              >
                <span class="material-symbols-outlined text-[18px]">{{ method.icon }}</span>
                {{ method.label }}
              </button>
            </div>
          </fieldset>

          <div class="flex items-start gap-space-sm rounded-lg bg-surface-container-high p-space-sm text-on-secondary-fixed">
            <span class="material-symbols-outlined mt-0.5 text-[18px] text-primary">shield</span>
            <p class="text-body-sm">
              <strong>Fiscal Policy Compliance:</strong> This endpoint records full payment and locks the invoice. Select a payment method before confirming.
            </p>
          </div>
          <p v-if="paymentError" class="rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">{{ paymentError }}</p>
          <p v-if="!paymentMethodsReady" class="rounded-lg bg-secondary-container px-space-md py-space-sm text-body-sm text-on-secondary-fixed" role="status">
            Payment submission is unavailable until the payment-method lookup endpoint provides method IDs.
          </p>

          <div class="flex items-center justify-end gap-space-sm pt-space-xs">
            <button class="h-9 rounded-lg bg-surface-container px-space-md text-label-lg text-on-surface transition-colors hover:bg-surface-container-high" type="button" :disabled="paymentSubmitting" @click="resetPaymentForm">
              Reset
            </button>
            <button
              class="flex h-9 items-center gap-1.5 rounded-lg bg-primary-container px-space-lg text-label-lg text-on-primary shadow-sm transition-colors hover:bg-primary disabled:cursor-not-allowed disabled:opacity-50"
              type="button"
              :disabled="selectedInvoice.status === 'Paid' || paymentSubmitting || !canRecordPayment || !canViewPaymentMethods"
              @click="submitPayment"
            >
              <span v-if="paymentSubmitting" class="material-symbols-outlined animate-spin text-[18px]">progress_activity</span>
              <span v-else class="material-symbols-outlined text-[18px]">check_circle</span>
              {{ paymentSubmitting ? 'Recording…' : selectedInvoice.status === 'Unpaid' ? `Confirm Payment (${formatCurrency(balanceDue(selectedInvoice))})` : 'No payment due' }}
            </button>
          </div>
        </div>
        <div v-else class="flex flex-1 items-center justify-center p-space-xl text-center text-body-sm text-secondary">
          Select an invoice to review the payment form.
        </div>
      </section>

      <section class="flex flex-col overflow-hidden rounded-xl bg-surface-container-lowest shadow-md" :class="canRecordPayment ? 'xl:col-span-6' : 'xl:col-span-12'">
        <header class="flex items-center justify-between gap-space-sm bg-surface-container-low p-space-md">
          <div class="flex min-w-0 items-center gap-space-sm">
            <span class="flex h-8 w-8 shrink-0 items-center justify-center rounded bg-surface-container-high text-primary-container">
              <span class="material-symbols-outlined text-[18px]">receipt</span>
            </span>
            <div class="min-w-0">
              <div class="flex flex-wrap items-center gap-2">
                <h2 class="text-headline-sm font-semibold text-on-surface">Invoice Breakdown Preview</h2>
                <span v-if="selectedInvoice" class="rounded bg-surface-container-highest px-1.5 py-0.5 font-mono text-label-sm font-bold text-primary">{{ selectedInvoice.invoiceNumber }}</span>
              </div>
              <p class="text-label-sm text-outline">Itemized details for the selected repair invoice.</p>
            </div>
          </div>
          <div class="flex shrink-0 items-center gap-1">
            <button class="flex h-8 w-8 items-center justify-center rounded text-outline transition-colors hover:bg-surface-container hover:text-on-surface" title="Print invoice" type="button" @click="printSelectedInvoice">
              <span class="material-symbols-outlined text-[18px]">print</span>
            </button>
          </div>
        </header>
        <div v-if="selectedInvoice" class="flex flex-1 flex-col justify-between gap-space-md p-space-lg">
          <div class="grid grid-cols-1 gap-space-sm sm:grid-cols-2">
            <div class="rounded-lg bg-surface-container-low p-space-sm">
              <span class="mb-0.5 block text-label-sm uppercase tracking-wider text-outline">Billed Customer</span>
              <div class="text-headline-sm font-semibold text-on-surface">{{ selectedInvoice.customerName }}</div>
              <div class="font-mono text-body-sm text-on-surface-variant">{{ selectedInvoice.customerPhone }}</div>
              <div class="mt-0.5 text-label-sm text-outline">Invoice {{ selectedInvoice.invoiceNumber }}</div>
            </div>
            <div class="rounded-lg bg-surface-container-low p-space-sm">
              <span class="mb-0.5 block text-label-sm uppercase tracking-wider text-outline">Vehicle Specs</span>
              <div class="text-headline-sm font-semibold text-on-surface">{{ selectedInvoice.vehicle }}</div>
              <div class="font-mono text-body-sm font-bold text-primary">{{ selectedInvoice.plate }}</div>
              <div class="mt-0.5 text-label-sm text-outline">Repair order {{ selectedInvoice.repairOrderNumber }}</div>
            </div>
          </div>

          <div class="flex flex-col">
            <span class="mb-space-xs text-label-md font-semibold uppercase tracking-wider text-outline">Authorized Workshop Charges</span>
            <div class="overflow-hidden rounded-lg bg-surface-container-low">
              <table class="w-full text-left text-body-sm">
                <thead class="bg-surface-container text-label-sm uppercase text-on-surface-variant">
                  <tr>
                    <th class="px-3 py-2">Description</th>
                    <th class="px-3 py-2 text-center">Qty / Hrs</th>
                    <th class="px-3 py-2 text-right">Subtotal</th>
                  </tr>
                </thead>
                <tbody class="divide-y divide-surface-container">
                  <tr v-if="invoiceDetailsLoading">
                    <td colspan="3" class="px-3 py-5 text-center text-secondary">Loading invoice details…</td>
                  </tr>
                  <tr v-else-if="invoiceDetailsError">
                    <td colspan="3" class="px-3 py-5 text-center text-error">
                      {{ invoiceDetailsError }}
                      <button class="ml-1 font-semibold underline" type="button" @click="loadSelectedInvoiceDetails">Retry</button>
                    </td>
                  </tr>
                  <tr v-else-if="!invoiceLineGroups.length">
                    <td colspan="3" class="px-3 py-5 text-center text-secondary">No invoice line items are available.</td>
                  </tr>
                  <tr v-else v-for="line in invoiceLineGroups" :key="line.key" :class="{ 'bg-primary-fixed/20': line.amendment }">
                    <td class="px-3 py-2">
                      <div class="font-medium" :class="line.amendment ? 'text-primary' : 'text-on-surface'">
                        <span v-if="line.amendment" class="material-symbols-outlined mr-1 align-middle text-[14px]">add_task</span>
                        {{ line.description }}
                      </div>
                      <div v-if="line.detail" class="text-label-sm text-outline">{{ line.detail }}</div>
                    </td>
                    <td class="whitespace-nowrap px-3 py-2 text-center font-mono" :class="line.amendment ? 'font-semibold text-primary' : ''">{{ line.quantity }}</td>
                    <td class="whitespace-nowrap px-3 py-2 text-right font-mono" :class="line.amendment ? 'font-bold text-primary' : 'text-on-surface'">{{ formatCurrency(line.total) }}</td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>

          <div class="flex items-center justify-between gap-space-sm rounded-lg bg-surface-container-high p-space-md">
            <div>
              <div class="text-label-sm font-semibold uppercase tracking-wider text-outline">Settlement Net Balance</div>
              <div class="mt-0.5 flex items-center gap-1 text-label-sm font-semibold" :class="selectedInvoice.status === 'Paid' ? 'text-emerald-800' : selectedInvoice.status === 'Cancelled' ? 'text-error' : 'text-amber-800'">
                <span class="h-1.5 w-1.5 rounded-full" :class="selectedInvoice.status === 'Paid' ? 'bg-emerald-500' : selectedInvoice.status === 'Cancelled' ? 'bg-error' : 'bg-amber-500'"></span>
                {{ selectedInvoice.status === 'Paid' ? 'Paid — Settled' : selectedInvoice.status === 'Cancelled' ? 'Cancelled — Voided' : 'Unpaid — Pending Settlement' }}
              </div>
            </div>
            <span class="font-mono text-headline-xl font-bold leading-none text-primary">{{ formatCurrency(invoiceDetails?.totalAmount ?? selectedInvoice.total) }}</span>
          </div>

        </div>
        <div v-else class="flex flex-1 items-center justify-center p-space-xl text-center text-body-sm text-secondary">
          Select an invoice to preview its details.
        </div>
      </section>
    </div>

    <div v-if="invoiceModalOpen" class="invoice-modal-root fixed inset-0 z-[70] flex items-center justify-center p-space-md">
      <button class="absolute inset-0 h-full w-full cursor-default bg-on-surface/40 backdrop-blur-[2px]" aria-label="Close invoice" type="button" @click="closeInvoiceModal"></button>
      <section class="relative flex max-h-[92vh] w-full max-w-5xl flex-col overflow-hidden rounded-xl bg-surface-container-lowest shadow-2xl" role="dialog" aria-modal="true" aria-labelledby="invoice-modal-title">
        <header class="flex items-center justify-between gap-space-sm border-b border-outline-variant/20 bg-surface-container-low px-space-xl py-space-md">
          <div class="flex items-center gap-space-sm">
            <span class="flex h-9 w-9 items-center justify-center rounded-lg bg-primary-fixed text-primary-container">
              <span class="material-symbols-outlined text-[20px]">receipt_long</span>
            </span>
            <div>
              <h2 id="invoice-modal-title" class="text-headline-sm font-semibold text-on-surface">Invoice</h2>
              <p class="text-label-sm text-outline">{{ readField(invoiceModalDetails, 'InvoiceNumber') || selectedInvoice?.invoiceNumber || 'Loading invoice...' }}</p>
            </div>
          </div>
          <div class="flex items-center gap-space-xs">
            <button class="inline-flex h-9 items-center gap-1 rounded-lg bg-surface-container px-space-sm text-label-lg text-on-surface transition-colors hover:bg-surface-container-high disabled:opacity-50" type="button" :disabled="invoiceModalLoading || !!invoiceModalError" @click="printInvoiceModal">
              <span class="material-symbols-outlined text-[18px]">print</span>
              Print
            </button>
            <button class="flex h-9 w-9 items-center justify-center rounded-lg text-on-surface-variant transition-colors hover:bg-surface-container" type="button" aria-label="Close invoice" @click="closeInvoiceModal">
              <span class="material-symbols-outlined text-[20px]">close</span>
            </button>
          </div>
        </header>

        <div class="min-h-0 flex-1 overflow-y-auto p-space-xl">
          <div v-if="invoiceModalLoading" class="flex items-center justify-center py-space-2xl text-body-sm text-secondary">
            <span class="material-symbols-outlined mr-2 animate-spin text-[18px]">progress_activity</span>
            Loading invoice details...
          </div>
          <div v-else-if="invoiceModalError" class="rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
            {{ invoiceModalError }}
          </div>
          <div v-else-if="invoiceModalDetails" class="invoice-print-area mx-auto max-w-4xl rounded-xl border border-outline-variant/20 bg-surface-container-lowest p-space-xl shadow-sm">
            <div class="flex flex-col justify-between gap-space-lg border-b border-outline-variant/20 pb-space-lg sm:flex-row">
              <div class="flex items-start gap-space-md">
                <div class="flex h-14 w-14 shrink-0 items-center justify-center rounded-xl bg-primary-fixed text-primary-container">
                  <img v-if="readField(invoiceModalDetails, 'WorkshopLogoUrl')" :src="readField(invoiceModalDetails, 'WorkshopLogoUrl')" alt="Workshop logo" class="h-14 w-14 rounded-xl object-cover" />
                  <span v-else class="material-symbols-outlined text-[30px]">build_circle</span>
                </div>
                <div>
                  <p class="text-label-sm font-semibold uppercase tracking-wider text-primary">Workshop</p>
                  <h3 class="text-headline-md font-semibold text-on-surface">{{ readField(invoiceModalDetails, 'WorkshopName') || 'Motora Workshop' }}</h3>
                  <p v-if="readField(invoiceModalDetails, 'WorkshopAddress')" class="mt-1 text-body-sm text-on-surface-variant">{{ readField(invoiceModalDetails, 'WorkshopAddress') }}</p>
                  <p v-if="readField(invoiceModalDetails, 'WorkshopPhoneNumber')" class="text-body-sm text-on-surface-variant">{{ readField(invoiceModalDetails, 'WorkshopPhoneNumber') }}</p>
                </div>
              </div>
              <div class="sm:text-right">
                <p class="text-label-sm font-semibold uppercase tracking-wider text-outline">Invoice</p>
                <p class="font-mono text-headline-lg font-semibold text-on-surface">{{ readField(invoiceModalDetails, 'InvoiceNumber') }}</p>
                <p class="mt-1 text-body-sm text-on-surface-variant">Date: <span class="font-mono">{{ formatDateTime(readField(invoiceModalDetails, 'InvoiceDate')) }}</span></p>
                <p v-if="readField(invoiceModalDetails, 'CompletionDate')" class="text-body-sm text-on-surface-variant">Completed: <span class="font-mono">{{ formatDateTime(readField(invoiceModalDetails, 'CompletionDate')) }}</span></p>
                <span class="mt-2 inline-flex items-center gap-1 rounded-full px-2.5 py-1 text-label-md font-semibold" :class="Number(readField(invoiceModalDetails, 'Status')) === 2 || String(readField(invoiceModalDetails, 'Status')).toLowerCase() === 'paid' ? 'bg-tertiary-fixed text-on-tertiary-fixed-variant' : 'bg-secondary-container text-on-secondary-container'">
                  <span class="material-symbols-outlined text-[14px]">{{ Number(readField(invoiceModalDetails, 'Status')) === 2 || String(readField(invoiceModalDetails, 'Status')).toLowerCase() === 'paid' ? 'check_circle' : 'info' }}</span>
                  {{ Number(readField(invoiceModalDetails, 'Status')) === 2 || String(readField(invoiceModalDetails, 'Status')).toLowerCase() === 'paid' ? 'Paid' : 'Invoice' }}
                </span>
              </div>
            </div>

            <div class="mt-space-lg grid grid-cols-1 gap-space-md md:grid-cols-2">
              <div class="rounded-lg bg-surface-container-low p-space-md">
                <p class="mb-1 text-label-sm font-semibold uppercase tracking-wider text-outline">Bill To</p>
                <p class="text-headline-sm font-semibold text-on-surface">{{ readField(invoiceModalDetails, 'CustomerName') || '—' }}</p>
                <p class="text-body-sm text-on-surface-variant">{{ readField(invoiceModalDetails, 'CustomerPhoneNumber') || '' }}</p>
                <p v-if="readField(invoiceModalDetails, 'CustomerAddress')" class="text-body-sm text-on-surface-variant">{{ readField(invoiceModalDetails, 'CustomerAddress') }}</p>
              </div>
              <div class="rounded-lg bg-surface-container-low p-space-md">
                <p class="mb-1 text-label-sm font-semibold uppercase tracking-wider text-outline">Vehicle / Repair</p>
                <p class="text-headline-sm font-semibold text-on-surface">{{ [readField(invoiceModalDetails, 'VehicleMake'), readField(invoiceModalDetails, 'VehicleModel')].filter(Boolean).join(' ') || '—' }}</p>
                <p class="font-mono text-body-sm text-primary">{{ readField(invoiceModalDetails, 'RegistrationNumber') || '' }}</p>
                <p v-if="readField(invoiceModalDetails, 'Vin')" class="text-body-sm text-on-surface-variant">VIN: <span class="font-mono">{{ readField(invoiceModalDetails, 'Vin') }}</span></p>
                <p class="text-body-sm text-on-surface-variant">RO: <span class="font-mono">{{ readField(invoiceModalDetails, 'RepairOrderNumber') || '—' }}</span></p>
              </div>
            </div>

            <div class="mt-space-lg overflow-hidden rounded-lg border border-outline-variant/20">
              <table class="w-full text-left text-body-sm">
                <thead class="bg-surface-container-low text-label-sm uppercase tracking-wider text-secondary">
                  <tr>
                    <th class="px-space-md py-3 font-semibold">Description</th>
                    <th class="px-space-md py-3 text-right font-semibold">Qty</th>
                    <th class="px-space-md py-3 text-right font-semibold">Unit Price</th>
                    <th class="px-space-md py-3 text-right font-semibold">Total</th>
                  </tr>
                </thead>
                <tbody class="divide-y divide-outline-variant/20">
                  <tr v-for="line in invoiceModalLineGroups" :key="line.key" :class="line.amendment ? 'bg-primary-fixed/10' : ''">
                    <td class="px-space-md py-3">
                      <div class="font-medium text-on-surface">{{ line.description }}</div>
                      <div class="text-label-sm text-outline">{{ line.detail }}</div>
                    </td>
                    <td class="px-space-md py-3 text-right font-mono text-on-surface-variant">{{ line.quantity }}</td>
                    <td class="px-space-md py-3 text-right font-mono text-on-surface-variant">{{ formatCurrency(line.unitPrice) }}</td>
                    <td class="px-space-md py-3 text-right font-mono font-medium text-on-surface">{{ formatCurrency(line.total) }}</td>
                  </tr>
                  <tr v-if="!invoiceModalLineGroups.length">
                    <td colspan="4" class="px-space-md py-space-lg text-center text-secondary">No invoice lines available.</td>
                  </tr>
                </tbody>
              </table>
            </div>

            <div class="mt-space-lg flex flex-col justify-end gap-space-md sm:flex-row">
              <div class="w-full max-w-sm rounded-lg bg-surface-container-low p-space-md">
                <div class="flex items-center justify-between py-1 text-body-sm">
                  <span class="text-on-surface-variant">Original Services</span>
                  <span class="font-mono text-on-surface">{{ formatCurrency(readField(invoiceModalDetails, 'OriginalServicesTotal')) }}</span>
                </div>
                <div class="flex items-center justify-between py-1 text-body-sm">
                  <span class="text-on-surface-variant">Original Parts</span>
                  <span class="font-mono text-on-surface">{{ formatCurrency(readField(invoiceModalDetails, 'OriginalPartsTotal')) }}</span>
                </div>
                <div class="flex items-center justify-between py-1 text-body-sm">
                  <span class="text-on-surface-variant">Additional Services</span>
                  <span class="font-mono text-on-surface">{{ formatCurrency(readField(invoiceModalDetails, 'AdditionalServicesTotal')) }}</span>
                </div>
                <div class="flex items-center justify-between py-1 text-body-sm">
                  <span class="text-on-surface-variant">Additional Parts</span>
                  <span class="font-mono text-on-surface">{{ formatCurrency(readField(invoiceModalDetails, 'AdditionalPartsTotal')) }}</span>
                </div>
                <div class="mt-2 border-t border-outline-variant/20 pt-2 flex items-center justify-between">
                  <span class="text-label-lg font-semibold text-on-surface">Total</span>
                  <span class="font-mono text-headline-sm font-semibold text-primary">{{ formatCurrency(readField(invoiceModalDetails, 'TotalAmount')) }}</span>
                </div>
                <div class="flex items-center justify-between py-1 text-body-sm">
                  <span class="text-on-surface-variant">Amount Paid</span>
                  <span class="font-mono text-on-surface">{{ formatCurrency(readField(invoiceModalDetails, 'AmountPaid')) }}</span>
                </div>
                <div class="flex items-center justify-between py-1 text-body-sm">
                  <span class="text-on-surface-variant">Balance</span>
                  <span class="font-mono font-semibold" :class="Math.max(0, Number(readField(invoiceModalDetails, 'TotalAmount') || 0) - Number(readField(invoiceModalDetails, 'AmountPaid') || 0)) <= 0 ? 'text-tertiary' : 'text-error'">{{ formatCurrency(Math.max(0, Number(readField(invoiceModalDetails, 'TotalAmount') || 0) - Number(readField(invoiceModalDetails, 'AmountPaid') || 0))) }}</span>
                </div>
              </div>
            </div>

            <div class="mt-space-lg flex flex-col justify-between gap-space-md border-t border-outline-variant/20 pt-space-md sm:flex-row sm:items-end">
              <div class="text-body-sm text-on-surface-variant">
                <p v-if="readField(invoiceModalDetails, 'PaymentMethod')"><span class="font-semibold text-on-surface">Payment Method:</span> {{ readField(invoiceModalDetails, 'PaymentMethod') }}</p>
                <p v-if="readField(invoiceModalDetails, 'PaymentDate')"><span class="font-semibold text-on-surface">Payment Date:</span> {{ formatDateTime(readField(invoiceModalDetails, 'PaymentDate')) }}</p>

              </div>
              <div v-if="Number(readField(invoiceModalDetails, 'Status')) === 2 || String(readField(invoiceModalDetails, 'Status')).toLowerCase() === 'paid'" class="inline-flex items-center gap-2 self-start rounded-lg border border-tertiary/30 bg-tertiary-fixed/30 px-space-md py-space-sm text-tertiary">
                <span class="material-symbols-outlined text-[22px]" style="font-variation-settings: 'FILL' 1;">verified</span>
                <span class="text-label-lg font-semibold uppercase tracking-wider">Paid in Full</span>
              </div>
            </div>
          </div>
        </div>
      </section>
    </div>
  </section>
</template>

<script setup>
import { computed, nextTick, onBeforeUnmount, onMounted, ref, watch } from 'vue'
import { getCompletedRepairInvoices, getCompletedRepairInvoicesStatistics, getRepairOrderInvoiceDetails } from '../api/repairOrderInvoices.js'
import { recordRepairOrderInvoicePayment } from '../api/repairOrderPayments.js'
import { getPaymentMethods } from '../api/paymentMethods.js'
import { toast } from '../composables/useToast.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'
import { downloadCsv } from '../utils/downloadCsv.js'
import { formatDateTime as formatConfiguredDateTime } from '../utils/dateTime.js'
import { formatCurrency as formatConfiguredCurrency } from '../utils/format.js'

const { hasPermission } = useCurrentUser()
const canViewInvoices = computed(() => hasPermission(PERMISSIONS.InvoicesView))
const canExport = computed(() => hasPermission(PERMISSIONS.InvoicesExport))
const canRecordPayment = computed(() => hasPermission(PERMISSIONS.RepairOrderPaymentsRecord))
const canViewPaymentMethods = computed(() => hasPermission(PERMISSIONS.PaymentMethodsView))

const invoices = ref([])

const paymentMethods = ref([])

const searchTerm = ref('')
const statusFilter = ref('')
const methodFilter = ref('')
const dateFrom = ref('')
const dateTo = ref('')
const pageNumber = ref(1)
const pageSize = ref(8)
const totalRecords = ref(0)
const totalPages = ref(1)
const selectedInvoiceId = ref(null)
const paymentMethod = ref(null)
const statistics = ref(null)
const statisticsError = ref('')
const statisticsLoading = ref(false)
const invoicesError = ref('')
const invoicesLoading = ref(false)
const paymentError = ref('')
const paymentSubmitting = ref(false)
const invoiceDetails = ref(null)
const invoiceDetailsError = ref('')
const invoiceDetailsLoading = ref(false)
const invoiceModalOpen = ref(false)
const invoiceModalDetails = ref(null)
const invoiceModalLoading = ref(false)
const invoiceModalError = ref('')
let invoiceRequestVersion = 0
let detailsRequestVersion = 0
let invoiceSearchTimer

const pageCount = computed(() => Math.max(1, totalPages.value))
const pagedInvoices = computed(() => invoices.value)
const visibleStart = computed(() => totalRecords.value ? (pageNumber.value - 1) * pageSize.value + 1 : 0)
const visibleEnd = computed(() => Math.min(pageNumber.value * pageSize.value, totalRecords.value))
const selectedInvoice = computed(() => (
  invoices.value.find((invoice) => invoice.invoiceId === selectedInvoiceId.value)
  || invoices.value[0]
  || null
))
const selectedPaymentMethod = computed(() => paymentMethods.value.find((method) => method.id === paymentMethod.value) || null)
const paymentMethodsReady = computed(() => paymentMethods.value.length > 0
  && paymentMethods.value.every((method) => Number.isInteger(method.id) && method.id > 0))
const paidRate = computed(() => {
  const total = Number(statistics.value?.totalCompletedRepairs)
  const paid = Number(statistics.value?.paidInvoicesCount)
  return Number.isFinite(total) && total > 0 && Number.isFinite(paid)
    ? ((paid / total) * 100).toFixed(1)
    : '0.0'
})
function buildInvoiceLineGroups(details) {
  if (!details) return []
  const groups = []
  const addLines = (lines, label, amendment = false, reason = '') => {
    for (const [index, line] of (lines || []).entries()) {
      groups.push({
        key: `${label}-${amendment ? 'amendment' : 'original'}-${index}-${line.description}`,
        description: line.description || label,
        detail: reason || (amendment ? 'Approved additional work' : label),
        quantity: line.quantity,
        unitPrice: Number(line.unitPrice) || 0,
        total: Number(line.total) || 0,
        amendment,
      })
    }
  }
  addLines(details.originalServices, 'Service')
  addLines(details.originalParts, 'Part')
  for (const [index, amendment] of (details.additionalAmendments || []).entries()) {
    const reason = amendment.reasonOrDescription || amendment.notes || `Approved amendment ${index + 1}`
    addLines(amendment.services, 'Service', true, reason)
    addLines(amendment.parts, 'Part', true, reason)
  }
  return groups
}

const invoiceLineGroups = computed(() => buildInvoiceLineGroups(invoiceDetails.value))
const invoiceModalLineGroups = computed(() => buildInvoiceLineGroups(invoiceModalDetails.value))

watch([searchTerm, statusFilter, methodFilter, dateFrom, dateTo, pageSize], () => {
  pageNumber.value = 1
  clearTimeout(invoiceSearchTimer)
  invoiceSearchTimer = setTimeout(() => loadInvoices(1), 300)
})

watch(() => selectedInvoice.value?.invoiceId, () => {
  paymentError.value = ''
  loadSelectedInvoiceDetails()
})

onMounted(() => {
  if (canViewInvoices.value) {
    loadInvoices()
    loadStatistics()
  }
  if (canRecordPayment.value && canViewPaymentMethods.value) loadPaymentMethods()
  window.addEventListener('keydown', handleInvoiceKeydown)
})

onBeforeUnmount(() => {
  clearTimeout(invoiceSearchTimer)
  invoiceRequestVersion += 1
  detailsRequestVersion += 1
  window.removeEventListener('keydown', handleInvoiceKeydown)
})

async function loadInvoices(targetPage = pageNumber.value) {
  if (!canViewInvoices.value) {
    invoicesLoading.value = false
    return
  }
  const requestVersion = ++invoiceRequestVersion
  pageNumber.value = targetPage
  invoicesLoading.value = true
  invoicesError.value = ''
  const query = buildInvoiceQuery({ PageNumber: targetPage, PageSize: pageSize.value })
  try {
    const response = await getCompletedRepairInvoices(query)
    const data = readField(response, 'Data')
    if (!Array.isArray(data)) throw new Error('The server returned an invalid completed-invoices list.')
    const loadedInvoices = data.map(normalizeInvoice)
    if (requestVersion !== invoiceRequestVersion) return

    invoices.value = loadedInvoices
    totalRecords.value = Number(readField(response, 'TotalRecords')) || 0
    totalPages.value = Math.max(1, Number(readField(response, 'TotalPages')) || 1)
    if (!loadedInvoices.some((invoice) => invoice.invoiceId === selectedInvoiceId.value)) {
      selectedInvoiceId.value = loadedInvoices[0]?.invoiceId ?? null
    }
  } catch (error) {
    if (requestVersion === invoiceRequestVersion) {
      invoicesError.value = `Unable to load completed invoices: ${errorMessage(error)}`
      invoices.value = []
      totalRecords.value = 0
      totalPages.value = 1
      selectedInvoiceId.value = null
    }
  } finally {
    if (requestVersion === invoiceRequestVersion) invoicesLoading.value = false
  }
}

async function loadStatistics() {
  if (!canViewInvoices.value) {
    statisticsLoading.value = false
    return
  }
  statisticsLoading.value = true
  statisticsError.value = ''
  try {
    const response = await getCompletedRepairInvoicesStatistics()
    const values = {
      totalCompletedRepairs: Number(readField(response, 'TotalCompletedRepairs')),
      unpaidInvoicesCount: Number(readField(response, 'UnpaidInvoicesCount')),
      paidInvoicesCount: Number(readField(response, 'PaidInvoicesCount')),
      totalOutstandingAmount: Number(readField(response, 'TotalOutstandingAmount')),
    }
    if (Object.values(values).some((value) => !Number.isFinite(value))) {
      throw new Error('The server returned invalid invoice statistics.')
    }
    statistics.value = values
  } catch (error) {
    statistics.value = null
    statisticsError.value = `Unable to load invoice statistics: ${errorMessage(error)}`
  } finally {
    statisticsLoading.value = false
  }
}

async function loadSelectedInvoiceDetails() {
  if (!canViewInvoices.value) {
    invoiceDetailsLoading.value = false
    return
  }
  const invoice = selectedInvoice.value
  const requestVersion = ++detailsRequestVersion
  invoiceDetails.value = null
  invoiceDetailsError.value = ''
  if (!invoice) {
    invoiceDetailsLoading.value = false
    return
  }

  invoiceDetailsLoading.value = true
  try {
    const details = await getRepairOrderInvoiceDetails(invoice.invoiceId)
    if (requestVersion === detailsRequestVersion) invoiceDetails.value = details
  } catch (error) {
    if (requestVersion === detailsRequestVersion) {
      invoiceDetailsError.value = `Unable to load invoice details: ${errorMessage(error)}`
    }
  } finally {
    if (requestVersion === detailsRequestVersion) invoiceDetailsLoading.value = false
  }
}

function paymentMethodIcon(name = '') {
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

async function loadPaymentMethods() {
  if (!canRecordPayment.value || !canViewPaymentMethods.value) {
    paymentMethods.value = []
    return
  }
  try {
    const response = await getPaymentMethods({ isActive: true })
    if (!Array.isArray(response)) throw new Error('Invalid payment methods response.')
    paymentMethods.value = response.map((record) => {
      const id = Number(readField(record, 'Id'))
      const name = String(readField(record, 'Name') || '').trim()
      if (!Number.isInteger(id) || id <= 0 || !name) return null
      return { id, name, label: name, icon: paymentMethodIcon(name) }
    }).filter(Boolean)

    if (paymentMethod.value != null && !paymentMethods.value.some((method) => method.id === paymentMethod.value)) {
      paymentMethod.value = null
    }
  } catch (error) {
    paymentMethods.value = []
    toast.error(`Unable to load payment methods: ${errorMessage(error)}`)
  }
}

function buildInvoiceQuery(paging) {
  const query = { ...paging }
  const search = searchTerm.value.trim()
  if (search) query.Search = search
  if (statusFilter.value) query.PaymentStatus = { Unpaid: 1, Paid: 2, Cancelled: 3 }[statusFilter.value]
  if (dateFrom.value) query.CompletionDateFrom = dateFrom.value
  if (dateTo.value) query.CompletionDateTo = dateTo.value
  if (methodFilter.value) query.PaymentMethod = Number(methodFilter.value)
  return query
}

function normalizeInvoice(record) {
  const invoiceId = Number(readField(record, 'InvoiceId'))
  if (!Number.isInteger(invoiceId) || invoiceId <= 0) {
    throw new Error('The server returned an invoice without a valid ID.')
  }
  const paymentStatus = readField(record, 'PaymentStatus')
  const statusValue = String(paymentStatus ?? '').toLowerCase()
  const status = {
    '1': 'Unpaid',
    unpaid: 'Unpaid',
    '2': 'Paid',
    paid: 'Paid',
    '3': 'Cancelled',
    canceled: 'Cancelled',
    cancelled: 'Cancelled',
  }[statusValue]
  if (!status) throw new Error(`The server returned an unknown payment status: ${paymentStatus}.`)

  const method = String(readField(record, 'PaymentMethod') || '')
  return {
    invoiceId,
    invoiceNumber: String(readField(record, 'InvoiceNumber') || `Invoice #${invoiceId}`),
    invoiceDate: readField(record, 'InvoiceDate'),
    repairOrderId: Number(readField(record, 'RepairOrderId')),
    repairOrderNumber: String(readField(record, 'RepairOrderNumber') || 'Repair order unavailable'),
    customerName: String(readField(record, 'CustomerName') || 'Customer unavailable'),
    customerPhone: String(readField(record, 'CustomerPhone') || ''),
    vehicle: [readField(record, 'VehicleMake'), readField(record, 'VehicleModel')].filter(Boolean).join(' ') || 'Vehicle unavailable',
    plate: String(readField(record, 'VehicleRegistrationNumber') || ''),
    completedAt: readField(record, 'CompletionDate'),
    total: Number(readField(record, 'TotalAmount')) || 0,
    status,
    method,
    methodType: methodKind(method),
    methodNote: status === 'Unpaid' ? 'Awaiting Checkout' : '',
  }
}

function readField(record, key) {
  if (!record) return undefined
  const camelKey = key.charAt(0).toLowerCase() + key.slice(1)
  return record[key] ?? record[camelKey]
}

function errorMessage(error) {
  const data = error?.response?.data
  if (typeof data === 'string' && data.trim()) return data
  const message = readField(data, 'Message') ?? readField(data, 'Title')
  if (typeof message === 'string') return message
  if (data?.errors && typeof data.errors === 'object') return Object.values(data.errors).flat().join(' ')
  return error?.message || 'An unexpected error occurred.'
}

function selectInvoice(invoice) {
  selectedInvoiceId.value = invoice.invoiceId
}

function changePage(targetPage) {
  if (targetPage < 1 || targetPage > pageCount.value || invoicesLoading.value) return
  loadInvoices(targetPage)
}

function statusClass(status) {
  return {
    Unpaid: 'bg-amber-50 text-amber-800',
    Paid: 'bg-emerald-50 text-emerald-800',
    Cancelled: 'bg-error-container text-on-error-container',
  }[status] || 'bg-surface-container text-on-surface-variant'
}

function methodKind(method) {
  const name = String(method || '').toLowerCase()
  if (name.includes('cash')) return 'cash'
  if (name.includes('bank') || name.includes('wire') || name.includes('transfer')) return 'bank'
  if (name.includes('card') || name.includes('terminal')) return 'card'
  return 'other'
}

function methodIcon(method) {
  const kind = methodKind(method)
  return { card: 'credit_card', bank: 'account_balance', cash: 'payments' }[kind] || 'info'
}

function methodIconClass(method) {
  const kind = methodKind(method)
  return kind === 'card' ? 'text-primary' : ['bank', 'cash'].includes(kind) ? 'text-tertiary' : 'text-outline'
}

function formatCurrency(value) {
  if (value == null || !Number.isFinite(Number(value))) return '—'
  return formatConfiguredCurrency(Number(value))
}

function formatNumber(value) {
  if (value == null || !Number.isFinite(Number(value))) return '—'
  return new Intl.NumberFormat('en-US').format(Number(value))
}

function formatDateTime(value) {
  return formatConfiguredDateTime(value, 'Date unavailable')
}

function balanceDue(invoice) {
  if (!invoice || invoice.status === 'Paid' || invoice.status === 'Cancelled') return 0
  if (invoiceDetails.value?.invoiceId === invoice.invoiceId) {
    return Math.max(0, Number(invoiceDetails.value.totalAmount) - Number(invoiceDetails.value.amountPaid))
  }
  return invoice.total
}

function resetFilters() {
  searchTerm.value = ''
  statusFilter.value = ''
  methodFilter.value = ''
  dateFrom.value = ''
  dateTo.value = ''
}

function resetPaymentForm() {
  paymentMethod.value = null
}

async function submitPayment() {
  if (!canRecordPayment.value || !canViewPaymentMethods.value) {
    paymentError.value = 'You do not have permission to record customer payments.'
    return
  }
  const invoice = selectedInvoice.value
  if (!invoice || invoice.status !== 'Unpaid' || paymentSubmitting.value) return
  if (!selectedPaymentMethod.value || !Number.isInteger(selectedPaymentMethod.value.id)) {
    paymentError.value = 'Payment method IDs are unavailable. Load payment methods before recording payment.'
    return
  }

  paymentSubmitting.value = true
  paymentError.value = ''
  try {
    await recordRepairOrderInvoicePayment(invoice.invoiceId, {
      InvoiceId: invoice.invoiceId,
      PaymentMethod: selectedPaymentMethod.value.id,
    })
    toast.success(`Payment recorded for ${invoice.invoiceNumber}.`)
    await Promise.all([loadInvoices(pageNumber.value), loadStatistics()])
    await loadSelectedInvoiceDetails()
  } catch (error) {
    paymentError.value = `Unable to record payment: ${errorMessage(error)}`
  } finally {
    paymentSubmitting.value = false
  }
}

async function openInvoiceModal(invoice) {
  if (!canViewInvoices.value || !invoice) return
  selectedInvoiceId.value = invoice.invoiceId
  invoiceModalOpen.value = true
  invoiceModalLoading.value = true
  invoiceModalError.value = ''
  invoiceModalDetails.value = null
  try {
    const details = await getRepairOrderInvoiceDetails(invoice.invoiceId)
    invoiceModalDetails.value = details
  } catch (error) {
    invoiceModalError.value = `Unable to load invoice: ${errorMessage(error)}`
  } finally {
    invoiceModalLoading.value = false
  }
}

function closeInvoiceModal() {
  invoiceModalOpen.value = false
}

async function printInvoiceModal() {
  if (!canViewInvoices.value) return
  const invoiceId = Number(readField(invoiceModalDetails.value, 'InvoiceId')) || selectedInvoice.value?.invoiceId
  if (!invoiceId) return
  try {
    invoiceModalError.value = ''
    invoiceModalDetails.value = await getRepairOrderInvoiceDetails(invoiceId)
    invoiceModalLoading.value = false
  } catch (error) {
    invoiceModalLoading.value = false
    invoiceModalError.value = `Unable to load invoice: ${errorMessage(error)}`
    return
  }
  await nextTick()
  await new Promise((resolve) => requestAnimationFrame(() => requestAnimationFrame(resolve)))
  document.body.classList.add('printing-invoice')
  const cleanup = () => document.body.classList.remove('printing-invoice')
  window.addEventListener('afterprint', cleanup, { once: true })
  window.print()
}

function handleInvoiceKeydown(event) {
  if (event.key === 'Escape' && invoiceModalOpen.value) closeInvoiceModal()
}

async function printSelectedInvoice() {
  if (!selectedInvoice.value) return
  await openInvoiceModal(selectedInvoice.value)
}

async function exportLedger() {
  if (!canExport.value) return
  try {
    await downloadCsv('/repair-order-invoices/export/csv', 'completed-repairs-ledger.csv')
    toast.success('Invoice ledger exported')
  } catch (error) {
    toast.error(`Unable to export the invoice ledger: ${errorMessage(error)}`)
  }
}
</script>

<style>
@media print {
  body.printing-invoice * {
    visibility: hidden !important;
  }
  body.printing-invoice .invoice-modal-root,
  body.printing-invoice .invoice-modal-root * {
    visibility: visible !important;
  }
  body.printing-invoice .invoice-modal-root {
    position: absolute !important;
    inset: 0 !important;
    padding: 0 !important;
    overflow: visible !important;
    background: white !important;
    display: block !important;
  }
  body.printing-invoice .invoice-modal-root > section {
    max-height: none !important;
    height: auto !important;
    overflow: visible !important;
    box-shadow: none !important;
    border-radius: 0 !important;
  }
  body.printing-invoice .invoice-modal-root > section > header {
    display: none !important;
  }
  body.printing-invoice .invoice-modal-root > section > div {
    overflow: visible !important;
    height: auto !important;
    max-height: none !important;
    padding: 0 !important;
  }
  body.printing-invoice .invoice-print-area {
    position: static !important;
    margin: 0 !important;
    max-width: 100% !important;
    width: 100% !important;
    border: none !important;
    box-shadow: none !important;
    border-radius: 0 !important;
    overflow: visible !important;
  }
  body.printing-invoice .invoice-modal-root button {
    display: none !important;
  }
}
</style>


