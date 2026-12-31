<template>
  <section class="mx-auto w-full max-w-[1680px] px-space-md pb-28 pt-space-md sm:px-space-xl">
    <header class="mb-space-xl flex flex-col justify-between gap-space-md md:flex-row md:items-center">
      <div class="flex flex-col gap-space-xs">
        <nav class="flex items-center gap-1.5 text-label-md text-on-surface-variant" aria-label="Breadcrumb">
          <RouterLink class="transition-colors hover:text-primary" to="/parts">Inventory &amp; Management</RouterLink>
          <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
          <span>Purchases</span>
          <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
          <span class="font-semibold text-on-surface">New Purchase</span>
        </nav>
        <div class="flex flex-wrap items-center gap-space-md">
          <h1 class="text-headline-xl font-semibold tracking-tight text-on-surface">New Parts Purchase</h1>
        </div>
        <p class="text-body-md text-on-surface-variant">
          Create a purchase order and batch-register stock line items directly into warehouse inventory.
        </p>
      </div>
      <div class="flex flex-wrap items-center gap-space-sm self-start md:self-auto">
        <button
          class="flex h-9 items-center gap-1.5 rounded-lg bg-surface-container-lowest px-space-md text-label-lg text-on-surface shadow-sm transition-colors hover:bg-surface-container-high"
          type="button"
          @click="cancelPurchase"
        >
          <span class="material-symbols-outlined text-[18px] text-outline">close</span>
          Discard
        </button>
        <button
          class="flex h-9 items-center gap-space-xs rounded-lg bg-primary-container px-space-lg text-label-lg text-on-primary shadow-sm transition-colors hover:bg-primary disabled:cursor-not-allowed disabled:opacity-60"
          type="button"
          :disabled="submitting || !parts.length || lookupsLoading"
          @click="openConfirmation"
        >
          <span class="material-symbols-outlined text-[18px]">verified</span>
          <span>Create Purchase</span>
          <span class="ml-1 rounded-full bg-surface-container-lowest/20 px-1.5 py-0.5 text-label-sm">{{ parts.length }} Parts</span>
        </button>
      </div>
    </header>

    <div v-if="createdPurchase" class="mb-space-lg flex flex-col justify-between gap-space-md rounded-xl border border-tertiary/20 bg-tertiary-fixed/40 p-space-md sm:flex-row sm:items-center">
      <div class="flex items-start gap-space-sm">
        <span class="material-symbols-outlined mt-0.5 text-tertiary">check_circle</span>
        <div>
          <p class="text-headline-sm text-on-surface">Purchase created successfully</p>
          <p class="mt-0.5 text-body-sm text-on-surface-variant">
            Purchase #{{ createdPurchase.id ?? createdPurchase.Id }} was saved for {{ supplierName(createdPurchase.supplierId ?? createdPurchase.SupplierId) }}.
          </p>
        </div>
      </div>
      <button class="h-9 shrink-0 rounded-lg bg-surface-container-lowest px-space-md text-label-lg text-on-surface shadow-sm hover:bg-surface-container" type="button" @click="resetPurchase">
        Create Another
      </button>
    </div>

    <div v-if="lookupsError" class="mb-space-lg flex items-center justify-between gap-space-sm rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
      <span>{{ lookupsError }}</span>
      <button class="shrink-0 rounded bg-surface-container-lowest px-space-sm py-1 text-label-md text-on-surface" type="button" :disabled="lookupsLoading" @click="loadLookups">
        {{ lookupsLoading ? 'Loading...' : 'Retry' }}
      </button>
    </div>

    <section class="mb-space-xl overflow-hidden rounded-xl bg-surface-container-lowest shadow-sm">
      <div class="flex flex-wrap items-center justify-between gap-space-md px-space-xl py-space-md shadow-[0_1px_0_rgba(15,23,42,0.06)]">
        <div class="flex items-center gap-space-sm">
          <span class="material-symbols-outlined text-[20px] text-primary-container">receipt_long</span>
          <h2 class="text-headline-sm text-on-surface">Purchase Header &amp; Vendor Information</h2>
        </div>
        <span class="text-body-sm text-outline">Applies to all parts in this purchase</span>
      </div>

      <div class="grid grid-cols-1 gap-space-lg p-space-xl md:grid-cols-2 lg:grid-cols-12">
        <div class="flex flex-col gap-1.5 lg:col-span-4">
          <label class="flex items-center justify-between text-label-lg text-on-surface" for="purchase-supplier">
            <span>Supplier <span class="font-bold text-error">*</span></span>
            <RouterLink class="flex items-center gap-0.5 text-label-sm text-primary hover:underline" to="/suppliers">
              <span class="material-symbols-outlined text-[14px]">add</span>New Vendor
            </RouterLink>
          </label>
          <select
            id="purchase-supplier"
            v-model.number="purchase.supplierId"
            class="h-10 w-full rounded-lg bg-surface-container-low px-3 text-label-lg text-on-surface transition-colors focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary-container/20 disabled:opacity-60"
            :disabled="lookupsLoading || !suppliers.length || parts.length > 0"
            required
          >
            <option :value="0" disabled>{{ lookupsLoading ? 'Loading suppliers...' : 'Select an active supplier' }}</option>
            <option v-for="supplier in suppliers" :key="supplier.id" :value="supplier.id">
              {{ supplier.name }}{{ supplier.taxNumber ? ` · ${supplier.taxNumber}` : '' }}
            </option>
          </select>
          <span v-if="parts.length" class="text-label-sm text-outline">Remove all line items to change supplier.</span>
          <div class="mt-0.5 flex flex-wrap items-center gap-space-xs">
            <span v-if="selectedSupplier?.taxNumber" class="rounded bg-surface-container-high px-1.5 py-0.5 font-mono text-label-sm text-on-surface-variant">
              TAX-ID: {{ selectedSupplier.taxNumber }}
            </span>
            <span v-if="selectedSupplier?.phone" class="text-label-sm text-outline">{{ selectedSupplier.phone }}</span>
            <span v-if="selectedSupplier" class="ml-auto flex items-center gap-0.5 text-label-sm font-medium text-tertiary">
              <span class="material-symbols-outlined text-[12px]">check_circle</span>Active Supplier
            </span>
            <span v-if="!lookupsLoading && !suppliers.length" class="text-label-sm text-error">No active suppliers available.</span>
          </div>
        </div>

        <div class="flex flex-col gap-1.5 lg:col-span-2">
          <label class="text-label-lg text-on-surface" for="purchase-date">Purchase Date <span class="font-bold text-error">*</span></label>
          <div class="relative flex items-center">
            <span class="material-symbols-outlined pointer-events-none absolute left-3 text-[18px] text-outline">calendar_today</span>
            <input id="purchase-date" v-model="purchase.purchaseDate" class="h-10 w-full rounded-lg bg-surface-container-low pl-9 pr-3 text-body-md text-on-surface transition-colors focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary-container/20" type="date" required />
          </div>
          <span class="text-label-sm text-outline">Posting date for inventory books</span>
        </div>

        <div class="flex flex-col gap-1.5 lg:col-span-2">
          <label class="text-label-lg text-on-surface" for="purchase-status">Purchase Status <span class="font-bold text-error">*</span></label>
          <select id="purchase-status" v-model.number="purchase.status" class="h-10 w-full rounded-lg bg-surface-container-low px-3 text-label-lg text-on-surface focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary-container/20">
            <option :value="1">Pending Inspection</option>
            <option :value="2">Received / Stocked</option>
            <option :value="3">Cancelled</option>
          </select>
          <span class="text-label-sm text-outline">{{ purchase.status === 2 ? 'Received units will be added to stock.' : 'Units will not be added to stock until received.' }}</span>
        </div>

        <div class="flex flex-col gap-1.5 lg:col-span-2">
          <label class="text-label-lg text-on-surface" for="payment-status">Payment Status <span class="font-bold text-error">*</span></label>
          <select id="payment-status" v-model.number="purchase.paymentStatus" class="h-10 w-full rounded-lg bg-surface-container-low px-3 text-label-lg text-on-surface focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary-container/20">
            <option :value="1">Unpaid</option>
            <option :value="2">Partially Paid</option>
            <option :value="3">Paid</option>
          </select>
          <span class="text-label-sm text-outline">Payment state for this purchase</span>
        </div>

        <div class="flex flex-col gap-1.5 lg:col-span-2">
          <label class="text-label-lg text-on-surface" for="purchase-reference">Invoice / Ref No.</label>
          <input
            id="purchase-reference"
            v-model="referenceNumber"
            class="h-10 w-full rounded-lg bg-surface-container-low px-3 font-mono text-body-md text-on-surface placeholder:text-outline focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary-container/20"
            maxlength="255"
            placeholder="Optional reference"
            type="text"
          />
          <span class="text-label-sm text-outline">Stored in internal notes</span>
        </div>

        <div class="flex flex-col gap-1.5 pt-space-xs lg:col-span-12">
          <label class="flex items-center justify-between text-label-lg text-on-surface" for="purchase-notes">
            <span>Consignment Delivery Notes</span>
            <span class="text-label-sm text-outline">Optional · Internal shop visibility only</span>
          </label>
          <textarea
            id="purchase-notes"
            v-model="purchase.notes"
            class="w-full resize-none rounded-lg bg-surface-container-low p-3 text-body-md text-on-surface placeholder:text-outline transition-colors focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary-container/20"
            maxlength="4000"
            placeholder="Add delivery instructions or handling precautions..."
            rows="2"
          ></textarea>
        </div>
      </div>
    </section>

    <section class="mb-space-xl flex flex-col overflow-hidden rounded-xl bg-surface-container-lowest shadow-sm">
      <div class="flex flex-col justify-between gap-space-md p-space-lg shadow-[0_1px_0_rgba(15,23,42,0.06)] md:flex-row md:items-center">
        <div class="flex flex-col">
          <div class="flex items-center gap-space-sm">
            <h2 class="text-headline-sm text-on-surface">Parts Line Items</h2>
            <span class="rounded-full bg-primary-fixed px-2 py-0.5 text-label-md font-semibold text-on-primary-fixed-variant">{{ parts.length }} Items</span>
          </div>
          <p class="text-body-sm text-on-surface-variant">Choose from parts linked to the selected supplier.</p>
        </div>
        <div class="flex flex-wrap items-center gap-space-sm">
          <div class="relative min-w-[220px] flex-1">
            <span class="material-symbols-outlined absolute left-2.5 top-1/2 -translate-y-1/2 text-[18px] text-outline">search</span>
            <input
              v-model="partFilter"
              class="h-9 w-full rounded-lg bg-surface-container-low pl-8 pr-3 text-body-sm text-on-surface placeholder:text-outline focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary-container/20"
              placeholder="Filter added parts by SKU or title..."
              type="search"
              aria-label="Filter purchase line items"
            />
          </div>
          <button class="flex h-9 items-center gap-1.5 rounded-lg bg-primary-container px-space-md text-label-lg text-on-primary shadow-sm transition-colors hover:bg-primary disabled:cursor-not-allowed disabled:opacity-60" type="button" :disabled="!purchase.supplierId || supplierPartsLoading" @click="openPartDrawer()">
            <span class="material-symbols-outlined text-[18px]">add_circle</span>
            Add Part to Line Items
          </button>
        </div>
      </div>

      <ScrollableTable v-if="parts.length" scroll-class="w-full">
        <table class="w-full min-w-[1320px] border-collapse text-left">
          <thead class="bg-surface-container-low text-label-sm uppercase tracking-wider text-on-surface-variant shadow-[0_1px_0_rgba(15,23,42,0.06)]">
            <tr>
              <th class="px-4 py-3 font-semibold">SKU / Code</th>
              <th class="min-w-[220px] px-4 py-3 font-semibold">Part Name &amp; Description</th>
              <th class="px-3 py-3 font-semibold">Brand</th>
              <th class="px-3 py-3 font-semibold">Category</th>
              <th class="px-3 py-3 text-right font-semibold">Cost Price</th>
              <th class="px-3 py-3 text-right font-semibold">Selling Price</th>
              <th class="px-3 py-3 text-center font-semibold">Qty</th>
              <th class="px-3 py-3 font-semibold">Min Stock</th>
              <th class="px-3 py-3 font-semibold">Storage Location</th>
              <th class="px-3 py-3 font-semibold">Barcode</th>
              <th class="px-4 py-3 text-right font-semibold">Total Cost</th>
              <th class="px-3 py-3 text-center font-semibold">Actions</th>
            </tr>
          </thead>
          <tbody class="divide-y divide-surface-container-high text-body-md">
            <tr v-for="part in filteredParts" :key="part.localId" class="group transition-colors hover:bg-surface-container-low/60">
              <td class="px-4 py-3.5">
                <span class="rounded bg-surface-container px-2 py-1 font-mono text-label-sm font-bold text-on-surface">{{ part.sku }}</span>
              </td>
              <td class="px-4 py-3.5">
                <div class="flex max-w-xs flex-col">
                  <span class="text-headline-sm text-on-surface transition-colors group-hover:text-primary">{{ part.name }}</span>
                  <span class="truncate text-body-sm text-outline">{{ part.description || 'No description provided' }}</span>
                </div>
              </td>
              <td class="px-3 py-3.5">
                <span class="inline-flex items-center gap-1 rounded-full bg-surface-container px-2 py-0.5 text-label-sm font-semibold text-on-surface">
                  <span class="h-1.5 w-1.5 rounded-full bg-primary-container"></span>{{ brandName(part.brandId) }}
                </span>
              </td>
              <td class="px-3 py-3.5">
                <span class="rounded bg-surface-container px-2 py-0.5 text-label-sm text-on-surface-variant">{{ categoryName(part.categoryId) }}</span>
              </td>
              <td class="px-3 py-3.5 text-right font-mono font-medium text-secondary">{{ money(part.costPrice) }}</td>
              <td class="px-3 py-3.5 text-right">
                <div class="flex flex-col items-end">
                  <span class="font-mono font-semibold text-on-surface">{{ money(part.sellingPrice) }}</span>
                  <span class="text-label-sm font-semibold text-tertiary">{{ markup(part) }}</span>
                </div>
              </td>
              <td class="px-3 py-3.5 text-center">
                <div class="inline-flex items-center rounded-lg bg-surface-container-low p-0.5">
                  <button class="flex h-6 w-6 items-center justify-center rounded text-outline transition-colors hover:bg-surface-container-lowest hover:text-on-surface disabled:opacity-40" type="button" :disabled="part.quantityInStock <= 1" :aria-label="`Decrease ${part.name} quantity`" @click="changeQuantity(part, -1)">-</button>
                  <span class="w-9 text-center text-headline-sm font-semibold text-on-surface">{{ part.quantityInStock }}</span>
                  <button class="flex h-6 w-6 items-center justify-center rounded text-outline transition-colors hover:bg-surface-container-lowest hover:text-on-surface" type="button" :aria-label="`Increase ${part.name} quantity`" @click="changeQuantity(part, 1)">+</button>
                </div>
              </td>
              <td class="px-3 py-3.5">
                <span class="rounded-full bg-surface-container-high px-2 py-0.5 text-label-sm text-on-surface-variant">Min: {{ part.minimumStock }}</span>
              </td>
              <td class="px-3 py-3.5">
                <span class="flex items-center gap-1 text-label-sm text-on-surface">
                  <span class="material-symbols-outlined text-[14px] text-outline">shelves</span>{{ part.location || '—' }}
                </span>
              </td>
              <td class="px-3 py-3.5">
                <span class="flex items-center gap-1 font-mono text-label-sm text-outline">
                  <span class="material-symbols-outlined text-[14px]">barcode</span>{{ part.barcode || '—' }}
                </span>
              </td>
              <td class="px-4 py-3.5 text-right font-mono text-headline-sm font-bold text-primary-container">{{ money(lineCost(part)) }}</td>
              <td class="px-3 py-3.5 text-center">
                <div class="inline-flex items-center gap-1">
                  <button class="flex h-7 w-7 items-center justify-center rounded text-outline transition-colors hover:bg-surface-container hover:text-primary" :aria-label="`Edit ${part.name}`" title="Edit row" type="button" @click="openPartDrawer(part)">
                    <span class="material-symbols-outlined text-[16px]">edit</span>
                  </button>
                  <button class="flex h-7 w-7 items-center justify-center rounded text-outline transition-colors hover:bg-error-container/40 hover:text-error" :aria-label="`Remove ${part.name}`" title="Remove part" type="button" @click="removePart(part)">
                    <span class="material-symbols-outlined text-[16px]">delete</span>
                  </button>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </ScrollableTable>
      <div v-else class="flex flex-col items-center justify-center px-4 py-12 text-center">
        <div class="mb-space-sm flex h-12 w-12 items-center justify-center rounded-full bg-surface-container-low text-outline">
          <span class="material-symbols-outlined text-[24px]">inventory_2</span>
        </div>
        <p class="text-headline-sm text-on-surface">{{ partFilter ? 'No matching line items' : 'No parts added yet' }}</p>
        <p class="mt-1 max-w-md text-body-sm text-on-surface-variant">Add a part to calculate the purchase total and submit your purchase order.</p>
        <button class="mt-space-md flex h-9 items-center gap-1.5 rounded-lg bg-primary-container px-space-md text-label-lg text-on-primary transition-colors hover:bg-primary disabled:cursor-not-allowed disabled:opacity-60" type="button" :disabled="!purchase.supplierId || supplierPartsLoading" @click="openPartDrawer()">
          <span class="material-symbols-outlined text-[18px]">add</span>Add Part
        </button>
      </div>

      <div v-if="parts.length" class="flex flex-col justify-between gap-space-sm bg-surface-container-low p-space-md sm:flex-row sm:items-center">
        <div class="flex flex-wrap items-center gap-space-sm">
          <button class="flex items-center gap-1 text-label-lg text-primary transition-colors hover:underline disabled:cursor-not-allowed disabled:opacity-60" type="button" :disabled="!purchase.supplierId || supplierPartsLoading" @click="openPartDrawer()">
            <span class="material-symbols-outlined text-[16px]">add</span>
            Click to insert another line item
          </button>
          <span class="text-label-sm text-outline">or press <kbd class="rounded bg-surface-container-lowest px-1.5 py-0.5 font-mono shadow-sm">Alt + N</kbd></span>
        </div>
        <span class="text-body-sm text-outline">Showing {{ filteredParts.length }} of {{ parts.length }} parts added</span>
      </div>
    </section>

    <section v-if="parts.length" class="mb-space-2xl grid grid-cols-1 gap-space-lg lg:grid-cols-12">
      <div class="flex flex-col justify-between rounded-xl bg-surface-container-lowest p-space-xl shadow-sm lg:col-span-7">
        <div>
          <div class="mb-space-md flex flex-wrap items-center justify-between gap-space-sm">
            <div class="flex items-center gap-space-sm">
              <span class="flex h-8 w-8 items-center justify-center rounded-lg bg-surface-container text-primary-container">
                <span class="material-symbols-outlined text-[18px]">query_stats</span>
              </span>
              <h2 class="text-headline-sm text-on-surface">Purchase Yield &amp; Markup Spread</h2>
            </div>
            <span class="rounded-full bg-tertiary-fixed px-2 py-0.5 text-label-sm font-bold text-on-tertiary-fixed-variant">
              {{ percent(grossMargin) }} Projected Margin
            </span>
          </div>
          <div class="mb-space-lg grid grid-cols-1 gap-space-md sm:grid-cols-3">
            <div class="flex flex-col rounded-lg bg-surface-container-low p-space-md">
              <span class="text-label-sm uppercase tracking-wider text-outline">Purchase Cost</span>
              <span class="mt-1 font-mono text-headline-md text-on-surface">{{ money(purchaseCost) }}</span>
              <span class="mt-0.5 text-label-sm text-secondary">{{ totalUnits }} wholesale units</span>
            </div>
            <div class="flex flex-col rounded-lg bg-surface-container-low p-space-md">
              <span class="text-label-sm uppercase tracking-wider text-outline">Estimated Retail</span>
              <span class="mt-1 font-mono text-headline-md text-on-surface">{{ money(estimatedRetail) }}</span>
              <span class="mt-0.5 text-label-sm text-secondary">Counter catalog price</span>
            </div>
            <div class="flex flex-col rounded-lg bg-surface-container-low p-space-md">
              <span class="text-label-sm uppercase tracking-wider text-outline">Gross Workshop Profit</span>
              <span class="mt-1 font-mono text-headline-md text-tertiary">{{ money(projectedProfit, true) }}</span>
              <span class="mt-0.5 text-label-sm text-tertiary">Expected return</span>
            </div>
          </div>
          <div class="flex flex-col gap-1.5">
            <div class="flex flex-wrap items-center justify-between gap-1 text-label-sm text-on-surface-variant">
              <span>Wholesale Cost Basis ({{ money(purchaseCost) }} · {{ percent(costShare) }})</span>
              <span>Projected Margin ({{ money(projectedProfit) }} · {{ percent(grossMargin) }})</span>
            </div>
            <div class="flex h-3 w-full overflow-hidden rounded-full bg-surface-container">
              <div class="h-full bg-primary-container transition-all" :style="{ width: `${costShare}%` }" title="Cost basis"></div>
              <div class="h-full bg-tertiary-container transition-all" :style="{ width: `${grossMargin}%` }" title="Gross margin"></div>
            </div>
          </div>
        </div>
        <div class="mt-space-md flex flex-wrap items-center justify-between gap-space-sm pt-space-md text-label-sm text-on-surface-variant shadow-[0_-1px_0_rgba(15,23,42,0.06)]">
          <span class="flex items-center gap-1">
            <span class="material-symbols-outlined text-[14px] text-tertiary">check_circle</span>
            Calculated from the part costs and selling prices entered above
          </span>
        </div>
      </div>

      <div class="flex flex-col justify-between rounded-xl bg-surface-container-lowest p-space-xl shadow-sm lg:col-span-5">
        <div>
          <div class="mb-space-md flex items-center justify-between">
            <h2 class="text-headline-sm text-on-surface">Consignment Ledger Breakdown</h2>
            <span class="material-symbols-outlined text-[18px] text-outline">calculate</span>
          </div>
          <div class="space-y-space-sm text-body-md">
            <div class="flex items-center justify-between text-on-surface-variant">
              <span>Distinct Line SKUs</span><span class="font-mono font-semibold text-on-surface">{{ parts.length }} items</span>
            </div>
            <div class="flex items-center justify-between text-on-surface-variant">
              <span>Total Units</span><span class="font-mono font-semibold text-on-surface">{{ totalUnits }} pcs</span>
            </div>
            <div class="flex items-center justify-between text-on-surface-variant">
              <span>Freight &amp; Handling</span><span class="font-mono font-semibold text-on-surface">Not included</span>
            </div>
            <div class="flex items-center justify-between text-on-surface-variant">
              <span>Applicable Tax</span><span class="font-mono font-semibold text-on-surface">Not included</span>
            </div>
            <div class="flex items-center justify-between pt-space-xs shadow-[0_-1px_0_rgba(15,23,42,0.06)]">
              <span class="text-label-lg text-on-surface">Subtotal Cost</span><span class="font-mono font-semibold text-on-surface">{{ money(purchaseCost) }}</span>
            </div>
          </div>
        </div>
        <div class="mt-space-lg flex flex-col rounded-lg bg-surface-container-low p-space-md">
          <div class="mb-1 flex items-baseline justify-between gap-space-sm">
            <span class="text-label-md uppercase tracking-wider text-outline">Total Purchase Amount</span>
            <span class="font-mono text-headline-xl font-bold text-primary">{{ money(purchaseCost) }}</span>
          </div>
          <p class="text-label-sm text-outline">Calculated as the sum of cost price × quantity for all line items.</p>
        </div>
      </div>
    </section>

    <footer class="fixed inset-x-0 bottom-0 z-30 flex flex-wrap items-center justify-end gap-space-md border-t border-outline-variant/30 bg-surface-container-lowest/95 px-space-md py-space-md shadow-[0_-4px_12px_rgba(0,0,0,0.05)] backdrop-blur-md lg:left-64 sm:px-space-xl">
      <div class="flex shrink-0 items-center gap-space-sm">
        <button class="h-9 rounded-lg bg-surface-container px-space-md text-label-lg text-on-surface transition-colors hover:bg-surface-container-high" type="button" @click="cancelPurchase">Cancel Purchase</button>
        <button
          class="flex h-10 items-center gap-space-xs rounded-lg bg-primary-container px-space-md text-label-lg text-on-primary shadow-sm transition-colors hover:bg-primary disabled:cursor-not-allowed disabled:opacity-60 sm:px-space-xl"
          type="button"
          :disabled="submitting || !parts.length || lookupsLoading"
          @click="openConfirmation"
        >
          <span class="material-symbols-outlined text-[18px]">verified</span>
          <span>{{ submitting ? 'Creating...' : `Create Purchase (${parts.length} Parts · ${money(purchaseCost)})` }}</span>
        </button>
      </div>
    </footer>

    <Teleport to="body">
      <div v-if="partDrawerOpen" class="fixed inset-0 z-[70]">
        <button class="absolute inset-0 h-full w-full cursor-default bg-on-surface/25 backdrop-blur-[2px]" aria-label="Close part editor" type="button" @click="closePartDrawer"></button>
        <section class="absolute inset-y-0 right-0 flex w-full max-w-xl flex-col bg-surface-container-lowest shadow-2xl" role="dialog" aria-modal="true" aria-labelledby="part-drawer-title">
          <header class="flex h-16 shrink-0 items-center justify-between px-space-xl shadow-[0_1px_0_rgba(15,23,42,0.06)]">
            <div class="flex items-center gap-space-sm">
              <div class="flex h-8 w-8 items-center justify-center rounded-lg bg-primary-fixed text-on-primary-fixed-variant">
                <span class="material-symbols-outlined text-[18px]">{{ editingPartId ? 'edit' : 'add_box' }}</span>
              </div>
              <div>
                <h2 id="part-drawer-title" class="text-headline-sm text-on-surface">{{ editingPartId ? 'Edit Purchase Part' : 'Add Part to Purchase' }}</h2>
                <span class="text-label-sm text-outline">{{ selectedSupplier?.name || 'Select a supplier first' }}</span>
              </div>
            </div>
            <button class="flex h-8 w-8 items-center justify-center rounded-lg text-outline transition-colors hover:bg-surface-container hover:text-on-surface" type="button" aria-label="Close part editor" @click="closePartDrawer">
              <span class="material-symbols-outlined text-[20px]">close</span>
            </button>
          </header>

          <form class="flex min-h-0 flex-1 flex-col" @submit.prevent="savePart">
            <div class="flex-1 space-y-space-md overflow-y-auto p-space-xl">
              <p v-if="partError" class="rounded-lg bg-error-container px-space-sm py-2 text-body-sm text-on-error-container" role="alert">{{ partError }}</p>
              <p v-if="!purchase.supplierId" class="rounded-lg bg-surface-container-low p-space-md text-body-sm text-on-surface-variant">
                Select a supplier before adding its parts to this purchase.
              </p>
              <template v-else>
                <label class="flex flex-col gap-1.5 text-label-lg text-on-surface" for="supplier-part-search">Supplier parts</label>
                <input
                  id="supplier-part-search"
                  ref="supplierPartSearchInput"
                  v-model="supplierPartSearch"
                  class="h-10 w-full rounded-lg bg-surface-container-low px-3 text-body-md text-on-surface focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary-container/20"
                  type="search"
                  placeholder="Search by part name, SKU, barcode, or supplier part number"
                  aria-label="Search supplier parts"
                />
                <div v-if="supplierPartsTotalCount" class="flex items-center justify-between text-label-sm text-outline">
                  <span>Showing {{ supplierPartsRangeStart }}–{{ supplierPartsRangeEnd }} of {{ supplierPartsTotalCount }} parts</span>
                  <label class="flex items-center gap-1.5">
                    Per page
                    <select v-model.number="supplierPartsPageSize" class="h-8 rounded-lg bg-surface-container-low px-2 text-label-sm text-on-surface" :disabled="supplierPartsLoading" @change="changeSupplierPartsPageSize">
                      <option :value="10">10</option>
                      <option :value="20">20</option>
                      <option :value="50">50</option>
                    </select>
                  </label>
                </div>
                <p v-if="supplierPartsError" class="flex items-center justify-between gap-space-sm rounded-lg bg-error-container px-space-sm py-2 text-body-sm text-on-error-container" role="alert">
                  <span>{{ supplierPartsError }}</span>
                  <button class="shrink-0 rounded bg-surface-container-lowest px-space-sm py-1 text-label-md text-on-surface" type="button" :disabled="supplierPartsLoading" @click="loadSupplierParts">
                    {{ supplierPartsLoading ? 'Loading...' : 'Retry' }}
                  </button>
                </p>
                <div v-else-if="supplierPartsLoading" class="flex items-center gap-space-sm py-space-md text-body-sm text-on-surface-variant">
                  <span class="material-symbols-outlined animate-spin">progress_activity</span>Loading parts for {{ selectedSupplier?.name }}...
                </div>
                <div v-else-if="!supplierParts.length" class="rounded-lg bg-surface-container-low p-space-md text-body-sm text-on-surface-variant">
                  {{ supplierPartsTotalCount ? 'No supplier parts match your search.' : 'This supplier has no active linked parts.' }}
                </div>
                <div v-else class="max-h-64 space-y-1 overflow-y-auto rounded-lg border border-outline-variant/30 p-1">
                  <button
                    v-for="part in supplierParts"
                    :key="part.supplierPartId"
                    class="flex w-full items-center justify-between gap-space-sm rounded-lg p-space-sm text-left transition-colors"
                    :class="partForm.partId === part.partId ? 'bg-primary/10 ring-1 ring-primary/30' : 'hover:bg-surface-container-low'"
                    type="button"
                    @click="selectSupplierPart(part)"
                  >
                    <span class="min-w-0">
                      <span class="block truncate text-label-lg font-semibold text-on-surface">{{ part.name }}</span>
                      <span class="block truncate font-mono text-label-sm text-outline">{{ part.sku }}<template v-if="part.supplierPartNumber"> · Vendor # {{ part.supplierPartNumber }}</template></span>
                      <span class="block truncate text-label-sm text-on-surface-variant">{{ part.categoryName }} · {{ part.brandName }}</span>
                    </span>
                    <span v-if="partForm.partId === part.partId" class="material-symbols-outlined shrink-0 text-tertiary">check_circle</span>
                  </button>
                </div>
                <div v-if="supplierPartsTotalPages > 1" class="flex items-center justify-between gap-space-sm">
                  <button class="h-8 w-8 rounded-lg bg-surface-container-low text-on-surface disabled:opacity-50" type="button" aria-label="First supplier parts page" :disabled="supplierPartsPageNumber <= 1 || supplierPartsLoading" @click="changeSupplierPartsPage(1)"><span class="material-symbols-outlined text-[18px]">first_page</span></button>
                  <button class="h-8 rounded-lg bg-surface-container-low px-space-sm text-label-md text-on-surface disabled:opacity-50" type="button" :disabled="supplierPartsPageNumber <= 1 || supplierPartsLoading" @click="changeSupplierPartsPage(supplierPartsPageNumber - 1)">Previous</button>
                  <span class="text-label-sm text-outline">Page {{ supplierPartsPageNumber }} of {{ supplierPartsTotalPages }}</span>
                  <button class="h-8 rounded-lg bg-surface-container-low px-space-sm text-label-md text-on-surface disabled:opacity-50" type="button" :disabled="supplierPartsPageNumber >= supplierPartsTotalPages || supplierPartsLoading" @click="changeSupplierPartsPage(supplierPartsPageNumber + 1)">Next</button>
                  <button class="h-8 w-8 rounded-lg bg-surface-container-low text-on-surface disabled:opacity-50" type="button" aria-label="Last supplier parts page" :disabled="supplierPartsPageNumber >= supplierPartsTotalPages || supplierPartsLoading" @click="changeSupplierPartsPage(supplierPartsTotalPages)"><span class="material-symbols-outlined text-[18px]">last_page</span></button>
                </div>
                <p v-if="selectedSupplierPart" class="rounded-lg bg-surface-container-low p-space-sm text-body-sm text-on-surface-variant">
                  Selected: <strong class="text-on-surface">{{ selectedSupplierPart.name }}</strong> · SKU {{ selectedSupplierPart.sku }}
                </p>
                <div v-if="selectedSupplierPart" class="rounded-lg bg-surface-container-low p-space-md">
                  <label class="flex flex-col gap-1.5 text-label-lg text-on-surface" for="part-quantity">Quantity to receive <span class="font-bold text-error">*</span>
                    <input id="part-quantity" v-model.number="partForm.quantityInStock" class="h-10 rounded-lg bg-surface-container-lowest px-3 font-mono text-body-md font-semibold text-on-surface focus:outline-none focus:ring-2 focus:ring-primary-container/20" min="1" required step="1" type="number" />
                  </label>
                </div>
              </template>
            </div>

            <footer class="flex h-16 shrink-0 items-center justify-end gap-space-sm bg-surface-container-lowest px-space-xl shadow-[0_-1px_0_rgba(15,23,42,0.06)]">
              <button class="h-9 rounded-lg bg-surface-container px-space-md text-label-lg text-on-surface transition-colors hover:bg-surface-container-high" type="button" @click="closePartDrawer">Cancel</button>
              <button class="flex h-9 items-center gap-1.5 rounded-lg bg-primary-container px-space-lg text-label-lg text-on-primary shadow-sm transition-colors hover:bg-primary disabled:cursor-not-allowed disabled:opacity-60" type="submit" :disabled="!selectedSupplierPart">
                <span class="material-symbols-outlined text-[18px]">{{ editingPartId ? 'check' : 'add' }}</span>
                {{ editingPartId ? 'Save Changes' : 'Add Part to Line Items' }}
              </button>
            </footer>
          </form>
        </section>
      </div>

      <div v-if="confirmationOpen" class="fixed inset-0 z-[80] flex items-center justify-center bg-inverse-surface/30 p-space-md backdrop-blur-[2px]">
        <button class="absolute inset-0 h-full w-full cursor-default" type="button" aria-label="Close confirmation" :disabled="submitting" @click="confirmationOpen = false"></button>
        <section class="relative flex w-full max-w-lg flex-col overflow-hidden rounded-xl bg-surface-container-lowest shadow-2xl" role="dialog" aria-modal="true" aria-labelledby="confirmation-title">
          <div class="flex flex-col gap-space-md p-space-xl">
            <div class="flex h-12 w-12 items-center justify-center rounded-xl bg-primary-fixed text-primary">
              <span class="material-symbols-outlined text-[28px]">inventory</span>
            </div>
            <div>
              <h2 id="confirmation-title" class="text-headline-md text-on-surface">Confirm Purchase &amp; Stock Credit</h2>
              <p class="mt-1 text-body-md text-on-surface-variant">Review the purchase details before creating the permanent inventory record.</p>
            </div>
            <div class="space-y-space-xs rounded-lg bg-surface-container-low p-space-md text-body-sm">
              <div class="flex justify-between gap-space-sm"><span class="text-outline">Supplier:</span><span class="text-right font-semibold text-on-surface">{{ selectedSupplier?.name || 'Not selected' }}</span></div>
              <div class="flex justify-between gap-space-sm"><span class="text-outline">Purchase Date:</span><span class="font-semibold text-on-surface">{{ formatDate(purchase.purchaseDate) }}</span></div>
              <div class="flex justify-between gap-space-sm"><span class="text-outline">Total Items:</span><span class="font-mono font-semibold text-on-surface">{{ parts.length }} Parts ({{ totalUnits }} units)</span></div>
              <div class="flex justify-between gap-space-sm"><span class="text-outline">Status:</span><span class="font-semibold text-on-surface">{{ purchaseStatusLabel }}</span></div>
              <div class="flex justify-between gap-space-sm pt-1 shadow-[0_-1px_0_rgba(15,23,42,0.06)]"><span class="font-bold text-on-surface">Total Ledger Commitment:</span><span class="font-mono font-bold text-primary">{{ money(purchaseCost) }}</span></div>
            </div>
            <div class="flex items-center gap-space-xs text-label-sm text-outline">
              <span class="material-symbols-outlined text-[16px] text-tertiary">lock</span>
              <span>This action creates a permanent inventory ledger record.</span>
            </div>
            <p v-if="submitError" class="rounded-lg bg-error-container px-space-sm py-2 text-body-sm text-on-error-container" role="alert">{{ submitError }}</p>
          </div>
          <div class="flex items-center justify-end gap-space-sm bg-surface-container-low p-space-md">
            <button class="h-9 rounded-lg bg-surface-container-lowest px-space-md text-label-lg text-on-surface transition-colors hover:bg-surface-container-high disabled:opacity-60" type="button" :disabled="submitting" @click="confirmationOpen = false">
              Back to Editing
            </button>
            <button class="flex h-9 items-center gap-1.5 rounded-lg bg-primary-container px-space-lg text-label-lg text-on-primary shadow-sm transition-colors hover:bg-primary disabled:opacity-60" type="button" :disabled="submitting" @click="submitPurchase">
              <span class="material-symbols-outlined text-[18px]" :class="{ 'animate-spin': submitting }">{{ submitting ? 'progress_activity' : 'done_all' }}</span>
              {{ submitting ? 'Creating Purchase...' : 'Confirm & Finalize Order' }}
            </button>
          </div>
        </section>
      </div>
    </Teleport>
  </section>
