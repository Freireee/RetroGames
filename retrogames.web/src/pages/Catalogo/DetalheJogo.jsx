import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { jogoApi } from '../../api/servicos'
import { obterMensagemErro } from '../../api/erros'
import { formatarPreco } from '../../lib/formato'
import { Carregando, MensagemErro } from '../../components/MensagensEstado'
import AdicionarAoCarrinho from '../../components/AdicionarAoCarrinho'
import CapaJogo from '../../components/CapaJogo'
import { corDaPlataforma } from '../../lib/pixelArte'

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
  const ultimas = !esgotado && jogo.estoque <= 2

  return (
    <>
      {voltar}
      <article className="detalhe-jogo" style={{ '--cor-cartucho': corDaPlataforma(jogo.nomePlataforma) }}>
        <div className="detalhe-capa">
          <div className={`cartucho cartucho-grande ${esgotado ? 'cartucho-esgotado' : ''}`}>
            <div className="cartucho-topo" aria-hidden="true" />
            <div className="cartucho-rotulo">
              <CapaJogo jogo={jogo} grande />
            </div>
            {esgotado && <span className="selo selo-esgotado">Esgotado</span>}
          </div>
        </div>

        <div className="detalhe-info">
          <span className="plataforma-badge">{jogo.nomePlataforma}</span>
          <h1 className="detalhe-nome">{jogo.nome}</h1>

          <ul className="lista-fichas">
            <li><span>Ano</span>{jogo.anoLancamento}</li>
            <li><span>Condição</span>{jogo.descricaoCondicao}</li>
            <li><span>Gêneros</span>{jogo.generos.map((genero) => genero.nome).join(', ')}</li>
          </ul>

          {/* Descrição é opcional: sem ela, nada aparece (nunca "null"). */}
          {jogo.descricao && <p className="detalhe-descricao">{jogo.descricao}</p>}

          <div className="detalhe-compra">
            <div className="d-flex flex-wrap align-items-center gap-3 mb-3">
              <strong className="etiqueta-preco etiqueta-grande">{formatarPreco(jogo.preco)}</strong>
              <span className={`estoque ${esgotado ? 'estoque-zero' : ultimas ? 'estoque-baixo' : ''}`}>
                {esgotado
                  ? 'Esgotado'
                  : jogo.estoque === 1
                    ? 'Última unidade!'
                    : ultimas
                      ? `Só restam ${jogo.estoque} unidades`
                      : `${jogo.estoque} unidades em estoque`}
              </span>
            </div>
            <AdicionarAoCarrinho jogo={jogo} />
          </div>
        </div>
      </article>
    </>
  )
}
