import { useState } from 'react'
import { Link } from 'react-router-dom'
import { QUANTIDADE_MAXIMA } from '../contexts/CarrinhoProvider'
import { useCarrinho } from '../hooks/useCarrinho'
import { PixelSprite } from './PixelArte'

// Escolha da quantidade e botão "Adicionar ao carrinho" (C03), no detalhe do jogo.
// Jogo esgotado não pode ser adicionado (prevenção de erros).
export default function AdicionarAoCarrinho({ jogo }) {
  const { itens, adicionar } = useCarrinho()
  const [quantidade, setQuantidade] = useState(1)
  const [adicionado, setAdicionado] = useState(false)

  if (jogo.estoque === 0) {
    return (
      <button type="button" className="btn btn-secondary btn-lg" disabled>
        Esgotado
      </button>
    )
  }

  const noCarrinho = itens.find((item) => item.idJogo === jogo.id)?.quantidade ?? 0
  const limite = Math.min(QUANTIDADE_MAXIMA, jogo.estoque)
  const opcoes = Array.from({ length: limite }, (_, indice) => indice + 1)

  function aoAdicionar() {
    adicionar(jogo, quantidade)
    setAdicionado(true)
  }

  return (
    <div>
      <div className="d-flex flex-wrap align-items-end gap-2">
        <div>
          <label htmlFor="quantidade" className="form-label small mb-1">Quantidade</label>
          <select
            id="quantidade"
            className="form-select"
            value={quantidade}
            onChange={(evento) => {
              setQuantidade(Number(evento.target.value))
              setAdicionado(false)
            }}
          >
            {opcoes.map((numero) => (
              <option key={numero} value={numero}>{numero}</option>
            ))}
          </select>
        </div>
        <button type="button" className="btn btn-primary btn-lg" onClick={aoAdicionar} disabled={noCarrinho >= limite}>
          <PixelSprite nome="carrinho" tamanho={22} /> Adicionar ao carrinho
        </button>
      </div>
      <div aria-live="polite" className="mt-2 small">
        {adicionado && (
          <span className="aviso-adicionado">
            <PixelSprite nome="check" tamanho={16} /> Adicionado! <Link to="/carrinho">Ver carrinho</Link> ou{' '}
            <Link to="/">continuar comprando</Link>.
          </span>
        )}
        {!adicionado && noCarrinho > 0 && (
          <span className="text-body-secondary">
            Você já tem {noCarrinho} no carrinho{noCarrinho >= limite ? ' (limite atingido)' : ''}.
          </span>
        )}
      </div>
    </div>
  )
}
