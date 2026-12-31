<template>
  <section class="mx-auto w-full max-w-[1400px] px-space-md pb-space-2xl pt-space-lg sm:px-space-xl">
    <header class="mb-space-lg flex flex-col gap-space-md sm:flex-row sm:items-end sm:justify-between">
      <div>
        <nav class="mb-1 flex flex-wrap items-center gap-space-xs text-label-md text-on-surface-variant" aria-label="Breadcrumb">
          <RouterLink class="transition-colors hover:text-primary" :to="{ name: 'repair-orders' }">Repair Orders</RouterLink>
          <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
          <span class="font-semibold text-on-surface">Amendment</span>
        </nav>
        <h1 class="text-2xl font-semibold tracking-tight text-on-surface sm:text-headline-lg">Repair Order Amendment</h1>
        <p class="mt-1 text-body-md text-secondary">Amendment details, included items, and approval status.</p>
      </div>
      <div v-if="amendment && (canManage || canStatus)" class="flex flex-wrap gap-space-sm">
        <button v-if="canManage && amendment.status === 'Approval Pending'" class="inline-flex h-9 items-center gap-1.5 rounded-lg bg-surface-container-low px-space-md text-label-md font-semibold text-on-surface transition-colors hover:bg-surface-container-high" type="button" @click="editAmendment">
          <span class="material-symbols-outlined text-[18px]">edit</span>Edit amendment
        </button>
        <button v-if="canStatus && amendment.status === 'Approval Pending'" class="inline-flex h-9 items-center gap-1.5 rounded-lg bg-tertiary px-space-md text-label-md font-semibold text-on-tertiary transition-colors hover:opacity-90 disabled:opacity-50" type="button" :disabled="savingStatus" @click="requestStatusChange(2)">
          <span class="material-symbols-outlined text-[18px]">check_circle</span>Accept
        </button>
        <button v-if="canStatus && amendment.status === 'Approval Pending'" class="inline-flex h-9 items-center gap-1.5 rounded-lg bg-error-container px-space-md text-label-md font-semibold text-on-error-container transition-colors hover:opacity-90 disabled:opacity-50" type="button" :disabled="savingStatus" @click="requestStatusChange(3)">
          <span class="material-symbols-outlined text-[18px]">block</span>Reject
        </button>
        <button v-if="canStatus && amendment.status === 'Approval Pending'" class="inline-flex h-9 items-center gap-1.5 rounded-lg bg-surface-container-high px-space-md text-label-md font-semibold text-on-surface transition-colors hover:bg-surface-container-highest disabled:opacity-50" type="button" :disabled="savingStatus" @click="requestStatusChange(4)">
          <span class="material-symbols-outlined text-[18px]">cancel</span>Cancel
        </button>
      </div>
    </header>

    <div v-if="loading" class="flex min-h-48 items-center justify-center gap-2 rounded-xl bg-surface-container-lowest text-body-sm text-secondary" role="status">
      <span class="material-symbols-outlined animate-spin">progress_activity</span>Loading amendment...
    </div>
    <div v-else-if="error" class="flex flex-col gap-space-sm rounded-xl border border-error/20 bg-error-container p-space-md text-body-sm text-on-error-container" role="alert">
      <p>{{ error }}</p>
      <button class="w-fit font-semibold underline" type="button" @click="loadDetails">Retry</button>
    </div>
    <template v-else-if="amendment">
      <section class="mb-space-lg grid grid-cols-1 gap-space-sm rounded-xl border border-outline-variant/30 bg-surface-container-lowest p-space-md shadow-sm sm:grid-cols-2 lg:grid-cols-4">
        <div class="rounded-lg bg-surface-container-low p-space-sm">
          <p class="text-label-sm text-secondary">Repair order</p>
          <p class="mt-1 font-mono text-label-md font-semibold text-primary">{{ repairOrder?.number || `Order #${amendment.repairOrderId}` }}</p>
        </div>
        <div class="rounded-lg bg-surface-container-low p-space-sm">
          <p class="text-label-sm text-secondary">Customer</p>
          <p class="mt-1 truncate text-label-md font-semibold text-on-surface">{{ repairOrder?.customer || 'Unavailable' }}</p>
        </div>
        <div class="rounded-lg bg-surface-container-low p-space-sm">
          <p class="text-label-sm text-secondary">Vehicle</p>
          <p class="mt-1 truncate text-label-md font-semibold text-on-surface">{{ repairOrder?.vehicle || 'Unavailable' }}</p>
          <p class="font-mono text-label-sm text-secondary">{{ repairOrder?.plate }}</p>
        </div>
        <div class="rounded-lg bg-surface-container-low p-space-sm">
          <p class="text-label-sm text-secondary">Amendment status</p>
          <p class="mt-1"><span class="inline-flex rounded-full px-2 py-1 text-label-sm font-semibold" :class="statusClass">{{ amendment.status }}</span></p>
        </div>
      </section>

      <div class="grid grid-cols-1 gap-space-lg xl:grid-cols-[minmax(0,1fr)_320px]">
        <div class="space-y-space-lg">
          <section class="rounded-xl border border-outline-variant/30 bg-surface-container-lowest p-space-md shadow-sm sm:p-space-lg" aria-labelledby="amendment-info-title">
            <div class="mb-space-md flex items-center gap-2">
              <span class="material-symbols-outlined text-primary">description</span>
              <h2 id="amendment-info-title" class="text-headline-sm font-semibold text-on-surface">Amendment information</h2>
            </div>
            <dl class="grid grid-cols-1 gap-space-md sm:grid-cols-2">
              <div>
                <dt class="text-label-sm font-medium text-secondary">Reason</dt>
                <dd class="mt-1 whitespace-pre-wrap text-body-sm text-on-surface">{{ amendment.reason }}</dd>
              </div>
              <div>
                <dt class="text-label-sm font-medium text-secondary">Notes</dt>
                <dd class="mt-1 whitespace-pre-wrap text-body-sm text-on-surface">{{ amendment.notes || 'No notes provided.' }}</dd>
              </div>
            </dl>
          </section>

          <section class="overflow-hidden rounded-xl border border-outline-variant/30 bg-surface-container-lowest shadow-sm" aria-labelledby="amendment-services-title">
            <header class="flex items-center justify-between border-b border-outline-variant/30 px-space-md py-space-sm sm:px-space-lg">
              <h2 id="amendment-services-title" class="text-label-lg font-semibold text-on-surface">Services</h2>
              <span class="rounded-full bg-surface-container-high px-2 py-0.5 text-label-sm font-semibold text-secondary">{{ amendment.services.length }}</span>
            </header>
            <div v-if="!amendment.services.length" class="p-space-md text-body-sm text-secondary">No services included.</div>
            <ScrollableTable v-else>
              <table class="w-full min-w-[560px] text-left text-body-sm">
                <thead class="bg-surface-container-low text-label-sm uppercase tracking-wide text-secondary">
                  <tr><th class="px-space-md py-2">Service</th><th class="px-space-md py-2 text-right">Quantity</th><th class="px-space-md py-2 text-right">Unit price</th><th class="px-space-md py-2 text-right">Total</th></tr>
                </thead>
                <tbody class="divide-y divide-outline-variant/25">
                  <tr v-for="service in amendment.services" :key="service.id">
                    <td class="px-space-md py-3 font-medium text-on-surface">{{ service.name }}</td>
                    <td class="px-space-md py-3 text-right font-mono">{{ service.quantity }}</td>
                    <td class="px-space-md py-3 text-right font-mono">{{ currency(service.unitPrice) }}</td>
                    <td class="px-space-md py-3 text-right font-mono font-semibold">{{ currency(service.totalPrice) }}</td>
                  </tr>
                </tbody>
              </table>
            </ScrollableTable>
          </section>

          <section class="overflow-hidden rounded-xl border border-outline-variant/30 bg-surface-container-lowest shadow-sm" aria-labelledby="amendment-parts-title">
            <header class="flex items-center justify-between border-b border-outline-variant/30 px-space-md py-space-sm sm:px-space-lg">
              <h2 id="amendment-parts-title" class="text-label-lg font-semibold text-on-surface">Parts</h2>
              <span class="rounded-full bg-surface-container-high px-2 py-0.5 text-label-sm font-semibold text-secondary">{{ amendment.parts.length }}</span>
            </header>
            <div v-if="!amendment.parts.length" class="p-space-md text-body-sm text-secondary">No parts included.</div>
            <ScrollableTable v-else>
              <table class="w-full min-w-[560px] text-left text-body-sm">
                <thead class="bg-surface-container-low text-label-sm uppercase tracking-wide text-secondary">
                  <tr><th class="px-space-md py-2">Part</th><th class="px-space-md py-2 text-right">Part quantity</th><th class="px-space-md py-2 text-right">Unit price</th><th class="px-space-md py-2 text-right">Total</th></tr>
                </thead>
                <tbody class="divide-y divide-outline-variant/25">
                  <tr v-for="part in amendment.parts" :key="part.id">
                    <td class="px-space-md py-3 font-medium text-on-surface">{{ part.name }}</td>
                    <td class="px-space-md py-3 text-right font-mono">{{ part.quantity }}</td>
                    <td class="px-space-md py-3 text-right font-mono">{{ currency(part.unitPrice) }}</td>
                    <td class="px-space-md py-3 text-right font-mono font-semibold">{{ currency(part.totalPrice) }}</td>
                  </tr>
                </tbody>
              </table>
            </ScrollableTable>
          </section>

          <section v-if="amendment.status === 'Accepted' && amendment.services.length && canAssign && canViewEmployees" id="amendment-employee-assignment" class="scroll-mt-24 rounded-xl border border-outline-variant/30 bg-surface-container-lowest p-space-md shadow-sm sm:p-space-lg" aria-labelledby="amendment-assignments-title">
            <header class="mb-space-md">
              <div class="flex items-center gap-2">
                <span class="material-symbols-outlined text-primary">group_add</span>
                <h2 id="amendment-assignments-title" class="text-headline-sm font-semibold text-on-surface">Assign employees to amendment services</h2>
              </div>
              <p class="mt-1 text-body-sm text-secondary">Choose active employees and submit assignment details, including compensation type, rate, and allocated hours.</p>
            </header>

            <p class="mb-space-md rounded-lg border border-secondary/20 bg-secondary-fixed/25 px-space-md py-space-sm text-body-sm text-on-surface-variant">
              Assignments saved earlier are not shown here. An employee can be added only once per amendment.
            </p>
            <p v-if="assignmentError" class="mb-space-md rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">{{ assignmentError }}</p>
            <p v-if="assignmentSuccess" class="mb-space-md rounded-lg bg-tertiary-fixed/40 px-space-md py-space-sm text-body-sm text-on-tertiary-fixed-variant" role="status">{{ assignmentSuccess }}</p>

            <div v-if="employeesLoading" class="flex min-h-24 items-center justify-center gap-2 text-body-sm text-secondary" role="status">
              <span class="material-symbols-outlined animate-spin">progress_activity</span>Loading active employees...
            </div>
            <div v-else-if="employeesError" class="mb-space-md flex items-center justify-between gap-space-sm rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
              <span>{{ employeesError }}</span>
              <button class="shrink-0 font-semibold underline" type="button" @click="loadActiveEmployees">Retry</button>
            </div>
            <p v-else-if="!activeEmployees.length" class="rounded-lg bg-surface-container-low px-space-md py-space-sm text-body-sm text-secondary">No active employees are available to assign.</p>
            <div v-else class="space-y-space-md">
              <article v-for="service in amendment.services" :key="service.id" class="rounded-lg border border-outline-variant/35 bg-surface-container-low p-space-md">
                <div class="mb-space-sm flex flex-wrap items-center justify-between gap-space-sm">
                  <div>
                    <h3 class="text-label-lg font-semibold text-on-surface">{{ service.name }}</h3>
                    <p class="text-label-sm text-secondary">{{ submittedAssignments(service).length }} assignment{{ submittedAssignments(service).length === 1 ? '' : 's' }} submitted in this view</p>
                  </div>
                  <button class="inline-flex h-8 items-center gap-1 rounded-lg bg-surface-container-lowest px-space-sm text-label-sm font-semibold text-primary transition-colors hover:bg-primary-fixed/40 disabled:cursor-not-allowed disabled:opacity-50" type="button" :disabled="savingAssignments || !activeEmployees.length" @click="addAssignmentDraft(service)">
                    <span class="material-symbols-outlined text-[17px]">person_add</span>Add employee
                  </button>
                </div>

                <div class="space-y-space-sm">
                  <div v-for="draft in assignmentDrafts[service.id] || []" :key="draft.key" class="grid grid-cols-1 gap-space-sm rounded-lg bg-surface-container-lowest p-space-sm md:grid-cols-2 xl:grid-cols-[minmax(160px,1.3fr)_minmax(120px,0.8fr)_minmax(120px,0.8fr)_minmax(120px,0.8fr)_auto]">
                    <label class="text-label-sm font-medium text-secondary">Employee
                      <select v-model.number="draft.employeeId" class="mt-1 h-9 w-full rounded-lg bg-surface-container-low px-2 text-body-sm text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20" :disabled="draft.submitted || savingAssignments" @change="setAssignmentEmployee(draft)">
                        <option :value="null" disabled>Select an employee</option>
                        <option v-for="employee in availableEmployees(service, draft)" :key="employee.id" :value="employee.id">{{ employee.name }} · {{ employee.role }}</option>
                      </select>
                      <p v-if="draft.employeeId" class="mt-1 font-normal text-secondary">Current compensation: {{ employeeCompensation(draft) }}</p>
                    </label>
                    <label class="text-label-sm font-medium text-secondary">Compensation type
                      <select v-model.number="draft.compensationType" class="mt-1 h-9 w-full rounded-lg bg-surface-container-low px-2 text-body-sm text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20" :disabled="draft.submitted || savingAssignments">
                        <option :value="null" disabled>Select type</option>
                        <option :value="1">Hourly</option>
                        <option :value="2">Flat Rate</option>
                        <option :value="3">Monthly Salary</option>
                      </select>
                    </label>
                    <label class="text-label-sm font-medium text-secondary">Compensation rate
                      <input v-model.number="draft.compensationRate" class="mt-1 h-9 w-full rounded-lg bg-surface-container-low px-2 font-mono text-body-sm text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20" type="number" min="0.01" step="0.01" :disabled="draft.submitted || savingAssignments" />
                    </label>
                    <label class="text-label-sm font-medium text-secondary">Allocated hours
                      <input v-model.number="draft.allocatedHours" class="mt-1 h-9 w-full rounded-lg bg-surface-container-low px-2 font-mono text-body-sm text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20" type="number" min="0.01" step="0.01" :disabled="draft.submitted || savingAssignments" />
                    </label>
                    <div class="flex items-end justify-between gap-2 xl:justify-end">
                      <span v-if="draft.submitted" class="mb-2 inline-flex items-center gap-1 text-label-sm font-semibold text-tertiary"><span class="material-symbols-outlined text-[16px]">check_circle</span>Submitted</span>
                      <button v-else class="mb-0.5 flex h-8 w-8 items-center justify-center rounded-md text-error transition-colors hover:bg-error-container disabled:opacity-50" type="button" :disabled="savingAssignments" aria-label="Remove assignment row" @click="removeAssignmentDraft(service, draft)">
                        <span class="material-symbols-outlined text-[18px]">delete</span>
                      </button>
                    </div>
                  </div>
                </div>
              </article>
            </div>

            <p v-if="assignmentApiLimitation" class="mt-space-md rounded-lg bg-secondary-fixed/25 px-space-md py-space-sm text-body-sm text-on-surface-variant" role="status">
              Assignments were saved. Work sessions and additional hours for these assignments cannot be managed here yet.
            </p>
            <div class="mt-space-md flex flex-col gap-space-sm sm:flex-row sm:items-center sm:justify-between">
              <button class="inline-flex h-9 items-center justify-center gap-1.5 rounded-lg bg-primary px-space-md text-label-md font-semibold text-on-primary transition-colors hover:bg-primary-container disabled:cursor-not-allowed disabled:opacity-50 sm:ml-auto" type="button" :disabled="savingAssignments || employeesLoading || !hasValidAssignments" @click="submitAssignments">
                <span v-if="savingAssignments" class="material-symbols-outlined animate-spin text-[18px]">progress_activity</span>
                <span v-else class="material-symbols-outlined text-[18px]">save</span>
                {{ savingAssignments ? 'Saving assignments...' : 'Save assignments' }}
              </button>
            </div>
          </section>

          <section class="rounded-xl border border-secondary/20 bg-secondary-fixed/25 p-space-md" aria-labelledby="amendment-assignment-limitation">
            <div class="flex items-start gap-space-sm">
              <span class="material-symbols-outlined mt-0.5 text-on-secondary-fixed-variant">info</span>
              <div>
                <h2 id="amendment-assignment-limitation" class="text-label-md font-semibold text-on-secondary-fixed-variant">Work sessions &amp; additional hours unavailable</h2>
                <p class="mt-1 text-body-sm text-on-surface-variant">Work sessions and additional hours cannot be created or reviewed for these assignments from this page yet.</p>
              </div>
            </div>
          </section>
        </div>

        <aside class="space-y-space-md">
          <section class="rounded-xl border border-primary/15 bg-primary-fixed/20 p-space-md" aria-labelledby="amendment-total-title">
            <h2 id="amendment-total-title" class="text-label-lg font-semibold text-on-surface">Amendment total</h2>
            <p class="mt-2 font-mono text-headline-xl font-bold text-primary">{{ currency(amendment.totalAmount) }}</p>
            <dl class="mt-space-md space-y-2 border-t border-primary/15 pt-space-md text-body-sm">
              <div class="flex justify-between gap-2"><dt class="text-secondary">Created</dt><dd class="text-right font-medium text-on-surface">{{ formatDate(amendment.createdAt) }}</dd></div>
              <div class="flex justify-between gap-2"><dt class="text-secondary">Updated</dt><dd class="text-right font-medium text-on-surface">{{ amendment.updatedAt ? formatDate(amendment.updatedAt) : 'Not updated' }}</dd></div>
            </dl>
          </section>
          <p v-if="statusError" class="rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">{{ statusError }}</p>
          <button class="h-10 w-full rounded-lg bg-surface-container-low px-space-md text-label-md font-semibold text-on-surface transition-colors hover:bg-surface-container-high" type="button" @click="router.push({ name: 'repair-orders' })">Back to Repair Orders</button>
        </aside>
      </div>
    </template>

    <div v-if="pendingStatusChange && canStatus" class="fixed inset-0 z-[120] flex items-center justify-center bg-on-surface/40 p-space-md backdrop-blur-sm" role="alertdialog" aria-modal="true" aria-labelledby="amendment-status-confirm-title" @click.self="pendingStatusChange = null" @keydown.esc.stop.prevent="pendingStatusChange = null">
      <section class="w-full max-w-md rounded-xl bg-surface-container-lowest p-space-lg shadow-2xl">
        <div class="mb-space-md flex h-11 w-11 items-center justify-center rounded-full" :class="pendingStatusChange.status === 2 ? 'bg-tertiary-fixed text-tertiary' : 'bg-error-container text-on-error-container'">
          <span class="material-symbols-outlined">{{ pendingStatusChange.status === 2 ? 'check_circle' : 'warning' }}</span>
        </div>
        <h2 id="amendment-status-confirm-title" class="text-headline-md font-semibold text-on-surface">{{ pendingStatusChange.label }} amendment?</h2>
        <p class="mt-1 text-body-sm text-secondary">This updates the amendment status. The backend only allows status changes while approval is pending.</p>
        <div class="mt-space-lg flex justify-end gap-space-sm">
          <button class="h-9 rounded-lg px-space-md text-label-md font-semibold text-on-surface hover:bg-surface-container-low disabled:opacity-50" type="button" :disabled="savingStatus" @click="pendingStatusChange = null">Cancel</button>
          <button class="inline-flex h-9 items-center gap-1.5 rounded-lg px-space-md text-label-md font-semibold disabled:opacity-50" :class="pendingStatusChange.status === 2 ? 'bg-tertiary text-on-tertiary' : 'bg-error-container text-on-error-container'" type="button" :disabled="savingStatus" @click="confirmStatusChange">
            <span v-if="savingStatus" class="material-symbols-outlined animate-spin text-[18px]">progress_activity</span>{{ savingStatus ? 'Saving...' : `Confirm ${pendingStatusChange.label}` }}
          </button>
        </div>
      </section>
    </div>
  </section>
