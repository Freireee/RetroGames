import { useCallback, useEffect, useMemo, useState } from 'react'
import { CarrinhoContext } from './carrinhoContext'

const CHAVE = 'retrogames.carrinho'
export const QUANTIDADE_MAXIMA = 10

// Lê o carrinho salvo. O localStorage pode falhar (modo privado, dado corrompido):
// nesse caso, começa vazio em vez de quebrar a tela.
function lerCarrinho() {
  try {
    const salvo = JSON.parse(localStorage.getItem(CHAVE))
    return Array.isArray(salvo) ? salvo : []
  } catch {
    return []
  }
}

// O carrinho (C03) fica só no navegador, no localStorage: a API só fica sabendo da compra
// quando o cliente finaliza o pedido. Não é dado de sessão (o login continua no cookie
// HttpOnly, RS01), e o preço guardado aqui serve só para mostrar: a API usa o do banco.
export default function CarrinhoProvider({ children }) {
  const [itens, setItens] = useState(lerCarrinho)

  // Toda mudança é salva, e o carrinho sobrevive ao F5.
  useEffect(() => {
    try {
      localStorage.setItem(CHAVE, JSON.stringify(itens))
    } catch {
      // Sem localStorage, o carrinho continua funcionando só na memória.
    }
  }, [itens])

  const limiteDo = (jogo) => Math.min(QUANTIDADE_MAXIMA, jogo.estoque)

  const adicionar = useCallback((jogo, quantidade) => {
    setItens((atuais) => {
      const existente = atuais.find((item) => item.idJogo === jogo.id)
      if (existente) {
        return atuais.map((item) =>
          item.idJogo === jogo.id
            ? { ...item, quantidade: Math.min(item.quantidade + quantidade, limiteDo(jogo)), estoque: jogo.estoque }
            : item,
        )
      }
      return [
        ...atuais,
        {
          idJogo: jogo.id,
          nome: jogo.nome,
          nomePlataforma: jogo.nomePlataforma,
          preco: jogo.preco,
          estoque: jogo.estoque,
          quantidade: Math.min(quantidade, limiteDo(jogo)),
        },
      ]
    })
  }, [])

  const alterarQuantidade = useCallback((idJogo, quantidade) => {
    setItens((atuais) =>
      atuais.map((item) =>
        item.idJogo === idJogo
          ? { ...item, quantidade: Math.max(1, Math.min(quantidade, QUANTIDADE_MAXIMA, item.estoque)) }
          : item,
      ),
    )
  }, [])

  const remover = useCallback((idJogo) => {
    setItens((atuais) => atuais.filter((item) => item.idJogo !== idJogo))
  }, [])

  const limpar = useCallback(() => setItens([]), [])

  const valor = useMemo(
    () => ({
      itens,
      quantidadeTotal: itens.reduce((soma, item) => soma + item.quantidade, 0),
      total: itens.reduce((soma, item) => soma + item.preco * item.quantidade, 0),
      adicionar,
      alterarQuantidade,
      remover,
      limpar,
    }),
    [itens, adicionar, alterarQuantidade, remover, limpar],
  )

  return <CarrinhoContext.Provider value={valor}>{children}</CarrinhoContext.Provider>
}
