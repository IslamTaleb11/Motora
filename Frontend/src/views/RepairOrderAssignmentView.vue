<template>
  <section class="mx-auto w-full max-w-[1440px] px-space-md pb-space-2xl pt-space-lg sm:px-space-xl">
    <header class="mb-space-lg">
      <nav class="mb-space-sm flex flex-wrap items-center gap-space-xs text-label-md text-on-surface-variant" aria-label="Breadcrumb">
        <span>Operations</span>
        <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
        <span class="font-semibold text-on-surface">Service Assignments</span>
      </nav>
      <h1 class="text-2xl font-semibold tracking-tight text-on-surface sm:text-headline-xl">Services &amp; Assigned Employees</h1>
      <p class="mt-1 max-w-3xl text-body-md text-secondary">Review labor allocations and work progress by service. Additional working time does not approve extra compensation.</p>
    </header>

    <div v-if="error" class="mb-space-md rounded-lg border border-error/20 bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">{{ error }}</div>
    <div v-if="loading" class="flex min-h-48 items-center justify-center gap-space-sm rounded-xl border border-outline-variant/40 bg-surface-container-lowest text-body-sm text-secondary" role="status">
      <span class="material-symbols-outlined animate-spin">progress_activity</span>Loading services and employees...
    </div>

    <template v-else>
      <section v-if="!services.length" class="rounded-xl border border-outline-variant/40 bg-surface-container-lowest px-space-md py-space-2xl text-center">
        <span class="material-symbols-outlined mb-space-sm text-3xl text-outline">build_circle</span>
        <h2 class="text-headline-md font-semibold text-on-surface">No services found</h2>
        <p class="mt-1 text-body-sm text-secondary">This repair order does not have any service assignments.</p>
      </section>

      <section v-else class="space-y-space-md" aria-label="Services and assigned employees">
        <article v-for="(service, serviceIndex) in services" :key="`${service.name}-${serviceIndex}`" class="overflow-hidden rounded-xl border border-outline-variant/50 bg-surface-container-lowest shadow-sm">
          <header class="flex flex-col gap-space-md border-b border-outline-variant/40 px-space-md py-space-md sm:px-space-lg lg:flex-row lg:items-center lg:justify-between">
            <div class="flex min-w-0 items-center gap-space-sm">
              <span class="flex h-10 w-10 shrink-0 items-center justify-center rounded-lg bg-primary-fixed/40 text-primary">
                <span class="material-symbols-outlined text-[21px] leading-none">build</span>
              </span>
              <div class="min-w-0">
                <h2 class="truncate text-headline-md font-semibold text-on-surface">{{ service.name }}</h2>
                <span class="mt-1 inline-flex items-center gap-1 rounded-full px-2 py-0.5 text-label-sm font-semibold" :class="service.assignments.length ? 'bg-tertiary-fixed/40 text-tertiary' : 'bg-surface-container-highest text-on-surface-variant'">
                  <span class="h-1.5 w-1.5 rounded-full bg-current"></span>
                  {{ service.assignments.length }} {{ service.assignments.length === 1 ? 'employee assigned' : 'employees assigned' }}
                </span>
              </div>
            </div>

            <dl class="grid grid-cols-3 gap-x-space-sm rounded-lg bg-surface-container-low px-space-sm py-space-xs sm:min-w-[420px] sm:px-space-md">
              <div class="py-space-xs">
                <dt class="text-[9px] font-semibold uppercase tracking-wide text-outline sm:text-label-sm">Standard</dt>
                <dd class="mt-0.5 font-mono text-body-sm font-semibold tabular-nums text-on-surface">{{ formatHours(service.standardHours) }} <span class="font-sans font-medium text-secondary">h</span></dd>
              </div>
              <div class="border-l border-outline-variant/40 py-space-xs pl-space-sm sm:pl-space-md">
                <dt class="text-[9px] font-semibold uppercase tracking-wide text-outline sm:text-label-sm">Allocated</dt>
                <dd class="mt-0.5 font-mono text-body-sm font-semibold tabular-nums text-on-surface">{{ formatHours(service.assignedHours) }} <span class="font-sans font-medium text-secondary">h</span></dd>
              </div>
              <div class="border-l border-outline-variant/40 py-space-xs pl-space-sm sm:pl-space-md">
                <dt class="text-[9px] font-semibold uppercase tracking-wide text-outline sm:text-label-sm">{{ service.remainingHours < 0 ? 'Exceeded' : service.remainingHours === 0 ? 'Allocation' : 'Remaining' }}</dt>
                <dd class="mt-0.5 font-mono text-body-sm font-semibold tabular-nums" :class="service.remainingHours < 0 ? 'text-error' : 'text-on-surface'">
                  {{ service.remainingHours < 0 ? '+' : '' }}{{ formatHours(Math.abs(service.remainingHours)) }} <span class="font-sans font-medium text-secondary">h</span>
                </dd>
              </div>
            </dl>
          </header>

          <div v-if="service.assignments.length" class="divide-y divide-outline-variant/35">
            <article v-for="(employee, employeeIndex) in service.assignments" :key="`${employee.employeeName}-${employeeIndex}`" class="grid gap-space-md px-space-md py-space-md sm:px-space-lg lg:grid-cols-[minmax(170px,0.85fr)_minmax(0,1.6fr)] lg:items-center xl:grid-cols-[minmax(185px,0.9fr)_minmax(0,1.55fr)_minmax(265px,1fr)]">
              <header class="flex min-w-0 items-center gap-space-sm">
                <span class="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-surface-container text-label-md font-bold text-primary">{{ employeeInitials(employee.employeeName) }}</span>
                <div class="min-w-0">
                  <h3 class="truncate text-label-lg font-semibold text-on-surface">{{ employee.employeeName }}</h3>
                  <div class="mt-1 flex flex-wrap items-center gap-1.5">
                    <span class="inline-flex rounded-full px-2 py-0.5 text-label-sm font-semibold" :class="compensationClass(employee.compensationType)">{{ employee.compensationType }}</span>
                    <span class="inline-flex items-center gap-1 rounded-full px-2 py-0.5 text-label-sm font-semibold" :class="workingStatusClass(employee.workingStatus)">
                      <span class="h-1.5 w-1.5 rounded-full bg-current"></span>{{ employee.workingStatus }}
                    </span>
                  </div>
                </div>
              </header>

              <dl class="grid grid-cols-2 gap-x-space-sm gap-y-space-sm sm:grid-cols-4 lg:col-span-1">
                <div class="min-w-0">
                  <dt class="text-label-sm text-outline">Rate</dt>
                  <dd class="mt-0.5 truncate font-mono text-body-sm font-semibold tabular-nums text-on-surface">{{ formatRate(employee.rate) }}</dd>
                </div>
                <div class="min-w-0">
                  <dt class="text-label-sm text-outline">Allocated</dt>
                  <dd class="mt-0.5 font-mono text-body-sm font-semibold tabular-nums text-on-surface">{{ formatHours(employee.hours) }} <span class="font-sans font-medium text-secondary">h</span></dd>
                </div>
                <div class="min-w-0">
                  <dt class="text-label-sm text-outline">Actual time</dt>
                  <dd class="mt-0.5 font-mono text-body-sm font-semibold tabular-nums text-on-surface">{{ formatDuration(employeeTotalSeconds(employee)) }}</dd>
                </div>
                <div class="min-w-0">
                  <dt class="text-label-sm text-outline">vs. allocated</dt>
                  <dd class="mt-0.5 truncate font-mono text-body-sm font-semibold tabular-nums" :class="differenceClass(employee)">{{ formatDifference(employee) }}</dd>
                </div>
              </dl>

              <section class="flex min-w-0 items-center justify-between gap-space-sm rounded-lg border border-outline-variant/35 bg-surface-container-low/70 px-space-sm py-space-sm sm:px-space-md lg:col-span-2 xl:col-span-1" :aria-label="`${employee.employeeName} work timer`">
                <div class="flex min-w-0 items-center gap-space-sm">
                  <span class="relative flex h-2.5 w-2.5 shrink-0">
                    <span v-if="employee.timerState === 'Working'" class="absolute inline-flex h-full w-full animate-ping rounded-full bg-emerald-500 opacity-40"></span>
                    <span class="relative inline-flex h-2.5 w-2.5 rounded-full" :class="timerIndicatorClass(employee.timerState)"></span>
                  </span>
                  <div class="min-w-0">
                    <p class="text-label-sm font-medium text-secondary">{{ employee.timerState }}</p>
                    <p class="font-mono text-lg font-semibold tabular-nums tracking-tight text-on-surface sm:text-xl">{{ timerDisplay(employee) }}</p>
                  </div>
                </div>
                <div v-if="canManageWorkSessions" class="flex shrink-0 flex-wrap justify-end gap-1.5">
                  <button v-if="employee.timerState === 'Not Started'" class="inline-flex h-9 items-center gap-1 rounded-lg bg-primary px-space-sm text-label-md font-semibold text-on-primary transition-colors hover:bg-primary-container disabled:cursor-not-allowed disabled:opacity-60 sm:px-space-md" :disabled="employee.isSaving || !employee.id" type="button" @click="startWorkSession(employee)">
                    <span class="material-symbols-outlined text-[18px]">play_arrow</span>Start
                  </button>
                  <template v-else-if="employee.timerState === 'Working'">
                    <button class="inline-flex h-9 items-center gap-1 rounded-lg bg-surface-container-high px-space-sm text-label-md font-semibold text-on-surface transition-colors hover:bg-surface-container-highest disabled:cursor-not-allowed disabled:opacity-60 sm:px-space-md" :disabled="employee.isSaving || !employee.id" type="button" @click="pauseWorkSession(employee)">
                      <span class="material-symbols-outlined text-[18px]">pause</span>Pause
                    </button>
                    <button class="inline-flex h-9 items-center gap-1 rounded-lg bg-error-container px-space-sm text-label-md font-semibold text-on-error-container transition-colors hover:opacity-80 disabled:cursor-not-allowed disabled:opacity-60 sm:px-space-md" :disabled="employee.isSaving || !employee.id" type="button" @click="requestStopConfirmation(employee)">
                      <span class="material-symbols-outlined text-[18px]">stop</span>Stop
                    </button>
                  </template>
                  <button v-else-if="employee.timerState === 'Paused'" class="inline-flex h-9 items-center gap-1 rounded-lg bg-primary px-space-sm text-label-md font-semibold text-on-primary transition-colors hover:bg-primary-container disabled:cursor-not-allowed disabled:opacity-60 sm:px-space-md" :disabled="employee.isSaving || !employee.id" type="button" @click="resumeWorkSession(employee)">
                    <span class="material-symbols-outlined text-[18px]">play_arrow</span>Resume
                  </button>
                </div>
              </section>

              <p v-if="employee.isSaving" class="text-label-sm text-secondary lg:col-span-2 xl:col-span-3" role="status">Saving work session...</p>
              <p v-if="employee.timerError" class="text-label-sm text-error lg:col-span-2 xl:col-span-3" role="alert">{{ employee.timerError }}</p>
              <p v-else-if="!employee.id" class="text-label-sm text-error lg:col-span-2 xl:col-span-3" role="alert">Cannot save timer changes: the assignment ID was not returned by the server.</p>
              <p v-else-if="employee.timerState === 'Paused'" class="text-label-sm text-secondary lg:col-span-2 xl:col-span-3">Resume the session before stopping; the toggle endpoint cannot stop an already-paused session.</p>
              <p v-else-if="employee.timerState === 'Stopped'" class="text-label-sm text-secondary lg:col-span-2 xl:col-span-3">This assignment is completed. Work sessions cannot be restarted.</p>
            </article>
          </div>
          <div v-else class="flex items-center gap-space-sm px-space-md py-space-md text-body-sm text-secondary sm:px-space-lg">
            <span class="material-symbols-outlined text-[18px] text-outline">group_off</span>
            No employees are assigned to this service.
          </div>
        </article>
      </section>

      <section v-if="canViewAmendments" class="mt-space-2xl space-y-space-md" aria-labelledby="amendment-services-title">
        <header class="flex flex-col gap-space-xs sm:flex-row sm:items-end sm:justify-between">
          <div>
            <h2 id="amendment-services-title" class="text-headline-lg font-semibold text-on-surface">Amendment Services &amp; Assigned Employees</h2>
            <p class="mt-1 text-body-sm text-secondary">Accepted amendments and their employee assignments, work progress, and timers.</p>
          </div>
        </header>

        <div v-if="amendmentError" class="rounded-lg border border-error/20 bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">{{ amendmentError }}</div>
        <section v-else-if="!amendments.length" class="rounded-xl border border-outline-variant/40 bg-surface-container-lowest px-space-md py-space-xl text-center">
          <span class="material-symbols-outlined mb-space-sm text-3xl text-outline">post_add</span>
          <h3 class="text-headline-sm font-semibold text-on-surface">No accepted amendment services</h3>
          <p class="mt-1 text-body-sm text-secondary">Accepted amendments with services will appear here.</p>
        </section>

        <article v-for="amendment in amendments" v-else :key="amendment.id" class="overflow-hidden rounded-xl border border-outline-variant/50 bg-surface-container-lowest shadow-sm">
          <header class="flex flex-col gap-space-sm border-b border-outline-variant/40 px-space-md py-space-md sm:flex-row sm:items-center sm:justify-between sm:px-space-lg">
            <div class="min-w-0">
              <h3 class="text-headline-md font-semibold text-on-surface">Amendment #{{ amendment.id }}</h3>
              <p class="mt-0.5 text-body-sm text-secondary">{{ amendment.reason }}</p>
            </div>
            <span class="inline-flex w-fit rounded-full bg-tertiary-fixed/40 px-2.5 py-1 text-label-sm font-semibold text-tertiary">Accepted</span>
          </header>

          <div class="divide-y divide-outline-variant/35">
            <section v-for="service in amendment.services" :key="service.id" class="px-space-md py-space-md sm:px-space-lg">
              <header class="mb-space-sm flex flex-col gap-space-xs sm:flex-row sm:items-center sm:justify-between">
                <div>
                  <h4 class="text-label-lg font-semibold text-on-surface">{{ service.name }}</h4>
                  <p class="mt-0.5 text-label-sm text-secondary">{{ service.quantity }} {{ service.quantity === 1 ? 'unit' : 'units' }} · {{ formatRate(service.totalPrice) }}</p>
                </div>
                <span class="inline-flex w-fit rounded-full px-2 py-0.5 text-label-sm font-semibold" :class="service.assignments.length ? 'bg-tertiary-fixed/40 text-tertiary' : 'bg-surface-container-highest text-on-surface-variant'">
                  {{ service.assignments.length }} {{ service.assignments.length === 1 ? 'employee assigned' : 'employees assigned' }}
                </span>
              </header>

              <div v-if="service.assignments.length" class="space-y-space-sm">
                <article v-for="employee in service.assignments" :key="employee.id" class="grid gap-space-sm rounded-lg border border-outline-variant/30 bg-surface-container-low/60 p-space-sm sm:grid-cols-[minmax(150px,1fr)_repeat(3,minmax(90px,0.7fr))_minmax(240px,1.3fr)] sm:items-center sm:p-space-md">
                  <div class="flex min-w-0 items-center gap-space-sm">
                    <span class="flex h-9 w-9 shrink-0 items-center justify-center rounded-full bg-surface-container text-label-md font-bold text-primary">{{ employeeInitials(employee.employeeName) }}</span>
                    <div class="min-w-0">
                      <p class="truncate text-label-md font-semibold text-on-surface">{{ employee.employeeName }}</p>
                      <span class="text-label-sm text-secondary">{{ employee.compensationType }}</span>
                    </div>
                  </div>
                  <div>
                    <p class="text-label-sm text-outline">Rate</p>
                    <p class="font-mono text-body-sm font-semibold text-on-surface">{{ formatRate(employee.rate) }}</p>
                  </div>
                  <div>
                    <p class="text-label-sm text-outline">Allocated</p>
                    <p class="font-mono text-body-sm font-semibold text-on-surface">{{ formatHours(employee.hours) }} h</p>
                  </div>
                  <div>
                    <p class="text-label-sm text-outline">Worked</p>
                    <p class="font-mono text-body-sm font-semibold text-on-surface">{{ formatDuration(employeeTotalSeconds(employee)) }}</p>
                  </div>
                  <div class="flex flex-wrap items-center justify-between gap-space-sm rounded-lg border border-outline-variant/30 bg-surface-container-lowest px-space-sm py-space-xs">
                    <div>
                      <p class="text-label-sm text-secondary">{{ employee.workingStatus }}</p>
                      <p class="font-mono text-lg font-semibold tabular-nums text-on-surface">{{ timerDisplay(employee) }}</p>
                    </div>
                    <div v-if="canManageWorkSessions" class="flex gap-1.5">
                      <button v-if="employee.timerState === 'Not Started'" class="h-8 rounded-lg bg-primary px-space-sm text-label-sm font-semibold text-on-primary disabled:opacity-50" :disabled="employee.isSaving || !employee.id" type="button" @click="startWorkSession(employee)">Start</button>
                      <template v-else-if="employee.timerState === 'Working'">
                        <button class="h-8 rounded-lg bg-surface-container-high px-space-sm text-label-sm font-semibold text-on-surface disabled:opacity-50" :disabled="employee.isSaving || !employee.id" type="button" @click="pauseWorkSession(employee)">Pause</button>
                        <button class="h-8 rounded-lg bg-error-container px-space-sm text-label-sm font-semibold text-on-error-container disabled:opacity-50" :disabled="employee.isSaving || !employee.id" type="button" @click="requestStopConfirmation(employee)">Stop</button>
                      </template>
                      <button v-else-if="employee.timerState === 'Paused'" class="h-8 rounded-lg bg-primary px-space-sm text-label-sm font-semibold text-on-primary disabled:opacity-50" :disabled="employee.isSaving || !employee.id" type="button" @click="resumeWorkSession(employee)">Resume</button>
                    </div>
                  </div>
                  <p v-if="employee.timerError" class="text-label-sm text-error sm:col-span-full" role="alert">{{ employee.timerError }}</p>
                  <p v-else-if="employee.timerState === 'Paused'" class="text-label-sm text-secondary sm:col-span-full">Resume the session before stopping; paused sessions cannot be stopped.</p>
                  <p v-else-if="employee.timerState === 'Stopped'" class="text-label-sm text-secondary sm:col-span-full">This assignment is completed. Work sessions cannot be restarted.</p>
                </article>
              </div>
              <p v-else class="rounded-lg bg-surface-container-low px-space-sm py-space-sm text-body-sm text-secondary">No employees are assigned to this amendment service.</p>
            </section>
          </div>
        </article>
      </section>
    </template>

    <div
      v-if="pendingStopConfirmation && canManageWorkSessions"
      class="fixed inset-0 z-[100] flex items-center justify-center bg-on-surface/40 p-space-md backdrop-blur-sm"
      role="alertdialog"
      aria-modal="true"
      aria-labelledby="stop-work-session-title"
      aria-describedby="stop-work-session-description"
      @click.self="cancelStopConfirmation"
      @keydown.esc.stop.prevent="cancelStopConfirmation"
    >
      <section class="w-full max-w-md rounded-xl bg-surface-container-lowest p-space-lg shadow-2xl">
        <div class="mb-space-md flex h-11 w-11 items-center justify-center rounded-full bg-error-container text-on-error-container">
          <span class="material-symbols-outlined">stop</span>
        </div>
        <h2 id="stop-work-session-title" class="text-headline-md font-semibold text-on-surface">Stop work session?</h2>
        <p id="stop-work-session-description" class="mt-space-xs text-body-sm text-secondary">
          This will complete {{ pendingStopConfirmation.employeeName }}'s assignment. Completed assignments cannot be restarted.
        </p>
        <p v-if="pendingStopConfirmation.timerError" class="mt-space-md rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
          {{ pendingStopConfirmation.timerError }}
        </p>
        <div class="mt-space-lg flex justify-end gap-space-sm">
          <button
            class="h-10 rounded-lg px-space-md text-label-md font-semibold text-on-surface transition-colors hover:bg-surface-container-low disabled:cursor-not-allowed disabled:opacity-60"
            type="button"
            :disabled="pendingStopConfirmation.isSaving"
            @click="cancelStopConfirmation"
          >
            Cancel
          </button>
          <button
            class="inline-flex h-10 items-center gap-space-xs rounded-lg bg-error-container px-space-md text-label-md font-semibold text-on-error-container transition-colors hover:opacity-80 disabled:cursor-not-allowed disabled:opacity-60"
            type="button"
            :disabled="pendingStopConfirmation.isSaving"
            @click="confirmStopWorkSession"
          >
            <span v-if="pendingStopConfirmation.isSaving" class="material-symbols-outlined animate-spin text-[18px]">progress_activity</span>
            <span v-else class="material-symbols-outlined text-[18px]">stop</span>
            {{ pendingStopConfirmation.isSaving ? 'Stopping...' : 'Stop Session' }}
          </button>
        </div>
      </section>
    </div>
  </section>

