<template>
  <div v-if="open && canManage" class="fixed inset-0 z-[80] flex items-center justify-center bg-inverse-surface/40 p-4 backdrop-blur-sm" role="dialog" aria-modal="true" @click.self="requestClose">
    <section class="flex max-h-[92vh] w-full max-w-2xl flex-col overflow-hidden rounded-xl bg-surface-container-lowest shadow-2xl">
      <header class="flex items-center justify-between gap-space-md border-b border-outline-variant/30 bg-surface-container-low p-space-lg">
        <div class="flex items-center gap-space-sm">
          <div class="w-9 h-9 rounded-lg bg-primary-fixed flex items-center justify-center text-primary-container">
            <span class="material-symbols-outlined text-[20px]">{{ isEditing ? 'edit_note' : 'assignment_add' }}</span>
          </div>
          <div>
            <h2 class="text-headline-md font-semibold text-on-surface">{{ isEditing ? 'Edit Vehicle Check-In' : 'New Vehicle Check-In' }}</h2>
            <p class="mt-0.5 text-body-sm text-secondary">{{ isEditing ? `Updating check-in #${checkInId}.` : 'Register a new vehicle check-in.' }}</p>
          </div>
        </div>
        <button class="rounded-lg p-1 text-secondary hover:bg-surface-container hover:text-on-surface" type="button" aria-label="Close" @click="requestClose">
          <span class="material-symbols-outlined">close</span>
        </button>
      </header>
      <form class="space-y-space-md overflow-y-auto p-space-lg" @submit.prevent="saveCheckIn">
        <div class="grid gap-space-md sm:grid-cols-2">
          <div class="sm:col-span-2">
            <p class="mb-1.5 text-label-md font-semibold text-on-surface">Customer *</p>
            <AppointmentCustomerPicker v-if="canViewCustomers" :model-value="selectedCustomer" :disabled="hasAppointment || isEditing" @update:model-value="handleCustomerSelection" />
          </div>
          <div>
            <label class="text-label-md font-semibold text-on-surface">Customer vehicle *
              <select v-model="form.vehicleId" class="mt-1.5 h-9 w-full rounded-lg bg-surface-container-low px-space-md text-body-md font-normal text-on-surface outline-none focus:ring-2 focus:ring-primary/20 disabled:cursor-not-allowed disabled:opacity-60" required :disabled="!form.customerId || vehiclesLoading || !vehicles.length || hasAppointment" @change="handleVehicleChange">
                <option value="">{{ vehiclesLoading ? 'Loading vehicles...' : !form.customerId ? 'Select a customer first' : !vehicles.length ? 'No vehicles for this customer' : 'Select a vehicle' }}</option>
                <option v-for="vehicle in vehicles" :key="vehicle.id" :value="String(vehicle.id)">{{ vehicle.name }} — {{ vehicle.plate }}</option>
              </select>
            </label>
            <span v-if="vehiclesError" class="mt-1 flex items-center justify-between text-label-sm font-normal text-error" role="alert">
              {{ vehiclesError }} <button class="text-primary disabled:opacity-50" type="button" :disabled="saving" @click="loadCustomerVehicles">Retry</button>
            </span>
          </div>
          <div>
            <label class="text-label-md font-semibold text-on-surface">Confirmed appointment (optional)
              <select v-model="form.appointmentId" class="mt-1.5 h-9 w-full rounded-lg bg-surface-container-low px-space-md text-body-md font-normal text-on-surface outline-none focus:ring-2 focus:ring-primary/20" :disabled="!form.customerId || appointmentsLoading" @change="handleAppointmentChange">
                <option value="">{{ appointmentsLoading ? 'Loading appointments...' : !form.customerId ? 'Select a customer first' : 'Walk-in (no appointment)' }}</option>
                <option v-for="appointment in confirmedAppointments" :key="appointment.id" :value="String(appointment.id)" :disabled="isAppointmentUsed(appointment.id)">{{ appointmentOptionLabel(appointment) }}{{ isAppointmentUsed(appointment.id) ? ' — already checked in' : '' }}</option>
              </select>
            </label>
            <span v-if="appointmentsError" class="mt-1 flex items-center justify-between text-label-sm font-normal text-error" role="alert">
              {{ appointmentsError }} <button class="text-primary disabled:opacity-50" type="button" :disabled="saving" @click="loadConfirmedAppointments">Retry</button>
            </span>
            <p v-else-if="form.customerId && !appointmentsLoading && !confirmedAppointments.length" class="mt-1 text-label-sm font-normal text-secondary">No confirmed appointments for this customer.</p>
          </div>
          <div class="sm:col-span-2">
            <p class="text-label-md font-semibold text-on-surface">Complaints <span v-if="!form.appointmentId" class="text-error">*</span></p>
            <div class="mt-1.5 max-h-40 space-y-1 overflow-y-auto rounded-lg bg-surface-container-low p-space-sm" :class="{ 'opacity-60': hasAppointment }">
              <p v-if="complaintsLoading" class="px-2 py-1 text-body-sm text-secondary">Loading complaints...</p>
              <p v-else-if="!complaints.length" class="px-2 py-1 text-body-sm text-secondary">No complaints available.</p>
              <label v-for="complaint in complaints" :key="complaint.id" class="flex items-center gap-2 rounded-md px-2 py-1.5 text-body-sm text-on-surface" :class="hasAppointment ? 'cursor-not-allowed' : 'cursor-pointer hover:bg-surface-container'">
                <input v-model="form.complaintIds" class="accent-primary disabled:cursor-not-allowed" type="checkbox" :value="String(complaint.id)" :disabled="complaintsLoading || hasAppointment" />
                <span>{{ complaint.name }}</span>
              </label>
            </div>
            <p class="mt-1 text-label-sm text-secondary">{{ hasAppointment ? 'Not needed — the appointment already has its complaints.' : 'Select at least one complaint for a walk-in check-in.' }}</p>
            <span v-if="complaintsError" class="mt-1 flex items-center justify-between text-label-sm font-normal text-error" role="alert">
              {{ complaintsError }} <button class="text-primary disabled:opacity-50" type="button" :disabled="saving" @click="loadComplaints">Retry</button>
            </span>
          </div>
          <label class="text-label-md font-semibold text-on-surface">Fuel Level *
            <select v-model.number="form.fuelLevel" class="mt-1.5 h-9 w-full rounded-lg bg-surface-container-low px-space-md text-body-md font-normal text-on-surface outline-none focus:ring-2 focus:ring-primary/20" required>
              <option :value="0">Empty</option>
              <option :value="1">Quarter</option>
              <option :value="2">Half</option>
              <option :value="3">Three Quarters</option>
              <option :value="4">Full</option>
            </select>
          </label>
          <label class="text-label-md font-semibold text-on-surface">Check-In Time *
            <input v-model="form.checkInAt" class="mt-1.5 h-9 w-full rounded-lg bg-surface-container-low px-space-md text-body-md font-normal text-on-surface outline-none focus:ring-2 focus:ring-primary/20" type="datetime-local" required />
          </label>
          <label v-if="isEditing" class="text-label-md font-semibold text-on-surface">Status *
            <select v-model.number="form.status" class="mt-1.5 h-9 w-full rounded-lg bg-surface-container-low px-space-md text-body-md font-normal text-on-surface outline-none focus:ring-2 focus:ring-primary/20" required>
              <option :value="0">Awaiting</option>
              <option :value="1">In Progress</option>
              <option :value="2">Cancelled</option>
              <option :value="3">Completed</option>
            </select>
          </label>
          <label class="text-label-md font-semibold text-on-surface sm:col-span-2">Notes
            <textarea v-model="form.notes" class="mt-1.5 w-full rounded-lg bg-surface-container-low px-space-md py-2 text-body-md font-normal text-on-surface outline-none focus:ring-2 focus:ring-primary/20" rows="2" />
          </label>
          <div class="sm:col-span-2">
            <div class="flex items-center justify-between">
              <p class="text-label-md font-semibold text-on-surface">Damage photos <span class="font-normal text-secondary">(optional)</span></p>
              <span class="text-label-sm text-secondary">{{ damageImages.length + pendingImages.length }}/{{ maxDamageImages }}</span>
            </div>
            <div v-if="damageImages.length || pendingImages.length" class="mt-1.5 grid grid-cols-3 gap-2 sm:grid-cols-4">
              <div v-for="image in damageImages" :key="`saved-${image.id}`" class="group relative aspect-square overflow-hidden rounded-lg bg-surface-container-low ring-1 ring-outline-variant/40">
                <img v-if="image.url" :src="image.url" :alt="image.description || 'Damage photo'" class="h-full w-full object-cover" />
                <div v-else class="flex h-full w-full items-center justify-center px-1 text-center text-label-sm text-secondary">Unavailable</div>
                <button v-if="canDeleteImage" class="absolute right-1 top-1 hidden rounded-full bg-inverse-surface/70 p-1 text-white group-hover:block disabled:opacity-50" type="button" :disabled="deletingImage || saving" aria-label="Remove photo" @click="removeDamageImage(image)">
                  <span class="material-symbols-outlined text-[16px]">delete</span>
                </button>
              </div>
              <div v-for="(pending, index) in pendingImages" :key="pending.key" class="group relative aspect-square overflow-hidden rounded-lg bg-surface-container-low ring-1 ring-primary/40">
                <img :src="pending.preview" alt="Pending damage photo" class="h-full w-full object-cover" />
                <button class="absolute right-1 top-1 rounded-full bg-inverse-surface/70 p-1 text-white" type="button" aria-label="Remove pending photo" :disabled="saving" @click="removePendingImage(index)">
                  <span class="material-symbols-outlined text-[16px]">close</span>
                </button>
                <span class="absolute inset-x-0 bottom-0 bg-inverse-surface/70 py-0.5 text-center text-[10px] font-semibold uppercase tracking-wide text-white">Pending</span>
              </div>
            </div>
            <label v-if="damageImages.length + pendingImages.length < maxDamageImages" class="mt-1.5 inline-flex cursor-pointer items-center gap-1.5 rounded-lg border border-dashed border-outline-variant px-space-md py-2 text-label-md text-secondary hover:bg-surface-container-low">
              <span class="material-symbols-outlined text-[18px]">add_a_photo</span>
              Add photos
              <input class="hidden" type="file" accept="image/jpeg,image/png,image/webp" multiple :disabled="saving" @change="handleImageSelection" />
            </label>
            <p class="mt-1 text-label-sm text-secondary">JPG, PNG or WEBP · up to 10 MB each. {{ isEditing ? 'Removing a saved photo is immediate.' : 'Photos are uploaded once the check-in is saved.' }}</p>
          </div>
        </div>
        <div class="flex justify-end gap-space-sm border-t border-outline-variant/30 pt-space-md">
          <button class="h-9 rounded-lg bg-surface-container-low px-space-md text-label-lg text-on-surface hover:bg-surface-container disabled:cursor-not-allowed disabled:opacity-50" type="button" :disabled="saving" @click="requestClose">Cancel</button>
          <button class="flex h-9 items-center gap-1.5 rounded-lg bg-primary px-space-lg text-label-lg font-semibold text-on-primary hover:bg-primary-container disabled:cursor-not-allowed disabled:opacity-50" type="submit" :disabled="!(isEditing ? canEdit : canCreate) || saving">
            <span v-if="saving" class="material-symbols-outlined animate-spin text-headline-sm">progress_activity</span>
            <span v-else class="material-symbols-outlined text-headline-sm">check</span>
            {{ saving ? 'Saving...' : isEditing ? 'Save Changes' : 'Complete Check-In' }}
          </button>
        </div>
      </form>
    </section>
  </div>
