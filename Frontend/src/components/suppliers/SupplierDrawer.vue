<template>
  <div v-if="open" class="fixed inset-0 z-[80] flex justify-end" role="dialog" aria-modal="true" aria-labelledby="supplier-drawer-title">
    <button class="absolute inset-0 bg-inverse-surface/30 backdrop-blur-[2px]" aria-label="Close drawer" type="button" @click="requestClose"></button>
    <form class="relative z-10 flex h-full w-full max-w-lg flex-col bg-surface-container-lowest shadow-2xl" novalidate @submit.prevent="saveSupplier">
      <header class="flex items-start justify-between gap-space-md border-b border-outline-variant/30 bg-surface-container-low p-space-lg">
        <div class="flex items-start gap-space-sm">
          <div class="flex h-9 w-9 shrink-0 items-center justify-center rounded-lg bg-primary-fixed text-primary-container">
            <span class="material-symbols-outlined text-[20px]">{{ headerIcon }}</span>
          </div>
          <div>
            <h2 id="supplier-drawer-title" class="text-headline-md font-semibold text-on-surface">{{ headerTitle }}</h2>
            <p class="mt-0.5 text-body-sm text-secondary">{{ headerSubtitle }}</p>
          </div>
        </div>
        <button class="flex h-8 w-8 shrink-0 items-center justify-center rounded-lg text-secondary transition-colors hover:bg-surface-container hover:text-on-surface" type="button" aria-label="Close drawer" @click="requestClose">
          <span class="material-symbols-outlined text-[20px]">close</span>
        </button>
      </header>

      <div class="flex-1 overflow-y-auto p-space-lg">
        <div v-if="loading" class="flex items-center gap-space-sm text-body-sm text-secondary" role="status">
          <span class="material-symbols-outlined animate-spin text-headline-md text-primary">progress_activity</span>
          Loading supplier details...
        </div>

        <div v-else-if="loadError" class="flex items-start justify-between gap-space-sm rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
          <span>{{ loadError }}</span>
          <button class="shrink-0 rounded bg-surface-container-lowest px-space-sm py-1 text-label-md text-on-surface" type="button" @click="initialize">Retry</button>
        </div>

        <div v-else class="flex flex-col gap-space-md">
          <label class="flex flex-col gap-1.5">
            <span class="flex items-center justify-between text-label-lg text-on-surface">
              <span>Supplier name <span class="text-error">*</span></span>
              <span class="text-label-sm text-secondary">Corporate entity</span>
            </span>
            <input v-model="form.name" class="h-9 w-full rounded-lg bg-surface-container-low px-3 text-body-sm text-on-surface placeholder:text-secondary transition-colors focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" maxlength="255" placeholder="e.g. Continental Aftermarket AG" required :readonly="isView" type="text" />
          </label>

          <div class="grid gap-space-md sm:grid-cols-2">
            <label class="flex flex-col gap-1.5">
              <span class="text-label-lg text-on-surface">Tax number / VAT <span class="text-error">*</span></span>
              <input v-model="form.taxNumber" class="h-9 w-full rounded-lg bg-surface-container-low px-3 font-mono text-body-sm text-on-surface placeholder:text-secondary transition-colors focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" maxlength="255" placeholder="US-TAX-89210943" required :readonly="isView" type="text" />
            </label>
            <label class="flex flex-col gap-1.5">
              <span class="text-label-lg text-on-surface">Phone number <span class="text-error">*</span></span>
              <div class="relative">
                <span class="material-symbols-outlined pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-[16px] text-secondary">call</span>
                <input v-model="form.phone" class="h-9 w-full rounded-lg bg-surface-container-low pl-9 pr-3 text-body-sm text-on-surface placeholder:text-secondary transition-colors focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" maxlength="255" placeholder="+1 (555) 000-0000" required :readonly="isView" type="tel" />
              </div>
            </label>
          </div>

          <label class="flex flex-col gap-1.5">
            <span class="text-label-lg text-on-surface">Order email <span class="text-error">*</span></span>
            <div class="relative">
              <span class="material-symbols-outlined pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-[16px] text-secondary">mail</span>
              <input v-model="form.email" class="h-9 w-full rounded-lg bg-surface-container-low pl-9 pr-3 text-body-sm text-on-surface placeholder:text-secondary transition-colors focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" maxlength="255" placeholder="orders@supplier.com" required :readonly="isView" type="email" />
            </div>
          </label>

          <label class="flex flex-col gap-1.5">
            <span class="text-label-lg text-on-surface">Physical / dispatch address <span class="text-error">*</span></span>
            <div class="relative">
              <span class="material-symbols-outlined pointer-events-none absolute left-3 top-2.5 text-[16px] text-secondary">location_on</span>
              <input v-model="form.address" class="h-9 w-full rounded-lg bg-surface-container-low pl-9 pr-3 text-body-sm text-on-surface placeholder:text-secondary transition-colors focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" maxlength="1000" placeholder="Street address, suite, city, state, ZIP" required :readonly="isView" type="text" />
            </div>
          </label>

          <div class="rounded-lg bg-surface-container-low p-space-md">
            <div class="flex flex-wrap items-center justify-between gap-space-sm">
              <div>
                <p class="text-label-md font-semibold uppercase tracking-wider text-secondary">Status</p>
                <div class="mt-1.5 flex items-center gap-space-sm">
                  <span class="inline-flex items-center gap-1.5 rounded-full px-2.5 py-0.5 text-label-sm font-semibold" :class="statusClass">
                    <span class="h-1.5 w-1.5 rounded-full" :class="form.isActive ? 'bg-tertiary' : 'bg-secondary'"></span>
                    {{ form.isActive ? 'Active' : 'Inactive' }}
                  </span>
                  <span class="text-body-sm text-secondary">{{ form.isActive ? 'Eligible for automated purchase orders.' : 'Excluded from purchasing until reactivated.' }}</span>
                </div>
              </div>
              <button v-if="isEditing && canEdit" class="flex h-8 items-center gap-1 rounded-lg px-space-sm text-label-md transition-colors disabled:cursor-not-allowed disabled:opacity-50" :class="form.isActive ? 'bg-error-container/40 text-error hover:bg-error-container/60' : 'bg-tertiary-fixed/50 text-tertiary hover:bg-tertiary-fixed'" type="button" :disabled="statusSaving" @click="toggleStatus">
                <span class="material-symbols-outlined text-[16px]" :class="{ 'animate-spin': statusSaving }">{{ statusSaving ? 'progress_activity' : form.isActive ? 'toggle_off' : 'toggle_on' }}</span>
                {{ statusSaving ? 'Updating...' : form.isActive ? 'Deactivate' : 'Activate' }}
              </button>
            </div>
            <p v-if="isCreating" class="mt-2 text-body-sm text-secondary">New suppliers start as active. You can deactivate them later from the supplier list.</p>
          </div>

          <label class="flex flex-col gap-1.5">
            <span class="flex items-center justify-between text-label-lg text-on-surface">
              <span>Procurement terms &amp; dispatch notes</span>
              <span class="text-label-sm text-secondary">{{ form.notes.length }}/1000</span>
            </span>
            <textarea v-model="form.notes" class="w-full resize-none rounded-lg bg-surface-container-low px-3 py-2.5 text-body-sm text-on-surface placeholder:text-secondary transition-colors focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" maxlength="1000" placeholder="e.g. Net-30 payment terms, weekly dispatch on Tuesdays, express freight account #EX-90412" rows="3" :readonly="isView"></textarea>
          </label>
        </div>
      </div>

      <footer class="flex shrink-0 items-center justify-between gap-space-md border-t border-outline-variant/30 bg-surface-container-low p-space-lg">
        <button class="h-9 rounded-lg bg-surface-container-lowest px-space-lg text-label-lg text-on-surface transition-colors hover:bg-surface-container" type="button" @click="requestClose">{{ isView ? 'Close' : 'Cancel' }}</button>
        <button v-if="!isView && canManage" class="flex h-9 items-center gap-1.5 rounded-lg bg-primary px-space-lg text-label-lg font-medium text-on-primary shadow-sm transition-colors hover:bg-primary-container disabled:cursor-not-allowed disabled:opacity-50" type="submit" :disabled="saving || loading || Boolean(loadError)">
          <span class="material-symbols-outlined text-headline-md" :class="{ 'animate-spin': saving }">{{ saving ? 'progress_activity' : 'check' }}</span>
          {{ saving ? 'Saving...' : isEditing ? 'Save changes' : 'Save supplier' }}
        </button>
      </footer>
    </form>
  </div>
