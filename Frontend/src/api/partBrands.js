import http from './http.js'

export async function getPartBrands(params) {
  const response = await http.get('/parts-brands', { params })
  return response.data
}

export async function createPartBrand(name) {
  const response = await http.post('/parts-brands', { Name: name })
  return response.data
}

export async function updatePartBrand(id, name) {
  const response = await http.put(`/parts-brands/${encodeURIComponent(id)}`, { Name: name })
  return response.data
}

export async function deletePartBrand(id) {
  const response = await http.delete(`/parts-brands/${encodeURIComponent(id)}`)
  return response.data
}

export function exportPartBrands(params) {
  return http.get('/parts-brands/export/csv', { params, responseType: 'blob' })
}
