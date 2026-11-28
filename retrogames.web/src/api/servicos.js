import api from './api'

// Uma função por endpoint. Cada uma já devolve o "data" do envelope
// { responseCode, data, errorMessage }: os componentes recebem só os dados.

export const autenticacaoApi = {
  entrar: async (email, senha) => (await api.post('/Autenticacao/login', { email, senha })).data.data,
  cadastrar: async (cliente) => (await api.post('/Autenticacao/cadastrar', cliente)).data.data,
  sair: async () => (await api.post('/Autenticacao/logout')).data.data,
  usuarioAtual: async () => (await api.get('/Autenticacao/eu')).data.data,
}

export const jogoApi = {
  // filtros: { busca, idPlataforma, idGenero, pagina, tamanhoPagina } → query string
  listar: async (filtros) => (await api.get('/Jogo', { params: filtros })).data.data,
  buscarPorId: async (id) => (await api.get(`/Jogo/${id}`)).data.data,
  inserir: async (jogo) => (await api.post('/Jogo', jogo)).data.data,
  alterar: async (id, jogo) => (await api.put(`/Jogo/${id}`, jogo)).data.data,
  desativar: async (id) => (await api.delete(`/Jogo/${id}`)).data.data, // DELETE só desativa (RN03)
}

export const plataformaApi = {
  listar: async () => (await api.get('/Plataforma')).data.data,
  inserir: async (plataforma) => (await api.post('/Plataforma', plataforma)).data.data,
  alterar: async (id, plataforma) => (await api.put(`/Plataforma/${id}`, plataforma)).data.data,
  excluir: async (id) => (await api.delete(`/Plataforma/${id}`)).data.data,
}

export const generoApi = {
  listar: async () => (await api.get('/Genero')).data.data,
}

export const condicaoJogoApi = {
  listar: async () => (await api.get('/CondicaoJogo')).data.data,
}

export const pedidoApi = {
  // itens: [{ idJogo, quantidade }]. O preço não vai: a API usa o do banco.
  criar: async (itens) => (await api.post('/Pedido', { itens })).data.data,
  listarMeus: async () => (await api.get('/Pedido/meus')).data.data,
}
