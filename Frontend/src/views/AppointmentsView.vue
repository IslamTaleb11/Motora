<template>
  <section class="mx-auto w-full max-w-[1680px] p-space-md sm:p-space-xl">
    <div v-if="notice" class="mb-space-lg flex items-center justify-between gap-space-sm rounded-xl border border-outline-variant/40 bg-surface-container-lowest px-space-md py-space-sm shadow-sm" role="status">
      <div class="flex items-center gap-space-sm">
        <span class="material-symbols-outlined text-headline-md text-tertiary">check_circle</span>
        <p class="text-body-sm text-secondary">{{ notice }}</p>
      </div>
      <button class="rounded-lg p-1 text-secondary hover:text-on-surface" type="button" aria-label="Dismiss notification" @click="notice = ''"><span class="material-symbols-outlined text-headline-sm">close</span></button>
    </div>

    <div class="mb-space-lg flex flex-col justify-between gap-space-md sm:flex-row sm:items-end">
      <div>
        <nav class="mb-1 flex flex-wrap items-center gap-1.5 text-label-md text-on-surface-variant" aria-label="Breadcrumb">
          <span>Workshop Operations</span>
          <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
          <span class="font-semibold text-on-surface">Schedule</span>
        </nav>
        <h1 class="text-headline-xl font-semibold tracking-tight text-on-surface">Appointments</h1>
        <p class="mt-0.5 text-body-lg text-secondary">Manage workshop bookings, bay availability, and customer arrivals.</p>
      </div>
      <div class="flex shrink-0 items-center gap-space-sm self-start sm:self-auto">
        <button v-if="canExport" class="flex h-9 items-center gap-1.5 rounded-lg bg-surface-container-lowest px-space-md text-label-lg text-on-surface shadow-sm transition-colors hover:bg-surface-container-low" type="button" @click="exportCsv">
          <span class="material-symbols-outlined text-headline-md text-secondary">file_download</span>Export CSV
        </button>
        <button v-if="canCreate" class="flex h-9 items-center gap-1.5 rounded-lg bg-primary px-space-lg text-label-lg font-medium text-on-primary shadow-sm transition-colors hover:bg-primary-container" type="button" @click="openCreate">
          <span class="material-symbols-outlined text-headline-md">add</span>New Appointment
        </button>
      </div>
    </div>

    <div class="mb-space-lg flex flex-col gap-space-md rounded-xl bg-surface-container-lowest p-space-md shadow-sm">
      <div class="flex flex-col items-stretch justify-between gap-space-md lg:flex-row lg:items-center">
        <div class="flex flex-col gap-space-sm sm:flex-row sm:items-center">
          <div class="relative w-full sm:w-[min(34rem,48vw)]">
            <span class="material-symbols-outlined absolute left-3 top-1/2 -translate-y-1/2 text-headline-md text-secondary">search</span>
            <input ref="searchInput" v-model="search" class="h-9 w-full rounded-lg bg-surface-container-low pl-10 pr-10 text-body-sm text-on-surface placeholder:text-secondary transition-colors focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" placeholder="Search customer, plate, VIN, or appointment ID..." type="search" aria-label="Search appointments" />
            <button v-if="search" class="absolute right-2.5 top-1/2 -translate-y-1/2 text-secondary hover:text-on-surface" type="button" aria-label="Clear search" @click="search = ''"><span class="material-symbols-outlined text-headline-md">close</span></button>
          </div>
          <div class="inline-flex self-start rounded-lg bg-surface-container-low p-0.5" role="group" aria-label="Appointment view">
            <button class="flex h-8 items-center gap-1 rounded-md px-space-md text-label-md transition-colors" :class="view === 'list' ? 'bg-surface-container-lowest font-semibold text-on-surface shadow-sm' : 'text-secondary hover:text-on-surface'" type="button" @click="view = 'list'"><span class="material-symbols-outlined text-[16px]">format_list_bulleted</span>List</button>
            <button class="flex h-8 items-center gap-1 rounded-md px-space-md text-label-md transition-colors" :class="view === 'calendar' ? 'bg-surface-container-lowest font-semibold text-on-surface shadow-sm' : 'text-secondary hover:text-on-surface'" type="button" @click="view = 'calendar'"><span class="material-symbols-outlined text-[16px]">calendar_view_week</span>Calendar</button>
          </div>
        </div>
        <div class="flex flex-wrap items-center gap-space-sm">
          <button class="flex h-9 items-center gap-1 rounded-lg px-space-sm text-label-md text-secondary transition-colors hover:bg-surface-container-low hover:text-on-surface" type="button" @click="resetFilters"><span class="material-symbols-outlined text-headline-md">filter_alt_off</span>Reset</button>
        </div>
      </div>
      <div class="flex flex-wrap items-center justify-between gap-space-sm border-t border-outline-variant/20 pt-space-sm">
        <div class="flex flex-wrap items-center gap-1" role="group" aria-label="Filter appointments by status">
          <button v-for="tab in statusTabs" :key="tab.value" class="rounded-lg px-space-md py-1.5 text-label-md transition-colors" :class="statusFilter === tab.value ? 'bg-primary font-semibold text-on-primary' : 'bg-surface-container-low text-secondary hover:text-on-surface'" type="button" @click="setStatus(tab.value)">{{ tab.label }} <span :class="statusFilter === tab.value ? 'text-on-primary/75' : 'text-secondary/75'">({{ tab.count ?? '—' }})</span></button>
        </div>
        <label class="flex h-9 items-center gap-2 rounded-lg bg-surface-container-low px-space-sm text-label-md text-secondary">
          <span class="material-symbols-outlined text-headline-sm text-primary">calendar_month</span>
          <span>Date</span>
          <input v-model="dateFilter" class="min-w-0 bg-transparent text-body-sm text-on-surface focus:outline-none" type="date" aria-label="Filter appointments by date" />
          <button v-if="dateFilter" class="rounded p-0.5 text-secondary hover:text-on-surface" type="button" aria-label="Clear appointment date filter" @click="dateFilter = ''"><span class="material-symbols-outlined text-headline-sm">close</span></button>
        </label>
      </div>
      <p v-if="appointmentCountsError" class="border-t border-outline-variant/20 pt-space-sm text-label-sm text-error" role="alert">
        {{ appointmentCountsError }} <button class="ml-1 font-semibold text-primary underline" type="button" @click="loadAppointmentCounts">Retry</button>
      </p>
    </div>

    <div>
      <div class="min-w-0 overflow-hidden rounded-xl bg-surface-container-lowest shadow-sm">
        <ScrollableTable v-if="view === 'list'" scroll-class="w-full">
          <table class="w-full min-w-[1080px] border-collapse text-left">
            <thead class="bg-surface-container-low text-label-sm uppercase tracking-wider text-secondary">
              <tr>
                <th class="px-space-md py-3 font-semibold first:pl-space-lg">ID</th>
                <th class="px-space-md py-3 font-semibold">Customer</th>
                <th class="px-space-md py-3 font-semibold">Vehicle</th>
                <th class="px-space-md py-3 font-semibold">Date &amp; Time</th>
                <th class="px-space-md py-3 font-semibold">Service Scope / Notes</th>
                <th class="px-space-md py-3 font-semibold">Status</th>
                <th class="px-space-md py-3 font-semibold">Active</th>
                <th class="px-space-md py-3 text-right font-semibold last:pr-space-lg">Actions</th>
              </tr>
            </thead>
            <tbody v-if="appointmentsError">
              <tr><td colspan="8" class="px-space-lg py-space-xl text-center text-body-sm text-error">{{ appointmentsError }} <button class="ml-2 font-semibold text-primary underline" type="button" @click="loadAppointments">Retry</button></td></tr>
            </tbody>
            <tbody v-else-if="appointmentsLoading">
              <tr><td colspan="8" class="px-space-lg py-space-xl text-center text-body-sm text-secondary">Loading appointments...</td></tr>
            </tbody>
            <tbody v-else-if="visibleAppointments.length" class="text-body-sm text-on-surface">
              <tr v-for="appointment in visibleAppointments" :key="appointment.id" class="group border-t border-outline-variant/20 transition-colors hover:bg-surface-container-low/60">
                <td class="whitespace-nowrap px-space-md py-3 first:pl-space-lg"><span class="font-mono font-semibold text-primary">{{ appointment.id }}</span></td>
                <td class="min-w-44 px-space-md py-3"><span class="block font-semibold text-on-surface">{{ appointment.customer }}</span><span class="font-mono text-label-sm text-secondary">{{ appointment.phone }}</span></td>
                <td class="min-w-48 px-space-md py-3"><span class="block font-medium">{{ appointment.vehicle }}</span><span class="font-mono text-label-sm text-secondary">{{ appointment.plate }}</span></td>
                <td class="whitespace-nowrap px-space-md py-3"><span class="block font-medium">{{ formatDate(appointment.date) }}</span><span class="text-label-sm text-secondary">{{ formatAppointmentTime(appointment) }}</span></td>
                <td class="max-w-64 px-space-md py-3"><span class="block truncate font-medium" :title="appointment.service">{{ appointment.service }}</span><span class="block truncate text-label-sm text-secondary" :title="appointment.notes">{{ appointment.notes }}</span></td>
                <td class="whitespace-nowrap px-space-md py-3"><span class="rounded px-2 py-1 text-label-sm font-semibold" :class="statusClass(appointment.status)">{{ appointment.status }}</span></td>
                <td class="whitespace-nowrap px-space-md py-3">{{ appointment.isActive ? 'Yes' : 'No' }}</td>
                <td class="whitespace-nowrap px-space-md py-3 text-right last:pr-space-lg">
                  <button class="rounded-lg p-1.5 text-secondary transition-colors hover:bg-surface-container hover:text-primary" type="button" :aria-label="`View ${appointment.id}`" title="View appointment" @click="selectedAppointment = appointment"><span class="material-symbols-outlined text-headline-md">visibility</span></button>
                  <button v-if="canEdit" class="rounded-lg p-1.5 text-secondary transition-colors hover:bg-surface-container hover:text-primary" type="button" :aria-label="`Edit ${appointment.id}`" title="Edit appointment" @click="openEdit(appointment)"><span class="material-symbols-outlined text-headline-md">edit_calendar</span></button>
                </td>
              </tr>
            </tbody>
            <tbody v-else>
              <tr><td colspan="8" class="px-space-lg py-space-xl text-center text-body-sm text-secondary">No appointments match these filters.</td></tr>
            </tbody>
          </table>
        </ScrollableTable>
        <div v-else class="p-space-md">
          <div class="mb-space-md flex items-center justify-between">
            <button class="flex h-8 items-center gap-1 rounded-lg px-space-sm text-label-md text-secondary hover:bg-surface-container-low" type="button" @click="calendarOffset -= 7"><span class="material-symbols-outlined">chevron_left</span>Previous week</button>
            <p class="text-label-lg font-semibold text-on-surface">{{ calendarHeading }}</p>
            <button class="flex h-8 items-center gap-1 rounded-lg px-space-sm text-label-md text-secondary hover:bg-surface-container-low" type="button" @click="calendarOffset += 7">Next week<span class="material-symbols-outlined">chevron_right</span></button>
          </div>
          <p v-if="appointmentsError" class="py-space-lg text-center text-body-sm text-error">{{ appointmentsError }} <button class="ml-2 font-semibold text-primary underline" type="button" @click="loadAppointments">Retry</button></p>
          <p v-else-if="appointmentsLoading" class="py-space-lg text-center text-body-sm text-secondary">Loading appointments...</p>
          <div v-else class="grid grid-cols-1 gap-space-sm md:grid-cols-2 xl:grid-cols-7">
            <article v-for="day in calendarDays" :key="day.date" class="min-h-36 rounded-lg border border-outline-variant/30 bg-surface-container-low/40 p-space-sm">
              <div class="mb-space-sm flex items-center justify-between">
                <span class="text-label-sm font-semibold uppercase text-secondary">{{ day.weekday }}</span>
                <span class="flex h-7 w-7 items-center justify-center rounded-full text-label-md font-semibold" :class="day.date === today ? 'bg-primary text-on-primary' : 'text-on-surface'">{{ day.day }}</span>
              </div>
              <button v-for="appointment in appointmentsForDay(day.date)" :key="appointment.id" class="mb-1 w-full rounded-lg border-l-2 border-primary bg-primary/5 p-2 text-left transition-colors hover:bg-primary/10" type="button" @click="selectedAppointment = appointment">
                <span class="block truncate text-label-sm font-semibold text-on-surface">{{ formatAppointmentTime(appointment) }} · {{ appointment.customer }}</span>
                <span class="block truncate text-label-sm text-secondary">{{ appointment.vehicle }}</span>
              </button>
              <p v-if="!appointmentsForDay(day.date).length" class="pt-2 text-label-sm text-secondary/70">No bookings</p>
            </article>
          </div>
        </div>
        <div class="flex flex-col items-center justify-between gap-space-sm bg-surface-container-low px-space-md py-3 text-label-sm text-secondary sm:flex-row">
          <span>Showing <strong class="font-medium text-on-surface">{{ displayStart }}–{{ displayEnd }}</strong> of <strong class="font-medium text-on-surface">{{ pageTotalCount }}</strong> appointments</span>
          <div class="flex items-center gap-space-md">
            <label class="flex items-center gap-1.5">Rows per page:
              <select v-model.number="pageSize" class="cursor-pointer rounded bg-surface-container-lowest py-1 pl-2 pr-5 font-medium text-on-surface focus:outline-none">
                <option :value="10">10</option><option :value="20">20</option><option :value="50">50</option><option :value="100">100</option><option :value="200">200</option>
              </select>
            </label>
            <div class="inline-flex items-center gap-1">
                <button class="flex h-7 w-7 items-center justify-center rounded hover:bg-surface-container-lowest disabled:opacity-40" :disabled="page <= 1 || appointmentsLoading" aria-label="First appointments page" type="button" @click="page = 1"><span class="material-symbols-outlined text-headline-sm">first_page</span></button>
              <button class="flex h-7 w-7 items-center justify-center rounded hover:bg-surface-container-lowest disabled:opacity-40" :disabled="page <= 1 || appointmentsLoading" aria-label="Previous appointments page" type="button" @click="page -= 1"><span class="material-symbols-outlined text-headline-sm">chevron_left</span></button>
              <span class="px-2 text-label-sm text-on-surface">Page {{ page }} of {{ totalPages }}</span>
              <button class="flex h-7 w-7 items-center justify-center rounded hover:bg-surface-container-lowest disabled:opacity-40" :disabled="page >= totalPages || appointmentsLoading" aria-label="Next appointments page" type="button" @click="page += 1"><span class="material-symbols-outlined text-headline-sm">chevron_right</span></button>
                <button class="flex h-7 w-7 items-center justify-center rounded hover:bg-surface-container-lowest disabled:opacity-40" :disabled="page >= totalPages || appointmentsLoading" aria-label="Last appointments page" type="button" @click="page = totalPages"><span class="material-symbols-outlined text-headline-sm">last_page</span></button>
            </div>
          </div>
        </div>
      </div>
    </div>

    <div v-if="formOpen && canManage" class="fixed inset-0 z-[80] flex items-center justify-center bg-inverse-surface/40 p-4 backdrop-blur-sm" role="dialog" aria-modal="true" aria-labelledby="appointment-form-title" @click.self="closeForm">
      <section class="flex max-h-[92vh] w-full max-w-2xl flex-col overflow-hidden rounded-xl bg-surface-container-lowest shadow-2xl">
        <header class="flex items-center justify-between gap-space-md border-b border-outline-variant/30 bg-surface-container-low p-space-lg">
          <div><h2 id="appointment-form-title" class="text-headline-md font-semibold text-on-surface">{{ editingId ? 'Edit Appointment' : 'New Customer Appointment' }}</h2><p class="mt-0.5 text-body-sm text-secondary">Enter customer, vehicle, and booking details.</p></div>
          <button class="rounded-lg p-1 text-secondary hover:bg-surface-container hover:text-on-surface disabled:cursor-not-allowed disabled:opacity-50" type="button" aria-label="Close dialog" :disabled="savingAppointment" @click="closeForm"><span class="material-symbols-outlined">close</span></button>
        </header>
        <form class="space-y-space-md overflow-y-auto p-space-lg" @submit.prevent="saveAppointment">
          <p v-if="formError" class="rounded-lg bg-error-container px-space-md py-2 text-body-sm text-on-error-container" role="alert">{{ formError }}</p>
          <div class="grid gap-space-md sm:grid-cols-2">
            <div class="sm:col-span-2">
              <p class="mb-1.5 text-label-md font-semibold text-on-surface">Customer *</p>
              <AppointmentCustomerPicker
                v-if="canViewCustomers"
                :model-value="selectedCustomer"
                :initial-search="editingCustomerName"
                :initial-selection-name="editingCustomerName"
                @update:model-value="handleCustomerSelection"
              />
            </div>
            <div>
              <label class="text-label-md font-semibold text-on-surface">Customer vehicle *
                <select v-model="form.vehicleId" class="mt-1.5 h-9 w-full rounded-lg bg-surface-container-low px-space-md text-body-md font-normal text-on-surface outline-none focus:ring-2 focus:ring-primary/20" required :disabled="!form.customerId || vehiclesLoading || !vehicles.length">
                  <option value="">{{ vehiclesLoading ? 'Loading vehicles...' : !form.customerId ? 'Select a customer first' : 'Select a vehicle' }}</option>
                  <option v-for="vehicle in vehicles" :key="vehicle.id" :value="String(vehicle.id)">{{ vehicle.name }} · {{ vehicle.plate }}</option>
                </select>
              </label>
              <span v-if="vehiclesError" class="mt-1 flex items-center justify-between text-label-sm font-normal text-error" role="alert">
                {{ vehiclesError }} <button class="text-primary disabled:opacity-50" type="button" :disabled="savingAppointment" @click="loadCustomerVehicles">Retry</button>
              </span>
              <span v-if="form.customerId && !vehiclesError && (vehiclePage > 1 || vehiclesHasNext)" class="mt-1 flex items-center justify-between text-label-sm font-normal text-secondary">
                <span>Vehicle page {{ vehiclePage }}</span>
                <span class="flex gap-2">
                  <button class="text-primary disabled:opacity-40" type="button" :disabled="vehiclePage <= 1 || vehiclesLoading || savingAppointment" @click="changeVehiclePage(-1)">Previous</button>
                  <button class="text-primary disabled:opacity-40" type="button" :disabled="!vehiclesHasNext || vehiclesLoading || savingAppointment" @click="changeVehiclePage(1)">Next</button>
                </span>
              </span>
            </div>
            <div class="sm:col-span-2">
              <p class="text-label-md font-semibold text-on-surface">Complaints *</p>
              <div class="mt-1.5 max-h-48 space-y-1 overflow-y-auto rounded-lg bg-surface-container-low p-space-sm">
                <p v-if="complaintsLoading" class="px-2 py-1 text-body-sm text-secondary">Loading complaints...</p>
                <p v-else-if="!complaints.length" class="px-2 py-1 text-body-sm text-secondary">No complaints available.</p>
                <label v-for="complaint in complaints" :key="complaint.id" class="flex cursor-pointer items-center gap-2 rounded-md px-2 py-1.5 text-body-sm text-on-surface hover:bg-surface-container">
                  <input v-model="form.complaintIds" class="accent-primary" type="checkbox" :value="String(complaint.id)" :disabled="complaintsLoading" />
                  <span>{{ complaint.name }}</span>
                </label>
              </div>
              <p class="mt-1 text-label-sm text-secondary">Select all complaints that apply.</p>
              <span v-if="complaintsError" class="mt-1 flex items-center justify-between text-label-sm font-normal text-error" role="alert">
                {{ complaintsError }} <button class="text-primary disabled:opacity-50" type="button" :disabled="savingAppointment" @click="loadComplaints">Retry</button>
              </span>
            </div>
            <label class="text-label-md font-semibold text-on-surface">Scheduled date *
              <input v-model="form.date" class="mt-1.5 h-9 w-full rounded-lg bg-surface-container-low px-space-md text-body-md font-normal text-on-surface outline-none focus:ring-2 focus:ring-primary/20" type="date" required />
            </label>
            <label class="text-label-md font-semibold text-on-surface">Preferred time slot *
              <input v-model="form.time" class="mt-1.5 h-9 w-full rounded-lg bg-surface-container-low px-space-md text-body-md font-normal text-on-surface outline-none focus:ring-2 focus:ring-primary/20" type="time" required />
            </label>
            <label class="text-label-md font-semibold text-on-surface">Status *
              <select v-model="form.status" class="mt-1.5 h-9 w-full rounded-lg bg-surface-container-low px-space-md text-body-md font-normal text-on-surface outline-none focus:ring-2 focus:ring-primary/20" required @change="handleStatusChange">
                <option value="Confirmed">Confirmed</option>
                <option value="Cancelled">Cancelled</option>
                <option value="Completed">Completed</option>
              </select>
            </label>
            <label v-if="editingId" class="flex items-center gap-2 self-end rounded-lg bg-surface-container-low px-space-md py-2 text-label-md font-semibold text-on-surface">
              <input v-model="form.isActive" class="h-4 w-4 accent-primary" type="checkbox" :disabled="savingAppointment || !canActivateStatus(form.status)" />
              Active
            </label>
          </div>
          <div class="flex justify-end gap-space-sm border-t border-outline-variant/30 pt-space-md">
            <button class="h-9 rounded-lg bg-surface-container-low px-space-md text-label-lg text-on-surface hover:bg-surface-container disabled:cursor-not-allowed disabled:opacity-50" type="button" :disabled="savingAppointment" @click="closeForm">Cancel</button>
            <button class="flex h-9 items-center gap-1.5 rounded-lg bg-primary px-space-lg text-label-lg font-semibold text-on-primary hover:bg-primary-container disabled:cursor-not-allowed disabled:opacity-50" type="submit" :disabled="savingAppointment"><span v-if="savingAppointment" class="material-symbols-outlined animate-spin text-headline-sm">progress_activity</span><span v-else class="material-symbols-outlined text-headline-sm">check</span>{{ savingAppointment ? 'Saving...' : editingId ? 'Save Changes' : 'Save Appointment' }}</button>
          </div>
        </form>
      </section>
    </div>

    <div v-if="selectedAppointment" class="fixed inset-0 z-[80] flex items-center justify-center bg-inverse-surface/40 p-4 backdrop-blur-sm" role="dialog" aria-modal="true" aria-labelledby="appointment-detail-title" @click.self="selectedAppointment = null">
      <section class="flex max-h-[92vh] w-full max-w-lg flex-col overflow-hidden rounded-xl bg-surface-container-lowest shadow-2xl">
        <header class="flex items-start justify-between gap-space-md border-b border-outline-variant/30 bg-surface-container-low p-space-lg">
          <div class="min-w-0">
            <div class="mb-2 flex flex-wrap items-center gap-2">
              <p class="font-mono text-label-sm font-semibold text-primary">{{ selectedAppointment.id }}</p>
              <span class="rounded-full px-2.5 py-1 text-label-sm font-semibold" :class="statusClass(selectedAppointment.status)">{{ selectedAppointment.status }}</span>
              <span class="rounded-full px-2.5 py-1 text-label-sm font-semibold" :class="selectedAppointment.isActive ? 'bg-tertiary-fixed/30 text-on-tertiary-fixed-variant' : 'bg-surface-container-high text-secondary'">{{ selectedAppointment.isActive ? 'Active' : 'Inactive' }}</span>
            </div>
            <h2 id="appointment-detail-title" class="truncate text-headline-md font-semibold text-on-surface">{{ selectedAppointment.customer }}</h2>
          </div>
          <button class="shrink-0 rounded-lg p-1 text-secondary hover:bg-surface-container hover:text-on-surface" type="button" aria-label="Close details" @click="selectedAppointment = null"><span class="material-symbols-outlined">close</span></button>
        </header>
        <div class="space-y-space-md overflow-y-auto p-space-lg">
          <div class="grid grid-cols-2 gap-space-sm">
            <div class="rounded-lg bg-primary/5 p-space-md">
              <p class="flex items-center gap-1.5 text-label-sm font-semibold uppercase tracking-wide text-secondary"><span class="material-symbols-outlined text-[16px] text-primary">calendar_month</span>Scheduled</p>
              <p class="mt-1.5 font-semibold text-on-surface">{{ formatDate(selectedAppointment.date) }}</p>
              <p class="text-body-sm text-secondary">{{ formatAppointmentTime(selectedAppointment) }}</p>
            </div>
            <div class="rounded-lg bg-surface-container-low p-space-md">
              <p class="flex items-center gap-1.5 text-label-sm font-semibold uppercase tracking-wide text-secondary"><span class="material-symbols-outlined text-[16px] text-primary">directions_car</span>Vehicle</p>
              <p class="mt-1.5 font-semibold text-on-surface">{{ selectedAppointment.vehicle }}</p>
              <p class="text-body-sm text-secondary">{{ selectedAppointment.plate }}</p>
            </div>
          </div>
          <div class="rounded-lg border border-outline-variant/30 p-space-md">
            <p class="text-label-sm font-semibold uppercase tracking-wide text-secondary">Customer</p>
            <p class="mt-1 font-semibold text-on-surface">{{ selectedAppointment.customer }}</p>
            <p class="text-body-sm text-secondary">{{ selectedAppointment.phone }}</p>
          </div>
          <div class="rounded-lg border border-outline-variant/30 p-space-md">
            <p class="text-label-sm font-semibold uppercase tracking-wide text-secondary">Complaints</p>
            <p class="mt-1 text-body-sm text-on-surface">{{ selectedAppointment.service }}</p>
          </div>
          <div v-if="selectedAppointment.notes" class="rounded-lg border border-outline-variant/30 p-space-md">
            <p class="text-label-sm font-semibold uppercase tracking-wide text-secondary">Notes</p>
            <p class="mt-1 whitespace-pre-line text-body-sm text-on-surface">{{ selectedAppointment.notes }}</p>
          </div>
        </div>
        <footer class="flex justify-end gap-space-sm border-t border-outline-variant/30 bg-surface-container-low p-space-md">
          <button class="h-9 rounded-lg bg-surface-container-lowest px-space-md text-label-lg text-on-surface hover:bg-surface-container" type="button" @click="selectedAppointment = null">Close</button>
          <button v-if="canManage" class="flex h-9 items-center gap-1.5 rounded-lg bg-primary px-space-md text-label-lg font-medium text-on-primary hover:bg-primary-container" type="button" @click="openEdit(selectedAppointment)"><span class="material-symbols-outlined text-headline-sm">edit</span>Edit appointment</button>
        </footer>
      </section>
    </div>
  </section>
