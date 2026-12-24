import { useGeneralSettingsStore } from '../stores/generalSettings.js'
import { formatCurrency as formatCurrencyWithCode, getCurrencySymbol as getCurrencySymbolWithCode } from './currency.js'
import { formatDistance as formatDistanceWithUnit } from './distance.js'

export function formatCurrency(value, currencyCode) {
  const code = currencyCode || useGeneralSettingsStore().currencyCode
  return formatCurrencyWithCode(value, code)
}

export function getCurrencySymbol(currencyCode) {
  const code = currencyCode || useGeneralSettingsStore().currencyCode
  return getCurrencySymbolWithCode(code)
}

export function formatDistance(value, distanceUnit, emptyLabel = '-') {
  const unit = distanceUnit || useGeneralSettingsStore().distanceUnit
  return formatDistanceWithUnit(value, unit, emptyLabel)
}
