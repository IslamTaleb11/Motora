<template>
  <section class="mx-auto w-full max-w-[1680px] space-y-space-lg p-space-md sm:p-space-xl">
    <div v-if="loading" class="flex items-center gap-space-sm rounded-xl border border-outline-variant/40 bg-surface-container-lowest px-space-md py-5 text-body-sm text-secondary">
      <span class="material-symbols-outlined animate-spin text-headline-md text-primary">progress_activity</span>
      Loading check-in details...
    </div>

    <div v-else-if="loadError" class="flex flex-col items-start justify-between gap-space-md rounded-xl border border-error/30 bg-error-container px-space-md py-5 text-body-sm text-on-error-container sm:flex-row sm:items-center">
      <span class="flex items-center gap-2">
        <span class="material-symbols-outlined text-headline-md">error</span>
        {{ loadError }}
      </span>
      <div class="flex items-center gap-2">
        <button class="rounded bg-surface-container-lowest px-space-md py-2 text-label-lg text-on-surface" type="button" @click="loadCheckIn">Retry</button>
        <RouterLink class="rounded px-space-md py-2 text-label-lg underline" to="/vehicle-check-ins">Back to check-ins</RouterLink>
      </div>
    </div>

    <template v-else-if="checkIn">
      <!-- Breadcrumb + title -->
      <div class="flex flex-col gap-space-sm">
        <div class="flex flex-wrap items-center justify-between gap-space-sm">
          <nav class="flex items-center gap-space-xs text-label-md text-on-surface-variant" aria-label="Breadcrumb">
            <RouterLink class="flex items-center gap-1 transition-colors hover:text-primary" to="/vehicle-check-ins">
              <span class="material-symbols-outlined text-[16px]">assignment_turned_in</span>
              <span>Check-Ins</span>
            </RouterLink>
            <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
            <span class="font-mono font-semibold text-on-surface">{{ checkInCode }}</span>
          </nav>
          <RouterLink class="flex items-center gap-space-xs rounded bg-surface-container-low px-2.5 py-1 text-label-sm text-secondary shadow-sm transition-colors hover:bg-surface-container-high hover:text-on-surface" to="/vehicle-check-ins">
            <span class="material-symbols-outlined text-[14px]">arrow_back</span>
            <span>Back to Check-Ins</span>
          </RouterLink>
        </div>

        <div class="flex flex-col justify-between gap-space-md pt-space-xs sm:flex-row sm:items-center">
          <div class="flex flex-wrap items-center gap-space-md">
            <h1 class="text-headline-lg font-semibold tracking-tight text-on-surface">Check-In Details</h1>
            <span class="inline-flex items-center gap-1.5 rounded-full px-2.5 py-0.5 text-label-md font-semibold shadow-sm" :class="statusMeta.badgeClass">
              <span class="relative flex h-2 w-2">
                <span v-if="status === 1" class="absolute inline-flex h-full w-full animate-ping rounded-full opacity-75" :class="statusMeta.dotClass"></span>
                <span class="relative inline-flex h-2 w-2 rounded-full" :class="statusMeta.dotClass"></span>
              </span>
              {{ statusMeta.label }}
            </span>
          </div>
          <div class="flex shrink-0 items-center gap-space-sm">
            <button v-if="canManage" class="flex h-9 shrink-0 items-center gap-space-xs whitespace-nowrap rounded bg-surface-container-lowest px-space-md text-label-lg text-on-surface shadow-sm transition-colors hover:bg-surface-container-low disabled:cursor-not-allowed disabled:opacity-50" type="button" @click="openEdit">
              <span class="material-symbols-outlined text-[18px] text-secondary">edit</span>
              <span>Edit Check-In</span>
            </button>
            <button
              v-if="status !== 3 && status !== 2 && canManage"
              class="flex h-9 shrink-0 items-center gap-space-xs whitespace-nowrap rounded bg-primary px-space-md text-label-lg text-on-primary shadow-sm transition-colors hover:bg-primary-container disabled:cursor-not-allowed disabled:opacity-50"
              type="button"
              :disabled="Boolean(actionLoading)"
              @click="setStatus(3)"
            >
              <span class="material-symbols-outlined text-[18px]" :class="{ 'animate-spin': actionLoading === '3' }">{{ actionLoading === '3' ? 'progress_activity' : 'check_circle' }}</span>
              <span>{{ actionLoading === '3' ? 'Completing...' : 'Complete Check-In' }}</span>
            </button>
          </div>
        </div>
      </div>

      <!-- Progress stepper -->
      <div class="w-full rounded-xl bg-surface-container-lowest p-space-md shadow-sm">
        <div class="grid grid-cols-1 gap-space-md md:grid-cols-3">
          <div v-for="(step, index) in steps" :key="step.key" class="flex items-center gap-space-md" :class="{ 'opacity-60': step.state === 'pending' }">
            <div class="flex h-9 w-9 shrink-0 items-center justify-center rounded-full shadow-sm" :class="step.iconClass">
              <span class="material-symbols-outlined text-[18px]">{{ step.icon }}</span>
            </div>
            <div class="flex min-w-0 flex-col">
              <div class="flex items-center gap-1.5">
                <span class="truncate text-label-lg font-semibold" :class="step.state === 'current' ? 'text-primary' : 'text-on-surface'">{{ index + 1 }}. {{ step.label }}</span>
                <span v-if="step.state === 'current'" class="rounded bg-secondary-container px-1.5 py-0.5 text-[10px] font-label-sm uppercase tracking-wide text-on-secondary-fixed">Current</span>
              </div>
              <span class="truncate text-body-sm text-secondary">{{ step.detail }}</span>
            </div>
          </div>
        </div>
      </div>

      <div class="grid grid-cols-1 items-start gap-space-lg lg:grid-cols-12">
        <!-- Main column -->
        <div class="flex min-w-0 flex-col gap-space-lg lg:col-span-8">
          <!-- Vehicle -->
          <div class="rounded-xl bg-surface-container-lowest p-space-lg shadow-sm">
            <div class="mb-space-md flex items-center justify-between">
              <div class="flex items-center gap-space-sm">
                <span class="material-symbols-outlined text-[20px] text-primary">directions_car</span>
                <h2 class="text-headline-sm font-semibold text-on-surface">Vehicle Information</h2>
              </div>
              <RouterLink v-if="vehicleId && canViewVehicles" class="flex items-center gap-0.5 text-label-md text-primary hover:underline" :to="`/vehicles/${vehicleId}`">
                <span>View Vehicle Details</span>
                <span class="material-symbols-outlined text-[14px]">arrow_forward</span>
              </RouterLink>
            </div>

            <div class="mb-space-md flex flex-col justify-between gap-space-md rounded-lg bg-surface-container-low p-space-md md:flex-row md:items-center">
              <div class="flex flex-col">
                <span class="text-headline-md font-semibold text-on-surface">{{ vehicleTitle }}</span>
                <span class="text-body-sm text-secondary">{{ vehicleSubtitle }}</span>
              </div>
              <div class="inline-flex items-center self-start rounded bg-surface-container-lowest px-3 py-1.5 shadow-sm md:self-auto">
                <span class="mr-2 h-2 w-2 rounded-full bg-primary"></span>
                <span class="font-mono text-[14px] font-bold tracking-widest text-on-surface">{{ plateNumber }}</span>
              </div>
            </div>

            <div class="grid grid-cols-2 gap-space-md pt-space-xs sm:grid-cols-4">
              <div class="flex flex-col">
                <span class="text-label-sm uppercase tracking-wider text-secondary">Year</span>
                <span class="mt-0.5 text-headline-sm font-semibold text-on-surface">{{ vehicleYear || '—' }}</span>
              </div>
              <div class="flex flex-col">
                <span class="text-label-sm uppercase tracking-wider text-secondary">Vehicle Type</span>
                <span class="mt-0.5 truncate text-body-md font-medium text-on-surface">{{ vehicleType || '—' }}</span>
              </div>
              <div class="flex flex-col">
                <span class="text-label-sm uppercase tracking-wider text-secondary">Recorded Mileage</span>
                <span class="mt-0.5 font-mono text-headline-sm text-on-surface">{{ mileageLabel }}</span>
                <span class="text-[10px] font-label-sm text-tertiary">Captured at check-in</span>
              </div>
              <div class="flex flex-col">
                <span class="text-label-sm uppercase tracking-wider text-secondary">Fuel Level ({{ fuelLabel }})</span>
                <div class="mt-1.5 flex h-3 items-center gap-1">
                  <div v-for="segment in 4" :key="segment" class="h-2 flex-1 rounded-sm" :class="segment <= fuelLevel ? 'bg-primary' : 'bg-surface-container-highest'"></div>
                </div>
                <span class="mt-1 text-[10px] font-label-sm text-secondary">{{ fuelDetail }}</span>
              </div>
            </div>
          </div>

          <!-- Customer -->
          <div class="rounded-xl bg-surface-container-lowest p-space-lg shadow-sm">
            <div class="mb-space-md flex items-center justify-between">
              <div class="flex items-center gap-space-sm">
                <span class="material-symbols-outlined text-[20px] text-primary">person</span>
                <h2 class="text-headline-sm font-semibold text-on-surface">Customer Information</h2>
              </div>
              <RouterLink v-if="customerId && canViewCustomers" class="flex items-center gap-0.5 text-label-md text-primary hover:underline" :to="`/customers/${customerId}`">
                <span>View Customer Profile</span>
                <span class="material-symbols-outlined text-[14px]">arrow_forward</span>
              </RouterLink>
            </div>

            <div class="flex flex-col justify-between gap-space-md rounded-lg bg-surface-container-low p-space-md sm:flex-row sm:items-center">
              <div class="flex items-center gap-space-md">
                <div class="flex h-12 w-12 items-center justify-center rounded-full bg-secondary-container text-headline-sm font-semibold text-on-secondary-fixed">{{ customerInitials }}</div>
                <div class="flex min-w-0 flex-col">
                  <div class="flex flex-wrap items-center gap-2">
                    <span class="text-headline-sm font-semibold text-on-surface">{{ customerName }}</span>
                    <span v-if="customerCode" class="rounded bg-surface-container-lowest px-1.5 py-0.5 font-mono text-label-sm text-secondary">{{ customerCode }}</span>
                  </div>
                  <span class="text-body-sm text-secondary">
                    {{ customerDetail || 'Customer record linked to this check-in' }}
                  </span>
                </div>
              </div>
              <div class="flex items-center gap-space-sm self-start sm:self-auto">
                <a v-if="customerPhone" class="flex h-8 items-center gap-1 rounded bg-surface-container-lowest px-2.5 text-label-md text-on-surface shadow-sm transition-colors hover:bg-surface-container-high" :href="`tel:${customerPhone}`">
                  <span class="material-symbols-outlined text-[15px] text-tertiary">call</span>
                  <span>{{ customerPhone }}</span>
                </a>
                <a v-if="customerEmail" class="flex h-8 items-center gap-1 rounded bg-surface-container-lowest px-2.5 text-label-md text-on-surface shadow-sm transition-colors hover:bg-surface-container-high" :href="`mailto:${customerEmail}`">
                  <span class="material-symbols-outlined text-[15px] text-primary">mail</span>
                  <span>Email</span>
                </a>
              </div>
            </div>
          </div>

          <!-- Operational details -->
          <div class="rounded-xl bg-surface-container-lowest p-space-lg shadow-sm">
            <div class="mb-space-md flex items-center justify-between">
              <div class="flex items-center gap-space-sm">
                <span class="material-symbols-outlined text-[20px] text-primary">receipt_long</span>
                <h2 class="text-headline-sm font-semibold text-on-surface">Operational Check-In Details</h2>
              </div>
              <span class="font-mono text-label-sm text-secondary">ID: {{ checkInCode }}</span>
            </div>
            <div class="grid grid-cols-1 gap-space-md sm:grid-cols-2 md:grid-cols-4">
              <div class="rounded-lg bg-surface-container-low p-space-sm">
                <span class="text-label-sm uppercase tracking-wider text-secondary">Received At</span>
                <div class="mt-1 text-label-lg text-on-surface">{{ formatTime(receivedAt) }}</div>
                <div class="text-body-sm text-secondary">{{ formatDate(receivedAt) }}</div>
              </div>
              <div class="rounded-lg bg-surface-container-low p-space-sm">
                <span class="text-label-sm uppercase tracking-wider text-secondary">Intake Channel</span>
                <div class="mt-1">
                  <span v-if="appointmentId" class="inline-flex items-center gap-1 rounded bg-surface-container-lowest px-1.5 py-0.5 text-label-md text-primary shadow-sm">
                    <span class="material-symbols-outlined text-[14px]">link</span>
                    {{ appointmentCode }}
                  </span>
                  <span v-else class="inline-flex items-center gap-1 rounded bg-surface-container-lowest px-1.5 py-0.5 text-label-md text-on-surface-variant shadow-sm">
                    <span class="material-symbols-outlined text-[14px]">directions_walk</span>
                    Walk-in
                  </span>
                </div>
                <div class="mt-0.5 text-body-sm text-secondary">
                  {{ appointmentId ? (appointmentTime ? `Scheduled ${formatTime(appointmentTime)}` : 'Linked appointment') : 'No appointment' }}
                </div>
              </div>
              <div class="rounded-lg bg-surface-container-low p-space-sm">
                <span class="text-label-sm uppercase tracking-wider text-secondary">Created By</span>
                <div class="mt-1 text-label-lg text-on-surface">{{ advisor || '—' }}</div>
                <div class="text-body-sm text-secondary">Service advisor</div>
              </div>
              <div class="rounded-lg bg-surface-container-low p-space-sm">
                <span class="text-label-sm uppercase tracking-wider text-secondary">Completed At</span>
                <div class="mt-1 text-label-lg text-on-surface">{{ completedAt ? formatTime(completedAt) : '—' }}</div>
                <div class="text-body-sm text-secondary">{{ completedAt ? formatDate(completedAt) : 'Not completed yet' }}</div>
              </div>
            </div>
          </div>

          <!-- Complaints -->
          <div class="rounded-xl bg-surface-container-lowest p-space-lg shadow-sm">
            <div class="mb-space-md flex items-center justify-between">
              <div class="flex items-center gap-space-sm">
                <span class="material-symbols-outlined text-[20px] text-error">report_problem</span>
                <h2 class="text-headline-sm font-semibold text-on-surface">Reported Complaints &amp; Symptoms ({{ complaints.length }})</h2>
              </div>
              <span class="text-label-sm text-secondary">{{ complaints.length ? 'Customer reported' : 'None recorded' }}</span>
            </div>

            <div v-if="complaints.length" class="flex flex-col gap-space-md">
              <div v-for="complaint in complaints" :key="complaint.key" class="rounded-lg bg-surface-container-low p-space-md">
                <div class="flex flex-wrap items-center gap-space-xs">
                  <span class="rounded bg-error-container px-1.5 py-0.5 font-mono text-label-sm text-on-error-container">{{ complaint.code }}</span>
                  <h3 class="text-headline-sm font-semibold text-on-surface">{{ complaint.name }}</h3>
                </div>
                <p v-if="complaint.description" class="mt-2 text-body-md text-on-surface-variant">{{ complaint.description }}</p>
                <div class="mt-space-sm flex items-center gap-1 text-[11px] font-label-sm text-secondary">
                  <span class="material-symbols-outlined text-[14px] text-primary">info</span>
                  Customer reported
                </div>
              </div>
            </div>
            <p v-else class="rounded-lg bg-surface-container-low p-space-md text-body-sm text-secondary">
              No complaints are attached to this check-in{{ appointmentId ? ' — they come from the linked appointment.' : '.' }}
            </p>
          </div>

          <!-- Notes -->
          <div class="rounded-xl bg-surface-container-lowest p-space-lg shadow-sm">
            <div class="mb-space-sm flex items-center justify-between">
              <div class="flex items-center gap-space-sm">
                <span class="material-symbols-outlined text-[20px] text-secondary">sticky_note_2</span>
                <h2 class="text-headline-sm font-semibold text-on-surface">Intake &amp; Condition Notes</h2>
              </div>
              <button v-if="canManage" class="flex items-center gap-1 text-label-md text-secondary transition-colors hover:text-on-surface" type="button" @click="openEdit">
                <span class="material-symbols-outlined text-[16px]">edit</span>
                <span>Edit Notes</span>
              </button>
            </div>
            <div class="whitespace-pre-line rounded-lg bg-surface-container-low p-space-md text-body-md text-on-surface">
              {{ notes || 'No notes were recorded at check-in.' }}
            </div>
          </div>

          <!-- Damage photos -->
          <div class="rounded-xl bg-surface-container-lowest p-space-lg shadow-sm">
            <div class="mb-space-md flex items-center justify-between">
              <div class="flex items-center gap-space-sm">
                <span class="material-symbols-outlined text-[20px] text-primary">photo_library</span>
                <h2 class="text-headline-sm font-semibold text-on-surface">Damage Photos ({{ photos.length }})</h2>
              </div>
              <button v-if="canManage" class="flex items-center gap-1 text-label-md text-primary transition-colors hover:text-primary-container" type="button" @click="openEdit">
                <span class="material-symbols-outlined text-[16px]">add_a_photo</span>
                <span>Manage Photos</span>
              </button>
            </div>

            <div v-if="photos.length" class="grid grid-cols-2 gap-space-sm sm:grid-cols-3 md:grid-cols-4">
              <a
                v-for="photo in photos"
                :key="photo.id"
                class="group relative block aspect-square overflow-hidden rounded-lg bg-surface-container-low ring-1 ring-outline-variant/40"
                :href="photo.url || '#'"
                target="_blank"
                rel="noopener"
              >
                <img :src="photo.url" :alt="photo.description || 'Damage photo'" class="h-full w-full object-cover transition-transform duration-200 group-hover:scale-105" />
                <span v-if="photo.description" class="absolute inset-x-0 bottom-0 truncate bg-inverse-surface/70 px-2 py-1 text-[11px] text-white">{{ photo.description }}</span>
              </a>
            </div>
            <p v-else class="rounded-lg bg-surface-container-low p-space-md text-body-sm text-secondary">
              No damage photos were attached. Add them from the edit form.
            </p>
          </div>
        </div>

        <!-- Sidebar -->
        <div class="flex flex-col gap-space-lg lg:col-span-4">
          <div class="rounded-xl bg-surface-container-lowest p-space-md shadow-sm">
            <div class="mb-space-sm flex items-center justify-between">
              <span class="text-label-lg font-semibold text-on-surface">Quick Summary</span>
              <span class="material-symbols-outlined text-[18px] text-secondary">info</span>
            </div>
            <div class="flex flex-col gap-2.5 text-body-sm">
              <div class="flex items-center justify-between py-1">
                <span class="text-secondary">Check-In No.</span>
                <span class="font-mono font-semibold text-on-surface">{{ checkInCode }}</span>
              </div>
              <div class="flex items-center justify-between py-1">
                <span class="text-secondary">Status</span>
                <span class="inline-flex items-center gap-1 rounded-full px-2 py-0.5 text-label-sm font-semibold" :class="statusMeta.badgeClass">
                  <span class="h-1.5 w-1.5 rounded-full" :class="statusMeta.dotClass"></span>
                  {{ statusMeta.label }}
                </span>
              </div>
              <div class="flex items-center justify-between py-1">
                <span class="text-secondary">Intake Timestamp</span>
                <span class="font-medium text-on-surface">{{ formatDateTime(receivedAt) }}</span>
              </div>
              <div class="flex items-center justify-between py-1">
                <span class="text-secondary">License Plate</span>
                <span class="rounded bg-surface-container-low px-1.5 py-0.5 font-mono font-semibold text-on-surface">{{ plateNumber }}</span>
              </div>
              <div class="flex items-center justify-between py-1">
                <span class="text-secondary">Customer</span>
                <span class="max-w-[60%] truncate text-right font-medium text-on-surface">{{ customerName }}</span>
              </div>
              <div class="flex items-center justify-between py-1">
                <span class="text-secondary">Created By</span>
                <span class="font-medium text-on-surface">{{ advisor || '—' }}</span>
              </div>
              <div class="flex items-center justify-between py-1">
                <span class="text-secondary">Linked Appointment</span>
                <span v-if="appointmentId" class="font-mono font-medium text-primary">{{ appointmentCode }}</span>
                <span v-else class="text-secondary">Walk-in</span>
              </div>
              <div class="flex items-center justify-between py-1">
                <span class="text-secondary">Damage Photos</span>
                <span class="font-medium text-on-surface">{{ photos.length }}</span>
              </div>
            </div>
          </div>

          <div class="rounded-xl bg-surface-container-lowest p-space-md shadow-sm">
            <div class="mb-space-sm">
              <span class="text-label-lg font-semibold text-on-surface">Workflow Actions</span>
            </div>
            <div class="flex flex-col gap-space-sm">
              <button
                v-if="status !== 3 && status !== 2 && canManage"
                class="flex h-9 w-full items-center justify-center gap-space-xs rounded bg-primary text-label-lg text-on-primary shadow-sm transition-colors hover:bg-primary-container disabled:cursor-not-allowed disabled:opacity-50"
                type="button"
                :disabled="Boolean(actionLoading)"
                @click="setStatus(3)"
              >
                <span class="material-symbols-outlined text-[18px]">fact_check</span>
                <span>Mark as Completed</span>
              </button>
              <button
                v-if="canManage"
                class="flex h-9 w-full items-center justify-center gap-space-xs rounded bg-surface-container-low text-label-lg text-on-surface shadow-sm transition-colors hover:bg-surface-container-high"
                type="button"
                @click="openEdit"
              >
                <span class="material-symbols-outlined text-[18px] text-primary">edit</span>
                <span>Edit Check-In</span>
              </button>
              <button
                class="flex h-9 w-full items-center justify-center gap-space-xs rounded bg-surface-container-low text-label-lg text-on-surface shadow-sm transition-colors hover:bg-surface-container-high"
                type="button"
                @click="printPage"
              >
                <span class="material-symbols-outlined text-[18px]">print</span>
                <span>Print Check-In Slip</span>
              </button>
              <button
                v-if="status !== 2 && canManage"
                class="flex h-9 w-full items-center justify-center gap-space-xs rounded bg-surface-container-low text-label-lg text-error shadow-sm transition-colors hover:bg-error-container/50 disabled:cursor-not-allowed disabled:opacity-50"
                type="button"
                :disabled="Boolean(actionLoading)"
                @click="cancelOpen = true"
              >
                <span class="material-symbols-outlined text-[18px]">cancel</span>
                <span>Cancel Check-In</span>
              </button>
            </div>
          </div>

          <div class="rounded-xl bg-surface-container-lowest p-space-md shadow-sm">
            <div class="mb-space-sm flex items-center justify-between">
              <span class="text-label-lg font-semibold text-on-surface">Activity</span>
              <span class="material-symbols-outlined text-[18px] text-secondary">history</span>
            </div>
            <div class="relative flex flex-col gap-space-md pl-2">
              <div v-for="event in activity" :key="event.key" class="flex items-start gap-space-sm">
                <div class="mt-1.5 h-2 w-2 shrink-0 rounded-full" :class="event.dotClass"></div>
                <div class="flex flex-col">
                  <span class="text-label-sm text-secondary">{{ event.time }}</span>
                  <span class="text-body-sm font-medium text-on-surface">{{ event.title }}</span>
                  <span v-if="event.detail" class="text-[11px] font-label-sm text-secondary">{{ event.detail }}</span>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </template>

    <!-- Edit check-in modal (same component as the list view) -->
    <CheckInFormModal
      :open="editOpen && canManage"
      :check-in="checkIn"
      @close="editOpen = false"
      @saved="handleSaved"
    />

    <!-- Cancel confirmation -->
    <div v-if="cancelOpen && canManage" class="fixed inset-0 z-[80] flex items-center justify-center bg-inverse-surface/40 p-4 backdrop-blur-sm" role="dialog" aria-modal="true" @click.self="cancelOpen = false">
      <div class="flex w-full max-w-md flex-col gap-space-md rounded-xl bg-surface-container-lowest p-space-lg shadow-xl">
        <div class="flex items-center gap-space-sm text-error">
          <span class="material-symbols-outlined text-[24px]">warning</span>
          <h3 class="text-headline-sm font-semibold text-on-surface">Cancel check-in {{ checkInCode }}?</h3>
        </div>
        <p class="text-body-md text-secondary">
          This sets the status to <strong class="text-on-surface">Cancelled</strong> for
          <strong class="text-on-surface">{{ vehicleTitle }} ({{ plateNumber }})</strong>. The record and its photos stay in the system, and you can move it back to Awaiting later.
        </p>
        <div class="flex items-center justify-end gap-space-sm pt-space-xs">
          <button class="h-9 rounded bg-surface-container-low px-space-md text-label-lg text-on-surface transition-colors hover:bg-surface-container-high" type="button" :disabled="actionLoading === '2'" @click="cancelOpen = false">Dismiss</button>
          <button class="flex h-9 items-center gap-1 rounded bg-error-container px-space-md text-label-lg text-on-error-container transition-colors hover:bg-error hover:text-on-error disabled:opacity-60" type="button" :disabled="actionLoading === '2'" @click="confirmCancel">
            <span v-if="actionLoading === '2'" class="material-symbols-outlined animate-spin text-[16px]">progress_activity</span>
            {{ actionLoading === '2' ? 'Cancelling...' : 'Confirm Cancellation' }}
          </button>
        </div>
      </div>
    </div>
  </section>
