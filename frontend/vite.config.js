import { defineConfig, loadEnv } from 'vite'
import vue from '@vitejs/plugin-vue'

export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd(), 'VITE_')
  if (env.VITE_USE_MOCK === 'true') {
    throw new Error('Для сквозной сборки установите VITE_USE_MOCK=false в frontend/.env.')
  }
  return {
    plugins: [vue()],
    server: { port: 5173, strictPort: true },
  }
})
