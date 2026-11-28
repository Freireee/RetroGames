using RetroGames.Repository.Modelos;
using RetroGames.Services.ServiceModels;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.ApiModels.Jogo;

namespace RetroGames.WebApi.Mappers;

/// <summary>
/// Conversões do catálogo: o request da query string vira o filtro do Service, e o
/// JogoDetalheServiceModel vira os ApiModels de saída.
/// </summary>
public static class JogoMapper
{
    /// <summary>
    /// Converte os parâmetros da query string no filtro do Repository. O idGenero não entra
    /// aqui: o controller o entrega à parte, porque o Service o resolve com LINQ.
    /// </summary>
    public static JogoFiltro ParaFiltro(this ListarJogoRequestApiModel request) => new()
    {
        Nome = request.Busca,
        IdPlataforma = request.IdPlataforma,
        Pagina = request.Pagina,
        ItensPorPagina = request.TamanhoPagina,
    };

    public static ListarJogoResponseApiModel ParaListarResponse(this JogoDetalheServiceModel detalhe) => new()
    {
        Id = detalhe.Jogo.Id,
        Nome = detalhe.Jogo.Nome,
        AnoLancamento = detalhe.Jogo.AnoLancamento,
        Preco = detalhe.Jogo.Preco,
        Estoque = detalhe.Jogo.Estoque,
        Ativo = detalhe.Jogo.Ativo,
        NomePlataforma = detalhe.NomePlataforma,
        DescricaoCondicao = detalhe.DescricaoCondicaoJogo,
        Generos = detalhe.Generos.Select(genero => genero.Nome).ToList(),
    };

    public static ListarPorIdJogoResponseApiModel ParaListarPorIdResponse(this JogoDetalheServiceModel detalhe) => new()
    {
        Id = detalhe.Jogo.Id,
        Nome = detalhe.Jogo.Nome,
        Descricao = detalhe.Jogo.Descricao,
        AnoLancamento = detalhe.Jogo.AnoLancamento,
        Preco = detalhe.Jogo.Preco,
        Estoque = detalhe.Jogo.Estoque,
        Ativo = detalhe.Jogo.Ativo,
        IdPlataforma = detalhe.Jogo.IdPlataforma,
        NomePlataforma = detalhe.NomePlataforma,
        IdCondicaoJogo = detalhe.Jogo.IdCondicaoJogo,
        DescricaoCondicao = detalhe.DescricaoCondicaoJogo,
        Generos = detalhe.Generos.ParaResponse(),
    };

    /// <summary>Monta a página de resposta: os itens convertidos e os totais.</summary>
    public static PaginaResponseApiModel<ListarJogoResponseApiModel> ParaPaginaResponse(
        this ResultadoPaginado<JogoDetalheServiceModel> resultado, ListarJogoRequestApiModel request) => new()
    {
        Itens = resultado.Itens.Select(detalhe => detalhe.ParaListarResponse()).ToList(),
        Pagina = request.Pagina,
        TamanhoPagina = request.TamanhoPagina,
        TotalItens = resultado.Total,
        TotalPaginas = (int)Math.Ceiling(resultado.Total / (double)request.TamanhoPagina),
    };
}