</template>

<script setup>
import { computed, onBeforeUnmount, onMounted, ref } from 'vue'
import { useRoute } from 'vue-router'
import { toast } from '../composables/useToast.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'
import { getRepairOrderServices } from '../api/repairOrders.js'
import {
  getRepairOrderAmendmentWorkSessions,
  getRepairOrderAmendmentsByRepairOrder,
  toggleRepairOrderAmendmentWorkSession,
} from '../api/repairOrderAmendments.js'
import { toggleRepairOrderServiceEmployeeWorkSession } from '../api/workSessions.js'
import { formatCurrency as formatConfiguredCurrency } from '../utils/format.js'
import { workshopWallClockToUtc } from '../utils/dateTime.js'

const route = useRoute()
const { hasPermission, hasRole } = useCurrentUser()
const canViewAmendments = computed(() => hasPermission(PERMISSIONS.RepairOrderAmendmentsView))
const canViewWorkSessions = computed(() => hasPermission(PERMISSIONS.WorkSessionsView))
// Role check keeps the controls visible for Admin/Manager even when a running
// backend returns an older /users/me permission list without WorkSessionsManage.
const canManageWorkSessions = computed(() =>
  hasRole('Admin') || hasRole('Manager') || hasPermission(PERMISSIONS.WorkSessionsManage))