</template>

<script setup>
import { computed, onMounted, ref, watch } from 'vue'
import { useRoute } from 'vue-router'
import http from '../api/http.js'
import { toErrorMessage } from '../api/auth.js'
import { toast } from '../composables/useToast.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'
import { formatDistance as formatConfiguredDistance } from '../utils/format.js'
import {
  currentYearInTimeZone,
  formatDate as formatConfiguredDate,
  formatTime as formatConfiguredTime,
  formatDateTime as formatConfiguredDateTime,
  formatYear as formatConfiguredYear,
  zonedTimestamp,
} from '../utils/dateTime.js'
import CheckInFormModal from '../components/checkins/CheckInFormModal.vue'

const route = useRoute()
const { hasPermission } = useCurrentUser()
const canManage = computed(() => hasPermission(PERMISSIONS.VehicleCheckInsEdit))
const canViewCustomers = computed(() => hasPermission(PERMISSIONS.CustomersView))
const canViewVehicles = computed(() => hasPermission(PERMISSIONS.VehiclesView))
const canViewComplaints = computed(() => hasPermission(PERMISSIONS.CustomerComplaintsView))
const canViewAppointments = computed(() => hasPermission(PERMISSIONS.AppointmentsView))

const checkInId = computed(() => Number(route.params.id))