</template>

<script setup>
import { computed, reactive, ref, watch } from 'vue'
import http from '../../api/http.js'
import { toErrorMessage } from '../../api/auth.js'
import { toast } from '../../composables/useToast.js'
import { useCurrentUser } from '../../composables/useCurrentUser.js'
import { PERMISSIONS } from '../../permissions.js'

const props = defineProps({
  open: { type: Boolean, default: false },
  /** create | edit | view */
  mode: { type: String, default: 'create' },
  supplier: { type: Object, default: null },
})

const emit = defineEmits(['close', 'saved'])

const form = reactive({
  name: '',
  phone: '',
  email: '',
  address: '',
  taxNumber: '',
  notes: '',
  isActive: true,
})

const loading = ref(false)
const loadError = ref('')
const saving = ref(false)
const statusSaving = ref(false)
let detailsRequestId = 0

const { hasPermission } = useCurrentUser()
const canCreate = computed(() => hasPermission(PERMISSIONS.SuppliersCreate))
const canEdit = computed(() => hasPermission(PERMISSIONS.SuppliersEdit))
const canManage = computed(() => canCreate.value || canEdit.value)
const supplierId = computed(() => props.supplier?.id ?? props.supplier?.Id ?? null)
const isView = computed(() => props.mode === 'view')
const isEditing = computed(() => props.mode === 'edit')
const isCreating = computed(() => props.mode === 'create')