</template>

<script setup>
import { computed, nextTick, onMounted, ref } from 'vue'
import { RouterLink, useRoute, useRouter } from 'vue-router'
import { createRepairOrderAmendmentAssignments, getRepairOrderAmendment, updateRepairOrderAmendmentStatus } from '../api/repairOrderAmendments.js'
import { getEmployees } from '../api/employees.js'
import { getRepairOrderById } from '../api/repairOrders.js'
import { toast } from '../composables/useToast.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'
import { repairOrderAmendmentReasonLabel } from '../enums/repairOrderAmendmentReason.js'
import { formatDateTime as formatConfiguredDateTime } from '../utils/dateTime.js'
import { formatCurrency as formatConfiguredCurrency } from '../utils/format.js'

const route = useRoute()
const router = useRouter()
const { hasPermission } = useCurrentUser()
const canManage = computed(() => hasPermission(PERMISSIONS.RepairOrderAmendmentsManage))
const canStatus = computed(() => hasPermission(PERMISSIONS.RepairOrderAmendmentsStatus))
const canAssign = computed(() => hasPermission(PERMISSIONS.RepairOrderAmendmentsAssign))
const canViewEmployees = computed(() => hasPermission(PERMISSIONS.EmployeesView))
const canViewRepairOrders = computed(() => hasPermission(PERMISSIONS.RepairOrdersView))
const loading = ref(true)
const error = ref('')
const statusError = ref('')
const savingStatus = ref(false)
const amendment = ref(null)
const repairOrder = ref(null)
const pendingStatusChange = ref(null)
const activeEmployees = ref([])
const employeesLoading = ref(false)
const employeesError = ref('')
const assignmentDrafts = ref({})
const assignmentError = ref('')
const assignmentSuccess = ref('')
const assignmentApiLimitation = ref(false)
const savingAssignments = ref(false)
const assignmentDraftKey = ref(0)

