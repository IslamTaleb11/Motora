<template>
  <div v-if="open && canSave" class="fixed inset-0 z-60 flex justify-end" role="dialog" aria-modal="true" aria-labelledby="vehicle-drawer-title">
    <button class="absolute inset-0 bg-inverse-surface/30 backdrop-blur-sm" aria-label="Close drawer" type="button" @click="$emit('close')"></button>
    <form class="relative z-10 flex h-full w-full max-w-lg flex-col bg-surface-container-lowest shadow-2xl" @submit.prevent="saveVehicle">
      <div class="flex items-start justify-between gap-4 bg-surface-container-low p-space-xl">
        <div>
          <div class="mb-1 flex items-center gap-2">
            <span class="material-symbols-outlined text-headline-md text-primary">directions_car</span>
            <h2 id="vehicle-drawer-title" class="text-headline-lg font-semibold tracking-tight text-on-surface">{{ isCreating ? 'Add Vehicle' : 'Edit Vehicle' }}</h2>
          </div>
          <p class="text-body-sm text-secondary">Enter vehicle details and assign an owner to register it in your fleet.</p>
        </div>
        <button class="flex h-8 w-8 items-center justify-center rounded-lg bg-surface-container-lowest text-secondary hover:bg-surface-container" type="button" aria-label="Close drawer" @click="$emit('close')"><span class="material-symbols-outlined text-headline-md">close</span></button>
      </div>
      <div class="flex-1 space-y-space-lg overflow-y-auto p-space-xl">
        <div v-if="vehicleDetailsError" class="flex items-center justify-between gap-space-sm rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
          <span>{{ vehicleDetailsError }}</span>
          <button class="shrink-0 rounded bg-surface-container-lowest px-space-sm py-1 text-label-md text-on-surface" type="button" @click="initializeForm">Retry vehicle details</button>
        </div>
        <p v-else-if="vehicleDetailsLoading" class="flex items-center gap-space-sm text-body-sm text-secondary" role="status"><span class="material-symbols-outlined animate-spin text-headline-md text-primary">progress_activity</span>Loading vehicle details...</p>
        <fieldset class="space-y-space-md">
          <legend class="mb-3 text-label-md uppercase tracking-wider text-secondary">Vehicle Identity</legend>
          <div v-if="vehicleOptionsError" class="flex items-center justify-between gap-space-sm rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container">
            <span>{{ vehicleOptionsError }}</span>
            <button class="shrink-0 rounded bg-surface-container-lowest px-space-sm py-1 text-label-md text-on-surface" type="button" @click="loadVehicleOptions">Retry</button>
          </div>
          <p v-else-if="vehicleOptionsLoading" class="flex items-center gap-space-sm text-body-sm text-secondary" role="status"><span class="material-symbols-outlined animate-spin text-headline-md text-primary">progress_activity</span>Loading vehicle options...</p>
          <div class="grid grid-cols-2 gap-space-md">
            <label class="text-label-sm font-semibold text-on-surface">Company / make <span class="text-error">*</span><select v-model="vehicleForm.companyId" required class="mt-1.5 h-9 w-full rounded-lg bg-surface-container-low px-3 text-body-sm font-normal focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" :disabled="vehicleOptionsLoading || !vehicleCompanies.length" @change="vehicleForm.modelId = ''"><option disabled value="">Select a company</option><option v-for="company in vehicleCompanies" :key="optionId(company, 'company')" :value="String(optionId(company, 'company'))">{{ optionName(company, 'company') }}</option></select></label>
            <label class="text-label-sm font-semibold text-on-surface">Model <span class="text-error">*</span><select v-model="vehicleForm.modelId" required class="mt-1.5 h-9 w-full rounded-lg bg-surface-container-low px-3 text-body-sm font-normal focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" :disabled="vehicleOptionsLoading || !vehicleForm.companyId || !availableVehicleModels.length"><option disabled value="">Select a model</option><option v-for="model in availableVehicleModels" :key="optionId(model, 'model')" :value="String(optionId(model, 'model'))">{{ optionName(model, 'model') }}</option></select></label>
            <label class="text-label-sm font-semibold text-on-surface">Plate number <span class="text-error">*</span><input v-model.trim="vehicleForm.plate" required maxlength="50" class="mt-1.5 h-9 w-full rounded-lg bg-surface-container-low px-3 text-body-sm font-normal focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" placeholder="e.g. MTR-0120" type="text" /></label>
            <label class="text-label-sm font-semibold text-on-surface">Year <span class="text-error">*</span><input v-model.number="vehicleForm.year" required min="1900" max="2100" class="mt-1.5 h-9 w-full rounded-lg bg-surface-container-low px-3 text-body-sm font-normal focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" type="number" /></label>
          </div>
        </fieldset>
        <fieldset class="space-y-space-md">
          <legend class="mb-3 text-label-md uppercase tracking-wider text-secondary">Vehicle Specifications</legend>
          <div class="grid grid-cols-2 gap-space-md">
            <label class="text-label-sm font-semibold text-on-surface">Vehicle type <span class="text-error">*</span><input :value="selectedVehicleTypeName || vehicleForm.type || ''" disabled class="mt-1.5 h-9 w-full rounded-lg bg-surface-container px-3 text-body-sm font-normal text-secondary disabled:cursor-not-allowed" placeholder="Select a model first" type="text" /></label>
            <fieldset class="col-span-2">
              <legend class="mb-1.5 text-label-sm font-semibold text-on-surface">Fuel types <span class="text-error">*</span></legend>
              <div class="grid grid-cols-2 gap-space-sm sm:grid-cols-3">
                <label v-for="fuel in fuelTypes" :key="optionId(fuel, 'fuel')" class="flex cursor-pointer items-center gap-space-sm rounded-lg bg-surface-container-low px-space-md py-space-sm text-body-sm text-on-surface hover:bg-surface-container" :class="{ 'ring-1 ring-primary': vehicleForm.fuelTypeIds.includes(String(optionId(fuel, 'fuel'))) }">
                  <input v-model="vehicleForm.fuelTypeIds" :value="String(optionId(fuel, 'fuel'))" class="text-primary focus:ring-0" type="checkbox" :disabled="vehicleOptionsLoading" />
                  <span>{{ optionName(fuel, 'fuel') }}</span>
                </label>
              </div>
              <p class="mt-1 text-label-sm text-secondary">Select all fuel types supported by this vehicle.</p>
            </fieldset>
          </div>
          <label class="block text-label-sm font-semibold text-on-surface">Mileage ({{ distanceUnit }}) <span class="text-error">*</span><input v-model.number="vehicleForm.mileage" required min="0" max="2147483647" step="1" class="mt-1.5 h-9 w-full rounded-lg bg-surface-container-low px-3 text-body-sm font-normal focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" placeholder="e.g. 58492" type="number" /></label>
        </fieldset>
        <fieldset class="space-y-space-md">
          <legend class="mb-3 text-label-md uppercase tracking-wider text-secondary">Customer &amp; Service</legend>
          <p v-if="vehicleOwnersLoading" class="flex items-center gap-space-sm text-body-sm text-secondary" role="status"><span class="material-symbols-outlined animate-spin text-headline-md text-primary">progress_activity</span>Loading vehicle owners...</p>
          <div v-else-if="vehicleOwnersError" class="flex items-center justify-between gap-space-sm rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container">
            <span>{{ vehicleOwnersError }}</span>
            <button class="shrink-0 rounded bg-surface-container-lowest px-space-sm py-1 text-label-md text-on-surface" type="button" @click="loadVehicleOwners">Retry</button>
          </div>
          <CustomerPicker v-if="canViewCustomers && !vehicleOwnersLoading && !vehicleOwnersError" :model-value="selectedCustomers" @update:model-value="selectedCustomers = $event" />
        </fieldset>
      </div>
      <div class="flex shrink-0 items-center justify-between gap-space-md bg-surface-container-low p-space-lg">
        <button class="h-9 rounded-lg bg-surface-container-lowest px-space-lg text-label-lg text-on-surface hover:bg-surface-container" type="button" @click="$emit('close')">Cancel</button>
        <button class="flex h-9 items-center gap-1.5 rounded-lg bg-primary px-space-xl text-label-lg font-medium text-on-primary shadow-sm hover:bg-primary-container disabled:cursor-not-allowed disabled:opacity-50" type="submit" :disabled="!canSave || vehicleSaving || vehicleDetailsLoading || Boolean(vehicleDetailsError) || vehicleOptionsLoading || Boolean(vehicleOptionsError) || (!isCreating && (vehicleOwnersLoading || Boolean(vehicleOwnersError))) || !vehicleCompanies.length || !vehicleModels.length || !vehicleTypes.length || !fuelTypes.length"><span class="material-symbols-outlined text-headline-md" :class="{ 'animate-spin': vehicleSaving }">{{ vehicleSaving ? 'progress_activity' : 'check' }}</span>{{ vehicleSaving ? 'Saving...' : isCreating ? 'Create Vehicle' : 'Save Changes' }}</button>
      </div>
    </form>
  </div>
