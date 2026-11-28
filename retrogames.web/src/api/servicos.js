import api from './api'

// Uma função por endpoint. Cada uma já devolve o "data" do envelope
// { responseCode, data, errorMessage }: os componentes recebem só os dados.

export const autenticacaoApi = {
  entrar: async (email, senha) => (await api.post('/Autenticacao/login', { email, senha })).data.data,
  sair: async () => (await api.post('/Autenticacao/logout')).data.data,
  usuarioAtual: async () => (await api.get('/Autenticacao/eu')).data.data,
}

export const jogoApi = {
  // filtros: { busca, idPlataforma, idGenero, pagina, tamanhoPagina } → query string
  listar: async (filtros) => (await api.get('/Jogo', { params: filtros })).data.data,
  buscarPorId: async (id) => (await api.get(`/Jogo/${id}`)).data.data,
}

export const plataformaApi = {
  listar: async () => (await api.get('/Plataforma')).data.data,
}

export const generoApi = {
  listar: async () => (await api.get('/Genero')).data.data,
}

export const condicaoJogoApi = {
  listar: async () => (await api.get('/CondicaoJogo')).data.data,
}
