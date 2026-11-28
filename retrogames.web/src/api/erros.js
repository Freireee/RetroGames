// Transforma uma falha do Axios numa mensagem para o usuário.
export function obterMensagemErro(erro) {
  // Sem resposta: a API está fora do ar ou a rede caiu.
  if (!erro?.response) {
    return 'Não foi possível conectar ao servidor.'
  }
  // Com resposta: a API sempre manda o envelope, com a mensagem pronta em errorMessage.
  return erro.response.data?.errorMessage ?? 'Ocorreu um erro inesperado. Tente novamente mais tarde.'
}
