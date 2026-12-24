import { defineStore } from 'pinia'
import { getGeneralSettingsDisplay } from '../api/generalSettings.js'
import { DEFAULT_CURRENCY_CODE, normalizeCurrencyCode } from '../utils/currency.js'
import { DEFAULT_DISTANCE_UNIT, normalizeDistanceUnit } from '../utils/distance.js'

const DEFAULT_DATE_FORMAT = 'dd/MM/yyyy'
const DEFAULT_TIME_FORMAT = '24h'
export const DEFAULT_TIME_ZONE_ID = 'Africa/Algiers'

let loadPromise = null
let requestVersion = 0

function normalizeFormat(value, fallback) {
  const normalized = String(value ?? '').trim()
  return normalized || fallback
}

export const useGeneralSettingsStore = defineStore('generalSettings', {
  state: () => ({
    timeZoneId: DEFAULT_TIME_ZONE_ID,
    dateFormat: DEFAULT_DATE_FORMAT,
    timeFormat: DEFAULT_TIME_FORMAT,
    currencyCode: DEFAULT_CURRENCY_CODE,
    distanceUnit: DEFAULT_DISTANCE_UNIT,
    loaded: false,
    loading: false,
    error: '',
  }),
  actions: {
    setSettings(settings = {}) {
      this.timeZoneId = normalizeFormat(
        settings.timeZoneId ?? settings.TimeZoneId,
        DEFAULT_TIME_ZONE_ID,
      )
      this.dateFormat = normalizeFormat(
        settings.dateFormat ?? settings.DateFormat,
        DEFAULT_DATE_FORMAT,
      )
      this.timeFormat = normalizeFormat(
        settings.timeFormat ?? settings.TimeFormat,
        DEFAULT_TIME_FORMAT,
      )
      this.currencyCode = normalizeCurrencyCode(
        settings.currencyCode ?? settings.CurrencyCode,
      )
      this.distanceUnit = normalizeDistanceUnit(
        settings.distanceUnit ?? settings.DistanceUnit,
      )
      this.loaded = true
      this.error = ''
    },
    async loadGeneralSettings(force = false) {
      if (this.loaded && !force) return
      if (loadPromise) return loadPromise

      const currentRequest = ++requestVersion
      this.loading = true
      this.error = ''
      loadPromise = (async () => {
        try {
          const settings = await getGeneralSettingsDisplay()
          if (currentRequest === requestVersion) this.setSettings(settings)
        } catch (error) {
          if (currentRequest === requestVersion) {
            this.error = error?.response?.data?.message
              || error?.message
              || 'Unable to load general settings.'
          }
        } finally {
          if (currentRequest === requestVersion) this.loading = false
          loadPromise = null
        }
      })()
      return loadPromise
    },
    reset() {
      requestVersion += 1
      loadPromise = null
      this.timeZoneId = DEFAULT_TIME_ZONE_ID
      this.dateFormat = DEFAULT_DATE_FORMAT
      this.timeFormat = DEFAULT_TIME_FORMAT
      this.currencyCode = DEFAULT_CURRENCY_CODE
      this.distanceUnit = DEFAULT_DISTANCE_UNIT
      this.loaded = false
      this.loading = false
      this.error = ''
    },
  },
})
