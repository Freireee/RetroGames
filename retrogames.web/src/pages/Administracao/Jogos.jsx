import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { jogoApi } from '../../api/servicos'
import { obterMensagemErro } from '../../api/erros'
import { formatarPreco } from '../../lib/formato'
import Paginacao from '../../components/Paginacao'
import { Carregando, EstadoVazio, MensagemErro } from '../../components/MensagensEstado'

const TAMANHO_PAGINA = 10

// Administração de jogos. Envia incluirInativos=true: a API só atende porque quem pede é
// o administrador (RN04). Desativar não apaga o jogo (RN03): ele continua aqui, como Inativo.
export default function Jogos() {
  const [textoBusca, setTextoBusca] = useState('')
  const [busca, setBusca] = useState('')
  const [pagina, setPagina] = useState(1)
  const [resultado, setResultado] = useState(null)
  const [carregando, setCarregando] = useState(true)
  const [erro, setErro] = useState('')
  const [mensagem, setMensagem] = useState({ tipo: '', texto: '' })
  const [tentativa, setTentativa] = useState(0)

  useEffect(() => {
    let cancelado = false
    setCarregando(true)
    setErro('')
    jogoApi
      .listar({ busca: busca || undefined, pagina, tamanhoPagina: TAMANHO_PAGINA, incluirInativos: true })
      .then((dados) => !cancelado && setResultado(dados))
      .catch((falha) => !cancelado && setErro(obterMensagemErro(falha)))
      .finally(() => !cancelado && setCarregando(false))
    return () => {
      cancelado = true
    }
  }, [busca, pagina, tentativa])

  function buscar(evento) {
    evento.preventDefault()
    setBusca(textoBusca.trim())
    setPagina(1)
  }

  async function desativar(jogo) {
    if (!window.confirm(`Desativar o jogo "${jogo.nome}"? Ele some do catálogo, mas continua cadastrado.`)) {
      return
    }
    setMensagem({ tipo: '', texto: '' })
    try {
      await jogoApi.desativar(jogo.id)
      setMensagem({ tipo: 'success', texto: `"${jogo.nome}" foi desativado.` })
      setTentativa((valor) => valor + 1) // recarrega a lista
    } catch (falha) {
      setMensagem({ tipo: 'danger', texto: obterMensagemErro(falha) })
    }
  }

  return (
    <>
      <div className="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-4">
        <h1 className="h3 marca mb-0">Jogos</h1>
        <Link to="/admin/jogos/novo" className="btn btn-primary">+ Novo jogo</Link>
      </div>

      {mensagem.texto && (
        <div className={`alert alert-${mensagem.tipo}`} role={mensagem.tipo === 'danger' ? 'alert' : 'status'}>
          {mensagem.texto}
        </div>
      )}

      <form className="mb-3" onSubmit={buscar} role="search">
        <label htmlFor="buscaAdmin" className="visually-hidden">Buscar por nome</label>
        <div className="input-group" style={{ maxWidth: 420 }}>
          <input
            id="buscaAdmin"
            type="search"
            className="form-control"
            placeholder="Buscar por nome..."
            value={textoBusca}
            onChange={(evento) => setTextoBusca(evento.target.value)}
          />
          <button type="submit" className="btn btn-outline-primary">Buscar</button>
        </div>
      </form>

      {carregando && <Carregando texto="Carregando jogos..." />}
      {!carregando && erro && <MensagemErro mensagem={erro} aoTentarNovamente={() => setTentativa((v) => v + 1)} />}
      {!carregando && !erro && resultado?.itens.length === 0 && <EstadoVazio titulo="Nenhum jogo encontrado." />}
      {!carregando && !erro && resultado?.itens.length > 0 && (
        <>
          <div className="table-responsive">
            <table className="table table-hover align-middle bg-white">
              <thead>
                <tr>
                  <th scope="col">Nome</th>
                  <th scope="col">Plataforma</th>
                  <th scope="col" className="text-end">Preço</th>
                  <th scope="col" className="text-end">Estoque</th>
                  <th scope="col">Situação</th>
                  <th scope="col" className="text-end">Ações</th>
                </tr>
              </thead>
              <tbody>
                {resultado.itens.map((jogo) => (
                  <tr key={jogo.id} className={jogo.ativo ? '' : 'text-body-secondary'}>
                    <td>{jogo.nome}</td>
                    <td>{jogo.nomePlataforma}</td>
                    <td className="text-end">{formatarPreco(jogo.preco)}</td>
                    <td className="text-end">{jogo.estoque}</td>
                    <td>
                      <span className={`badge ${jogo.ativo ? 'text-bg-success' : 'text-bg-secondary'}`}>
                        {jogo.ativo ? 'Ativo' : 'Inativo'}
                      </span>
                    </td>
                    <td className="text-end text-nowrap">
                      <Link to={`/admin/jogos/${jogo.id}/editar`} className="btn btn-sm btn-outline-primary me-2">
                        Editar
                      </Link>
                      {jogo.ativo && (
                        <button type="button" className="btn btn-sm btn-outline-danger" onClick={() => desativar(jogo)}>
                          Desativar
                        </button>
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
          <Paginacao pagina={resultado.pagina} totalPaginas={resultado.totalPaginas} aoMudar={setPagina} />
        </>
      )}
    </>
  )
}
