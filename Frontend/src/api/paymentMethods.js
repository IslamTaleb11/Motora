import http from './http.js'

export async function getPaymentMethods(params) {
  const response = await http.get('/payment-methods', { params })
  return response.data
}

export async function getActivePaymentMethods() {
  const response = await http.get('/payment-methods/active')
  return response.data
}

export async function getPaymentMethodStatistics() {
  const response = await http.get('/payment-methods/statistics')
  return response.data
}

export async function getPaymentMethod(id) {
  const response = await http.get(`/payment-methods/${encodeURIComponent(id)}`)
  return response.data
}

export async function createPaymentMethod({ name, description, isActive }) {
  const response = await http.post('/payment-methods', {
    Name: name,
    Description: description || null,
    IsActive: Boolean(isActive),
  })
  return response.data
}

export async function updatePaymentMethod(id, { name, description, isActive }) {
  const response = await http.put(`/payment-methods/${encodeURIComponent(id)}`, {
    Name: name,
    Description: description || null,
    IsActive: Boolean(isActive),
  })
  return response.data
}

export async function updatePaymentMethodStatus(id, isActive) {
  const response = await http.patch(`/payment-methods/${encodeURIComponent(id)}/status`, {
    IsActive: Boolean(isActive),
  })
  return response.data
}