</template>

<script setup>
import { computed, onBeforeUnmount, onMounted, reactive, ref, watch } from 'vue'
import AppointmentCustomerPicker from '../components/customers/AppointmentCustomerPicker.vue'
import http from '../api/http.js'
import { toErrorMessage } from '../api/auth.js'
import { toast } from '../composables/useToast.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'
import { downloadCsv } from '../utils/downloadCsv.js'
import {
  addDaysToDateKey,
  dateKeyFromValue,
  dayOfMonthFromDateKey,
  formatDate as formatConfiguredDate,
  formatTime as formatConfiguredTime,
  startOfWeekDateKey,
  timeKeyFromValue,
  todayDateKey,
  weekdayFromDateKey,
  workshopWallClockToUtc,
} from '../utils/dateTime.js'

const { hasPermission } = useCurrentUser()
const canExport = computed(() => hasPermission(PERMISSIONS.AppointmentsExport))
const canCreate = computed(() => hasPermission(PERMISSIONS.AppointmentsCreate))
const canEdit = computed(() => hasPermission(PERMISSIONS.AppointmentsEdit))
const canManage = computed(() => canCreate.value || canEdit.value)
const canViewCustomers = computed(() => hasPermission(PERMISSIONS.CustomersView))
const canViewCustomerVehicles = computed(() => hasPermission(PERMISSIONS.CustomerVehiclesView))
const canViewComplaints = computed(() => hasPermission(PERMISSIONS.CustomerComplaintsView))
const today = computed(() => todayDateKey())
const vehiclePageSize = 4
const complaintsPageSize = 100
const appointments = ref([])
const appointmentsLoading = ref(false)
const appointmentsError = ref('')
const totalCount = ref(0)
const appointmentCounts = ref({ all: null, confirmed: null, cancelled: null, completed: null })
const appointmentSearchCounts = ref(null)
const appointmentCountsError = ref('')
let appointmentsRequestId = 0
let appointmentSearchTimer = null