const headerIcon = computed(() => isView.value ? 'store' : isEditing.value ? 'edit_note' : 'add_business')
const headerTitle = computed(() => isView.value ? 'Supplier details' : isEditing.value ? 'Edit supplier' : 'Add new supplier')
const headerSubtitle = computed(() => {
  if (isView.value) return `Procurement vendor ${supplierCode(supplierId.value)}.`
  if (isEditing.value) return `Updating ${form.name.trim() || 'supplier'}${supplierId.value ? ` (${supplierCode(supplierId.value)})` : ''}.`
  return 'Enter vendor credentials, tax identification, and primary order contacts.'
})
const statusClass = computed(() => form.isActive
  ? 'bg-tertiary-fixed text-on-tertiary-fixed-variant'
  : 'bg-secondary-fixed text-on-secondary-fixed')

function supplierCode(id) {
  if (id === null || id === undefined || id === '') return 'SUP-—'
  return `SUP-${String(id).padStart(3, '0')}`
}

function valueFrom(record, keys, fallback = '') {
  if (!record || typeof record !== 'object') return fallback
  for (const key of keys) {
    const value = record[key]
    if (value !== null && value !== undefined) return value
  }
  return fallback
}

function toBoolean(value, fallback = true) {
  if (value === null || value === undefined || value === '') return fallback
  if (typeof value === 'boolean') return value
  return !['false', '0', 'inactive', 'deactivated'].includes(String(value).toLowerCase())
}

function resetForm() {
  form.name = ''
  form.phone = ''
  form.email = ''
  form.address = ''
  form.taxNumber = ''
  form.notes = ''
  form.isActive = true
  loadError.value = ''
}

function populate(record) {
  if (!record || typeof record !== 'object' || Array.isArray(record)) return
  form.name = String(valueFrom(record, ['name', 'Name'], ''))
  form.phone = String(valueFrom(record, ['phone', 'Phone'], ''))
  form.email = String(valueFrom(record, ['email', 'Email'], ''))
  form.address = String(valueFrom(record, ['address', 'Address'], ''))
  form.taxNumber = String(valueFrom(record, ['taxNumber', 'TaxNumber'], ''))
  form.notes = String(valueFrom(record, ['notes', 'Notes'], '') ?? '')
  form.isActive = toBoolean(valueFrom(record, ['isActive', 'IsActive'], true))
}

