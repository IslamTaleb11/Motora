import http from './http.js'

export async function getInspectionItems(params) {
  const response = await http.get('/inspection-items', { params })
  return response.data
}

export async function searchInspectionItems(params) {
  const response = await http.get('/inspection-items/search', { params })
  return response.data
}

export async function getInspectionItem(id) {
  const response = await http.get(`/inspection-items/${encodeURIComponent(id)}`)
  return response.data
}

export async function createInspectionItem(name) {
  const response = await http.post('/inspection-items', { Name: name })
  return response.data
}

export async function updateInspectionItem(id, name) {
  const response = await http.put(`/inspection-items/${encodeURIComponent(id)}`, { Name: name })
  return response.data
}

export async function activateInspectionItem(id) {
  const response = await http.patch(`/inspection-items/${encodeURIComponent(id)}/activate`)
  return response.data
}

export async function deactivateInspectionItem(id) {
  const response = await http.patch(`/inspection-items/${encodeURIComponent(id)}/deactivate`)
  return response.data
}
