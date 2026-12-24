<template>
  <section class="mx-auto w-full max-w-[1680px] p-space-md sm:p-space-xl">
    <PageHeader
      title="General Settings"
      description="Configure the workshop timezone, formats, currency, and distance unit used throughout Motora."
      :breadcrumbs="[{ label: 'Administration', to: '/dashboard' }, { label: 'General Settings' }]"
    />

    <p v-if="loadError" class="mb-space-lg flex flex-wrap items-center justify-between gap-space-sm rounded-xl bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
      <span>{{ loadError }}</span>
      <button class="shrink-0 font-semibold underline" type="button" :disabled="loading" @click="loadSettings(true)">Retry</button>
    </p>

    <div v-if="loading" class="flex min-h-64 items-center justify-center gap-space-sm rounded-xl bg-surface-container-lowest text-body-sm text-secondary" role="status">
      <span class="material-symbols-outlined animate-spin text-headline-md text-primary">progress_activity</span>
      Loading general settings...
    </div>

    <form v-else-if="!loadError" class="grid grid-cols-1 gap-space-lg xl:grid-cols-12" @submit.prevent="saveSettings">
      <div class="space-y-space-lg xl:col-span-8">
        <section class="rounded-xl bg-surface-container-lowest p-space-lg shadow-sm sm:p-space-xl">
          <div class="mb-space-xl border-b border-outline-variant/30 pb-space-md">
            <h2 class="text-headline-sm font-semibold text-on-surface">Regional Settings</h2>
            <p class="mt-1 text-body-sm text-on-surface-variant">Choose how workshop dates and times appear across Motora.</p>
          </div>

          <div class="space-y-space-lg">
            <div>
              <label class="mb-1.5 block text-label-lg font-medium text-on-surface" for="settings-timezone">Workshop Time Zone <span class="text-error">*</span></label>
              <div class="relative">
                <span class="material-symbols-outlined pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-[20px] text-secondary">public</span>
                <select
                  id="settings-timezone"
                  v-model="form.timeZoneId"
                  class="h-11 w-full appearance-none rounded-lg border border-outline-variant/40 bg-surface-container-low pl-10 pr-10 text-body-md text-on-surface outline-none transition-colors focus:border-primary/50 focus:bg-surface-container-lowest focus:ring-2 focus:ring-primary/15"
                  required
                  :disabled="!canManage"
                  :aria-invalid="Boolean(fieldErrors.timeZoneId)"
                  :aria-describedby="fieldErrors.timeZoneId ? 'timezone-error' : 'timezone-help'"
                  @change="fieldErrors.timeZoneId = ''"
                >
                  <option v-if="!form.timeZoneId" disabled value="">Select a time zone</option>
                  <option v-for="option in timeZoneOptions" :key="option.id" :value="option.id">{{ option.label }}</option>
                </select>
                <span class="material-symbols-outlined pointer-events-none absolute right-3 top-1/2 -translate-y-1/2 text-[20px] text-secondary">expand_more</span>
              </div>
              <p id="timezone-help" class="mt-1 text-body-sm text-secondary">Choose the time zone used for workshop dates, times, and reports.</p>
              <p v-if="fieldErrors.timeZoneId" id="timezone-error" class="mt-1 text-body-sm text-error">{{ fieldErrors.timeZoneId }}</p>
            </div>

            <div class="grid grid-cols-1 gap-space-lg sm:grid-cols-2">
              <div>
                <label class="mb-1.5 block text-label-lg font-medium text-on-surface" for="settings-date-format">Date Format <span class="text-error">*</span></label>
                <select
                  id="settings-date-format"
                  v-model="form.dateFormat"
                  class="h-11 w-full rounded-lg border border-outline-variant/40 bg-surface-container-low px-3 text-body-md text-on-surface outline-none transition-colors focus:border-primary/50 focus:bg-surface-container-lowest focus:ring-2 focus:ring-primary/15"
                  required
                  :disabled="!canManage"
                  :aria-invalid="Boolean(fieldErrors.dateFormat)"
                  @change="fieldErrors.dateFormat = ''"
                >
                  <option v-for="option in dateFormatOptions" :key="option.value" :value="option.value">{{ option.value }} — {{ option.example }}</option>
                </select>
                <p v-if="fieldErrors.dateFormat" class="mt-1 text-body-sm text-error">{{ fieldErrors.dateFormat }}</p>
              </div>

              <div>
                <label class="mb-1.5 block text-label-lg font-medium text-on-surface" for="settings-time-format">Time Format <span class="text-error">*</span></label>
                <select
                  id="settings-time-format"
                  v-model="form.timeFormat"
                  class="h-11 w-full rounded-lg border border-outline-variant/40 bg-surface-container-low px-3 text-body-md text-on-surface outline-none transition-colors focus:border-primary/50 focus:bg-surface-container-lowest focus:ring-2 focus:ring-primary/15"
                  required
                  :disabled="!canManage"
                  :aria-invalid="Boolean(fieldErrors.timeFormat)"
                  @change="fieldErrors.timeFormat = ''"
                >
                  <option v-for="option in timeFormatOptions" :key="option.value" :value="option.value">{{ option.label }} — {{ option.example }}</option>
                </select>
                <p v-if="fieldErrors.timeFormat" class="mt-1 text-body-sm text-error">{{ fieldErrors.timeFormat }}</p>
              </div>
            </div>
          </div>
        </section>

        <section class="rounded-xl bg-surface-container-lowest p-space-lg shadow-sm sm:p-space-xl">
          <div class="mb-space-xl border-b border-outline-variant/30 pb-space-md">
            <h2 class="text-headline-sm font-semibold text-on-surface">Currency &amp; Units</h2>
            <p class="mt-1 text-body-sm text-on-surface-variant">Choose the currency used for pricing and the unit used for vehicle mileage.</p>
          </div>

          <div class="grid grid-cols-1 gap-space-lg sm:grid-cols-2">
            <div>
              <label class="mb-1.5 block text-label-lg font-medium text-on-surface" for="settings-currency">Currency <span class="text-error">*</span></label>
              <select
                id="settings-currency"
                v-model="form.currencyCode"
                class="h-11 w-full rounded-lg border border-outline-variant/40 bg-surface-container-low px-3 text-body-md text-on-surface outline-none transition-colors focus:border-primary/50 focus:bg-surface-container-lowest focus:ring-2 focus:ring-primary/15"
                required
                :disabled="!canManage"
                :aria-invalid="Boolean(fieldErrors.currencyCode)"
                @change="fieldErrors.currencyCode = ''"
              >
                <option v-for="option in currencyOptions" :key="option.value" :value="option.value">{{ option.label }}</option>
              </select>
              <p v-if="fieldErrors.currencyCode" class="mt-1 text-body-sm text-error">{{ fieldErrors.currencyCode }}</p>
            </div>

            <div>
              <label class="mb-1.5 block text-label-lg font-medium text-on-surface" for="settings-distance-unit">Distance Unit <span class="text-error">*</span></label>
              <select
                id="settings-distance-unit"
                v-model="form.distanceUnit"
                class="h-11 w-full rounded-lg border border-outline-variant/40 bg-surface-container-low px-3 text-body-md text-on-surface outline-none transition-colors focus:border-primary/50 focus:bg-surface-container-lowest focus:ring-2 focus:ring-primary/15"
                required
                :disabled="!canManage"
                :aria-invalid="Boolean(fieldErrors.distanceUnit)"
                @change="fieldErrors.distanceUnit = ''"
              >
                <option v-for="option in distanceUnitOptions" :key="option.value" :value="option.value">{{ option.label }}</option>
              </select>
              <p v-if="fieldErrors.distanceUnit" class="mt-1 text-body-sm text-error">{{ fieldErrors.distanceUnit }}</p>
            </div>
          </div>
        </section>

        <p v-if="formError" class="rounded-xl bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">{{ formError }}</p>
      </div>

      <aside class="xl:col-span-4">
        <section class="sticky top-20 rounded-xl bg-surface-container-lowest p-space-lg shadow-sm">
          <div class="mb-space-lg flex items-start gap-space-sm">
            <span class="flex h-9 w-9 shrink-0 items-center justify-center rounded-lg bg-primary-fixed/40 text-primary">
              <span class="material-symbols-outlined text-[20px]">preview</span>
            </span>
            <div>
              <h2 class="text-headline-sm font-semibold text-on-surface">Format Preview</h2>
              <p class="mt-1 text-body-sm text-on-surface-variant">Updates immediately as you change the selections.</p>
            </div>
          </div>

          <div class="space-y-space-md rounded-lg bg-surface-container-low p-space-md">
            <div>
              <span class="block text-label-sm uppercase tracking-wider text-secondary">Date</span>
              <span class="mt-1 block text-headline-sm font-semibold text-on-surface">{{ previewDate }}</span>
            </div>
            <div class="border-t border-outline-variant/30 pt-space-md">
              <span class="block text-label-sm uppercase tracking-wider text-secondary">Time</span>
              <span class="mt-1 block text-headline-sm font-semibold text-on-surface">{{ previewTime }}</span>
            </div>
            <div class="border-t border-outline-variant/30 pt-space-md">
              <span class="block text-label-sm uppercase tracking-wider text-secondary">Time Zone</span>
              <span class="mt-1 block break-all text-body-md font-medium text-on-surface">{{ form.timeZoneId || 'Not selected' }}</span>
            </div>
            <div class="border-t border-outline-variant/30 pt-space-md">
              <span class="block text-label-sm uppercase tracking-wider text-secondary">Currency</span>
              <span class="mt-1 block text-headline-sm font-semibold text-on-surface">{{ previewCurrency }}</span>
            </div>
            <div class="border-t border-outline-variant/30 pt-space-md">
              <span class="block text-label-sm uppercase tracking-wider text-secondary">Distance</span>
              <span class="mt-1 block text-headline-sm font-semibold text-on-surface">{{ previewDistance }}</span>
            </div>
          </div>

          <button
            v-if="canManage"
            class="mt-space-lg flex h-10 w-full items-center justify-center gap-1.5 rounded-lg bg-primary px-space-md text-label-lg font-semibold text-on-primary shadow-sm transition-colors hover:bg-primary-container disabled:cursor-not-allowed disabled:opacity-60"
            type="submit"
            :disabled="saving"
          >
            <span class="material-symbols-outlined text-[18px]" :class="{ 'animate-spin': saving }">{{ saving ? 'progress_activity' : 'save' }}</span>
            {{ saving ? 'Saving...' : 'Save General Settings' }}
          </button>
          <p v-else class="mt-space-lg rounded-lg bg-surface-container-low px-space-md py-space-sm text-body-sm text-on-surface-variant" role="note">
            You have view-only access to general settings. Contact an administrator to make changes.
          </p>
        </section>
      </aside>
    </form>
  </section>
