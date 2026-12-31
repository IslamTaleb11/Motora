import { computed, ref } from 'vue'
import { getAccessToken } from '../api/tokens.js'
import { getCurrentUser } from '../api/users.js'
import {
  PERMISSIONS,
  normalizePermissions,
  getRolePermissions,
  hasPermission as permissionGranted,
  hasAnyPermission as anyPermissionGranted,
  hasRole as roleMatches,
} from '../permissions.js'

// GET /api/users/me returns the signed-in user's basic profile
// (UserId, EmployeeId, RoleId, FirstName, LastName, Email, Role, IsActive,
// Permissions). The role and employee id also come from the access token,
// which is used as a fallback when the API omits them. Permissions are always
// resolved from the role mapping, matching the backend's RolePermissions map.

const NAME_ID_KEYS = [
  'nameid',
  'nameidentifier',
  'sub',
  'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier',
]
const ROLE_KEYS = [
  'role',
  'roles',
  'http://schemas.microsoft.com/ws/2008/06/identity/claims/role',
]
function decodeBase64Url(value) {
  const normalized = value.replace(/-/g, '+').replace(/_/g, '/')
  const padded = normalized.padEnd(normalized.length + ((4 - (normalized.length % 4)) % 4), '=')
  return decodeURIComponent(
    atob(padded)
      .split('')
      .map((c) => `%${c.charCodeAt(0).toString(16).padStart(2, '0')}`)
      .join(''),
  )
}

export function readTokenClaims(token = getAccessToken()) {
  if (!token || token.split('.').length < 2) return null
  try {
    const payload = JSON.parse(decodeBase64Url(token.split('.')[1]))
    const pick = (keys) => {
      for (const key of keys) {
        if (payload[key] != null && payload[key] !== '') return payload[key]
      }
      return null
    }
    const userId = Number(pick(NAME_ID_KEYS))
    return {
      userId: Number.isInteger(userId) && userId > 0 ? userId : null,
      role: pick(ROLE_KEYS),
      roleId: payload.role_id != null ? Number(payload.role_id) : null,
      employeeId: payload.employee_id != null ? Number(payload.employee_id) : null,
      emailVerifiedAt: payload.email_verified_at || null,
    }
  } catch {
    return null
  }
}

function syncClaims() {
  claims.value = readTokenClaims()
}

// Shared across the dashboard header and the profile page so one visit
// loads the account once instead of once per component.
const loading = ref(false)
const error = ref('')
const user = ref(null)
const claims = ref(readTokenClaims())
let loadedToken = ''
let inflight = null

if (typeof window !== 'undefined') {
  window.addEventListener('auth-changed', syncClaims)
  window.addEventListener('storage', syncClaims)
}

function load(force = false) {
  const token = getAccessToken()
  claims.value = readTokenClaims(token)
  if (!force && token && loadedToken === token) return Promise.resolve(user.value)
  // /api/users/me requires AccountViewOwnProfile. For roles without it,
  // resolve the display name/role from the JWT claims instead of issuing a
  // request that would return 403 and redirect to /access-denied.
  const effective = getRolePermissions(claims.value?.role)
  if (!permissionGranted(PERMISSIONS.AccountViewOwnProfile, { role: claims.value?.role, permissions: effective })) {
    user.value = null
    loadedToken = token
    error.value = ''
    return Promise.resolve(null)
  }
  // Single flight: a refresh or a remount while the request is pending
  // joins the running call instead of sending /users/me twice.
  if (inflight) return inflight
  loading.value = true
  error.value = ''
  inflight = (async () => {
    try {
      user.value = await getCurrentUser()
      loadedToken = token
    } catch (e) {
      user.value = null
      const data = e?.response?.data
      error.value = data?.message || data?.Message || data?.title || e?.message || 'Unable to load your profile.'
    } finally {
      loading.value = false
      inflight = null
    }
  })()
  return inflight
}

export function useCurrentUser() {
  const firstName = computed(() => user.value?.firstName ?? user.value?.FirstName ?? '')
  const lastName = computed(() => user.value?.lastName ?? user.value?.LastName ?? '')
  const fullName = computed(() => `${firstName.value} ${lastName.value}`.trim())
  const userId = computed(() => user.value?.userId ?? user.value?.UserId ?? claims.value?.userId ?? null)
  const employeeId = computed(() => user.value?.employeeId ?? user.value?.EmployeeId ?? claims.value?.employeeId ?? null)
  const roleId = computed(() => user.value?.roleId ?? user.value?.RoleId ?? claims.value?.roleId ?? null)
  const email = computed(() => user.value?.email ?? user.value?.Email ?? '')
  const role = computed(() => user.value?.role ?? user.value?.Role ?? claims.value?.role ?? '')
  // null when the API does not report the account status (older deployments).
  const isActive = computed(() => {
    const value = user.value?.isActive ?? user.value?.IsActive
    return typeof value === 'boolean' ? value : null
  })
  const isEmailVerified = computed(() => Boolean(claims.value?.emailVerifiedAt))

  const permissions = computed(() => {
    // Merge role-based permissions with the API list so an older backend whose
    // /users/me response omits recently added permissions cannot hide UI sections
    // that this frontend's role map grants. Deduplicate case-insensitively.
    const roleBased = getRolePermissions(role.value)
    const userPermissions = normalizePermissions(user.value?.permissions ?? user.value?.Permissions)
    const merged = new Map()
    for (const permission of [...roleBased, ...userPermissions]) {
      merged.set(permission.toLowerCase(), permission)
    }
    return Array.from(merged.values())
  })

  const authContext = computed(() => ({
    role: role.value,
    permissions: permissions.value,
  }))

  function can(permission) {
    return permissionGranted(permission, authContext.value)
  }

  function canAny(...required) {
    const list = required.length === 1 && Array.isArray(required[0]) ? required[0] : required
    return anyPermissionGranted(list, authContext.value)
  }

  function isRole(requiredRole) {
    return roleMatches(requiredRole, authContext.value)
  }

  return {
    loading,
    error,
    user,
    claims,
    firstName,
    lastName,
    fullName,
    userId,
    employeeId,
    roleId,
    email,
    role,
    isActive,
    isEmailVerified,
    permissions,
    hasPermission: can,
    hasAnyPermission: canAny,
    hasRole: isRole,
    load,
  }
}
