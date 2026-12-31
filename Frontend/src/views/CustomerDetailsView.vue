<template>
  <section class="mx-auto w-full max-w-[1680px] space-y-space-lg p-space-md sm:p-space-xl">
    <div v-if="loading" class="flex items-center gap-space-sm rounded-lg border border-outline-variant/40 bg-surface-container-lowest px-space-md py-4 text-body-sm text-secondary">
      <span class="material-symbols-outlined animate-spin text-headline-md text-primary">progress_activity</span>
      Loading customer profile...
    </div>
    <div v-else-if="loadError" class="flex items-center justify-between gap-space-md rounded-lg border border-error/30 bg-error-container px-space-md py-4 text-body-sm text-on-error-container">
      <span>{{ loadError }}</span>
      <button class="rounded bg-surface-container-lowest px-space-md py-2 text-label-lg text-on-surface" type="button" @click="loadCustomer">Retry</button>
    </div>
    <template v-else-if="customer">
      <PageHeader
        :title="customerName"
        :breadcrumbs="[{ label: 'Operations', to: '/dashboard' }, { label: 'Customers', to: '/customers' }, { label: 'Customer Profile' }]"
      >
        <template #actions>
          <button v-if="canManageCustomers" class="motora-secondary-button" type="button" @click="openEditCustomerModal()">
            <span class="material-symbols-outlined text-[18px]">edit</span>Edit Customer
          </button>
        </template>
      </PageHeader>

      <section class="relative overflow-hidden rounded-xl bg-surface-container-lowest p-space-lg shadow-sm sm:p-space-xl">
        <div class="relative z-10 flex flex-col justify-between gap-space-lg lg:flex-row lg:items-center">
          <div class="flex items-start gap-space-md sm:gap-space-lg">
            <div class="flex h-14 w-14 shrink-0 items-center justify-center rounded-xl bg-primary text-headline-lg font-semibold text-on-primary shadow-sm">{{ initials }}</div>
            <div class="min-w-0">
              <div class="flex flex-wrap items-center gap-space-sm">
                <span class="rounded bg-surface-container px-2 py-0.5 font-mono text-label-sm font-semibold text-primary">{{ customerCode }}</span>
                <span class="inline-flex items-center gap-1 rounded bg-tertiary/10 px-2 py-0.5 text-label-sm font-semibold text-tertiary" :class="{ 'bg-surface-container text-secondary': !isActive }">
                  <span class="h-1.5 w-1.5 rounded-full" :class="isActive ? 'bg-tertiary' : 'bg-outline'"></span>
                  {{ isActive ? 'Active' : 'Inactive' }}
                </span>
              </div>
              <div class="mt-space-sm flex flex-wrap gap-x-space-lg gap-y-space-sm text-body-sm text-on-surface-variant">
                <span class="inline-flex items-center gap-1.5"><span class="material-symbols-outlined text-headline-md text-secondary">call</span>{{ field('phone', 'Phone', 'phoneNumber', 'PhoneNumber') }}</span>
                <span class="inline-flex items-center gap-1.5"><span class="material-symbols-outlined text-headline-md text-secondary">mail</span>{{ field('email', 'Email') }}</span>
                <span class="inline-flex items-center gap-1.5"><span class="material-symbols-outlined text-headline-md text-secondary">location_on</span>{{ field('address', 'Address') }}</span>
                <span class="inline-flex items-center gap-1.5"><span class="material-symbols-outlined text-headline-md text-secondary">event</span>Client since {{ formatDate(field('createdAt', 'CreatedAt', 'joinedDate', 'JoinedDate', 'registrationDate', 'RegistrationDate')) }}</span>
              </div>
            </div>
          </div>
          <div class="flex shrink-0 items-center gap-space-md rounded-lg bg-surface-container-low px-space-md py-3">
            <div><span class="block text-label-sm uppercase text-secondary">Assigned Vehicles</span><span class="mt-0.5 block text-headline-sm font-semibold text-on-surface">{{ vehicleCount }} registered</span></div>
            <span class="h-8 w-px bg-surface-container-highest"></span>
            <div><span class="block text-label-sm uppercase text-secondary">Total Work Orders</span><span class="mt-0.5 block text-headline-sm font-semibold text-on-surface">{{ repairOrderTotalCount }} records</span></div>
          </div>
        </div>
      </section>

      <nav class="flex flex-wrap items-center justify-between gap-space-md" aria-label="Customer sections">
        <div class="inline-flex max-w-full flex-wrap gap-1 rounded-lg bg-surface-container-low p-1">
          <button v-for="tab in tabs" :key="tab.id" class="flex items-center gap-space-sm rounded px-space-md py-1.5 text-label-lg transition-colors" :class="activeTab === tab.id ? 'bg-surface-container-lowest font-semibold text-primary shadow-sm' : 'text-secondary hover:bg-surface-container hover:text-on-surface'" type="button" @click="setActiveTab(tab.id)">
            {{ tab.label }}<span v-if="tab.count !== null" class="rounded-full bg-surface-container px-1.5 py-0.5 text-label-sm text-on-surface-variant">{{ tab.count }}</span>
          </button>
        </div>
        <span class="hidden items-center gap-1.5 text-label-sm text-secondary sm:inline-flex"><span class="material-symbols-outlined text-headline-md text-tertiary">check_circle</span>Registry record</span>
      </nav>

      <div v-if="activeTab === 'overview'" class="grid grid-cols-1 gap-space-lg xl:grid-cols-12">
        <aside class="flex flex-col gap-space-lg xl:col-span-4">
          <section class="rounded-xl bg-surface-container-lowest p-space-lg shadow-sm">
            <div class="mb-space-md flex items-center justify-between border-b border-outline-variant/30 pb-space-md">
              <h2 class="flex items-center gap-2 text-headline-sm font-semibold text-on-surface"><span class="material-symbols-outlined text-headline-md text-primary">person_outline</span>Customer Information</h2>
              <span class="text-label-sm uppercase tracking-wide text-secondary">Profile</span>
            </div>
            <dl class="space-y-space-sm">
              <div v-for="item in information" :key="item.label" class="flex flex-col rounded-lg bg-surface-container-low p-space-sm">
                <dt class="text-label-sm uppercase tracking-wide text-secondary">{{ item.label }}</dt>
                <dd class="mt-0.5 wrap-break-word text-body-md font-medium text-on-surface">{{ item.value }}</dd>
              </div>
            </dl>
          </section>
          <section class="flex items-start gap-space-sm rounded-lg bg-surface-container-low p-space-md">
            <span class="material-symbols-outlined mt-0.5 text-headline-md text-primary">chat</span>
            <div><h2 class="text-label-md font-semibold uppercase text-secondary">Service Notes</h2><p class="mt-1 whitespace-pre-line text-body-sm text-on-surface">{{ field('notes', 'Notes', 'serviceNotes', 'ServiceNotes') }}</p></div>
          </section>
        </aside>

        <div class="flex min-w-0 flex-col gap-space-lg xl:col-span-8">
          <section class="space-y-space-md">
            <div class="flex items-center justify-between gap-space-sm">
              <h2 class="flex items-center gap-2 text-headline-sm font-semibold text-on-surface"><span class="material-symbols-outlined text-headline-md text-primary">garage</span>Associated Vehicles <span class="text-secondary">({{ vehicleCount }})</span></h2>
              <button v-if="canManageCustomerVehicles" class="flex h-9 items-center gap-1 rounded bg-primary px-space-md text-label-lg font-medium text-on-primary transition-colors hover:bg-primary-container" type="button" @click="openVehicleModal()"><span class="material-symbols-outlined text-headline-md">add</span>Add Vehicle</button>
            </div>
            <div v-if="vehiclesLoading && !vehicles.length" class="rounded-lg bg-surface-container-low px-space-md py-space-lg text-body-sm text-secondary">Loading vehicles...</div>
            <div v-if="vehiclesLoading && vehicles.length" class="text-body-sm text-secondary" role="status">Updating vehicles...</div>
            <div v-if="vehiclesError" class="flex items-center justify-between gap-space-sm rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container"><span>{{ vehiclesError }}</span><button class="rounded bg-surface-container-lowest px-space-sm py-1 text-label-md" type="button" @click="loadVehicles">Retry</button></div>
            <div v-if="vehicles.length" class="grid grid-cols-1 gap-space-md md:grid-cols-2" :aria-busy="vehiclesLoading">
              <article v-for="(vehicle, index) in vehicles" :key="recordValue(vehicle, ['id', 'Id', 'vehicleId', 'VehicleId', 'plateNumber', 'PlateNumber'], index)" class="flex flex-col justify-between gap-space-md rounded-lg bg-surface-container-lowest p-space-lg shadow-sm">
                <div class="flex items-start justify-between gap-space-sm">
                  <div class="flex items-start gap-space-sm"><span class="material-symbols-outlined rounded bg-surface-container-low p-1.5 text-headline-md text-primary">directions_car</span><div><h3 class="text-headline-sm font-semibold text-on-surface">{{ vehicleName(vehicle) }}</h3><p class="text-body-sm text-secondary">{{ recordValue(vehicle, ['year', 'Year'], 'Year unavailable') }} · {{ vehicleTypeName(vehicle) }}<template v-if="vehicleFuelNames(vehicle).length"> · {{ vehicleFuelNames(vehicle).join(', ') }}</template></p></div></div>
                  <div class="flex shrink-0 items-center gap-1.5">
                    <span class="rounded bg-surface-container px-2 py-1 font-mono text-label-sm font-semibold text-on-surface">{{ recordValue(vehicle, ['plateNumber', 'PlateNumber', 'registrationNumber', 'RegistrationNumber'], 'No plate') }}</span>
                    <button v-if="canManageVehicles" class="flex h-8 w-8 items-center justify-center rounded bg-surface-container text-secondary transition-colors hover:bg-surface-container-high hover:text-on-surface" type="button" :aria-label="`Edit ${vehicleName(vehicle)}`" title="Edit vehicle" @click="openVehicleEditModal(vehicle)"><span class="material-symbols-outlined text-headline-md">edit</span></button>
                  </div>
                </div>
                <div class="grid grid-cols-2 gap-space-sm rounded-lg bg-surface-container-low p-space-sm">
                  <div><span class="block text-label-sm uppercase text-secondary">Mileage</span><span class="text-body-sm font-semibold text-on-surface">{{ formatConfiguredDistance(recordValue(vehicle, ['mileage', 'Mileage', 'odometer', 'Odometer'], null), undefined, 'Not recorded') }}</span></div>
                  <div><span class="block text-label-sm uppercase text-secondary">Fuel Type</span><span class="text-body-sm font-medium text-on-surface">{{ vehicleFuelNames(vehicle).join(', ') || 'Not recorded' }}</span></div>
                </div>
              </article>
            </div>
            <div v-if="!vehiclesLoading && !vehiclesError && !vehicles.length" class="rounded-lg border border-dashed border-outline-variant bg-surface-container-lowest px-space-md py-space-xl text-center text-body-sm text-secondary">No vehicles are associated with this customer yet.</div>
            <div v-if="vehicleTotalCount > 0" class="flex flex-wrap items-center justify-between gap-space-sm border-t border-outline-variant/30 pt-space-sm">
              <span class="text-body-sm text-secondary">Showing {{ vehiclePageStart }} to {{ vehiclePageEnd }} of {{ vehicleTotalCount }} vehicles</span>
              <div class="flex items-center gap-space-sm">
                <label class="flex items-center gap-1.5 text-label-md text-secondary">Rows<select v-model.number="vehiclePageSize" class="h-8 rounded bg-surface-container-low px-2 text-label-md text-on-surface"><option :value="4">4</option><option :value="8">8</option><option :value="12">12</option></select></label>
                <button class="flex h-8 w-8 items-center justify-center rounded bg-surface-container-low text-on-surface disabled:cursor-not-allowed disabled:opacity-50" aria-label="First vehicles page" :disabled="vehiclePage <= 1 || vehiclesLoading" type="button" @click="vehiclePage = 1"><span class="material-symbols-outlined text-headline-sm">first_page</span></button>
                <button class="flex h-8 items-center gap-1 rounded bg-surface-container-low px-space-sm text-label-md text-on-surface disabled:cursor-not-allowed disabled:opacity-50" :disabled="vehiclePage <= 1 || vehiclesLoading" type="button" @click="vehiclePage--"><span class="material-symbols-outlined text-headline-md">chevron_left</span>Previous</button>
                <span class="text-label-sm text-secondary">{{ vehiclePage }} / {{ vehicleTotalPages }}</span>
                <button class="flex h-8 items-center gap-1 rounded bg-surface-container-low px-space-sm text-label-md text-on-surface disabled:cursor-not-allowed disabled:opacity-50" :disabled="vehiclePage >= vehicleTotalPages || vehiclesLoading" type="button" @click="vehiclePage++">Next<span class="material-symbols-outlined text-headline-md">chevron_right</span></button>
                <button class="flex h-8 w-8 items-center justify-center rounded bg-surface-container-low text-on-surface disabled:cursor-not-allowed disabled:opacity-50" aria-label="Last vehicles page" :disabled="vehiclePage >= vehicleTotalPages || vehiclesLoading" type="button" @click="vehiclePage = vehicleTotalPages"><span class="material-symbols-outlined text-headline-sm">last_page</span></button>
              </div>
            </div>
          </section>

          <section class="min-w-0 rounded-xl bg-surface-container-lowest p-space-lg shadow-sm">
            <div class="mb-space-md flex flex-wrap items-center justify-between gap-space-md">
              <div><h2 class="flex items-center gap-2 text-headline-sm font-semibold text-on-surface"><span class="material-symbols-outlined text-headline-md text-primary">history</span>Recent Repair Orders</h2><p class="mt-1 text-body-sm text-secondary">{{ repairOrderTotalCount }} repair orders</p></div>
              <label class="relative block w-full sm:max-w-sm">
                <span class="material-symbols-outlined absolute left-3 top-1/2 -translate-y-1/2 text-secondary">search</span>
                <input v-model="repairSearchQuery" class="h-10 w-full rounded-lg border border-outline-variant/40 bg-surface-container-lowest pl-10 pr-3 text-body-md text-on-surface placeholder:text-secondary focus:border-primary focus:outline-none focus:ring-2 focus:ring-primary/20" type="search" maxlength="100" aria-label="Search customer repair orders" placeholder="Search order, vehicle, or customer..." @input="scheduleRepairOrderSearch" />
              </label>
            </div>
            <div v-if="repairOrdersLoading && !repairOrders.length" class="rounded-lg bg-surface-container-low px-space-md py-space-lg text-body-sm text-secondary" role="status">Loading repair orders...</div>
            <div v-if="repairOrdersError" class="mb-space-sm flex items-center justify-between gap-space-sm rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container"><span>{{ repairOrdersError }}</span><button class="rounded bg-surface-container-lowest px-space-sm py-1 text-label-md" type="button" @click="loadRepairOrders">Retry</button></div>
            <div v-if="repairOrdersLoading && repairOrders.length" class="mb-space-sm text-body-sm text-secondary" role="status">Updating repair orders...</div>
            <ScrollableTable v-if="repairOrders.length" scroll-class="w-full" role="region" aria-label="Recent repair orders; scroll horizontally to see all columns" tabindex="0" :aria-busy="repairOrdersLoading">
              <table class="w-full min-w-[760px] text-left text-body-sm">
                <thead><tr class="bg-surface-container-low text-label-sm uppercase tracking-wide text-secondary"><th class="px-space-sm py-2">Order</th><th class="px-space-sm py-2">Vehicle</th><th class="px-space-sm py-2">Date</th><th class="px-space-sm py-2">Status</th><th class="px-space-sm py-2 text-right">Total</th></tr></thead>
                <tbody><tr v-for="(order, index) in repairOrders" :key="recordValue(order, ['id', 'Id', 'orderNumber', 'OrderNumber'], index)" class="border-t border-outline-variant/20"><td class="px-space-sm py-3 font-mono font-semibold text-primary">{{ recordValue(order, ['orderNumber', 'OrderNumber'], '—') }}</td><td class="px-space-sm py-3">{{ repairOrderVehicle(order) }}</td><td class="px-space-sm py-3 whitespace-nowrap text-secondary">{{ formatDate(recordValue(order, ['createdAt', 'CreatedAt'], '')) }}</td><td class="px-space-sm py-3">{{ repairOrderStatus(order) }}</td><td class="px-space-sm py-3 text-right font-mono">{{ formatRepairOrderTotal(order) }}</td></tr></tbody>
              </table>
            </ScrollableTable>
            <p v-else-if="!repairOrdersLoading && !repairOrdersError" class="rounded-lg bg-surface-container-low px-space-md py-space-lg text-center text-body-sm text-secondary">{{ repairOrderSearchTerm ? 'No repair orders are available for this customer.' : 'Enter a search term to find repair orders.' }}</p>
            <div v-if="repairOrderTotalCount > 0" class="mt-space-md flex flex-wrap items-center justify-between gap-space-sm border-t border-outline-variant/30 pt-space-sm">
              <span class="text-body-sm text-secondary">Showing {{ repairOrderPageStart }} to {{ repairOrderPageEnd }} of {{ repairOrderTotalCount }} orders</span>
              <div class="flex flex-wrap items-center gap-space-sm">
                <label class="flex items-center gap-1.5 text-label-md text-secondary">Rows<select class="h-8 rounded bg-surface-container-low px-2 text-label-md text-on-surface" :value="repairPageSize" @change="changeRepairPageSize($event.target.value)"><option :value="10">10</option><option :value="20">20</option><option :value="50">50</option></select></label>
                <button class="flex h-8 w-8 items-center justify-center rounded bg-surface-container-low text-on-surface disabled:cursor-not-allowed disabled:opacity-50" aria-label="First repair orders page" :disabled="repairPage <= 1 || repairOrdersLoading" type="button" @click="changeRepairPage(1)"><span class="material-symbols-outlined text-headline-sm">first_page</span></button>
                <button class="flex h-8 items-center gap-1 rounded bg-surface-container-low px-space-sm text-label-md text-on-surface disabled:cursor-not-allowed disabled:opacity-50" :disabled="repairPage <= 1 || repairOrdersLoading" type="button" @click="changeRepairPage(repairPage - 1)"><span class="material-symbols-outlined text-headline-md">chevron_left</span>Previous</button>
                <span class="text-label-sm text-secondary">{{ repairPage }} / {{ repairTotalPages }}</span>
                <button class="flex h-8 items-center gap-1 rounded bg-surface-container-low px-space-sm text-label-md text-on-surface disabled:cursor-not-allowed disabled:opacity-50" :disabled="repairPage >= repairTotalPages || repairOrdersLoading" type="button" @click="changeRepairPage(repairPage + 1)">Next<span class="material-symbols-outlined text-headline-md">chevron_right</span></button>
                <button class="flex h-8 w-8 items-center justify-center rounded bg-surface-container-low text-on-surface disabled:cursor-not-allowed disabled:opacity-50" aria-label="Last repair orders page" :disabled="repairPage >= repairTotalPages || repairOrdersLoading" type="button" @click="changeRepairPage(repairTotalPages)"><span class="material-symbols-outlined text-headline-sm">last_page</span></button>
              </div>
            </div>
          </section>
        </div>
      </div>

      <section v-else-if="activeTab === 'vehicles'" class="space-y-space-md">
        <h2 class="text-headline-sm font-semibold text-on-surface">Vehicles ({{ vehicleCount }})</h2>
        <div v-if="vehiclesLoading && !vehicles.length" class="rounded-lg bg-surface-container-lowest px-space-md py-space-lg text-body-sm text-secondary">Loading vehicles...</div>
        <div v-if="vehiclesLoading && vehicles.length" class="text-body-sm text-secondary" role="status">Updating vehicles...</div>
        <div v-if="vehiclesError" class="flex items-center justify-between gap-space-sm rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container"><span>{{ vehiclesError }}</span><button class="rounded bg-surface-container-lowest px-space-sm py-1 text-label-md" type="button" @click="loadVehicles">Retry</button></div>
        <div v-if="vehicles.length" class="grid grid-cols-1 gap-space-md md:grid-cols-2 xl:grid-cols-3" :aria-busy="vehiclesLoading">
          <article v-for="(vehicle, index) in vehicles" :key="recordValue(vehicle, ['id', 'Id', 'vehicleId', 'VehicleId', 'plateNumber', 'PlateNumber'], index)" class="rounded-lg bg-surface-container-lowest p-space-lg shadow-sm">
          <div class="flex items-start justify-between gap-space-sm"><div class="flex items-center gap-space-sm"><span class="material-symbols-outlined rounded bg-surface-container-low p-2 text-headline-md text-primary">directions_car</span><div><h3 class="text-headline-sm font-semibold text-on-surface">{{ vehicleName(vehicle) }}</h3><p class="font-mono text-body-sm text-secondary">{{ recordValue(vehicle, ['plateNumber', 'PlateNumber', 'registrationNumber', 'RegistrationNumber']) }}</p></div></div><button v-if="canManageVehicles" class="flex h-8 w-8 shrink-0 items-center justify-center rounded bg-surface-container text-secondary transition-colors hover:bg-surface-container-high hover:text-on-surface" type="button" :aria-label="`Edit ${vehicleName(vehicle)}`" title="Edit vehicle" @click="openVehicleEditModal(vehicle)"><span class="material-symbols-outlined text-headline-md">edit</span></button></div>
            <dl class="mt-space-md grid grid-cols-2 gap-space-sm text-body-sm"><div><dt class="text-label-sm uppercase text-secondary">Year</dt><dd>{{ recordValue(vehicle, ['year', 'Year']) }}</dd></div><div><dt class="text-label-sm uppercase text-secondary">Vehicle Type</dt><dd>{{ vehicleTypeName(vehicle) }}</dd></div><div><dt class="text-label-sm uppercase text-secondary">Fuel</dt><dd>{{ vehicleFuelNames(vehicle).join(', ') || 'Not recorded' }}</dd></div><div><dt class="text-label-sm uppercase text-secondary">Mileage</dt><dd>{{ formatConfiguredDistance(recordValue(vehicle, ['mileage', 'Mileage', 'odometer', 'Odometer'], null), undefined, 'Not recorded') }}</dd></div></dl>
          </article>
        </div>
        <div v-if="!vehiclesLoading && !vehiclesError && !vehicles.length" class="rounded-lg border border-dashed border-outline-variant bg-surface-container-lowest px-space-md py-space-2xl text-center text-body-sm text-secondary">No vehicles are associated with this customer yet.</div>
        <div v-if="vehicleTotalCount > 0" class="flex flex-wrap items-center justify-between gap-space-sm border-t border-outline-variant/30 pt-space-sm">
          <span class="text-body-sm text-secondary">Showing {{ vehiclePageStart }} to {{ vehiclePageEnd }} of {{ vehicleTotalCount }} vehicles</span>
          <div class="flex items-center gap-space-sm">
            <label class="flex items-center gap-1.5 text-label-md text-secondary">Rows<select v-model.number="vehiclePageSize" class="h-8 rounded bg-surface-container-low px-2 text-label-md text-on-surface"><option :value="4">4</option><option :value="8">8</option><option :value="12">12</option></select></label>
            <button class="flex h-8 w-8 items-center justify-center rounded bg-surface-container-low text-on-surface disabled:cursor-not-allowed disabled:opacity-50" aria-label="First vehicles page" :disabled="vehiclePage <= 1 || vehiclesLoading" type="button" @click="vehiclePage = 1"><span class="material-symbols-outlined text-headline-sm">first_page</span></button>
            <button class="flex h-8 items-center gap-1 rounded bg-surface-container-low px-space-sm text-label-md text-on-surface disabled:cursor-not-allowed disabled:opacity-50" :disabled="vehiclePage <= 1 || vehiclesLoading" type="button" @click="vehiclePage--"><span class="material-symbols-outlined text-headline-md">chevron_left</span>Previous</button>
            <span class="text-label-sm text-secondary">{{ vehiclePage }} / {{ vehicleTotalPages }}</span>
            <button class="flex h-8 items-center gap-1 rounded bg-surface-container-low px-space-sm text-label-md text-on-surface disabled:cursor-not-allowed disabled:opacity-50" :disabled="vehiclePage >= vehicleTotalPages || vehiclesLoading" type="button" @click="vehiclePage++">Next<span class="material-symbols-outlined text-headline-md">chevron_right</span></button>
            <button class="flex h-8 w-8 items-center justify-center rounded bg-surface-container-low text-on-surface disabled:cursor-not-allowed disabled:opacity-50" aria-label="Last vehicles page" :disabled="vehiclePage >= vehicleTotalPages || vehiclesLoading" type="button" @click="vehiclePage = vehicleTotalPages"><span class="material-symbols-outlined text-headline-sm">last_page</span></button>
          </div>
        </div>
      </section>

      <section v-else-if="activeTab === 'repairs'" class="min-w-0 rounded-xl bg-surface-container-lowest p-space-lg shadow-sm">
        <div class="mb-space-md flex flex-wrap items-center justify-between gap-space-md">
          <div><h2 class="text-headline-sm font-semibold text-on-surface">Repair History</h2><p class="mt-1 text-body-sm text-secondary">{{ repairOrderTotalCount }} repair orders</p></div>
          <label class="relative block w-full sm:max-w-sm">
            <span class="material-symbols-outlined absolute left-3 top-1/2 -translate-y-1/2 text-secondary">search</span>
            <input v-model="repairSearchQuery" class="h-10 w-full rounded-lg border border-outline-variant/40 bg-surface-container-lowest pl-10 pr-3 text-body-md text-on-surface placeholder:text-secondary focus:border-primary focus:outline-none focus:ring-2 focus:ring-primary/20" type="search" maxlength="100" placeholder="Search order, vehicle, or customer..." @input="scheduleRepairOrderSearch" />
          </label>
        </div>
        <div class="mb-space-md flex flex-wrap items-center gap-space-sm">
          <label class="relative">
            <span class="sr-only">Filter repair orders by status</span>
            <select v-model="repairStatusFilter" class="h-9 min-w-40 appearance-none rounded-lg bg-surface-container-low py-0 pl-space-sm pr-8 text-label-lg text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20" aria-label="Filter repair orders by status" @change="scheduleRepairOrderSearch">
              <option value="">All statuses</option>
              <option v-for="status in repairStatusOptions" :key="status.value" :value="status.value">{{ status.label }}</option>
            </select>
            <span class="material-symbols-outlined pointer-events-none absolute right-2 top-1/2 -translate-y-1/2 text-headline-md text-secondary">unfold_more</span>
          </label>
          <label class="flex h-9 items-center gap-1.5 rounded-lg bg-surface-container-low px-space-sm text-label-sm text-secondary">
            <span class="material-symbols-outlined text-headline-sm">calendar_today</span>
            <span>From</span>
            <input v-model="repairStartDate" class="w-32 bg-transparent text-label-sm text-on-surface focus:outline-none" type="date" aria-label="Repair orders from date" :aria-invalid="Boolean(repairDateRangeError)" @change="scheduleRepairOrderSearch" />
          </label>
          <label class="flex h-9 items-center gap-1.5 rounded-lg bg-surface-container-low px-space-sm text-label-sm text-secondary">
            <span>To</span>
            <input v-model="repairEndDate" class="w-32 bg-transparent text-label-sm text-on-surface focus:outline-none" type="date" aria-label="Repair orders through date" :aria-invalid="Boolean(repairDateRangeError)" @change="scheduleRepairOrderSearch" />
          </label>
          <button class="flex h-9 items-center gap-1 rounded-lg bg-surface-container-low px-space-sm text-label-lg text-on-surface-variant transition-colors hover:bg-surface-container-high hover:text-on-surface" title="Clear repair order filters" type="button" @click="clearRepairFilters">
            <span class="material-symbols-outlined text-headline-sm">restart_alt</span>Clear filters
          </button>
        </div>
        <div v-if="repairOrdersLoading && !repairOrders.length" class="rounded-lg bg-surface-container-low px-space-md py-space-lg text-body-sm text-secondary" role="status">Loading repair orders...</div>
        <div v-if="repairOrdersLoading && repairOrders.length" class="mb-space-sm text-body-sm text-secondary" role="status">Updating repair orders...</div>
        <div v-if="repairOrdersError" class="mb-space-sm flex items-center justify-between gap-space-sm rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container"><span>{{ repairOrdersError }}</span><button v-if="!repairDateRangeError" class="rounded bg-surface-container-lowest px-space-sm py-1 text-label-md" type="button" @click="loadRepairOrders">Retry</button></div>
        <ScrollableTable v-if="repairOrders.length" role="region" aria-label="Repair history; scroll horizontally to see all columns" tabindex="0" :aria-busy="repairOrdersLoading">
          <table class="w-full min-w-[760px] text-left text-body-sm"><thead><tr class="bg-surface-container-low text-label-sm uppercase tracking-wide text-secondary"><th class="px-space-sm py-2">Order</th><th class="px-space-sm py-2">Vehicle</th><th class="px-space-sm py-2">Date</th><th class="px-space-sm py-2">Status</th><th class="px-space-sm py-2 text-right">Total</th></tr></thead><tbody><tr v-for="(order, index) in repairOrders" :key="recordValue(order, ['id', 'Id', 'orderNumber', 'OrderNumber'], index)" class="border-t border-outline-variant/20"><td class="px-space-sm py-3 font-mono font-semibold text-primary">{{ recordValue(order, ['orderNumber', 'OrderNumber'], '—') }}</td><td class="px-space-sm py-3">{{ repairOrderVehicle(order) }}</td><td class="px-space-sm py-3 text-secondary">{{ formatDate(recordValue(order, ['createdAt', 'CreatedAt'], '')) }}</td><td class="px-space-sm py-3">{{ repairOrderStatus(order) }}</td><td class="px-space-sm py-3 text-right font-mono">{{ formatRepairOrderTotal(order) }}</td></tr></tbody></table>
        </ScrollableTable>
        <p v-else-if="!repairOrdersLoading && !repairOrdersError" class="rounded-lg bg-surface-container-low px-space-md py-space-lg text-center text-body-sm text-secondary">{{ repairSearchQuery.trim() ? 'No repair orders match that search.' : repairOrderSearchTerm ? 'No repair orders are available for this customer.' : 'Enter a search term to find repair orders.' }}</p>
        <div v-if="repairOrderTotalCount > 0" class="mt-space-md flex flex-wrap items-center justify-between gap-space-sm border-t border-outline-variant/30 pt-space-sm">
          <span class="text-body-sm text-secondary">Showing {{ repairOrderPageStart }} to {{ repairOrderPageEnd }} of {{ repairOrderTotalCount }} orders</span>
          <div class="flex flex-wrap items-center gap-space-sm">
            <label class="flex items-center gap-1.5 text-label-md text-secondary">Rows<select class="h-8 rounded bg-surface-container-low px-2 text-label-md text-on-surface" :value="repairPageSize" @change="changeRepairPageSize($event.target.value)"><option :value="10">10</option><option :value="20">20</option><option :value="50">50</option></select></label>
            <button class="flex h-8 w-8 items-center justify-center rounded bg-surface-container-low text-on-surface disabled:cursor-not-allowed disabled:opacity-50" aria-label="First repair orders page" :disabled="repairPage <= 1 || repairOrdersLoading" type="button" @click="changeRepairPage(1)"><span class="material-symbols-outlined text-headline-sm">first_page</span></button>
            <button class="flex h-8 items-center gap-1 rounded bg-surface-container-low px-space-sm text-label-md text-on-surface disabled:cursor-not-allowed disabled:opacity-50" :disabled="repairPage <= 1 || repairOrdersLoading" type="button" @click="changeRepairPage(repairPage - 1)"><span class="material-symbols-outlined text-headline-md">chevron_left</span>Previous</button>
            <span class="text-label-sm text-secondary">{{ repairPage }} / {{ repairTotalPages }}</span>
            <button class="flex h-8 items-center gap-1 rounded bg-surface-container-low px-space-sm text-label-md text-on-surface disabled:cursor-not-allowed disabled:opacity-50" :disabled="repairPage >= repairTotalPages || repairOrdersLoading" type="button" @click="changeRepairPage(repairPage + 1)">Next<span class="material-symbols-outlined text-headline-md">chevron_right</span></button>
            <button class="flex h-8 w-8 items-center justify-center rounded bg-surface-container-low text-on-surface disabled:cursor-not-allowed disabled:opacity-50" aria-label="Last repair orders page" :disabled="repairPage >= repairTotalPages || repairOrdersLoading" type="button" @click="changeRepairPage(repairTotalPages)"><span class="material-symbols-outlined text-headline-sm">last_page</span></button>
          </div>
        </div>
      </section>

      <section v-else-if="activeTab === 'payments' && canViewPayments" class="min-w-0 rounded-xl bg-surface-container-lowest p-space-lg shadow-sm">
        <div class="mb-space-md flex flex-wrap items-center justify-between gap-space-md">
          <div>
            <h2 class="flex items-center gap-2 text-headline-sm font-semibold text-on-surface"><span class="material-symbols-outlined text-headline-md text-primary">payments</span>Payment History</h2>
            <p class="mt-1 text-body-sm text-secondary">{{ customerPaymentTotalCount }} payments</p>
          </div>
        </div>
        <div v-if="customerPaymentsLoading && !customerPayments.length" class="rounded-lg bg-surface-container-low px-space-md py-space-lg text-body-sm text-secondary" role="status">Loading payments...</div>
        <div v-if="customerPaymentsError" class="mb-space-sm flex items-center justify-between gap-space-sm rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
          <span>{{ customerPaymentsError }}</span>
          <button class="rounded bg-surface-container-lowest px-space-sm py-1 text-label-md" type="button" @click="loadCustomerPayments">Retry</button>
        </div>
        <div v-if="customerPaymentsLoading && customerPayments.length" class="mb-space-sm text-body-sm text-secondary" role="status">Updating payments...</div>
        <ScrollableTable v-if="customerPayments.length" role="region" aria-label="Customer payments; scroll horizontally to see all columns" tabindex="0" :aria-busy="customerPaymentsLoading">
          <table class="w-full min-w-[760px] text-left text-body-sm">
            <thead><tr class="bg-surface-container-low text-label-sm uppercase tracking-wide text-secondary"><th class="px-space-sm py-2">Date</th><th class="px-space-sm py-2">Invoice</th><th class="px-space-sm py-2">Repair Order</th><th class="px-space-sm py-2">Payment Method</th><th class="px-space-sm py-2 text-right">Amount</th></tr></thead>
            <tbody><tr v-for="(payment, index) in customerPayments" :key="recordValue(payment, ['id', 'Id', 'paymentId', 'PaymentId'], index)" class="border-t border-outline-variant/20"><td class="whitespace-nowrap px-space-sm py-3 text-secondary">{{ formatDate(recordValue(payment, ['paymentDate', 'PaymentDate', 'paidAt', 'PaidAt', 'createdAt', 'CreatedAt'], '')) }}</td><td class="px-space-sm py-3 font-mono font-semibold text-primary">{{ customerPaymentInvoice(payment) }}</td><td class="px-space-sm py-3 font-mono">{{ customerPaymentRepairOrder(payment) }}</td><td class="px-space-sm py-3">{{ customerPaymentMethod(payment) }}</td><td class="whitespace-nowrap px-space-sm py-3 text-right font-mono">{{ formatCustomerPaymentAmount(payment) }}</td></tr></tbody>
          </table>
        </ScrollableTable>
        <p v-else-if="!customerPaymentsLoading && !customerPaymentsError" class="rounded-lg bg-surface-container-low px-space-md py-space-lg text-center text-body-sm text-secondary">No payments have been recorded for this customer.</p>
        <div v-if="customerPaymentTotalCount > 0" class="mt-space-md flex flex-wrap items-center justify-between gap-space-sm border-t border-outline-variant/30 pt-space-sm">
          <span class="text-body-sm text-secondary">Showing {{ customerPaymentPageStart }} to {{ customerPaymentPageEnd }} of {{ customerPaymentTotalCount }} payments</span>
          <div class="flex flex-wrap items-center gap-space-sm">
            <label class="flex items-center gap-1.5 text-label-md text-secondary">Rows<select class="h-8 rounded bg-surface-container-low px-2 text-label-md text-on-surface" :value="customerPaymentPageSize" @change="changeCustomerPaymentPageSize($event.target.value)"><option :value="10">10</option><option :value="20">20</option><option :value="50">50</option></select></label>
            <button class="flex h-8 w-8 items-center justify-center rounded bg-surface-container-low text-on-surface disabled:cursor-not-allowed disabled:opacity-50" aria-label="First payments page" :disabled="customerPaymentPage <= 1 || customerPaymentsLoading" type="button" @click="changeCustomerPaymentPage(1)"><span class="material-symbols-outlined text-headline-sm">first_page</span></button>
            <button class="flex h-8 items-center gap-1 rounded bg-surface-container-low px-space-sm text-label-md text-on-surface disabled:cursor-not-allowed disabled:opacity-50" :disabled="customerPaymentPage <= 1 || customerPaymentsLoading" type="button" @click="changeCustomerPaymentPage(customerPaymentPage - 1)"><span class="material-symbols-outlined text-headline-md">chevron_left</span>Previous</button>
            <span class="text-label-sm text-secondary">{{ customerPaymentPage }} / {{ customerPaymentTotalPages }}</span>
            <button class="flex h-8 items-center gap-1 rounded bg-surface-container-low px-space-sm text-label-md text-on-surface disabled:cursor-not-allowed disabled:opacity-50" :disabled="customerPaymentPage >= customerPaymentTotalPages || customerPaymentsLoading" type="button" @click="changeCustomerPaymentPage(customerPaymentPage + 1)">Next<span class="material-symbols-outlined text-headline-md">chevron_right</span></button>
            <button class="flex h-8 w-8 items-center justify-center rounded bg-surface-container-low text-on-surface disabled:cursor-not-allowed disabled:opacity-50" aria-label="Last payments page" :disabled="customerPaymentPage >= customerPaymentTotalPages || customerPaymentsLoading" type="button" @click="changeCustomerPaymentPage(customerPaymentTotalPages)"><span class="material-symbols-outlined text-headline-sm">last_page</span></button>
          </div>
        </div>
      </section>
    </template>

    <Transition name="customer-panel">
      <div v-if="isEditCustomerModalOpen && canManageCustomers" class="fixed inset-0 z-60 flex justify-end" role="dialog" aria-modal="true" aria-labelledby="edit-customer-title">
        <button class="absolute inset-0 bg-inverse-surface/30 backdrop-blur-sm" aria-label="Close customer editor" type="button" @click="closeEditCustomerModal()"></button>
        <form class="customer-panel-body relative z-10 flex h-full w-full max-w-lg flex-col bg-surface-container-lowest shadow-2xl" @submit.prevent="saveCustomerChanges()">
          <div class="flex items-start justify-between gap-4 bg-surface-container-low p-space-xl">
            <div>
              <div class="mb-1 flex items-center gap-2">
                <span class="material-symbols-outlined text-headline-md text-primary">edit</span>
                <h2 id="edit-customer-title" class="text-headline-lg font-semibold tracking-tight text-on-surface">Edit Customer</h2>
              </div>
              <p class="text-body-sm text-secondary">Update the customer profile and contact details.</p>
            </div>
            <button class="flex h-8 w-8 items-center justify-center rounded-lg bg-surface-container-lowest text-secondary hover:bg-surface-container" type="button" aria-label="Close customer editor" @click="closeEditCustomerModal()">
              <span class="material-symbols-outlined text-headline-md">close</span>
            </button>
          </div>

          <div class="flex-1 space-y-space-lg overflow-y-auto p-space-xl">
            <fieldset class="space-y-space-md">
              <legend class="mb-3 text-label-md uppercase tracking-wider text-secondary">Identity &amp; Contact</legend>
              <div class="grid grid-cols-2 gap-space-md">
                <label class="text-label-sm font-semibold text-on-surface">First name <span class="text-error">*</span>
                  <input v-model="editCustomerForm.firstName" required class="mt-1.5 h-9 w-full rounded-lg bg-surface-container-low px-3 text-body-sm font-normal focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" placeholder="e.g. Ahmed" type="text" />
                </label>
                <label class="text-label-sm font-semibold text-on-surface">Last name <span class="text-error">*</span>
                  <input v-model="editCustomerForm.lastName" required class="mt-1.5 h-9 w-full rounded-lg bg-surface-container-low px-3 text-body-sm font-normal focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" placeholder="e.g. Rahman" type="text" />
                </label>
              </div>

              <div class="grid grid-cols-2 gap-space-md">
                <label class="text-label-sm font-semibold text-on-surface">Primary phone
                  <input v-model="editCustomerForm.primaryPhone" class="mt-1.5 h-9 w-full rounded-lg bg-surface-container-low px-3 text-body-sm font-normal focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" placeholder="e.g. +966 55 123 4567" type="text" />
                </label>
                <label class="text-label-sm font-semibold text-on-surface">Secondary phone
                  <input v-model="editCustomerForm.secondaryPhone" class="mt-1.5 h-9 w-full rounded-lg bg-surface-container-low px-3 text-body-sm font-normal focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" placeholder="Optional" type="text" />
                </label>
              </div>

              <label class="block text-label-sm font-semibold text-on-surface">Email
                <input v-model="editCustomerForm.email" class="mt-1.5 h-9 w-full rounded-lg bg-surface-container-low px-3 text-body-sm font-normal focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" placeholder="e.g. ahmed@email.com" type="email" />
              </label>

              <div class="grid grid-cols-2 gap-space-md">
                <label class="text-label-sm font-semibold text-on-surface">Customer status
                  <select v-model="editCustomerForm.status" class="mt-1.5 h-9 w-full rounded-lg bg-surface-container-low px-3 text-body-sm font-normal focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20">
                    <option value="active">Active</option>
                    <option value="inactive">Inactive</option>
                  </select>
                </label>
                <label class="text-label-sm font-semibold text-on-surface">Customer Code
                  <input :value="customerCode" class="mt-1.5 h-9 w-full rounded-lg bg-surface-container-low px-3 text-body-sm font-normal text-secondary focus:outline-none" readonly type="text" />
                </label>
              </div>

              <label class="block text-label-sm font-semibold text-on-surface">Address
                <textarea v-model="editCustomerForm.address" class="mt-1.5 min-h-24 w-full rounded-lg bg-surface-container-low px-3 py-2 text-body-sm font-normal focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" placeholder="Customer physical address"></textarea>
              </label>

              <label class="block text-label-sm font-semibold text-on-surface">Service notes
                <textarea v-model="editCustomerForm.notes" class="mt-1.5 min-h-24 w-full rounded-lg bg-surface-container-low px-3 py-2 text-body-sm font-normal focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" placeholder="Any service details or workshop notes"></textarea>
              </label>
            </fieldset>
          </div>

          <div class="flex items-center justify-end gap-space-sm border-t border-outline-variant/30 bg-surface-container-low px-space-xl py-space-lg">
            <button class="h-9 rounded bg-surface-container-lowest px-space-md text-label-lg font-medium text-on-surface transition-colors hover:bg-surface-container" type="button" @click="closeEditCustomerModal()">Cancel</button>
            <button class="flex h-9 items-center gap-1.5 rounded bg-primary px-space-md text-label-lg font-semibold text-on-primary shadow-sm transition-colors hover:bg-primary-container disabled:cursor-not-allowed disabled:opacity-70" :disabled="isSavingCustomerChanges" type="submit">
              <span v-if="!isSavingCustomerChanges" class="material-symbols-outlined text-headline-md">check</span>
              <span v-else class="material-symbols-outlined animate-spin text-headline-md">progress_activity</span>
              {{ isSavingCustomerChanges ? 'Saving...' : 'Save Changes' }}
            </button>
          </div>
        </form>
      </div>
    </Transition>

    <div v-if="isVehicleModalOpen && canManageCustomerVehicles" class="fixed inset-0 z-50 flex items-center justify-center bg-inverse-surface/40 p-4 backdrop-blur-sm" @click.self="closeVehicleModal()">
      <div class="flex max-h-[90vh] w-full max-w-2xl flex-col overflow-hidden rounded-xl bg-surface-container-lowest shadow-xl" @click.stop>
        <div class="flex items-center justify-between gap-space-md bg-surface-container-low px-space-xl py-space-lg">
          <div class="flex items-center gap-space-sm">
            <div class="flex h-10 w-10 items-center justify-center rounded-lg bg-primary/10 text-primary"><span class="material-symbols-outlined text-headline-lg">directions_car</span></div>
            <div>
              <h3 class="text-headline-md font-semibold text-on-surface">Add Vehicle to {{ customerName }}</h3>
              <p class="text-body-sm text-secondary">Search shop registry or register a brand-new vehicle profile.</p>
            </div>
          </div>
          <button class="rounded-lg p-1.5 text-secondary transition-colors hover:bg-surface-container hover:text-on-surface" type="button" @click="closeVehicleModal()"><span class="material-symbols-outlined text-headline-lg">close</span></button>
        </div>

        <div class="flex-1 space-y-space-lg overflow-y-auto p-space-xl">
          <div class="rounded-xl bg-surface-container-low p-space-lg">
            <div class="mb-space-sm flex items-center justify-between gap-space-sm">
              <div class="flex items-center gap-space-sm">
                <span class="flex h-5 w-5 items-center justify-center rounded-full bg-primary text-label-sm font-bold text-on-primary">1</span>
                <h4 class="text-headline-sm font-semibold text-on-surface">Search Existing Vehicle Registry</h4>
              </div>
              <span class="rounded bg-primary/10 px-2 py-0.5 text-label-sm font-semibold uppercase tracking-wide text-primary">Recommended</span>
            </div>
            <p class="mb-space-md text-body-sm text-secondary">Quickly find cars previously serviced or registered under another family or fleet account.</p>
            <div class="relative">
              <span class="material-symbols-outlined absolute left-3 top-1/2 -translate-y-1/2 text-primary">search</span>
              <input v-model="vehicleSearchQuery" class="h-10 w-full rounded-lg border border-outline-variant/40 bg-surface-container-lowest pl-9 pr-24 text-body-md text-on-surface placeholder:text-secondary focus:outline-none focus:border-primary" placeholder="Search by plate number, make, or model..." type="text" />
              <button class="absolute right-2 top-1/2 -translate-y-1/2 rounded bg-surface-container px-2.5 py-1 text-label-sm font-semibold text-on-surface transition-colors hover:bg-surface-container-high" type="button">Filter</button>
            </div>

            <div v-if="vehicleSearchLoading" class="mt-space-md rounded-lg bg-surface-container-lowest p-space-md text-body-sm text-secondary">Searching vehicle registry...</div>
            <div v-else-if="vehicleRegistryMatches.length" class="mt-space-md">
              <div class="max-h-72 space-y-space-md overflow-y-auto pr-1">
                <div v-for="vehicle in vehicleRegistryMatches" :key="vehicle.id" class="flex flex-col justify-between gap-space-md rounded-lg bg-surface-container-lowest p-space-md shadow-sm sm:flex-row sm:items-center">
                  <div class="flex items-start gap-space-sm">
                    <div class="mt-0.5 flex h-8 w-8 items-center justify-center rounded bg-primary/10 text-primary"><span class="material-symbols-outlined text-headline-md">check_circle</span></div>
                    <div>
                      <div class="flex flex-wrap items-center gap-2">
                        <span class="text-headline-sm font-semibold text-on-surface">{{ vehicleDisplayName(vehicle) }}</span>
                        <span class="text-body-sm text-secondary">· {{ vehicle.year }} · {{ vehicle.vehicleType }} · {{ vehicle.fuelType }}</span>
                      </div>
                      <div class="mt-1 flex flex-wrap items-center gap-3 font-mono text-body-sm">
                        <span class="rounded bg-surface-container px-1.5 py-0.5 font-semibold text-on-surface">Plate: {{ vehicle.plateNumber }}</span>
                      </div>
                    </div>
                  </div>
                  <button class="flex h-9 items-center justify-center gap-1.5 rounded bg-primary px-space-md text-label-lg font-semibold text-on-primary shadow-sm transition-colors hover:bg-primary-container" type="button" @click="askAssociateVehicle(vehicle)"><span class="material-symbols-outlined text-headline-md">link</span>Select Vehicle &amp; Associate</button>
                </div>
              </div>
            </div>
            <div v-else-if="vehicleSearchQuery.trim() && !vehicleSearchLoading" class="mt-space-md rounded-lg border border-dashed border-outline-variant bg-surface-container-lowest p-space-md text-body-sm text-secondary">No vehicles matched your search.</div>
          </div>

          <div class="relative flex items-center py-1">
            <div class="h-px flex-1 bg-surface-container"></div>
            <span class="mx-4 rounded bg-surface-container-lowest px-2 py-0.5 text-label-sm font-semibold text-secondary">Or register a new vehicle</span>
            <div class="h-px flex-1 bg-surface-container"></div>
          </div>

          <form class="rounded-xl bg-surface-container-lowest" @submit.prevent="submitNewVehicle()">
            <div class="mb-space-md flex items-center justify-between">
              <div class="flex items-center gap-space-sm">
                <span class="flex h-5 w-5 items-center justify-center rounded-full bg-secondary text-label-sm font-bold text-on-secondary">2</span>
                <h4 class="text-headline-sm font-semibold text-on-surface">Register New Vehicle</h4>
              </div>
              <span class="text-label-sm text-secondary">Manual shop entry</span>
            </div>

            <div class="space-y-space-md">
              <div v-if="vehicleFormOptionsLoading" class="text-body-sm text-secondary" role="status">Loading vehicle options...</div>
              <div v-if="vehicleFormOptionsError" class="flex items-center justify-between gap-space-sm rounded bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container">
                <span>{{ vehicleFormOptionsError }}</span>
                <button class="rounded bg-surface-container-lowest px-space-sm py-1 text-label-md" type="button" @click="loadVehicleFormOptions">Retry</button>
              </div>
              <div class="grid grid-cols-1 gap-space-md sm:grid-cols-2">
                <label class="flex flex-col gap-1">
                  <span class="text-label-sm font-semibold uppercase tracking-wide text-secondary">Make / Brand *</span>
                  <select v-model="newVehicle.companyId" class="h-9 rounded bg-surface-container-low px-3 text-body-sm text-on-surface focus:outline-none" required :disabled="vehicleFormOptionsLoading || !vehicleCompanies.length">
                    <option disabled value="">Select a company</option>
                    <option v-for="company in vehicleCompanies" :key="vehicleRecordId(company, 'company')" :value="vehicleRecordId(company, 'company')">{{ vehicleCompanyName(company) }}</option>
                  </select>
                </label>
                <label class="flex flex-col gap-1">
                  <span class="text-label-sm font-semibold uppercase tracking-wide text-secondary">Model *</span>
                  <select v-model="newVehicle.modelId" class="h-9 rounded bg-surface-container-low px-3 text-body-sm text-on-surface focus:outline-none" required :disabled="vehicleFormOptionsLoading || !newVehicle.companyId || !availableVehicleModels.length">
                    <option disabled value="">Select a model</option>
                    <option v-for="model in availableVehicleModels" :key="vehicleRecordId(model, 'model')" :value="vehicleRecordId(model, 'model')">{{ vehicleModelName(model) }}</option>
                  </select>
                </label>
              </div>

              <div class="grid grid-cols-1 gap-space-md sm:grid-cols-3">
                <label class="flex flex-col gap-1">
                  <span class="text-label-sm font-semibold uppercase tracking-wide text-secondary">Plate Number *</span>
                  <input v-model="newVehicle.plateNumber" class="h-9 rounded bg-surface-container-low px-3 font-mono text-body-sm text-on-surface focus:outline-none" placeholder="e.g. 345678-116-16" required type="text" />
                </label>
                <label class="flex flex-col gap-1">
                  <span class="text-label-sm font-semibold uppercase tracking-wide text-secondary">Year *</span>
                  <input v-model.number="newVehicle.year" class="h-9 rounded bg-surface-container-low px-3 font-mono text-body-sm text-on-surface focus:outline-none" placeholder="2022" min="1" max="32767" step="1" required type="number" />
                </label>
                <label class="flex flex-col gap-1">
                  <span class="text-label-sm font-semibold uppercase tracking-wide text-secondary">Mileage ({{ generalSettings.distanceUnit }}) *</span>
                  <input v-model.number="newVehicle.mileage" class="h-9 rounded bg-surface-container-low px-3 font-mono text-body-sm text-on-surface focus:outline-none" placeholder="35000" min="0" step="1" required type="number" />
                </label>
              </div>

              <div class="flex flex-col gap-1.5">
                <span class="text-label-sm font-semibold uppercase tracking-wide text-secondary">Fuel Type</span>
                <div class="grid grid-cols-2 gap-2 sm:grid-cols-4">
                  <label v-for="fuel in fuelTypes" :key="vehicleRecordId(fuel, 'fuel')" class="flex cursor-pointer items-center justify-center gap-1.5 rounded bg-surface-container-low p-2 text-label-md font-medium text-on-surface transition-colors hover:bg-surface-container">
                    <input v-model="newVehicle.fuelTypeIds" :value="vehicleRecordId(fuel, 'fuel')" class="text-primary focus:ring-0" type="checkbox" />
                    <span>{{ vehicleFuelName(fuel) }}</span>
                  </label>
                </div>
                <p class="text-label-sm text-secondary">Select all fuel types supported by this vehicle.</p>
              </div>

              <div class="flex items-center justify-end gap-space-sm pt-space-md">
                <button class="h-9 rounded bg-surface-container-low px-space-md text-label-lg font-medium text-on-surface transition-colors hover:bg-surface-container" type="button" @click="closeVehicleModal()">Cancel</button>
                <button class="flex h-9 items-center gap-1.5 rounded bg-primary px-space-md text-label-lg font-semibold text-on-primary shadow-sm transition-colors hover:bg-primary-container disabled:cursor-not-allowed disabled:opacity-50" type="submit" :disabled="isCreatingVehicle || vehicleFormOptionsLoading || Boolean(vehicleFormOptionsError) || !vehicleCompanies.length || !vehicleModels.length || !fuelTypes.length"><span class="material-symbols-outlined text-headline-md">{{ isCreatingVehicle ? 'progress_activity' : 'check' }}</span>{{ isCreatingVehicle ? 'Creating...' : 'Create & Add Vehicle' }}</button>
              </div>
            </div>
          </form>
        </div>
      </div>
    </div>

    <div v-if="isVehicleConfirmModalOpen && canManageCustomerVehicles" class="fixed inset-0 z-[60] flex items-center justify-center bg-inverse-surface/40 p-4 backdrop-blur-sm" @click.self="cancelVehicleAssociation()">
      <div class="w-full max-w-md rounded-xl bg-surface-container-lowest p-space-xl shadow-xl" @click.stop>
        <div class="mb-space-lg flex items-center gap-space-sm">
          <div class="flex h-12 w-12 items-center justify-center rounded-lg bg-primary/10 text-primary"><span class="material-symbols-outlined text-headline-lg">help</span></div>
          <div>
            <h3 class="text-headline-md font-semibold text-on-surface">Confirm Association</h3>
            <p class="text-body-sm text-secondary">This will link the selected vehicle to this customer.</p>
          </div>
        </div>

        <div class="mb-space-lg rounded-lg bg-surface-container-low p-space-md">
          <p class="text-body-md text-on-surface">Attach <span class="font-semibold text-primary">{{ selectedVehicleForAssociation ? vehicleDisplayName(selectedVehicleForAssociation) : 'the selected vehicle' }}</span> to <span class="font-semibold text-primary">{{ customerName }}</span>?</p>
        </div>

        <div class="flex justify-end gap-space-sm">
          <button class="rounded-lg border border-outline-variant bg-surface-container-low px-space-md py-2 text-label-lg font-semibold text-on-surface transition-colors hover:bg-surface-container" type="button" @click="cancelVehicleAssociation()">Cancel</button>
          <button class="rounded-lg bg-primary px-space-md py-2 text-label-lg font-semibold text-on-primary transition-colors hover:bg-primary-container" type="button" @click="associateVehicle()">Yes, associate</button>
        </div>
      </div>
    </div>

    <div v-if="isVehicleEditModalOpen && canManageVehicles" class="fixed inset-0 z-70 flex items-center justify-center bg-inverse-surface/40 p-4 backdrop-blur-sm" role="dialog" aria-modal="true" aria-labelledby="edit-vehicle-title" @click.self="closeVehicleEditModal()">
      <form class="flex max-h-[90vh] w-full max-w-xl flex-col overflow-hidden rounded-xl bg-surface-container-lowest shadow-xl" @submit.prevent="saveVehicleEdits()" @click.stop>
        <div class="flex items-center justify-between gap-space-md bg-surface-container-low px-space-xl py-space-lg">
          <div class="flex items-center gap-space-sm">
            <span class="material-symbols-outlined flex h-10 w-10 items-center justify-center rounded-lg bg-primary/10 text-headline-lg text-primary">edit</span>
            <div><h3 id="edit-vehicle-title" class="text-headline-md font-semibold text-on-surface">Edit Vehicle</h3><p class="text-body-sm text-secondary">Update the vehicle details for {{ customerName }}.</p></div>
          </div>
          <button class="rounded-lg p-1.5 text-secondary transition-colors hover:bg-surface-container hover:text-on-surface" type="button" aria-label="Close vehicle editor" @click="closeVehicleEditModal()"><span class="material-symbols-outlined text-headline-lg">close</span></button>
        </div>

        <div class="flex-1 space-y-space-md overflow-y-auto p-space-xl">
          <div v-if="vehicleFormOptionsLoading" class="text-body-sm text-secondary" role="status">Loading vehicle options...</div>
          <div v-if="vehicleFormOptionsError" class="flex items-center justify-between gap-space-sm rounded bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container">
            <span>{{ vehicleFormOptionsError }}</span>
            <button class="rounded bg-surface-container-lowest px-space-sm py-1 text-label-md" type="button" @click="reloadVehicleEditOptions()">Retry</button>
          </div>
          <div v-if="vehicleEditOwnersLoading" class="text-body-sm text-secondary" role="status">Loading associated customers...</div>
          <div v-if="vehicleEditOwnersError" class="flex items-center justify-between gap-space-sm rounded bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container">
            <span>{{ vehicleEditOwnersError }}</span>
            <button class="rounded bg-surface-container-lowest px-space-sm py-1 text-label-md" type="button" @click="reloadVehicleEditOwners()">Retry</button>
          </div>
          <p v-if="!vehicleEditOwnersLoading && !vehicleEditOwnersError && editVehicleForm.ownersIds.length" class="text-body-sm text-secondary">
            Keeping this vehicle assigned to {{ editVehicleForm.ownersIds.length }} {{ editVehicleForm.ownersIds.length === 1 ? 'customer' : 'customers' }}.
          </p>
          <div class="grid grid-cols-1 gap-space-md sm:grid-cols-2">
            <label class="flex flex-col gap-1 text-label-sm font-semibold uppercase tracking-wide text-secondary">Make / Brand *
              <select v-model="editVehicleForm.companyId" class="h-9 rounded bg-surface-container-low px-3 text-body-sm font-normal text-on-surface focus:outline-none" required :disabled="vehicleFormOptionsLoading || !vehicleCompanies.length" @change="editVehicleForm.modelId = ''">
                <option disabled value="">Select a company</option>
                <option v-for="company in vehicleCompanies" :key="vehicleRecordId(company, 'company')" :value="vehicleRecordId(company, 'company')">{{ vehicleCompanyName(company) }}</option>
              </select>
            </label>
            <label class="flex flex-col gap-1 text-label-sm font-semibold uppercase tracking-wide text-secondary">Model *
              <select v-model="editVehicleForm.modelId" class="h-9 rounded bg-surface-container-low px-3 text-body-sm font-normal text-on-surface focus:outline-none" required :disabled="vehicleFormOptionsLoading || !editVehicleForm.companyId || !availableEditVehicleModels.length">
                <option disabled value="">Select a model</option>
                <option v-for="model in availableEditVehicleModels" :key="vehicleRecordId(model, 'model')" :value="vehicleRecordId(model, 'model')">{{ vehicleModelName(model) }}</option>
              </select>
            </label>
          </div>
          <label class="flex flex-col gap-1 text-label-sm font-semibold uppercase tracking-wide text-secondary">Plate Number *
            <input v-model="editVehicleForm.plateNumber" class="h-9 rounded bg-surface-container-low px-3 font-mono text-body-sm font-normal text-on-surface focus:outline-none" required maxlength="50" type="text" />
          </label>
          <div class="grid grid-cols-1 gap-space-md sm:grid-cols-2">
            <label class="flex flex-col gap-1 text-label-sm font-semibold uppercase tracking-wide text-secondary">Year *
              <input v-model.number="editVehicleForm.year" class="h-9 rounded bg-surface-container-low px-3 font-mono text-body-sm font-normal text-on-surface focus:outline-none" min="1900" max="2100" step="1" required type="number" />
            </label>
            <label class="flex flex-col gap-1 text-label-sm font-semibold uppercase tracking-wide text-secondary">Mileage ({{ generalSettings.distanceUnit }}) *
              <input v-model.number="editVehicleForm.mileage" class="h-9 rounded bg-surface-container-low px-3 font-mono text-body-sm font-normal text-on-surface focus:outline-none" min="0" step="1" required type="number" />
            </label>
          </div>
          <fieldset>
            <legend class="mb-1.5 text-label-sm font-semibold uppercase tracking-wide text-secondary">Fuel Types *</legend>
            <div class="grid grid-cols-2 gap-2 sm:grid-cols-4">
              <label v-for="fuel in fuelTypes" :key="vehicleRecordId(fuel, 'fuel')" class="flex cursor-pointer items-center justify-center gap-1.5 rounded bg-surface-container-low p-2 text-label-md font-medium text-on-surface transition-colors hover:bg-surface-container">
                <input v-model="editVehicleForm.fuelTypeIds" :value="vehicleRecordId(fuel, 'fuel')" class="text-primary focus:ring-0" type="checkbox" />
                <span>{{ vehicleFuelName(fuel) }}</span>
              </label>
            </div>
            <p class="mt-1 text-label-sm text-secondary">Select all fuel types supported by this vehicle.</p>
          </fieldset>
          <label class="flex cursor-pointer items-center gap-space-sm text-body-sm font-medium text-on-surface">
            <input v-model="editVehicleForm.isActive" class="text-primary focus:ring-0" type="checkbox" />
            Active vehicle
          </label>
        </div>

        <div class="flex items-center justify-end gap-space-sm border-t border-outline-variant/30 bg-surface-container-low px-space-xl py-space-lg">
          <button class="h-9 rounded bg-surface-container-lowest px-space-md text-label-lg font-medium text-on-surface transition-colors hover:bg-surface-container" type="button" @click="closeVehicleEditModal()">Cancel</button>
          <button class="flex h-9 items-center gap-1.5 rounded bg-primary px-space-md text-label-lg font-semibold text-on-primary transition-colors hover:bg-primary-container disabled:cursor-not-allowed disabled:opacity-50" type="submit" :disabled="isUpdatingVehicle || vehicleFormOptionsLoading || Boolean(vehicleFormOptionsError) || vehicleEditOwnersLoading || Boolean(vehicleEditOwnersError) || !editVehicleForm.ownersIds.length || !vehicleCompanies.length || !vehicleModels.length || !fuelTypes.length"><span class="material-symbols-outlined" :class="{ 'animate-spin': isUpdatingVehicle }">{{ isUpdatingVehicle ? 'progress_activity' : 'check' }}</span>{{ isUpdatingVehicle ? 'Saving...' : 'Save Changes' }}</button>
        </div>
      </form>
    </div>
  </section>