const loading = ref(true)
const loadError = ref('')
const checkIn = ref(null)
const customer = ref(null)
const vehicle = ref(null)
const appointment = ref(null)
const complaintCatalog = ref([])
const actionLoading = ref('')
const cancelOpen = ref(false)
const editOpen = ref(false)

const STATUS_META = {
  0: { label: 'Awaiting', badgeClass: 'bg-secondary-fixed-dim text-on-secondary-fixed', dotClass: 'bg-on-secondary-fixed/60' },
  1: { label: 'In Progress', badgeClass: 'bg-primary-fixed text-primary', dotClass: 'bg-primary' },
  2: { label: 'Cancelled', badgeClass: 'bg-error-container text-on-error-container', dotClass: 'bg-error' },
  3: { label: 'Completed', badgeClass: 'bg-tertiary-fixed text-on-tertiary-fixed', dotClass: 'bg-tertiary' },
}

const FUEL_LABELS = ['Empty', '1/4', '1/2', '3/4', 'Full']

function pick(record, keys, fallback = null) {
  for (const key of keys) {
    const value = record?.[key]
    if (value !== null && value !== undefined && value !== '') return value
  }
  return fallback
}

function unwrap(data) {
  let payload = data
  for (let depth = 0; depth < 3 && payload && !Array.isArray(payload); depth += 1) {
    const nested = payload.Data ?? payload.data
    if (!nested || typeof nested !== 'object') break
    payload = nested
  }
  return payload
}

