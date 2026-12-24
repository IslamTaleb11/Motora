import http from './http.js'

export async function createRepairOrderInvoice(repairOrderId) {
  const response = await http.post('/repair-order-invoices', null, {
    params: { repairOrderId },
  })
  return response.data
}

export async function getRepairOrderInvoiceDetails(invoiceId) {
  const response = await http.get(`/repair-order-invoices/${encodeURIComponent(invoiceId)}`)
  return response.data
}

export async function getRepairOrderInvoiceDetailsByRepairOrderId(repairOrderId) {
  const response = await http.get(`/repair-order-invoices/repair-order/${encodeURIComponent(repairOrderId)}`)
  return response.data
}

export async function getCompletedRepairInvoices(params = {}) {
  const response = await http.get('/repair-order-invoices/completed', { params })
  return response.data
}

export async function getCompletedRepairInvoicesStatistics() {
  const response = await http.get('/repair-order-invoices/completed/statistics')
  return response.data
}