</template>

<script setup>
import { computed, onBeforeUnmount, onMounted, reactive, ref, watch } from 'vue'
import { useRoute } from 'vue-router'
import http from '../api/http.js'
import { getCustomerRepairOrders } from '../api/repairOrders.js'
import { getCustomerPayments } from '../api/repairOrderPayments.js'
import { toErrorMessage } from '../api/auth.js'
import { toast } from '../composables/useToast.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'
import PageHeader from '../components/ui/PageHeader.vue'
import { formatDate as formatConfiguredDate, currentYearInTimeZone } from '../utils/dateTime.js'
import {
  formatCurrency as formatConfiguredCurrency,
  formatDistance as formatConfiguredDistance,
} from '../utils/format.js'
import { useGeneralSettingsStore } from '../stores/generalSettings.js'

const generalSettings = useGeneralSettingsStore()
const route = useRoute()
const { hasPermission } = useCurrentUser()
const canManageCustomers = computed(() => hasPermission(PERMISSIONS.CustomersEdit))
const canManageCustomerVehicles = computed(() => hasPermission(PERMISSIONS.CustomerVehiclesCreate))
const canManageVehicles = computed(() => hasPermission(PERMISSIONS.VehiclesEdit))
const canViewCustomerVehicles = computed(() => hasPermission(PERMISSIONS.CustomerVehiclesView))
const canViewVehicles = computed(() => hasPermission(PERMISSIONS.VehiclesView))
const canViewRepairOrders = computed(() => hasPermission(PERMISSIONS.RepairOrdersView))
const canViewPayments = computed(() => hasPermission(PERMISSIONS.RepairOrderPaymentsView))
const customer = ref(getNavigationCustomer())
const loading = ref(!customer.value)
const loadError = ref('')
const activeTab = ref('overview')
const isVehicleModalOpen = ref(false)
const isVehicleConfirmModalOpen = ref(false)
const isVehicleEditModalOpen = ref(false)
const editingVehicle = ref(null)
const isUpdatingVehicle = ref(false)
const isEditCustomerModalOpen = ref(false)
const vehicleOpenTimeout = ref(null)
const selectedVehicleForAssociation = ref(null)
const vehicleSearchQuery = ref('')
const isSavingCustomerChanges = ref(false)
const editCustomerForm = reactive({
  firstName: '',
  lastName: '',
  primaryPhone: '',
  secondaryPhone: '',
  email: '',
  address: '',
  notes: '',
  status: 'active',
})
const vehicleSearchResults = ref([])
const vehicleSearchLoading = ref(false)
const vehicleSearchRequestId = ref(0)
const vehicleCompanies = ref([])
const vehicleModels = ref([])
const fuelTypes = ref([])
const vehicleFormOptionsLoading = ref(false)
const vehicleFormOptionsError = ref('')
const vehicleEditOwnersLoading = ref(false)
const vehicleEditOwnersError = ref('')
const isCreatingVehicle = ref(false)
const newVehicle = reactive({
  companyId: '',
  modelId: '',
  plateNumber: '',
  year: '',
  mileage: '',
  fuelTypeIds: [],
})
const editVehicleForm = reactive({
  companyId: '',
  modelId: '',
  plateNumber: '',
  year: '',
  mileage: '',
  fuelTypeIds: [],
  ownersIds: [],
  isActive: true,
})
const vehicles = ref([])
const vehiclesLoading = ref(false)
const vehiclesError = ref('')
const vehiclePage = ref(1)
const vehiclePageSize = ref(4)
const activeVehicleCount = ref(0)
const repairOrders = ref([])
const repairOrdersLoading = ref(false)
const repairOrdersError = ref('')
const repairSearchQuery = ref('')
const repairStatusFilter = ref('')
const repairStartDate = ref('')
const repairEndDate = ref('')
const repairPage = ref(1)
const repairPageSize = ref(10)
const repairOrderTotalCount = ref(0)
const customerPayments = ref([])
const customerPaymentsLoading = ref(false)
const customerPaymentsError = ref('')
const customerPaymentsLoaded = ref(false)
const customerPaymentPage = ref(1)
const customerPaymentPageSize = ref(10)
const customerPaymentTotalCount = ref(0)
let requestId = 0
let vehicleRequestId = 0
let vehicleEditOwnersRequestId = 0
let repairRequestId = 0
let customerPaymentRequestId = 0
let repairSearchTimeout = null
let associationLoadingToastId = null