function listFrom(payload) {
  if (Array.isArray(payload)) return payload
  for (const key of ['items', 'Items', 'records', 'Records', 'results', 'Results', 'data', 'Data', 'complaints', 'Complaints', 'appointments', 'Appointments']) {
    if (Array.isArray(payload?.[key])) return payload[key]
  }
  return []
}

function normalizeComplaint(record, index) {
  return {
    id: pick(record, ['customerComplaintId', 'CustomerComplaintId', 'complaintId', 'ComplaintId', 'id', 'Id'], `c-${index}`),
    name: String(pick(record, ['complaintName', 'ComplaintName', 'name', 'Name', 'title', 'Title'], 'Unnamed complaint')),
    description: String(pick(record, ['description', 'Description'], '')),
    active: String(pick(record, ['isActive', 'IsActive'], true)).toLowerCase() !== 'false',
  }
}

const status = computed(() => Number(pick(checkIn.value, ['status', 'Status'], 0)))
const statusMeta = computed(() => STATUS_META[status.value] ?? STATUS_META[0])

const receivedAt = computed(() => pick(checkIn.value, ['received', 'Received']))
const completedAt = computed(() => pick(checkIn.value, ['completedAt', 'CompletedAt']))
const notes = computed(() => pick(checkIn.value, ['notes', 'Notes'], ''))
const advisor = computed(() => pick(checkIn.value, ['advisor', 'Advisor'], ''))
const customerId = computed(() => pick(checkIn.value, ['customerId', 'CustomerId']))
const vehicleId = computed(() => pick(checkIn.value, ['vehicleId', 'VehicleId']))
const appointmentId = computed(() => pick(checkIn.value, ['appointmentId', 'AppointmentId']))