const loading = ref(true)
const error = ref('')
const amendmentError = ref('')
const services = ref([])
const amendments = ref([])
const timerNow = ref(Date.now())
const pendingStopConfirmation = ref(null)
let timerInterval
const WorkStatus = Object.freeze({
  NotStarted: 1,
  InProgress: 2,
  Paused: 3,
  Completed: 4,
})

function formatHours(value) { return Number(value || 0).toFixed(2) }
function formatRate(value) { return value ? formatConfiguredCurrency(Number(value)) : 'Not configured' }
function compensationClass(type) { return type === 'Hourly' ? 'bg-primary-fixed/40 text-primary' : type === 'Flat Rate' ? 'bg-secondary-container text-on-secondary-fixed' : 'bg-tertiary-fixed/50 text-tertiary' }
function compensationType(value) {
  return { 1: 'Hourly', 2: 'Flat Rate', 3: 'Salary' }[String(value)] || String(value || 'Not configured')
}
function workingStatus(value) {
  return {
    [WorkStatus.NotStarted]: 'Not Started',
    [WorkStatus.InProgress]: 'In Progress',
    [WorkStatus.Paused]: 'Paused',
    [WorkStatus.Completed]: 'Completed',
  }[String(value)] || 'Unknown'
}
function employeeInitials(name) {
  return String(name || '')
    .trim()
    .split(/\s+/)
    .slice(0, 2)
    .map((part) => part.charAt(0))
    .join('')
    .toUpperCase() || 'EM'
}
function workingStatusClass(status) {
  return {
    'Not Started': 'bg-secondary-container text-on-secondary-fixed',
    'In Progress': 'bg-emerald-50 text-emerald-700',
    Paused: 'bg-amber-50 text-amber-800',
    Completed: 'bg-tertiary-fixed/40 text-tertiary',
  }[status] || 'bg-surface-container-highest text-on-surface-variant'
}
function sessionDurationSeconds(session, employee) {
  const isRunning = employee.isAmendmentAssignment
    ? session.endedAt == null
    : employee.workingStatus === 'In Progress' && session.status === 'Working' && session.runningSince
  const runningSince = session.runningSince
  const runningSeconds = isRunning && runningSince
    ? Math.max(0, Math.floor((timerNow.value - runningSince) / 1000))
    : 0
  return session.elapsedSeconds + runningSeconds
}
function employeeTotalSeconds(employee) {
  return employee.previousDurationSeconds
    + employee.workSessions.reduce((total, session) => total + sessionDurationSeconds(session, employee), 0)
}
function formatDuration(seconds) {
  const totalMinutes = Math.round(Math.max(0, seconds) / 60)
  const hours = Math.floor(totalMinutes / 60)
  const minutes = totalMinutes % 60
  return hours ? `${hours}h ${String(minutes).padStart(2, '0')}m` : `${minutes}m`
}
function formatClock(seconds) {
  const totalSeconds = Math.floor(Math.max(0, seconds))
  const hours = Math.floor(totalSeconds / 3600)
  const minutes = Math.floor((totalSeconds % 3600) / 60)
  return `${String(hours).padStart(2, '0')}:${String(minutes).padStart(2, '0')}:${String(totalSeconds % 60).padStart(2, '0')}`
}
function timerDisplay(employee) {
  if (employee.timerState === 'Not Started') return '00:00:00'
  return formatClock(employeeTotalSeconds(employee))
}
function employeeDifferenceSeconds(employee) {
  return employeeTotalSeconds(employee) - employee.hours * 3600
}
function formatDifference(employee) {
  const differenceMinutes = Math.round(employeeDifferenceSeconds(employee) / 60)
  if (!differenceMinutes) return '0m · On target'
  return `${differenceMinutes > 0 ? '+' : '−'}${formatDuration(Math.abs(differenceMinutes) * 60)}${differenceMinutes > 0 ? ' exceeded' : ' remaining'}`
}
function differenceClass(employee) {
  const differenceMinutes = Math.round(employeeDifferenceSeconds(employee) / 60)
  return differenceMinutes > 0 ? 'text-error' : differenceMinutes < 0 ? 'text-secondary' : 'text-tertiary'
}
function timerIndicatorClass(state) {
  return {
    Working: 'bg-emerald-500',
    Paused: 'bg-amber-500',
    Stopped: 'bg-slate-400',
    Completed: 'bg-emerald-600',
    'Not Started': 'bg-outline-variant',
  }[state]
}
function latestSession(employee) {
  return employee.workSessions[employee.workSessions.length - 1]
}
function refreshTimerNow() {
  timerNow.value = Date.now()
}
function timerActionError(actionError) {
  return actionError?.response?.data?.Message
    || actionError?.response?.data?.message
    || actionError?.message
    || 'Unexpected error while saving the work session.'
}