</template>

<script setup>
import { computed, onBeforeUnmount, ref, watch } from 'vue'
import http from '../../api/http.js'
import { toErrorMessage } from '../../api/auth.js'
import { toast } from '../../composables/useToast.js'
import { useCurrentUser } from '../../composables/useCurrentUser.js'
import { PERMISSIONS } from '../../permissions.js'
import AppointmentCustomerPicker from '../customers/AppointmentCustomerPicker.vue'
import {
  formatDate as formatConfiguredDate,
  formatTime as formatConfiguredTime,
  nowDateTimeLocal,
  toDateTimeLocalValue,
  workshopWallClockToUtc,
  zonedTimestamp,
} from '../../utils/dateTime.js'

const props = defineProps({
  open: { type: Boolean, default: false },
  checkIn: { type: Object, default: null },
})

const emit = defineEmits(['close', 'saved'])
const { hasPermission } = useCurrentUser()
const canCreate = computed(() => hasPermission(PERMISSIONS.VehicleCheckInsCreate))
const canEdit = computed(() => hasPermission(PERMISSIONS.VehicleCheckInsEdit))
const canDeleteImage = computed(() => hasPermission(PERMISSIONS.VehicleCheckInsDelete))
const canManage = computed(() => canCreate.value || canEdit.value)
const canViewCustomers = computed(() => hasPermission(PERMISSIONS.CustomersView))
const canViewCustomerVehicles = computed(() => hasPermission(PERMISSIONS.CustomerVehiclesView))
const canViewAppointments = computed(() => hasPermission(PERMISSIONS.AppointmentsView))
const canViewComplaints = computed(() => hasPermission(PERMISSIONS.CustomerComplaintsView))
const canViewCheckIns = computed(() => hasPermission(PERMISSIONS.VehicleCheckInsView))

