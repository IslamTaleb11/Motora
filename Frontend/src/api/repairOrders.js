import http from './http.js'

export async function getRepairOrders(params = {}) {
  const response = await http.get('/repair-orders', { params })
  return response.data
}

export async function getRepairOrderById(id) {
  const pageSize = 100
  let pageNumber = 1
  let totalPages = 1

  while (pageNumber <= totalPages) {
    const response = await getRepairOrders({ PageNumber: pageNumber, PageSize: pageSize })
    const records = response?.Data ?? response?.data
    if (!Array.isArray(records)) throw new Error('The server returned an unexpected repair-order list.')
    const order = records.find((record) => Number(record.Id ?? record.id) === Number(id))
    if (order) return order

    const returnedPages = Number(response?.TotalPages ?? response?.totalPages)
    if (Number.isInteger(returnedPages) && returnedPages >= 1) {
      totalPages = returnedPages
    } else {
      const totalCount = Number(response?.TotalCount ?? response?.totalCount)
      if (!Number.isInteger(totalCount) || totalCount < 0) {
        throw new Error('The server returned an invalid repair-order page count.')
      }
      totalPages = Math.ceil(totalCount / pageSize)
    }

    pageNumber += 1
  }

  return null
}

export async function searchRepairOrders(params) {
  const response = await http.get('/repair-orders/search', { params })
  return response.data
}

export async function getCustomerRepairOrders(customerId, params = {}) {
  const response = await http.get(`/repair-orders/customer/${encodeURIComponent(customerId)}`, { params })
  return response.data
}

export async function getRepairOrderStatistics() {
  const response = await http.get('/repair-orders/statistics')
  return response.data
}

export async function getRepairOrderServices(repairOrderId) {
  const response = await http.get(`/repair-orders/${encodeURIComponent(repairOrderId)}/services`)
  return response.data
}

export async function createRepairOrder(repairOrder) {
  const response = await http.post('/repair-orders', repairOrder)
  return response.data
}

export async function updateRepairOrder(id, repairOrder) {
  const response = await http.put(`/repair-orders/${encodeURIComponent(id)}`, repairOrder)
  return response.data
}

export async function updateRepairOrderStatus(id, status, services = []) {
  const response = await http.patch(`/repair-orders/${encodeURIComponent(id)}/status`, {
    Status: status,
    Services: services,
  })
  return response.data
}
