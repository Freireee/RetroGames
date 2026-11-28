import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// Servidor de desenvolvimento na porta 5173. Tudo que começa com /api é repassado (proxy)
// para a API na porta 5080. Para o navegador, front-end e API têm a mesma origem
// (localhost:5173): não precisa de CORS, e o cookie SameSite=Strict funciona.
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    strictPort: true,
    proxy: {
      '/api': 'http://localhost:5080',
    },
  },
})