async function saveTimerAction(employee, workStatus, onSuccess) {
  if (!canManageWorkSessions.value || !employee.id || employee.isSaving) return false
  employee.timerError = ''
  employee.isSaving = true
  try {
    if (employee.isAmendmentAssignment) {
      await toggleRepairOrderAmendmentWorkSession(employee.id, workStatus)
    } else {
      await toggleRepairOrderServiceEmployeeWorkSession(employee.id, workStatus)
    }
    onSuccess()
    return true
  } catch (actionError) {
    employee.timerError = timerActionError(actionError)
    toast.error(employee.timerError, { title: 'Unable to update work session' })
    return false
  } finally {
    employee.isSaving = false
  }
}

function addLocalSession(employee) {
  refreshTimerNow()
  const startedAt = timerNow.value
  employee.workSessions.push({
    id: `${startedAt}-${employee.workSessions.length}`,
    startedAt,
    runningSince: startedAt,
    endedAt: null,
    elapsedSeconds: 0,
    status: 'Working',
  })
}

async function startWorkSession(employee) {
  if (!canManageWorkSessions.value) return
  await saveTimerAction(employee, WorkStatus.InProgress, () => {
    addLocalSession(employee)
    employee.timerState = 'Working'
    employee.workingStatus = 'In Progress'
  })
}