</template>

<script setup>
import { computed, nextTick, onMounted, onUnmounted, reactive, ref, watch } from 'vue'
import { useRouter } from 'vue-router'
import { getPartBrands } from '../api/partBrands.js'
import { getPartCategories } from '../api/partCategories.js'
import { createPartsPurchase, getActiveSuppliers } from '../api/partsPurchases.js'
import { getSupplierParts, searchSupplierParts } from '../api/supplierParts.js'
import { toErrorMessage } from '../api/auth.js'
import { toast } from '../composables/useToast.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'
import { formatDate as formatConfiguredDate, todayDateKey } from '../utils/dateTime.js'
import { formatCurrency as formatConfiguredCurrency } from '../utils/format.js'

const router = useRouter()
const { hasPermission } = useCurrentUser()
const canViewSuppliers = computed(() => hasPermission(PERMISSIONS.SuppliersView))
const canViewCategories = computed(() => hasPermission(PERMISSIONS.PartCategoriesView))
const canViewBrands = computed(() => hasPermission(PERMISSIONS.PartBrandsView))
const canViewSupplierParts = computed(() => hasPermission(PERMISSIONS.SupplierPartsView))
const suppliers = ref([])
const categories = ref([])
const brands = ref([])
const lookupsLoading = ref(false)
const lookupsError = ref('')
const submitting = ref(false)
const submitError = ref('')
const createdPurchase = ref(null)
const parts = ref([])
const partFilter = ref('')
const referenceNumber = ref('')
const partDrawerOpen = ref(false)
const confirmationOpen = ref(false)
const editingPartId = ref(null)
const partError = ref('')
const supplierParts = ref([])
const supplierPartsLoading = ref(false)
const supplierPartsError = ref('')
const supplierPartSearch = ref('')
const supplierPartSearchInput = ref(null)
const supplierPartsRequestId = ref(0)
const supplierPartsPageNumber = ref(1)
const supplierPartsPageSize = ref(10)
const supplierPartsTotalCount = ref(0)
const supplierPartsTotalPages = ref(0)
const lookupRequestId = ref(0)
let supplierPartsSearchTimer = null
let nextPartId = 1