const checkInCode = computed(() => {
  const id = checkInId.value
  const currentYear = String(currentYearInTimeZone())
  const year = receivedAt.value ? formatConfiguredYear(receivedAt.value, currentYear) : currentYear
  return `CHK-${year}-${String(id).padStart(3, '0')}`
})

const vehicleTitle = computed(() => {
  if (vehicle.value) {
    const name = [pick(vehicle.value, ['manufacturer', 'Manufacturer']), pick(vehicle.value, ['model', 'Model'])].filter(Boolean).join(' ')
    if (name) return name
  }
  return pick(checkIn.value, ['vehicleName', 'VehicleName'], 'Vehicle')
})

const plateNumber = computed(() => pick(vehicle.value, ['plateNumber', 'PlateNumber'])
  ?? pick(checkIn.value, ['licensePlate', 'LicensePlate'], '—'))

const vehicleYear = computed(() => pick(vehicle.value, ['year', 'Year']) ?? '')
const vehicleType = computed(() => pick(vehicle.value, ['vehicleType', 'VehicleType'], ''))

const vehicleSubtitle = computed(() => {
  const parts = []
  if (vehicleYear.value) parts.push(String(vehicleYear.value))
  if (vehicleType.value) parts.push(vehicleType.value)
  const fuels = pick(vehicle.value, ['fuelTypeNames', 'FuelTypeNames'], [])
  if (Array.isArray(fuels) && fuels.length) parts.push(fuels.join(' / '))
  return parts.length ? parts.join(' · ') : 'Vehicle on file'
})

