<template>
  <section class="mx-auto w-full max-w-[1680px] p-space-md sm:p-space-xl">
    <div class="mb-space-xl flex flex-col justify-between gap-space-md md:flex-row md:items-end">
      <div>
        <nav class="mb-1 flex items-center gap-1.5 text-label-md text-on-surface-variant" aria-label="Breadcrumb">
          <span>Operations</span>
          <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
          <span class="font-semibold text-on-surface">Vehicle Inspections</span>
        </nav>
        <div class="flex flex-wrap items-center gap-space-sm">
          <h1 class="text-headline-xl font-semibold tracking-tight text-on-surface">Vehicle Inspections</h1>
        </div>
        <p class="mt-0.5 max-w-2xl text-body-md text-on-surface-variant">
          Manage digital vehicle health inspections, review component safety diagnostics, and validate recommended repair orders.
        </p>
      </div>
      <div class="flex shrink-0 items-center gap-space-sm self-start md:self-auto">
        <button v-if="canExport" class="flex h-9 items-center gap-space-xs rounded-lg bg-surface-container-lowest px-space-md text-label-lg text-on-surface shadow-sm transition-colors hover:bg-surface-container-low disabled:opacity-50" type="button" :disabled="exporting" @click="exportRecords">
          <span class="material-symbols-outlined text-headline-md text-secondary">file_download</span>
          {{ exporting ? 'Exporting...' : 'Export Records' }}
        </button>
        <button v-if="canCreate" class="flex h-9 items-center gap-space-xs rounded-lg bg-primary-container px-space-md text-label-lg font-medium text-on-primary shadow-sm transition-colors hover:bg-primary disabled:opacity-50" type="button" :disabled="lookupsLoading" @click="openCreate">
          <span class="material-symbols-outlined text-headline-md">add</span>
          {{ lookupsLoading ? 'Loading options...' : 'New Inspection' }}
        </button>
      </div>
    </div>

    <p v-if="statsError" class="mb-space-md flex items-center justify-between gap-space-sm rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
      <span>{{ statsError }}</span><button class="shrink-0 font-semibold underline" type="button" :disabled="statsLoading" @click="loadStats">Retry statistics</button>
    </p>

    <div class="mb-space-xl grid grid-cols-1 gap-space-md sm:grid-cols-2 lg:grid-cols-4">
      <article v-for="metric in metrics" :key="metric.label" class="rounded-xl bg-surface-container-lowest p-space-lg shadow-sm transition-shadow hover:shadow-md">
        <div class="mb-space-sm flex items-center justify-between">
          <span class="text-label-md uppercase tracking-wider text-outline">{{ metric.label }}</span>
          <span class="flex h-8 w-8 items-center justify-center rounded-lg" :class="metric.iconClass">
            <span class="material-symbols-outlined text-[18px]">{{ metric.icon }}</span>
          </span>
        </div>
        <div class="flex items-baseline justify-between gap-2">
          <span class="text-headline-xl font-semibold tracking-tight text-on-surface">{{ metric.value }}</span>
          <span class="inline-flex items-center gap-1 rounded-full px-2 py-0.5 text-label-sm font-medium" :class="metric.badgeClass">
            <span class="h-1.5 w-1.5 rounded-full" :class="metric.dotClass"></span>{{ metric.badge }}
          </span>
        </div>
        <p class="mt-space-sm pt-space-xs text-label-sm" :class="metric.detailClass">{{ metric.detail }}</p>
      </article>
    </div>

    <div class="mb-space-md rounded-xl bg-surface-container-lowest p-space-md shadow-sm">
      <div class="flex flex-col gap-space-sm xl:flex-row xl:items-center">
        <div class="relative min-w-0 flex-1">
          <span class="material-symbols-outlined pointer-events-none absolute left-3 top-2.5 text-headline-md text-outline">search</span>
          <input
            v-model="search"
            class="h-9 w-full rounded-lg bg-surface-container-low pl-9 pr-14 text-body-sm text-on-surface placeholder:text-outline transition-all focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary-container/20"
            placeholder="Search by vehicle plate number, customer name, or mechanic name..."
            type="search"
            aria-label="Search inspections"
          />
          <kbd v-if="!search" class="pointer-events-none absolute right-2.5 top-2 rounded bg-surface-container-highest px-1.5 py-0.5 text-label-sm text-outline">Ctrl K</kbd>
          <button v-if="search" class="absolute right-2 top-1.5 rounded p-1 text-secondary hover:text-on-surface" type="button" aria-label="Clear search" @click="search = ''">
            <span class="material-symbols-outlined text-[18px]">close</span>
          </button>
        </div>
        <div class="flex flex-wrap items-center gap-space-xs">
          <label class="sr-only" for="inspection-status-filter">Filter by status</label>
          <select id="inspection-status-filter" v-model="statusFilter" class="filter-select">
            <option value="all">Status: All</option>
            <option value="pending">Pending</option>
            <option value="inProgress">In Progress</option>
            <option value="completed">Completed</option>
            <option value="cancelled">Cancelled</option>
          </select>
          <label class="sr-only" for="inspection-mechanic-filter">Filter by mechanic ID</label>
          <input id="inspection-mechanic-filter" v-model="mechanicFilter" class="filter-select w-32" type="number" min="1" placeholder="Mechanic ID" />
          <label class="sr-only" for="inspection-checkin-filter">Filter by check-in ID</label>
          <input id="inspection-checkin-filter" v-model="checkInFilter" class="filter-select w-32" type="number" min="1" placeholder="Check-in ID" />
          <label class="flex h-9 items-center gap-1 rounded-lg bg-surface-container-low px-2 text-label-sm text-outline">
            <span class="material-symbols-outlined text-[16px]">calendar_today</span>
            <span class="sr-only">From date</span>
            <input v-model="dateFrom" class="date-filter" type="date" aria-label="From date" />
            <span>→</span>
            <span class="sr-only">To date</span>
            <input v-model="dateTo" class="date-filter" type="date" aria-label="To date" />
          </label>
          <button class="flex h-9 items-center gap-1 rounded-lg bg-surface-container-low px-space-sm text-label-lg text-on-surface-variant transition-colors hover:bg-surface-container-high hover:text-on-surface" type="button" title="Clear all active filters" @click="clearFilters">
            <span class="material-symbols-outlined text-[16px]">filter_alt_off</span>Clear
          </button>
          <button class="flex h-9 w-9 items-center justify-center rounded-lg bg-surface-container-low text-on-surface-variant transition-colors hover:bg-surface-container-high hover:text-on-surface disabled:opacity-50" type="button" title="Refresh table" aria-label="Refresh table" :disabled="loading" @click="refreshRecords">
                <span class="material-symbols-outlined text-[18px]" :class="{ 'animate-spin': loading }">refresh</span>
          </button>
        </div>
      </div>
    </div>

    <div class="overflow-hidden rounded-xl bg-surface-container-lowest shadow-sm">
      <div v-if="loadError" class="flex items-center justify-between gap-space-sm bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
        <span>{{ loadError }}</span>
        <button class="rounded bg-surface-container-lowest px-space-sm py-1 text-label-md" type="button" :disabled="loading" @click="loadPage">Retry</button>
      </div>
      <VehicleInspectionsTable
        :inspections="inspections"
        :loading="loading"
        :can-manage="canEdit"
        :can-status="canStatus"
        :page="page"
        :page-size="pageSize"
        :page-size-options="[8, 20, 50]"
        :total-count="totalCount"
        @page-change="goToPage"
        @page-size-change="pageSize = $event"
        @view="openDetails"
        @edit="editInspection"
        @complete="askStatusChange($event, 'completed')"
        @cancel="askStatusChange($event, 'cancelled')"
        @clear-filters="clearFilters"
      />
    </div>

    <Teleport to="body">
      <Transition name="fade">
        <div v-if="selectedInspection" class="fixed inset-0 z-[70] bg-slate-900/30" @click.self="selectedInspection = null">
          <aside class="fixed inset-y-0 right-0 z-[71] flex w-full max-w-2xl flex-col border-l border-slate-200 bg-surface-container-lowest shadow-2xl">
            <div class="flex items-center justify-between gap-3 border-b border-slate-200 bg-surface-container-low px-space-lg py-space-md sm:px-space-xl">
              <div class="flex min-w-0 items-center gap-3">
                <span class="flex h-10 w-10 shrink-0 items-center justify-center rounded-xl bg-primary-fixed text-primary"><span class="material-symbols-outlined text-[24px]">assignment</span></span>
                <div class="min-w-0">
                  <div class="flex flex-wrap items-center gap-2">
                    <h2 class="text-headline-md font-semibold text-on-surface">{{ selectedInspection.displayId }}</h2>
                    <span class="inline-flex items-center gap-1 rounded-full border px-2.5 py-0.5 text-label-sm font-semibold" :class="statusClass(selectedInspection.status)">
                      <span class="h-1.5 w-1.5 rounded-full" :class="statusDotClass(selectedInspection.status)"></span>{{ selectedInspection.status === 'pending' ? 'Pending Review' : statusLabel(selectedInspection.status) }}
                    </span>
                  </div>
                  <p class="truncate text-body-sm text-outline">Linked to Check-In <strong class="text-on-surface">{{ selectedInspection.checkInDisplayId }}</strong></p>
                </div>
              </div>
              <div class="flex shrink-0 items-center gap-1">
                <button v-if="(selectedInspection.status === 'pending' || selectedInspection.status === 'inProgress') && canStatus" class="flex h-8 w-8 items-center justify-center rounded-lg text-emerald-700 transition-colors hover:bg-emerald-50" type="button" title="Complete inspection" aria-label="Complete inspection" @click="askStatusChange(selectedInspection, 'completed')">
                  <span class="material-symbols-outlined text-[18px]">check_circle</span>
                </button>
                <button class="flex h-8 w-8 items-center justify-center rounded-lg text-on-surface-variant transition-colors hover:bg-surface-container" type="button" aria-label="Close inspection details" @click="selectedInspection = null">
                  <span class="material-symbols-outlined text-[20px]">close</span>
                </button>
              </div>
            </div>
            <div v-if="detailLoading" class="flex flex-1 items-center justify-center text-body-sm text-secondary" aria-live="polite">Loading inspection details...</div>
            <div v-else-if="detailError" class="flex flex-1 items-center justify-center px-space-xl text-center text-body-sm text-error" role="alert">{{ detailError }}</div>
            <div v-else class="flex-1 overflow-y-auto p-space-md sm:p-space-xl">
              <VehicleInspectionDetails :inspection="selectedInspection" />
            </div>
            <div class="flex flex-wrap justify-end gap-space-sm border-t border-slate-200 bg-surface-container-low px-space-md py-space-sm sm:px-space-xl">
              <button class="flex h-9 items-center gap-1 rounded-lg px-space-md text-label-lg text-on-surface-variant transition-colors hover:bg-surface-container" type="button" @click="selectedInspection = null">Close</button>
            </div>
          </aside>
        </div>
      </Transition>

      <div v-if="createOpen && canManage" class="fixed inset-0 z-[80] flex items-center justify-center bg-slate-900/40 p-3 backdrop-blur-[2px] sm:p-6" @click.self="createOpen = false">
        <section class="flex max-h-[calc(100vh-1.5rem)] w-full max-w-3xl flex-col overflow-hidden rounded-2xl border border-slate-200 bg-surface-container-lowest shadow-2xl sm:max-h-[calc(100vh-3rem)]" role="dialog" aria-modal="true" aria-labelledby="create-inspection-title">
          <header class="flex items-center justify-between border-b border-slate-200 bg-surface-container-low px-space-md py-space-md sm:px-space-xl">
            <div>
              <h2 id="create-inspection-title" class="text-headline-md font-semibold">{{ editingId ? 'Edit Vehicle Inspection' : 'New Vehicle Inspection' }}</h2>
              <p class="text-body-sm text-outline">Complete the standardized workshop diagnostic checklist</p>
            </div>
            <button class="flex h-8 w-8 items-center justify-center rounded-lg text-on-surface-variant hover:bg-surface-container" type="button" aria-label="Close create inspection" @click="createOpen = false"><span class="material-symbols-outlined">close</span></button>
          </header>
          <div class="flex items-center justify-between gap-1 overflow-x-auto border-b border-slate-200 px-space-md py-space-sm sm:px-space-xl">
            <template v-for="(label, index) in steps" :key="label">
              <button class="flex shrink-0 items-center gap-1.5 text-label-sm font-semibold" :class="wizardStep === index + 1 ? 'text-primary-container' : 'text-outline'" type="button" @click="wizardStep = index + 1">
                <span class="flex h-5 w-5 items-center justify-center rounded-full text-[10px]" :class="wizardStep === index + 1 ? 'bg-primary-container text-white' : wizardStep > index + 1 ? 'bg-emerald-100 text-emerald-700' : 'bg-slate-200 text-on-surface'">{{ wizardStep > index + 1 ? '✓' : index + 1 }}</span>{{ label }}
              </button>
              <span v-if="index < steps.length - 1" class="h-px min-w-3 flex-1 bg-slate-200"></span>
            </template>
          </div>
          <div class="flex-1 space-y-space-md overflow-y-auto p-space-md sm:p-space-xl">
            <p v-if="formError" class="rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">{{ formError }}</p>
            <p v-if="lookupError" class="flex items-center justify-between gap-space-sm rounded-lg bg-amber-50 px-space-md py-space-sm text-body-sm text-amber-800" role="alert">
              <span>{{ lookupError }}</span><button class="shrink-0 font-semibold underline" type="button" :disabled="lookupsLoading" @click="loadLookups(true)">Retry options</button>
            </p>
            <template v-if="wizardStep === 1">
              <div>
                <label class="mb-1 block text-label-md font-semibold" for="new-inspection-checkin">Completed Vehicle Check-In *</label>
                <p class="mb-2 text-label-sm text-secondary">Choose a completed check-in from the table.</p>
                <div class="relative mb-2">
                  <span class="material-symbols-outlined pointer-events-none absolute left-2.5 top-2 text-[18px] text-outline">search</span>
                  <input v-model="checkInSearch" class="h-8 w-full rounded-lg bg-surface-container-low pl-9 pr-3 text-body-sm focus:outline-none focus:ring-2 focus:ring-primary/20" type="search" placeholder="Search check-ins..." aria-label="Search completed check-ins" @input="scheduleLookupSearch('checkIns')" />
                </div>
                <div class="overflow-hidden rounded-lg border border-outline-variant/40">
                  <InspectionCheckInsTable
                    :check-ins="checkIns"
                    :selected-id="newInspection.checkIn"
                    :loading="checkInsLoading"
                    :disabled="Boolean(editingId)"
                    @select="newInspection.checkIn = $event"
                  />
                  <div class="flex items-center justify-between border-t border-outline-variant/30 bg-surface-container-low px-3 py-2 text-label-sm text-secondary">
                    <span>Showing {{ checkIns.length ? (checkInPage - 1) * lookupPageSize + 1 : 0 }}–{{ (checkInPage - 1) * lookupPageSize + checkIns.length }} of {{ checkInTotalCount }}</span>
                    <div class="flex items-center gap-2">
                      <button class="font-medium text-primary disabled:opacity-40" type="button" aria-label="First check-ins page" :disabled="checkInsLoading || checkInPage <= 1" @click="changeLookupPage('checkIns', 1 - checkInPage)"><span class="material-symbols-outlined text-[18px]">first_page</span></button>
                      <button class="font-medium text-primary disabled:opacity-40" type="button" :disabled="checkInsLoading || checkInPage <= 1" @click="changeLookupPage('checkIns', -1)">Previous</button>
                      <span>{{ checkInPage }} / {{ checkInPageCount }}</span>
                      <button class="font-medium text-primary disabled:opacity-40" type="button" :disabled="checkInsLoading || checkInPage >= checkInPageCount" @click="changeLookupPage('checkIns', 1)">Next</button>
                      <button class="font-medium text-primary disabled:opacity-40" type="button" aria-label="Last check-ins page" :disabled="checkInsLoading || checkInPage >= checkInPageCount" @click="changeLookupPage('checkIns', checkInPageCount - checkInPage)"><span class="material-symbols-outlined text-[18px]">last_page</span></button>
                    </div>
                  </div>
                </div>
              </div>
              <div v-if="newCheckIn" class="rounded-xl border border-slate-200 bg-surface-container-low p-space-md">
                <span class="mb-2 block text-label-sm uppercase tracking-wider text-outline">Attached Check-In Metadata</span>
                <div class="grid gap-2 text-body-sm sm:grid-cols-2">
                  <div><strong>Vehicle:</strong> {{ newCheckIn.vehicleName }}</div>
                  <div><strong>License Plate:</strong> <span class="font-mono">{{ newCheckIn.plate || '—' }}</span></div>
                  <div><strong>Customer:</strong> {{ newCheckIn.customer }} ({{ newCheckIn.phone || 'phone unavailable' }})</div>
                  <div><strong>Current Odometer:</strong> {{ newCheckIn.mileage ? formatConfiguredDistance(newCheckIn.mileage) : 'Not recorded' }}</div>
                </div>
              </div>
            </template>
            <template v-else-if="wizardStep === 2">
              <div class="flex items-center justify-between">
                <span class="text-label-md font-semibold uppercase tracking-wider text-outline">Diagnostic Component Checklist</span>
                <button class="text-label-sm font-medium text-primary hover:underline" type="button" @click="setAllItemsGood">Quick Set All to “Good”</button>
              </div>
              <div class="overflow-hidden rounded-lg border border-outline-variant/40">
                <InspectionChecklistTable
                  :items="checklistItems"
                  :values="checklist"
                  @status-change="setChecklistStatus"
                  @notes-change="setChecklistNotes"
                />
              </div>
            </template>
            <template v-else-if="wizardStep === 3">
              <div class="rounded-xl border border-slate-200 bg-surface-container-low p-space-md">
                <h3 class="mb-1 text-headline-sm font-semibold">Allocate Recommended Replacement Parts</h3>
                <p class="text-body-sm text-secondary">Select parts from the inventory catalog and specify quantities.</p>
              </div>
              <div class="relative">
                <span class="material-symbols-outlined pointer-events-none absolute left-2.5 top-2 text-[18px] text-outline">search</span>
                <input v-model="partSearch" class="h-8 w-full rounded-lg bg-surface-container-low pl-9 pr-3 text-body-sm focus:outline-none focus:ring-2 focus:ring-primary/20" type="search" placeholder="Search parts..." aria-label="Search parts" @input="scheduleLookupSearch('parts')" />
              </div>
              <div class="overflow-hidden rounded-lg border border-outline-variant/40">
                <InspectionPartsTable
                  :parts="availableParts"
                  :selections="partSelections"
                  :loading="partsLoading"
                  @toggle="setPartSelected"
                  @quantity-change="setPartQuantity"
                />
                <div class="flex items-center justify-between border-t border-outline-variant/30 bg-surface-container-low px-3 py-2 text-label-sm text-secondary">
                  <span>Showing {{ availableParts.length ? (partsPage - 1) * lookupPageSize + 1 : 0 }}–{{ (partsPage - 1) * lookupPageSize + availableParts.length }} of {{ partsTotalCount }}</span>
                  <div class="flex items-center gap-2">
                    <button class="font-medium text-primary disabled:opacity-40" type="button" aria-label="First parts page" :disabled="partsLoading || partsPage <= 1" @click="changeLookupPage('parts', 1 - partsPage)"><span class="material-symbols-outlined text-[18px]">first_page</span></button>
                    <button class="font-medium text-primary disabled:opacity-40" type="button" :disabled="partsLoading || partsPage <= 1" @click="changeLookupPage('parts', -1)">Previous</button>
                    <span>{{ partsPage }} / {{ partsPageCount }}</span>
                    <button class="font-medium text-primary disabled:opacity-40" type="button" :disabled="partsLoading || partsPage >= partsPageCount" @click="changeLookupPage('parts', 1)">Next</button>
                    <button class="font-medium text-primary disabled:opacity-40" type="button" aria-label="Last parts page" :disabled="partsLoading || partsPage >= partsPageCount" @click="changeLookupPage('parts', partsPageCount - partsPage)"><span class="material-symbols-outlined text-[18px]">last_page</span></button>
                  </div>
                </div>
              </div>
            </template>
            <template v-else-if="wizardStep === 4">
              <h3 class="text-headline-sm font-semibold">Select Associated Labor Operations</h3>
              <div class="relative">
                <span class="material-symbols-outlined pointer-events-none absolute left-2.5 top-2 text-[18px] text-outline">search</span>
                <input v-model="servicesSearch" class="h-8 w-full rounded-lg bg-surface-container-low pl-9 pr-3 text-body-sm focus:outline-none focus:ring-2 focus:ring-primary/20" type="search" placeholder="Search services..." aria-label="Search services" @input="scheduleLookupSearch('services')" />
              </div>
              <div class="overflow-hidden rounded-lg border border-outline-variant/40">
                <InspectionServicesTable
                  :services="availableServices"
                  :selections="serviceSelections"
                  :loading="servicesLoading"
                  @toggle="toggleService"
                />
                <div class="flex items-center justify-between border-t border-outline-variant/30 bg-surface-container-low px-3 py-2 text-label-sm text-secondary">
                  <span>Showing {{ availableServices.length ? (servicesPage - 1) * lookupPageSize + 1 : 0 }}–{{ (servicesPage - 1) * lookupPageSize + availableServices.length }} of {{ servicesTotalCount }}</span>
                  <div class="flex items-center gap-2">
                    <button class="font-medium text-primary disabled:opacity-40" type="button" aria-label="First services page" :disabled="servicesLoading || servicesPage <= 1" @click="changeLookupPage('services', 1 - servicesPage)"><span class="material-symbols-outlined text-[18px]">first_page</span></button>
                    <button class="font-medium text-primary disabled:opacity-40" type="button" :disabled="servicesLoading || servicesPage <= 1" @click="changeLookupPage('services', -1)">Previous</button>
                    <span>{{ servicesPage }} / {{ servicesPageCount }}</span>
                    <button class="font-medium text-primary disabled:opacity-40" type="button" :disabled="servicesLoading || servicesPage >= servicesPageCount" @click="changeLookupPage('services', 1)">Next</button>
                    <button class="font-medium text-primary disabled:opacity-40" type="button" aria-label="Last services page" :disabled="servicesLoading || servicesPage >= servicesPageCount" @click="changeLookupPage('services', servicesPageCount - servicesPage)"><span class="material-symbols-outlined text-[18px]">last_page</span></button>
                  </div>
                </div>
              </div>
            </template>
            <template v-else>
              <h3 class="text-headline-sm font-semibold">{{ editingId ? 'Inspection Update Summary' : 'Inspection Creation Summary' }}</h3>
              <dl class="grid grid-cols-[auto_1fr] gap-x-4 gap-y-2 rounded-xl border border-slate-200 bg-surface-container-low p-space-md text-body-sm">
                <dt class="text-secondary">Target Vehicle:</dt><dd class="font-medium">{{ newCheckIn?.vehicleName || 'Select a vehicle' }} ({{ newCheckIn?.plate || '—' }})</dd>
                <dt class="text-secondary">Assigned Mechanic:</dt><dd class="font-medium">{{ editingId ? selectedMechanic?.name || 'Select a mechanic' : 'Logged-in mechanic' }}</dd>
                <dt class="text-secondary">Critical Issues Identified:</dt><dd class="font-medium">{{ selectedItemCount(4) }} items</dd>
                <dt class="text-secondary">Attention Items:</dt><dd class="font-medium">{{ selectedItemCount(3) }} items</dd>
                <dt class="text-secondary">Recommended Parts Count:</dt><dd class="font-medium">{{ selectedParts.length }} SKUs</dd>
              </dl>
              <section class="space-y-3 rounded-xl border border-slate-200 bg-white p-space-md" aria-labelledby="inspection-price-breakdown">
                <div>
                  <h4 id="inspection-price-breakdown" class="text-label-lg font-semibold">Price Breakdown</h4>
                  <p class="text-label-sm text-secondary">Parts use selling price × quantity; services use their standard rate. Taxes and other fees are not included.</p>
                </div>
                <div v-if="selectedParts.length || selectedServices().length" class="space-y-2">
                  <h5 class="text-label-md font-semibold text-on-surface-variant">Parts</h5>
                  <div v-for="part in selectedParts" :key="part.id" class="flex flex-wrap items-baseline justify-between gap-x-4 gap-y-1 text-body-sm">
                    <span class="min-w-0 flex-1">{{ part.name }} <span class="text-secondary">({{ part.quantity }} × {{ formatCurrency(part.price) }})</span></span>
                    <span class="font-medium tabular-nums">{{ formatCurrency(part.price * part.quantity) }}</span>
                  </div>
                  <div v-if="!selectedParts.length" class="text-body-sm text-secondary">No parts selected.</div>
                  <div class="flex justify-between border-t border-slate-100 pt-2 text-body-sm font-semibold">
                    <span>Parts subtotal</span><span class="tabular-nums">{{ formatCurrency(partsSubtotal) }}</span>
                  </div>
                </div>
                <div v-if="selectedParts.length || selectedServices().length" class="space-y-2">
                  <h5 class="text-label-md font-semibold text-on-surface-variant">Services</h5>
                  <div v-for="service in selectedServices()" :key="service.id" class="flex justify-between gap-4 text-body-sm">
                    <span>{{ service.name }}</span><span class="font-medium tabular-nums">{{ formatCurrency(service.price) }}</span>
                  </div>
                  <div v-if="!selectedServices().length" class="text-body-sm text-secondary">No services selected.</div>
                  <div class="flex justify-between border-t border-slate-100 pt-2 text-body-sm font-semibold">
                    <span>Services subtotal</span><span class="tabular-nums">{{ formatCurrency(servicesSubtotal) }}</span>
                  </div>
                </div>
                <p v-else class="text-body-sm text-secondary">Select parts or services to see the price breakdown.</p>
                <div class="flex justify-between border-t-2 border-slate-200 pt-3 text-body-md font-bold">
                  <span>Total Amount</span><span class="text-primary tabular-nums">{{ formatCurrency(totalAmount) }}</span>
                </div>
              </section>
              <label class="block text-label-md font-semibold" for="inspection-diagnosis">General Diagnosis</label>
              <textarea id="inspection-diagnosis" v-model="newInspection.generalDiagnosis" class="min-h-20 w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-body-sm focus:border-primary focus:outline-none" placeholder="Summarize the inspection diagnosis..."></textarea>
              <label class="block text-label-md font-semibold" for="inspection-summary-notes">Advisor &amp; Mechanic Observations</label>
              <textarea id="inspection-summary-notes" v-model="newInspection.notes" class="min-h-24 w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-body-sm focus:border-primary focus:outline-none" placeholder="Add any notes for the advisor..."></textarea>
            </template>
          </div>
          <footer class="flex items-center justify-between border-t border-slate-200 bg-surface-container-low px-space-md py-space-sm sm:px-space-xl">
            <button class="h-9 rounded-lg px-space-md text-label-lg text-secondary transition-colors hover:bg-surface-container disabled:opacity-40" type="button" :disabled="wizardStep === 1" @click="wizardStep--">Back</button>
            <div class="flex gap-space-sm">
              <button class="h-9 rounded-lg px-space-md text-label-lg text-secondary transition-colors hover:bg-surface-container" type="button" @click="createOpen = false">Cancel</button>
              <button class="flex h-9 items-center gap-1 rounded-lg bg-primary-container px-space-lg text-label-lg font-medium text-white transition-colors hover:bg-primary disabled:cursor-not-allowed disabled:opacity-50" type="button" :disabled="saving || (wizardStep === 1 && !editingId && !newInspection.checkIn)" @click="advanceWizard">
                {{ saving ? 'Saving...' : wizardStep === steps.length ? (editingId ? 'Save Changes' : 'Create Inspection') : 'Next' }}
                <span class="material-symbols-outlined text-[16px]" :class="{ 'animate-spin': saving }">{{ saving ? 'progress_activity' : wizardStep === steps.length ? 'check' : 'chevron_right' }}</span>
              </button>
            </div>
          </footer>
        </section>
      </div>

      <div v-if="pendingConfirmation && canStatus" class="fixed inset-0 z-[90] flex items-center justify-center bg-slate-900/40 p-4" role="presentation" @click.self="!statusSaving && (pendingConfirmation = null)">
        <section class="flex max-h-[calc(100vh-2rem)] w-full max-w-2xl flex-col overflow-hidden rounded-2xl bg-surface-container-lowest p-space-lg shadow-2xl" role="dialog" aria-modal="true" aria-labelledby="confirm-title">
          <div class="mb-space-md flex h-12 w-12 items-center justify-center rounded-xl" :class="pendingConfirmation.nextStatus === 'completed' ? 'bg-emerald-50 text-emerald-700' : 'bg-rose-50 text-error'">
            <span class="material-symbols-outlined text-2xl">{{ pendingConfirmation.nextStatus === 'completed' ? 'check_circle' : 'block' }}</span>
          </div>
          <h2 id="confirm-title" class="text-headline-md font-semibold"> {{ pendingConfirmation.nextStatus === 'completed' ? 'Finalize' : 'Cancel' }} Inspection {{ pendingConfirmation.inspection.displayId }}?</h2>
          <p class="mt-2 text-body-sm leading-relaxed text-secondary">{{ pendingConfirmation.nextStatus === 'completed' ? 'Review the vehicle inspection details before completing. Completion locks the findings and marks the inspection ready for advisor review.' : 'Cancelling this inspection marks it void. This action cannot be undone.' }}</p>
          <template v-if="pendingConfirmation.nextStatus === 'completed'">
            <p v-if="pendingConfirmation.detailsError" class="mt-space-md flex items-center justify-between gap-space-sm rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
              <span>{{ pendingConfirmation.detailsError }}</span>
              <button class="shrink-0 font-semibold underline" type="button" :disabled="pendingConfirmation.detailsLoading || statusSaving" @click="loadCompletionDetails(pendingConfirmation)">Retry</button>
            </p>
            <p v-else-if="pendingConfirmation.detailsLoading" class="mt-space-md py-space-lg text-center text-body-sm text-secondary" aria-live="polite">Loading vehicle inspection details...</p>
            <div v-else class="mt-space-md min-h-0 overflow-y-auto rounded-xl border border-slate-200 p-space-md">
              <VehicleInspectionDetails :inspection="pendingConfirmation.inspection" />
            </div>
          </template>
          <div class="mt-space-lg flex justify-end gap-space-sm">
            <button class="h-9 rounded-lg px-space-md text-label-lg text-secondary hover:bg-surface-container-low disabled:opacity-50" type="button" :disabled="statusSaving" @click="pendingConfirmation = null">Dismiss</button>
            <button class="h-9 rounded-lg px-space-md text-label-lg font-medium text-white disabled:cursor-not-allowed disabled:opacity-50" :class="pendingConfirmation.nextStatus === 'completed' ? 'bg-emerald-600 hover:bg-emerald-700' : 'bg-error hover:bg-red-700'" type="button" :disabled="statusSaving" @click="confirmStatusChange">{{ statusSaving ? 'Updating...' : pendingConfirmation.nextStatus === 'completed' ? 'Complete & Lock' : 'Void Inspection' }}</button>
          </div>
        </section>
      </div>
    </Teleport>
  </section>
