import { Link } from 'react-router-dom'
import { formatarPreco } from '../lib/formato'
import CapaJogo from './CapaJogo'

// Cartão de um jogo no catálogo. Só recebe dados por props: não busca nada sozinho.
export default function CardJogo({ jogo }) {
  const esgotado = jogo.estoque === 0

  return (
    <article className="card h-100 card-jogo">
      <CapaJogo jogo={jogo} />
      <div className="card-body d-flex flex-column">
        <span className="badge plataforma-badge align-self-start mb-2">{jogo.nomePlataforma}</span>
        <h2 className="h6 card-title">{jogo.nome}</h2>
        <p className="small text-body-secondary mb-2">
          {jogo.anoLancamento} · {jogo.descricaoCondicao}
        </p>
        <p className="small mb-3">{jogo.generos.join(', ')}</p>
        <div className="mt-auto d-flex align-items-center justify-content-between">
          <strong className="preco">{formatarPreco(jogo.preco)}</strong>
          {esgotado && <span className="badge text-bg-secondary">Esgotado</span>}
        </div>
      </div>
      <div className="card-footer bg-transparent border-0 pt-0">
        {/* stretched-link: o cartão inteiro vira o link */}
        <Link className="btn btn-outline-primary btn-sm w-100 stretched-link" to={`/jogos/${jogo.id}`}>
          Ver detalhes
        </Link>
      </div>
    </article>
  )
}
