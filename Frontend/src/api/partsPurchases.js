import http from './http.js'

export async function getPartsPurchases(params) {
  const response = await http.get('/parts-purchases', { params })
  return response.data
}

export async function searchPartsPurchases(params) {
  const response = await http.get('/parts-purchases/Search', { params })
  return response.data
}

export async function getPartsPurchaseStatistics() {
  const response = await http.get('/parts-purchases/Statistics')
  return response.data
}

export async function getPartsPurchase(id) {
  const response = await http.get(`/parts-purchases/${encodeURIComponent(id)}`)
  return response.data
}

export async function getPartsPurchaseItems(id) {
  const response = await http.get(`/parts-purchases/${encodeURIComponent(id)}/items`)
  return response.data
}

export async function receivePartsPurchase(id) {
  const response = await http.put(`/parts-purchases/${encodeURIComponent(id)}/Receive`)
  return response.data
}

export async function cancelPartsPurchase(id) {
  const response = await http.put(`/parts-purchases/${encodeURIComponent(id)}/Cancel`)
  return response.data
}

export async function updatePartsPurchase(id, purchase) {
  const response = await http.put(`/parts-purchases/${encodeURIComponent(id)}`, purchase)
  return response.data
}

export async function createPartsPurchase(purchase) {
  const response = await http.post('/parts-purchases', purchase)
  return response.data
}

export async function getActiveSuppliers(params) {
  const response = await http.get('/suppliers', { params: { ...params, status: 'Active' } })
  return response.data
}
