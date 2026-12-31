<template>
  <section class="mx-auto w-full max-w-[1400px] px-space-md pb-space-2xl pt-space-lg sm:px-space-xl">
    <header class="mb-space-lg flex flex-col gap-space-md sm:flex-row sm:items-end sm:justify-between">
      <div>
        <nav class="mb-1 flex flex-wrap items-center gap-space-xs text-label-md text-on-surface-variant" aria-label="Breadcrumb">
          <RouterLink class="transition-colors hover:text-primary" :to="{ name: 'repair-orders' }">Repair Orders</RouterLink>
          <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
          <span class="font-semibold text-on-surface">Amendments</span>
        </nav>
        <h1 class="text-2xl font-semibold tracking-tight text-on-surface sm:text-headline-lg">Repair Order Amendments</h1>
        <p class="mt-1 text-body-md text-secondary">View and manage amendments for this repair order.</p>
      </div>
      <button
        v-if="canAddAmendment"
        class="inline-flex h-10 items-center justify-center gap-1.5 rounded-lg bg-primary px-space-md text-label-md font-semibold text-on-primary transition-colors hover:bg-primary-container"
        type="button"
        @click="addAmendment"
      >
        <span class="material-symbols-outlined text-[18px]">add</span>{{ amendments.length ? 'Add Another Amendment' : 'Add Amendment' }}
      </button>
    </header>

    <div v-if="loading" class="flex min-h-40 items-center justify-center gap-2 rounded-xl bg-surface-container-lowest text-body-sm text-secondary" role="status">
      <span class="material-symbols-outlined animate-spin">progress_activity</span>Loading repair order amendments...
    </div>
    <div v-else-if="error" class="flex flex-col gap-space-sm rounded-xl border border-error/20 bg-error-container p-space-md text-body-sm text-on-error-container" role="alert">
      <p>{{ error }}</p>
      <button class="w-fit font-semibold underline" type="button" @click="loadPage">Retry</button>
    </div>
    <template v-else-if="repairOrder">
      <section class="mb-space-lg grid grid-cols-1 gap-space-sm rounded-xl border border-outline-variant/30 bg-surface-container-lowest p-space-md shadow-sm sm:grid-cols-2 lg:grid-cols-4">
        <div class="rounded-lg bg-surface-container-low p-space-sm">
          <p class="text-label-sm text-secondary">Repair order</p>
          <p class="mt-1 font-mono text-label-md font-semibold text-primary">{{ repairOrder.number }}</p>
        </div>
        <div class="rounded-lg bg-surface-container-low p-space-sm">
          <p class="text-label-sm text-secondary">Customer</p>
          <p class="mt-1 truncate text-label-md font-semibold text-on-surface">{{ repairOrder.customer }}</p>
        </div>
        <div class="rounded-lg bg-surface-container-low p-space-sm">
          <p class="text-label-sm text-secondary">Vehicle</p>
          <p class="mt-1 truncate text-label-md font-semibold text-on-surface">{{ repairOrder.vehicle }}</p>
          <p class="font-mono text-label-sm text-secondary">{{ repairOrder.plate }}</p>
        </div>
        <div class="rounded-lg bg-surface-container-low p-space-sm">
          <p class="text-label-sm text-secondary">Repair order status</p>
          <p class="mt-1"><span class="inline-flex rounded-full px-2 py-1 text-label-sm font-semibold" :class="orderStatusClass">{{ repairOrder.status }}</span></p>
        </div>
      </section>

      <section class="overflow-hidden rounded-xl border border-outline-variant/30 bg-surface-container-lowest shadow-sm" aria-labelledby="amendments-table-title">
        <header class="flex items-center justify-between border-b border-outline-variant/30 px-space-md py-space-sm sm:px-space-lg">
          <h2 id="amendments-table-title" class="text-label-lg font-semibold text-on-surface">Amendments</h2>
          <span class="rounded-full bg-surface-container-high px-2 py-0.5 text-label-sm font-semibold text-secondary">{{ amendments.length }}</span>
        </header>

        <div v-if="!amendments.length" class="px-space-md py-space-xl text-center">
          <span class="material-symbols-outlined text-3xl text-outline">description</span>
          <p class="mt-1 text-body-sm text-secondary">No amendments exist for this repair order yet.</p>
          <button v-if="canAddAmendment" class="mt-space-sm font-semibold text-primary hover:underline" type="button" @click="addAmendment">Add the first amendment</button>
          <p v-else class="mt-space-sm text-label-sm text-secondary">Amendments can only be created for accepted repair orders.</p>
        </div>

        <ScrollableTable v-else>
          <table class="w-full min-w-[980px] text-left text-body-sm">
            <thead class="bg-surface-container-low text-label-sm uppercase tracking-wide text-secondary">
              <tr>
                <th class="px-space-md py-3">Reason</th>
                <th class="px-space-md py-3 text-center">Services</th>
                <th class="px-space-md py-3 text-center">Parts</th>
                <th class="px-space-md py-3 text-right">Total</th>
                <th class="px-space-md py-3">Status</th>
                <th class="px-space-md py-3">Created</th>
                <th class="px-space-md py-3 text-right">Actions</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-outline-variant/25">
              <tr v-for="amendment in visibleAmendments" :key="amendment.id">
                <td class="max-w-[280px] px-space-md py-3 font-medium text-on-surface">{{ amendment.reason }}</td>
                <td class="px-space-md py-3 text-center font-mono">{{ amendment.services.length }}</td>
                <td class="px-space-md py-3 text-center font-mono">{{ amendment.parts.length }}</td>
                <td class="px-space-md py-3 text-right font-mono font-semibold">{{ currency(amendment.totalAmount) }}</td>
                <td class="px-space-md py-3">
                  <span class="inline-flex whitespace-nowrap rounded-full px-2 py-1 text-label-sm font-semibold" :class="amendmentStatusClass(amendment.status)">{{ amendment.status }}</span>
                </td>
                <td class="whitespace-nowrap px-space-md py-3 text-label-sm text-secondary">{{ formatDate(amendment.createdAt) }}</td>
                <td class="px-space-md py-3">
                  <div class="flex justify-end gap-1.5">
                    <button class="inline-flex h-8 items-center gap-1 rounded-lg bg-surface-container-low px-space-sm text-label-sm font-semibold text-on-surface hover:bg-surface-container-high" type="button" @click="viewAmendment(amendment)">
                      <span class="material-symbols-outlined text-[16px]">visibility</span>View
                    </button>
                    <button v-if="canManage && amendment.status === 'Approval Pending'" class="inline-flex h-8 items-center gap-1 rounded-lg bg-surface-container-low px-space-sm text-label-sm font-semibold text-on-surface hover:bg-surface-container-high" type="button" @click="editAmendment(amendment)">
                      <span class="material-symbols-outlined text-[16px]">edit</span>Update
                    </button>
                    <button v-if="canAccept && amendment.status === 'Approval Pending'" class="inline-flex h-8 items-center gap-1 rounded-lg bg-tertiary px-space-sm text-label-sm font-semibold text-on-tertiary hover:opacity-90 disabled:opacity-50" type="button" :disabled="savingStatus" @click="requestAccept(amendment)">
                      <span class="material-symbols-outlined text-[16px]">check_circle</span>Accept
                    </button>
                  </div>
                </td>
              </tr>
            </tbody>
          </table>
        </ScrollableTable>
        <footer v-if="amendments.length" class="flex flex-col items-center justify-between gap-space-sm border-t border-outline-variant/30 px-space-md py-space-sm text-label-sm text-secondary sm:flex-row">
          <span>Showing {{ (page - 1) * pageSize + 1 }}–{{ Math.min(page * pageSize, amendments.length) }} of {{ amendments.length }} amendments</span>
          <nav v-if="pageCount > 1" class="flex items-center gap-1" aria-label="Amendment pages">
            <button class="flex h-8 w-8 items-center justify-center rounded-lg hover:bg-surface-container-low disabled:cursor-not-allowed disabled:opacity-40" type="button" aria-label="First amendments page" :disabled="page <= 1" @click="page = 1">
              <span class="material-symbols-outlined text-[18px]">first_page</span>
            </button>
            <button class="flex h-8 w-8 items-center justify-center rounded-lg hover:bg-surface-container-low disabled:cursor-not-allowed disabled:opacity-40" type="button" aria-label="Previous amendments page" :disabled="page <= 1" @click="page -= 1">
              <span class="material-symbols-outlined text-[18px]">chevron_left</span>
            </button>
            <span class="min-w-16 text-center">{{ page }} / {{ pageCount }}</span>
            <button class="flex h-8 w-8 items-center justify-center rounded-lg hover:bg-surface-container-low disabled:cursor-not-allowed disabled:opacity-40" type="button" aria-label="Next amendments page" :disabled="page >= pageCount" @click="page += 1">
              <span class="material-symbols-outlined text-[18px]">chevron_right</span>
            </button>
            <button class="flex h-8 w-8 items-center justify-center rounded-lg hover:bg-surface-container-low disabled:cursor-not-allowed disabled:opacity-40" type="button" aria-label="Last amendments page" :disabled="page >= pageCount" @click="page = pageCount">
              <span class="material-symbols-outlined text-[18px]">last_page</span>
            </button>
          </nav>
        </footer>
      </section>

      <p v-if="statusError" class="mt-space-md rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">{{ statusError }}</p>
      <button class="mt-space-md h-9 rounded-lg bg-surface-container-low px-space-md text-label-md font-semibold text-on-surface transition-colors hover:bg-surface-container-high" type="button" @click="router.push({ name: 'repair-orders' })">
        Back to Repair Orders
      </button>
    </template>

    <div v-if="pendingAccept && canAccept" class="fixed inset-0 z-[120] flex items-center justify-center bg-on-surface/40 p-space-md backdrop-blur-sm" role="dialog" aria-modal="true" aria-labelledby="amendment-accept-title" @click.self="closeAcceptModal" @keydown.esc.stop.prevent="closeAcceptModal">
      <section class="flex max-h-[90vh] w-full max-w-2xl flex-col overflow-hidden rounded-xl bg-surface-container-lowest shadow-2xl">
        <header class="border-b border-outline-variant/30 px-space-lg py-space-md">
          <div class="mb-space-sm flex h-11 w-11 items-center justify-center rounded-full bg-tertiary-fixed/60 text-tertiary">
            <span class="material-symbols-outlined">group_add</span>
          </div>
          <h2 id="amendment-accept-title" class="text-headline-md font-semibold text-on-surface">
            {{ pendingAccept.services.length && canAssignBeforeAccept ? 'Assign employees before accepting' : 'Accept this amendment?' }}
          </h2>
          <p class="mt-1 text-body-sm text-secondary">
            {{ assignmentUnavailableReason
              ? 'Confirm to accept the amendment now. Employee assignments can be completed later from the amendment details page.'
              : pendingAccept.services.length
                ? 'Assign at least one active employee to every amendment service.'
                : 'This amendment has no services to assign. Confirm to accept it.' }}
          </p>
        </header>

        <div class="space-y-space-md overflow-y-auto p-space-lg">
          <div v-if="assignmentError" class="flex items-center justify-between gap-space-sm rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
            <span>{{ assignmentError }}</span>
            <button class="shrink-0 font-semibold underline" type="button" :disabled="assignmentLoading || savingStatus" @click="requestAccept(pendingAccept)">Retry</button>
          </div>
          <p v-if="acceptError" class="rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">{{ acceptError }}</p>
          <div v-if="assignmentLoading" class="flex min-h-28 items-center justify-center gap-2 text-body-sm text-secondary" role="status">
            <span class="material-symbols-outlined animate-spin">progress_activity</span>Loading employees and service labor hours...
          </div>
          <p v-else-if="assignmentUnavailableReason" class="rounded-lg bg-secondary-container/40 p-space-md text-body-sm text-on-surface-variant">
            {{ assignmentUnavailableReason }}
          </p>
          <template v-else-if="pendingAccept.services.length">
            <p v-if="!assignmentEmployees.length && !assignmentError" class="rounded-lg bg-surface-container-low p-space-md text-body-sm text-secondary">
              No active employees are available to assign.
            </p>
            <article v-for="service in pendingAccept.services" :key="service.id" class="rounded-lg border border-outline-variant/40 bg-surface-container-low p-space-md">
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
                    <select v-model.number="assignment.employeeId" class="mt-1 h-9 w-full rounded-lg border border-outline-variant/40 bg-surface-container-low px-2 text-body-sm focus:outline-none focus:ring-2 focus:ring-primary/20" :aria-label="`Employee ${index + 1} for ${service.name}`" @change="setAssignmentEmployee(assignment)">
                      <option :value="null" disabled>Select an employee</option>
                      <option v-for="employee in availableAssignmentEmployees(service, assignment)" :key="employee.id" :value="employee.id">{{ employee.name }} · {{ employee.role }}</option>
                    </select>
                    <span v-if="assignment.employeeId" class="mt-1 block text-label-sm text-secondary">{{ employeeCompensation(assignment) }}</span>
                  </label>
                  <label class="text-label-md font-medium text-on-surface">
                    Allocated hours
                    <input v-model.number="assignment.hours" class="mt-1 h-9 w-full rounded-lg border border-outline-variant/40 bg-surface-container-low px-2 font-mono text-body-sm focus:outline-none focus:ring-2 focus:ring-primary/20" type="number" min="0.01" step="0.01" :max="service.standardLaborHours || undefined" :aria-label="`Allocated hours for employee ${index + 1} on ${service.name}`" />
                  </label>
                  <button class="flex h-9 items-center justify-center rounded-lg px-2 text-error transition-colors hover:bg-error-container" type="button" :aria-label="`Remove employee ${index + 1} from ${service.name}`" @click="removeAssignment(service, index)">
                    <span class="material-symbols-outlined text-[18px]">delete</span>
                  </button>
                </div>
                <p v-if="assignmentValidationError(service)" class="text-label-md text-error" role="alert">{{ assignmentValidationError(service) }}</p>
                <button class="inline-flex items-center gap-1 text-label-md font-semibold text-primary hover:text-primary-container disabled:cursor-not-allowed disabled:opacity-50" type="button" :disabled="!assignmentEmployees.length || service.standardLaborHours == null || serviceAssignmentTotal(service) >= service.standardLaborHours" @click="addAssignment(service)">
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
          <button class="h-10 rounded-lg bg-surface-container-lowest px-space-md text-label-lg font-semibold text-on-surface hover:bg-surface-container-high disabled:opacity-50" type="button" :disabled="savingStatus" @click="closeAcceptModal">Cancel</button>
          <button class="inline-flex h-10 items-center justify-center gap-1.5 rounded-lg bg-tertiary px-space-md text-label-lg font-semibold text-on-tertiary disabled:cursor-not-allowed disabled:opacity-50" type="button" :disabled="savingStatus || assignmentLoading || Boolean(assignmentError) || !canConfirmAccept" @click="confirmAccept">
            <span v-if="savingStatus" class="material-symbols-outlined animate-spin text-[18px]">progress_activity</span>
            {{ savingStatus ? 'Accepting...' : 'Accept Amendment' }}
          </button>
        </footer>
      </section>
    </div>
  </section>
