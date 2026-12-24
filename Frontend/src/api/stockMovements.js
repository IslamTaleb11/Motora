import http from './http.js'

export async function getStockMovements(params) {
  const response = await http.get('/StockMovements', { params })
  return response.data
}

export async function searchStockMovements(params) {
  const response = await http.get('/StockMovements/Search', { params })
  return response.data
}

export async function getStockMovementStatistics() {
  const response = await http.get('/StockMovements/Statistics')
  return response.data
}

export async function getStockMovement(id) {
  const response = await http.get(`/StockMovements/${encodeURIComponent(id)}`)
  return response.data
}
