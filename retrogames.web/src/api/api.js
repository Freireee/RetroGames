import axios from 'axios'

// Única instância do Axios do projeto: só este arquivo importa o Axios.
// baseURL '/api': o Vite repassa para a API (proxy), então a origem é a mesma do site.
// withCredentials: o cookie de sessão vai junto em toda requisição.
const api = axios.create({
  baseURL: '/api',
  withCredentials: true,
})

// Rotas em que o 401 é resposta esperada, e não sessão expirada:
// "eu" sem login (visitante) e login com senha errada.
const ROTAS_401_ESPERADO = ['/Autenticacao/eu', '/Autenticacao/login']

// Interceptor de resposta: um 401 de qualquer outra rota significa que a sessão acabou.
// Avisa o resto da aplicação com o evento "sessao:expirada" (o AutenticacaoProvider escuta).
api.interceptors.response.use(
  (resposta) => resposta,
  (erro) => {
    const status = erro.response?.status
    const url = erro.config?.url ?? ''
    if (status === 401 && !ROTAS_401_ESPERADO.some((rota) => url.startsWith(rota))) {
      window.dispatchEvent(new Event('sessao:expirada'))
    }
    return Promise.reject(erro)
  },
)

export default api
