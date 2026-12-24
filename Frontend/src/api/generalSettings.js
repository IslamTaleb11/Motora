import http from './http.js'

export async function getGeneralSettings() {
  const response = await http.get('/general-settings')
  return response.data
}

export async function getGeneralSettingsDisplay() {
  const response = await http.get('/general-settings/display')
  return response.data
}

export async function updateGeneralSettings(settings) {
  const response = await http.put('/general-settings', {
    TimeZoneId: settings.timeZoneId,
    DateFormat: settings.dateFormat,
    TimeFormat: settings.timeFormat,
    CurrencyCode: settings.currencyCode,
    DistanceUnit: settings.distanceUnit,
  })
  return response.data
}