</template>

<script setup>
import { computed, onMounted, ref } from 'vue'
import { RouterLink, useRoute, useRouter } from 'vue-router'
import {
  createRepairOrderAmendmentAssignments,
  getRepairOrderAmendment,
  getRepairOrderAmendmentsByRepairOrder,
  updateRepairOrderAmendmentStatus,
} from '../api/repairOrderAmendments.js'
import { getEmployees } from '../api/employees.js'
import { getRepairOrderById } from '../api/repairOrders.js'
import { getService } from '../api/services.js'
import { repairOrderAmendmentReasonLabel } from '../enums/repairOrderAmendmentReason.js'
import { toast } from '../composables/useToast.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'
import { formatDate as formatConfiguredDate } from '../utils/dateTime.js'
import { formatCurrency as formatConfiguredCurrency } from '../utils/format.js'

const route = useRoute()
const router = useRouter()
const { hasPermission } = useCurrentUser()
const canManage = computed(() => hasPermission(PERMISSIONS.RepairOrderAmendmentsManage))
const canStatus = computed(() => hasPermission(PERMISSIONS.RepairOrderAmendmentsStatus))
const canAssign = computed(() => hasPermission(PERMISSIONS.RepairOrderAmendmentsAssign))
const canAccept = computed(() => canStatus.value)
const canViewEmployees = computed(() => hasPermission(PERMISSIONS.EmployeesView))
const canViewServices = computed(() => hasPermission(PERMISSIONS.ServicesView))
const canAssignBeforeAccept = computed(() => canAssign.value && canViewEmployees.value && canViewServices.value)
const canViewRepairOrders = computed(() => hasPermission(PERMISSIONS.RepairOrdersView))
const loading = ref(true)
const error = ref('')
const statusError = ref('')
const savingStatus = ref(false)
const assignmentEmployees = ref([])
const assignmentError = ref('')
const acceptError = ref('')
const assignmentUnavailableReason = ref('')
const serviceEmployeeAssignments = ref({})
const assignmentDraftKey = ref(0)
const repairOrder = ref(null)
const amendments = ref([])
const page = ref(1)
const pageSize = 10
const pendingAccept = ref(null)
let acceptRequestVersion = 0

