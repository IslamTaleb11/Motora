export const DEFAULT_DISTANCE_UNIT = 'km'

export const DISTANCE_UNIT_OPTIONS = [
  { value: 'km', label: 'Kilometers (km)' },
  { value: 'mi', label: 'Miles (mi)' },
]

const supportedDistanceUnits = new Set(DISTANCE_UNIT_OPTIONS.map((option) => option.value))

export function normalizeDistanceUnit(value) {
  const unit = String(value ?? '').trim().toLowerCase()
  return supportedDistanceUnits.has(unit) ? unit : DEFAULT_DISTANCE_UNIT
}

export function formatDistance(value, distanceUnit = DEFAULT_DISTANCE_UNIT, emptyLabel = '-') {
  if (value === null || value === undefined || value === '') return emptyLabel
  const amount = Number(value)
  if (!Number.isFinite(amount)) return emptyLabel

  return `${amount.toLocaleString()} ${normalizeDistanceUnit(distanceUnit)}`
}