const mileageLabel = computed(() => {
  const value = pick(vehicle.value, ['currentMileage', 'CurrentMileage']) ?? pick(checkIn.value, ['mileage', 'Mileage'])
  return formatConfiguredDistance(value)
})

const fuelLevel = computed(() => Math.min(4, Math.max(0, Number(pick(checkIn.value, ['fuelLevel', 'FuelLevel'], 0)))))
const fuelLabel = computed(() => FUEL_LABELS[fuelLevel.value] ?? fuelLevel.value)
const fuelDetail = computed(() => (fuelLevel.value === 0 ? 'Tank reported empty' : `Approx. ${fuelLevel.value * 25}% of tank`))

const customerName = computed(() => {
  if (customer.value) {
    const name = [pick(customer.value, ['firstName', 'FirstName']), pick(customer.value, ['lastName', 'LastName'])].filter(Boolean).join(' ')
    if (name) return name
  }
  return pick(checkIn.value, ['customerName', 'CustomerName'], 'Customer')
})

const customerInitials = computed(() => customerName.value
  .split(/\s+/)
  .filter(Boolean)
  .slice(0, 2)
  .map((part) => part[0].toUpperCase())
  .join('') || '?')

const customerCode = computed(() => pick(customer.value, ['customerCode', 'CustomerCode'], ''))
const customerPhone = computed(() => pick(customer.value, ['phoneNumber', 'PhoneNumber']) ?? pick(checkIn.value, ['customerPhone', 'CustomerPhone'], ''))
const customerEmail = computed(() => pick(customer.value, ['email', 'Email'], ''))

