// Transforma uma falha do Axios numa mensagem para o usuário.
export function obterMensagemErro(erro) {
  // Sem resposta: a API está fora do ar ou a rede caiu.
  if (!erro?.response) {
    return 'Não foi possível conectar ao servidor.'
  }
  // Com resposta: a API sempre manda o envelope, com a mensagem pronta em errorMessage.
  return erro.response.data?.errorMessage ?? 'Ocorreu um erro inesperado. Tente novamente mais tarde.'
}

// Falha de validação (400, responseCode 3): a API manda os erros por campo em data,
// como { nome: ["Informe o nome."] }. Devolve { campo: mensagem }; nos demais casos, {}.
export function obterErrosDosCampos(erro) {
  const envelope = erro?.response?.data
  if (envelope?.responseCode !== 3 || !envelope.data) {
    return {}
  }
  return Object.fromEntries(
    Object.entries(envelope.data).map(([campo, mensagens]) => [campo, mensagens[0]]),
  )
}
