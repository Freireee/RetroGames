import { camadasDoSprite, corDaPlataforma, escurecer, semente, spriteDosGeneros } from '../lib/pixelArte'

// "Capa" em pixel-art desenhada para cada jogo: o catálogo não tem imagens próprias.
// A cor vem da plataforma (mesma plataforma, mesma cor) e o desenho vem do gênero
// (Luta → luva, Corrida → bandeira...). As estrelas do céu mudam de jogo para jogo.
// tamanho: 'mini' (carrinho), 'cartao' (catálogo) ou 'grande' (detalhe).
export default function CapaJogo({ jogo, grande = false, tamanho }) {
  const formato = tamanho ?? (grande ? 'grande' : 'cartao')
  const cor = corDaPlataforma(jogo.nomePlataforma)
  const sprite = spriteDosGeneros(jogo.generos)
  const sorteio = semente(jogo.nome)
  const estrelas = Array.from({ length: 7 }, () => ({ x: Math.floor(sorteio() * 32), y: Math.floor(sorteio() * 9) }))
  const idGradiente = `ceu-${(jogo.id ?? jogo.idJogo ?? jogo.nome ?? 'jogo').toString().replace(/[^a-z0-9]/gi, '')}`

  return (
    <div className={`capa-jogo capa-${formato}`} style={{ '--cor-capa': cor }} aria-hidden="true">
      <svg viewBox="0 0 32 20" preserveAspectRatio="xMidYMid slice" shapeRendering="crispEdges" focusable="false">
        <defs>
          <linearGradient id={idGradiente} x1="0" y1="0" x2="0" y2="1">
            <stop offset="0" stopColor={escurecer(cor, 0.55)} />
            <stop offset="1" stopColor={cor} />
          </linearGradient>
        </defs>
        <rect width="32" height="20" fill={`url(#${idGradiente})`} />
        {estrelas.map((estrela, indice) => (
          <rect key={indice} x={estrela.x} y={estrela.y} width="1" height="1" fill="#fff7e0" opacity="0.8" />
        ))}
        {/* Montanhas em degraus e chão */}
        <path
          d="M0 15h3v-2h3v-2h2v-2h2v2h3v2h2v-3h2v-2h2v2h2v3h3v-2h2v2h2v2h4v5h-32z"
          fill={escurecer(cor, 0.4)}
        />
        <rect y="16" width="32" height="4" fill={escurecer(cor, 0.65)} />
        <rect y="16" width="32" height="1" fill={escurecer(cor, 0.25)} />
        {/* Desenho do gênero, centralizado */}
        <g transform="translate(11 5)">
          {camadasDoSprite(sprite).map((camada) => (
            <path key={camada.cor} d={camada.d} fill={camada.cor} />
          ))}
        </g>
      </svg>
    </div>
  )
}