const purchase = reactive({
  supplierId: 0,
  purchaseDate: todayDateKey(),
  status: 1,
  paymentStatus: 1,
  notes: '',
})

const blankPart = () => ({
  partId: 0,
  supplierPartId: 0,
  sku: '',
  name: '',
  categoryId: 0,
  brandId: 0,
  costPrice: 0,
  sellingPrice: 0,
  quantityInStock: 1,
  minimumStock: 0,
  location: '',
  barcode: '',
  description: '',
  isActive: true,
})

const partForm = reactive(blankPart())
const selectedSupplier = computed(() => suppliers.value.find((supplier) => supplier.id === Number(purchase.supplierId)) ?? null)
const selectedSupplierPart = computed(() => Number(partForm.partId) > 0 ? partForm : null)
const supplierPartsRangeStart = computed(() => supplierPartsTotalCount.value
  ? ((supplierPartsPageNumber.value - 1) * supplierPartsPageSize.value) + 1
  : 0)
const supplierPartsRangeEnd = computed(() => Math.min(
  supplierPartsPageNumber.value * supplierPartsPageSize.value,
  supplierPartsTotalCount.value,
))
const filteredParts = computed(() => {
  const query = partFilter.value.trim().toLocaleLowerCase()
  if (!query) return parts.value
  return parts.value.filter((part) => part.sku.toLocaleLowerCase().includes(query) || part.name.toLocaleLowerCase().includes(query))
})
const purchaseCost = computed(() => roundMoney(parts.value.reduce(
  (sum, part) => sum + Number(part.costPrice) * Number(part.quantityInStock),
  0,
)))
const estimatedRetail = computed(() => roundMoney(parts.value.reduce((sum, part) => sum + Number(part.sellingPrice) * Number(part.quantityInStock), 0)))
const projectedProfit = computed(() => roundMoney(estimatedRetail.value - purchaseCost.value))
const totalUnits = computed(() => parts.value.reduce((sum, part) => sum + Number(part.quantityInStock), 0))
const grossMargin = computed(() => estimatedRetail.value > 0 ? Math.max(0, Math.min(100, (projectedProfit.value / estimatedRetail.value) * 100)) : 0)
const costShare = computed(() => purchaseCost.value + projectedProfit.value > 0 ? 100 - grossMargin.value : 100)
const purchaseStatusLabel = computed(() => ({ 1: 'Pending Inspection', 2: 'Received / Stocked', 3: 'Cancelled' })[purchase.status] || 'Unknown')