const customerName = computed(() => {
  const first = field('firstName', 'FirstName')
  const last = field('lastName', 'LastName')
  return recordValue(customer.value, ['name', 'Name', 'fullName', 'FullName'], `${first === '—' ? '' : first} ${last === '—' ? '' : last}`.trim() || 'Customer profile')
})
const customerCode = computed(() => recordValue(customer.value, ['customerCode', 'CustomerCode', 'code', 'Code'], `Customer #${route.params.id}`))
const initials = computed(() => customerName.value.split(/\s+/).filter(Boolean).map((part) => part[0]).join('').slice(0, 2).toUpperCase())
const isActive = computed(() => {
  const status = recordValue(customer.value, ['status', 'Status'], '').toLowerCase()
  return Boolean(recordValue(customer.value, ['active', 'Active', 'isActive', 'IsActive'], status === 'active'))
})
const vehicleRegistryMatches = computed(() => vehicleSearchResults.value)
const availableVehicleModels = computed(() => vehicleModels.value.filter((model) => String(recordValue(model, ['companyId', 'CompanyId', 'vehicleCompanyId', 'VehicleCompanyId'], '')) === String(newVehicle.companyId)))
const availableEditVehicleModels = computed(() => vehicleModels.value.filter((model) => String(recordValue(model, ['companyId', 'CompanyId', 'vehicleCompanyId', 'VehicleCompanyId'], '')) === String(editVehicleForm.companyId)))
const vehicleTotalCount = computed(() => {
  const count = recordValue(customer.value, [
    'vehicleCount', 'VehicleCount', 'vehiclesCount', 'VehiclesCount',
    'totalVehicleCount', 'TotalVehicleCount', 'totalVehiclesCount', 'TotalVehiclesCount',
    'vehiclesTotalCount', 'VehiclesTotalCount', 'totalVehicles', 'TotalVehicles',
    'totalCount', 'TotalCount', 'vehicles', 'Vehicles',
  ], null)
  if (Array.isArray(count)) return count.length
  const parsedCount = Number(count)
  if (count !== null && Number.isFinite(parsedCount)) return Math.max(0, Math.trunc(parsedCount))
  if (activeVehicleCount.value > 0) return activeVehicleCount.value
  return Math.max(0, vehicles.value.length)
})
const vehicleCount = computed(() => vehicleTotalCount.value)
const vehicleTotalPages = computed(() => Math.ceil(vehicleTotalCount.value / vehiclePageSize.value))
const vehiclePageStart = computed(() => vehicleTotalCount.value === 0 ? 0 : (vehiclePage.value - 1) * vehiclePageSize.value + 1)
const vehiclePageEnd = computed(() => Math.min(vehiclePage.value * vehiclePageSize.value, vehicleTotalCount.value))
const defaultRepairSearchTerm = computed(() => {
  const firstName = String(recordValue(customer.value, ['firstName', 'FirstName'], '')).trim()
  if (firstName && firstName !== '—') return firstName.slice(0, 100)
  const name = String(customerName.value).trim()
  return name && name !== 'Customer profile' ? name.split(/\s+/)[0].slice(0, 100) : ''
})
const repairOrderSearchTerm = computed(() => repairSearchQuery.value.trim().slice(0, 100) || defaultRepairSearchTerm.value)
const repairDateRangeError = computed(() => repairStartDate.value && repairEndDate.value && repairStartDate.value > repairEndDate.value
  ? 'Start date must be on or before end date.'
  : '')
