import { Link } from 'react-router-dom'
import { formatarPreco } from '../lib/formato'
import { corDaPlataforma } from '../lib/pixelArte'
import CapaJogo from './CapaJogo'

// Cartão de um jogo no catálogo, desenhado como um cartucho: a cor é a da plataforma,
// o rótulo tem a capa, o nome e os detalhes, e a base tem o preço.
// Só recebe dados por props: não busca nada sozinho.
export default function CardJogo({ jogo }) {
  const esgotado = jogo.estoque === 0
  const ultimas = !esgotado && jogo.estoque <= 2

  return (
    <article className={`cartucho ${esgotado ? 'cartucho-esgotado' : ''}`} style={{ '--cor-cartucho': corDaPlataforma(jogo.nomePlataforma) }}>
      <div className="cartucho-topo" aria-hidden="true" />
      <div className="cartucho-rotulo">
        <CapaJogo jogo={jogo} />
        <div className="rotulo-texto">
          <span className="plataforma-badge">{jogo.nomePlataforma}</span>
          <h2 className="cartucho-nome">{jogo.nome}</h2>
          <p className="cartucho-meta">
            {jogo.anoLancamento} · {jogo.descricaoCondicao}
          </p>
          <p className="cartucho-generos">{jogo.generos.join(' · ')}</p>
        </div>
      </div>
      <div className="cartucho-base">
        <strong className="etiqueta-preco">{formatarPreco(jogo.preco)}</strong>
        {/* stretched-link: o cartucho inteiro vira o link */}
        <Link className="cartucho-link stretched-link" to={`/jogos/${jogo.id}`}>
          Ver jogo<span className="visually-hidden">: {jogo.nome}</span>
        </Link>
      </div>
      {esgotado && <span className="selo selo-esgotado">Esgotado</span>}
      {ultimas && <span className="selo selo-ultimas">Últimas unidades</span>}
    </article>
  )
}
