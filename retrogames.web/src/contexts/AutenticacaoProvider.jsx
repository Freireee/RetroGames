import { useCallback, useEffect, useMemo, useState } from 'react'
import { autenticacaoApi } from '../api/servicos'
import { Perfis } from '../lib/perfis'
import { AutenticacaoContext } from './autenticacaoContext'

// O cookie é HttpOnly: o JavaScript não o lê. Para saber quem está logado, o front-end
// pergunta à API (GET /Autenticacao/eu) ao abrir o site e a cada F5. Nada vai para o
// localStorage: o estado fica só na memória, neste contexto.
export default function AutenticacaoProvider({ children }) {
  const [usuario, setUsuario] = useState(null)
  const [carregando, setCarregando] = useState(true)

  useEffect(() => {
    autenticacaoApi
      .usuarioAtual()
      .then(setUsuario)
      .catch(() => setUsuario(null)) // 401: é visitante, e isso é normal
      .finally(() => setCarregando(false))

    // Um 401 em outra rota (sessão expirada): volta a ser visitante.
    const aoExpirar = () => setUsuario(null)
    window.addEventListener('sessao:expirada', aoExpirar)
    return () => window.removeEventListener('sessao:expirada', aoExpirar)
  }, [])

  const entrar = useCallback(async (email, senha) => {
    const logado = await autenticacaoApi.entrar(email, senha)
    setUsuario(logado)
    return logado
  }, [])

  // Cadastro de cliente (C01): a API já inicia a sessão, então o usuário entra logado.
  const cadastrar = useCallback(async (cliente) => {
    const logado = await autenticacaoApi.cadastrar(cliente)
    setUsuario(logado)
    return logado
  }, [])

  const sair = useCallback(async () => {
    try {
      await autenticacaoApi.sair()
    } finally {
      setUsuario(null)
    }
  }, [])

  const valor = useMemo(
    () => ({
      usuario,
      carregando,
      estaAutenticado: usuario !== null,
      ehAdministrador: usuario?.perfil === Perfis.Administrador,
      entrar,
      cadastrar,
      sair,
    }),
    [usuario, carregando, entrar, cadastrar, sair],
  )

  return <AutenticacaoContext.Provider value={valor}>{children}</AutenticacaoContext.Provider>
}