const repairTotalPages = computed(() => Math.max(1, Math.ceil(repairOrderTotalCount.value / repairPageSize.value)))
const repairOrderPageStart = computed(() => repairOrderTotalCount.value === 0 ? 0 : (repairPage.value - 1) * repairPageSize.value + 1)
const repairOrderPageEnd = computed(() => Math.min(repairPage.value * repairPageSize.value, repairOrderTotalCount.value))
const customerPaymentTotalPages = computed(() => Math.max(1, Math.ceil(customerPaymentTotalCount.value / customerPaymentPageSize.value)))
const customerPaymentPageStart = computed(() => customerPaymentTotalCount.value === 0 ? 0 : (customerPaymentPage.value - 1) * customerPaymentPageSize.value + 1)
const customerPaymentPageEnd = computed(() => Math.min(customerPaymentPage.value * customerPaymentPageSize.value, customerPaymentTotalCount.value))
const information = computed(() => [
  { label: 'Full Legal Name', value: customerName.value },
  { label: 'Customer ID', value: customerCode.value },
  { label: 'Joined Date', value: formatDate(field('createdAt', 'CreatedAt', 'joinedDate', 'JoinedDate', 'registrationDate', 'RegistrationDate')) },
  { label: 'Primary Phone', value: field('phone', 'Phone', 'phoneNumber', 'PhoneNumber') },
  { label: 'Secondary Phone', value: field('secondaryPhone', 'SecondaryPhone') },
  { label: 'Email Address', value: field('email', 'Email') },
  { label: 'Physical Address', value: field('address', 'Address') },
])
const tabs = computed(() => [
  { id: 'overview', label: 'Overview', count: null },
  ...(canViewCustomerVehicles.value ? [{ id: 'vehicles', label: 'Vehicles', count: vehicleCount.value }] : []),
  ...(canViewRepairOrders.value ? [{ id: 'repairs', label: 'Repair History', count: repairOrderTotalCount.value }] : []),
  ...(canViewPayments.value ? [{ id: 'payments', label: 'Payments', count: customerPaymentsLoaded.value ? customerPaymentTotalCount.value : null }] : []),
])
const repairStatusOptions = [
  { value: 1, label: 'Approval Pending' },
  { value: 2, label: 'Accepted' },
  { value: 3, label: 'Rejected' },
  { value: 4, label: 'Cancelled' },
]