const statusClass = computed(() => ({
  'Approval Pending': 'bg-secondary-container text-on-secondary-fixed',
  Accepted: 'bg-tertiary-fixed/60 text-on-tertiary-fixed-variant',
  Rejected: 'bg-error-container text-on-error-container',
  Cancelled: 'bg-surface-container-high text-on-surface-variant',
}[amendment.value?.status] || 'bg-surface-container-high text-on-surface-variant'))

function field(record, key) {
  if (!record) return undefined
  const camelKey = key.charAt(0).toLowerCase() + key.slice(1)
  return record[key] ?? record[camelKey]
}

function normalizeStatus(value) {
  const status = String(value ?? '').toLowerCase().replace(/[\s_-]/g, '')
  return { '1': 'Approval Pending', approvalpending: 'Approval Pending', '2': 'Accepted', accepted: 'Accepted', '3': 'Rejected', rejected: 'Rejected', '4': 'Cancelled', cancelled: 'Cancelled' }[status] || 'Unknown'
}

function recordsFrom(record, key) {
  const list = field(record, key)
  if (!Array.isArray(list)) throw new Error(`The server returned an invalid ${key.toLowerCase()} list.`)
  return list
}

function listRecordsFrom(response) {
  if (Array.isArray(response)) return response
  const list = field(response, 'Data') ?? field(response, 'Items') ?? field(response, 'Results')
  if (!Array.isArray(list)) throw new Error('The server returned an unexpected employee list.')
  return list
}

