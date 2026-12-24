import { useGeneralSettingsStore, DEFAULT_TIME_ZONE_ID } from '../stores/generalSettings.js'

const WALL_CLOCK_PATTERN = /^(\d{4})-(\d{2})-(\d{2})(?:[T ](\d{2}):(\d{2})(?::(\d{2})(?:\.(\d{1,9}))?)?)?$/
const DATE_KEY_PATTERN = /^(\d{4})-(\d{2})-(\d{2})$/
const EXPLICIT_ZONE_PATTERN = /(?:Z|[+-]\d{2}:?\d{2})$/i
const partsFormatterCache = new Map()
const monthNameCache = { long: {}, short: {} }

function pad(value) {
  return String(value).padStart(2, '0')
}

function workshopTimeZone() {
  try {
    return useGeneralSettingsStore().timeZoneId || DEFAULT_TIME_ZONE_ID
  } catch {
    return DEFAULT_TIME_ZONE_ID
  }
}

function localParts(date) {
  return {
    year: date.getFullYear(),
    month: date.getMonth() + 1,
    day: date.getDate(),
    hour: date.getHours(),
    minute: date.getMinutes(),
    second: date.getSeconds(),
    millisecond: date.getMilliseconds(),
  }
}

function getPartsFormatter(timeZone) {
  let formatter = partsFormatterCache.get(timeZone)
  if (!formatter) {
    formatter = new Intl.DateTimeFormat('en-US', {
      timeZone,
      hourCycle: 'h23',
      year: 'numeric',
      month: '2-digit',
      day: '2-digit',
      hour: '2-digit',
      minute: '2-digit',
      second: '2-digit',
    })
    partsFormatterCache.set(timeZone, formatter)
  }
  return formatter
}

function zonedParts(date, timeZone) {
  try {
    const formatter = getPartsFormatter(timeZone)
    const values = {}
    for (const part of formatter.formatToParts(date)) {
      if (part.type !== 'literal') values[part.type] = part.value
    }
    const hour = Number(values.hour)
    return {
      year: Number(values.year),
      month: Number(values.month),
      day: Number(values.day),
      hour: hour === 24 ? 0 : hour,
      minute: Number(values.minute),
      second: Number(values.second),
      millisecond: date.getMilliseconds(),
    }
  } catch {
    return localParts(date)
  }
}

function parseWallClockString(value) {
  const match = value.trim().match(WALL_CLOCK_PATTERN)
  if (!match) return null
  const [, year, month, day, hour = '0', minute = '0', second = '0', fraction = '0'] = match
  const milliseconds = Number(`0.${fraction}`) * 1000
  return {
    year: Number(year),
    month: Number(month),
    day: Number(day),
    hour: Number(hour),
    minute: Number(minute),
    second: Number(second),
    millisecond: Number.isFinite(milliseconds) ? milliseconds : 0,
  }
}

/**
 * Resolves any supported value into workshop-local wall-clock parts.
 * - Offset-less strings (what the backend returns for workshop-local dates) are
 *   used exactly as written and never interpreted in the browser timezone.
 * - Values with an explicit zone (Z / +hh:mm) and Date/number values are
 *   absolute instants and are converted into the workshop timezone.
 */
function resolveParts(value, timeZone = workshopTimeZone()) {
  if (value === null || value === undefined || value === '') return null

  if (value instanceof Date) {
    if (Number.isNaN(value.getTime())) return null
    return zonedParts(value, timeZone)
  }

  if (typeof value === 'number') {
    const date = new Date(value)
    return Number.isNaN(date.getTime()) ? null : zonedParts(date, timeZone)
  }

  if (typeof value !== 'string') return null

  const trimmed = value.trim()
  if (!trimmed) return null

  if (EXPLICIT_ZONE_PATTERN.test(trimmed)) {
    const date = new Date(trimmed)
    return Number.isNaN(date.getTime()) ? null : zonedParts(date, timeZone)
  }

  const wall = parseWallClockString(trimmed)
  if (wall) return wall

  const date = new Date(trimmed)
  return Number.isNaN(date.getTime()) ? null : zonedParts(date, timeZone)
}

