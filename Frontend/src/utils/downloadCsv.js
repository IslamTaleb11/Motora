import http from '../api/http.js'
import { todayDateKey } from './dateTime.js'

/**
 * Downloads a CSV file from a backend export endpoint.
 * @param {string} url e.g. '/employees/export/csv'
 * @param {string} fileName default file name for the download
 * @param {object} params optional query parameters
 */
export async function downloadCsv(url, fileName, params = {}) {
  const response = await http.get(url, { params, responseType: 'blob' })
  const blob = response.data instanceof Blob
    ? response.data
    : new Blob([response.data], { type: 'text/csv;charset=utf-8' })

  const objectUrl = URL.createObjectURL(blob)
  const link = document.createElement('a')
  link.href = objectUrl
  link.download = fileName
  document.body.appendChild(link)
  link.click()
  link.remove()
  URL.revokeObjectURL(objectUrl)
}

export function csvFileName(name) {
  return `${name}-${todayDateKey()}.csv`
}