function countFrom(response, fallback = 0) {
  const total = Number(field(response, 'TotalCount') ?? field(response, 'Count'))
  return Number.isFinite(total) ? total : fallback
}

function normalizeCompensationType(value) {
  const type = String(value ?? '').toLowerCase().replace(/[\s_-]/g, '')
  return ({ '1': 1, hourly: 1, '2': 2, flatrate: 2, '3': 3, salary: 3, monthlysalary: 3 })[type] || null
}

function normalizeOrder(record) {
  return {
    number: field(record, 'OrderNumber') || 'Order number unavailable',
    customer: field(record, 'CustomerName') || 'Customer unavailable',
    vehicle: [field(record, 'VehicleCompanyName'), field(record, 'VehicleModelName')].filter(Boolean).join(' ') || 'Vehicle unavailable',
    plate: field(record, 'VehiclePlateNumber') || '',
  }
}

function createAssignmentDraft() {
  assignmentDraftKey.value += 1
  return {
    key: assignmentDraftKey.value,
    employeeId: null,
    compensationType: null,
    compensationRate: null,
    allocatedHours: null,
    submitted: false,
  }
}

async function loadActiveEmployees() {
  if (!canAssign.value || !canViewEmployees.value) {
    activeEmployees.value = []
    employeesError.value = ''
    employeesLoading.value = false
    return
  }
  employeesLoading.value = true
  employeesError.value = ''
  try {
    const employees = []
    const pageSize = 100
    let expectedCount = 0
    for (let pageNumber = 1; employees.length < expectedCount || pageNumber === 1; pageNumber += 1) {
      const response = await getEmployees({ PageNumber: pageNumber, PageSize: pageSize, Status: 1 })
      const rows = listRecordsFrom(response)
      if (pageNumber === 1) expectedCount = countFrom(response, rows.length)
      if (!rows.length && employees.length < expectedCount) {
        throw new Error('The active employee list changed while additional pages were loading.')
      }
      employees.push(...rows)
      if (!expectedCount || employees.length >= expectedCount) break
    }

    activeEmployees.value = employees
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
  } catch (requestError) {
    employeesError.value = `Unable to load active employees: ${errorMessage(requestError)}`
  } finally {
    employeesLoading.value = false
  }
}

