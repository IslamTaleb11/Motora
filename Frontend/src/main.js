import { createApp } from 'vue'
import { createPinia } from 'pinia'
import './style.css'
import App from './App.vue'
import router from './router'
import ScrollableTable from './components/inspections/ScrollableTable.vue'
import { isAuthenticated } from './api/tokens.js'
import { useGeneralSettingsStore } from './stores/generalSettings.js'

const app = createApp(App)
const pinia = createPinia()
app.component('ScrollableTable', ScrollableTable)
app.use(pinia)
app.use(router)
app.mount('#app')

function loadGeneralSettings() {
  const store = useGeneralSettingsStore(pinia)
  if (isAuthenticated()) store.loadGeneralSettings()
  else store.reset()
}

window.addEventListener('auth-changed', loadGeneralSettings)
loadGeneralSettings()
