import { useEffect, useState } from 'react'
import { plataformaApi } from '../../api/servicos'
import { obterErrosDosCampos, obterMensagemErro } from '../../api/erros'
import { Carregando, EstadoVazio, MensagemErro } from '../../components/MensagensEstado'

const FORMULARIO_VAZIO = { nome: '', fabricante: '', anoLancamento: '' }

// Manutenção de plataformas: lista, inclusão, alteração e exclusão.
// A tela não repete as regras: mostra o que a API respondeu (erros por campo ou mensagem).
export default function Plataforma() {
  const [plataformas, setPlataformas] = useState([])
  const [carregando, setCarregando] = useState(true)
  const [erroLista, setErroLista] = useState('')

  const [formulario, setFormulario] = useState(FORMULARIO_VAZIO)
  const [idEmEdicao, setIdEmEdicao] = useState(null) // null = inclusão
  const [errosCampos, setErrosCampos] = useState({})
  const [mensagem, setMensagem] = useState({ tipo: '', texto: '' })
  const [enviando, setEnviando] = useState(false)

  async function carregar() {
    setCarregando(true)
    setErroLista('')
    try {
      setPlataformas(await plataformaApi.listar())
    } catch (falha) {
      setErroLista(obterMensagemErro(falha))
    } finally {
      setCarregando(false)
    }
  }

  useEffect(() => {
    carregar()
  }, [])

  function alterarCampo(evento) {
    setFormulario({ ...formulario, [evento.target.name]: evento.target.value })
  }

  function editar(plataforma) {
    setIdEmEdicao(plataforma.id)
    setFormulario({
      nome: plataforma.nome,
      fabricante: plataforma.fabricante,
      anoLancamento: String(plataforma.anoLancamento),
    })
    setErrosCampos({})
    setMensagem({ tipo: '', texto: '' })
  }

  function cancelar() {
    setIdEmEdicao(null)
    setFormulario(FORMULARIO_VAZIO)
    setErrosCampos({})
  }

  async function salvar(evento) {
    evento.preventDefault()
    setEnviando(true)
    setErrosCampos({})
    setMensagem({ tipo: '', texto: '' })

    // Os campos do formulário são texto: o ano vai como número.
    const dados = { ...formulario, anoLancamento: Number(formulario.anoLancamento) || 0 }
    try {
      if (idEmEdicao) {
        await plataformaApi.alterar(idEmEdicao, dados)
        setMensagem({ tipo: 'success', texto: 'Plataforma alterada.' })
      } else {
        await plataformaApi.inserir(dados)
        setMensagem({ tipo: 'success', texto: 'Plataforma incluída.' })
      }
      cancelar()
      await carregar()
    } catch (falha) {
      // 400 (código 3): erros embaixo de cada campo. 409/404: uma mensagem só.
      setErrosCampos(obterErrosDosCampos(falha))
      setMensagem({ tipo: 'danger', texto: obterMensagemErro(falha) })
    } finally {
      setEnviando(false)
    }
  }

  async function excluir(plataforma) {
    if (!window.confirm(`Excluir a plataforma "${plataforma.nome}"?`)) {
      return
    }
    setMensagem({ tipo: '', texto: '' })
    try {
      await plataformaApi.excluir(plataforma.id)
      setMensagem({ tipo: 'success', texto: 'Plataforma excluída.' })
      if (idEmEdicao === plataforma.id) {
        cancelar()
      }
      await carregar()
    } catch (falha) {
      // Ex.: "Não é possível excluir: existem jogos desta plataforma." (409, código 102)
      setMensagem({ tipo: 'danger', texto: obterMensagemErro(falha) })
    }
  }

  // Classe e mensagem do Bootstrap para um campo com erro.
  const classeCampo = (campo) => `form-control ${errosCampos[campo] ? 'is-invalid' : ''}`

  return (
    <>
      <h1 className="h3 marca mb-4">Plataformas</h1>

      {mensagem.texto && (
        <div className={`alert alert-${mensagem.tipo}`} role={mensagem.tipo === 'danger' ? 'alert' : 'status'}>
          {mensagem.texto}
        </div>
      )}

      <div className="row g-4">
        <div className="col-12 col-lg-4">
          <div className="card">
            <div className="card-body">
              <h2 className="h5">{idEmEdicao ? 'Alterar plataforma' : 'Nova plataforma'}</h2>
              <form onSubmit={salvar} noValidate>
                <div className="mb-3">
                  <label htmlFor="nome" className="form-label">Nome</label>
                  <input id="nome" name="nome" className={classeCampo('nome')} value={formulario.nome} onChange={alterarCampo} />
                  <div className="invalid-feedback">{errosCampos.nome}</div>
                </div>
                <div className="mb-3">
                  <label htmlFor="fabricante" className="form-label">Fabricante</label>
                  <input id="fabricante" name="fabricante" className={classeCampo('fabricante')} value={formulario.fabricante} onChange={alterarCampo} />
                  <div className="invalid-feedback">{errosCampos.fabricante}</div>
                </div>
                <div className="mb-3">
                  <label htmlFor="anoLancamento" className="form-label">Ano de lançamento</label>
                  <input id="anoLancamento" name="anoLancamento" type="number" className={classeCampo('anoLancamento')} value={formulario.anoLancamento} onChange={alterarCampo} />
                  <div className="invalid-feedback">{errosCampos.anoLancamento}</div>
                </div>
                <div className="d-flex gap-2">
                  <button type="submit" className="btn btn-primary" disabled={enviando}>
                    {enviando ? 'Salvando...' : 'Salvar'}
                  </button>
                  {idEmEdicao && (
                    <button type="button" className="btn btn-outline-secondary" onClick={cancelar}>
                      Cancelar
                    </button>
                  )}
                </div>
              </form>
            </div>
          </div>
        </div>

        <div className="col-12 col-lg-8">
          {carregando && <Carregando texto="Carregando plataformas..." />}
          {!carregando && erroLista && <MensagemErro mensagem={erroLista} aoTentarNovamente={carregar} />}
          {!carregando && !erroLista && plataformas.length === 0 && <EstadoVazio titulo="Nenhuma plataforma cadastrada." />}
          {!carregando && !erroLista && plataformas.length > 0 && (
            <div className="table-responsive">
              <table className="table table-hover align-middle bg-white">
                <thead>
                  <tr>
                    <th scope="col">Nome</th>
                    <th scope="col">Fabricante</th>
                    <th scope="col">Ano</th>
                    <th scope="col" className="text-end">Ações</th>
                  </tr>
                </thead>
                <tbody>
                  {plataformas.map((plataforma) => (
                    <tr key={plataforma.id} className={plataforma.id === idEmEdicao ? 'table-active' : ''}>
                      <td>{plataforma.nome}</td>
                      <td>{plataforma.fabricante}</td>
                      <td>{plataforma.anoLancamento}</td>
                      <td className="text-end text-nowrap">
                        <button type="button" className="btn btn-sm btn-outline-primary me-2" onClick={() => editar(plataforma)}>
                          Editar
                        </button>
                        <button type="button" className="btn btn-sm btn-outline-danger" onClick={() => excluir(plataforma)}>
                          Excluir
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>
      </div>
    </>
  )
}