const canAddAmendment = computed(() => canManage.value && repairOrder.value?.status === 'Accepted')
const pageCount = computed(() => Math.max(1, Math.ceil(amendments.value.length / pageSize)))
const visibleAmendments = computed(() => amendments.value.slice((page.value - 1) * pageSize, page.value * pageSize))
const assignmentLoadingEmployees = ref(false)
const assignmentLoadingServices = ref(false)
const assignmentLoading = computed(() => assignmentLoadingEmployees.value || assignmentLoadingServices.value)
const canConfirmAccept = computed(() => {
  if (!pendingAccept.value) return false
  if (!pendingAccept.value.services.length) return true
  if (!canAssignBeforeAccept.value) return true
  return assignmentEmployees.value.length > 0
    && pendingAccept.value.services.every((service) => {
      const assignments = serviceEmployeeAssignments.value[service.id] || []
      return assignments.length > 0 && !assignmentValidationError(service)
    })
})
const orderStatusClass = computed(() => repairOrder.value?.status === 'Accepted'
  ? 'bg-tertiary-fixed/60 text-on-tertiary-fixed-variant'
  : 'bg-surface-container-high text-on-surface-variant')

function field(record, key) {
  if (!record) return undefined
  const camelKey = key.charAt(0).toLowerCase() + key.slice(1)
  return record[key] ?? record[camelKey]
}

