import { Link, NavLink, Outlet } from 'react-router-dom'

// Moldura comum a todas as páginas: menu, área da página (<Outlet />) e rodapé.
// Os links usam Link/NavLink: trocar de página não recarrega o site (SPA).
export default function Layout() {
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
            </ul>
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
