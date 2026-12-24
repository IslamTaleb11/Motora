import http from './http.js'

const amendmentPath = '/repair-order-amendments'
const additionalHoursPath = '/repair-order-amendment-additional-hours'
const workSessionsPath = '/repair-order-amendment-work-sessions'

export async function getRepairOrderAmendment(id) {
  const response = await http.get(`${amendmentPath}/${encodeURIComponent(id)}`)
  return response.data
}

export async function getRepairOrderAmendmentsByRepairOrder(repairOrderId, page = 1, pageSize = 100) {
  const response = await http.get(`${amendmentPath}/by-repair-order/${encodeURIComponent(repairOrderId)}`, {
    params: { Page: page, PageSize: pageSize },
  })
  return response.data
}

export async function createRepairOrderAmendment(amendment) {
  const response = await http.post(amendmentPath, amendment)
  return response.data
}

export async function updateRepairOrderAmendment(id, amendment) {
  const response = await http.put(`${amendmentPath}/${encodeURIComponent(id)}`, amendment)
  return response.data
}

export async function updateRepairOrderAmendmentStatus(id, status) {
  const response = await http.patch(`${amendmentPath}/${encodeURIComponent(id)}/status`, { Status: status })
  return response.data
}

export async function createRepairOrderAmendmentAssignments(id, assignments) {
  const response = await http.post(`${amendmentPath}/${encodeURIComponent(id)}/service-employees`, assignments)
  return response.data
}

export async function getRepairOrderAmendmentAssignment(assignmentId) {
  const response = await http.get(`${amendmentPath}/service-employees/${encodeURIComponent(assignmentId)}`)
  return response.data
}

export async function getRepairOrderAmendmentWorkSessions(assignmentId) {
  const response = await http.get(`${workSessionsPath}/assignment/${encodeURIComponent(assignmentId)}`)
  return response.data
}

export async function toggleRepairOrderAmendmentWorkSession(assignmentId, workStatus) {
  const response = await http.post(`${workSessionsPath}/toggle`, {
    AmendmentServiceEmployeeId: assignmentId,
    WorkStatus: workStatus,
  })
  return response.data
}

export async function getRepairOrderAmendmentAdditionalHours(assignmentId) {
  const response = await http.get(`${additionalHoursPath}/assignment/${encodeURIComponent(assignmentId)}`)
  return response.data
}

export async function getRepairOrderAmendmentAdditionalHoursRequests(params = {}) {
  const response = await http.get(additionalHoursPath, { params })
  return response.data
}

export async function getRepairOrderAmendmentAdditionalHoursStatistics() {
  const response = await http.get(`${additionalHoursPath}/Statistics`)
  return response.data
}

export async function createRepairOrderAmendmentAdditionalHours(request) {
  const response = await http.post(additionalHoursPath, request)
  return response.data
}

export async function reviewRepairOrderAmendmentAdditionalHours(requestId, request) {
  const response = await http.put(`${additionalHoursPath}/${encodeURIComponent(requestId)}/review`, request)
  return response.data
}