</template>

<script setup>
import { computed, onMounted, reactive, ref } from 'vue'
import PageHeader from '../components/ui/PageHeader.vue'
import { updateGeneralSettings } from '../api/generalSettings.js'
import { toErrorMessage } from '../api/auth.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'
import { toast } from '../composables/useToast.js'
import { useGeneralSettingsStore } from '../stores/generalSettings.js'
import {
  formatDateWithSettings,
  formatTimeWithSettings,
} from '../utils/dateTime.js'
import { getTimeZoneOptions, isValidTimeZoneId } from '../utils/timeZones.js'
import { CURRENCY_OPTIONS, normalizeCurrencyCode } from '../utils/currency.js'
import {
  DISTANCE_UNIT_OPTIONS,
  normalizeDistanceUnit,
} from '../utils/distance.js'
import { formatCurrency, formatDistance } from '../utils/format.js'

const store = useGeneralSettingsStore()
const { hasPermission } = useCurrentUser()
const canManage = computed(() => hasPermission(PERMISSIONS.SettingsManage))
const loading = ref(true)
const saving = ref(false)
const loadError = ref('')
const formError = ref('')
const fieldErrors = reactive({
  timeZoneId: '',
  dateFormat: '',
  timeFormat: '',
  currencyCode: '',
  distanceUnit: '',
})
const form = reactive({
  timeZoneId: '',
  dateFormat: '',
  timeFormat: '',
  currencyCode: '',
  distanceUnit: '',
})

