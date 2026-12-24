import http from './http.js'

export async function getVehicleInspections(params) {
  const response = await http.get('/vehicle-inspections', { params })
  return response.data
}

export async function searchVehicleInspections(params) {
  const response = await http.get('/vehicle-inspections/search', { params })
  return response.data
}

export async function getVehicleInspectionStats() {
  const response = await http.get('/vehicle-inspections/stats')
  return response.data
}

export async function getVehicleInspection(id) {
  const response = await http.get(`/vehicle-inspections/${encodeURIComponent(id)}`)
  return response.data
}

export async function createVehicleInspection(inspection) {
  const response = await http.post('/vehicle-inspections', inspection)
  return response.data
}

export async function updateVehicleInspection(id, inspection) {
  const response = await http.put(`/vehicle-inspections/${encodeURIComponent(id)}`, inspection)
  return response.data
}

export async function completeVehicleInspection(id) {
  const response = await http.patch(`/vehicle-inspections/${encodeURIComponent(id)}/complete`)
  return response.data
}

export async function cancelVehicleInspection(id) {
  const response = await http.patch(`/vehicle-inspections/${encodeURIComponent(id)}/cancel`)
  return response.data
}

export async function getInspectionCheckIns(params = {}) {
  const response = await http.get('/vehicle-check-ins', {
    params: { Page: 1, PageSize: 10, Status: 3, ...params },
  })
  return response.data
}

export async function searchInspectionCheckIns(params = {}) {
  const response = await http.get('/vehicle-check-ins/search', {
    params: { Page: 1, PageSize: 10, Status: 3, ...params },
  })
  return response.data
}

export async function getInspectionMechanics(params = {}) {
  const response = await http.get('/employees', {
    params: { Page: 1, PageSize: 100, ...params },
  })
  return response.data
}

export async function getInspectionChecklistItems(params = {}) {
  const response = await http.get('/inspection-items', {
    params: { Page: 1, PageSize: 100, IsActive: true, ...params },
  })
  return response.data
}

export async function getInspectionParts(params = {}) {
  const response = await http.get('/parts', {
    params: { PageNumber: 1, PageSize: 10, ...params },
  })
  return response.data
}