function setActiveTab(tabId) {
  if (!tabs.value.some((tab) => tab.id === tabId)) return
  activeTab.value = tabId
  if (tabId === 'overview' && (
    repairPage.value !== 1
    || repairSearchQuery.value
    || repairStatusFilter.value !== ''
    || repairStartDate.value
    || repairEndDate.value
  )) {
    repairSearchQuery.value = ''
    repairStatusFilter.value = ''
    repairStartDate.value = ''
    repairEndDate.value = ''
    repairPage.value = 1
    scheduleRepairOrderSearch()
  }
}

function recordValue(record, keys, fallback = '—') {
  if (!record) return fallback
  for (const key of keys) {
    const value = record[key]
    if (value !== null && value !== undefined && value !== '') return value
  }
  return fallback
}

function getNavigationCustomer() {
  const candidate = window.history.state?.customer
  const candidateId = candidate?.id ?? candidate?.Id ?? candidate?.customerId ?? candidate?.CustomerId
  return String(candidateId) === String(route.params.id) ? candidate : null
}

function field(...keys) {
  return recordValue(customer.value, keys)
}

function formatDate(value) {
  return formatConfiguredDate(value, value === '—' ? 'Not recorded' : '—')
}

function repairOrderVehicle(order) {
  const makeAndModel = [
    recordValue(order, ['vehicleCompanyName', 'VehicleCompanyName'], ''),
    recordValue(order, ['vehicleModelName', 'VehicleModelName'], ''),
  ].filter((value) => value && value !== '—').join(' ')
  const plate = recordValue(order, ['vehiclePlateNumber', 'VehiclePlateNumber'], '')
  return [makeAndModel || 'Vehicle', plate && plate !== '—' ? plate : ''].filter(Boolean).join(' · ')
}