function addAssignmentDraft(service) {
  if (!canAssign.value) return
  if (!assignmentDrafts.value[service.id]) assignmentDrafts.value[service.id] = []
  assignmentDrafts.value[service.id].push(createAssignmentDraft())
}

function removeAssignmentDraft(service, draft) {
  const drafts = assignmentDrafts.value[service.id] || []
  assignmentDrafts.value[service.id] = drafts.filter((item) => item.key !== draft.key)
}

function availableEmployees(service, draft) {
  const assignedIds = new Set((assignmentDrafts.value[service.id] || [])
    .filter((item) => item.key !== draft.key && item.employeeId != null)
    .map((item) => Number(item.employeeId)))
  return activeEmployees.value.filter((employee) => !assignedIds.has(employee.id))
}

function setAssignmentEmployee(draft) {
  const employee = activeEmployees.value.find((item) => item.id === Number(draft.employeeId))
  draft.compensationType = employee?.compensationType ?? null
  draft.compensationRate = employee?.compensationRate ?? null
}

function employeeCompensation(draft) {
  const employee = activeEmployees.value.find((item) => item.id === Number(draft.employeeId))
  if (!employee?.compensationType || employee.compensationRate == null) return 'Not configured'
  const labels = { 1: 'Hourly', 2: 'Flat Rate', 3: 'Monthly Salary' }
  return `${labels[employee.compensationType]} · ${currency(employee.compensationRate)}`
}