async function pauseWorkSession(employee) {
  if (!canManageWorkSessions.value) return
  const session = latestSession(employee)
  if (!session || session.status !== 'Working') return
  await saveTimerAction(employee, WorkStatus.Paused, () => {
    refreshTimerNow()
    session.elapsedSeconds = sessionDurationSeconds(session, employee)
    session.runningSince = null
    session.endedAt = timerNow.value
    session.status = 'Paused'
    employee.timerState = 'Paused'
    employee.workingStatus = 'Paused'
  })
}

async function resumeWorkSession(employee) {
  if (!canManageWorkSessions.value) return
  const session = latestSession(employee)
  if (!session || session.status !== 'Paused') return
  await saveTimerAction(employee, WorkStatus.InProgress, () => {
    addLocalSession(employee)
    employee.timerState = 'Working'
    employee.workingStatus = 'In Progress'
  })
}

function requestStopConfirmation(employee) {
  if (!canManageWorkSessions.value) return
  employee.timerError = ''
  pendingStopConfirmation.value = employee
}

function cancelStopConfirmation() {
  if (!pendingStopConfirmation.value?.isSaving) pendingStopConfirmation.value = null
}

async function confirmStopWorkSession() {
  if (!canManageWorkSessions.value) return
  const employee = pendingStopConfirmation.value
  if (!employee) return
  const stopped = await stopWorkSession(employee)
  if (stopped) pendingStopConfirmation.value = null
}

