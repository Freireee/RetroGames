using RetroGames.Model.Model;
using RetroGames.WebApi.ApiModels.CondicaoJogo;

namespace RetroGames.WebApi.Mappers;

/// <summary>Conversões entre a entidade CondicaoJogo e os ApiModels.</summary>
public static class CondicaoJogoMapper
{
    public static ListarCondicaoJogoResponseApiModel ParaResponse(this CondicaoJogo condicao) => new()
    {
        Id = condicao.Id,
        Descricao = condicao.Descricao,
    };

    public static List<ListarCondicaoJogoResponseApiModel> ParaResponse(this IEnumerable<CondicaoJogo> condicoes) =>
        condicoes.Select(condicao => condicao.ParaResponse()).ToList();
}