function repairOrderStatus(order) {
  const value = recordValue(order, ['status', 'Status'], '')
  const normalized = String(value).toLowerCase().replace(/[\s_-]/g, '')
  return ({
    '1': 'Approval Pending',
    approvalpending: 'Approval Pending',
    '2': 'Accepted',
    accepted: 'Accepted',
    '3': 'Rejected',
    rejected: 'Rejected',
    '4': 'Cancelled',
    cancelled: 'Cancelled',
    canceled: 'Cancelled',
  })[normalized] || String(value || '—')
}

function formatRepairOrderTotal(order) {
  const value = recordValue(order, ['totalPrice', 'TotalPrice'], null)
  const amount = Number(value)
  return value !== null && Number.isFinite(amount)
    ? formatConfiguredCurrency(amount)
    : '—'
}

function customerPaymentInvoice(payment) {
  const invoiceNumber = recordValue(payment, ['invoiceNumber', 'InvoiceNumber', 'invoiceCode', 'InvoiceCode'], null)
  if (invoiceNumber !== null) return String(invoiceNumber)
  const invoiceId = recordValue(payment, ['invoiceId', 'InvoiceId'], null)
  return invoiceId !== null ? `Invoice #${invoiceId}` : '—'
}

function customerPaymentRepairOrder(payment) {
  const orderNumber = recordValue(payment, ['repairOrderNumber', 'RepairOrderNumber', 'orderNumber', 'OrderNumber'], null)
  if (orderNumber !== null) return String(orderNumber)
  const orderId = recordValue(payment, ['repairOrderId', 'RepairOrderId'], null)
  return orderId !== null ? `#${orderId}` : '—'
}

function customerPaymentMethod(payment) {
  const method = recordValue(payment, ['paymentMethodName', 'PaymentMethodName', 'methodName', 'MethodName', 'paymentMethod', 'PaymentMethod'], null)
  if (method && typeof method === 'object') {
    return String(recordValue(method, ['name', 'Name', 'methodName', 'MethodName'], '—'))
  }
  return method !== null ? String(method) : '—'
}

function formatCustomerPaymentAmount(payment) {
  const value = recordValue(payment, ['amount', 'Amount', 'paymentAmount', 'PaymentAmount', 'amountPaid', 'AmountPaid'], null)
  const amount = Number(value)
  return value !== null && Number.isFinite(amount)
    ? formatConfiguredCurrency(amount)
    : '—'
}

function scheduleRepairOrderSearch() {
  if (!canViewRepairOrders.value) return
  repairPage.value = 1
  repairRequestId += 1
  if (repairSearchTimeout) clearTimeout(repairSearchTimeout)
  if (repairDateRangeError.value) {
    repairOrdersLoading.value = false
    repairOrdersError.value = repairDateRangeError.value
    return
  }
  repairOrdersLoading.value = Boolean(repairOrderSearchTerm.value)
  repairOrdersError.value = ''
  repairOrders.value = []
  repairOrderTotalCount.value = 0
  repairSearchTimeout = setTimeout(() => {
    repairSearchTimeout = null
    loadRepairOrders()
  }, 300)
}

function clearRepairFilters() {
  repairSearchQuery.value = ''
  repairStatusFilter.value = ''
  repairStartDate.value = ''
  repairEndDate.value = ''
  scheduleRepairOrderSearch()
}

function changeRepairPage(page) {
  if (!Number.isInteger(page) || page < 1 || page > repairTotalPages.value || page === repairPage.value) return
  repairPage.value = page
  loadRepairOrders()
}

function changeRepairPageSize(value) {
  const pageSize = Number(value)
  if (!Number.isInteger(pageSize) || pageSize < 1 || pageSize > 100) {
    toast.error('Choose a valid repair history page size.')
    return
  }
  repairPageSize.value = pageSize
  repairPage.value = 1
  loadRepairOrders()
}

function changeCustomerPaymentPage(page) {
  if (!Number.isInteger(page) || page < 1 || page > customerPaymentTotalPages.value || page === customerPaymentPage.value) return
  customerPaymentPage.value = page
  loadCustomerPayments()
}

function changeCustomerPaymentPageSize(value) {
  const pageSize = Number(value)
  if (!Number.isInteger(pageSize) || pageSize < 1 || pageSize > 100) {
    toast.error('Choose a valid payment history page size.')
    return
  }
  customerPaymentPageSize.value = pageSize
  customerPaymentPage.value = 1
  loadCustomerPayments()
}

function resetNewVehicleForm() {
  Object.assign(newVehicle, {
    companyId: '',
    modelId: '',
    plateNumber: '',
    year: '',
    mileage: '',
    fuelTypeIds: [],
  })
}

function vehicleRecordId(record, kind) {
  const keys = kind === 'company'
    ? ['companyId', 'CompanyId', 'id', 'Id', 'vehicleCompanyId', 'VehicleCompanyId']
    : kind === 'model'
      ? ['modelId', 'ModelId', 'id', 'Id', 'vehicleModelId', 'VehicleModelId']
      : ['fuelTypeId', 'FuelTypeId', 'id', 'Id']
  return recordValue(record, keys, '')
}

function vehicleCompanyName(company) {
  return recordValue(company, ['companyName', 'CompanyName', 'name', 'Name', 'vehicleCompanyName', 'VehicleCompanyName'], 'Unnamed company')
}

function vehicleModelName(model) {
  return recordValue(model, ['modelName', 'ModelName', 'name', 'Name', 'vehicleModelName', 'VehicleModelName'], 'Unnamed model')
}

function vehicleFuelName(fuel) {
  return recordValue(fuel, ['fuelTypeName', 'FuelTypeName', 'name', 'Name', 'typeName', 'TypeName'], 'Unknown fuel type')
}

function responseRecords(data, keys) {
  const payload = data?.Data ?? data?.data ?? data
  if (Array.isArray(payload)) return payload
  for (const key of keys) {
    const records = payload?.[key] ?? payload?.[key[0].toUpperCase() + key.slice(1)]
    if (Array.isArray(records)) return records
  }
  return []
}

async function loadVehicleFormOptions() {
  if (!canViewVehicles.value) {
    vehicleCompanies.value = []
    vehicleModels.value = []
    fuelTypes.value = []
    vehicleFormOptionsLoading.value = false
    vehicleFormOptionsError.value = ''
    return
  }
  vehicleFormOptionsLoading.value = true
  vehicleFormOptionsError.value = ''
  vehicleCompanies.value = []
  vehicleModels.value = []
  fuelTypes.value = []
  try {
    const [lookupsResponse, fuelTypesResponse] = await Promise.all([
      http.get('/vehicles/lookups'),
      http.get('/vehicles/fuel-types'),
    ])
    const lookups = lookupsResponse.data?.Data ?? lookupsResponse.data?.data ?? lookupsResponse.data
    vehicleCompanies.value = responseRecords(lookups, ['companies', 'vehicleCompanies'])
    vehicleModels.value = responseRecords(lookups, ['models', 'vehicleModels'])
    fuelTypes.value = responseRecords(fuelTypesResponse.data, ['fuelTypes', 'items'])
    if (!vehicleCompanies.value.length || !vehicleModels.value.length || !fuelTypes.value.length) {
      throw new Error('Vehicle options were missing from the server response.')
    }
  } catch (error) {
    vehicleFormOptionsError.value = toErrorMessage(error, 'Unable to load vehicle options.')
  } finally {
    vehicleFormOptionsLoading.value = false
  }
}

function vehicleEditOptionId(vehicle, kind) {
  if (kind === 'fuel') return vehicleEditFuelIds(vehicle)[0] ?? ''
  const lookup = kind === 'company'
    ? {
        options: vehicleCompanies.value,
        idKeys: ['companyId', 'CompanyId', 'vehicleCompanyId', 'VehicleCompanyId'],
        nameKeys: ['companyName', 'CompanyName', 'make', 'Make', 'brand', 'Brand'],
        optionName: vehicleCompanyName,
      }
    : kind === 'model'
      ? {
          options: vehicleModels.value,
          idKeys: ['modelId', 'ModelId', 'vehicleModelId', 'VehicleModelId'],
          nameKeys: ['modelName', 'ModelName', 'model', 'Model', 'vehicleModel', 'VehicleModel'],
          optionName: vehicleModelName,
        }
      : null
  let id = recordValue(vehicle, lookup.idKeys, '')
  if (id !== '') return id

  const vehicleNameValue = recordValue(vehicle, lookup.nameKeys, '')
  const targetName = String(typeof vehicleNameValue === 'object'
    ? recordValue(vehicleNameValue, ['name', 'Name'], '')
    : vehicleNameValue).trim().toLowerCase()
  if (!targetName) return ''
  const match = lookup.options.find((option) => String(lookup.optionName(option)).trim().toLowerCase() === targetName)
  return match ? vehicleRecordId(match, kind) : ''
}

function vehicleEditFuelIds(vehicle) {
  const ids = recordValue(vehicle, ['fuelTypeIds', 'FuelTypeIds'], [])
  if (Array.isArray(ids) && ids.length) {
    return [...new Set(ids.map(Number).filter((id) => Number.isSafeInteger(id) && id > 0))]
  }

  const fuelEntries = recordValue(vehicle, ['fuelTypes', 'FuelTypes'], [])
  if (Array.isArray(fuelEntries) && fuelEntries.length) {
    const entryIds = fuelEntries.map((fuel) => {
      if (fuel && typeof fuel === 'object') return recordValue(fuel, ['fuelTypeId', 'FuelTypeId', 'id', 'Id'], '')
      return typeof fuel === 'number' ? fuel : ''
    }).filter((id) => id !== '')
    if (entryIds.length) {
      return [...new Set(entryIds.map(Number).filter((id) => Number.isSafeInteger(id) && id > 0))]
    }
  }

  const names = vehicleFuelNames(vehicle)
  if (names.length) {
    return [...new Set(names.map((name) => {
      const match = fuelTypes.value.find((fuel) => vehicleFuelName(fuel).trim().toLowerCase() === name.trim().toLowerCase())
      return match ? Number(vehicleRecordId(match, 'fuel')) : null
    }).filter((id) => Number.isSafeInteger(id) && id > 0))]
  }

  const singleId = Number(recordValue(vehicle, ['fuelTypeId', 'FuelTypeId'], ''))
  return Number.isSafeInteger(singleId) && singleId > 0 ? [singleId] : []
}

function populateVehicleEditForm(vehicle) {
  const activeValue = recordValue(vehicle, ['isActive', 'IsActive', 'active', 'Active'], null)
  const statusValue = String(recordValue(vehicle, ['status', 'Status'], 'active')).toLowerCase()
  Object.assign(editVehicleForm, {
    companyId: vehicleEditOptionId(vehicle, 'company'),
    modelId: vehicleEditOptionId(vehicle, 'model'),
    plateNumber: recordValue(vehicle, ['plateNumber', 'PlateNumber', 'registrationNumber', 'RegistrationNumber'], ''),
    year: recordValue(vehicle, ['year', 'Year'], ''),
    mileage: recordValue(vehicle, ['mileage', 'Mileage', 'odometer', 'Odometer'], ''),
    fuelTypeIds: vehicleEditFuelIds(vehicle),
    isActive: activeValue === null
      ? statusValue === 'active'
      : typeof activeValue === 'string'
        ? activeValue.toLowerCase() === 'true' || activeValue.toLowerCase() === 'active'
        : Boolean(activeValue),
  })
}

async function openVehicleEditModal(vehicle) {
  if (!canManageVehicles.value) return
  editingVehicle.value = vehicle
  isVehicleEditModalOpen.value = true
  vehicleFormOptionsError.value = ''
  const ownersLoad = loadVehicleEditOwners(vehicle)

  if (!vehicleCompanies.value.length || !vehicleModels.value.length || !fuelTypes.value.length) {
    await loadVehicleFormOptions()
  }
  await ownersLoad
  if (editingVehicle.value === vehicle) populateVehicleEditForm(vehicle)
}

async function reloadVehicleEditOptions() {
  await loadVehicleFormOptions()
  if (editingVehicle.value && !vehicleFormOptionsError.value) {
    populateVehicleEditForm(editingVehicle.value)
  }
}

async function loadVehicleEditOwners(vehicle = editingVehicle.value) {
  if (!vehicle || !canViewVehicles.value) return
  const requestId = ++vehicleEditOwnersRequestId
  const vehicleId = Number(recordValue(vehicle, ['id', 'Id', 'vehicleId', 'VehicleId'], ''))
  vehicleEditOwnersLoading.value = true
  vehicleEditOwnersError.value = ''
  editVehicleForm.ownersIds = []
  try {
    if (!Number.isSafeInteger(vehicleId) || vehicleId < 1) {
      throw new Error('The vehicle ID is invalid, so its associated customers cannot be loaded.')
    }
    const response = await http.get(`/vehicles/${encodeURIComponent(vehicleId)}/owners`)
    const owners = responseRecords(response.data, ['owners', 'customers', 'items', 'results'])
    const ownerIds = owners.map((owner) => Number(
      typeof owner === 'number' || typeof owner === 'string'
        ? owner
        : recordValue(owner, ['ownerId', 'OwnerId', 'customerId', 'CustomerId', 'id', 'Id'], ''),
    ))
    if (!ownerIds.length || ownerIds.some((id) => !Number.isSafeInteger(id) || id < 1 || id > 2147483647)) {
      throw new Error('The vehicle owners response did not include valid customer IDs.')
    }
    if (requestId === vehicleEditOwnersRequestId) {
      editVehicleForm.ownersIds = [...new Set(ownerIds)]
    }
  } catch (error) {
    if (requestId === vehicleEditOwnersRequestId) {
      vehicleEditOwnersError.value = toErrorMessage(error, 'Unable to load associated customers.')
    }
  } finally {
    if (requestId === vehicleEditOwnersRequestId) vehicleEditOwnersLoading.value = false
  }
}