</template>

<script setup>
import { computed, onBeforeUnmount, onMounted, reactive, ref, watch } from 'vue'
import http from '../../api/http.js'
import { toErrorMessage } from '../../api/auth.js'
import { toast } from '../../composables/useToast.js'
import { useCurrentUser } from '../../composables/useCurrentUser.js'
import { PERMISSIONS } from '../../permissions.js'
import CustomerPicker from '../customers/CustomerPicker.vue'
import { useGeneralSettingsStore } from '../../stores/generalSettings.js'
import { currentYearInTimeZone } from '../../utils/dateTime.js'

const generalSettings = useGeneralSettingsStore()
const distanceUnit = computed(() => generalSettings.distanceUnit)
const { hasPermission } = useCurrentUser()
const canCreateVehicles = computed(() => hasPermission(PERMISSIONS.CustomerVehiclesCreate))
const canManageVehicles = computed(() => hasPermission(PERMISSIONS.VehiclesEdit))
const canViewCustomers = computed(() => hasPermission(PERMISSIONS.CustomersView))

const props = defineProps({
  open: { type: Boolean, default: false },
  isCreating: { type: Boolean, default: false },
  vehicle: { type: Object, default: null },
  vehicleId: { type: [String, Number], default: null },
  vehicles: { type: Array, default: () => [] },
  loadOptionsOnMount: { type: Boolean, default: false },
})