function normalizeOrderStatus(value) {
  const status = String(value ?? '').toLowerCase().replace(/[\s_-]/g, '')
  return { '1': 'Approval Pending', approvalpending: 'Approval Pending', '2': 'Accepted', accepted: 'Accepted', '3': 'Rejected', rejected: 'Rejected', '4': 'Cancelled', cancelled: 'Cancelled', canceled: 'Cancelled' }[status] || 'Unknown'
}

function normalizeAmendmentStatus(value) {
  const status = String(value ?? '').toLowerCase().replace(/[\s_-]/g, '')
  return { '1': 'Approval Pending', approvalpending: 'Approval Pending', '2': 'Accepted', accepted: 'Accepted', '3': 'Rejected', rejected: 'Rejected', '4': 'Cancelled', cancelled: 'Cancelled', canceled: 'Cancelled' }[status] || 'Unknown'
}

function normalizeRepairOrder(record) {
  if (record?.number) return record
  return {
    id: Number(field(record, 'Id')),
    number: field(record, 'OrderNumber') || 'Order number unavailable',
    customer: field(record, 'CustomerName') || 'Customer unavailable',
    vehicle: [field(record, 'VehicleCompanyName'), field(record, 'VehicleModelName')].filter(Boolean).join(' ') || 'Vehicle unavailable',
    plate: field(record, 'VehiclePlateNumber') || '',
    status: normalizeOrderStatus(field(record, 'Status')),
  }
}

