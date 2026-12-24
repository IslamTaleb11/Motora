<template>
  <section>
    <h1>API Test</h1>
    <p>
      Tries <code>GET {{ endpoint }}</code> on your ASP.NET Core backend.
      Default template endpoint is <code>/weatherforecast</code>.
    </p>

    <div class="row">
      <input v-model="endpoint" placeholder="/weatherforecast" />
      <button @click="load" :disabled="loading">
        {{ loading ? 'Loading…' : 'Fetch' }}
      </button>
    </div>

    <p v-if="error" class="error">Error: {{ error }}</p>
    <pre v-if="data">{{ JSON.stringify(data, null, 2) }}</pre>
  </section>
</template>

<script setup>
import { ref } from 'vue'
import http from '../api/http.js'

const endpoint = ref('/weatherforecast')
const data = ref(null)
const error = ref('')
const loading = ref(false)

async function load() {
  loading.value = true
  error.value = ''
  data.value = null
  try {
    // http.baseURL already ends with /api, so strip leading /api if user typed it
    const path = endpoint.value.replace(/^\/api/, '') || '/'
    const res = await http.get(path.startsWith('/') ? path : `/${path}`)
    data.value = res.data
  } catch (e) {
    error.value =
      e.response?.data?.title ||
      e.response?.data?.message ||
      JSON.stringify(e.response?.data) ||
      e.message
  } finally {
    loading.value = false
  }
}

load()
</script>

<style scoped>
.row {
  display: flex;
  gap: 0.5rem;
  margin: 1rem 0;
}
input {
  flex: 1;
  padding: 0.5rem;
}
.error {
  color: #c00;
}
pre {
  background: #f4f4f4;
  padding: 1rem;
  border-radius: 8px;
  overflow: auto;
  text-align: left;
}
</style>
