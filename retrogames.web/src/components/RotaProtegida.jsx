import { Navigate, Outlet, useLocation } from 'react-router-dom'
import { useAutenticacao } from '../hooks/useAutenticacao'
import { Carregando } from './MensagensEstado'

// Protege rotas no front-end. Isso só melhora a navegação: leva o visitante ao login em vez
// de mostrar uma tela que não funciona. Quem protege de verdade é a API (401/403, RS03).
export default function RotaProtegida({ somenteAdministrador = false }) {
  const { carregando, estaAutenticado, ehAdministrador } = useAutenticacao()
  const local = useLocation()

  // Enquanto o "eu" não responde, ainda não se sabe quem é: no F5, não manda ao login à toa.
  if (carregando) {
    return <Carregando texto="Verificando sessão..." />
  }

  if (!estaAutenticado) {
    const voltarPara = encodeURIComponent(local.pathname + local.search)
    return <Navigate to={`/login?voltarPara=${voltarPara}`} replace />
  }

  if (somenteAdministrador && !ehAdministrador) {
    return <Navigate to="/" replace />
  }

  return <Outlet />
}
