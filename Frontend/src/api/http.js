import axios from 'axios'
import {
  getAccessToken,
  getRefreshToken,
  persistRefreshedTokens,
  clearTokens,
} from './tokens.js'

const DEFAULT_API_URL = 'https://motora-api-h3b5deadddbwa0dq.italynorth-01.azurewebsites.net'

// In development the Vite proxy forwards /api to VITE_API_URL, avoiding CORS.
// Production requests go directly to the configured API origin, falling back to
// the existing Azure App Service backend when VITE_API_URL is not provided.
const baseURL = import.meta.env.DEV
  ? '/api'
  : `${(import.meta.env.VITE_API_URL || DEFAULT_API_URL).replace(/\/+$/, '')}/api`

const http = axios.create({
  baseURL,
  timeout: 60000,
  headers: {
    'Content-Type': 'application/json',
  },
  // Set to true if your ASP.NET Core API uses cookies / cookie auth:
  // withCredentials: true,
})

// Attach JWT if stored (e.g. after login against ASP.NET Core Identity / JWT)
http.interceptors.request.use((config) => {
  const token =
    localStorage.getItem('auth_token') || sessionStorage.getItem('auth_token')
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

// Calls that must never trigger a refresh attempt.
const NO_REFRESH_PATHS = ['/auth/login', '/auth/refresh-token']

function requestPath(url = '') {
  return String(url).split('?')[0].toLowerCase()
}

// Single-flight refresh: concurrent 401s share one refresh call.
let refreshPromise = null

function doRefresh() {
  if (!refreshPromise) {
    const refreshToken = getRefreshToken()
    if (!refreshToken) {
      return Promise.reject(new Error('No refresh token stored'))
    }
    refreshPromise = http
      .post('/auth/refresh-token', { RefreshToken: refreshToken })
      .then((res) => {
        if (!res.data?.accessToken) {
          throw new Error('Refresh did not return tokens')
        }
        persistRefreshedTokens({
          accessToken: res.data?.accessToken,
          refreshToken: res.data?.refreshToken,
        })
        return res.data
      })
      .finally(() => {
        refreshPromise = null
      })
  }
  return refreshPromise
}

function redirectToLogin() {
  if (!window.location.pathname.startsWith('/login')) {
    window.location.assign('/login')
  }
}

// Silent refresh on 401: rotate tokens and retry the failed call once.
// - Never triggers for /auth/login or /auth/refresh-token themselves.
// - Never triggers on 403 (or any non-401 status).
// - Each request is retried at most once, and the refresh call itself is
//   excluded above, so a refresh loop is impossible by construction.
// - Refresh failure (expired/invalid refresh token, or none stored):
//   tokens are cleared and the user goes to /login — except when another
//   tab rotated the shared session meanwhile, in which case we simply
//   retry once with the fresh token instead of logging out.
http.interceptors.response.use(
  (res) => res,
  async (error) => {
    const { response, config } = error
    if (!response || !config) return Promise.reject(error)

    if (response.status === 403) {
      const path = requestPath(config.url)
      // Authorization failures never clear tokens or log the user out.
      // Auth endpoints handle their own 403 messages (e.g. unverified email).
      if (!path.startsWith('/auth/')) {
        window.dispatchEvent(new CustomEvent('api-forbidden', {
          detail: {
            path: config.url,
            message: response.data?.message || response.data?.Message || '',
          },
        }))
      }
      return Promise.reject(error)
    }

    if (response.status !== 401) return Promise.reject(error)

    const path = requestPath(config.url)
    if (NO_REFRESH_PATHS.some((p) => path.endsWith(p))) return Promise.reject(error)

    if (config._retry) return Promise.reject(error)
    config._retry = true

    // Access token sent with the failed request (may be empty).
    let sentAccessToken = ''
    try {
      const header = config.headers?.get
        ? config.headers.get('Authorization')
        : config.headers?.Authorization
      if (typeof header === 'string') {
        sentAccessToken = header.replace(/^Bearer\s+/i, '')
      }
    } catch {
      sentAccessToken = ''
    }
    if (!sentAccessToken) sentAccessToken = getAccessToken()

    try {
      await doRefresh()
    } catch {
      // Refresh failed — but another tab may have rotated the shared session
      // while we were trying: if the stored access token changed, retry once
      // with it instead of logging out.
      const current = getAccessToken()
      if (current && current !== sentAccessToken) {
        return http(config)
      }
      clearTokens()
      redirectToLogin()
      return Promise.reject(error)
    }

    return http(config)
  },
)

export default http
