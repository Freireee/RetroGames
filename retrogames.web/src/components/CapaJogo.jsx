// "Capa" desenhada para cada jogo: o catálogo não tem imagens próprias, então cada
// plataforma ganha uma cor fixa, calculada a partir do nome (mesma plataforma, mesma cor).
const PALETA = ['#6f2dbd', '#e0218a', '#00a6b4', '#f2994a', '#2d9c62', '#3d5af1', '#c0392b', '#8e44ad']

function corDaPlataforma(nome = '') {
  const soma = [...nome].reduce((total, letra) => total + letra.charCodeAt(0), 0)
  return PALETA[soma % PALETA.length]
}

export default function CapaJogo({ jogo, grande = false }) {
  const cor = corDaPlataforma(jogo.nomePlataforma)
  return (
    <div
      className={`capa-jogo ${grande ? 'capa-jogo-grande' : ''}`}
      style={{ '--cor-capa': cor }}
      aria-hidden="true"
    >
      <span className="capa-icone">🎮</span>
      <span className="capa-plataforma">{jogo.nomePlataforma}</span>
    </div>
  )
}
