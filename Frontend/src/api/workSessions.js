import http from './http.js'

export async function toggleRepairOrderServiceEmployeeWorkSession(repairOrderServiceEmployeeId, workStatus) {
  const response = await http.post('/RepairOrderServiceEmployeeWorkSessions/toggle', {
    RepairOrderServiceEmployeeId: repairOrderServiceEmployeeId,
    WorkStatus: workStatus,
  })
  return response.data
}
