import { defineConfig, loadEnv } from 'vite'
import vue from '@vitejs/plugin-vue'

export default defineConfig(({ mode }) => ({
  plugins: [vue()],
  server: {
    proxy: {
      '/api': loadEnv(mode, process.cwd(), 'VITE_API_BASE_URL').VITE_API_BASE_URL || 'http://localhost:5000',
    },
  },
}))