function normalizeAmendment(record) {
  const id = field(record, 'Id')
    ?? field(record, 'AmendmentId')
    ?? field(record, 'RepairOrderAmendmentId')
  const services = field(record, 'Services')
  return {
    id: Number(id),
    reason: repairOrderAmendmentReasonLabel(field(record, 'Reason')),
    status: normalizeAmendmentStatus(field(record, 'Status')),
    totalAmount: Number(field(record, 'TotalAmount')) || 0,
    createdAt: field(record, 'CreatedAt'),
    services: Array.isArray(services) ? services.map((service) => ({
      id: Number(field(service, 'Id')),
      serviceId: Number(field(service, 'ServiceId')),
      name: field(service, 'ServiceName') || 'Service',
      quantity: Number(field(service, 'Quantity')) || 0,
      standardLaborHours: null,
    })) : [],
    parts: Array.isArray(field(record, 'Parts')) ? field(record, 'Parts') : [],
  }
}

function errorMessage(requestError) {
  const data = requestError?.response?.data
  if (typeof data === 'string' && data.trim()) return data
  const message = field(data, 'Message') ?? field(data, 'Title')
  if (message) return message
  if (data?.errors && typeof data.errors === 'object') return Object.values(data.errors).flat().join(' ')
  return requestError?.message || 'An unexpected error occurred.'
}

function currency(value) {
  return formatConfiguredCurrency(Number(value) || 0)
}

function formatDate(value) {
  return formatConfiguredDate(value, 'Unavailable')
}

