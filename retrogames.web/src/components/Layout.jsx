import { Link, NavLink, Outlet, useNavigate } from 'react-router-dom'
import { useAutenticacao } from '../hooks/useAutenticacao'
import { useCarrinho } from '../hooks/useCarrinho'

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
          <Link className="navbar-brand marca" to="/">
            <span aria-hidden="true">▶</span> RetroGames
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
                <NavLink className="btn btn-sm btn-outline-light position-relative me-2" to="/carrinho">
                  🛒 Carrinho
                  {quantidadeTotal > 0 && (
                    <span className="position-absolute top-0 start-100 translate-middle badge rounded-pill contador-carrinho">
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
                <NavLink className="btn btn-sm btn-light" to="/login">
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

      <footer className="rodape py-3">
        <div className="container small text-center">
          RetroGames · jogos clássicos para colecionadores
        </div>
      </footer>
    </div>
  )
}