const emit = defineEmits(['close', 'saved', 'options-loaded'])
const canSave = computed(() => (props.isCreating ? canCreateVehicles.value : canManageVehicles.value))
const vehicleForm = reactive({
  companyId: '',
  modelId: '',
  plate: '',
  year: currentYearInTimeZone(),
  type: '',
  fuelTypeIds: [],
  mileage: 0,
  active: true,
})
const selectedCustomers = ref([])
const vehicleCompanies = ref([])
const vehicleModels = ref([])
const vehicleTypes = ref([])
const fuelTypes = ref([])
const vehicleOptionsLoading = ref(false)
const vehicleOptionsError = ref('')
const vehicleOwnersLoading = ref(false)
const vehicleOwnersError = ref('')
const vehicleDetailsLoading = ref(false)
const vehicleDetailsError = ref('')
const vehicleDetails = ref(null)
const vehicleSaving = ref(false)
let initializationId = 0
let optionsRequestId = 0
let ownersRequestId = 0
let detailsRequestId = 0
let optionsPromise = null

const availableVehicleModels = computed(() => vehicleModels.value.filter((model) => (
  String(optionParentCompanyId(model)) === String(vehicleForm.companyId)
)))
const selectedVehicleModel = computed(() => availableVehicleModels.value.find((model) => (
  String(optionId(model, 'model')) === String(vehicleForm.modelId)
)) ?? null)
const selectedVehicleType = computed(() => {
  if (!selectedVehicleModel.value) return null
  const typeId = optionId(selectedVehicleModel.value, 'type')
  return vehicleTypes.value.find((type) => String(optionId(type, 'type')) === String(typeId)) ?? null
})
const selectedVehicleTypeName = computed(() => (
  selectedVehicleType.value
    ? optionName(selectedVehicleType.value, 'type')
    : selectedVehicleModel.value
      ? optionName(selectedVehicleModel.value, 'type')
      : ''
))

watch(() => [props.open, props.isCreating, props.vehicle, props.vehicleId], () => {
  if (props.open) initializeForm()
}, { immediate: true })

onMounted(() => {
  if (props.loadOptionsOnMount) loadVehicleOptions()
})

onBeforeUnmount(() => {
  initializationId += 1
  optionsRequestId += 1
  ownersRequestId += 1
  detailsRequestId += 1
})

function valueFrom(record, keys, fallback = '') {
  if (!record || typeof record !== 'object') return fallback
  for (const key of keys) {
    const value = record[key]
    if (value !== null && value !== undefined && value !== '') return value
  }
  const normalizedKeys = new Set(keys.map((key) => key.toLowerCase().replace(/[^a-z0-9]/g, '')))
  for (const [key, value] of Object.entries(record)) {
    if (normalizedKeys.has(key.toLowerCase().replace(/[^a-z0-9]/g, '')) && value !== null && value !== undefined && value !== '') {
      return value
    }
  }
  return fallback
}