async function stopWorkSession(employee) {
  if (!canManageWorkSessions.value) return false
  const session = latestSession(employee)
  if (!session || session.status !== 'Working') return false
  return saveTimerAction(employee, WorkStatus.Completed, () => {
    refreshTimerNow()
    session.elapsedSeconds = sessionDurationSeconds(session, employee)
    session.runningSince = null
    session.endedAt = timerNow.value
    session.status = 'Completed'
    employee.timerState = 'Stopped'
    employee.workingStatus = 'Completed'
  })
}
function field(record, key) {
  if (!record) return undefined
  const camelKey = key.charAt(0).toLowerCase() + key.slice(1)
  return record[key] ?? record[camelKey]
}

function requestErrorMessage(requestError) {
  return requestError?.response?.data?.Message
    || requestError?.response?.data?.message
    || requestError?.message
    || 'Unexpected error.'
}

function amendmentReason(value) {
  return ({
    1: 'Additional damage discovered',
    2: 'Additional repair required',
    3: 'Incorrect initial diagnosis',
    4: 'Customer requested additional work',
    5: 'Other',
  })[String(value)] || String(value || 'Amendment')
}

function timestamp(value, label) {
  if (value === null || value === undefined || value === '') {
    throw new Error(`The server returned an invalid ${label} timestamp.`)
  }
  const date = workshopWallClockToUtc(value)
  if (!date) throw new Error(`The server returned an invalid ${label} timestamp.`)
  return date.getTime()
}

