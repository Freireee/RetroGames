import { PixelSprite } from './PixelArte'

// "Como comprar" em três passos, logo abaixo da vitrine (heurística 10: ajuda quando é útil).
const PASSOS = [
  { sprite: 'cartucho', titulo: 'Escolha o jogo', texto: 'Filtre por plataforma ou gênero e abra o cartucho que quiser.' },
  { sprite: 'carrinho', titulo: 'Coloque no carrinho', texto: 'Escolha a quantidade; o carrinho mostra o total na hora.' },
  { sprite: 'check', titulo: 'Finalize e acompanhe', texto: 'Entre na sua conta, finalize e veja o pedido em Meus pedidos.' },
]

export default function ComoComprar() {
  return (
    <section className="como-comprar" aria-labelledby="como-comprar-titulo">
      <h2 id="como-comprar-titulo" className="visually-hidden">Como comprar</h2>
      <ol className="passos">
        {PASSOS.map((passo, indice) => (
          <li key={passo.titulo} className="passo">
            <span className="passo-numero" aria-hidden="true">{indice + 1}</span>
            <PixelSprite nome={passo.sprite} tamanho={34} />
            <div>
              <strong className="passo-titulo">{passo.titulo}</strong>
              <p className="passo-texto">{passo.texto}</p>
            </div>
          </li>
        ))}
      </ol>
    </section>
  )
}
