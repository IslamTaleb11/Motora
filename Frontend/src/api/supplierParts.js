import http from './http.js'

export async function getSupplierParts(params) {
  const response = await http.get('/SupplierParts', { params })
  return response.data
}

export async function searchSupplierParts(params) {
  const response = await http.get('/SupplierParts/Search', { params })
  return response.data
}

export async function searchAvailableSupplierParts(params) {
  const response = await http.get('/SupplierParts/AvailableParts/Search', { params })
  return response.data
}

export async function getSupplierPart(id) {
  const response = await http.get(`/SupplierParts/${encodeURIComponent(id)}`)
  return response.data
}

export async function linkExistingSupplierPart(supplierPart) {
  const response = await http.post('/SupplierParts', supplierPart)
  return response.data
}

export async function createPartAndLinkSupplier(supplierPart) {
  const response = await http.post('/SupplierParts/CreatePartAndLink', supplierPart)
  return response.data
}

export async function updateSupplierPart(id, supplierPart) {
  const response = await http.put(`/SupplierParts/${encodeURIComponent(id)}`, supplierPart)
  return response.data
}

export async function deactivateSupplierPart(id) {
  const response = await http.patch(`/SupplierParts/${encodeURIComponent(id)}/Deactivate`)
  return response.data
}

export async function reactivateSupplierPart(id) {
  const response = await http.patch(`/SupplierParts/${encodeURIComponent(id)}/Reactivate`)
  return response.data
}