function optionId(record, kind) {
  const keys = kind === 'company'
    ? ['companyId', 'CompanyId', 'companyID', 'CompanyID', 'vehicleCompanyId', 'VehicleCompanyId', 'vehicleCompanyID', 'VehicleCompanyID', 'id', 'Id']
    : kind === 'model'
      ? ['modelId', 'ModelId', 'modelID', 'ModelID', 'vehicleModelId', 'VehicleModelId', 'vehicleModelID', 'VehicleModelID', 'id', 'Id']
      : kind === 'type'
        ? ['vehicleTypeId', 'VehicleTypeId', 'vehicleTypeID', 'VehicleTypeID', 'typeId', 'TypeId', 'typeID', 'TypeID', 'id', 'Id']
        : ['fuelTypeId', 'FuelTypeId', 'fuelTypeID', 'FuelTypeID', 'vehicleFuelTypeId', 'VehicleFuelTypeId', 'fuelId', 'FuelId', 'fuelID', 'FuelID', 'id', 'Id']
  return valueFrom(record, keys, '')
}

function optionName(record, kind) {
  const keys = kind === 'company'
    ? ['companyName', 'CompanyName', 'vehicleCompanyName', 'VehicleCompanyName', 'name', 'Name']
    : kind === 'model'
      ? ['modelName', 'ModelName', 'vehicleModelName', 'VehicleModelName', 'name', 'Name']
      : kind === 'type'
        ? ['name', 'Name', 'typeName', 'TypeName', 'vehicleTypeName', 'VehicleTypeName']
        : ['fuelTypeName', 'FuelTypeName', 'fuelName', 'FuelName', 'fuel', 'Fuel', 'name', 'Name', 'typeName', 'TypeName']
  const value = valueFrom(record, keys, '')
  if (value && typeof value === 'object') {
    return String(valueFrom(value, ['name', 'Name', 'companyName', 'CompanyName', 'modelName', 'ModelName', 'typeName', 'TypeName', 'vehicleTypeName', 'VehicleTypeName'], ''))
  }
  return String(value)
}

function optionParentCompanyId(record) {
  const direct = valueFrom(record, ['companyId', 'vehicleCompanyId', 'makeId'], '')
  if (direct !== '') return direct
  const company = valueFrom(record, ['company', 'vehicleCompany', 'make'], null)
  return valueFrom(company, ['companyId', 'vehicleCompanyId', 'id'], '')
}

function findOptionId(options, value, kind) {
  if (value === null || value === undefined || value === '') return ''
  const matchedById = options.find((option) => String(optionId(option, kind)) === String(value))
  if (matchedById) return String(optionId(matchedById, kind))
  const normalizedValue = String(value).trim().toLowerCase()
  const matchedByName = options.find((option) => String(optionName(option, kind)).trim().toLowerCase() === normalizedValue)
  return matchedByName ? String(optionId(matchedByName, kind)) : ''
}

function firstOptionId(options, values, kind) {
  for (const value of values) {
    const id = findOptionId(options, value, kind)
    if (id) return id
  }
  return ''
}

function responsePayload(data) {
  return data?.Data ?? data?.data ?? data
}

function responseVehicle(data) {
  let payload = responsePayload(data)
  const containers = ['Data', 'data', 'vehicle', 'Vehicle', 'record', 'Record', 'result', 'Result', 'item', 'Item', 'details', 'Details', 'vehicleDetails', 'VehicleDetails']
  for (let depth = 0; depth < 4 && payload && typeof payload === 'object' && !Array.isArray(payload); depth += 1) {
    const nestedKey = containers.find((key) => payload[key] && typeof payload[key] === 'object' && !Array.isArray(payload[key]))
    if (!nestedKey) break
    payload = payload[nestedKey]
  }
  return payload
}

function responseRecords(data, keys) {
  let payload = responsePayload(data)
  for (let depth = 0; depth < 4 && payload; depth += 1) {
    if (Array.isArray(payload)) return payload
    if (typeof payload !== 'object') break
    for (const key of keys) {
      const recordSet = payload[key] ?? payload[key[0].toUpperCase() + key.slice(1)]
      if (Array.isArray(recordSet)) return recordSet
    }
    const nestedKey = ['Data', 'data', 'result', 'Result', 'value', 'Value', 'item', 'Item'].find((key) => (
      payload[key] && typeof payload[key] === 'object'
    ))
    if (!nestedKey) break
    payload = payload[nestedKey]
  }
  return []
}

function valuesByKeys(record, keys) {
  const acceptedKeys = new Set(keys)
  const values = []

  function visit(value) {
    if (!value || typeof value !== 'object') return
    if (Array.isArray(value)) {
      value.forEach(visit)
      return
    }
    for (const [key, nested] of Object.entries(value)) {
      if (acceptedKeys.has(key) && nested !== null && nested !== undefined && nested !== '') values.push(nested)
      visit(nested)
    }
  }

  visit(record)
  return values
}