const search = ref('')
const searchInput = ref(null)
const statusFilter = ref('all')
const dateFilter = ref('')
const page = ref(1)
const pageSize = ref(10)
const view = ref('list')
const calendarOffset = ref(0)
const formOpen = ref(false)
const editingId = ref('')
const formError = ref('')
const savingAppointment = ref(false)
const selectedAppointment = ref(null)
const notice = ref('')
const selectedCustomer = ref(null)
const editingCustomerName = ref('')
const vehicles = ref([])
const vehiclesLoading = ref(false)
const vehiclesError = ref('')
const vehiclePage = ref(1)
const vehiclesHasNext = ref(false)
const complaints = ref([])
const complaintsLoading = ref(false)
const complaintsError = ref('')
let vehiclesRequestId = 0
let complaintsRequestId = 0
const form = reactive({
  customerId: '',
  vehicleId: '',
  complaintIds: [],
  date: today.value,
  time: '',
  status: 'Confirmed',
  isActive: true,
})
const hasAppointmentSearch = computed(() => Boolean(search.value.trim()))
const pageTotalCount = computed(() => {
  const countKey = statusFilter.value === 'all' ? 'all' : statusFilter.value.toLowerCase()
  if (hasAppointmentSearch.value) return appointmentSearchCounts.value?.[countKey] ?? totalCount.value
  if (dateFilter.value) return totalCount.value
  return appointmentCounts.value[countKey] ?? totalCount.value
})
const totalPages = computed(() => Math.max(1, Math.ceil(pageTotalCount.value / pageSize.value)))
const statusTabs = computed(() => {
  const counts = hasAppointmentSearch.value ? appointmentSearchCounts.value : appointmentCounts.value
  return [
    { label: 'All Appointments', value: 'all', count: counts?.all },
    ...['Confirmed', 'Cancelled', 'Completed'].map((status) => ({
      label: status,
      value: status,
      count: counts?.[status.toLowerCase()],
    })),
  ]
})