function mapAmendmentAssignment(assignment, sessionRecords) {
  const id = Number(field(assignment, 'Id'))
  if (!Number.isInteger(id) || id <= 0) throw new Error('The server returned an amendment assignment without a valid ID.')

  const hasActiveSession = sessionRecords.some((session) => field(session, 'EndedAt') == null)
  const status = hasActiveSession ? 'In Progress' : workingStatus(field(assignment, 'WorkStatus'))
  const timerState = {
    'Not Started': 'Not Started',
    'In Progress': 'Working',
    Paused: 'Paused',
    Completed: 'Stopped',
  }[status] || 'Unknown'

  const workSessions = sessionRecords
    .map((session) => {
      const startedAt = timestamp(field(session, 'StartedAt'), 'work-session start')
      const endedValue = field(session, 'EndedAt')
      const endedAt = endedValue == null ? null : timestamp(endedValue, 'work-session end')
      const receivedAt = Date.now()
      const serverElapsedSeconds = field(session, 'ElapsedSeconds')
      const elapsedSeconds = serverElapsedSeconds != null && Number.isFinite(Number(serverElapsedSeconds))
        ? Math.max(0, Math.floor(Number(serverElapsedSeconds)))
        : endedAt == null
          ? Math.max(0, Math.floor((receivedAt - startedAt) / 1000))
          : Math.max(0, Math.floor((endedAt - startedAt) / 1000))
      return {
        id: field(session, 'Id'),
        startedAt,
        runningSince: endedAt == null ? receivedAt : null,
        endedAt,
        elapsedSeconds,
        status: endedAt == null ? 'Working' : 'Completed',
      }
    })
    .sort((left, right) => left.startedAt - right.startedAt)

  if (timerState === 'Paused' && workSessions.length) {
    workSessions[workSessions.length - 1].status = 'Paused'
  }

  return {
    id,
    isAmendmentAssignment: true,
    employeeName: field(assignment, 'EmployeeName') || 'Employee',
    compensationType: compensationType(field(assignment, 'CompensationType')),
    rate: Number(field(assignment, 'CompensationRate')) || 0,
    hours: Number(field(assignment, 'AllocatedStandardLaborHours')) || 0,
    previousDurationSeconds: 0,
    workingStatus: status,
    timerState,
    workSessions,
    isSaving: false,
    timerError: '',
  }
}

