import { createApp } from 'vue'
import { createPinia } from 'pinia'
import './style.css'
import App from './App.vue'
import router from './router'
import ScrollableTable from './components/inspections/ScrollableTable.vue'
import { isAuthenticated } from './api/tokens.js'
import { useGeneralSettingsStore } from './stores/generalSettings.js'
import { readTokenClaims, useCurrentUser } from './composables/useCurrentUser.js'
import { PERMISSIONS, hasPermission, resolveEffectivePermissions } from './permissions.js'

const app = createApp(App)
const pinia = createPinia()
app.component('ScrollableTable', ScrollableTable)
app.use(pinia)
app.use(router)
app.mount('#app')

function loadGeneralSettings() {
  const store = useGeneralSettingsStore(pinia)
  const claims = readTokenClaims()
  const context = { role: claims?.role, permissions: resolveEffectivePermissions(claims) }
  if (isAuthenticated() && hasPermission(PERMISSIONS.SettingsView, context)) {
    store.loadGeneralSettings()
  } else {
    store.reset()
  }
}

const { load: loadCurrentUser } = useCurrentUser()

function loadAuthenticatedUser(force = false) {
  const claims = readTokenClaims()
  const context = { role: claims?.role, permissions: resolveEffectivePermissions(claims) }
  // /api/users/me requires AccountViewOwnProfile; calling it without that
  // permission returns 403 and redirects the whole app to /access-denied.
  if (isAuthenticated() && hasPermission(PERMISSIONS.AccountViewOwnProfile, context)) {
    loadCurrentUser(force)
  }
}

function refreshAuthenticatedUser() {
  loadGeneralSettings()
  loadAuthenticatedUser(true)
}

window.addEventListener('auth-changed', refreshAuthenticatedUser)
loadGeneralSettings()
loadAuthenticatedUser(true)