const filteredAppointments = computed(() => {
  return [...appointments.value].sort((first, second) => `${second.date} ${second.time}`.localeCompare(`${first.date} ${first.time}`))
})
const visibleAppointments = computed(() => filteredAppointments.value)
const displayStart = computed(() => appointments.value.length ? (page.value - 1) * pageSize.value + 1 : 0)
const displayEnd = computed(() => appointments.value.length ? displayStart.value + appointments.value.length - 1 : 0)
const calendarStartKey = computed(() => {
  const base = dateFilter.value || today.value
  return startOfWeekDateKey(addDaysToDateKey(base, calendarOffset.value))
})
const calendarDays = computed(() => Array.from({ length: 7 }, (_, index) => {
  const date = addDaysToDateKey(calendarStartKey.value, index)
  return {
    date,
    day: dayOfMonthFromDateKey(date),
    weekday: weekdayFromDateKey(date),
  }
}))
const calendarHeading = computed(() => {
  const first = calendarStartKey.value
  const last = addDaysToDateKey(first, 6)
  return `${formatConfiguredDate(first)} — ${formatConfiguredDate(last)}`
})

watch([page, pageSize, statusFilter, dateFilter], (next, previous) => {
  const queryChanged = next[1] !== previous[1] || next[2] !== previous[2] || next[3] !== previous[3]
  if (queryChanged && next[0] !== 1) {
    page.value = 1
    return
  }
  loadAppointments()
})
watch(totalPages, (lastPage) => { if (page.value > lastPage) page.value = lastPage })
watch(search, () => {
  page.value = 1
  appointmentSearchCounts.value = null
  if (appointmentSearchTimer) clearTimeout(appointmentSearchTimer)
  appointmentSearchTimer = setTimeout(loadAppointments, search.value.trim() ? 300 : 0)
})

