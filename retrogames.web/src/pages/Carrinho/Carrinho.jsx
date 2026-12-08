import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { pedidoApi } from '../../api/servicos'
import { obterMensagemErro } from '../../api/erros'
import { formatarPreco } from '../../lib/formato'
import { QUANTIDADE_MAXIMA } from '../../contexts/CarrinhoProvider'
import { useCarrinho } from '../../hooks/useCarrinho'
import { EstadoVazio } from '../../components/MensagensEstado'
import CapaJogo from '../../components/CapaJogo'

// Carrinho (C03) e finalização da compra (C04). Os preços aqui são só para o cliente ver:
// a API recalcula tudo com os preços do banco. Só vão para a API o id do jogo e a quantidade.
export default function Carrinho() {
  const { itens, total, alterarQuantidade, remover, limpar } = useCarrinho()
  const navegar = useNavigate()
  const [finalizando, setFinalizando] = useState(false)
  const [erro, setErro] = useState('')

  async function finalizar() {
    setFinalizando(true)
    setErro('')
    try {
      const pedido = await pedidoApi.criar(itens.map((item) => ({ idJogo: item.idJogo, quantidade: item.quantidade })))
      limpar()
      navegar('/meus-pedidos', { state: { pedidoCriado: pedido.id } })
    } catch (falha) {
      // Ex.: "Estoque insuficiente." (409, 111) ou jogo indisponível (400, 110).
      // O carrinho continua como estava: o cliente ajusta e tenta de novo.
      setErro(obterMensagemErro(falha))
    } finally {
      setFinalizando(false)
    }
  }

  if (itens.length === 0) {
    return (
      <>
        <h1 className="h3 marca mb-4">Carrinho</h1>
        <EstadoVazio titulo="Seu carrinho está vazio.">
          <p>Escolha um jogo no catálogo e clique em "Adicionar ao carrinho".</p>
          <Link to="/" className="btn btn-primary">Ver o catálogo</Link>
        </EstadoVazio>
      </>
    )
  }

  return (
    <>
      <h1 className="h3 marca mb-4">Carrinho</h1>

      {erro && <div className="alert alert-danger" role="alert">{erro}</div>}

      <div className="row g-4">
        <div className="col-12 col-lg-8">
          <ul className="list-group lista-carrinho">
            {itens.map((item) => {
              const limite = Math.min(QUANTIDADE_MAXIMA, item.estoque)
              return (
                <li key={item.idJogo} className="list-group-item py-3">
                  <div className="d-flex flex-wrap align-items-center gap-3">
                    <CapaJogo jogo={{ nome: item.nome, nomePlataforma: item.nomePlataforma, idJogo: item.idJogo }} tamanho="mini" />
                    <div className="flex-grow-1">
                      <span className="badge plataforma-badge mb-1">{item.nomePlataforma}</span>
                      <div>
                        <Link to={`/jogos/${item.idJogo}`} className="fw-semibold text-decoration-none">{item.nome}</Link>
                      </div>
                      <div className="small text-body-secondary">{formatarPreco(item.preco)} cada</div>
                    </div>

                    <div className="input-group input-group-sm quantidade" role="group" aria-label={`Quantidade de ${item.nome}`}>
                      <button
                        type="button"
                        className="btn btn-outline-secondary"
                        onClick={() => alterarQuantidade(item.idJogo, item.quantidade - 1)}
                        disabled={item.quantidade <= 1}
                        aria-label="Diminuir"
                      >−</button>
                      <span className="input-group-text bg-white justify-content-center" aria-live="polite">{item.quantidade}</span>
                      <button
                        type="button"
                        className="btn btn-outline-secondary"
                        onClick={() => alterarQuantidade(item.idJogo, item.quantidade + 1)}
                        disabled={item.quantidade >= limite}
                        aria-label="Aumentar"
                      >+</button>
                    </div>

                    <strong className="preco text-end subtotal">{formatarPreco(item.preco * item.quantidade)}</strong>

                    <button type="button" className="btn btn-sm btn-outline-danger" onClick={() => remover(item.idJogo)}>
                      Remover
                    </button>
                  </div>
                </li>
              )
            })}
          </ul>
          <Link to="/" className="btn btn-link px-0 mt-2">← Continuar comprando</Link>
        </div>

        <div className="col-12 col-lg-4">
          <div className="card resumo-pedido">
            <div className="card-body">
              <h2 className="h5">Resumo</h2>
              <dl className="mb-3">
                {itens.map((item) => (
                  <div key={item.idJogo} className="d-flex justify-content-between small">
                    <dt className="fw-normal text-truncate me-2">{item.quantidade}× {item.nome}</dt>
                    <dd className="mb-1">{formatarPreco(item.preco * item.quantidade)}</dd>
                  </div>
                ))}
              </dl>
              <div className="d-flex justify-content-between align-items-baseline border-top pt-2 mb-3">
                <span>Total</span>
                <strong className="preco fs-4">{formatarPreco(total)}</strong>
              </div>
              <button type="button" className="btn btn-primary btn-lg w-100" onClick={finalizar} disabled={finalizando}>
                {finalizando ? 'Finalizando...' : 'Finalizar compra'}
              </button>
              <p className="small text-body-secondary mt-2 mb-0">O pedido começa como Pendente.</p>
            </div>
          </div>
        </div>
      </div>
    </>
  )
}
