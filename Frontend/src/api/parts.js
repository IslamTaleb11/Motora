import http from './http.js'

export async function getParts(params = {}) {
  const response = await http.get('/parts', { params })
  return response.data
}
