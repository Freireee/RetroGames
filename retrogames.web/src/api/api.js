import axios from 'axios'

// Única instância do Axios do projeto: só este arquivo importa o Axios.
// baseURL '/api': o Vite repassa para a API (proxy), então a origem é a mesma do site.
// withCredentials: o cookie de sessão vai junto em toda requisição.
const api = axios.create({
  baseURL: '/api',
  withCredentials: true,
})

export default api
