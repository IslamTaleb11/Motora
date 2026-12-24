import vue from '@vitejs/plugin-vue'
import tailwindcss from '@tailwindcss/vite'
import { defineConfig, loadEnv } from 'vite'

// https://vite.dev/config/
export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd(), '')
  // Backend URL, e.g. https://motora-backend-1kib.onrender.com
  // Set in .env as VITE_API_URL=https://motora-backend-1kib.onrender.com
  const apiUrl = env.VITE_API_URL || 'https://motora-backend-1kib.onrender.com'

  return {
    plugins: [vue(), tailwindcss()],
    server: {
      port: 5173,
      proxy: {
        // Proxy /api -> ASP.NET Core to avoid CORS in dev.
        // Usage: fetch('/api/weatherforecast') instead of full URL.
        '/api': {
          target: apiUrl,
          changeOrigin: true,
          secure: false,
        },
      },
    },
  }
})