</template>

<script setup>
import { computed, onBeforeUnmount, onMounted, reactive, ref, watch } from 'vue'
import { toast } from '../composables/useToast.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'
import { csvFileName, downloadCsv } from '../utils/downloadCsv.js'
import {
  currentYearInTimeZone,
  dateKeyFromValue,
  formatDate as formatConfiguredDate,
  formatTime as formatConfiguredTime,
  formatYear as formatConfiguredYear,
  zonedTimestamp,
} from '../utils/dateTime.js'
import { formatCurrency as formatConfiguredCurrency, formatDistance as formatConfiguredDistance } from '../utils/format.js'
import { getServices, searchServices } from '../api/services.js'
import InspectionCheckInsTable from '../components/inspections/InspectionCheckInsTable.vue'
import InspectionChecklistTable from '../components/inspections/InspectionChecklistTable.vue'
import InspectionPartsTable from '../components/inspections/InspectionPartsTable.vue'
import InspectionServicesTable from '../components/inspections/InspectionServicesTable.vue'
import VehicleInspectionDetails from '../components/inspections/VehicleInspectionDetails.vue'
import VehicleInspectionsTable from '../components/inspections/VehicleInspectionsTable.vue'
import {
  cancelVehicleInspection,
  completeVehicleInspection,
  createVehicleInspection,
  getInspectionCheckIns,
  getInspectionChecklistItems,
  getInspectionMechanics,
  getInspectionParts,
  searchInspectionCheckIns,
  getVehicleInspection,
  getVehicleInspections,
  getVehicleInspectionStats,
  searchVehicleInspections,
  updateVehicleInspection,
} from '../api/vehicleInspections.js'
const { hasPermission } = useCurrentUser()
const canExport = computed(() => hasPermission(PERMISSIONS.InspectionsExport))
const canCreate = computed(() => hasPermission(PERMISSIONS.InspectionsCreate))
const canEdit = computed(() => hasPermission(PERMISSIONS.InspectionsEdit))
const canManage = computed(() => canCreate.value || canEdit.value)
const canStatus = computed(() => hasPermission(PERMISSIONS.InspectionsStatus))
const canViewCheckIns = computed(() => hasPermission(PERMISSIONS.VehicleCheckInsView))
const canViewEmployees = computed(() => hasPermission(PERMISSIONS.EmployeesView))
const canViewInspectionItems = computed(() => hasPermission(PERMISSIONS.InspectionItemsView))
const canViewParts = computed(() => hasPermission(PERMISSIONS.PartsView))
const canViewServices = computed(() => hasPermission(PERMISSIONS.ServicesView))
const steps = ['Vehicle', 'Checklist', 'Parts', 'Services', 'Review']
const mechanicColors = ['bg-primary-container', 'bg-secondary', 'bg-tertiary', 'bg-primary']
const inspections = ref([])
const mechanics = ref([])
const checkIns = ref([])
const checkInsById = reactive({})
const checklistItems = ref([])
const availableParts = ref([])
const availableServices = ref([])
const stats = ref({ totalInspections: 0, todayInspections: 0, awaitingInspections: 0, inProgressInspections: 0 })
const totalCount = ref(0)
const loading = ref(false)
const statsLoading = ref(false)
const lookupsLoading = ref(false)
const checkInsLoading = ref(false)
const partsLoading = ref(false)
const servicesLoading = ref(false)
const saving = ref(false)
const statusSaving = ref(false)
const exporting = ref(false)
const loadError = ref('')
const lookupError = ref('')
const statsError = ref('')
const formError = ref('')
const detailError = ref('')
const detailLoading = ref(false)
const searchTimer = ref(null)
const requestVersion = ref(0)
const lookupPageSize = 10
const checkInPage = ref(1)
const checkInTotalCount = ref(0)
const checkInSearch = ref('')
const partsPage = ref(1)
const partsTotalCount = ref(0)
const partSearch = ref('')
const servicesPage = ref(1)
const servicesTotalCount = ref(0)
const servicesSearch = ref('')
const checkInRequestVersion = ref(0)
const partsRequestVersion = ref(0)
const servicesRequestVersion = ref(0)
const lookupsLoaded = ref(false)
const lookupSearchTimers = {}
const editingId = ref(null)
const editingInspectedAt = ref('')
const partSelections = reactive({})
const serviceSelections = reactive({})
const checklist = reactive({})
const newInspection = reactive({
  checkIn: 0,
  mechanic: 0,
  generalDiagnosis: '',
  notes: '',
})