const isEditing = computed(() => Boolean(props.checkIn))
const checkInId = computed(() => props.checkIn?.id ?? props.checkIn?.Id ?? null)

const saving = ref(false)
const selectedCustomer = ref(null)
const vehicles = ref([])
const vehiclesLoading = ref(false)
const vehiclesError = ref('')
const confirmedAppointments = ref([])
const appointmentsLoading = ref(false)
const appointmentsError = ref('')
const complaints = ref([])
const complaintsLoading = ref(false)
const complaintsError = ref('')
const usedAppointmentIds = ref([])
let vehiclesRequestId = 0
let appointmentsRequestId = 0
let complaintsRequestId = 0

const form = ref({
  vehicleId: '',
  customerId: '',
  appointmentId: '',
  fuelLevel: 3,
  notes: '',
  checkInAt: nowDateTimeLocal(),
  complaintIds: [],
  status: 0,
})
const hasAppointment = computed(() => Boolean(form.value.appointmentId))

const maxDamageImages = 8
const maxDamageImageBytes = 10 * 1024 * 1024
const allowedImageTypes = ['image/jpeg', 'image/png', 'image/webp']
const damageImages = ref([])
const pendingImages = ref([])
const deletingImage = ref(false)
const uploadingImages = ref(false)

function pick(record, keys, fallback = null) {
  for (const key of keys) {
    const value = record?.[key]
    if (value !== null && value !== undefined && value !== '') return value
  }
  return fallback
}

