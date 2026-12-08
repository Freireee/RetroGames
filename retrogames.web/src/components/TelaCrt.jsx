import { caminhoDoTexto, camadasDoSprite } from '../lib/pixelArte'

// Ilustração da vitrine: uma TV de tubo ligada na "tela de título" da loja.
// Tudo é SVG desenhado aqui (nada de imagem externa). Decorativa: aria-hidden.
export default function TelaCrt() {
  const titulo = caminhoDoTexto('RETROGAMES')
  const aperte = caminhoDoTexto('PRESS START')
  // Centraliza os textos na tela (x de 52 a 248, largura 196).
  const escalaTitulo = 2.6
  const xTitulo = 150 - (titulo.largura * escalaTitulo) / 2
  const escalaAperte = 1.6
  const xAperte = 150 - (aperte.largura * escalaAperte) / 2

  return (
    <svg className="tela-crt" viewBox="0 0 360 290" role="presentation" aria-hidden="true" focusable="false">
      <defs>
        <clipPath id="crt-tela">
          <rect x="52" y="78" width="196" height="146" rx="18" />
        </clipPath>
        <linearGradient id="crt-ceu" x1="0" y1="0" x2="0" y2="1">
          <stop offset="0" stopColor="#0b2545" />
          <stop offset="1" stopColor="#1aa6b7" />
        </linearGradient>
        <pattern id="crt-linhas" width="4" height="4" patternUnits="userSpaceOnUse">
          <rect width="4" height="2" fill="rgba(0,0,0,0.22)" />
        </pattern>
        <linearGradient id="crt-brilho" x1="0" y1="0" x2="1" y2="1">
          <stop offset="0" stopColor="rgba(255,255,255,0.28)" />
          <stop offset="0.45" stopColor="rgba(255,255,255,0)" />
        </linearGradient>
      </defs>

      {/* Antena */}
      <path d="M180 48 L132 6 M180 48 L232 10" stroke="#3a3448" strokeWidth="5" strokeLinecap="round" />
      <circle cx="132" cy="6" r="5" fill="#e0218a" />
      <circle cx="232" cy="10" r="5" fill="#00c2d1" />

      {/* Gabinete, sombra e pés */}
      <rect x="28" y="54" width="312" height="214" rx="28" fill="#0e0c14" opacity="0.35" transform="translate(8 10)" />
      <rect x="28" y="50" width="312" height="214" rx="28" fill="#2c2738" />
      <rect x="28" y="50" width="312" height="18" rx="9" fill="#3a3448" />
      <rect x="70" y="262" width="34" height="14" rx="4" fill="#1b1726" />
      <rect x="264" y="262" width="34" height="14" rx="4" fill="#1b1726" />

      {/* Moldura da tela */}
      <rect x="40" y="66" width="220" height="170" rx="26" fill="#0e0c14" />

      {/* Cena dentro da tela */}
      <g clipPath="url(#crt-tela)" shapeRendering="crispEdges">
        <rect x="52" y="78" width="196" height="146" fill="url(#crt-ceu)" />
        {/* Nuvens */}
        <path d="M62 92h16v-4h9v4h7v5h-32z M196 90h14v-4h11v4h9v5h-34z" fill="#fff7e0" opacity="0.9" />
        {/* Morros */}
        <path d="M52 196h20v-12h16v-10h20v10h14v12h24v-18h18v-8h22v8h16v18h46v28h-196z" fill="#2f9d4a" />
        {/* Chão de tijolos */}
        <rect x="52" y="200" width="196" height="24" fill="#a0622d" />
        <path
          d="M52 200h196v2h-196z M52 211h196v2h-196z M70 202v9h2v-9z M110 202v9h2v-9z M150 202v9h2v-9z M190 202v9h2v-9z M230 202v9h2v-9z M90 213v11h2v-11z M130 213v11h2v-11z M170 213v11h2v-11z M210 213v11h2v-11z"
          fill="#5e3517"
        />
        {/* Personagem genérico: um cartucho com olhos, pulando */}
        <g className="crt-pulo" transform="translate(206 170) scale(2)">
          {camadasDoSprite('cartucho').map((camada) => (
            <path key={camada.cor} d={camada.d} fill={camada.cor} />
          ))}
        </g>
        {/* Moedas flutuando */}
        {[92, 112, 132].map((x) => (
          <g key={x} transform={`translate(${x} 158) scale(2)`}>
            <path d="M1 0h2v1h1v4h-1v1h-2v-1h-1v-4h1z" fill="#1b1726" />
            <path d="M1 1h2v4h-2z" fill="#ffd23f" />
          </g>
        ))}
        {/* Título e "PRESS START" */}
        <g transform={`translate(${xTitulo + 2.6} 102.6) scale(${escalaTitulo})`}>
          <path d={titulo.d} fill="#1b1726" />
        </g>
        <g transform={`translate(${xTitulo} 100) scale(${escalaTitulo})`}>
          <path d={titulo.d} fill="#ffd23f" />
        </g>
        <g className="crt-pisca" transform={`translate(${xAperte} 140) scale(${escalaAperte})`}>
          <path d={aperte.d} fill="#fff7e0" />
        </g>
        <rect x="52" y="78" width="196" height="146" fill="url(#crt-linhas)" />
        <rect x="52" y="78" width="196" height="146" fill="url(#crt-brilho)" />
      </g>

      {/* Painel lateral: botões e alto-falante */}
      <circle cx="300" cy="104" r="17" fill="#1b1726" />
      <rect x="298" y="90" width="4" height="12" rx="2" fill="#c9c6d6" />
      <circle cx="300" cy="150" r="13" fill="#1b1726" />
      <rect x="298" y="140" width="4" height="9" rx="2" fill="#c9c6d6" transform="rotate(40 300 150)" />
      {[184, 194, 204, 214].map((y) => (
        <rect key={y} x="280" y={y} width="40" height="4" rx="2" fill="#1b1726" />
      ))}
      <circle cx="300" cy="238" r="4" fill="#3fbf5f" className="crt-led" />
    </svg>
  )
}