function monthName(month, style) {
  const key = String(month)
  if (!monthNameCache[style][key]) {
    monthNameCache[style][key] = new Intl.DateTimeFormat('en-US', {
      month: style,
      timeZone: 'UTC',
    }).format(new Date(Date.UTC(2000, month - 1, 1)))
  }
  return monthNameCache[style][key]
}

function formatDatePattern(parts, pattern) {
  const tokens = {
    yyyy: String(parts.year),
    yy: String(parts.year).slice(-2),
    MMMM: monthName(parts.month, 'long'),
    MMM: monthName(parts.month, 'short'),
    MM: pad(parts.month),
    M: String(parts.month),
    dd: pad(parts.day),
    d: String(parts.day),
  }

  return String(pattern)
    .replace(/yyyy|MMMM|MMM|MM|yy|M|dd|d/g, (token) => tokens[token] ?? token)
}

function formatTimeParts(parts, timeFormat) {
  const minute = pad(parts.minute)
  if (String(timeFormat).toLowerCase() === '12h') {
    const hour12 = parts.hour % 12 || 12
    return `${pad(hour12)}:${minute} ${parts.hour >= 12 ? 'PM' : 'AM'}`
  }
  return `${pad(parts.hour)}:${minute}`
}

function settings() {
  const store = useGeneralSettingsStore()
  return {
    dateFormat: store.dateFormat,
    timeFormat: store.timeFormat,
    timeZoneId: store.timeZoneId || DEFAULT_TIME_ZONE_ID,
  }
}

export function getWorkshopTimeZone() {
  return workshopTimeZone()
}

export function formatDateWithSettings(value, dateFormat, fallback = '—', timeZone = workshopTimeZone()) {
  const parts = resolveParts(value, timeZone)
  if (!parts) return fallback
  return formatDatePattern(parts, dateFormat)
}

export function formatTimeWithSettings(value, timeFormat, fallback = '—', timeZone = workshopTimeZone()) {
  const parts = resolveParts(value, timeZone)
  if (!parts) return fallback
  return formatTimeParts(parts, timeFormat)
}

export function formatDate(value, fallback = '—') {
  const current = settings()
  return formatDateWithSettings(value, current.dateFormat, fallback, current.timeZoneId)
}

export function formatTime(value, fallback = '—') {
  const current = settings()
  return formatTimeWithSettings(value, current.timeFormat, fallback, current.timeZoneId)
}

export function formatDateTime(value, fallback = '—') {
  const current = settings()
  const parts = resolveParts(value, current.timeZoneId)
  if (!parts) return fallback
  return `${formatDatePattern(parts, current.dateFormat)} ${formatTimeParts(parts, current.timeFormat)}`
}

export function formatMonth(value, fallback = '—') {
  const parts = resolveParts(value)
  if (!parts) return fallback
  return monthName(parts.month, 'short')
}

export function formatDay(value, fallback = '—') {
  const parts = resolveParts(value)
  if (!parts) return fallback
  return String(parts.day)
}

export function formatYear(value, fallback = '—') {
  const parts = resolveParts(value)
  if (!parts) return fallback
  return String(parts.year)
}

export function formatCalendarDate(value, fallback = '—') {
  return formatDate(value, fallback)
}

function dateKeyFromParts(parts) {
  return `${parts.year}-${pad(parts.month)}-${pad(parts.day)}`
}

export function nowDateParts(timeZone = workshopTimeZone()) {
  return zonedParts(new Date(), timeZone)
}

export function todayDateKey(timeZone = workshopTimeZone()) {
  return dateKeyFromParts(zonedParts(new Date(), timeZone))
}

export function dateKeyFromValue(value, timeZone = workshopTimeZone()) {
  const parts = resolveParts(value, timeZone)
  return parts ? dateKeyFromParts(parts) : ''
}

export function timeKeyFromValue(value, timeZone = workshopTimeZone()) {
  const parts = resolveParts(value, timeZone)
  return parts ? `${pad(parts.hour)}:${pad(parts.minute)}` : ''
}

export function nowDateTimeLocal(timeZone = workshopTimeZone()) {
  const parts = zonedParts(new Date(), timeZone)
  return `${dateKeyFromParts(parts)}T${pad(parts.hour)}:${pad(parts.minute)}`
}

