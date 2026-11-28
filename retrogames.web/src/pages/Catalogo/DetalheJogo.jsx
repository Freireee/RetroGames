import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { jogoApi } from '../../api/servicos'
import { obterMensagemErro } from '../../api/erros'
import { formatarPreco } from '../../lib/formato'
import { Carregando, MensagemErro } from '../../components/MensagensEstado'
import AdicionarAoCarrinho from '../../components/AdicionarAoCarrinho'
import CapaJogo from '../../components/CapaJogo'

// Página de um jogo, no endereço /jogos/:id. O id vem da rota (useParams).
// Jogo inexistente ou inativo: a API responde 404 (código 103) e a tela mostra a mensagem.
export default function DetalheJogo() {
  const { id } = useParams()
  const [jogo, setJogo] = useState(null)
  const [carregando, setCarregando] = useState(true)
  const [erro, setErro] = useState('')
  const [tentativa, setTentativa] = useState(0)

  useEffect(() => {
    let cancelado = false
    setCarregando(true)
    setErro('')

    jogoApi
      .buscarPorId(id)
      .then((dados) => !cancelado && setJogo(dados))
      .catch((falha) => !cancelado && setErro(obterMensagemErro(falha)))
      .finally(() => !cancelado && setCarregando(false))

    return () => {
      cancelado = true
    }
  }, [id, tentativa])

  const voltar = (
    <Link to="/" className="btn btn-link px-0 mb-3">
      ← Voltar ao catálogo
    </Link>
  )

  if (carregando) {
    return <>{voltar}<Carregando texto="Carregando jogo..." /></>
  }

  if (erro) {
    return (
      <>
        {voltar}
        <MensagemErro mensagem={erro} aoTentarNovamente={() => setTentativa((valor) => valor + 1)} />
      </>
    )
  }

  const esgotado = jogo.estoque === 0

  return (
    <>
      {voltar}
      <article className="card detalhe-jogo overflow-hidden">
        <div className="row g-0">
        <div className="col-12 col-md-5">
          <CapaJogo jogo={jogo} grande />
        </div>
        <div className="col-12 col-md-7">
        <div className="card-body p-4">
          <span className="badge plataforma-badge mb-2">{jogo.nomePlataforma}</span>
          <h1 className="h3 marca">{jogo.nome}</h1>

          <dl className="row mt-3 mb-0">
            <dt className="col-5 col-sm-3">Ano</dt>
            <dd className="col-7 col-sm-9">{jogo.anoLancamento}</dd>
            <dt className="col-5 col-sm-3">Condição</dt>
            <dd className="col-7 col-sm-9">{jogo.descricaoCondicao}</dd>
            <dt className="col-5 col-sm-3">Gêneros</dt>
            <dd className="col-7 col-sm-9">{jogo.generos.map((genero) => genero.nome).join(', ')}</dd>
            <dt className="col-5 col-sm-3">Estoque</dt>
            <dd className="col-7 col-sm-9">
              {esgotado ? <span className="badge text-bg-secondary">Esgotado</span> : `${jogo.estoque} unidade(s)`}
            </dd>
          </dl>

          {/* Descrição é opcional: sem ela, nada aparece (nunca "null"). */}
          {jogo.descricao && <p className="mt-3 mb-0">{jogo.descricao}</p>}

          <p className="preco display-6 mt-4 mb-3">{formatarPreco(jogo.preco)}</p>
          <AdicionarAoCarrinho jogo={jogo} />
        </div>
        </div>
        </div>
      </article>
    </>
  )
}