watch(() => Number(purchase.supplierId), (supplierId, previousSupplierId) => {
  if (previousSupplierId && supplierId !== previousSupplierId && parts.value.length) {
    purchase.supplierId = previousSupplierId
    toast.error('Remove the current line items before changing supplier.')
    return
  }
  supplierParts.value = []
  supplierPartsError.value = ''
  supplierPartSearch.value = ''
  supplierPartsPageNumber.value = 1
  if (supplierId > 0) loadSupplierParts(supplierId)
  else {
    supplierPartsRequestId.value += 1
    supplierPartsLoading.value = false
    supplierPartsTotalCount.value = 0
    supplierPartsTotalPages.value = 0
  }
})

watch(supplierPartSearch, () => {
  if (!partDrawerOpen.value) return
  clearTimeout(supplierPartsSearchTimer)
  supplierPartsPageNumber.value = 1
  supplierPartsSearchTimer = setTimeout(() => loadSupplierParts(), 300)
})

function roundMoney(value) {
  return Math.round((Number(value) + Number.EPSILON) * 100) / 100
}

function lineCost(part) {
  return roundMoney(Number(part.costPrice) * Number(part.quantityInStock))
}

function money(value, showPlus = false) {
  const amount = Number(value) || 0
  const prefix = showPlus && amount > 0 ? '+' : ''
  return `${prefix}${formatConfiguredCurrency(amount)}`
}

