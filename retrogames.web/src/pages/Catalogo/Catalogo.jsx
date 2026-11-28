import { useEffect, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { generoApi, jogoApi, plataformaApi } from '../../api/servicos'
import { obterMensagemErro } from '../../api/erros'
import CardJogo from '../../components/CardJogo'
import Paginacao from '../../components/Paginacao'
import { Carregando, EstadoVazio, MensagemErro } from '../../components/MensagensEstado'

const TAMANHO_PAGINA = 12

// Catálogo público. Os filtros ficam na URL (?busca=mario&idPlataforma=2&pagina=2):
// dá para compartilhar o link, e o botão Voltar do navegador restaura o filtro anterior.
export default function Catalogo() {
  const [parametros, setParametros] = useSearchParams()
  const busca = parametros.get('busca') ?? ''
  const idPlataforma = parametros.get('idPlataforma') ?? ''
  const idGenero = parametros.get('idGenero') ?? ''
  const pagina = Number(parametros.get('pagina') ?? 1)

  const [textoBusca, setTextoBusca] = useState(busca)
  const [plataformas, setPlataformas] = useState([])
  const [generos, setGeneros] = useState([])
  const [resultado, setResultado] = useState(null)
  const [carregando, setCarregando] = useState(true)
  const [erro, setErro] = useState('')
  const [tentativa, setTentativa] = useState(0)

  // Listas dos filtros: carregam uma vez só.
  useEffect(() => {
    plataformaApi.listar().then(setPlataformas).catch(() => setPlataformas([]))
    generoApi.listar().then(setGeneros).catch(() => setGeneros([]))
  }, [])

  // Mantém a caixa de busca igual à URL (por exemplo, depois do Voltar).
  useEffect(() => {
    setTextoBusca(busca)
  }, [busca])

  // Jogos: recarregam sempre que um filtro da URL muda (ou no "Tentar novamente").
  useEffect(() => {
    let cancelado = false
    setCarregando(true)
    setErro('')

    jogoApi
      .listar({
        busca: busca || undefined,
        idPlataforma: idPlataforma || undefined,
        idGenero: idGenero || undefined,
        pagina,
        tamanhoPagina: TAMANHO_PAGINA,
      })
      .then((dados) => !cancelado && setResultado(dados))
      .catch((falha) => !cancelado && setErro(obterMensagemErro(falha)))
      .finally(() => !cancelado && setCarregando(false))

    // Se o filtro mudar antes da resposta chegar, a resposta antiga é ignorada.
    return () => {
      cancelado = true
    }
  }, [busca, idPlataforma, idGenero, pagina, tentativa])

  // Trocar um filtro grava na URL e volta à página 1.
  function alterarFiltro(nome, valor) {
    const novos = new URLSearchParams(parametros)
    if (valor) {
      novos.set(nome, valor)
    } else {
      novos.delete(nome)
    }
    novos.delete('pagina')
    setParametros(novos)
  }

  function mudarPagina(novaPagina) {
    const novos = new URLSearchParams(parametros)
    novos.set('pagina', novaPagina)
    setParametros(novos)
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }

  function buscar(evento) {
    evento.preventDefault()
    alterarFiltro('busca', textoBusca.trim())
  }

  return (
    <>
      <section className="vitrine mb-4">
        <h1 className="marca mb-2">Catálogo</h1>
        <p className="mb-0">Clássicos de 8, 16 e 32 bits, testados e prontos para a sua coleção.</p>
      </section>

      <form className="row g-2 mb-4" onSubmit={buscar} role="search">
        <div className="col-12 col-md-5">
          <label htmlFor="busca" className="visually-hidden">Buscar por nome</label>
          <div className="input-group">
            <input
              id="busca"
              type="search"
              className="form-control"
              placeholder="Buscar por nome..."
              value={textoBusca}
              onChange={(evento) => setTextoBusca(evento.target.value)}
            />
            <button type="submit" className="btn btn-primary">Buscar</button>
          </div>
        </div>
        <div className="col-6 col-md-3 col-lg-3">
          <label htmlFor="filtroPlataforma" className="visually-hidden">Plataforma</label>
          <select
            id="filtroPlataforma"
            className="form-select"
            value={idPlataforma}
            onChange={(evento) => alterarFiltro('idPlataforma', evento.target.value)}
          >
            <option value="">Todas as plataformas</option>
            {plataformas.map((plataforma) => (
              <option key={plataforma.id} value={plataforma.id}>{plataforma.nome}</option>
            ))}
          </select>
        </div>
        <div className="col-6 col-md-3 col-lg-3">
          <label htmlFor="filtroGenero" className="visually-hidden">Gênero</label>
          <select
            id="filtroGenero"
            className="form-select"
            value={idGenero}
            onChange={(evento) => alterarFiltro('idGenero', evento.target.value)}
          >
            <option value="">Todos os gêneros</option>
            {generos.map((genero) => (
              <option key={genero.id} value={genero.id}>{genero.nome}</option>
            ))}
          </select>
        </div>
        {(busca || idPlataforma || idGenero) && (
          <div className="col-12 col-lg-1 d-grid">
            <button type="button" className="btn btn-link" onClick={() => setParametros({})}>
              Limpar
            </button>
          </div>
        )}
      </form>

      {carregando && <Carregando texto="Carregando jogos..." />}

      {!carregando && erro && (
        <MensagemErro mensagem={erro} aoTentarNovamente={() => setTentativa((valor) => valor + 1)} />
      )}

      {!carregando && !erro && resultado?.itens.length === 0 && (
        <EstadoVazio titulo="Nenhum jogo encontrado.">
          <p>Tente outro nome ou limpe os filtros.</p>
        </EstadoVazio>
      )}

      {!carregando && !erro && resultado?.itens.length > 0 && (
        <>
          <p className="small text-body-secondary">{resultado.totalItens} jogo(s) encontrado(s)</p>
          <div className="row g-3">
            {resultado.itens.map((jogo) => (
              <div key={jogo.id} className="col-12 col-sm-6 col-md-4 col-lg-3">
                <CardJogo jogo={jogo} />
              </div>
            ))}
          </div>
          <Paginacao pagina={resultado.pagina} totalPaginas={resultado.totalPaginas} aoMudar={mudarPagina} />
        </>
      )}
    </>
  )
}