const search = ref('')
const statusFilter = ref('all')
const mechanicFilter = ref('')
const checkInFilter = ref('')
const dateFrom = ref('')
const dateTo = ref('')
const page = ref(1)
const pageSize = ref(8)
const selectedInspection = ref(null)
const pendingConfirmation = ref(null)
const createOpen = ref(false)
const wizardStep = ref(1)
const pageCount = computed(() => Math.max(1, Math.ceil(totalCount.value / pageSize.value)))
const pageStart = computed(() => (page.value - 1) * pageSize.value)
const checkInPageCount = computed(() => Math.max(1, Math.ceil(checkInTotalCount.value / lookupPageSize)))
const partsPageCount = computed(() => Math.max(1, Math.ceil(partsTotalCount.value / lookupPageSize)))
const servicesPageCount = computed(() => Math.max(1, Math.ceil(servicesTotalCount.value / lookupPageSize)))
const newCheckIn = computed(() => checkInsById[newInspection.checkIn])
const selectedMechanic = computed(() => mechanics.value.find((mechanic) => mechanic.id === newInspection.mechanic))
const selectedParts = computed(() => Object.values(partSelections)
  .filter((selection) => selection.selected && selection.part)
  .map((selection) => ({ ...selection.part, quantity: Number(selection.quantity) })))