function submittedAssignments(service) {
  return (assignmentDrafts.value[service.id] || []).filter((draft) => draft.submitted)
}

function allAssignmentDrafts() {
  return Object.values(assignmentDrafts.value).flat()
}

function assignmentDraftStarted(draft) {
  return draft.employeeId != null || draft.compensationType != null
    || (draft.compensationRate !== null && draft.compensationRate !== '')
    || (draft.allocatedHours !== null && draft.allocatedHours !== '')
}

function assignmentDraftIsValid(draft) {
  return Number(draft.employeeId) > 0
    && [1, 2, 3].includes(Number(draft.compensationType))
    && Number.isFinite(Number(draft.compensationRate))
    && Number(draft.compensationRate) >= 0.01
    && Number.isFinite(Number(draft.allocatedHours))
    && Number(draft.allocatedHours) > 0
}

const hasValidAssignments = computed(() => {
  const pending = allAssignmentDrafts().filter((draft) => !draft.submitted && assignmentDraftStarted(draft))
  if (!pending.length || pending.some((draft) => !assignmentDraftIsValid(draft))) return false

  return Object.values(assignmentDrafts.value).every((drafts) => {
    const employeeIds = drafts.filter((draft) => !draft.submitted && draft.employeeId != null).map((draft) => Number(draft.employeeId))
    return new Set(employeeIds).size === employeeIds.length
  })
})