function percent(value) {
  return `${(Number(value) || 0).toFixed(1)}%`
}

function markup(part) {
  const cost = Number(part.costPrice) || 0
  const selling = Number(part.sellingPrice) || 0
  if (cost <= 0) return '—'
  return `${selling >= cost ? '+' : ''}${(((selling - cost) / cost) * 100).toFixed(1)}%`
}

function formatDate(value) {
  return formatConfiguredDate(value, String(value ?? ''))
}

function valueFrom(record, lower, upper) {
  return record?.[lower] ?? record?.[upper]
}

function normalizeSupplier(record) {
  return {
    id: Number(valueFrom(record, 'id', 'Id')),
    name: String(valueFrom(record, 'name', 'Name') || ''),
    phone: String(valueFrom(record, 'phone', 'Phone') || ''),
    taxNumber: String(valueFrom(record, 'taxNumber', 'TaxNumber') || ''),
  }
}

function normalizeLookup(record) {
  return {
    id: Number(valueFrom(record, 'id', 'Id')),
    name: String(valueFrom(record, 'name', 'Name') || ''),
  }
}

function normalizeSupplierPart(record) {
  return {
    supplierPartId: Number(valueFrom(record, 'supplierPartId', 'SupplierPartId')),
    partId: Number(valueFrom(record, 'partId', 'PartId')),
    supplierPartNumber: String(valueFrom(record, 'supplierPartNumber', 'SupplierPartNumber') || ''),
    name: String(valueFrom(record, 'partName', 'PartName') || valueFrom(record, 'name', 'Name') || ''),
    sku: String(valueFrom(record, 'sku', 'SKU') || ''),
    categoryId: Number(valueFrom(record, 'categoryId', 'CategoryId')) || 0,
    categoryName: String(valueFrom(record, 'categoryName', 'CategoryName') || ''),
    brandId: Number(valueFrom(record, 'brandId', 'BrandId')) || 0,
    brandName: String(valueFrom(record, 'brandName', 'BrandName') || ''),
    costPrice: Number(valueFrom(record, 'costPrice', 'CostPrice')) || 0,
    sellingPrice: Number(valueFrom(record, 'sellingPrice', 'SellingPrice')) || 0,
    quantityInStock: Number(valueFrom(record, 'quantityInStock', 'QuantityInStock')) || 0,
    minimumStock: Number(valueFrom(record, 'minimumStock', 'MinimumStock')) || 0,
    location: String(valueFrom(record, 'location', 'Location') || ''),
    barcode: String(valueFrom(record, 'barcode', 'Barcode') || ''),
    description: String(valueFrom(record, 'description', 'Description') || ''),
    isActive: Boolean(valueFrom(record, 'isActive', 'IsActive')),
  }
}