function normalizeCustomer(record) {
  const firstName = valueFrom(record, ['firstName', 'FirstName'])
  const lastName = valueFrom(record, ['lastName', 'LastName'])
  const rawId = valueFrom(record, ['ownerId', 'OwnerId', 'customerId', 'CustomerId', 'id', 'Id'], null)
  return {
    ...record,
    id: rawId === null || rawId === '' ? null : Number(rawId),
    name: valueFrom(record, ['fullName', 'FullName', 'customerName', 'CustomerName', 'name', 'Name'], `${firstName} ${lastName}`.trim()),
    code: valueFrom(record, ['customerCode', 'CustomerCode', 'code', 'Code']),
    phone: valueFrom(record, ['phone', 'Phone', 'phoneNumber', 'PhoneNumber'], '—'),
    email: valueFrom(record, ['email', 'Email']),
    vehicles: Number(valueFrom(record, ['vehicles', 'Vehicles', 'vehicleCount', 'VehicleCount', 'vehiclesCount', 'VehiclesCount'], 0)) || 0,
    active: Boolean(valueFrom(record, ['active', 'Active', 'isActive', 'IsActive'], true)),
  }
}

function normalizeFuelIds(record) {
  function matchSource(source) {
    if (source === null || source === undefined || source === '') return []
    const entries = (Array.isArray(source) ? source.flat(Infinity) : [source])
      .flatMap((entry) => typeof entry === 'string' && entry.includes(',')
        ? entry.split(',').map((value) => value.trim()).filter(Boolean)
        : [entry])
    return [...new Set(entries.flatMap((entry) => {
      if (entry && typeof entry === 'object') {
        const id = valueFrom(entry, ['fuelTypeId', 'FuelTypeId', 'fuelTypeID', 'FuelTypeID', 'vehicleFuelTypeId', 'VehicleFuelTypeId', 'vehicleFuelTypeID', 'VehicleFuelTypeID', 'fuelId', 'FuelId', 'fuelID', 'FuelID', 'id', 'Id'], null)
        const name = valueFrom(entry, ['fuelTypeName', 'FuelTypeName', 'fuelName', 'FuelName', 'fuel', 'Fuel', 'name', 'Name'], null)
        const matchedId = id === null ? '' : findOptionId(fuelTypes.value, id, 'fuel')
        return matchedId ? [matchedId] : name ? [findOptionId(fuelTypes.value, name, 'fuel')].filter(Boolean) : []
      }
      const matchedId = findOptionId(fuelTypes.value, entry, 'fuel')
      return matchedId ? [matchedId] : []
    }))]
  }

  const sourceGroups = [
    ['fuelTypeIds', 'FuelTypeIds'],
    ['fuelTypeId', 'FuelTypeId', 'fuelTypeID', 'FuelTypeID', 'vehicleFuelTypeId', 'VehicleFuelTypeId', 'vehicleFuelTypeID', 'VehicleFuelTypeID', 'fuelId', 'FuelId', 'fuelID', 'FuelID'],
    ['fuelTypes', 'FuelTypes', 'fuels', 'Fuels'],
    ['fuelTypeNames', 'FuelTypeNames'],
    ['fuelType', 'FuelType', 'fuel', 'Fuel', 'fuelName', 'FuelName'],
  ]
  for (const keys of sourceGroups) {
    const source = valuesByKeys(record, keys)
    const matched = matchSource(source)
    if (matched.length) return matched
  }
  return []
}

