import http from './http.js'

export async function getEmployees(params = {}) {
  const response = await http.get('/employees', { params })
  return response.data
}

export async function getEmployee(id) {
  const response = await http.get(`/employees/${encodeURIComponent(id)}`)
  return response.data
}

export async function createEmployeeCompensation(compensation) {
  const response = await http.post('/employees', compensation)
  return response.data
}

export async function updateEmployee(id, employee) {
  const response = await http.put(`/employees/${encodeURIComponent(id)}`, employee)
  return response.data
}

export async function activateEmployee(id) {
  await http.patch(`/employees/${encodeURIComponent(id)}/activate`)
}

export async function deactivateEmployee(id) {
  await http.patch(`/employees/${encodeURIComponent(id)}/deactivate`)
}

export async function getEmployeeRoles() {
  const response = await http.get('/roles')
  return response.data
}
