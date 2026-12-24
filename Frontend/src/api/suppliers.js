import http from './http.js'

export async function getSuppliers(params) {
  const response = await http.get('/suppliers', { params })
  return response.data
}
