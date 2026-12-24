import http from './http.js'
import {
  getAccessToken,
  getRefreshToken,
  persistTokens,
  clearTokens,
  isAuthenticated,
} from './tokens.js'

// Re-exported so existing imports from './auth.js' keep working.
export { getAccessToken, getRefreshToken, persistTokens, clearTokens, isAuthenticated }

// POST /api/auth/logout with { RefreshToken }.
// Always clears local tokens, even if the request fails, and resolves
// with the backend's message (or null when there was nothing to revoke).
export async function logout() {
  const refreshToken = getRefreshToken()
  if (!refreshToken) {
    clearTokens()
    return null
  }
  try {
    const res = await http.post('/auth/logout', { RefreshToken: refreshToken })
    return res.data?.message || null
  } finally {
    clearTokens()
  }
}

// Backend DTOs (case-insensitive on ASP.NET, but keep exact names):
// RegistrationRequestDTO: FirstName, LastName, Email, Password, BirthDate (YYYY-MM-DD), Address, Phone
// LoginRequestDTO: Email, Password
// Both return { message, accessToken, refreshToken } on success,
// or a plain string message on failure (400 register / 401 login).
export async function register(payload) {
  const res = await http.post('/auth/register', {
    FirstName: payload.firstName,
    LastName: payload.lastName,
    Email: payload.email,
    Password: payload.password,
    BirthDate: payload.birthDate,
    Address: payload.address,
    Phone: payload.phone,
  })
  // Do NOT auto-login here: the account requires email verification first.
  // The user will sign in via /auth/login after confirming their email.
  // Any stale tokens are cleared so isAuthenticated() stays false and
  // the guestOnly guard keeps /login reachable.
  clearTokens()
  return res.data
}

export async function login({ email, password, remember = true }) {
  const res = await http.post('/auth/login', {
    Email: email,
    Password: password,
  })
  const { accessToken, refreshToken } = res.data || {}
  if (accessToken || refreshToken) {
    persistTokens({ accessToken, refreshToken }, remember)
    window.dispatchEvent(new Event('auth-changed'))
  }
  return res.data
}

export async function verifyEmail(token) {
  const res = await http.post('/auth/verify-email', { token })
  return res.data
}

export async function resendVerification(email) {
  const res = await http.post('/auth/resend-verification', { email })
  return res.data
}

export async function requestPasswordReset(email) {
  const res = await http.post('/auth/forgot-password', { email })
  return res.data
}

export async function resetPassword({ token, password }) {
  const res = await http.post('/auth/reset-password', {
    token,
    password,
  })
  return res.data
}

// Normalizes ASP.NET errors: plain string | ProblemDetails {title} |
// {message} | ModelState {errors: {...}}
export function toErrorMessage(e, fallback) {
  const data = e?.response?.data
  if (typeof data === 'string' && data.trim()) return data
  if (data?.message) return data.message
  if (data?.errors) {
    const messages = Object.entries(data.errors).flatMap(([field, errors]) => {
      const fieldName = field.replace(/([a-z0-9])([A-Z])/g, '$1 $2')
      const fieldMessages = (Array.isArray(errors) ? errors : [errors])
        .filter((message) => typeof message === 'string' && message.trim())
      return fieldMessages.map((message) => `${fieldName}: ${message}`)
    })
    if (messages.length) return messages.join(' • ')
  }
  if (data?.title) return data.title
  return e?.message || fallback
}
