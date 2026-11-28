using RetroGames.Model.Model;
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
        IncluirInativos = request.IncluirInativos,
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

    /// <summary>
    /// Converte o corpo do POST na entidade. Os gêneros não entram aqui: o controller os
    /// entrega ao Service à parte. Ativo e data de cadastro são definidos pelo Service.
    /// </summary>
    public static Jogo ParaModel(this InserirJogoRequestApiModel request) => new()
    {
        Nome = request.Nome,
        Descricao = DescricaoOuNulo(request.Descricao),
        AnoLancamento = request.AnoLancamento,
        Preco = request.Preco,
        Estoque = request.Estoque,
        IdPlataforma = request.IdPlataforma,
        IdCondicaoJogo = request.IdCondicaoJogo,
    };

    /// <summary>Converte o corpo do PUT na entidade, com o id que veio da rota.</summary>
    public static Jogo ParaModel(this AlterarJogoRequestApiModel request, int id) => new()
    {
        Id = id,
        Nome = request.Nome,
        Descricao = DescricaoOuNulo(request.Descricao),
        AnoLancamento = request.AnoLancamento,
        Preco = request.Preco,
        Estoque = request.Estoque,
        Ativo = request.Ativo,
        IdPlataforma = request.IdPlataforma,
        IdCondicaoJogo = request.IdCondicaoJogo,
    };

    /// <summary>Descrição vazia ou só com espaços vira null (ds_jogo é a única coluna opcional).</summary>
    private static string? DescricaoOuNulo(string? descricao) =>
        string.IsNullOrWhiteSpace(descricao) ? null : descricao.Trim();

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