async function submitAssignments() {
  if (!canAssign.value || !amendment.value || savingAssignments.value || !hasValidAssignments.value) return
  const payload = []
  const submittedDrafts = []
  for (const service of amendment.value.services) {
    for (const draft of assignmentDrafts.value[service.id] || []) {
      if (draft.submitted || !assignmentDraftStarted(draft)) continue
      payload.push({
        AmendmentServiceId: service.id,
        EmployeeId: Number(draft.employeeId),
        CompensationType: Number(draft.compensationType),
        CompensationRate: Number(draft.compensationRate),
        AllocatedStandardLaborHours: Number(draft.allocatedHours),
      })
      submittedDrafts.push(draft)
    }
  }

  savingAssignments.value = true
  assignmentError.value = ''
  assignmentSuccess.value = ''
  try {
    await createRepairOrderAmendmentAssignments(amendment.value.id, payload)
    submittedDrafts.forEach((draft) => { draft.submitted = true })
    assignmentSuccess.value = `${payload.length} assignment${payload.length === 1 ? '' : 's'} submitted successfully.`
    assignmentApiLimitation.value = true
    toast.success('Amendment employee assignments saved.')
  } catch (requestError) {
    assignmentError.value = `Unable to save assignments: ${errorMessage(requestError)}`
  } finally {
    savingAssignments.value = false
  }
}