const dateFormatOptions = [
  { value: 'dd/MM/yyyy', example: '15/12/2026' },
  { value: 'MM/dd/yyyy', example: '12/15/2026' },
  { value: 'yyyy-MM-dd', example: '2026-12-15' },
]
const timeFormatOptions = [
  { value: '12h', label: '12-hour', example: '02:30 PM' },
  { value: '24h', label: '24-hour', example: '14:30' },
]
const currencyOptions = CURRENCY_OPTIONS
const distanceUnitOptions = DISTANCE_UNIT_OPTIONS

const timeZoneOptions = computed(() => getTimeZoneOptions(form.timeZoneId || store.timeZoneId))
const previewDate = computed(() => formatDateWithSettings('2026-12-15', form.dateFormat))
const previewTime = computed(() => formatTimeWithSettings('2026-12-15T14:30:00', form.timeFormat))
const previewCurrency = computed(() => formatCurrency(1250, form.currencyCode || store.currencyCode))
const previewDistance = computed(() => formatDistance(58492, form.distanceUnit || store.distanceUnit))

function populateForm(settings = store) {
  form.timeZoneId = settings.timeZoneId || settings.TimeZoneId || ''
  form.dateFormat = settings.dateFormat || settings.DateFormat || ''
  form.timeFormat = settings.timeFormat || settings.TimeFormat || ''
  form.currencyCode = normalizeCurrencyCode(
    settings.currencyCode || settings.CurrencyCode || store.currencyCode,
  )
  form.distanceUnit = normalizeDistanceUnit(
    settings.distanceUnit || settings.DistanceUnit || store.distanceUnit,
  )
}