function amendmentStatusClass(status) {
  return {
    'Approval Pending': 'bg-secondary-container text-on-secondary-fixed',
    Accepted: 'bg-tertiary-fixed/60 text-on-tertiary-fixed-variant',
    Rejected: 'bg-error-container text-on-error-container',
    Cancelled: 'bg-surface-container-high text-on-surface-variant',
  }[status] || 'bg-surface-container-high text-on-surface-variant'
}

function listRecordsFrom(response) {
  if (Array.isArray(response)) return response
  const records = field(response, 'Data') ?? field(response, 'Items') ?? field(response, 'Results')
  if (!Array.isArray(records)) throw new Error('The server returned an unexpected employee list.')
  return records
}

function normalizeCompensationType(value) {
  const type = String(value ?? '').toLowerCase().replace(/[\s_-]/g, '')
  return ({ '1': 1, hourly: 1, '2': 2, flatrate: 2, '3': 3, salary: 3, monthlysalary: 3 })[type] || null
}

function formatAssignmentHours(value) {
  return Number(value || 0).toFixed(2)
}

function serviceAssignmentTotal(service) {
  return (serviceEmployeeAssignments.value[service.id] || [])
    .reduce((total, assignment) => total + (Number(assignment.hours) || 0), 0)
}

function serviceRemainingHours(service) {
  return Math.max(0, Number(service.standardLaborHours || 0) - serviceAssignmentTotal(service))
}

