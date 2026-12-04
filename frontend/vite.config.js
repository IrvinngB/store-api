import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// The API runs on the port from Properties/launchSettings.json.
// The proxy keeps requests same-origin in dev, so no CORS setup is needed.
const API_URL = 'http://localhost:5115'

export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      '/api': API_URL,
      '/health': API_URL,
    },
  },
})