function setStatus(status) {
  statusFilter.value = status
}

function resetFilters() {
  search.value = ''
  statusFilter.value = 'all'
  dateFilter.value = ''
  page.value = 1
}

function formatDate(value) {
  return formatConfiguredDate(value)
}

function statusClass(status) {
  if (status === 'Completed') return 'bg-tertiary-fixed/30 text-on-tertiary-fixed-variant'
  if (status === 'Confirmed') return 'bg-primary/10 text-primary'
  if (status === 'In Progress') return 'bg-secondary-container text-on-secondary-fixed'
  if (status === 'Cancelled' || status === 'No Show') return 'bg-error-container text-on-error-container'
  return 'bg-surface-container-high text-on-surface'
}

function appointmentsForDay(date) {
  return filteredAppointments.value.filter((appointment) => appointment.date === date)
}

function resetForm() {
  Object.assign(form, {
    customerId: '', vehicleId: '', complaintIds: [], date: today.value, time: '', status: 'Confirmed', isActive: true,
  })
  selectedCustomer.value = null
  vehiclePage.value = 1
  vehicles.value = []
  vehiclesError.value = ''
  vehiclesHasNext.value = false
}

function openCreate() {
  if (!canManage.value) return
  editingId.value = ''
  formError.value = ''
  editingCustomerName.value = ''
  resetForm()
  formOpen.value = true
  loadComplaints()
}

function openEdit(appointment) {
  if (!canManage.value) return
  selectedAppointment.value = null
  editingId.value = appointment.id
  formError.value = ''
  editingCustomerName.value = appointment.customer
  resetForm()
  const customerId = appointment.customerId
  const vehicleId = appointment.vehicleId
  const vehicleSelection = vehicleId === null || vehicleId === undefined
    ? null
    : {
        id: vehicleId,
        name: appointment.vehicle === 'Vehicle'
          ? [appointment.vehicleMake, appointment.vehicleModel, appointment.vehicleYear].filter((part) => part && part !== '—').join(' ') || appointment.vehicle
          : appointment.vehicle,
        plate: appointment.plate,
      }
  Object.assign(form, {
    customerId: customerId === null || customerId === undefined ? '' : String(customerId),
    vehicleId: vehicleId === null || vehicleId === undefined ? '' : String(vehicleId),
    complaintIds: appointment.complaintIds.map(String),
    date: appointment.date,
    time: appointment.time,
    status: appointment.status,
    isActive: appointment.isActive,
  })
  if (customerId !== null && customerId !== undefined) {
    selectedCustomer.value = {
      id: customerId,
      name: appointment.customer,
      phone: appointment.phone,
      code: '',
      vehicleCount: Number(getValue(appointment.raw, ['vehicleCount', 'VehicleCount']) ?? 0) || 0,
    }
  }
  formOpen.value = true
  loadCustomerVehicles(vehicleSelection)
  const editingAppointmentId = appointment.id
  loadComplaints().then(() => {
    if (!formOpen.value || editingId.value !== editingAppointmentId) return
    const matchedIds = appointment.complaintNames
      .map((name) => complaints.value.find((item) => item.name.trim().toLowerCase() === name.trim().toLowerCase())?.id)
      .filter((id) => id !== null && id !== undefined)
      .map(String)
    form.complaintIds = [...new Set([...form.complaintIds, ...matchedIds])]
  })
}

function closeForm() {
  if (savingAppointment.value) return
  formOpen.value = false
  formError.value = ''
}

function canActivateStatus(status) {
  return status !== 'Cancelled' && status !== 'Completed'
}

function handleStatusChange() {
  if (!canActivateStatus(form.status)) form.isActive = false
}

function showFormError(message) {
  formError.value = message
  toast.error(message)
}