function normalizeAmendment(record) {
  return {
    id: Number(field(record, 'Id')),
    repairOrderId: Number(field(record, 'RepairOrderId')),
    reason: repairOrderAmendmentReasonLabel(field(record, 'Reason')),
    notes: field(record, 'Notes') || '',
    status: normalizeStatus(field(record, 'Status')),
    totalAmount: Number(field(record, 'TotalAmount')) || 0,
    createdAt: field(record, 'CreatedAt'),
    updatedAt: field(record, 'UpdatedAt'),
    services: recordsFrom(record, 'Services').map((item) => ({
      id: Number(field(item, 'Id')),
      name: field(item, 'ServiceName') || 'Service',
      quantity: Number(field(item, 'Quantity')) || 0,
      unitPrice: Number(field(item, 'UnitPrice')) || 0,
      totalPrice: Number(field(item, 'TotalPrice')) || 0,
    })),
    parts: recordsFrom(record, 'Parts').map((item) => ({
      id: Number(field(item, 'Id')),
      name: field(item, 'PartName') || 'Part',
      quantity: Number(field(item, 'Quantity')) || 0,
      unitPrice: Number(field(item, 'UnitPrice')) || 0,
      totalPrice: Number(field(item, 'TotalPrice')) || 0,
    })),
  }
}

function currency(value) {
  return formatConfiguredCurrency(Number(value) || 0)
}

function formatDate(value) {
  return formatConfiguredDateTime(value, 'Unavailable')
}

function errorMessage(requestError) {
  const data = requestError?.response?.data
  if (typeof data === 'string' && data.trim()) return data
  const message = field(data, 'Message') ?? field(data, 'Title')
  if (message) return message
  if (data?.errors && typeof data.errors === 'object') return Object.values(data.errors).flat().join(' ')
  return requestError?.message || 'An unexpected error occurred.'
}

async function loadDetails() {
  loading.value = true
  error.value = ''
  try {
    const record = await getRepairOrderAmendment(route.params.id)
    amendment.value = normalizeAmendment(record)
    assignmentDrafts.value = Object.fromEntries(amendment.value.services.map((service) => [service.id, []]))
    assignmentError.value = ''
    assignmentSuccess.value = ''
    assignmentApiLimitation.value = false
    const navigationOrder = window.history.state?.repairOrder
    const order = Number(navigationOrder?.id) === amendment.value.repairOrderId
      ? navigationOrder
      : canViewRepairOrders.value
        ? await getRepairOrderById(amendment.value.repairOrderId)
        : null
    repairOrder.value = order ? order.number ? order : normalizeOrder(order) : null
    activeEmployees.value = []
    employeesError.value = ''
    if (amendment.value.status === 'Accepted' && canAssign.value && canViewEmployees.value) await loadActiveEmployees()
  } catch (requestError) {
    error.value = `Unable to load amendment: ${errorMessage(requestError)}`
  } finally {
    loading.value = false
  }
}

function editAmendment() {
  if (!canManage.value || amendment.value?.status !== 'Approval Pending') return
  router.push({
    name: 'repair-order-amendment-edit',
    params: { repairOrderId: amendment.value.repairOrderId, amendmentId: amendment.value.id },
  })
}

function requestStatusChange(status) {
  if (!canStatus.value || amendment.value?.status !== 'Approval Pending' || savingStatus.value) return
  const labels = { 2: 'Accept', 3: 'Reject', 4: 'Cancel' }
  pendingStatusChange.value = { status, label: labels[status] }
}

async function confirmStatusChange() {
  if (!canStatus.value || !pendingStatusChange.value || !amendment.value || savingStatus.value) return
  savingStatus.value = true
  statusError.value = ''
  try {
    await updateRepairOrderAmendmentStatus(amendment.value.id, pendingStatusChange.value.status)
    const successLabels = { 2: 'accepted', 3: 'rejected', 4: 'cancelled' }
    toast.success(`Amendment ${successLabels[pendingStatusChange.value.status]}.`)
    pendingStatusChange.value = null
    await loadDetails()
  } catch (requestError) {
    statusError.value = `Unable to update amendment status: ${errorMessage(requestError)}`
    pendingStatusChange.value = null
  } finally {
    savingStatus.value = false
  }
}

onMounted(async () => {
  await loadDetails()
  if (window.history.state?.focusAmendmentAssignments) {
    await nextTick()
    document.getElementById('amendment-employee-assignment')?.scrollIntoView({ behavior: 'smooth', block: 'start' })
  }
})
</script>