const customerDetail = computed(() => {
  if (!customer.value) return ''
  const parts = []
  const visits = pick(customer.value, ['vehiclesCount', 'VehiclesCount'])
  if (visits !== null && visits !== undefined) parts.push(`${visits} registered vehicle${Number(visits) === 1 ? '' : 's'}`)
  const active = pick(customer.value, ['isActive', 'IsActive'])
  if (active !== null && active !== undefined) parts.push(Boolean(active) ? 'Active customer' : 'Inactive customer')
  return parts.join(' · ')
})

const appointmentCode = computed(() => (appointmentId.value ? `APT-${String(appointmentId.value).padStart(4, '0')}` : ''))
const appointmentTime = computed(() => pick(appointment.value, ['dateTime', 'DateTime']))

function normalizeComplaintCode(id, index) {
  const numeric = Number(id)
  if (Number.isSafeInteger(numeric) && numeric > 0) return `CMP-${String(numeric).padStart(3, '0')}`
  return `CMP-${String(index + 1).padStart(3, '0')}`
}

const complaintIds = computed(() => {
  const ids = pick(checkIn.value, ['complaintIds', 'ComplaintIds'], [])
  return Array.isArray(ids) ? ids.map(Number).filter((id) => Number.isSafeInteger(id) && id > 0) : []
})

const complaints = computed(() => complaintIds.value.map((id, index) => {
  const match = complaintCatalog.value.find((item) => Number(item.id) === id)
  return {
    key: id,
    code: normalizeComplaintCode(id, index),
    name: match?.name ?? `Complaint #${id}`,
    description: match?.description ?? '',
  }
}))

const photos = computed(() => {
  const images = pick(checkIn.value, ['damageImages', 'DamageImages'], [])
  if (!Array.isArray(images)) return []
  return images.map((image) => ({
    id: pick(image, ['id', 'Id']),
    url: pick(image, ['url', 'Url']),
    description: pick(image, ['description', 'Description'], ''),
    createdAt: pick(image, ['createdAt', 'CreatedAt']),
  })).filter((image) => image.url)
})

const steps = computed(() => {
  const isCancelled = status.value === 2
  const isCompleted = status.value === 3
  const isActive = status.value === 1

  return [
    {
      key: 'created',
      label: 'Check-In Created',
      detail: [formatDateTimeShort(receivedAt.value), advisor.value].filter(Boolean).join(' · ') || 'Received at the workshop',
      icon: 'done',
      state: 'done',
      iconClass: 'bg-tertiary-container text-on-tertiary',
    },
    {
      key: 'progress',
      label: isCancelled ? 'Cancelled' : 'In Progress',
      detail: isCancelled
        ? 'Work was stopped before completion'
        : isCompleted
          ? 'Work finished'
          : isActive
            ? 'Active — service work in progress'
            : 'Waiting to start',
      icon: isCancelled ? 'cancel' : 'directions_car',
      state: isCancelled ? 'pending' : isCompleted ? 'done' : isActive ? 'current' : 'pending',
      iconClass: isCancelled
        ? 'bg-surface-container-high text-secondary'
        : isCompleted
          ? 'bg-tertiary-container text-on-tertiary'
          : isActive
            ? 'bg-primary text-on-primary ring-4 ring-primary/20'
            : 'bg-surface-container-high text-secondary',
    },
    {
      key: 'completed',
      label: 'Completed',
      detail: completedAt.value ? formatDateTimeShort(completedAt.value) : 'Awaiting completion',
      icon: 'build',
      state: isCompleted ? 'done' : 'pending',
      iconClass: isCompleted ? 'bg-tertiary-container text-on-tertiary' : 'bg-surface-container-high text-secondary',
    },
  ]
})

