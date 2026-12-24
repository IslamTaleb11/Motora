import http from './http.js'

export async function getServices(params) {
  const response = await http.get('/services', { params })
  return response.data
}

export async function searchServices(params) {
  const response = await http.get('/services/search', { params })
  return response.data
}

export async function getServiceStatistics() {
  const response = await http.get('/services/statistics')
  return response.data
}

export async function getService(id) {
  const response = await http.get(`/services/${encodeURIComponent(id)}`)
  return response.data
}

export async function createService({ name, price, standardLaborHours }) {
  const response = await http.post('/services', {
    Name: name,
    Price: price,
    StandardLaborHours: standardLaborHours,
  })
  return response.data
}

export async function updateService(id, { name, price, standardLaborHours }) {
  const response = await http.put(`/services/${encodeURIComponent(id)}`, {
    Name: name,
    Price: price,
    StandardLaborHours: standardLaborHours,
  })
  return response.data
}

export async function activateService(id) {
  const response = await http.patch(`/services/${encodeURIComponent(id)}/activate`)
  return response.data
}

export async function deactivateService(id) {
  const response = await http.patch(`/services/${encodeURIComponent(id)}/deactivate`)
  return response.data
}