async function loadRepairOrderServices() {
  const response = await getRepairOrderServices(route.params.id)
  if (!Array.isArray(response)) throw new Error('The server returned an unexpected services response.')
  services.value = response.map((service) => {
    const employees = field(service, 'Employees') || []
    const assignments = employees.map((employee, employeeIndex) => {
      const employeeName = field(employee, 'EmployeeName') || 'Employee'
      const assignmentId = Number(
        field(employee, 'RepairOrderServiceEmployeeId')
        ?? field(employee, 'Id'),
      )
      const previousDurationSeconds = Math.max(0, Math.round((Number(field(employee, 'WorkingDuration')) || 0) * 3600))
      const status = workingStatus(field(employee, 'WorkingStatus'))
      const timerState = {
        'Not Started': 'Not Started',
        'In Progress': 'Working',
        Paused: 'Paused',
        Completed: 'Stopped',
      }[status] || 'Unknown'
      const startedAt = Date.now()
      const workSessions = ['Working', 'Paused'].includes(timerState)
        ? [{
            id: `existing-${employeeIndex}`,
            startedAt,
            runningSince: timerState === 'Working' ? startedAt : null,
            endedAt: null,
            elapsedSeconds: 0,
            status: timerState,
          }]
        : []
      return {
        id: Number.isInteger(assignmentId) && assignmentId > 0 ? assignmentId : null,
        isAmendmentAssignment: false,
        employeeName,
        employeeRole: field(employee, 'EmployeeRole') || 'Employee',
        compensationType: compensationType(field(employee, 'CompensationType')),
        rate: Number(field(employee, 'CompensationRate')) || 0,
        hours: Number(field(employee, 'AllocatedHours')) || 0,
        previousDurationSeconds,
        workingStatus: status,
        timerState,
        workSessions,
        isSaving: false,
        timerError: '',
      }
    })
    return {
      name: field(service, 'ServiceName') || 'Service',
      standardHours: Number(field(service, 'StandardLaborHours')) || 0,
      assignedHours: assignments.reduce((total, assignment) => total + assignment.hours, 0),
      remainingHours: 0,
      assignments,
    }
  })
  services.value.forEach((service) => {
    service.remainingHours = service.standardHours - service.assignedHours
  })
}

async function loadAmendmentServices() {
  if (!canViewAmendments.value) {
    amendments.value = []
    return
  }
  const amendmentRecords = []
  let page = 1
  let pageCount = 1

  while (page <= pageCount) {
    const response = await getRepairOrderAmendmentsByRepairOrder(route.params.id, page, 100)
    if (Array.isArray(response)) {
      amendmentRecords.push(...response)
      break
    }

    const rows = field(response, 'Data')
    if (!Array.isArray(rows)) throw new Error('The server returned an unexpected amendment list.')
    amendmentRecords.push(...rows)
    const returnedPageCount = Number(field(response, 'TotalPages'))
    const totalCount = Number(field(response, 'TotalCount'))
    if (Number.isInteger(returnedPageCount) && returnedPageCount >= 0) {
      pageCount = Math.max(1, returnedPageCount)
    } else if (Number.isInteger(totalCount) && totalCount >= 0) {
      pageCount = Math.max(1, Math.ceil(totalCount / 100))
    } else {
      throw new Error('The server returned an invalid amendment page count.')
    }
    page += 1
  }

  const acceptedAmendments = amendmentRecords.filter((amendment) => {
    const status = String(field(amendment, 'Status') ?? '').toLowerCase()
    return status === '2' || status === 'accepted'
  })

  amendments.value = await Promise.all(acceptedAmendments.map(async (amendment) => {
    const id = Number(field(amendment, 'Id'))
    if (!Number.isInteger(id) || id <= 0) throw new Error('The server returned an amendment without a valid ID.')
    const services = field(amendment, 'Services')
    if (!Array.isArray(services)) throw new Error(`Amendment ${id} has an invalid services list.`)

    const mappedServices = await Promise.all(services.map(async (service) => {
      const employees = field(service, 'Employees')
      if (!Array.isArray(employees)) throw new Error(`Amendment service ${field(service, 'Id')} has an invalid employee list.`)
      const assignments = await Promise.all(employees.map(async (employee) => {
        const assignmentId = Number(field(employee, 'Id'))
        if (!Number.isInteger(assignmentId) || assignmentId <= 0) {
          throw new Error('The server returned an amendment assignment without a valid ID.')
        }
        const sessions = canViewWorkSessions.value
          ? await getRepairOrderAmendmentWorkSessions(assignmentId)
          : []
        if (!Array.isArray(sessions)) throw new Error(`The server returned invalid work sessions for assignment ${assignmentId}.`)
        return mapAmendmentAssignment(employee, sessions)
      }))
      return {
        id: Number(field(service, 'Id')),
        name: field(service, 'ServiceName') || 'Service',
        quantity: Number(field(service, 'Quantity')) || 0,
        totalPrice: Number(field(service, 'TotalPrice')) || 0,
        assignments,
      }
    }))

    return {
      id,
      reason: amendmentReason(field(amendment, 'Reason')),
      services: mappedServices,
    }
  }))
}

async function loadAssignedServices() {
  loading.value = true
  error.value = ''
  amendmentError.value = ''
  const [repairOrderResult, amendmentResult] = await Promise.allSettled([
    loadRepairOrderServices(),
    loadAmendmentServices(),
  ])
  if (repairOrderResult.status === 'rejected') {
    error.value = `Unable to load assigned services: ${requestErrorMessage(repairOrderResult.reason)}`
    toast.error(error.value, { title: 'Unable to load services and employees' })
  }
  if (amendmentResult.status === 'rejected') {
    amendmentError.value = `Unable to load amendment services: ${requestErrorMessage(amendmentResult.reason)}`
    toast.error(amendmentError.value, { title: 'Unable to load amendment services' })
  }
  loading.value = false
}
onMounted(() => {
  timerInterval = window.setInterval(() => {
    timerNow.value = Date.now()
  }, 1000)
  loadAssignedServices()
})
onBeforeUnmount(() => window.clearInterval(timerInterval))
</script>