export function toDateTimeLocalValue(value, timeZone = workshopTimeZone()) {
  if (!value) return nowDateTimeLocal(timeZone)
  const parts = resolveParts(value, timeZone)
  if (!parts) return nowDateTimeLocal(timeZone)
  return `${dateKeyFromParts(parts)}T${pad(parts.hour)}:${pad(parts.minute)}`
}

function zonedOffsetMs(instantMs, timeZone) {
  const parts = zonedParts(new Date(instantMs), timeZone)
  const asUtc = Date.UTC(parts.year, parts.month - 1, parts.day, parts.hour, parts.minute, parts.second)
  return asUtc - Math.floor(instantMs / 1000) * 1000
}

/**
 * Interprets a workshop wall-clock value (e.g. from a datetime-local input or a
 * backend offset-less datetime) in the workshop timezone and returns the UTC
 * instant as a Date. Values that already carry a zone are parsed as instants.
 */
export function workshopWallClockToUtc(value, timeZone = workshopTimeZone()) {
  if (value instanceof Date) {
    return Number.isNaN(value.getTime()) ? null : new Date(value.getTime())
  }

  if (typeof value === 'number') {
    const date = new Date(value)
    return Number.isNaN(date.getTime()) ? null : date
  }

  if (typeof value !== 'string' || !value.trim()) return null

  const trimmed = value.trim()

  if (EXPLICIT_ZONE_PATTERN.test(trimmed)) {
    const date = new Date(trimmed)
    return Number.isNaN(date.getTime()) ? null : date
  }

  const wall = parseWallClockString(trimmed)
  if (!wall) {
    const date = new Date(trimmed)
    return Number.isNaN(date.getTime()) ? null : date
  }

  const naiveUtc = Date.UTC(
    wall.year,
    wall.month - 1,
    wall.day,
    wall.hour,
    wall.minute,
    wall.second,
    wall.millisecond,
  )
  const offset = zonedOffsetMs(naiveUtc, timeZone)
  let instant = naiveUtc - offset
  const offsetAfter = zonedOffsetMs(instant, timeZone)
  if (offsetAfter !== offset) instant = naiveUtc - offsetAfter
  return new Date(instant)
}

/**
 * Converts a workshop wall-clock value to an ISO-8601 UTC timestamp suitable
 * for sending to the backend.
 */
export function zonedTimestamp(value, timeZone = workshopTimeZone()) {
  const date = workshopWallClockToUtc(value, timeZone)
  return date ? date.toISOString() : null
}

export function currentYearInTimeZone(timeZone = workshopTimeZone()) {
  return zonedParts(new Date(), timeZone).year
}

function parseDateKey(dateKey) {
  const match = String(dateKey ?? '').match(DATE_KEY_PATTERN)
  if (!match) return null
  return new Date(Date.UTC(Number(match[1]), Number(match[2]) - 1, Number(match[3])))
}

export function addDaysToDateKey(dateKey, days) {
  const date = parseDateKey(dateKey)
  if (!date) return ''
  date.setUTCDate(date.getUTCDate() + Number(days || 0))
  return `${date.getUTCFullYear()}-${pad(date.getUTCMonth() + 1)}-${pad(date.getUTCDate())}`
}

export function startOfWeekDateKey(dateKey, weekStartsOn = 0) {
  const date = parseDateKey(dateKey)
  if (!date) return ''
  const offset = (date.getUTCDay() - Number(weekStartsOn || 0) + 7) % 7
  date.setUTCDate(date.getUTCDate() - offset)
  return `${date.getUTCFullYear()}-${pad(date.getUTCMonth() + 1)}-${pad(date.getUTCDate())}`
}

export function dayOfMonthFromDateKey(dateKey) {
  const date = parseDateKey(dateKey)
  return date ? date.getUTCDate() : ''
}

export function weekdayFromDateKey(dateKey, style = 'short') {
  const date = parseDateKey(dateKey)
  if (!date) return ''
  return new Intl.DateTimeFormat('en-US', { weekday: style, timeZone: 'UTC' }).format(date)
}
