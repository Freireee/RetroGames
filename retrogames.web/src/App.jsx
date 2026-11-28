import { Route, Routes } from 'react-router-dom'
import Layout from './components/Layout'
import RotaProtegida from './components/RotaProtegida'
import FormularioJogo from './pages/Administracao/FormularioJogo'
import Jogos from './pages/Administracao/Jogos'
import Plataforma from './pages/Auxiliares/Plataforma'
import Cadastro from './pages/Cadastro/Cadastro'
import Carrinho from './pages/Carrinho/Carrinho'
import Catalogo from './pages/Catalogo/Catalogo'
import DetalheJogo from './pages/Catalogo/DetalheJogo'
import Login from './pages/Login/Login'
import NaoEncontrada from './pages/NaoEncontrada'
import MeusPedidos from './pages/Pedidos/MeusPedidos'

// O React Router olha a URL e mostra o componente da rota, dentro do Layout.
export default function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        {/* Públicas */}
        <Route path="/" element={<Catalogo />} />
        <Route path="/jogos/:id" element={<DetalheJogo />} />
        <Route path="/login" element={<Login />} />
        <Route path="/cadastro" element={<Cadastro />} />

        {/* Usuário logado (qualquer perfil) */}
        <Route element={<RotaProtegida />}>
          <Route path="/carrinho" element={<Carrinho />} />
          <Route path="/meus-pedidos" element={<MeusPedidos />} />
        </Route>

        {/* Restritas ao administrador */}
        <Route path="/admin" element={<RotaProtegida somenteAdministrador />}>
          <Route path="jogos" element={<Jogos />} />
          <Route path="jogos/novo" element={<FormularioJogo />} />
          <Route path="jogos/:id/editar" element={<FormularioJogo />} />
          <Route path="plataformas" element={<Plataforma />} />
        </Route>

        <Route path="*" element={<NaoEncontrada />} />
      </Route>
    </Routes>
  )
}
