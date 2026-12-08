import { Link, NavLink, Outlet, useNavigate } from 'react-router-dom'
import { useAutenticacao } from '../hooks/useAutenticacao'
import { useCarrinho } from '../hooks/useCarrinho'
import { PixelSprite, PixelTexto } from './PixelArte'

// Moldura comum a todas as páginas: menu, área da página (<Outlet />) e rodapé.
// O menu muda conforme quem está logado. Esconder opções é só usabilidade:
// quem protege de verdade é a API (RS03).
export default function Layout() {
  const { usuario, estaAutenticado, ehAdministrador, sair } = useAutenticacao()
  const { quantidadeTotal } = useCarrinho()
  const navegar = useNavigate()

  async function aoSair() {
    await sair()
    navegar('/')
  }

  return (
    <div className="d-flex flex-column min-vh-100">
      <nav className="navbar navbar-expand-md navbar-dark navbar-retro sticky-top">
        <div className="container">
          <Link className="navbar-brand marca-logo" to="/" aria-label="RetroGames, página inicial">
            <PixelSprite nome="cartucho" tamanho={26} />
            <PixelTexto texto="RetroGames" escala={2.4} cor="#fff7e0" sombra="#e0218a" />
          </Link>
          <button
            className="navbar-toggler"
            type="button"
            data-bs-toggle="collapse"
            data-bs-target="#menuPrincipal"
            aria-controls="menuPrincipal"
            aria-expanded="false"
            aria-label="Abrir menu"
          >
            <span className="navbar-toggler-icon" />
          </button>
          <div className="collapse navbar-collapse" id="menuPrincipal">
            <ul className="navbar-nav me-auto">
              <li className="nav-item">
                <NavLink className="nav-link" to="/" end>
                  Catálogo
                </NavLink>
              </li>
              {estaAutenticado && !ehAdministrador && (
                <li className="nav-item">
                  <NavLink className="nav-link" to="/meus-pedidos">
                    Meus pedidos
                  </NavLink>
                </li>
              )}
              {ehAdministrador && (
                <li className="nav-item dropdown">
                  <button
                    type="button"
                    className="nav-link dropdown-toggle btn btn-link"
                    data-bs-toggle="dropdown"
                    aria-expanded="false"
                  >
                    Administração
                  </button>
                  <ul className="dropdown-menu">
                    <li><NavLink className="dropdown-item" to="/admin/jogos">Jogos</NavLink></li>
                    <li><NavLink className="dropdown-item" to="/admin/plataformas">Plataformas</NavLink></li>
                  </ul>
                </li>
              )}
            </ul>
            <div className="d-flex flex-wrap align-items-center gap-2 py-2 py-md-0">
              {!ehAdministrador && (
                <NavLink className="btn btn-sm botao-carrinho position-relative me-2" to="/carrinho">
                  <PixelSprite nome="carrinho" tamanho={18} /> Carrinho
                  {quantidadeTotal > 0 && (
                    // key muda a cada item: o contador "pula" e o cliente vê que o carrinho mudou
                    <span key={quantidadeTotal} className="position-absolute top-0 start-100 translate-middle badge rounded-pill contador-carrinho">
                      {quantidadeTotal}
                      <span className="visually-hidden"> itens no carrinho</span>
                    </span>
                  )}
                </NavLink>
              )}
              {estaAutenticado ? (
                <>
                  <span className="navbar-text">Olá, {usuario.nome}</span>
                  <button type="button" className="btn btn-sm btn-outline-light" onClick={aoSair}>
                    Sair
                  </button>
                </>
              ) : (
                <NavLink className="btn btn-sm btn-entrar" to="/login">
                  Entrar
                </NavLink>
              )}
            </div>
          </div>
        </div>
      </nav>

      <main className="container py-4 flex-grow-1">
        <Outlet />
      </main>

      <footer className="rodape">
        <div className="rodape-chao" aria-hidden="true" />
        <div className="container py-4 d-flex flex-wrap align-items-center justify-content-between gap-3">
          <PixelTexto texto="RetroGames" escala={2} cor="#fff7e0" sombra="#6f2dbd" />
          <p className="small mb-0">Jogos clássicos para colecionadores · projeto acadêmico</p>
        </div>
      </footer>
    </div>
  )
}