async function reloadVehicleEditOwners() {
  await loadVehicleEditOwners()
}

function closeVehicleEditModal() {
  vehicleEditOwnersRequestId += 1
  isVehicleEditModalOpen.value = false
  editingVehicle.value = null
  vehicleEditOwnersLoading.value = false
  vehicleEditOwnersError.value = ''
  Object.assign(editVehicleForm, {
    companyId: '',
    modelId: '',
    plateNumber: '',
    year: '',
    mileage: '',
    fuelTypeIds: [],
    ownersIds: [],
    isActive: true,
  })
}

async function saveVehicleEdits() {
  if (!canManageVehicles.value || isUpdatingVehicle.value) return
  const vehicle = editingVehicle.value
  if (!vehicle) return

  const company = vehicleCompanies.value.find((item) => String(vehicleRecordId(item, 'company')) === String(editVehicleForm.companyId))
  const model = availableEditVehicleModels.value.find((item) => String(vehicleRecordId(item, 'model')) === String(editVehicleForm.modelId))
  const fuelTypeIds = [...new Set(editVehicleForm.fuelTypeIds.map(Number))]
  const selectedFuels = fuelTypes.value.filter((item) => fuelTypeIds.some((id) => String(id) === String(vehicleRecordId(item, 'fuel'))))
  const vehicleId = Number(recordValue(vehicle, ['id', 'Id', 'vehicleId', 'VehicleId'], ''))
  const companyId = Number(editVehicleForm.companyId)
  const modelId = Number(editVehicleForm.modelId)
  const year = Number(editVehicleForm.year)
  const mileage = Number(editVehicleForm.mileage)
  const plateNumber = String(editVehicleForm.plateNumber || '').trim()
  const ownersIds = [...new Set(editVehicleForm.ownersIds.map(Number))]
  if (vehicleEditOwnersLoading.value || vehicleEditOwnersError.value || !ownersIds.length || ownersIds.some((id) => !Number.isSafeInteger(id) || id < 1 || id > 2147483647) || !Number.isSafeInteger(vehicleId) || vehicleId < 1 || !company || !model || !selectedFuels.length || selectedFuels.length !== fuelTypeIds.length || fuelTypeIds.some((id) => !Number.isSafeInteger(id) || id < 1 || id > 2147483647) || !Number.isSafeInteger(companyId) || companyId < 1 || companyId > 2147483647 || !Number.isSafeInteger(modelId) || modelId < 1 || modelId > 2147483647 || !plateNumber || plateNumber.length > 50 || !Number.isSafeInteger(year) || year < 1900 || year > 2100 || !Number.isSafeInteger(mileage) || mileage < 0 || mileage > 2147483647) {
    toast.error('Enter valid vehicle details before saving.')
    return
  }

  const companyName = vehicleCompanyName(company)
  const modelName = vehicleModelName(model)
  const fuelNames = selectedFuels.map(vehicleFuelName)
  const payload = {
    CompanyId: companyId,
    ModelId: modelId,
    PlateNumber: plateNumber,
    Year: year,
    Mileage: mileage,
    FuelTypeIds: fuelTypeIds,
    IsActive: Boolean(editVehicleForm.isActive),
    OwnersIds: ownersIds,
  }

  isUpdatingVehicle.value = true
  try {
    const response = await http.put(`/vehicles/${encodeURIComponent(vehicleId)}`, payload)
    const responseVehicle = response.data?.Data ?? response.data?.data ?? response.data
    const updatedVehicle = {
      ...vehicle,
      ...(responseVehicle && typeof responseVehicle === 'object' ? responseVehicle : {}),
      companyId,
      CompanyId: companyId,
      companyName,
      CompanyName: companyName,
      make: companyName,
      modelId,
      ModelId: modelId,
      modelName,
      ModelName: modelName,
      model: modelName,
      name: `${companyName} ${modelName}`,
      plateNumber,
      PlateNumber: plateNumber,
      year,
      Year: year,
      mileage,
      Mileage: mileage,
      fuelTypeIds,
      FuelTypeIds: fuelTypeIds,
      fuelTypeNames: fuelNames,
      FuelTypeNames: fuelNames,
      fuelType: fuelNames.join(', '),
      FuelType: fuelNames.join(', '),
      fuelTypeName: fuelNames.join(', '),
      FuelTypeName: fuelNames.join(', '),
      ownersIds,
      OwnersIds: ownersIds,
      customerIds: ownersIds,
      CustomerIds: ownersIds,
      fuelTypes: selectedFuels.map((fuel, index) => ({ fuelTypeId: fuelTypeIds[index], fuelTypeName: fuelNames[index] })),
      FuelTypes: selectedFuels.map((fuel, index) => ({ FuelTypeId: fuelTypeIds[index], FuelTypeName: fuelNames[index] })),
      isActive: Boolean(editVehicleForm.isActive),
      IsActive: Boolean(editVehicleForm.isActive),
      status: editVehicleForm.isActive ? 'active' : 'inactive',
    }
    const vehicleIndex = vehicles.value.indexOf(vehicle)
    if (vehicleIndex !== -1) vehicles.value.splice(vehicleIndex, 1, updatedVehicle)
    toast.success('Vehicle details updated.')
    closeVehicleEditModal()
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to update vehicle details.'))
  } finally {
    isUpdatingVehicle.value = false
  }
}

watch(() => newVehicle.companyId, () => {
  newVehicle.modelId = ''
})

function vehicleDisplayName(vehicle) {
  const make = recordValue(vehicle, ['companyName', 'CompanyName', 'make', 'Make', 'brand', 'Brand', 'company', 'Company', 'manufacturer', 'Manufacturer', 'vehicleBrand', 'VehicleBrand', 'vehicleCompany', 'VehicleCompany'], 'Unknown')
  const model = recordValue(vehicle, ['modelName', 'ModelName', 'model', 'Model', 'vehicleModel', 'VehicleModel', 'type', 'Type', 'name', 'Name'], 'Vehicle')
  return `${make} ${model}`.trim()
}

function vehicleTypeName(vehicle) {
  const type = recordValue(vehicle, ['vehicleType', 'VehicleType', 'vehicleTypeName', 'VehicleTypeName'], null)
  if (type && typeof type === 'object') {
    return recordValue(type, ['name', 'Name', 'typeName', 'TypeName'], 'Not recorded')
  }
  return type ?? 'Not recorded'
}

function vehicleFuelNames(vehicle) {
  const keys = [
    'fuelTypes', 'FuelTypes', 'fuelTypeNames', 'FuelTypeNames',
    'fuelTypeName', 'FuelTypeName', 'fuelType', 'FuelType',
  ]
  const source = keys.map((key) => vehicle?.[key]).find((value) => Array.isArray(value) ? value.length : value !== '' && value !== null && value !== undefined) ?? []
  const entries = Array.isArray(source) ? source : source === '' || source === null || source === undefined ? [] : [source]
  const names = entries.map((entry) => {
    if (entry && typeof entry === 'object') {
      const name = recordValue(entry, ['fuelTypeName', 'FuelTypeName', 'name', 'Name', 'typeName', 'TypeName'], '')
      if (name) return String(name).trim()
      const id = recordValue(entry, ['fuelTypeId', 'FuelTypeId', 'id', 'Id'], '')
      const lookup = fuelTypes.value.find((fuel) => String(vehicleRecordId(fuel, 'fuel')) === String(id))
      return lookup ? vehicleFuelName(lookup) : ''
    }
    if (typeof entry === 'number') {
      const lookup = fuelTypes.value.find((fuel) => String(vehicleRecordId(fuel, 'fuel')) === String(entry))
      return lookup ? vehicleFuelName(lookup) : ''
    }
    return String(entry ?? '').trim()
  }).filter(Boolean)
  return names.filter((name, index) => names.findIndex((item) => item.toLowerCase() === name.toLowerCase()) === index)
}

function normalizeVehicleSearchResult(vehicle) {
  const make = recordValue(vehicle, ['companyName', 'CompanyName', 'make', 'Make', 'brand', 'Brand', 'company', 'Company', 'manufacturer', 'Manufacturer', 'vehicleBrand', 'VehicleBrand', 'vehicleCompany', 'VehicleCompany'], 'Unknown')
  const model = recordValue(vehicle, ['modelName', 'ModelName', 'model', 'Model', 'vehicleModel', 'VehicleModel', 'type', 'Type', 'name', 'Name'], 'Vehicle')
  return {
    id: recordValue(vehicle, ['id', 'Id', 'vehicleId', 'VehicleId'], `vehicle-${Date.now()}-${Math.random()}`),
    make,
    model,
    vehicleType: vehicleTypeName(vehicle),
    year: recordValue(vehicle, ['year', 'Year'], currentYearInTimeZone()),
    fuelType: vehicleFuelNames(vehicle).join(', ') || 'Petrol',
    plateNumber: recordValue(vehicle, ['plateNumber', 'PlateNumber', 'registrationNumber', 'RegistrationNumber'], 'N/A'),
    mileage: recordValue(vehicle, ['mileage', 'Mileage', 'odometer', 'Odometer'], 'Not recorded'),
  }
}

async function searchVehicleRegistry() {
  if (!canViewVehicles.value) {
    vehicleSearchResults.value = []
    vehicleSearchLoading.value = false
    return
  }
  const term = vehicleSearchQuery.value.trim()
  if (!term) {
    vehicleSearchResults.value = []
    vehicleSearchTotal.value = 0
    return
  }

  const requestId = ++vehicleSearchRequestId.value
  vehicleSearchLoading.value = true

  try {
    const response = await http.get('/vehicles/search', {
      params: {
        searchTerm: term,
      },
    })

    const payload = response.data?.Data ?? response.data?.data ?? response.data
    const records = Array.isArray(payload)
      ? payload
      : Array.isArray(payload?.items)
        ? payload.items
        : Array.isArray(payload?.vehicles)
          ? payload.vehicles
          : Array.isArray(payload?.Data)
            ? payload.Data
            : []

    if (requestId !== vehicleSearchRequestId.value) return
    vehicleSearchResults.value = records.map(normalizeVehicleSearchResult)
  } catch (error) {
    if (requestId !== vehicleSearchRequestId.value) return
    vehicleSearchResults.value = []
    toast.error(toErrorMessage(error, 'Unable to search vehicle registry.'))
  } finally {
    if (requestId === vehicleSearchRequestId.value) {
      vehicleSearchLoading.value = false
    }
  }
}

function openVehicleModal() {
  if (!canManageCustomerVehicles.value) return
  if (vehicleOpenTimeout.value) {
    clearTimeout(vehicleOpenTimeout.value)
  }
  vehicleOpenTimeout.value = setTimeout(() => {
    isVehicleModalOpen.value = true
    loadVehicleFormOptions()
    if (vehicleSearchQuery.value.trim()) {
      searchVehicleRegistry()
    }
  }, 140)
}

function openEditCustomerModal() {
  if (!canManageCustomers.value || !customer.value) return
  Object.assign(editCustomerForm, {
    firstName: recordValue(customer.value, ['firstName', 'FirstName'], ''),
    lastName: recordValue(customer.value, ['lastName', 'LastName'], ''),
    primaryPhone: recordValue(customer.value, ['phone', 'Phone', 'phoneNumber', 'PhoneNumber', 'primaryPhone', 'PrimaryPhone'], ''),
    secondaryPhone: recordValue(customer.value, ['secondaryPhone', 'SecondaryPhone'], ''),
    email: recordValue(customer.value, ['email', 'Email'], ''),
    address: recordValue(customer.value, ['address', 'Address'], ''),
    notes: recordValue(customer.value, ['notes', 'Notes', 'serviceNotes', 'ServiceNotes'], ''),
    status: isActive.value ? 'active' : 'inactive',
  })
  isEditCustomerModalOpen.value = true
}

function closeEditCustomerModal() {
  isEditCustomerModalOpen.value = false
  Object.assign(editCustomerForm, {
    firstName: '',
    lastName: '',
    primaryPhone: '',
    secondaryPhone: '',
    email: '',
    address: '',
    notes: '',
    status: 'active',
  })
}

async function saveCustomerChanges() {
  if (!canManageCustomers.value || !customer.value) return
  if (isSavingCustomerChanges.value) return

  isSavingCustomerChanges.value = true

  const firstName = String(editCustomerForm.firstName || '').trim()
  const lastName = String(editCustomerForm.lastName || '').trim()
  const fullName = `${firstName} ${lastName}`.trim() || customerName.value
  const statusValue = String(editCustomerForm.status || 'active').toLowerCase()
  const customerId = Number(recordValue(customer.value, ['id', 'Id', 'customerId', 'CustomerId'], route.params.id))

  const payload = {
    Id: customerId,
    FirstName: firstName,
    LastName: lastName,
    PrimaryPhone: String(editCustomerForm.primaryPhone || '').trim(),
    SecondaryPhone: String(editCustomerForm.secondaryPhone || '').trim() || null,
    Email: String(editCustomerForm.email || '').trim() || null,
    CustomerStatus: statusValue === 'active',
    Address: String(editCustomerForm.address || '').trim() || null,
    Notes: String(editCustomerForm.notes || '').trim() || null,
  }

  try {
    const response = await http.put('/customers', payload)
    const updatedCustomer = response.data?.Data ?? response.data?.data ?? response.data ?? { ...customer.value, ...payload }

    customer.value = {
      ...customer.value,
      ...updatedCustomer,
      id: customerId,
      firstName: updatedCustomer?.firstName ?? updatedCustomer?.FirstName ?? firstName,
      lastName: updatedCustomer?.lastName ?? updatedCustomer?.LastName ?? lastName,
      name: updatedCustomer?.name ?? updatedCustomer?.fullName ?? updatedCustomer?.FullName ?? fullName,
      fullName: updatedCustomer?.fullName ?? updatedCustomer?.FullName ?? fullName,
      phone: updatedCustomer?.phone ?? updatedCustomer?.PrimaryPhone ?? updatedCustomer?.primaryPhone ?? payload.PrimaryPhone,
      primaryPhone: updatedCustomer?.primaryPhone ?? updatedCustomer?.PrimaryPhone ?? payload.PrimaryPhone,
      secondaryPhone: updatedCustomer?.secondaryPhone ?? updatedCustomer?.SecondaryPhone ?? payload.SecondaryPhone,
      email: updatedCustomer?.email ?? updatedCustomer?.Email ?? payload.Email,
      address: updatedCustomer?.address ?? updatedCustomer?.Address ?? payload.Address,
      notes: updatedCustomer?.notes ?? updatedCustomer?.Notes ?? payload.Notes,
      status: updatedCustomer?.status ?? updatedCustomer?.Status ?? (payload.CustomerStatus ? 'active' : 'inactive'),
      active: updatedCustomer?.active ?? updatedCustomer?.Active ?? payload.CustomerStatus,
      isActive: updatedCustomer?.isActive ?? updatedCustomer?.IsActive ?? payload.CustomerStatus,
      customerCode: updatedCustomer?.customerCode ?? updatedCustomer?.CustomerCode ?? customer.value?.customerCode,
    }

    toast.success(`${fullName} was updated.`)
    closeEditCustomerModal()
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to update customer profile.'))
  } finally {
    isSavingCustomerChanges.value = false
  }
}