async function loadSettings(force = false) {
  loading.value = true
  loadError.value = ''
  try {
    await store.loadGeneralSettings(force)
    if (store.error) {
      loadError.value = store.error
      return
    }
    populateForm()
  } finally {
    loading.value = false
  }
}

function validateForm() {
  fieldErrors.timeZoneId = ''
  fieldErrors.dateFormat = ''
  fieldErrors.timeFormat = ''
  fieldErrors.currencyCode = ''
  fieldErrors.distanceUnit = ''

  if (!form.timeZoneId.trim() || !isValidTimeZoneId(form.timeZoneId.trim())) {
    fieldErrors.timeZoneId = 'Choose a valid timezone from the list.'
  }
  if (!dateFormatOptions.some((option) => option.value === form.dateFormat)) {
    fieldErrors.dateFormat = 'Choose a supported date format.'
  }
  if (!timeFormatOptions.some((option) => option.value === form.timeFormat)) {
    fieldErrors.timeFormat = 'Choose a supported time format.'
  }
  if (!currencyOptions.some((option) => option.value === form.currencyCode)) {
    fieldErrors.currencyCode = 'Choose a supported currency.'
  }
  if (!distanceUnitOptions.some((option) => option.value === form.distanceUnit)) {
    fieldErrors.distanceUnit = 'Choose a supported distance unit.'
  }

  return !fieldErrors.timeZoneId
    && !fieldErrors.dateFormat
    && !fieldErrors.timeFormat
    && !fieldErrors.currencyCode
    && !fieldErrors.distanceUnit
}

async function saveSettings() {
  if (!canManage.value || saving.value || !validateForm()) {
    formError.value = 'Review the highlighted settings before saving.'
    return
  }

  saving.value = true
  formError.value = ''
  try {
    const response = await updateGeneralSettings({
      timeZoneId: form.timeZoneId.trim(),
      dateFormat: form.dateFormat,
      timeFormat: form.timeFormat,
      currencyCode: form.currencyCode,
      distanceUnit: form.distanceUnit,
    })
    store.setSettings(response)
    populateForm(response)
    toast.success('General settings updated successfully.')
  } catch (error) {
    formError.value = toErrorMessage(error, 'Unable to update general settings.')
    toast.error(formError.value)
  } finally {
    saving.value = false
  }
}

onMounted(() => loadSettings())
</script>