function categoryName(id) {
  return categories.value.find((category) => category.id === Number(id))?.name || 'Unknown category'
}

function brandName(id) {
  return brands.value.find((brand) => brand.id === Number(id))?.name || 'Unknown brand'
}

function supplierName(id) {
  return suppliers.value.find((supplier) => supplier.id === Number(id))?.name || `Supplier #${id}`
}

async function loadAllPages(fetchPage) {
  const pageSize = 100
  const firstResponse = await fetchPage(1, pageSize)
  const firstItems = firstResponse?.data ?? firstResponse?.Data
  const total = Number(firstResponse?.totalCount ?? firstResponse?.TotalCount)
  if (!Array.isArray(firstItems) || !Number.isFinite(total)) {
    throw new Error('A parts purchase lookup endpoint returned an invalid response.')
  }
  const allItems = [...firstItems]
  const pages = Math.ceil(total / pageSize)
  for (let page = 2; page <= pages; page += 1) {
    const response = await fetchPage(page, pageSize)
    const pageItems = response?.data ?? response?.Data
    if (!Array.isArray(pageItems)) throw new Error('A parts purchase lookup endpoint returned an invalid response.')
    allItems.push(...pageItems)
  }
  return allItems
}

async function loadLookups() {
  const currentRequestId = ++lookupRequestId.value
  lookupsLoading.value = true
  lookupsError.value = ''
  try {
    const [supplierRecords, categoryRecords, brandRecords] = await Promise.all([
      canViewSuppliers.value ? loadAllPages((pageNumber, pageSize) => getActiveSuppliers({ pageNumber, pageSize })) : Promise.resolve([]),
      canViewCategories.value ? loadAllPages((pageNumber, pageSize) => getPartCategories({ PageNumber: pageNumber, PageSize: pageSize })) : Promise.resolve([]),
      canViewBrands.value ? loadAllPages((pageNumber, pageSize) => getPartBrands({ PageNumber: pageNumber, PageSize: pageSize })) : Promise.resolve([]),
    ])
    if (currentRequestId !== lookupRequestId.value) return
    suppliers.value = supplierRecords.map(normalizeSupplier).filter((supplier) => supplier.id > 0 && supplier.name)
    categories.value = categoryRecords.map(normalizeLookup).filter((category) => category.id > 0 && category.name)
    brands.value = brandRecords.map(normalizeLookup).filter((brand) => brand.id > 0 && brand.name)
  } catch (error) {
    if (currentRequestId !== lookupRequestId.value) return
    lookupsError.value = toErrorMessage(error, 'Unable to load suppliers, categories, or brands.')
  } finally {
    if (currentRequestId === lookupRequestId.value) lookupsLoading.value = false
  }
}

