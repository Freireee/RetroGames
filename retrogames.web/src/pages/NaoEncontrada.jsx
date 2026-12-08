import { Link } from 'react-router-dom'
import { PixelTexto } from '../components/PixelArte'

// Rota inexistente: uma tela de "fim de jogo", com saída fácil de volta ao catálogo.
export default function NaoEncontrada() {
  return (
    <div className="fim-de-jogo text-center">
      <PixelTexto texto="Game over" escala={7} cor="#ffd23f" sombra="#e0218a" className="mw-100 h-auto" />
      <h1 className="h4 mt-4">Página não encontrada (erro 404)</h1>
      <p className="text-body-secondary">O endereço digitado não existe. Quer continuar?</p>
      <Link className="btn btn-primary btn-lg" to="/">Continuar no catálogo</Link>
    </div>
  )
}