function clearPendingImages() {
  for (const item of pendingImages.value) {
    if (item.preview) URL.revokeObjectURL(item.preview)
  }
  pendingImages.value = []
  uploadingImages.value = false
  deletingImage.value = false
}

function resetState() {
  form.value = {
    vehicleId: '',
    customerId: '',
    appointmentId: '',
    fuelLevel: 3,
    notes: '',
    checkInAt: nowDateTimeLocal(),
    complaintIds: [],
    status: 0,
  }
  selectedCustomer.value = null
  vehicles.value = []
  vehiclesLoading.value = false
  vehiclesError.value = ''
  confirmedAppointments.value = []
  appointmentsLoading.value = false
  appointmentsError.value = ''
  complaints.value = []
  complaintsLoading.value = false
  complaintsError.value = ''
  usedAppointmentIds.value = []
  damageImages.value = []
  vehiclesRequestId += 1
  appointmentsRequestId += 1
  complaintsRequestId += 1
  clearPendingImages()
}

function initialize() {
  resetState()
  if (!canManage.value) return

  if (!props.checkIn) {
    loadComplaints()
    loadUsedAppointmentIds()
    return
  }

  const customerId = pick(props.checkIn, ['customerId', 'CustomerId'])
  const vehicleId = pick(props.checkIn, ['vehicleId', 'VehicleId'])
  const appointmentId = pick(props.checkIn, ['appointmentId', 'AppointmentId'])
  const complaintIds = pick(props.checkIn, ['complaintIds', 'ComplaintIds'], [])

  selectedCustomer.value = {
    id: customerId,
    name: props.checkIn.customerName || props.checkIn.CustomerName || 'Customer',
    phone: props.checkIn.customerPhone || props.checkIn.CustomerPhone || '',
    code: '',
  }
  form.value = {
    vehicleId: vehicleId === null ? '' : String(vehicleId),
    customerId: customerId === null ? '' : String(customerId),
    appointmentId: appointmentId === null ? '' : String(appointmentId),
    fuelLevel: Number(props.checkIn.fuelLevel ?? props.checkIn.FuelLevel ?? 0),
    notes: props.checkIn.notes ?? props.checkIn.Notes ?? '',
    checkInAt: toDateTimeLocalValue(props.checkIn.received ?? props.checkIn.Received),
    complaintIds: Array.isArray(complaintIds) ? complaintIds.map((value) => String(value)) : [],
    status: Number(props.checkIn.status ?? props.checkIn.Status ?? 0),
  }

  const savedImages = pick(props.checkIn, ['damageImages', 'DamageImages'], [])
  damageImages.value = (Array.isArray(savedImages) ? savedImages : []).map((image) => ({
    id: image.id ?? image.Id,
    url: image.url ?? image.Url ?? null,
    description: image.description ?? image.Description ?? '',
  }))

  const wantedVehicleId = form.value.vehicleId
  const wantedAppointmentId = form.value.appointmentId
  loadComplaints()
  loadUsedAppointmentIds(wantedAppointmentId)
  if (!customerId) return
  Promise.all([loadCustomerVehicles(), loadConfirmedAppointments()]).then(() => {
    form.value.vehicleId = wantedVehicleId
    form.value.appointmentId = wantedAppointmentId
  })
}

