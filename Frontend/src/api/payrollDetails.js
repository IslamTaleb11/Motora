import http from './http.js'

export async function getPayrollStatistics(periodStart) {
  const response = await http.get('/payroll-details/statistics', {
    params: { periodStart },
  })
  return response.data
}

export async function getPayrollDetails({ periodStart, status, searchTerm, page = 1, pageSize = 10 }) {
  const params = {
    periodStart,
    searchTerm: searchTerm?.trim() || undefined,
    page,
    pageSize,
  }
  if (status !== undefined && status !== null) params.status = status

  const response = await http.get('/payroll-details', {
    params,
  })
  return response.data
}

export async function finalizePayroll(periodStart) {
  const response = await http.post('/payroll-details', null, {
    params: { periodStart },
  })
  return response.data
}