const partsSubtotal = computed(() => selectedParts.value.reduce((total, part) => total + part.price * part.quantity, 0))
const servicesSubtotal = computed(() => selectedServices().reduce((total, service) => total + service.price, 0))
const totalAmount = computed(() => partsSubtotal.value + servicesSubtotal.value)
const metrics = computed(() => [
  { label: 'Total Inspections', value: statsLoading.value ? '—' : stats.value.totalInspections, badge: 'All-time Log', detail: 'All recorded inspections', icon: 'fact_check', iconClass: 'bg-surface-container-high text-primary-container', badgeClass: 'bg-surface-container text-on-surface-variant', dotClass: 'bg-primary-container', detailClass: 'text-outline' },
  { label: 'Inspected Today', value: statsLoading.value ? '—' : stats.value.todayInspections, badge: "Today's Activity", detail: 'Inspections today', icon: 'today', iconClass: 'bg-blue-50 text-blue-700', badgeClass: 'bg-blue-50 text-blue-700', dotClass: 'bg-blue-600', detailClass: 'text-outline' },
  { label: 'Pending Review', value: statsLoading.value ? '—' : stats.value.awaitingInspections, badge: 'Awaiting', detail: 'Awaiting inspection review', icon: 'pending_actions', iconClass: 'bg-amber-50 text-amber-700', badgeClass: 'bg-amber-50 text-amber-700', dotClass: 'animate-pulse bg-amber-500', detailClass: 'text-amber-800/80' },
  { label: 'In Progress', value: statsLoading.value ? '—' : stats.value.inProgressInspections, badge: 'Active Work', detail: 'Inspections underway', icon: 'build', iconClass: 'bg-emerald-50 text-emerald-700', badgeClass: 'bg-emerald-50 text-emerald-700', dotClass: 'bg-emerald-600', detailClass: 'text-outline' },
])