function closeVehicleModal() {
  if (vehicleOpenTimeout.value) {
    clearTimeout(vehicleOpenTimeout.value)
    vehicleOpenTimeout.value = null
  }
  isVehicleModalOpen.value = false
  isVehicleConfirmModalOpen.value = false
  selectedVehicleForAssociation.value = null
  vehicleSearchQuery.value = ''
  vehicleSearchResults.value = []
  vehicleSearchLoading.value = false
  resetNewVehicleForm()
}

function cancelVehicleAssociation() {
  isVehicleConfirmModalOpen.value = false
  selectedVehicleForAssociation.value = null
}

function dismissAssociationToast() {
  if (associationLoadingToastId !== null) {
    toast.dismiss(associationLoadingToastId)
    associationLoadingToastId = null
  }
}

function askAssociateVehicle(vehicle) {
  if (!canManageCustomerVehicles.value) return
  selectedVehicleForAssociation.value = vehicle
  isVehicleConfirmModalOpen.value = true
}

async function refreshCustomerVehicleData() {
  await Promise.all([
    loadCustomer(),
    loadVehicles(),
  ])
}

async function associateVehicle() {
  if (!canManageCustomerVehicles.value) return
  const vehicle = selectedVehicleForAssociation.value
  if (!vehicle) return

  const customerId = Number(route.params.id)
  const vehicleId = recordValue(vehicle, ['id', 'Id', 'vehicleId', 'VehicleId'], null)

  if (!customerId || !vehicleId) {
    dismissAssociationToast()
    toast.error('Unable to associate this vehicle because the customer or vehicle id is missing.')
    cancelVehicleAssociation()
    return
  }

  associationLoadingToastId = toast.info('Associating vehicle...', { duration: 0 })

  try {
    const response = await http.post(`/customers/${encodeURIComponent(customerId)}/vehicles`, {
      customerId,
      vehicleId,
    })
    const payload = response.data?.Data ?? response.data?.data ?? response.data
    const associatedVehicle = payload && typeof payload === 'object' ? { ...vehicle, ...payload } : vehicle

    await refreshCustomerVehicleData()
    toast.success(`${vehicleDisplayName(associatedVehicle)} is now associated with ${customerName.value}.`)
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to associate this vehicle.'))
  } finally {
    dismissAssociationToast()
    cancelVehicleAssociation()
  }
}

async function submitNewVehicle() {
  if (!canManageCustomerVehicles.value || isCreatingVehicle.value) return

  const company = vehicleCompanies.value.find((item) => String(vehicleRecordId(item, 'company')) === String(newVehicle.companyId))
  const modelOption = availableVehicleModels.value.find((item) => String(vehicleRecordId(item, 'model')) === String(newVehicle.modelId))
  const fuelTypeIds = [...new Set(newVehicle.fuelTypeIds.map(Number))]
  const selectedFuels = fuelTypes.value.filter((item) => fuelTypeIds.some((id) => String(id) === String(vehicleRecordId(item, 'fuel'))))
  const customerId = Number(route.params.id)
  const payload = {
    CompanyId: Number(newVehicle.companyId),
    ModelId: Number(newVehicle.modelId),
    PlateNumber: String(newVehicle.plateNumber || '').trim(),
    Year: Number(newVehicle.year),
    Mileage: Number(newVehicle.mileage),
    FuelTypeIds: fuelTypeIds,
    CustomerIds: [customerId],
  }

  if (!company || !modelOption || !selectedFuels.length || selectedFuels.length !== fuelTypeIds.length || fuelTypeIds.some((id) => !Number.isSafeInteger(id) || id < 1) || !Number.isSafeInteger(customerId) || customerId < 1) {
    toast.error('Choose a valid company, model, at least one fuel type, and customer before creating the vehicle.')
    return
  }

  isCreatingVehicle.value = true
  try {
    await http.post(`/customers/${encodeURIComponent(customerId)}/vehicles/create-vehicle`, payload)
    await refreshCustomerVehicleData()
    toast.success(`${vehicleCompanyName(company)} ${vehicleModelName(modelOption)} was added to this customer.`)
    closeVehicleModal()
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to create and add this vehicle.'))
  } finally {
    isCreatingVehicle.value = false
  }
}

function vehicleName(vehicle) {
  const make = recordValue(vehicle, ['companyName', 'CompanyName', 'make', 'Make', 'brand', 'Brand', 'company', 'Company', 'manufacturer', 'Manufacturer', 'vehicleBrand', 'VehicleBrand', 'vehicleCompany', 'VehicleCompany'], 'Unknown')
  const model = recordValue(vehicle, ['modelName', 'ModelName', 'model', 'Model', 'vehicleModel', 'VehicleModel', 'type', 'Type', 'name', 'Name'], 'Vehicle')
  return recordValue(vehicle, ['name', 'Name', 'vehicleName', 'VehicleName'], `${make} ${model}`.trim() || 'Vehicle')
}

async function loadCustomer() {
  const currentRequest = ++requestId
  const navigationCustomer = getNavigationCustomer()
  if (navigationCustomer) customer.value = navigationCustomer
  loading.value = !customer.value
  loadError.value = ''
  try {
    const response = await http.get(`/customers/${encodeURIComponent(route.params.id)}`)
    const payload = response.data?.Data ?? response.data?.data ?? response.data?.customer ?? response.data
    if (!payload || typeof payload !== 'object' || Array.isArray(payload)) throw new Error('The customer response was not a profile.')
    if (currentRequest === requestId) customer.value = payload
  } catch (error) {
    if (currentRequest === requestId && !customer.value) loadError.value = toErrorMessage(error, 'Unable to load this customer profile.')
  } finally {
    if (currentRequest === requestId) {
      loading.value = false
      loadRepairOrders()
    }
  }
}

async function loadRepairOrders() {
  const currentRequest = ++repairRequestId
  if (!canViewRepairOrders.value) {
    repairOrders.value = []
    repairOrderTotalCount.value = 0
    repairOrdersError.value = ''
    repairOrdersLoading.value = false
    return
  }
  const customerId = route.params.id
  const searchTerm = repairOrderSearchTerm.value
  if (repairDateRangeError.value) {
    repairOrdersLoading.value = false
    repairOrdersError.value = repairDateRangeError.value
    return
  }
  if (!customerId || !searchTerm) {
    repairOrders.value = []
    repairOrderTotalCount.value = 0
    repairOrdersError.value = ''
    repairOrdersLoading.value = false
    return
  }

  repairOrdersLoading.value = true
  repairOrdersError.value = ''
  try {
    const params = {
      PageNumber: repairPage.value,
      PageSize: repairPageSize.value,
      SearchTerm: searchTerm,
    }
    if (repairStatusFilter.value !== '') params.Status = Number(repairStatusFilter.value)
    if (repairStartDate.value) params.StartDate = repairStartDate.value
    if (repairEndDate.value) params.EndDate = repairEndDate.value
    const response = await getCustomerRepairOrders(customerId, params)
    const envelope = response
    const payload = envelope?.Data ?? envelope?.data ?? envelope
    const records = Array.isArray(payload)
      ? payload
      : payload?.Data ?? payload?.data ?? payload?.items
    const countValue = payload?.TotalCount ?? payload?.totalCount ?? envelope?.TotalCount ?? envelope?.totalCount
    const totalCount = Number(countValue)
    if (!Array.isArray(records)) throw new Error('The customer repair orders response was not a list.')
    if (!Number.isInteger(totalCount) || totalCount < 0) throw new Error('The customer repair orders response did not include a valid total count.')
    if (currentRequest !== repairRequestId) return

    repairOrderTotalCount.value = totalCount
    const lastPage = Math.max(1, Math.ceil(totalCount / repairPageSize.value))
    if (repairPage.value > lastPage) {
      repairPage.value = lastPage
      return loadRepairOrders()
    }
    repairOrders.value = records
  } catch (error) {
    if (currentRequest === repairRequestId) {
      repairOrdersError.value = toErrorMessage(error, 'Unable to load repair orders for this customer.')
    }
  } finally {
    if (currentRequest === repairRequestId) repairOrdersLoading.value = false
  }
}

async function loadCustomerPayments() {
  const currentRequest = ++customerPaymentRequestId
  if (!canViewPayments.value) {
    customerPayments.value = []
    customerPaymentTotalCount.value = 0
    customerPaymentsError.value = ''
    customerPaymentsLoading.value = false
    customerPaymentsLoaded.value = false
    return
  }
  const customerId = Number(route.params.id)
  if (!Number.isSafeInteger(customerId) || customerId <= 0) {
    customerPaymentsError.value = 'A valid customer ID is required to load payment history.'
    customerPaymentsLoaded.value = false
    return
  }

  customerPaymentsLoading.value = true
  customerPaymentsError.value = ''
  try {
    const response = await getCustomerPayments(customerId, {
      PageNumber: customerPaymentPage.value,
      PageSize: customerPaymentPageSize.value,
    })
    const envelope = response
    const payload = envelope?.Data ?? envelope?.data ?? envelope
    const records = Array.isArray(payload)
      ? payload
      : payload?.Data ?? payload?.data ?? payload?.Items ?? payload?.items
    const countValue = payload?.TotalCount
      ?? payload?.totalCount
      ?? payload?.TotalRecords
      ?? payload?.totalRecords
      ?? envelope?.TotalCount
      ?? envelope?.totalCount
      ?? envelope?.TotalRecords
      ?? envelope?.totalRecords
    const totalCount = Number(countValue ?? (Array.isArray(payload) ? payload.length : NaN))
    if (!Array.isArray(records)) throw new Error('The customer payments response was not a list.')
    if (!Number.isInteger(totalCount) || totalCount < 0) throw new Error('The customer payments response did not include a valid total count.')
    if (currentRequest !== customerPaymentRequestId) return

    customerPaymentTotalCount.value = totalCount
    const lastPage = Math.max(1, Math.ceil(totalCount / customerPaymentPageSize.value))
    if (customerPaymentPage.value > lastPage) {
      customerPaymentPage.value = lastPage
      return loadCustomerPayments()
    }
    customerPayments.value = records
    customerPaymentsLoaded.value = true
  } catch (error) {
    if (currentRequest === customerPaymentRequestId) {
      customerPaymentsError.value = toErrorMessage(error, 'Unable to load payment history for this customer.')
      customerPayments.value = []
      customerPaymentTotalCount.value = 0
      customerPaymentsLoaded.value = false
    }
  } finally {
    if (currentRequest === customerPaymentRequestId) customerPaymentsLoading.value = false
  }
}

async function loadVehicles() {
  const currentRequest = ++vehicleRequestId
  if (!canViewCustomerVehicles.value) {
    vehicles.value = []
    vehiclesError.value = ''
    vehiclesLoading.value = false
    return
  }
  const customerId = route.params.id
  vehiclesLoading.value = true
  vehiclesError.value = ''
  try {
    const response = await http.get(`/customers/${encodeURIComponent(customerId)}/vehicles`, {
      params: { page: vehiclePage.value, pageSize: vehiclePageSize.value },
    })
    const envelope = response.data
    const payload = envelope?.Data ?? envelope?.data ?? envelope
    const records = Array.isArray(payload)
      ? payload
      : payload?.Data ?? payload?.data ?? payload?.items ?? payload?.vehicles ?? []
    if (!Array.isArray(records)) throw new Error('The customer vehicles response was not a list.')
    if (currentRequest !== vehicleRequestId) return

    const lastPage = Math.max(1, Math.ceil(vehicleTotalCount.value / vehiclePageSize.value))
    if (vehiclePage.value > lastPage) {
      vehiclePage.value = lastPage
      return
    }
    vehicles.value = records
  } catch (error) {
    if (currentRequest === vehicleRequestId) {
      vehiclesError.value = toErrorMessage(error, 'Unable to load vehicles for this customer.')
    }
  } finally {
    if (currentRequest === vehicleRequestId) vehiclesLoading.value = false
  }
}

watch(() => route.params.id, () => {
  activeTab.value = 'overview'
  customer.value = getNavigationCustomer()
  if (repairSearchTimeout) clearTimeout(repairSearchTimeout)
  repairRequestId += 1
  repairOrders.value = []
  repairOrdersLoading.value = false
  repairOrdersError.value = ''
  repairSearchQuery.value = ''
  repairStatusFilter.value = ''
  repairStartDate.value = ''
  repairEndDate.value = ''
  repairPage.value = 1
  repairOrderTotalCount.value = 0
  customerPaymentRequestId += 1
  customerPayments.value = []
  customerPaymentsLoading.value = false
  customerPaymentsError.value = ''
  customerPaymentsLoaded.value = false
  customerPaymentPage.value = 1
  customerPaymentTotalCount.value = 0
  vehiclePage.value = 1
  vehicles.value = []
  vehiclesError.value = ''
  loadCustomer()
  loadCustomerPayments()
})

watch(vehicleSearchQuery, (value) => {
  const trimmed = value.trim()
  if (!trimmed) {
    vehicleSearchPage.value = 1
    vehicleSearchResults.value = []
    vehicleSearchTotal.value = 0
    vehicleSearchLoading.value = false
    return
  }

  if (vehicleOpenTimeout.value) {
    clearTimeout(vehicleOpenTimeout.value)
  }

  const timer = setTimeout(() => {
    searchVehicleRegistry()
  }, 250)

  vehicleOpenTimeout.value = timer
})

watch([() => route.params.id, vehiclePage, vehiclePageSize], loadVehicles)

onMounted(() => {
  loadCustomer()
  loadVehicles()
  loadCustomerPayments()
})

onBeforeUnmount(() => {
  if (repairSearchTimeout) clearTimeout(repairSearchTimeout)
  repairRequestId += 1
  customerPaymentRequestId += 1
})
</script>

<style scoped>
.customer-panel-enter-active,
.customer-panel-leave-active {
  transition: opacity 0.25s ease;
}

.customer-panel-enter-from,
.customer-panel-leave-to {
  opacity: 0;
}

.customer-panel-enter-active .customer-panel-body,
.customer-panel-leave-active .customer-panel-body {
  transition: transform 0.3s ease;
}

.customer-panel-enter-from .customer-panel-body,
.customer-panel-leave-to .customer-panel-body {
  transform: translateX(100%);
}

.customer-panel-enter-to .customer-panel-body,
.customer-panel-leave-from .customer-panel-body {
  transform: translateX(0);
}
</style>