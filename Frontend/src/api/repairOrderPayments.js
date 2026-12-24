import http from './http.js'

export async function getCustomerPayments(customerId, params = {}) {
  const response = await http.get(
    `/repair-orders-payments/customer/${encodeURIComponent(customerId)}`,
    { params },
  )
  return response.data
}

export async function recordRepairOrderInvoicePayment(invoiceId, request) {
  const response = await http.post(
    `/repair-orders-payments/${encodeURIComponent(invoiceId)}/payment`,
    request,
  )
  return response.data
}
