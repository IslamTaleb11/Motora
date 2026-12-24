export const DEFAULT_CURRENCY_CODE = 'USD'

export const CURRENCY_OPTIONS = [
  { value: 'USD', label: 'USD — US Dollar' },
  { value: 'EUR', label: 'EUR — Euro' },
  { value: 'GBP', label: 'GBP — British Pound' },
  { value: 'DZD', label: 'DZD — Algerian Dinar' },
  { value: 'MAD', label: 'MAD — Moroccan Dirham' },
  { value: 'TND', label: 'TND — Tunisian Dinar' },
  { value: 'EGP', label: 'EGP — Egyptian Pound' },
  { value: 'SAR', label: 'SAR — Saudi Riyal' },
  { value: 'AED', label: 'AED — UAE Dirham' },
  { value: 'QAR', label: 'QAR — Qatari Riyal' },
  { value: 'KWD', label: 'KWD — Kuwaiti Dinar' },
  { value: 'BHD', label: 'BHD — Bahraini Dinar' },
  { value: 'OMR', label: 'OMR — Omani Rial' },
  { value: 'JOD', label: 'JOD — Jordanian Dinar' },
  { value: 'TRY', label: 'TRY — Turkish Lira' },
  { value: 'CAD', label: 'CAD — Canadian Dollar' },
  { value: 'AUD', label: 'AUD — Australian Dollar' },
  { value: 'CHF', label: 'CHF — Swiss Franc' },
  { value: 'JPY', label: 'JPY — Japanese Yen' },
  { value: 'CNY', label: 'CNY — Chinese Yuan' },
  { value: 'INR', label: 'INR — Indian Rupee' },
]

const supportedCurrencyCodes = new Set(CURRENCY_OPTIONS.map((option) => option.value))

export function normalizeCurrencyCode(value) {
  const code = String(value ?? '').trim().toUpperCase()
  return supportedCurrencyCodes.has(code) ? code : DEFAULT_CURRENCY_CODE
}

export function getCurrencySymbol(currencyCode = DEFAULT_CURRENCY_CODE) {
  const code = normalizeCurrencyCode(currencyCode)
  try {
    const parts = new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: code,
      currencyDisplay: 'narrowSymbol',
    }).formatToParts(0)
    return parts.find((part) => part.type === 'currency')?.value || code
  } catch {
    return code
  }
}

export function formatCurrency(value, currencyCode = DEFAULT_CURRENCY_CODE) {
  const amount = Number(value)
  if (!Number.isFinite(amount)) return '-'

  return new Intl.NumberFormat('en-US', {
    style: 'currency',
    currency: normalizeCurrencyCode(currencyCode),
  }).format(amount)
}