function populateFormFromVehicle(vehicle) {
  const company = valueFrom(vehicle, ['company', 'Company', 'vehicleCompany', 'VehicleCompany'], null)
  const model = valueFrom(vehicle, ['model', 'Model', 'vehicleModel', 'VehicleModel'], null)
  const companyId = valueFrom(vehicle, ['companyId', 'vehicleCompanyId', 'makeId'], valueFrom(company, ['companyId', 'vehicleCompanyId', 'id'], ''))
  const modelId = valueFrom(vehicle, ['modelId', 'vehicleModelId'], valueFrom(model, ['modelId', 'vehicleModelId', 'id'], ''))
  const modelCompanyRecord = valueFrom(model, ['company', 'vehicleCompany', 'make'], null)
  const modelCompany = String(valueFrom(vehicle, ['modelCompany'], '')).split(/\s+-\s+/)
  const make = valueFrom(vehicle, ['companyName', 'vehicleCompanyName', 'manufacturer', 'make', 'brand'], valueFrom(company, ['companyName', 'name'], valueFrom(modelCompanyRecord, ['companyName', 'name'], modelCompany[0] ?? '')))
  const modelName = valueFrom(
    vehicle,
    ['modelName', 'vehicleModelName'],
    typeof model === 'string' ? model : valueFrom(model, ['modelName', 'name'], modelCompany.slice(1).join(' - ')),
  )
  const normalizedMake = typeof make === 'object' ? optionName(make, 'company') : make
  const normalizedModelName = String(typeof modelName === 'object'
    ? optionName(modelName, 'model')
    : modelName).trim()
  let resolvedCompanyId = firstOptionId(vehicleCompanies.value, [companyId, normalizedMake], 'company')
  const matchingModelById = modelId
    ? vehicleModels.value.find((entry) => String(optionId(entry, 'model')) === String(modelId))
    : null
  const matchingModelByName = normalizedModelName
    ? vehicleModels.value.find((entry) => (
        optionName(entry, 'model').trim().toLowerCase() === normalizedModelName.toLowerCase()
        && (!resolvedCompanyId || !optionParentCompanyId(entry) || String(optionParentCompanyId(entry)) === String(resolvedCompanyId))
      ))
    : null
  let matchingModel = matchingModelById || matchingModelByName
  if (!matchingModel && modelId && normalizedModelName) {
    matchingModel = {
      ...(model && typeof model === 'object' ? model : {}),
      modelId,
      modelName: normalizedModelName,
      companyId: valueFrom(model, ['companyId', 'vehicleCompanyId'], companyId),
    }
    vehicleModels.value = [...vehicleModels.value, matchingModel]
  }
  const modelCompanyId = matchingModel ? optionParentCompanyId(matchingModel) : ''
  if (modelCompanyId) resolvedCompanyId = String(modelCompanyId)
  const endpointCompanyId = companyId || valueFrom(modelCompanyRecord, ['companyId', 'vehicleCompanyId', 'id'], '')
  if (!resolvedCompanyId && endpointCompanyId) resolvedCompanyId = String(endpointCompanyId)
  if (resolvedCompanyId && normalizedMake && !vehicleCompanies.value.some((entry) => String(optionId(entry, 'company')) === String(resolvedCompanyId))) {
    const companyRecord = company && typeof company === 'object' ? company : modelCompanyRecord && typeof modelCompanyRecord === 'object' ? modelCompanyRecord : null
    vehicleCompanies.value = [...vehicleCompanies.value, {
      ...(companyRecord ?? {}),
      companyId: resolvedCompanyId,
      companyName: String(normalizedMake),
    }]
  }
  if (!resolvedCompanyId && normalizedMake) {
    const matchingCompany = vehicleCompanies.value.find((entry) => (
      optionName(entry, 'company').trim().toLowerCase() === String(normalizedMake).trim().toLowerCase()
    ))
    if (matchingCompany) {
      resolvedCompanyId = String(optionId(matchingCompany, 'company'))
    }
  }
  vehicleForm.companyId = resolvedCompanyId
  vehicleForm.modelId = matchingModel ? String(optionId(matchingModel, 'model')) : ''
  vehicleForm.plate = valueFrom(vehicle, ['plateNumber', 'PlateNumber', 'registrationNumber', 'RegistrationNumber', 'licensePlate', 'LicensePlate', 'plate'], '')
  vehicleForm.year = Number(valueFrom(vehicle, ['year', 'Year'], currentYearInTimeZone()))
  vehicleForm.mileage = Number(valueFrom(vehicle, ['mileage', 'Mileage', 'odometer', 'Odometer', 'currentMileage', 'CurrentMileage', 'odometerReading', 'OdometerReading'], 0))
  vehicleForm.fuelTypeIds = normalizeFuelIds(vehicle)
  const activeValue = valueFrom(vehicle, ['isActive', 'IsActive', 'active', 'Active'], true)
  vehicleForm.active = typeof activeValue === 'boolean'
    ? activeValue
    : !['false', '0', 'inactive', 'deactivated'].includes(String(activeValue).toLowerCase())
  const selectedModel = vehicleModels.value.find((entry) => String(optionId(entry, 'model')) === String(vehicleForm.modelId))
  const vehicleTypeId = valueFrom(vehicle, ['vehicleTypeId', 'VehicleTypeId', 'vehicleTypeID', 'VehicleTypeID', 'typeId', 'TypeId', 'typeID', 'TypeID'], '')
  const vehicleTypeName = valueFrom(vehicle, ['vehicleTypeName', 'VehicleTypeName', 'typeName', 'TypeName'], valueFrom(valueFrom(vehicle, ['vehicleType', 'VehicleType', 'type', 'Type'], null), ['name', 'Name', 'typeName', 'TypeName', 'vehicleTypeName', 'VehicleTypeName'], ''))
  const modelTypeId = selectedModel ? optionId(selectedModel, 'type') : ''
  const typeId = vehicleTypeId || modelTypeId
  const selectedType = vehicleTypes.value.find((entry) => String(optionId(entry, 'type')) === String(typeId))
  vehicleForm.type = selectedType
    ? optionName(selectedType, 'type')
    : selectedModel
      ? optionName(selectedModel, 'type')
      : String(vehicleTypeName || '')
}