function assignmentValidationError(service) {
  const assignments = serviceEmployeeAssignments.value[service.id] || []
  if (!Number.isFinite(Number(service.standardLaborHours)) || Number(service.standardLaborHours) <= 0) {
    return 'Positive standard labor hours are unavailable for this service.'
  }
  if (!assignments.length) return 'Assign at least one employee.'
  if (assignments.some((assignment) => !Number.isInteger(Number(assignment.employeeId)) || Number(assignment.employeeId) <= 0)) {
    return 'Select an employee for every assignment.'
  }
  if (assignments.some((assignment) => ![1, 2, 3].includes(Number(assignment.compensationType))
    || !Number.isFinite(Number(assignment.compensationRate))
    || Number(assignment.compensationRate) < 0.01)) {
    return 'The selected employee must have a valid compensation plan.'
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

function availableAssignmentEmployees(service, assignment) {
  const selectedIds = new Set((serviceEmployeeAssignments.value[service.id] || [])
    .filter((item) => item !== assignment)
    .map((item) => Number(item.employeeId)))
  return assignmentEmployees.value.filter((employee) => !selectedIds.has(employee.id))
}

function addAssignment(service) {
  if (!serviceEmployeeAssignments.value[service.id]) serviceEmployeeAssignments.value[service.id] = []
  assignmentDraftKey.value += 1
  serviceEmployeeAssignments.value[service.id].push({
    key: assignmentDraftKey.value,
    employeeId: null,
    compensationType: null,
    compensationRate: null,
    hours: null,
  })
}

function removeAssignment(service, index) {
  serviceEmployeeAssignments.value[service.id].splice(index, 1)
}

function setAssignmentEmployee(assignment) {
  const employee = assignmentEmployees.value.find((item) => item.id === Number(assignment.employeeId))
  assignment.compensationType = employee?.compensationType ?? null
  assignment.compensationRate = employee?.compensationRate ?? null
}

function employeeCompensation(assignment) {
  if (!assignment.compensationType || assignment.compensationRate == null) return 'Compensation not configured'
  const labels = { 1: 'Hourly', 2: 'Flat Rate', 3: 'Monthly Salary' }
  return `${labels[assignment.compensationType]} · ${currency(assignment.compensationRate)}`
}

async function loadPage() {
  loading.value = true
  error.value = ''
  statusError.value = ''
  try {
    const repairOrderId = Number(route.params.repairOrderId)
    if (!Number.isInteger(repairOrderId) || repairOrderId <= 0) throw new Error('The repair order ID is invalid.')

    const navigationOrder = window.history.state?.repairOrder
    let orderRecord
    if (Number(navigationOrder?.id) === repairOrderId) {
      orderRecord = navigationOrder
    } else if (canViewRepairOrders.value) {
      orderRecord = await getRepairOrderById(repairOrderId)
    } else {
      orderRecord = { id: repairOrderId, status: 'Unknown' }
    }
    if (!orderRecord) throw new Error('Repair order not found.')
    repairOrder.value = normalizeRepairOrder(orderRecord)

    try {
      const response = await getRepairOrderAmendmentsByRepairOrder(repairOrderId)
      const records = Array.isArray(response)
        ? response
        : Array.isArray(field(response, 'Data'))
          ? field(response, 'Data')
          : []
      const normalized = records.map(normalizeAmendment)
      if (normalized.some((amendment) => !Number.isInteger(amendment.id) || amendment.id <= 0)) {
        throw new Error('The server returned an amendment without a valid ID.')
      }
      amendments.value = normalized
      page.value = Math.min(page.value, pageCount.value)
    } catch (requestError) {
      if (requestError?.response?.status !== 404) throw requestError
      amendments.value = []
      page.value = 1
    }
  } catch (requestError) {
    error.value = `Unable to load repair order amendments: ${errorMessage(requestError)}`
  } finally {
    loading.value = false
  }
}

function addAmendment() {
  if (!canManage.value || !canAddAmendment.value) return
  router.push({
    name: 'repair-order-amendment-create',
    params: { repairOrderId: repairOrder.value.id },
  })
}

function viewAmendment(amendment) {
  router.push({
    name: 'repair-order-amendment-details',
    params: { id: amendment.id },
  })
}

function editAmendment(amendment) {
  if (!canManage.value || amendment.status !== 'Approval Pending') return
  router.push({
    name: 'repair-order-amendment-edit',
    params: { repairOrderId: repairOrder.value.id, amendmentId: amendment.id },
  })
}

async function loadActiveAssignmentEmployees() {
  if (!canViewEmployees.value) throw new Error('You do not have permission to view active employees.')
  const employees = []
  const pageSize = 100
  let expectedCount = 0
  for (let pageNumber = 1; employees.length < expectedCount || pageNumber === 1; pageNumber += 1) {
    const response = await getEmployees({ PageNumber: pageNumber, PageSize: pageSize, Status: 1 })
    const rows = listRecordsFrom(response)
    if (pageNumber === 1) {
      const count = Number(field(response, 'TotalCount') ?? field(response, 'Count'))
      expectedCount = Number.isInteger(count) && count >= 0 ? count : rows.length
    }
    if (!rows.length && employees.length < expectedCount) {
      throw new Error('The active employee list changed while additional pages were loading.')
    }
    employees.push(...rows)
    if (!expectedCount || employees.length >= expectedCount) break
  }

  return employees
    .map((employee) => {
      const compensation = field(employee, 'Compensation')
      return {
        id: Number(field(employee, 'EmployeeId') ?? field(employee, 'Id')),
        name: String(field(employee, 'FullName') ?? field(employee, 'Name') ?? '').trim(),
        role: String(field(employee, 'RoleName') ?? field(employee, 'Role') ?? 'Employee'),
        compensationType: normalizeCompensationType(field(compensation, 'CompensationType')),
        compensationRate: field(compensation, 'Amount') == null ? null : Number(field(compensation, 'Amount')),
      }
    })
    .filter((employee) => Number.isInteger(employee.id) && employee.id > 0 && employee.name)
}

async function loadAmendmentServiceHours(services) {
  if (!canViewServices.value) throw new Error('You do not have permission to view service labor hours.')
  return Promise.all(services.map(async (service) => {
    if (!Number.isInteger(service.serviceId) || service.serviceId <= 0) {
      throw new Error(`The service ID is unavailable for ${service.name}.`)
    }
    const record = await getService(service.serviceId)
    const standardLaborHours = Number(field(record, 'StandardLaborHours'))
    if (!Number.isFinite(standardLaborHours) || standardLaborHours <= 0) {
      throw new Error(`Positive standard labor hours are unavailable for ${service.name}.`)
    }
    return { id: service.id, standardLaborHours }
  }))
}

async function requestAccept(amendment) {
  if (!canAccept.value || !amendment || amendment.status !== 'Approval Pending' || savingStatus.value) return
  const requestVersion = ++acceptRequestVersion
  pendingAccept.value = { ...amendment }
  assignmentEmployees.value = []
  assignmentError.value = ''
  acceptError.value = ''
  assignmentUnavailableReason.value = ''
  serviceEmployeeAssignments.value = {}
  assignmentLoadingEmployees.value = true
  assignmentLoadingServices.value = true

  try {
    const record = await getRepairOrderAmendment(amendment.id)
    if (requestVersion !== acceptRequestVersion) return
    const details = normalizeAmendment(record)
    if (details.services.some((service) => !Number.isInteger(service.id) || service.id <= 0)) {
      throw new Error('The server returned an amendment service without a valid ID.')
    }
    pendingAccept.value = { ...amendment, ...details }
    serviceEmployeeAssignments.value = Object.fromEntries(details.services.map((service) => [service.id, []]))

    if (!details.services.length) {
      assignmentLoadingEmployees.value = false
      assignmentLoadingServices.value = false
      return
    }

    if (!canAssignBeforeAccept.value) {
      assignmentUnavailableReason.value = !canAssign.value
        ? 'You do not have permission to assign employees. You can still accept this amendment; assignments can be added later from the amendment details page.'
        : !canViewEmployees.value
          ? 'You do not have permission to view active employees, so employees cannot be selected here. You can still accept this amendment; assignments can be added later from the amendment details page.'
          : 'You do not have permission to view service labor hours, so employees cannot be assigned here. You can still accept this amendment; assignments can be added later from the amendment details page.'
      return
    }

    const [employeesResult, hoursResult] = await Promise.allSettled([
      loadActiveAssignmentEmployees(),
      loadAmendmentServiceHours(details.services),
    ])
    if (requestVersion !== acceptRequestVersion) return

    if (employeesResult.status === 'fulfilled') {
      assignmentEmployees.value = employeesResult.value
    } else {
      assignmentError.value = `Unable to load active employees: ${errorMessage(employeesResult.reason)}`
    }
    if (hoursResult.status === 'fulfilled') {
      const hoursByServiceId = new Map(hoursResult.value.map((service) => [service.id, service.standardLaborHours]))
      pendingAccept.value.services.forEach((service) => {
        service.standardLaborHours = hoursByServiceId.get(service.id) ?? null
      })
    } else {
      const message = `Unable to load service labor hours: ${errorMessage(hoursResult.reason)}`
      assignmentError.value = [assignmentError.value, message].filter(Boolean).join(' ')
    }
  } catch (requestError) {
    if (requestVersion === acceptRequestVersion) {
      assignmentError.value = `Unable to prepare employee assignments: ${errorMessage(requestError)}`
    }
  } finally {
    if (requestVersion === acceptRequestVersion) {
      assignmentLoadingEmployees.value = false
      assignmentLoadingServices.value = false
    }
  }
}

function closeAcceptModal() {
  if (savingStatus.value) return
  acceptRequestVersion += 1
  pendingAccept.value = null
  assignmentError.value = ''
  acceptError.value = ''
  assignmentUnavailableReason.value = ''
  assignmentEmployees.value = []
  serviceEmployeeAssignments.value = {}
}

function buildAssignmentPayload(amendment) {
  return amendment.services.flatMap((service) => (serviceEmployeeAssignments.value[service.id] || [])
    .map((assignment) => ({
      AmendmentServiceId: service.id,
      EmployeeId: Number(assignment.employeeId),
      CompensationType: Number(assignment.compensationType),
      CompensationRate: Number(assignment.compensationRate),
      AllocatedStandardLaborHours: Number(assignment.hours),
    })))
}

async function confirmAccept() {
  if (!canAccept.value) return
  const amendment = pendingAccept.value
  if (!amendment || savingStatus.value || assignmentLoading.value || !canConfirmAccept.value) return
  savingStatus.value = true
  assignmentError.value = ''
  acceptError.value = ''

  const assignments = buildAssignmentPayload(amendment)
  let assignmentFailure = ''
  try {
    await updateRepairOrderAmendmentStatus(amendment.id, 2)
    if (assignments.length) {
      try {
        await createRepairOrderAmendmentAssignments(amendment.id, assignments)
      } catch (requestError) {
        assignmentFailure = errorMessage(requestError)
      }
    }

    pendingAccept.value = null
    toast.success(assignmentFailure
      ? 'Amendment accepted.'
      : assignments.length ? 'Amendment accepted and employees assigned.' : 'Amendment accepted.')
    await loadPage()
    if (assignmentFailure) {
      statusError.value = `Amendment accepted, but employee assignments were not saved: ${assignmentFailure} Open the amendment details to retry assignments.`
      toast.error('The amendment was accepted, but employee assignments need to be retried.')
    }
  } catch (requestError) {
    acceptError.value = `Unable to accept amendment: ${errorMessage(requestError)}`
  } finally {
    savingStatus.value = false
  }
}

onMounted(loadPage)
</script>