watch([search, statusFilter, mechanicFilter, checkInFilter, dateFrom, dateTo, pageSize], () => {
  page.value = 1
  clearTimeout(searchTimer.value)
  searchTimer.value = setTimeout(loadPage, search.value.trim() ? 350 : 0)
})
watch(pageCount, (count) => { if (page.value > count) changePage(0) })
onMounted(() => {
  loadPage()
  loadStats()
})
onBeforeUnmount(() => {
  Object.values(lookupSearchTimers).forEach(clearTimeout)
})

function initials(name) {
  return String(name || '?').split(/\s+/).filter(Boolean).map((part) => part[0]).join('').slice(0, 2).toUpperCase()
}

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

function errorMessage(error) {
  const data = error?.response?.data
  const message = field(data, 'Message') ?? field(data, 'Title')
  if (typeof message === 'string') return message
  if (data?.errors && typeof data.errors === 'object') return Object.values(data.errors).flat().join(' ')
  return error?.message || 'An unexpected error occurred.'
}

function normalizeStatus(value) {
  const status = String(value ?? '').toLowerCase().replace(/[\s_-]/g, '')
  if (status === '1' || status === 'pending') return 'pending'
  if (status === '2' || status === 'inprogress') return 'inProgress'
  if (status === '3' || status === 'cancelled' || status === 'canceled') return 'cancelled'
  if (status === '4' || status === 'completed') return 'completed'
  return 'unknown'
}

function normalizeItemStatus(value) {
  const status = String(value ?? '').toLowerCase().replace(/[\s_-]/g, '')
  return {
    '1': 1,
    notinspected: 1,
    '2': 2,
    good: 2,
    '3': 3,
    needsattention: 3,
    attention: 3,
    '4': 4,
    needsrepair: 4,
  }[status] || 1
}

function statusFilterValue() {
  return { pending: 1, inProgress: 2, cancelled: 3, completed: 4 }[statusFilter.value]
}

function displayCode(prefix, id, date) {
  const currentYear = String(currentYearInTimeZone())
  const year = date ? formatConfiguredYear(date, currentYear) : currentYear
  return `${prefix}-${year}-${String(id).padStart(3, '0')}`
}

function formatDate(value) {
  return {
    dateLabel: formatConfiguredDate(value),
    time: formatConfiguredTime(value),
  }
}

function normalizeInspection(record) {
  const id = Number(field(record, 'Id'))
  const inspectedAt = field(record, 'InspectionDate')
  const { dateLabel, time } = formatDate(inspectedAt)
  const mechanic = field(record, 'AssignedEmployee') || 'Unassigned'
  const mechanicId = Number(field(record, 'MechanicId')) || 0
  const checkInId = Number(field(record, 'VehicleCheckInId')) || 0
  return {
    id,
    displayId: displayCode('INS', id, inspectedAt),
    plate: field(record, 'LicensePlate') || '',
    vehicle: field(record, 'Vehicle') || 'Vehicle unavailable',
    customer: field(record, 'Customer') || 'Customer unavailable',
    phone: field(record, 'CustomerPhone') || '',
    mileage: field(record, 'Mileage'),
    mechanic,
    mechanicId,
    date: dateKeyFromValue(inspectedAt),
    dateLabel,
    time,
    status: normalizeStatus(field(record, 'Status')),
    checkIn: checkInId,
    checkInDisplayId: `CHK-${checkInId}`,
    generalDiagnosis: field(record, 'GeneralDiagnosis') || '',
    notes: field(record, 'Notes') || '',
    items: [],
    parts: [],
    services: [],
    avatarClass: mechanicColors[Math.abs(mechanicId) % mechanicColors.length],
  }
}