watch(
  () => props.open,
  (open) => {
    if (open && canManage.value) initialize()
    else resetState()
  },
  { immediate: true },
)

onBeforeUnmount(() => clearPendingImages())

function requestClose() {
  if (saving.value) return
  emit('close')
}

function handleCustomerSelection(customer) {
  if (!canManage.value) return
  selectedCustomer.value = customer
  form.value.customerId = customer?.id === null || customer?.id === undefined ? '' : String(customer.id)
  form.value.vehicleId = ''
  form.value.appointmentId = ''
  vehicles.value = []
  confirmedAppointments.value = []
  vehiclesError.value = ''
  appointmentsError.value = ''
  if (!form.value.customerId) {
    vehiclesRequestId += 1
    appointmentsRequestId += 1
    vehiclesLoading.value = false
    appointmentsLoading.value = false
    return
  }
  loadCustomerVehicles()
  loadConfirmedAppointments()
}

function handleVehicleChange() {
  if (!form.value.appointmentId) return
  const appointment = confirmedAppointments.value.find((item) => String(item.id) === String(form.value.appointmentId))
  if (appointment && String(appointment.vehicleId) !== String(form.value.vehicleId)) {
    form.value.appointmentId = ''
  }
}

function handleAppointmentChange() {
  if (!form.value.appointmentId) return
  if (isAppointmentUsed(form.value.appointmentId)) {
    toast.error('This appointment already has a check-in. Pick another appointment or use walk-in.')
    form.value.appointmentId = ''
    return
  }
  form.value.complaintIds = []
  const appointment = confirmedAppointments.value.find((item) => String(item.id) === String(form.value.appointmentId))
  if (!appointment || !appointment.vehicleId) return
  const match = vehicles.value.find((vehicle) => String(vehicle.id) === String(appointment.vehicleId))
  if (match) {
    form.value.vehicleId = String(match.id)
    return
  }
  const name = [appointment.vehicleMake, appointment.vehicleModel, appointment.vehicleYear]
    .filter((part) => part !== null && part !== undefined && part !== '')
    .join(' ') || 'Vehicle'
  vehicles.value.push({
    id: appointment.vehicleId,
    name,
    plate: appointment.vehiclePlate || '—',
  })
  form.value.vehicleId = String(appointment.vehicleId)
}

function appointmentOptionLabel(appointment) {
  if (!appointment?.dateTime) return `Appointment #${appointment?.id ?? ''}`
  const dateLabel = formatConfiguredDate(appointment.dateTime)
  const timeLabel = formatConfiguredTime(appointment.dateTime)
  if (dateLabel === '—' || timeLabel === '—') return `Appointment #${appointment.id}`
  return `${dateLabel} · ${timeLabel} · ${appointment.vehiclePlate || 'Vehicle'}`
}

