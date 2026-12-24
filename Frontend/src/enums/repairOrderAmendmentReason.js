export const RepairOrderAmendmentReason = Object.freeze({
  AdditionalDamageDiscovered: 1,
  AdditionalRepairRequired: 2,
  IncorrectInitialDiagnosis: 3,
  CustomerRequestedAdditionalWork: 4,
  Other: 5,
})

export const repairOrderAmendmentReasonOptions = Object.freeze([
  { value: RepairOrderAmendmentReason.AdditionalDamageDiscovered, label: 'Additional damage discovered' },
  { value: RepairOrderAmendmentReason.AdditionalRepairRequired, label: 'Additional repair required' },
  { value: RepairOrderAmendmentReason.IncorrectInitialDiagnosis, label: 'Incorrect initial diagnosis' },
  { value: RepairOrderAmendmentReason.CustomerRequestedAdditionalWork, label: 'Customer requested additional work' },
  { value: RepairOrderAmendmentReason.Other, label: 'Other' },
])

const reasonLabels = new Map(repairOrderAmendmentReasonOptions.map(({ value, label }) => [value, label]))

export function normalizeRepairOrderAmendmentReason(value) {
  if (value == null || value === '') return null
  const numericValue = Number(value)
  if (Number.isInteger(numericValue) && reasonLabels.has(numericValue)) return numericValue

  if (typeof value === 'string') {
    const option = repairOrderAmendmentReasonOptions.find(({ label }) => label.toLowerCase() === value.trim().toLowerCase())
    return option?.value ?? null
  }
  return null
}

export function repairOrderAmendmentReasonLabel(value) {
  const reason = normalizeRepairOrderAmendmentReason(value)
  if (reason != null) return reasonLabels.get(reason)
  return typeof value === 'string' ? value : 'Unknown reason'
}