function normalizeDetails(record, summary) {
  const vehicle = field(record, 'Vehicle')
  const normalized = normalizeInspection({
    Id: field(record, 'VehicleInspectionId'),
    InspectionDate: field(record, 'InspectedAt'),
    Status: field(record, 'Status'),
    VehicleCheckInId: field(record, 'VehicleCheckInId'),
    MechanicId: field(record, 'MechanicId'),
    AssignedEmployee: field(record, 'MechanicName') || summary.mechanic,
    LicensePlate: field(vehicle, 'PlateNumber') || summary.plate,
    Vehicle: [field(vehicle, 'Make'), field(vehicle, 'Model')].filter(Boolean).join(' ') || summary.vehicle,
    Customer: field(field(record, 'Customer'), 'Name') || summary.customer,
    CustomerPhone: summary.phone,
    Mileage: summary.mileage,
    GeneralDiagnosis: field(record, 'GeneralDiagnosis'),
    Notes: field(record, 'Notes'),
  })
  normalized.items = (field(record, 'InspectionItems') || []).map((item) => ({
    id: Number(field(item, 'InspectionItemId')),
    name: field(item, 'Name') || 'Inspection item',
    status: normalizeItemStatus(field(item, 'Status')),
    notes: field(item, 'Notes') || '',
  }))
  normalized.parts = (field(record, 'Parts') || []).map((part) => {
    const id = Number(field(part, 'PartId'))
    const catalogPart = availableParts.value.find((entry) => entry.id === id)
    return {
      id,
      name: field(part, 'Name') || catalogPart?.name || `Part #${id}`,
      sku: catalogPart?.sku || '',
      quantity: Number(field(part, 'Quantity')) || 1,
    }
  })
  normalized.services = (field(record, 'Services') || []).map((service) => {
    const id = Number(field(service, 'ServiceId'))
    return {
      id,
      name: field(service, 'Name') || availableServices.value.find((entry) => entry.id === id)?.name || `Service #${id}`,
    }
  })
  return normalized
}

function apiParams(targetPage = page.value, targetPageSize = pageSize.value) {
  const params = { Page: targetPage, PageSize: targetPageSize }
  if (search.value.trim()) params.SearchTerm = search.value.trim()
  const status = statusFilterValue()
  if (status) params.Status = status
  const mechanicId = Number(mechanicFilter.value)
  if (mechanicFilter.value && Number.isInteger(mechanicId) && mechanicId > 0) params.MechanicId = mechanicId
  const checkInId = Number(checkInFilter.value)
  if (checkInFilter.value && Number.isInteger(checkInId) && checkInId > 0) params.VehicleCheckInId = checkInId
  if (dateFrom.value) params.FromDate = dateFrom.value
  if (dateTo.value) params.ToDate = dateTo.value
  return params
}

function normalizeStats(data) {
  return {
    totalInspections: Number(field(data, 'TotalInspections')) || 0,
    todayInspections: Number(field(data, 'TodayInspections')) || 0,
    awaitingInspections: Number(field(data, 'AwaitingInspections')) || 0,
    inProgressInspections: Number(field(data, 'InProgressInspections')) || 0,
  }
}

function countFrom(response) {
  return Number(field(response, 'TotalCount')) || 0
}

function statusLabel(status) {
  return {
    pending: 'Pending',
    inProgress: 'In Progress',
    completed: 'Completed',
    cancelled: 'Cancelled',
  }[status] || 'Unknown'
}

function statusClass(status) {
  return {
    pending: 'border-amber-200 bg-amber-50 text-amber-800',
    inProgress: 'border-blue-200 bg-blue-50 text-blue-800',
    completed: 'border-emerald-200 bg-emerald-50 text-emerald-800',
    cancelled: 'border-slate-200 bg-slate-100 text-slate-600',
  }[status] || 'border-slate-200 bg-slate-100 text-slate-600'
}

function statusDotClass(status) {
  return {
    pending: 'animate-pulse bg-amber-500',
    inProgress: 'bg-blue-600',
    completed: 'bg-emerald-600',
    cancelled: 'bg-slate-500',
  }[status] || 'bg-slate-500'
}

function checklistChoiceClass(status) {
  return {
    1: 'border-slate-300 bg-slate-100 font-bold text-slate-800',
    2: 'border-emerald-300 bg-emerald-100 font-bold text-emerald-900',
    3: 'border-amber-300 bg-amber-100 font-bold text-amber-900',
    4: 'border-rose-300 bg-rose-100 font-bold text-rose-900',
  }[status] || ''
}

async function loadPage() {
  const version = ++requestVersion.value
  loading.value = true
  loadError.value = ''
  try {
    const params = apiParams()
    const response = params.SearchTerm
      ? await searchVehicleInspections(params)
      : await getVehicleInspections(params)
    const rows = recordsFrom(response).map(normalizeInspection)
    if (version !== requestVersion.value) return
    inspections.value = rows
    totalCount.value = countFrom(response)
  } catch (error) {
    if (version !== requestVersion.value) return
    loadError.value = `Unable to load vehicle inspections: ${errorMessage(error)}`
  } finally {
    if (version === requestVersion.value) loading.value = false
  }
}

async function loadStats() {
  statsLoading.value = true
  statsError.value = ''
  try {
    stats.value = normalizeStats(await getVehicleInspectionStats())
  } catch (error) {
    statsError.value = `Unable to load inspection statistics: ${errorMessage(error)}`
  } finally {
    statsLoading.value = false
  }
}

function lookupRecords(result, label) {
  if (result.status === 'rejected') throw new Error(`${label}: ${errorMessage(result.reason)}`)
  return recordsFrom(result.value)
}

async function loadLookupPages(fetchPage, pageKey, pageSize) {
  const rows = []
  let pageNumber = 1
  let hasMore = true
  while (hasMore) {
    const response = await fetchPage({ [pageKey]: pageNumber, PageSize: pageSize })
    const batch = recordsFrom(response)
    rows.push(...batch)
    const total = field(response, 'TotalCount')
    hasMore = batch.length > 0 && (total === undefined ? batch.length === pageSize : rows.length < Number(total))
    pageNumber += 1
  }
  return rows
}

function initializeChecklist(preserveExisting = false) {
  const previous = preserveExisting ? { ...checklist } : {}
  Object.keys(checklist).forEach((key) => delete checklist[key])
  checklistItems.value.forEach((item) => {
    checklist[item.id] = previous[item.id] || { status: 1, notes: '' }
  })
}

function initializePartSelections() {
  Object.keys(partSelections).forEach((key) => delete partSelections[key])
  availableParts.value.forEach((part) => { partSelections[part.id] = { selected: false, quantity: 1, part } })
}

function initializeServiceSelections() {
  Object.keys(serviceSelections).forEach((key) => delete serviceSelections[key])
  availableServices.value.forEach((service) => { serviceSelections[service.id] = { selected: false, service } })
}

function normalizeCheckIn(record) {
  const id = Number(field(record, 'Id'))
  return {
    id,
    displayId: `CHK-${id}`,
    plate: field(record, 'LicensePlate') || '',
    vehicleName: field(record, 'VehicleName') || 'Vehicle unavailable',
    customer: field(record, 'CustomerName') || 'Customer unavailable',
    phone: field(record, 'CustomerPhone') || '',
    mileage: field(record, 'Mileage'),
    fuelLevel: field(record, 'FuelLevel'),
    intakeType: field(record, 'IntakeType') || '',
    received: field(record, 'Received'),
    completedAt: field(record, 'CompletedAt'),
    advisor: field(record, 'Advisor') || '',
    status: Number(field(record, 'Status')),
  }
}

function normalizePart(record) {
  return {
    id: Number(field(record, 'Id')),
    name: field(record, 'Name') || 'Part',
    sku: field(record, 'Sku') || '',
    categoryName: field(record, 'CategoryName') || '',
    brandName: field(record, 'BrandName') || '',
    costPrice: Number(field(record, 'CostPrice')) || 0,
    quantityInStock: Number(field(record, 'QuantityInStock')) || 0,
    minimumStock: Number(field(record, 'MinimumStock')) || 0,
    price: Number(field(record, 'SellingPrice')) || 0,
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
    isActive: field(record, 'IsActive') !== false,
    createdAt: field(record, 'CreatedAt'),
  }
}

