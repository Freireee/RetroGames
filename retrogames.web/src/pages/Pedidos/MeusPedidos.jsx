import { useEffect, useState } from 'react'
import { Link, useLocation } from 'react-router-dom'
import { pedidoApi } from '../../api/servicos'
import { obterMensagemErro } from '../../api/erros'
import { formatarDataHora, formatarPreco } from '../../lib/formato'
import { Carregando, EstadoVazio, MensagemErro } from '../../components/MensagensEstado'

const CORES_SITUACAO = {
  Pendente: 'text-bg-warning',
  Pago: 'text-bg-info',
  Enviado: 'text-bg-success',
  Cancelado: 'text-bg-secondary',
}

// Meus pedidos (C05): só os pedidos do cliente logado, do mais recente para o mais antigo.
export default function MeusPedidos() {
  const local = useLocation()
  const pedidoCriado = local.state?.pedidoCriado
  const [pedidos, setPedidos] = useState([])
  const [carregando, setCarregando] = useState(true)
  const [erro, setErro] = useState('')
  const [tentativa, setTentativa] = useState(0)

  useEffect(() => {
    let cancelado = false
    setCarregando(true)
    setErro('')
    pedidoApi
      .listarMeus()
      .then((dados) => !cancelado && setPedidos(dados))
      .catch((falha) => !cancelado && setErro(obterMensagemErro(falha)))
      .finally(() => !cancelado && setCarregando(false))
    return () => {
      cancelado = true
    }
  }, [tentativa])

  return (
    <>
      <h1 className="h3 marca mb-4">Meus pedidos</h1>

      {pedidoCriado && (
        <div className="alert alert-success aviso-compra" role="status">
          🎉 Compra finalizada! Seu pedido nº {pedidoCriado} foi registrado.
        </div>
      )}

      {carregando && <Carregando texto="Carregando pedidos..." />}
      {!carregando && erro && <MensagemErro mensagem={erro} aoTentarNovamente={() => setTentativa((v) => v + 1)} />}
      {!carregando && !erro && pedidos.length === 0 && (
        <EstadoVazio titulo="Você ainda não fez nenhum pedido.">
          <p>Que tal começar por um clássico?</p>
          <Link to="/" className="btn btn-primary">Ver o catálogo</Link>
        </EstadoVazio>
      )}

      {!carregando && !erro && pedidos.length > 0 && (
        <div className="d-flex flex-column gap-3">
          {pedidos.map((pedido) => (
            <article key={pedido.id} className={`card pedido ${pedido.id === pedidoCriado ? 'pedido-novo' : ''}`}>
              <div className="card-header bg-white d-flex flex-wrap justify-content-between align-items-center gap-2">
                <div>
                  <strong>Pedido nº {pedido.id}</strong>
                  <span className="text-body-secondary small ms-2">{formatarDataHora(pedido.data)}</span>
                </div>
                <span className={`badge ${CORES_SITUACAO[pedido.descricaoSituacaoPedido] ?? 'text-bg-light'}`}>
                  {pedido.descricaoSituacaoPedido}
                </span>
              </div>
              <div className="card-body">
                <div className="table-responsive">
                  <table className="table table-sm align-middle mb-0">
                    <thead>
                      <tr>
                        <th scope="col">Jogo</th>
                        <th scope="col" className="text-end">Qtd.</th>
                        <th scope="col" className="text-end">Preço pago</th>
                        <th scope="col" className="text-end">Subtotal</th>
                      </tr>
                    </thead>
                    <tbody>
                      {pedido.itens.map((item) => (
                        <tr key={item.idJogo}>
                          <td>{item.nomeJogo}</td>
                          <td className="text-end">{item.quantidade}</td>
                          <td className="text-end">{formatarPreco(item.precoUnitario)}</td>
                          <td className="text-end">{formatarPreco(item.subtotal)}</td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              </div>
              <div className="card-footer bg-white text-end">
                Total: <strong className="preco">{formatarPreco(pedido.total)}</strong>
              </div>
            </article>
          ))}
        </div>
      )}
    </>
  )
}