async function saveAppointment() {
  if (!(editingId.value ? canEdit.value : canCreate.value) || savingAppointment.value) return
  const customer = selectedCustomer.value
  const vehicle = vehicles.value.find((item) => String(item.id) === form.vehicleId)
  const selectedComplaints = complaints.value.filter((item) => form.complaintIds.includes(String(item.id)))
  if (!customer || !vehicle || !selectedComplaints.length || !form.date || !form.time) {
    showFormError('Select a customer, vehicle, at least one complaint, date, and time to save this appointment.')
    return
  }
  const customerId = Number(customer.id)
  const vehicleId = Number(vehicle.id)
  const complaintIds = selectedComplaints.map((complaint) => Number(complaint.id))
  if (![customerId, vehicleId, ...complaintIds].every((id) => Number.isSafeInteger(id) && id > 0)) {
    showFormError('The selected customer, vehicle, or complaint has an invalid ID.')
    return
  }

  const appointmentDetails = {
    customer: customer.name,
    phone: customer.phone,
    vehicle: vehicle.name,
    plate: vehicle.plate,
    date: form.date,
    time: form.time,
    service: selectedComplaints.map((complaint) => complaint.name).join(', '),
    complaintNames: selectedComplaints.map((complaint) => complaint.name),
    complaintIds,
    complaintId: complaintIds[0],
    notes: selectedComplaints.map((complaint) => complaint.description).filter(Boolean).join('\n'),
    status: form.status,
  }
  const appointmentDate = workshopWallClockToUtc(`${form.date}T${form.time}`)
  if (!appointmentDate || (!editingId.value && appointmentDate.getTime() <= Date.now())) {
    showFormError('The appointment date and time must be in the future.')
    return
  }
  const payload = {
    CustomerId: customerId,
    VehicleId: vehicleId,
    ComplainIds: complaintIds,
    DateTime: appointmentDate.toISOString(),
    Status: { Confirmed: 0, Cancelled: 1, Completed: 2 }[form.status],
    IsActive: canActivateStatus(form.status) && form.isActive,
  }

  savingAppointment.value = true
  formError.value = ''
  let saved = false
  try {
    if (editingId.value) {
      await http.put(`/appointments/${encodeURIComponent(editingId.value)}`, payload)
      toast.success('Appointment updated successfully.')
    } else {
      await http.post('/appointments', payload)
      toast.success('Appointment created successfully.')
    }
    saved = true
  } catch (error) {
    showFormError(toErrorMessage(error, editingId.value ? 'Unable to update the appointment.' : 'Unable to create the appointment.'))
  } finally {
    savingAppointment.value = false
    if (saved) {
      closeForm()
      await Promise.all([loadAppointments(), loadAppointmentCounts()])
    }
  }
}

function handleCustomerSelection(customer) {
  selectedCustomer.value = customer
  form.customerId = selectedCustomer.value?.id === null || selectedCustomer.value?.id === undefined
    ? ''
    : String(selectedCustomer.value.id)
  vehiclePage.value = 1
  loadCustomerVehicles()
}

function unwrapPayload(data) {
  let payload = data
  for (let depth = 0; depth < 3 && payload && !Array.isArray(payload); depth += 1) {
    const nested = payload.Data ?? payload.data
    if (!nested || typeof nested !== 'object') break
    payload = nested
  }
  return payload
}

function getRecords(payload) {
  if (Array.isArray(payload)) return payload
  for (const key of ['items', 'Items', 'customers', 'Customers', 'vehicles', 'Vehicles', 'complaints', 'Complaints', 'records', 'Records', 'results', 'Results']) {
    if (Array.isArray(payload?.[key])) return payload[key]
  }
  return null
}

function getValue(record, keys) {
  for (const key of keys) {
    if (record?.[key] !== null && record?.[key] !== undefined && record?.[key] !== '') return record[key]
  }
  return null
}

function getPageCount(...sources) {
  const totalPages = getValue(sources[0], ['totalPages', 'TotalPages', 'pageCount', 'PageCount'])
    ?? getValue(sources[1], ['totalPages', 'TotalPages', 'pageCount', 'PageCount'])
  const parsed = Number(totalPages)
  return Number.isFinite(parsed) && parsed > 0 ? Math.trunc(parsed) : null
}

function getTotalCount(...sources) {
  const total = getValue(sources[0], ['totalCount', 'TotalCount', 'totalItems', 'TotalItems', 'totalRecords', 'TotalRecords', 'total', 'Total'])
    ?? getValue(sources[1], ['totalCount', 'TotalCount', 'totalItems', 'TotalItems', 'totalRecords', 'TotalRecords', 'total', 'Total'])
  const parsed = Number(total)
  if (total === null || !Number.isFinite(parsed) || parsed < 0) return null
  return Math.trunc(parsed)
}

function getAppointmentCounts(...sources) {
  const countValue = (keys) => {
    const raw = getValue(sources[0], keys) ?? getValue(sources[1], keys)
    const parsed = Number(raw)
    return raw !== null && Number.isFinite(parsed) && parsed >= 0 ? Math.trunc(parsed) : null
  }
  return {
    all: countValue(['all', 'All', 'total', 'Total', 'totalCount', 'TotalCount']),
    confirmed: countValue(['confirmed', 'Confirmed', 'confirmedCount', 'ConfirmedCount']),
    cancelled: countValue(['cancelled', 'Cancelled', 'canceled', 'Canceled', 'cancelledCount', 'CancelledCount', 'canceledCount', 'CanceledCount']),
    completed: countValue(['completed', 'Completed', 'completedCount', 'CompletedCount']),
  }
}

function parseAppointmentCount(record, keys, label) {
  const value = getValue(record, keys)
  const count = Number(value)
  if (value === null || !Number.isFinite(count) || count < 0) {
    throw new Error(`The ${label} appointment count was invalid.`)
  }
  return Math.trunc(count)
}

async function loadAppointmentCounts() {
  appointmentCountsError.value = ''
  try {
    const response = await http.get('/appointments/count')
    const payload = unwrapPayload(response.data)
    if (!payload || typeof payload !== 'object' || Array.isArray(payload)) {
      throw new Error('The appointment counts response was invalid.')
    }
    appointmentCounts.value = {
      all: parseAppointmentCount(payload, ['all', 'All', 'total', 'Total', 'totalCount', 'TotalCount'], 'all'),
      confirmed: parseAppointmentCount(payload, ['confirmed', 'Confirmed', 'confirmedCount', 'ConfirmedCount'], 'confirmed'),
      cancelled: parseAppointmentCount(payload, ['cancelled', 'Cancelled', 'canceled', 'Canceled', 'cancelledCount', 'CancelledCount', 'canceledCount', 'CanceledCount'], 'cancelled'),
      completed: parseAppointmentCount(payload, ['completed', 'Completed', 'completedCount', 'CompletedCount'], 'completed'),
    }
  } catch (error) {
    appointmentCountsError.value = toErrorMessage(error, 'Unable to load appointment counts.')
  }
}

function formatAppointmentTime(appointment) {
  if (!appointment) return '—'
  const fallback = appointment.time || '—'
  const source = appointment.dateTime || (appointment.date && appointment.time ? `${appointment.date}T${appointment.time}` : '')
  return source ? formatConfiguredTime(source, fallback) : fallback
}

