import http from './http.js'

export async function getPartCategories(params) {
  const response = await http.get('/part-categories', { params })
  return response.data
}

export async function createPartCategory(name) {
  const response = await http.post('/part-categories', { Name: name })
  return response.data
}

export async function updatePartCategory(id, name) {
  const response = await http.put(`/part-categories/${encodeURIComponent(id)}`, { Name: name })
  return response.data
}

export async function deactivatePartCategory(id) {
  const response = await http.delete(`/part-categories/${encodeURIComponent(id)}`)
  return response.data
}