async function initializeForm() {
  if (!canSave.value) return
  const currentInitializationId = ++initializationId
  ownersRequestId += 1
  detailsRequestId += 1
  selectedCustomers.value = []
  vehicleForm.companyId = ''
  vehicleForm.modelId = ''
  vehicleForm.plate = ''
  vehicleForm.year = currentYearInTimeZone()
  vehicleForm.type = ''
  vehicleForm.fuelTypeIds = []
  vehicleForm.mileage = 0
  vehicleForm.active = true
  vehicleOwnersError.value = ''
  vehicleDetailsError.value = ''
  vehicleDetails.value = null
  if (props.isCreating) {
    if (!vehicleCompanies.value.length) await loadVehicleOptions()
    return
  }
  const id = props.vehicleId ?? valueFrom(props.vehicle, ['id', 'Id', 'vehicleId', 'VehicleId'], '')
  if (!id) {
    vehicleDetailsError.value = 'The vehicle ID is missing.'
    return
  }
  const tasks = []
  if (!vehicleCompanies.value.length) tasks.push(loadVehicleOptions())
  tasks.push(loadVehicleOwners())
  tasks.push(loadVehicleDetails(id))
  await Promise.all(tasks)
  if (currentInitializationId !== initializationId || vehicleOptionsError.value || vehicleDetailsError.value) return
  populateFormFromVehicle(vehicleDetails.value)
}

async function loadVehicleOptions() {
  if (optionsPromise) return optionsPromise
  const requestId = ++optionsRequestId
  vehicleOptionsLoading.value = true
  vehicleOptionsError.value = ''
  optionsPromise = (async () => {
    try {
      const [lookupsResponse, fuelResponse, typesResponse] = await Promise.all([
        http.get('/vehicles/lookups'),
        http.get('/vehicles/fuel-types'),
        http.get('/vehicles/types'),
      ])
      const lookups = responsePayload(lookupsResponse.data)
      const companies = responseRecords(lookups, ['companies', 'vehicleCompanies'])
      const models = responseRecords(lookups, ['models', 'vehicleModels'])
      const fuels = responseRecords(fuelResponse.data, ['fuelTypes', 'items'])
      const types = responseRecords(typesResponse.data, ['vehicleTypes', 'types', 'items'])
      if (!companies.length || !models.length || !fuels.length || !types.length) {
        throw new Error('Vehicle company, model, type, or fuel options were missing from the server response.')
      }
      if (requestId === optionsRequestId) {
        vehicleCompanies.value = companies
        vehicleModels.value = models
        fuelTypes.value = fuels
        vehicleTypes.value = types
        emit('options-loaded', { companies, models, fuels, types })
      }
    } catch (error) {
      if (requestId === optionsRequestId) {
        vehicleOptionsError.value = toErrorMessage(error, 'Unable to load vehicle options.')
        toast.error(vehicleOptionsError.value, { title: 'Vehicle options unavailable' })
      }
    } finally {
      if (requestId === optionsRequestId) vehicleOptionsLoading.value = false
      optionsPromise = null
    }
  })()
  return optionsPromise
}

async function loadVehicleOwners() {
  const requestId = ++ownersRequestId
  const id = props.vehicleId ?? valueFrom(props.vehicle, ['id', 'Id', 'vehicleId', 'VehicleId'], '')
  vehicleOwnersLoading.value = true
  vehicleOwnersError.value = ''
  try {
    if (!id) throw new Error('The vehicle ID is missing.')
    const response = await http.get(`/vehicles/${encodeURIComponent(id)}/owners`)
    const owners = responseRecords(response.data, ['owners', 'customers', 'items', 'results'])
    const normalized = owners.map(normalizeCustomer).filter((customer) => customer.id !== null && customer.name)
    if (requestId === ownersRequestId) selectedCustomers.value = normalized
  } catch (error) {
    if (requestId === ownersRequestId) {
      vehicleOwnersError.value = toErrorMessage(error, 'Unable to load vehicle owners.')
      toast.error(vehicleOwnersError.value, { title: 'Unable to load vehicle owners', duration: 7000 })
    }
  } finally {
    if (requestId === ownersRequestId) vehicleOwnersLoading.value = false
  }
}