async function initialize() {
  const requestId = ++detailsRequestId
  resetForm()
  loading.value = false

  if (props.supplier) populate(props.supplier)
  if (isCreating.value) return

  if (supplierId.value === null || supplierId.value === undefined || supplierId.value === '') {
    loadError.value = 'The supplier ID is missing.'
    return
  }

  loading.value = true
  try {
    const response = await http.get(`/suppliers/${encodeURIComponent(supplierId.value)}`)
    if (requestId !== detailsRequestId) return
    const record = response.data?.data ?? response.data?.Data ?? response.data
    if (!record || typeof record !== 'object' || Array.isArray(record)) {
      throw new Error('The supplier response was not a details record.')
    }
    populate(record)
  } catch (error) {
    if (requestId !== detailsRequestId) return
    loadError.value = toErrorMessage(error, 'Unable to load supplier details.')
    toast.error(loadError.value, { title: 'Supplier details unavailable' })
  } finally {
    if (requestId === detailsRequestId) loading.value = false
  }
}

watch(() => props.open, (open) => {
  if (open) initialize()
}, { immediate: true })

watch(supplierId, () => {
  if (props.open) initialize()
})

function requestClose() {
  if (saving.value || statusSaving.value) return
  emit('close')
}

function validate() {
  const name = form.name.trim()
  const phone = form.phone.trim()
  const email = form.email.trim()
  const address = form.address.trim()
  const taxNumber = form.taxNumber.trim()

  if (!name) return 'Supplier name is required.'
  if (name.length > 255) return 'Supplier name must be at most 255 characters.'
  if (!taxNumber) return 'Tax number is required.'
  if (taxNumber.length > 255) return 'Tax number must be at most 255 characters.'
  if (!phone) return 'Phone number is required.'
  if (phone.length > 255) return 'Phone number must be at most 255 characters.'
  if (!email) return 'Order email is required.'
  if (!/^[^\s@]+@[^\s@]+$/.test(email)) return 'Enter a valid email address.'
  if (email.length > 255) return 'Email must be at most 255 characters.'
  if (!address) return 'Address is required.'
  if (address.length > 1000) return 'Address must be at most 1000 characters.'
  if (form.notes.trim().length > 1000) return 'Notes must be at most 1000 characters.'
  return ''
}

async function saveSupplier() {
  if (!(isCreating.value ? canCreate.value : canEdit.value) || saving.value || loading.value || isView.value) return
  const problem = validate()
  if (problem) {
    toast.error(problem)
    return
  }

  const payload = {
    Name: form.name.trim(),
    Phone: form.phone.trim(),
    Email: form.email.trim(),
    Address: form.address.trim(),
    TaxNumber: form.taxNumber.trim(),
    Notes: form.notes.trim() || null,
  }

  saving.value = true
  try {
    if (isCreating.value) {
      await http.post('/suppliers', payload)
      toast.success('Supplier created successfully.')
    } else {
      await http.put(`/suppliers/${encodeURIComponent(supplierId.value)}`, payload)
      toast.success('Supplier updated successfully.')
    }
    emit('saved', { created: isCreating.value, id: supplierId.value })
    emit('close')
  } catch (error) {
    toast.error(toErrorMessage(error, isCreating.value ? 'Unable to create supplier.' : 'Unable to update supplier.'))
  } finally {
    saving.value = false
  }
}

async function toggleStatus() {
  if (!canEdit.value || statusSaving.value || saving.value || !isEditing.value) return
  const id = supplierId.value
  if (id === null || id === undefined || id === '') return

  const activating = !form.isActive
  statusSaving.value = true
  try {
    const response = await http.patch(`/suppliers/${encodeURIComponent(id)}/${activating ? 'activate' : 'deactivate'}`)
    form.isActive = activating
    const message = response.data?.message ?? response.data?.Message ?? ''
    toast.success(message || `Supplier ${activating ? 'activated' : 'deactivated'}.`)
    emit('saved', { created: false, id, statusChanged: true })
  } catch (error) {
    toast.error(toErrorMessage(error, activating ? 'Unable to activate supplier.' : 'Unable to deactivate supplier.'))
  } finally {
    statusSaving.value = false
  }
}
</script>