async function loadCheckInsPage(targetPage) {
  if (!canViewCheckIns.value) {
    checkIns.value = []
    checkInTotalCount.value = 0
    checkInsLoading.value = false
    return
  }
  const version = ++checkInRequestVersion.value
  checkInsLoading.value = true
  try {
    const params = { Page: targetPage, PageSize: lookupPageSize }
    const searchTerm = checkInSearch.value.trim()
    const response = searchTerm
      ? await searchInspectionCheckIns({ ...params, SearchTerm: searchTerm })
      : await getInspectionCheckIns(params)
    if (version !== checkInRequestVersion.value) return
    checkIns.value = recordsFrom(response).map(normalizeCheckIn)
    checkIns.value.forEach((checkIn) => { checkInsById[checkIn.id] = checkIn })
    checkInTotalCount.value = countFrom(response)
    checkInPage.value = targetPage
  } finally {
    if (version === checkInRequestVersion.value) checkInsLoading.value = false
  }
}

async function loadPartsPage(targetPage) {
  if (!canViewParts.value) {
    availableParts.value = []
    partsTotalCount.value = 0
    partsLoading.value = false
    return
  }
  const version = ++partsRequestVersion.value
  partsLoading.value = true
  try {
    const response = await getInspectionParts({
      PageNumber: targetPage,
      PageSize: lookupPageSize,
      SearchTerm: partSearch.value.trim() || undefined,
    })
    if (version !== partsRequestVersion.value) return
    availableParts.value = recordsFrom(response)
      .filter((record) => field(record, 'IsActive') !== false)
      .map(normalizePart)
    availableParts.value.forEach((part) => {
      if (partSelections[part.id]) partSelections[part.id].part = part
      else partSelections[part.id] = { selected: false, quantity: 1, part }
    })
    partsTotalCount.value = countFrom(response)
    partsPage.value = targetPage
  } finally {
    if (version === partsRequestVersion.value) partsLoading.value = false
  }
}

async function loadServicesPage(targetPage) {
  if (!canViewServices.value) {
    availableServices.value = []
    servicesTotalCount.value = 0
    servicesLoading.value = false
    return
  }
  const version = ++servicesRequestVersion.value
  servicesLoading.value = true
  try {
    const params = { Page: targetPage, PageSize: lookupPageSize, IsActive: true }
    const searchTerm = servicesSearch.value.trim()
    const response = searchTerm
      ? await searchServices({ ...params, SearchTerm: searchTerm })
      : await getServices(params)
    if (version !== servicesRequestVersion.value) return
    availableServices.value = recordsFrom(response)
      .filter((record) => field(record, 'IsActive') !== false)
      .map(normalizeService)
    availableServices.value.forEach((service) => {
      if (serviceSelections[service.id]) serviceSelections[service.id].service = service
      else serviceSelections[service.id] = { selected: false, service }
    })
    servicesTotalCount.value = countFrom(response)
    servicesPage.value = targetPage
  } finally {
    if (version === servicesRequestVersion.value) servicesLoading.value = false
  }
}

let lookupPromise = null

async function loadLookups(force = false) {
  if (lookupsLoaded.value && !force) return true
  if (lookupPromise) return lookupPromise
  lookupsLoading.value = true
  lookupError.value = ''
  lookupPromise = (async () => {
    const results = await Promise.allSettled([
      canViewCheckIns.value ? loadCheckInsPage(checkInPage.value) : Promise.resolve(null),
      canViewEmployees.value ? loadLookupPages(getInspectionMechanics, 'Page', 100) : Promise.resolve(null),
      canViewInspectionItems.value ? loadLookupPages(getInspectionChecklistItems, 'Page', 100) : Promise.resolve(null),
      canViewParts.value ? loadPartsPage(partsPage.value) : Promise.resolve(null),
      canViewServices.value ? loadServicesPage(servicesPage.value) : Promise.resolve(null),
    ])
    const errors = []
    if (canViewEmployees.value) {
      try {
        mechanics.value = lookupRecords(results[1], 'Mechanics')
          .filter((employee) => String(field(employee, 'Role') || '').toLowerCase() === 'mechanic' && field(employee, 'IsActive') !== false)
          .map((employee) => ({ id: Number(field(employee, 'Id')), name: field(employee, 'Name') || 'Mechanic' }))
      } catch (error) { errors.push(error.message) }
    } else {
      mechanics.value = []
    }
    if (canViewInspectionItems.value) {
      try {
        checklistItems.value = lookupRecords(results[2], 'Inspection items')
          .filter((item) => field(item, 'IsActive') !== false)
          .map((item) => ({ id: Number(field(item, 'Id')), name: field(item, 'Name') || 'Inspection item' }))
        initializeChecklist(true)
      } catch (error) { errors.push(error.message) }
    } else {
      checklistItems.value = []
    }
    for (const [index, label, allowed] of [
      [0, 'Check-ins', canViewCheckIns.value],
      [3, 'Parts', canViewParts.value],
      [4, 'Services', canViewServices.value],
    ]) {
      if (allowed && results[index].status === 'rejected') errors.push(`${label}: ${errorMessage(results[index].reason)}`)
    }
    lookupError.value = errors.length ? `Some inspection options could not be loaded. ${errors.join(' ')}` : ''
    lookupsLoaded.value = errors.length === 0
    return lookupsLoaded.value
  })()
  try {
    return await lookupPromise
  } finally {
    lookupsLoading.value = false
    lookupPromise = null
  }
}

async function changeLookupPage(type, delta) {
  const pageState = {
    checkIns: { page: checkInPage, count: checkInPageCount, load: loadCheckInsPage },
    parts: { page: partsPage, count: partsPageCount, load: loadPartsPage },
    services: { page: servicesPage, count: servicesPageCount, load: loadServicesPage },
  }[type]
  if (!pageState) return
  const targetPage = Math.min(pageState.count.value, Math.max(1, pageState.page.value + delta))
  if (targetPage === pageState.page.value) return
  lookupError.value = ''
  try {
    await pageState.load(targetPage)
  } catch (error) {
    lookupError.value = `${type === 'checkIns' ? 'Check-ins' : type}: ${errorMessage(error)}`
  }
}

function scheduleLookupSearch(type) {
  const searchConfig = {
    checkIns: { search: checkInSearch, page: checkInPage, load: loadCheckInsPage },
    parts: { search: partSearch, page: partsPage, load: loadPartsPage },
    services: { search: servicesSearch, page: servicesPage, load: loadServicesPage },
  }[type]
  if (!searchConfig) return
  clearTimeout(lookupSearchTimers[type])
  lookupSearchTimers[type] = setTimeout(() => {
    searchConfig.page.value = 1
    lookupError.value = ''
    searchConfig.load(1).catch((error) => {
      lookupError.value = `${type === 'checkIns' ? 'Check-ins' : type}: ${errorMessage(error)}`
    })
  }, 300)
}

async function openDetails(inspection) {
  selectedInspection.value = { ...inspection, items: [], parts: [], services: [] }
  detailLoading.value = true
  detailError.value = ''
  try {
    const result = await getVehicleInspection(inspection.id)
    if (selectedInspection.value?.id === inspection.id) {
      selectedInspection.value = normalizeDetails(result, inspection)
    }
  } catch (error) {
    if (selectedInspection.value?.id === inspection.id) detailError.value = `Unable to load inspection details: ${errorMessage(error)}`
  } finally {
    if (selectedInspection.value?.id === inspection.id) detailLoading.value = false
  }
}

function resetForm() {
  editingId.value = null
  editingInspectedAt.value = ''
  formError.value = ''
  newInspection.checkIn = 0
  newInspection.mechanic = 0
  newInspection.generalDiagnosis = ''
  newInspection.notes = ''
  initializeChecklist()
  initializePartSelections()
  initializeServiceSelections()
}

function openCreate(step = 1) {
  if (!canCreate.value) return
  resetForm()
  wizardStep.value = step
  createOpen.value = true
  loadLookups()
}

