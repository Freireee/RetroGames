import { useContext } from 'react'
import { CarrinhoContext } from '../contexts/carrinhoContext'

// Dá às telas acesso a itens, quantidadeTotal, total, adicionar, alterarQuantidade, remover e limpar.
export function useCarrinho() {
  const contexto = useContext(CarrinhoContext)
  if (!contexto) {
    throw new Error('useCarrinho precisa estar dentro do CarrinhoProvider.')
  }
  return contexto
}