function normalizeAppointment(record, index) {
  const customerRecord = getValue(record, ['customer', 'Customer'])
  const vehicleRecord = getValue(record, ['vehicle', 'Vehicle'])
  const complaintRecord = getValue(record, ['complaint', 'Complaint', 'customerComplaint', 'CustomerComplaint'])
  const dateTime = getValue(record, ['dateTime', 'DateTime', 'appointmentDateTime', 'AppointmentDateTime'])
  const dateTimeString = dateTime ? String(dateTime) : ''
  const dateKey = dateTimeString ? dateKeyFromValue(dateTimeString) : ''
  const timeKey = dateTimeString ? timeKeyFromValue(dateTimeString) : ''
  const customerFirstName = getValue(record, ['customerFirstName', 'CustomerFirstName']) ?? ''
  const customerLastName = getValue(record, ['customerLastName', 'CustomerLastName']) ?? ''
  const customerName = `${customerFirstName} ${customerLastName}`.trim()
  const vehiclePlate = getValue(record, ['vehiclePlateNumber', 'VehiclePlateNumber', 'plateNumber', 'PlateNumber', 'registrationNumber', 'RegistrationNumber'])
    ?? getValue(vehicleRecord, ['plateNumber', 'PlateNumber', 'registrationNumber', 'RegistrationNumber'])
  const vehicleYear = getValue(record, ['vehicleYear', 'VehicleYear'])
    ?? getValue(vehicleRecord, ['year', 'Year'])
  const vehicleMake = getValue(record, ['vehicleMake', 'VehicleMake'])
    ?? getValue(vehicleRecord, ['make', 'Make', 'companyName', 'CompanyName'])
  const vehicleModel = getValue(record, ['vehicleModel', 'VehicleModel'])
    ?? getValue(vehicleRecord, ['model', 'Model', 'modelName', 'ModelName'])
  const vehicleName = [vehicleMake, vehicleModel, vehicleYear].filter((part) => part !== null && part !== undefined && part !== '').join(' ')
  const complaintList = getValue(record, ['complaints', 'Complaints', 'customerComplaints', 'CustomerComplaints'])
  const complaintNamesValue = getValue(record, ['complaintNames', 'ComplaintNames'])
  const complaintNames = [
    ...(Array.isArray(complaintNamesValue) ? complaintNamesValue.map((item) => typeof item === 'object' ? getValue(item, ['complaintName', 'ComplaintName', 'name', 'Name']) : item) : complaintNamesValue ? [complaintNamesValue] : []),
    ...(Array.isArray(complaintList) ? complaintList.map((item) => getValue(item, ['complaintName', 'ComplaintName', 'name', 'Name'])) : []),
    getValue(record, ['complaintName', 'ComplaintName', 'complainName', 'ComplainName']),
    getValue(complaintRecord, ['complaintName', 'ComplaintName', 'name', 'Name']),
  ].filter(Boolean).map(String)
  const complaintIdsValue = getValue(record, ['complaintIds', 'ComplaintIds', 'complainIds', 'ComplainIds'])
  const complaintId = getValue(record, ['customerComplaintId', 'CustomerComplaintId', 'complaintId', 'ComplaintId', 'complainId', 'ComplainId'])
    ?? getValue(complaintRecord, ['customerComplaintId', 'CustomerComplaintId', 'complaintId', 'ComplaintId', 'id', 'Id'])
  const complaintIds = [
    ...(Array.isArray(complaintIdsValue) ? complaintIdsValue.map((item) => typeof item === 'object' ? getValue(item, ['customerComplaintId', 'CustomerComplaintId', 'complaintId', 'ComplaintId', 'id', 'Id']) : item) : []),
    ...(Array.isArray(complaintList) ? complaintList.map((item) => getValue(item, ['customerComplaintId', 'CustomerComplaintId', 'complaintId', 'ComplaintId', 'id', 'Id'])) : []),
    complaintId,
  ].filter((id) => id !== null && id !== undefined && id !== '')
  const complaintName = complaintNames.join(', ')
  const rawStatus = getValue(record, ['status', 'Status', 'appointmentStatus', 'AppointmentStatus'])
  const numericStatus = Number(rawStatus)
  const status = rawStatus !== null && Number.isInteger(numericStatus)
    ? ({ 0: 'Confirmed', 1: 'Cancelled', 2: 'Completed' }[numericStatus] ?? String(rawStatus))
    : String(rawStatus ?? 'Confirmed')
  return {
    id: String(getValue(record, ['appointmentId', 'AppointmentId', 'id', 'Id']) ?? `APT-${index + 1}`),
    customerId: getValue(record, ['customerId', 'CustomerId']) ?? getValue(customerRecord, ['customerId', 'CustomerId', 'id', 'Id']),
    customer: String(getValue(record, ['customerName', 'CustomerName', 'fullName', 'FullName']) ?? (customerName || getValue(customerRecord, ['fullName', 'FullName', 'name', 'Name']) || '—')),
    phone: String(getValue(record, ['customerPhoneNumber', 'CustomerPhoneNumber', 'customerPhone', 'CustomerPhone', 'phoneNumber', 'PhoneNumber']) ?? getValue(customerRecord, ['phoneNumber', 'PhoneNumber', 'phone', 'Phone']) ?? '—'),
    vehicleId: getValue(record, ['vehicleId', 'VehicleId']) ?? getValue(vehicleRecord, ['vehicleId', 'VehicleId', 'id', 'Id']),
    vehicle: String(getValue(record, ['vehicleName', 'VehicleName']) ?? getValue(vehicleRecord, ['name', 'Name', 'modelCompany', 'ModelCompany', 'vehicleName', 'VehicleName']) ?? (vehicleName || 'Vehicle')),
    plate: String(vehiclePlate ?? '—'),
    vehicleYear: vehicleYear ?? '—',
    vehicleMake: String(vehicleMake ?? '—'),
    vehicleModel: String(vehicleModel ?? '—'),
    date: dateKey || String(getValue(record, ['date', 'Date']) ?? ''),
    time: timeKey || String(getValue(record, ['time', 'Time']) ?? ''),
    dateTime: dateTimeString,
    duration: String(getValue(record, ['duration', 'Duration']) ?? '—'),
    service: String(getValue(record, ['complaintName', 'ComplaintName', 'complainName', 'ComplainName']) ?? (complaintName || getValue(complaintRecord, ['complaintName', 'ComplaintName', 'name', 'Name']) || '—')),
    complaintId,
    complaintIds: [...new Set(complaintIds.map(String))],
    complaintNames,
    notes: String(getValue(record, ['notes', 'Notes', 'description', 'Description']) ?? getValue(complaintRecord, ['description', 'Description']) ?? ''),
    status,
    isActive: Boolean(getValue(record, ['isActive', 'IsActive']) ?? true),
    createdAt: getValue(record, ['createdAt', 'CreatedAt']),
    updatedAt: getValue(record, ['updatedAt', 'UpdatedAt']),
    raw: record,
  }
}

