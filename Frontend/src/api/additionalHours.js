import http from './http.js'

export async function getAdditionalHoursRequests(params = {}) {
  const response = await http.get('/RepairOrderServiceEmployeeAdditionalHours', { params })
  return response.data
}

export async function getAdditionalHoursStatistics() {
  const response = await http.get('/RepairOrderServiceEmployeeAdditionalHours/Statistics')
  return response.data
}

export async function createAdditionalHoursRequest(request) {
  const response = await http.post('/RepairOrderServiceEmployeeAdditionalHours', request)
  return response.data
}

export async function reviewAdditionalHoursRequest(requestId, request) {
  const response = await http.put(
    `/RepairOrderServiceEmployeeAdditionalHours/${requestId}/review`,
    null,
    { params: request },
  )
  return response.data
}
