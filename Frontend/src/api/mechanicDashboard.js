import http from './http.js'

// ASP.NET Core returns PascalCase JSON; normalize to camelCase so the view
// handles both PascalCase and camelCase payloads safely.
function camelKeys(value) {
  if (Array.isArray(value)) return value.map(camelKeys)
  if (!value || typeof value !== 'object') return value
  return Object.fromEntries(
    Object.entries(value).map(([key, item]) => [
      key.charAt(0).toLowerCase() + key.slice(1),
      camelKeys(item),
    ]),
  )
}

// Ownership is enforced on the backend from the authenticated employee_id claim.
export async function getMechanicDashboardStats() {
  const response = await http.get('/mechanic-dashboard/stats')
  return camelKeys(response.data)
}

export async function getMechanicActiveRepairOrders() {
  const response = await http.get('/mechanic-dashboard/active-repair-orders')
  return camelKeys(response.data)
}
