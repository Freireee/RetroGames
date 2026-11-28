import { useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { condicaoJogoApi, generoApi, jogoApi, plataformaApi } from '../../api/servicos'
import { obterErrosDosCampos, obterMensagemErro } from '../../api/erros'
import { Carregando, MensagemErro } from '../../components/MensagensEstado'

const FORMULARIO_VAZIO = {
  nome: '',
  descricao: '',
  anoLancamento: '',
  preco: '',
  estoque: '',
  idPlataforma: '',
  idCondicaoJogo: '',
  idsGeneros: [],
  ativo: true,
}

// Inclusão (/admin/jogos/novo) e alteração (/admin/jogos/:id/editar) de jogo.
// Os gêneros são uma relação N:N: vão para a API como a lista idsGeneros.
export default function FormularioJogo() {
  const { id } = useParams()
  const ehEdicao = Boolean(id)
  const navegar = useNavigate()

  const [plataformas, setPlataformas] = useState([])
  const [condicoes, setCondicoes] = useState([])
  const [generos, setGeneros] = useState([])
  const [formulario, setFormulario] = useState(FORMULARIO_VAZIO)
  const [carregando, setCarregando] = useState(true)
  const [erroCarga, setErroCarga] = useState('')
  const [errosCampos, setErrosCampos] = useState({})
  const [mensagemErro, setMensagemErro] = useState('')
  const [enviando, setEnviando] = useState(false)

  // Carrega as listas de seleção e, na edição, o jogo.
  useEffect(() => {
    async function carregar() {
      try {
        const [listaPlataformas, listaCondicoes, listaGeneros, jogo] = await Promise.all([
          plataformaApi.listar(),
          condicaoJogoApi.listar(),
          generoApi.listar(),
          ehEdicao ? jogoApi.buscarPorId(id) : Promise.resolve(null),
        ])
        setPlataformas(listaPlataformas)
        setCondicoes(listaCondicoes)
        setGeneros(listaGeneros)
        if (jogo) {
          setFormulario({
            nome: jogo.nome,
            descricao: jogo.descricao ?? '',
            anoLancamento: String(jogo.anoLancamento),
            preco: String(jogo.preco),
            estoque: String(jogo.estoque),
            idPlataforma: String(jogo.idPlataforma),
            idCondicaoJogo: String(jogo.idCondicaoJogo),
            idsGeneros: jogo.generos.map((genero) => genero.id), // gêneros já marcados
            ativo: jogo.ativo,
          })
        }
      } catch (falha) {
        setErroCarga(obterMensagemErro(falha))
      } finally {
        setCarregando(false)
      }
    }
    carregar()
  }, [id, ehEdicao])

  function alterarCampo(evento) {
    const { name, value, type, checked } = evento.target
    setFormulario({ ...formulario, [name]: type === 'checkbox' ? checked : value })
  }

  function alternarGenero(idGenero) {
    const marcados = formulario.idsGeneros.includes(idGenero)
      ? formulario.idsGeneros.filter((idMarcado) => idMarcado !== idGenero)
      : [...formulario.idsGeneros, idGenero]
    setFormulario({ ...formulario, idsGeneros: marcados })
  }

  async function salvar(evento) {
    evento.preventDefault()
    setEnviando(true)
    setErrosCampos({})
    setMensagemErro('')

    // Os campos do formulário devolvem texto: os números são convertidos com Number().
    const dados = {
      nome: formulario.nome,
      descricao: formulario.descricao,
      anoLancamento: Number(formulario.anoLancamento) || 0,
      preco: Number(formulario.preco) || 0,
      estoque: formulario.estoque === '' ? 0 : Number(formulario.estoque),
      idPlataforma: Number(formulario.idPlataforma) || 0,
      idCondicaoJogo: Number(formulario.idCondicaoJogo) || 0,
      idsGeneros: formulario.idsGeneros,
      ...(ehEdicao && { ativo: formulario.ativo }),
    }

    try {
      if (ehEdicao) {
        await jogoApi.alterar(id, dados)
      } else {
        await jogoApi.inserir(dados)
      }
      navegar('/admin/jogos')
    } catch (falha) {
      setErrosCampos(obterErrosDosCampos(falha))
      setMensagemErro(obterMensagemErro(falha))
    } finally {
      setEnviando(false)
    }
  }

  if (carregando) {
    return <Carregando texto="Carregando formulário..." />
  }
  if (erroCarga) {
    return <MensagemErro mensagem={erroCarga} />
  }

  const classeCampo = (campo, base = 'form-control') => `${base} ${errosCampos[campo] ? 'is-invalid' : ''}`

  return (
    <>
      <Link to="/admin/jogos" className="btn btn-link px-0 mb-2">← Voltar à lista</Link>
      <h1 className="h3 marca mb-4">{ehEdicao ? 'Alterar jogo' : 'Novo jogo'}</h1>

      {mensagemErro && <div className="alert alert-danger" role="alert">{mensagemErro}</div>}

      <form className="card" onSubmit={salvar} noValidate>
        <div className="card-body row g-3">
          <div className="col-12 col-md-8">
            <label htmlFor="nome" className="form-label">Nome</label>
            <input id="nome" name="nome" className={classeCampo('nome')} value={formulario.nome} onChange={alterarCampo} />
            <div className="invalid-feedback">{errosCampos.nome}</div>
          </div>
          <div className="col-6 col-md-4">
            <label htmlFor="anoLancamento" className="form-label">Ano de lançamento</label>
            <input id="anoLancamento" name="anoLancamento" type="number" className={classeCampo('anoLancamento')} value={formulario.anoLancamento} onChange={alterarCampo} />
            <div className="invalid-feedback">{errosCampos.anoLancamento}</div>
          </div>

          <div className="col-12">
            <label htmlFor="descricao" className="form-label">Descrição <span className="text-body-secondary">(opcional)</span></label>
            <textarea id="descricao" name="descricao" rows="3" className={classeCampo('descricao')} value={formulario.descricao} onChange={alterarCampo} />
            <div className="invalid-feedback">{errosCampos.descricao}</div>
          </div>

          <div className="col-6 col-md-3">
            <label htmlFor="preco" className="form-label">Preço (R$)</label>
            <input id="preco" name="preco" type="number" step="0.01" min="0" className={classeCampo('preco')} value={formulario.preco} onChange={alterarCampo} />
            <div className="invalid-feedback">{errosCampos.preco}</div>
          </div>
          <div className="col-6 col-md-3">
            <label htmlFor="estoque" className="form-label">Estoque</label>
            <input id="estoque" name="estoque" type="number" min="0" className={classeCampo('estoque')} value={formulario.estoque} onChange={alterarCampo} />
            <div className="invalid-feedback">{errosCampos.estoque}</div>
          </div>
          <div className="col-12 col-md-3">
            <label htmlFor="idPlataforma" className="form-label">Plataforma</label>
            <select id="idPlataforma" name="idPlataforma" className={classeCampo('idPlataforma', 'form-select')} value={formulario.idPlataforma} onChange={alterarCampo}>
              <option value="">Selecione...</option>
              {plataformas.map((plataforma) => (
                <option key={plataforma.id} value={plataforma.id}>{plataforma.nome}</option>
              ))}
            </select>
            <div className="invalid-feedback">{errosCampos.idPlataforma}</div>
          </div>
          <div className="col-12 col-md-3">
            <label htmlFor="idCondicaoJogo" className="form-label">Condição</label>
            <select id="idCondicaoJogo" name="idCondicaoJogo" className={classeCampo('idCondicaoJogo', 'form-select')} value={formulario.idCondicaoJogo} onChange={alterarCampo}>
              <option value="">Selecione...</option>
              {condicoes.map((condicao) => (
                <option key={condicao.id} value={condicao.id}>{condicao.descricao}</option>
              ))}
            </select>
            <div className="invalid-feedback">{errosCampos.idCondicaoJogo}</div>
          </div>

          <fieldset className="col-12">
            <legend className="form-label fs-6">Gêneros</legend>
            <div className={`d-flex flex-wrap gap-3 ${errosCampos.idsGeneros ? 'is-invalid' : ''}`}>
              {generos.map((genero) => (
                <div key={genero.id} className="form-check">
                  <input
                    id={`genero-${genero.id}`}
                    type="checkbox"
                    className={`form-check-input ${errosCampos.idsGeneros ? 'is-invalid' : ''}`}
                    checked={formulario.idsGeneros.includes(genero.id)}
                    onChange={() => alternarGenero(genero.id)}
                  />
                  <label htmlFor={`genero-${genero.id}`} className="form-check-label">{genero.nome}</label>
                </div>
              ))}
            </div>
            {errosCampos.idsGeneros && <div className="invalid-feedback d-block">{errosCampos.idsGeneros}</div>}
          </fieldset>

          {ehEdicao && (
            <div className="col-12 form-check form-switch ms-2">
              <input id="ativo" name="ativo" type="checkbox" role="switch" className="form-check-input" checked={formulario.ativo} onChange={alterarCampo} />
              <label htmlFor="ativo" className="form-check-label">Ativo (aparece no catálogo)</label>
            </div>
          )}
        </div>
        <div className="card-footer d-flex gap-2">
          <button type="submit" className="btn btn-primary" disabled={enviando}>
            {enviando ? 'Salvando...' : 'Salvar'}
          </button>
          <Link to="/admin/jogos" className="btn btn-outline-secondary">Cancelar</Link>
        </div>
      </form>
    </>
  )
}
