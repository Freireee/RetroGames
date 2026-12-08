import { useState } from 'react'
import { Link, useNavigate, useSearchParams } from 'react-router-dom'
import { obterErrosDosCampos, obterMensagemErro } from '../../api/erros'
import { useAutenticacao } from '../../hooks/useAutenticacao'
import { PixelTexto } from '../../components/PixelArte'

// Cadastro de cliente (C01). A API cria a conta e já inicia a sessão:
// o cliente sai daqui logado, direto para onde queria ir (voltarPara) ou para o catálogo.
export default function Cadastro() {
  const { cadastrar } = useAutenticacao()
  const navegar = useNavigate()
  const [parametros] = useSearchParams()
  const voltarPara = parametros.get('voltarPara') || '/'

  const [formulario, setFormulario] = useState({ nome: '', email: '', senha: '' })
  const [errosCampos, setErrosCampos] = useState({})
  const [erro, setErro] = useState('')
  const [enviando, setEnviando] = useState(false)

  function alterarCampo(evento) {
    setFormulario({ ...formulario, [evento.target.name]: evento.target.value })
  }

  async function enviar(evento) {
    evento.preventDefault()
    setEnviando(true)
    setErro('')
    setErrosCampos({})
    try {
      await cadastrar(formulario)
      navegar(voltarPara, { replace: true })
    } catch (falha) {
      setErrosCampos(obterErrosDosCampos(falha))       // 400: embaixo de cada campo
      setErro(obterMensagemErro(falha))                 // ex.: "Já existe uma conta com este e-mail." (409, 106)
    } finally {
      setEnviando(false)
    }
  }

  const classeCampo = (campo) => `form-control ${errosCampos[campo] ? 'is-invalid' : ''}`

  return (
    <div className="row justify-content-center acesso">
      <div className="col-12 col-sm-10 col-md-7 col-lg-5">
        <div className="card">
          <div className="acesso-topo">
            <PixelTexto texto="Novo jogador" escala={3} cor="#ffd23f" sombra="#1b1726" />
          </div>
          <div className="card-body p-4">
            <h1 className="h4 marca mb-1">Criar conta</h1>
            <p className="text-body-secondary small mb-3">Cadastre-se para comprar e acompanhar seus pedidos.</p>
            {erro && <div className="alert alert-danger py-2" role="alert">{erro}</div>}
            <form onSubmit={enviar} noValidate>
              <div className="mb-3">
                <label htmlFor="nome" className="form-label">Nome</label>
                <input id="nome" name="nome" className={classeCampo('nome')} autoComplete="name" value={formulario.nome} onChange={alterarCampo} />
                <div className="invalid-feedback">{errosCampos.nome}</div>
              </div>
              <div className="mb-3">
                <label htmlFor="email" className="form-label">E-mail</label>
                <input id="email" name="email" type="email" className={classeCampo('email')} autoComplete="email" value={formulario.email} onChange={alterarCampo} />
                <div className="invalid-feedback">{errosCampos.email}</div>
              </div>
              <div className="mb-3">
                <label htmlFor="senha" className="form-label">Senha</label>
                <input
                  id="senha"
                  name="senha"
                  type="password"
                  className={classeCampo('senha')}
                  autoComplete="new-password"
                  aria-describedby="regraSenha"
                  value={formulario.senha}
                  onChange={alterarCampo}
                />
                <div id="regraSenha" className="form-text">Use pelo menos 6 caracteres.</div>
                <div className="invalid-feedback">{errosCampos.senha}</div>
              </div>
              <button type="submit" className="btn btn-primary w-100" disabled={enviando}>
                {enviando ? 'Criando conta...' : 'Criar conta'}
              </button>
            </form>
            <p className="small text-center mt-3 mb-0">
              Já tem conta? <Link to={`/login?voltarPara=${encodeURIComponent(voltarPara)}`}>Entrar</Link>
            </p>
          </div>
        </div>
      </div>
    </div>
  )
}