async function loadSupplierParts(supplierId = Number(purchase.supplierId)) {
  if (!canViewSupplierParts.value) {
    supplierParts.value = []
    supplierPartsLoading.value = false
    supplierPartsError.value = ''
    supplierPartsTotalCount.value = 0
    supplierPartsTotalPages.value = 0
    return
  }
  const requestId = ++supplierPartsRequestId.value
  if (!supplierId) {
    supplierParts.value = []
    supplierPartsLoading.value = false
    supplierPartsTotalCount.value = 0
    supplierPartsTotalPages.value = 0
    return
  }
  supplierPartsLoading.value = true
  supplierPartsError.value = ''
  supplierParts.value = []
  supplierPartsTotalCount.value = 0
  supplierPartsTotalPages.value = 0
  try {
    const params = {
      SupplierId: supplierId,
      Status: 1,
      PageNumber: supplierPartsPageNumber.value,
      PageSize: supplierPartsPageSize.value,
    }
    const term = supplierPartSearch.value.trim()
    const response = term
      ? await searchSupplierParts({ ...params, SearchTerm: term })
      : await getSupplierParts(params)
    if (requestId !== supplierPartsRequestId.value) return
    const records = valueFrom(response, 'items', 'Items') ?? valueFrom(response, 'data', 'Data')
    if (!Array.isArray(records)) throw new Error('The supplier-parts endpoint returned an invalid list response.')
    if (requestId === supplierPartsRequestId.value) {
      supplierParts.value = records.map(normalizeSupplierPart).filter((part) => part.partId > 0)
      supplierPartsTotalCount.value = Number(valueFrom(response, 'totalCount', 'TotalCount')) || 0
      supplierPartsTotalPages.value = Number(valueFrom(response, 'totalPages', 'TotalPages'))
        || Math.ceil(supplierPartsTotalCount.value / supplierPartsPageSize.value)
      supplierPartsPageNumber.value = Number(valueFrom(response, 'pageNumber', 'PageNumber'))
        || supplierPartsPageNumber.value
    }
  } catch (error) {
    if (requestId === supplierPartsRequestId.value) {
      supplierPartsError.value = toErrorMessage(error, 'Unable to load parts linked to this supplier.')
    }
  } finally {
    if (requestId === supplierPartsRequestId.value) supplierPartsLoading.value = false
  }
}

