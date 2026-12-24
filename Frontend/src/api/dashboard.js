import http from './http.js'

export async function getDashboardSummary(params = {}) {
  const response = await http.get('/Dashboard/summary', { params })
  return response.data
}

export async function getDashboardChartsActivity(params = {}) {
  const response = await http.get('/Dashboard/charts-activity', { params })
  return response.data
}