function isAppointmentUsed(appointmentId) {
  if (appointmentId === null || appointmentId === undefined || appointmentId === '') return false
  return usedAppointmentIds.value.some((id) => String(id) === String(appointmentId))
}

async function loadUsedAppointmentIds(excludeAppointmentId = null) {
  if (!canViewCheckIns.value) {
    usedAppointmentIds.value = []
    return
  }
  try {
    const response = await http.get('/vehicle-check-ins/appointments/used')
    const payload = Array.isArray(response.data)
      ? response.data
      : response.data?.Data ?? response.data?.data ?? []
    usedAppointmentIds.value = (Array.isArray(payload) ? payload : [])
      .map((id) => String(id))
      .filter((id) => !excludeAppointmentId || id !== String(excludeAppointmentId))
  } catch {
    // Non-critical: the API still rejects duplicates on submit.
    usedAppointmentIds.value = []
  }
}

function handleImageSelection(event) {
  const input = event.target
  const files = Array.from(input.files || [])
  input.value = ''
  if (!files.length) return

  const remaining = maxDamageImages - damageImages.value.length - pendingImages.value.length
  if (remaining <= 0) {
    toast.info(`Up to ${maxDamageImages} photos per check-in.`)
    return
  }

  let added = 0
  for (const file of files) {
    if (added >= remaining) break
    if (!allowedImageTypes.includes(file.type)) {
      toast.error(`${file.name}: unsupported format. Use JPG, PNG or WEBP.`)
      continue
    }
    if (file.size > maxDamageImageBytes) {
      toast.error(`${file.name} is larger than 10 MB.`)
      continue
    }
    pendingImages.value.push({
      key: `${Date.now()}-${added}-${Math.random().toString(16).slice(2)}`,
      file,
      preview: URL.createObjectURL(file),
    })
    added += 1
  }

  if (files.length > remaining) {
    toast.info(`Only ${maxDamageImages} photos can be attached per check-in.`)
  }
}

function removePendingImage(index) {
  const item = pendingImages.value[index]
  if (item?.preview) URL.revokeObjectURL(item.preview)
  pendingImages.value.splice(index, 1)
}

async function removeDamageImage(image) {
  if (!canDeleteImage.value || !isEditing.value || deletingImage.value || saving.value) return
  deletingImage.value = true
  try {
    await http.delete(`/vehicle-check-ins/${checkInId.value}/damage-images/${image.id}`)
    damageImages.value = damageImages.value.filter((item) => item.id !== image.id)
    toast.success('Photo removed.')
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to remove photo.'))
  } finally {
    deletingImage.value = false
  }
}

async function uploadPendingImages(checkInIdentifier) {
  if (!canEdit.value) return { failed: 0, total: 0 }
  const items = [...pendingImages.value]
  if (!items.length) return { failed: 0, total: 0 }
  if (!checkInIdentifier) return { failed: items.length, total: items.length }

  uploadingImages.value = true
  let failed = 0
  try {
    for (const item of items) {
      const formData = new FormData()
      formData.append('file', item.file)
      try {
        await http.post(`/vehicle-check-ins/${checkInIdentifier}/damage-images`, formData, {
          headers: { 'Content-Type': 'multipart/form-data' },
        })
      } catch {
        failed += 1
      }
    }
  } finally {
    uploadingImages.value = false
    for (const item of items) {
      if (item.preview) URL.revokeObjectURL(item.preview)
    }
    pendingImages.value = []
  }

  return { failed, total: items.length }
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
  for (const key of ['items', 'Items', 'vehicles', 'Vehicles', 'appointments', 'Appointments', 'complaints', 'Complaints', 'records', 'Records', 'results', 'Results']) {
    if (Array.isArray(payload?.[key])) return payload[key]
  }
  return null
}

