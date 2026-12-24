import http from './http.js'

export async function completeVehicleRepair(repairOrderId) {
  const response = await http.post(`/vehicle-repairs/${encodeURIComponent(repairOrderId)}/complete`)
  return response.data
}

export async function finalizeRepairOrderCompensation(repairOrderId) {
  const response = await http.post(`/vehicle-repairs/${encodeURIComponent(repairOrderId)}/finalize-compensation`)
  return response.data
}