const activity = computed(() => {
  const events = []
  if (completedAt.value) {
    events.push({
      key: 'completed',
      time: formatDateTime(completedAt.value),
      title: 'Check-in completed',
      detail: advisor.value ? `Marked by ${advisor.value}` : '',
      dotClass: 'bg-tertiary',
    })
  }
  if (status.value === 2) {
    events.push({
      key: 'cancelled',
      time: completedAt.value ? formatDateTime(completedAt.value) : '—',
      title: 'Check-in cancelled',
      detail: 'Status changed to Cancelled',
      dotClass: 'bg-error',
    })
  }
  if (status.value === 1) {
    events.push({
      key: 'progress',
      time: formatDateTime(receivedAt.value),
      title: 'Work started',
      detail: 'Status changed to In Progress',
      dotClass: 'bg-primary',
    })
  }
  events.push({
    key: 'created',
    time: formatDateTime(receivedAt.value),
    title: appointmentId.value ? 'Vehicle received with linked appointment' : 'Vehicle received as walk-in',
    detail: [`Odometer ${mileageLabel.value}`, advisor.value ? `Advisor ${advisor.value}` : ''].filter(Boolean).join(' · '),
    dotClass: 'bg-surface-container-highest',
  })
  return events
})

function formatDate(value) {
  return formatConfiguredDate(value)
}

function formatTime(value) {
  return formatConfiguredTime(value)
}

function formatDateTime(value) {
  return formatConfiguredDateTime(value)
}

function formatDateTimeShort(value) {
  return formatConfiguredDateTime(value)
}

async function loadCheckIn() {
  loading.value = true
  loadError.value = ''
  try {
    const response = await http.get(`/vehicle-check-ins/${checkInId.value}`)
    const payload = unwrap(response.data)
    if (!payload || pick(payload, ['id', 'Id']) === null) {
      throw new Error('Check-in not found')
    }
    checkIn.value = payload
  } catch (error) {
    checkIn.value = null
    loadError.value = toErrorMessage(error, 'Unable to load this check-in.')
  } finally {
    loading.value = false
  }
}

async function loadRelated() {
  if (!checkIn.value) return
  const tasks = []

  if (customerId.value && canViewCustomers.value) {
    tasks.push(
      http.get(`/customers/${customerId.value}`)
        .then((response) => { customer.value = unwrap(response.data) })
        .catch(() => { customer.value = null }),
    )
  } else {
    customer.value = null
  }

  if (vehicleId.value && canViewVehicles.value) {
    tasks.push(
      http.get(`/vehicles/${vehicleId.value}`)
        .then((response) => { vehicle.value = unwrap(response.data) })
        .catch(() => { vehicle.value = null }),
    )
  } else {
    vehicle.value = null
  }

  // Full complaint catalog, then map the ids stored on the check-in.
  if (canViewComplaints.value) {
    tasks.push((async () => {
      const records = []
      for (let page = 1; page <= 20; page += 1) {
        const response = await http.get('/CustomerComplaints', {
          params: { Page: page, PageSize: 200, Filter: 1 },
        })
        const batch = listFrom(unwrap(response.data))
        records.push(...batch)
        if (batch.length < 200) break
      }
      complaintCatalog.value = records.map(normalizeComplaint).filter((item) => item.active)
    })().catch(() => { complaintCatalog.value = [] }))
  } else {
    complaintCatalog.value = []
  }

  if (appointmentId.value && canViewAppointments.value) {
    tasks.push((async () => {
      const load = async (params) => {
        const response = await http.get('/appointments', { params })
        return listFrom(unwrap(response.data)).find((item) => Number(pick(item, ['id', 'Id'])) === Number(appointmentId.value)) ?? null
      }
      let match = await load({ page: 1, pageSize: 200 }).catch(() => null)
      if (!match) match = await load({ status: 0, page: 1, pageSize: 200 }).catch(() => null)
      appointment.value = match
    })())
  } else {
    appointment.value = null
  }

  await Promise.allSettled(tasks)
}

function buildUpdatePayload(nextStatus) {
  const current = checkIn.value
  const payload = {
    VehicleId: Number(pick(current, ['vehicleId', 'VehicleId'])),
    CustomerId: Number(pick(current, ['customerId', 'CustomerId'])),
    FuelLevel: Number(pick(current, ['fuelLevel', 'FuelLevel'], 0)),
    Notes: pick(current, ['notes', 'Notes'], null),
    CheckInAt: zonedTimestamp(receivedAt.value) || new Date().toISOString(),
    Status: nextStatus,
  }

  const linkedAppointment = pick(current, ['appointmentId', 'AppointmentId'])
  if (linkedAppointment) payload.AppointmentId = Number(linkedAppointment)

  const ids = pick(current, ['complaintIds', 'ComplaintIds'], [])
  if (!linkedAppointment && Array.isArray(ids) && ids.length) {
    payload.ComplaintIds = ids.map(Number)
  }

  return payload
}

async function setStatus(nextStatus) {
  if (!canManage.value || actionLoading.value) return
  actionLoading.value = String(nextStatus)
  try {
    await http.put(`/vehicle-check-ins/${checkInId.value}`, buildUpdatePayload(nextStatus))
    toast.success(nextStatus === 3 ? 'Check-in marked as completed.' : 'Check-in updated.')
    cancelOpen.value = false
    await loadCheckIn()
    await loadRelated()
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to update this check-in.'))
  } finally {
    actionLoading.value = ''
  }
}

function confirmCancel() {
  setStatus(2)
}

function openEdit() {
  if (!canManage.value) return
  editOpen.value = true
}

async function handleSaved() {
  await loadCheckIn()
  await loadRelated()
}

function printPage() {
  window.print()
}

onMounted(async () => {
  await loadCheckIn()
  await loadRelated()
})

watch(checkInId, async () => {
  await loadCheckIn()
  await loadRelated()
})
</script>
