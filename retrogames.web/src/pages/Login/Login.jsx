import { useState } from 'react'
import { Link, useNavigate, useSearchParams } from 'react-router-dom'
import { obterMensagemErro } from '../../api/erros'
import { useAutenticacao } from '../../hooks/useAutenticacao'
import { PixelTexto } from '../../components/PixelArte'

// Login por e-mail e senha. Se o usuário veio de uma página protegida, a URL traz o
// destino (/login?voltarPara=/admin/jogos), e depois do login ele volta para lá.
export default function Login() {
  const { entrar } = useAutenticacao()
  const navegar = useNavigate()
  const [parametros] = useSearchParams()
  const voltarPara = parametros.get('voltarPara') || '/'

  const [email, setEmail] = useState('')
  const [senha, setSenha] = useState('')
  const [enviando, setEnviando] = useState(false)
  const [erro, setErro] = useState('')

  async function enviar(evento) {
    evento.preventDefault()
    setEnviando(true)
    setErro('')
    try {
      await entrar(email, senha)
      navegar(voltarPara, { replace: true }) // replace: o Voltar não retorna ao formulário de login
    } catch (falha) {
      setErro(obterMensagemErro(falha)) // ex.: "E-mail ou senha inválidos." (401, código 6)
    } finally {
      setEnviando(false)
    }
  }

  return (
    <div className="row justify-content-center acesso">
      <div className="col-12 col-sm-10 col-md-6 col-lg-4">
        <div className="card">
          <div className="acesso-topo">
            <PixelTexto texto="Player 1" escala={3} cor="#ffd23f" sombra="#1b1726" />
          </div>
          <div className="card-body p-4">
            <h1 className="h4 marca mb-3">Entrar</h1>
            {erro && <div className="alert alert-danger py-2" role="alert">{erro}</div>}
            <form onSubmit={enviar} noValidate>
              <div className="mb-3">
                <label htmlFor="email" className="form-label">E-mail</label>
                <input
                  id="email"
                  type="email"
                  className="form-control"
                  autoComplete="username"
                  value={email}
                  onChange={(evento) => setEmail(evento.target.value)}
                  required
                />
              </div>
              <div className="mb-3">
                <label htmlFor="senha" className="form-label">Senha</label>
                <input
                  id="senha"
                  type="password"
                  className="form-control"
                  autoComplete="current-password"
                  value={senha}
                  onChange={(evento) => setSenha(evento.target.value)}
                  required
                />
              </div>
              <button type="submit" className="btn btn-primary w-100" disabled={enviando}>
                {enviando ? 'Entrando...' : 'Entrar'}
              </button>
            </form>
            <p className="small text-center mt-3 mb-0">
              Ainda não tem conta? <Link to={`/cadastro?voltarPara=${encodeURIComponent(voltarPara)}`}>Cadastre-se</Link>
            </p>
          </div>
        </div>
      </div>
    </div>
  )
}
