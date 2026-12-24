// Single home for auth token storage so both the axios instance
// (http.js) and the auth API helpers (auth.js) share it without
// circular imports.

const ACCESS_KEY = 'auth_token'
const REFRESH_KEY = 'refresh_token'
const REMEMBER_KEY = 'auth_remember'

function storage(remembered) {
  return remembered === false ? sessionStorage : localStorage
}

function clearTokensSilent() {
  localStorage.removeItem(ACCESS_KEY)
  localStorage.removeItem(REFRESH_KEY)
  sessionStorage.removeItem(ACCESS_KEY)
  sessionStorage.removeItem(REFRESH_KEY)
}

export function getAccessToken() {
  return localStorage.getItem(ACCESS_KEY) || sessionStorage.getItem(ACCESS_KEY) || ''
}

export function getRefreshToken() {
  return localStorage.getItem(REFRESH_KEY) || sessionStorage.getItem(REFRESH_KEY) || ''
}

export function isAuthenticated() {
  return Boolean(getAccessToken())
}

export function persistTokens({ accessToken, refreshToken }, remember = true) {
  const store = storage(remember)
  // Clear both stores first to avoid stale tokens in the other one
  clearTokensSilent()
  if (accessToken) store.setItem(ACCESS_KEY, accessToken)
  if (refreshToken) store.setItem(REFRESH_KEY, refreshToken)
  localStorage.setItem(REMEMBER_KEY, remember === false ? 'session' : 'local')
}

// Save rotated tokens in whichever store currently holds the session,
// so a refresh never moves a "remember me = false" session into localStorage.
export function persistRefreshedTokens({ accessToken, refreshToken }) {
  const store =
    sessionStorage.getItem(ACCESS_KEY) || sessionStorage.getItem(REFRESH_KEY)
      ? sessionStorage
      : localStorage
  clearTokensSilent()
  if (accessToken) store.setItem(ACCESS_KEY, accessToken)
  if (refreshToken) store.setItem(REFRESH_KEY, refreshToken)
  window.dispatchEvent(new Event('auth-changed'))
}

export function clearTokens() {
  clearTokensSilent()
  window.dispatchEvent(new Event('auth-changed'))
}
