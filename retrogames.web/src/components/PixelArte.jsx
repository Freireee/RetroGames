import { caminhoDoTexto, camadasDoSprite } from '../lib/pixelArte'

// Texto em letras de pixel (logotipo, "PRESS START", "GAME OVER"). É decorativo:
// quem usa coloca o texto de verdade num aria-label ou num elemento visível ao lado.
export function PixelTexto({ texto, escala = 3, cor = 'currentColor', sombra, className = '' }) {
  const { d, largura } = caminhoDoTexto(texto)
  const deslocamento = sombra ? 1 : 0
  return (
    <svg
      className={`pixel ${className}`}
      width={(largura + deslocamento) * escala}
      height={(7 + deslocamento) * escala}
      viewBox={`0 0 ${largura + deslocamento} ${7 + deslocamento}`}
      aria-hidden="true"
      focusable="false"
    >
      {sombra && <path d={d} fill={sombra} transform="translate(1 1)" />}
      <path d={d} fill={cor} />
    </svg>
  )
}

// Desenho 10x10 (espada, baú, carrinho...). Também decorativo.
export function PixelSprite({ nome, tamanho = 20, className = '' }) {
  return (
    <svg
      className={`pixel ${className}`}
      width={tamanho}
      height={tamanho}
      viewBox="0 0 10 10"
      aria-hidden="true"
      focusable="false"
    >
      {camadasDoSprite(nome).map((camada) => (
        <path key={camada.cor} d={camada.d} fill={camada.cor} />
      ))}
    </svg>
  )
}
