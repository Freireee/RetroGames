import { Link } from 'react-router-dom'

export default function NaoEncontrada() {
  return (
    <div className="text-center my-5">
      <p className="display-4 marca">404</p>
      <h1 className="h4">Página não encontrada</h1>
      <p className="text-body-secondary">O endereço digitado não existe.</p>
      <Link className="btn btn-primary" to="/">Voltar ao catálogo</Link>
    </div>
  )
}