function openPartDrawer(part = null) {
  if (!purchase.supplierId) {
    toast.error('Select a supplier before adding parts to the purchase.')
    document.getElementById('purchase-supplier')?.focus()
    return
  }
  partError.value = ''
  editingPartId.value = part?.localId ?? null
  Object.assign(partForm, part ? { ...part } : blankPart())
  supplierPartSearch.value = ''
  supplierPartsPageNumber.value = 1
  if (!supplierParts.length || supplierPartsTotalCount.value > supplierParts.length) loadSupplierParts()
  partDrawerOpen.value = true
  nextTick(() => {
    supplierPartSearchInput.value?.focus()
  })
}

function closePartDrawer() {
  partDrawerOpen.value = false
  partError.value = ''
}

function selectSupplierPart(part) {
  const isSamePart = Number(partForm.partId) === part.partId
  Object.assign(partForm, {
    ...part,
    quantityInStock: isSamePart ? partForm.quantityInStock : 1,
    costPrice: part.costPrice,
    sellingPrice: part.sellingPrice,
  })
}

function savePart() {
  const selectedPart = selectedSupplierPart.value
  if (!selectedPart) {
    partError.value = 'Select a part linked to the selected supplier.'
    return
  }
  if (!Number.isFinite(Number(partForm.costPrice)) || Number(partForm.costPrice) < 0 || !Number.isFinite(Number(partForm.sellingPrice)) || Number(partForm.sellingPrice) < 0) {
    partError.value = 'Prices must be valid non-negative amounts.'
    return
  }
  if (!Number.isInteger(Number(partForm.quantityInStock)) || Number(partForm.quantityInStock) < 1 || !Number.isInteger(Number(partForm.minimumStock)) || Number(partForm.minimumStock) < 0) {
    partError.value = 'Quantity must be at least 1 and minimum stock cannot be negative.'
    return
  }
  const duplicate = parts.value.some((part) => Number(part.partId) === selectedPart.partId && part.localId !== editingPartId.value)
  if (duplicate) {
    partError.value = `${selectedPart.name} is already in this purchase.`
    return
  }

  const savedPart = {
    ...blankPart(),
    ...selectedPart,
    ...partForm,
    localId: editingPartId.value ?? nextPartId++,
    partId: selectedPart.partId,
    supplierPartId: selectedPart.supplierPartId,
    sku: selectedPart.sku,
    name: selectedPart.name,
    costPrice: Number(partForm.costPrice),
    sellingPrice: Number(partForm.sellingPrice),
    quantityInStock: Number(partForm.quantityInStock),
    minimumStock: Number(partForm.minimumStock) || selectedPart.minimumStock,
    categoryId: selectedPart.categoryId,
    brandId: selectedPart.brandId,
  }
  if (editingPartId.value) {
    const index = parts.value.findIndex((part) => part.localId === editingPartId.value)
    if (index >= 0) parts.value.splice(index, 1, savedPart)
  } else {
    parts.value.push(savedPart)
  }
  partDrawerOpen.value = false
  partFilter.value = ''
}

function changeQuantity(part, amount) {
  const next = Number(part.quantityInStock) + amount
  if (next >= 1) part.quantityInStock = next
}

function changeSupplierPartsPage(pageNumber) {
  supplierPartsPageNumber.value = pageNumber
  loadSupplierParts()
}

function changeSupplierPartsPageSize() {
  supplierPartsPageNumber.value = 1
  loadSupplierParts()
}

function removePart(part) {
  parts.value = parts.value.filter((item) => item.localId !== part.localId)
}

function cancelPurchase() {
  if ((parts.value.length || purchase.supplierId || purchase.notes || referenceNumber.value) && !window.confirm('Discard this purchase and its current line items?')) return
  router.push('/parts')
}

function openConfirmation() {
  submitError.value = ''
  if (!purchase.supplierId) {
    toast.error('Select a supplier before creating the purchase.')
    document.getElementById('purchase-supplier')?.focus()
    return
  }
  if (!purchase.purchaseDate) {
    toast.error('Select a purchase date before creating the purchase.')
    document.getElementById('purchase-date')?.focus()
    return
  }
  if (!parts.value.length) {
    toast.error('Add at least one part to the purchase.')
    return
  }
  if (parts.value.some((part) => !Number.isInteger(Number(part.partId)) || Number(part.partId) <= 0)) {
    toast.error('Remove outdated draft items and add parts from the selected supplier.')
    return
  }
  const referenceNote = referenceNumber.value.trim() ? `Invoice / Ref No.: ${referenceNumber.value.trim()}` : ''
  const notesLength = [referenceNote, purchase.notes.trim()].filter(Boolean).join('\n').length
  if (notesLength > 4000) {
    toast.error('Invoice reference and delivery notes must fit within 4,000 characters.')
    document.getElementById('purchase-notes')?.focus()
    return
  }
  confirmationOpen.value = true
}

function purchasePayload() {
  const noteParts = []
  if (referenceNumber.value.trim()) noteParts.push(`Invoice / Ref No.: ${referenceNumber.value.trim()}`)
  if (purchase.notes.trim()) noteParts.push(purchase.notes.trim())
  return {
    SupplierId: Number(purchase.supplierId),
    PurchaseDate: `${purchase.purchaseDate}T00:00:00`,
    Status: Number(purchase.status),
    PaymentStatus: Number(purchase.paymentStatus),
    Notes: noteParts.length ? noteParts.join('\n') : null,
    Parts: parts.value.map((part) => ({
      PartId: Number(part.partId),
      Quantity: Number(part.quantityInStock),
      CostPrice: Number(part.costPrice),
      SellingPrice: Number(part.sellingPrice),
    })),
  }
}

async function submitPurchase() {
  if (submitting.value) return
  submitting.value = true
  submitError.value = ''
  try {
    const response = await createPartsPurchase(purchasePayload())
    createdPurchase.value = response
    confirmationOpen.value = false
    toast.success(`Purchase #${response?.id ?? response?.Id} created successfully.`)
    parts.value = []
    purchase.supplierId = 0
    purchase.purchaseDate = todayDateKey()
    purchase.status = 1
    purchase.paymentStatus = 1
    purchase.notes = ''
    referenceNumber.value = ''
  } catch (error) {
    submitError.value = toErrorMessage(error, 'Unable to create the parts purchase.')
  } finally {
    submitting.value = false
  }
}

function resetPurchase() {
  createdPurchase.value = null
  parts.value = []
  purchase.supplierId = 0
  purchase.purchaseDate = todayDateKey()
  purchase.status = 1
  purchase.paymentStatus = 1
  purchase.notes = ''
  referenceNumber.value = ''
  partFilter.value = ''
}

function handleKeydown(event) {
  if (event.key === 'Escape') {
    if (confirmationOpen.value && !submitting.value) confirmationOpen.value = false
    else if (partDrawerOpen.value) closePartDrawer()
  }
  if (event.altKey && event.key.toLowerCase() === 'n' && !partDrawerOpen.value && !confirmationOpen.value) {
    event.preventDefault()
    openPartDrawer()
  }
}

onMounted(() => {
  window.addEventListener('keydown', handleKeydown)
  loadLookups()
})

onUnmounted(() => {
  window.removeEventListener('keydown', handleKeydown)
  clearTimeout(supplierPartsSearchTimer)
  lookupRequestId.value += 1
  supplierPartsRequestId.value += 1
})
</script>