async function loadVehicleDetails(id) {
  const requestId = ++detailsRequestId
  vehicleDetailsLoading.value = true
  vehicleDetailsError.value = ''
  try {
    const response = await http.get(`/vehicles/${encodeURIComponent(id)}`)
    const payload = responseVehicle(response.data)
    if (!payload || typeof payload !== 'object' || Array.isArray(payload)) {
      throw new Error('The vehicle response was not a details record.')
    }
    if (requestId === detailsRequestId) vehicleDetails.value = payload
  } catch (error) {
    if (requestId === detailsRequestId) {
      vehicleDetailsError.value = toErrorMessage(error, 'Unable to load vehicle details.')
      toast.error(vehicleDetailsError.value, { title: 'Unable to load vehicle details' })
    }
  } finally {
    if (requestId === detailsRequestId) vehicleDetailsLoading.value = false
  }
}

async function saveVehicle() {
  if (!canSave.value || vehicleSaving.value) return
  const company = vehicleCompanies.value.find((option) => String(optionId(option, 'company')) === String(vehicleForm.companyId))
  const model = vehicleModels.value.find((option) => String(optionId(option, 'model')) === String(vehicleForm.modelId))
  const selectedFuels = fuelTypes.value.filter((option) => vehicleForm.fuelTypeIds.includes(String(optionId(option, 'fuel'))))
  const customerIds = [...new Set(selectedCustomers.value.map((customer) => Number(customer.id)))]
  const companyId = Number(company && optionId(company, 'company'))
  const modelId = Number(model && optionId(model, 'model'))
  const typeId = Number(model && optionId(model, 'type'))
  const fuelTypeIds = selectedFuels.map((fuel) => Number(optionId(fuel, 'fuel')))
  const year = Number(vehicleForm.year)
  const mileage = Number(vehicleForm.mileage)
  const plate = String(vehicleForm.plate ?? '').trim()
  if (
    !company || !model || !selectedFuels.length || !customerIds.length
    || customerIds.some((id) => !Number.isSafeInteger(id) || id < 1 || id > 2147483647)
    || !Number.isSafeInteger(companyId) || companyId < 1 || companyId > 2147483647
    || !Number.isSafeInteger(modelId) || modelId < 1 || modelId > 2147483647
    || !Number.isSafeInteger(typeId) || typeId < 1
    || fuelTypeIds.some((id) => !Number.isSafeInteger(id) || id < 1 || id > 2147483647)
    || !Number.isSafeInteger(year) || year < 1900 || year > 2100
    || !Number.isSafeInteger(mileage) || mileage < 0 || mileage > 2147483647
    || !plate || plate.length > 50
  ) {
    toast.error('Enter valid vehicle details, fuel types, and at least one customer.')
    return
  }
  const duplicate = props.vehicles.some((vehicle) => (
    String(valueFrom(vehicle, ['plate', 'plateNumber', 'PlateNumber'], '')).toLowerCase() === plate.toLowerCase()
    && String(valueFrom(vehicle, ['id', 'Id', 'vehicleId', 'VehicleId'], '')) !== String(props.vehicleId ?? valueFrom(props.vehicle, ['id', 'Id', 'vehicleId', 'VehicleId'], ''))
  ))
  if (duplicate) {
    toast.error('A vehicle with this plate number already exists.')
    return
  }

  const payload = {
    CompanyId: companyId,
    ModelId: modelId,
    PlateNumber: plate,
    Year: year,
    Mileage: mileage,
    FuelTypeIds: fuelTypeIds,
  }
  const vehicleId = props.vehicleId ?? valueFrom(vehicleDetails.value, ['id', 'Id', 'vehicleId', 'VehicleId'], '')
  if (props.isCreating) payload.CustomerIds = customerIds
  else {
    const numericVehicleId = Number(vehicleId)
    if (!Number.isSafeInteger(numericVehicleId) || numericVehicleId < 1) {
      toast.error('Unable to update this vehicle because its ID is invalid.')
      return
    }
    payload.IsActive = Boolean(vehicleForm.active)
    payload.OwnersIds = customerIds
  }

  vehicleSaving.value = true
  try {
    let response
    if (props.isCreating) {
      response = await http.post(`/customers/${encodeURIComponent(customerIds[0])}/vehicles/create-vehicle`, payload)
      toast.success(`${optionName(company, 'company')} - ${optionName(model, 'model')} created for ${customerIds.length} ${customerIds.length === 1 ? 'customer' : 'customers'}.`)
    } else {
      response = await http.put(`/vehicles/${encodeURIComponent(vehicleId)}`, payload)
      toast.success('Vehicle details updated.')
    }
    emit('saved', { isCreating: props.isCreating, vehicleId, response })
  } catch (error) {
    toast.error(toErrorMessage(error, props.isCreating ? 'Unable to create vehicle.' : 'Unable to update vehicle details.'))
  } finally {
    vehicleSaving.value = false
  }
}
</script>