async function loadAppointments() {
  const requestId = ++appointmentsRequestId
  appointmentsLoading.value = true
  appointmentsError.value = ''
  try {
    const params = {
      page: page.value,
      pageSize: pageSize.value,
    }
    const statusValues = { Confirmed: 0, Cancelled: 1, Completed: 2 }
    if (statusFilter.value in statusValues) params.status = statusValues[statusFilter.value]
    if (dateFilter.value) params.date = dateFilter.value
    const searchTerm = search.value.trim()
    if (searchTerm) params.searchTerm = searchTerm

    const response = await http.get(searchTerm ? '/appointments/search' : '/appointments', { params })
    const payload = unwrapPayload(response.data)
    const records = getRecords(payload)
    if (!records) throw new Error('The appointments response was not a list.')
    if (requestId !== appointmentsRequestId) return
    appointments.value = records.map(normalizeAppointment)
    const parsedTotal = getTotalCount(payload, response.data)
    const parsedPageCount = getPageCount(payload, response.data)
    totalCount.value = parsedTotal
      ?? (parsedPageCount !== null ? parsedPageCount * pageSize.value : (page.value - 1) * pageSize.value + records.length)
    if (searchTerm) {
      appointmentSearchCounts.value = getAppointmentCounts(payload, response.data)
      appointmentCountsError.value = ''
    } else {
      appointmentSearchCounts.value = null
    }
  } catch (error) {
    if (requestId === appointmentsRequestId) {
      appointments.value = []
      totalCount.value = 0
      appointmentsError.value = toErrorMessage(error, 'Unable to load appointments.')
      if (search.value.trim()) appointmentSearchCounts.value = null
    }
  } finally {
    if (requestId === appointmentsRequestId) appointmentsLoading.value = false
  }
}

function normalizeVehicle(record, index) {
  const id = getValue(record, ['vehicleId', 'VehicleId', 'id', 'Id']) ?? `vehicle-${index}`
  const name = getValue(record, ['name', 'Name', 'modelCompany', 'ModelCompany', 'vehicleName', 'VehicleName'])
    || [getValue(record, ['companyName', 'CompanyName', 'make', 'Make']), getValue(record, ['modelName', 'ModelName', 'model', 'Model'])].filter(Boolean).join(' ')
    || 'Vehicle'
  return {
    id,
    name: String(name),
    plate: String(getValue(record, ['plateNumber', 'PlateNumber', 'registrationNumber', 'RegistrationNumber']) ?? '—'),
  }
}

function normalizeComplaint(record, index) {
  const rawActive = getValue(record, ['isActive', 'IsActive', 'active', 'Active'])
  const rawStatus = getValue(record, ['status', 'Status'])
  const active = rawActive !== null
    ? ['true', '1', 'active'].includes(String(rawActive).toLowerCase())
    : !['inactive', 'deactivated', '0', 'false'].includes(String(rawStatus ?? '').toLowerCase())
  return {
    id: getValue(record, ['customerComplaintId', 'CustomerComplaintId', 'complaintId', 'ComplaintId', 'id', 'Id']) ?? `complaint-${index}`,
    name: String(getValue(record, ['complaintName', 'ComplaintName', 'name', 'Name', 'title', 'Title']) ?? 'Unnamed complaint'),
    description: String(getValue(record, ['description', 'Description', 'complaintDescription', 'ComplaintDescription']) ?? ''),
    active,
  }
}

function changeVehiclePage(offset) {
  vehiclePage.value = Math.max(1, vehiclePage.value + offset)
  loadCustomerVehicles()
}

async function loadCustomerVehicles(preselectedVehicle = null) {
  if (!canViewCustomerVehicles.value) {
    vehicles.value = []
    vehiclesLoading.value = false
    vehiclesError.value = ''
    vehiclesHasNext.value = false
    return
  }
  const requestId = ++vehiclesRequestId
  const customerId = form.customerId
  form.vehicleId = preselectedVehicle ? String(preselectedVehicle.id) : ''
  vehicles.value = []
  vehiclesError.value = ''
  vehiclesHasNext.value = false
  if (!customerId) {
    vehiclesLoading.value = false
    return
  }
  vehiclesLoading.value = true
  try {
    const response = await http.get(`/customers/${encodeURIComponent(customerId)}/vehicles`, {
      params: { page: vehiclePage.value, pageSize: vehiclePageSize },
    })
    const payload = unwrapPayload(response.data)
    const records = getRecords(payload)
    if (!records) throw new Error('The customer vehicles response was not a list.')
    if (requestId !== vehiclesRequestId) return
    vehicles.value = records.map(normalizeVehicle)
    if (preselectedVehicle && !vehicles.value.some((vehicle) => String(vehicle.id) === String(preselectedVehicle.id))) {
      vehicles.value.unshift({
        ...preselectedVehicle,
        name: preselectedVehicle.name || 'Vehicle',
        plate: preselectedVehicle.plate || '—',
      })
    }
    const totalPages = getPageCount(payload, response.data)
    const totalCount = getValue(payload, ['totalCount', 'TotalCount', 'totalItems', 'TotalItems', 'totalRecords', 'TotalRecords', 'total', 'Total'])
      ?? getValue(response.data, ['totalCount', 'TotalCount', 'totalItems', 'TotalItems', 'totalRecords', 'TotalRecords', 'total', 'Total'])
      ?? selectedCustomer.value?.vehicleCount
    vehiclesHasNext.value = totalPages !== null
      ? vehiclePage.value < totalPages
      : totalCount !== null
        ? vehiclePage.value * vehiclePageSize < Number(totalCount)
        : records.length === vehiclePageSize
  } catch (error) {
    if (requestId === vehiclesRequestId) {
      vehiclesError.value = toErrorMessage(error, 'Unable to load vehicles for this customer.')
      vehiclesHasNext.value = false
    }
  } finally {
    if (requestId === vehiclesRequestId) vehiclesLoading.value = false
  }
}

async function loadComplaints() {
  if (!canViewComplaints.value) {
    complaints.value = []
    complaintsLoading.value = false
    complaintsError.value = ''
    return
  }
  const requestId = ++complaintsRequestId
  complaintsLoading.value = true
  complaintsError.value = ''
  try {
    const allRecords = []
    let currentPage = 1
    let lastPage = null
    do {
      const response = await http.get('/CustomerComplaints', {
        params: { Page: currentPage, PageSize: complaintsPageSize, Filter: 1 },
      })
      const payload = unwrapPayload(response.data)
      const records = getRecords(payload)
      if (!records) throw new Error('The customer complaints response was not a list.')
      if (requestId !== complaintsRequestId) return
      allRecords.push(...records)
      lastPage = getPageCount(payload, response.data)
      if (lastPage === null && records.length < complaintsPageSize) break
      currentPage += 1
    } while (lastPage === null || currentPage <= lastPage)
    if (requestId === complaintsRequestId) {
      complaints.value = allRecords.map(normalizeComplaint).filter((complaint) => complaint.active)
    }
  } catch (error) {
    if (requestId === complaintsRequestId) {
      complaints.value = []
      complaintsError.value = toErrorMessage(error, 'Unable to load customer complaints.')
    }
  } finally {
    if (requestId === complaintsRequestId) complaintsLoading.value = false
  }
}

async function exportCsv() {
  if (!canExport.value) return
  try {
    await downloadCsv('/appointments/export/csv', 'appointments.csv')
    toast.success('Appointments exported')
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to export appointments.'))
  }
}

function handleKeyboard(event) {
  const target = event.target
  const typing = target instanceof HTMLElement
    && (target.isContentEditable || ['INPUT', 'TEXTAREA', 'SELECT'].includes(target.tagName))
  if (event.key === '/' && !typing && !formOpen.value) {
    event.preventDefault()
    searchInput.value?.focus()
  }
  if (event.key === 'Escape' && !savingAppointment.value) {
    formOpen.value = false
    selectedAppointment.value = null
  }
}

onMounted(() => {
  window.addEventListener('keydown', handleKeyboard)
  loadAppointmentCounts()
  loadAppointments()
})
onBeforeUnmount(() => {
  window.removeEventListener('keydown', handleKeyboard)
  if (appointmentSearchTimer) clearTimeout(appointmentSearchTimer)
})
</script>