async function editInspection(inspection) {
  if (!canEdit.value) return
  formError.value = ''
  try {
    const result = await getVehicleInspection(inspection.id)
    const detail = normalizeDetails(result, inspection)
    resetForm()
    editingId.value = inspection.id
    editingInspectedAt.value = field(result, 'InspectedAt')
    createOpen.value = true
    wizardStep.value = 1
    await loadLookups()
    if (!createOpen.value || editingId.value !== inspection.id) return
    checkInsById[detail.checkIn] = {
      id: detail.checkIn,
      displayId: `CHK-${detail.checkIn}`,
      plate: detail.plate,
      vehicleName: detail.vehicle,
      customer: detail.customer,
      phone: detail.phone,
      mileage: detail.mileage,
    }
    newInspection.checkIn = detail.checkIn
    newInspection.mechanic = detail.mechanicId
    newInspection.generalDiagnosis = detail.generalDiagnosis
    newInspection.notes = detail.notes
    detail.items.forEach((item) => { checklist[item.id] = { status: item.status, notes: item.notes } })
    detail.parts.forEach((part) => {
      const catalogPart = availableParts.value.find((entry) => entry.id === part.id)
      partSelections[part.id] = {
        selected: true,
        quantity: part.quantity,
        part: catalogPart || { id: part.id, name: part.name, sku: part.sku, quantityInStock: 0, price: 0 },
      }
    })
    detail.services.forEach((service) => {
      const catalogService = availableServices.value.find((entry) => entry.id === service.id)
      serviceSelections[service.id] = {
        selected: true,
        service: catalogService || { id: service.id, name: service.name, price: 0 },
      }
    })
  } catch (error) {
    toast.error(`Unable to open inspection for editing: ${errorMessage(error)}`)
  }
}

function askStatusChange(inspection, nextStatus) {
  if (!canStatus.value) return
  const confirmation = {
    inspection,
    nextStatus,
    detailsLoading: nextStatus === 'completed',
    detailsError: '',
  }
  pendingConfirmation.value = confirmation
  if (nextStatus === 'completed') loadCompletionDetails(pendingConfirmation.value)
}

async function loadCompletionDetails(confirmation) {
  if (!canStatus.value) return
  confirmation.detailsLoading = true
  confirmation.detailsError = ''
  try {
    const response = await getVehicleInspection(confirmation.inspection.id)
    if (pendingConfirmation.value !== confirmation) return
    confirmation.inspection = normalizeDetails(response, confirmation.inspection)
  } catch (error) {
    if (pendingConfirmation.value !== confirmation) return
    confirmation.detailsError = `Unable to load inspection details: ${errorMessage(error)}`
  } finally {
    if (pendingConfirmation.value === confirmation) confirmation.detailsLoading = false
  }
}

async function confirmStatusChange() {
  if (!canStatus.value || !pendingConfirmation.value || statusSaving.value) return
  const { inspection, nextStatus } = pendingConfirmation.value
  statusSaving.value = true
  try {
    if (nextStatus === 'completed') await completeVehicleInspection(inspection.id)
    else await cancelVehicleInspection(inspection.id)
    pendingConfirmation.value = null
    selectedInspection.value = null
    toast.success(nextStatus === 'completed' ? `${inspection.displayId} completed` : `${inspection.displayId} cancelled`)
    await Promise.all([loadPage(), loadStats()])
  } catch (error) {
    toast.error(`Unable to ${nextStatus === 'completed' ? 'complete' : 'cancel'} inspection: ${errorMessage(error)}`)
  } finally {
    statusSaving.value = false
  }
}

function clearFilters() {
  search.value = ''
  statusFilter.value = 'all'
  mechanicFilter.value = ''
  checkInFilter.value = ''
  dateFrom.value = ''
  dateTo.value = ''
}

function refreshRecords() {
  loadPage()
  loadStats()
}

function changePage(delta) {
  goToPage(page.value + delta)
}

function goToPage(targetPage) {
  const next = Math.min(pageCount.value, Math.max(1, targetPage))
  if (next === page.value) return
  page.value = next
  loadPage()
}

function setAllItemsGood() {
  Object.values(checklist).forEach((item) => { item.status = 2 })
}

function setChecklistStatus(id, status) {
  if (checklist[id]) checklist[id].status = status
}

function setChecklistNotes(id, notes) {
  if (checklist[id]) checklist[id].notes = notes
}

function setPartSelected(id, selected) {
  if (partSelections[id]) partSelections[id].selected = selected
}

function setPartQuantity(id, quantity) {
  if (partSelections[id]) partSelections[id].quantity = Number(quantity)
}

function toggleService(id) {
  if (serviceSelections[id]) serviceSelections[id].selected = !serviceSelections[id].selected
}

function selectedItemCount(status) {
  return Object.values(checklist).filter((item) => item.status === status).length
}

function selectedServices() {
  return Object.values(serviceSelections)
    .filter((selection) => selection.selected && selection.service)
    .map((selection) => selection.service)
}

function formatCurrency(value) {
  return formatConfiguredCurrency(Number(value) || 0)
}

function buildRequest() {
  return {
    GeneralDiagnosis: newInspection.generalDiagnosis.trim(),
    Notes: newInspection.notes.trim() || null,
    InspectionItems: Object.entries(checklist).map(([id, item]) => ({
      InspectionItemId: Number(id),
      Status: item.status,
      Notes: item.notes.trim() || null,
    })),
    InspectionParts: selectedParts.value.map((part) => ({
      InspectionPartId: part.id,
      Quantity: part.quantity,
    })),
    InspectionServices: selectedServices().map((service) => ({
      VehicleInspectionServiceId: service.id,
    })),
  }
}

async function advanceWizard() {
  if (!(editingId.value ? canEdit.value : canCreate.value)) return
  formError.value = ''
  if (wizardStep.value < steps.length) {
    wizardStep.value += 1
    return
  }
  if (!editingId.value && !newInspection.checkIn) {
    formError.value = 'Select a completed check-in before saving.'
    wizardStep.value = 1
    return
  }
  if (selectedParts.value.some((part) => !Number.isInteger(part.quantity) || part.quantity <= 0)) {
    formError.value = 'Part quantities must be positive whole numbers.'
    wizardStep.value = 3
    return
  }
  saving.value = true
  try {
    const request = buildRequest()
    if (editingId.value) {
      await updateVehicleInspection(editingId.value, {
        ...request,
        MechanicId: Number(newInspection.mechanic),
        InspectedAt: zonedTimestamp(editingInspectedAt.value) || new Date().toISOString(),
      })
      toast.success('Vehicle inspection updated')
    } else {
      await createVehicleInspection({
        VehicleCheckInId: Number(newInspection.checkIn),
        ...request,
      })
      toast.success('Vehicle inspection created')
    }
    createOpen.value = false
    resetForm()
    page.value = 1
    await Promise.all([loadPage(), loadStats()])
  } catch (error) {
    formError.value = `Unable to save vehicle inspection: ${errorMessage(error)}`
  } finally {
    saving.value = false
  }
}

async function exportRecords() {
  if (!canExport.value) return
  exporting.value = true
  try {
    await downloadCsv('/vehicle-inspections/export/csv', csvFileName('vehicle-inspections'))
    toast.success('Vehicle inspections exported')
  } catch (error) {
    toast.error(`Unable to export vehicle inspections: ${errorMessage(error)}`)
  } finally {
    exporting.value = false
  }
}
</script>

<style scoped>
.filter-select {
  height: 2.25rem;
  appearance: none;
  cursor: pointer;
  border-radius: 0.5rem;
  background-color: var(--color-surface-container-low);
  padding: 0 2rem 0 0.75rem;
  color: var(--color-on-surface);
  font-size: var(--text-label-lg);
}

.filter-select:focus {
  outline: 2px solid rgb(37 99 235 / 20%);
  outline-offset: 1px;
}

.date-filter {
  width: 7.5rem;
  min-width: 0;
  background: transparent;
  color: var(--color-on-surface);
  font-size: var(--text-body-sm);
}

.date-filter:focus {
  outline: none;
}

.page-button {
  display: inline-flex;
  height: 2rem;
  align-items: center;
  gap: 0.25rem;
  border: 1px solid rgb(195 198 215 / 60%);
  border-radius: 0.5rem;
  background: white;
  padding: 0 0.625rem;
  color: var(--color-on-surface-variant);
  font-size: var(--text-label-sm);
}

.page-button:hover:not(:disabled) {
  background: var(--color-surface-container);
}

.page-button:disabled {
  cursor: not-allowed;
  opacity: 0.45;
}

.fade-enter-active,
.fade-leave-active {
  transition: opacity 0.2s ease;
}

.fade-enter-from,
.fade-leave-to {
  opacity: 0;
}
</style>