function getValue(record, keys) {
  for (const key of keys) {
    if (record?.[key] !== null && record?.[key] !== undefined && record[key] !== '') return record[key]
  }
  return null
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

function normalizeAppointment(record, index) {
  return {
    id: getValue(record, ['appointmentId', 'AppointmentId', 'id', 'Id']) ?? `appointment-${index}`,
    customerId: getValue(record, ['customerId', 'CustomerId']),
    vehicleId: getValue(record, ['vehicleId', 'VehicleId']),
    vehiclePlate: getValue(record, ['vehiclePlateNumber', 'VehiclePlateNumber']),
    vehicleMake: getValue(record, ['vehicleMake', 'VehicleMake']),
    vehicleModel: getValue(record, ['vehicleModel', 'VehicleModel']),
    vehicleYear: getValue(record, ['vehicleYear', 'VehicleYear']),
    dateTime: getValue(record, ['dateTime', 'DateTime']),
    isActive: Boolean(getValue(record, ['isActive', 'IsActive']) ?? true),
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

async function loadCustomerVehicles() {
  if (!canManage.value || !canViewCustomerVehicles.value) {
    vehicles.value = []
    vehiclesLoading.value = false
    vehiclesError.value = ''
    return
  }
  const requestId = ++vehiclesRequestId
  const customerId = form.value.customerId
  form.value.vehicleId = ''
  vehicles.value = []
  vehiclesError.value = ''
  if (!customerId) {
    vehiclesLoading.value = false
    return
  }
  vehiclesLoading.value = true
  try {
    const allRecords = []
    let currentPage = 1
    const pageSize = 100
    while (currentPage <= 50) {
      const response = await http.get(`/customers/${encodeURIComponent(customerId)}/vehicles`, {
        params: { page: currentPage, pageSize },
      })
      if (requestId !== vehiclesRequestId) return
      const payload = unwrapPayload(response.data)
      const records = getRecords(payload)
      if (!records) throw new Error('The customer vehicles response was not a list.')
      allRecords.push(...records)
      if (records.length < pageSize) break
      currentPage += 1
    }
    if (requestId !== vehiclesRequestId) return
    vehicles.value = allRecords.map(normalizeVehicle)
    if (vehicles.value.length === 1) form.value.vehicleId = String(vehicles.value[0].id)
  } catch (error) {
    if (requestId === vehiclesRequestId) {
      vehicles.value = []
      vehiclesError.value = toErrorMessage(error, 'Unable to load vehicles for this customer.')
    }
  } finally {
    if (requestId === vehiclesRequestId) vehiclesLoading.value = false
  }
}

async function loadConfirmedAppointments() {
  if (!canManage.value || !canViewAppointments.value) {
    confirmedAppointments.value = []
    appointmentsLoading.value = false
    appointmentsError.value = ''
    return
  }
  const requestId = ++appointmentsRequestId
  const customerId = form.value.customerId
  confirmedAppointments.value = []
  form.value.appointmentId = ''
  appointmentsError.value = ''
  if (!customerId) {
    appointmentsLoading.value = false
    return
  }
  appointmentsLoading.value = true
  try {
    const allRecords = []
    let currentPage = 1
    const pageSize = 200
    while (currentPage <= 50) {
      const response = await http.get('/appointments', {
        params: { page: currentPage, pageSize, status: 0 },
      })
      if (requestId !== appointmentsRequestId) return
      const payload = unwrapPayload(response.data)
      const records = getRecords(payload)
      if (!records) throw new Error('The appointments response was not a list.')
      allRecords.push(...records)
      if (records.length < pageSize) break
      currentPage += 1
    }
    if (requestId !== appointmentsRequestId) return
    confirmedAppointments.value = allRecords
      .map(normalizeAppointment)
      .filter((appointment) => appointment.isActive && String(appointment.customerId) === String(customerId))
      .sort((first, second) => (workshopWallClockToUtc(first.dateTime)?.getTime() ?? 0) - (workshopWallClockToUtc(second.dateTime)?.getTime() ?? 0))
  } catch (error) {
    if (requestId === appointmentsRequestId) {
      confirmedAppointments.value = []
      appointmentsError.value = toErrorMessage(error, 'Unable to load confirmed appointments.')
    }
  } finally {
    if (requestId === appointmentsRequestId) appointmentsLoading.value = false
  }
}

async function loadComplaints() {
  if (!canManage.value || !canViewComplaints.value) {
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
    const pageSize = 200
    while (currentPage <= 50) {
      const response = await http.get('/CustomerComplaints', {
        params: { Page: currentPage, PageSize: pageSize, Filter: 1 },
      })
      if (requestId !== complaintsRequestId) return
      const payload = unwrapPayload(response.data)
      const records = getRecords(payload)
      if (!records) throw new Error('The customer complaints response was not a list.')
      allRecords.push(...records)
      if (records.length < pageSize) break
      currentPage += 1
    }
    if (requestId !== complaintsRequestId) return
    const activeComplaints = allRecords.map(normalizeComplaint).filter((complaint) => complaint.active)
    complaints.value = activeComplaints
    form.value.complaintIds = form.value.complaintIds
      .filter((id) => activeComplaints.some((complaint) => String(complaint.id) === String(id)))
  } catch (error) {
    if (requestId === complaintsRequestId) {
      complaints.value = []
      complaintsError.value = toErrorMessage(error, 'Unable to load customer complaints.')
    }
  } finally {
    if (requestId === complaintsRequestId) complaintsLoading.value = false
  }
}

async function saveCheckIn() {
  if (!(isEditing.value ? canEdit.value : canCreate.value) || saving.value) return
  const customerId = Number(form.value.customerId)
  const vehicleId = Number(form.value.vehicleId)
  const appointmentId = form.value.appointmentId ? Number(form.value.appointmentId) : null
  const complaintIds = form.value.complaintIds
    .map(Number)
    .filter((id) => Number.isSafeInteger(id) && id > 0)

  if (!selectedCustomer.value || !Number.isSafeInteger(customerId) || customerId <= 0) {
    toast.error('Select a customer.')
    return
  }
  if (!Number.isSafeInteger(vehicleId) || vehicleId <= 0) {
    toast.error('Select one of the customer vehicles.')
    return
  }
  if (appointmentId !== null) {
    const appointment = confirmedAppointments.value.find((item) => Number(item.id) === appointmentId)
    if (!appointment) {
      toast.error('Select a confirmed appointment or choose walk-in.')
      return
    }
    if (isAppointmentUsed(appointmentId)) {
      toast.error('This appointment already has a check-in. Pick another appointment or use walk-in.')
      return
    }
    if (Number(appointment.vehicleId) !== vehicleId) {
      toast.error('The selected vehicle does not match the appointment.')
      return
    }
  }
  if (appointmentId === null && complaintIds.length === 0 && !isEditing.value) {
    toast.error('Select at least one complaint for a walk-in check-in.')
    return
  }

  saving.value = true
  try {
    const payload = {
      VehicleId: vehicleId,
      CustomerId: customerId,
      FuelLevel: form.value.fuelLevel,
      Notes: form.value.notes || null,
      CheckInAt: zonedTimestamp(form.value.checkInAt) || new Date().toISOString(),
    }
    if (isEditing.value) payload.Status = Number(form.value.status) || 0
    if (appointmentId !== null) payload.AppointmentId = appointmentId
    if (complaintIds.length) payload.ComplaintIds = complaintIds

    let savedId = checkInId.value
    if (isEditing.value) {
      await http.put(`/vehicle-check-ins/${savedId}`, payload)
    } else {
      const response = await http.post('/vehicle-check-ins', payload)
      savedId = response.data?.CheckInId
        ?? response.data?.checkInId
        ?? response.data?.data?.checkInId
        ?? response.data?.data?.CheckInId
        ?? null
    }

    const created = !isEditing.value
    const { failed, total } = await uploadPendingImages(savedId)

    if (failed > 0) {
      toast.error(`${failed} of ${total} photo${total === 1 ? '' : 's'} failed to upload. Open the check-in and add ${failed === 1 ? 'it' : 'them'} again.`)
    } else {
      toast.success(created ? 'Check-in created successfully.' : 'Check-in updated successfully.')
    }

    emit('saved', { id: savedId, created })
    emit('close')
  } catch (error) {
    toast.error(toErrorMessage(error, isEditing.value ? 'Unable to update check-in.' : 'Unable to create check-in.'))
  } finally {
    saving.value = false
  }
}
</script>
