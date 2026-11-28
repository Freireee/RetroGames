using RetroGames.Model.Model;
using RetroGames.WebApi.ApiModels.Genero;

namespace RetroGames.WebApi.Mappers;

/// <summary>Conversões entre a entidade Genero e os ApiModels.</summary>
public static class GeneroMapper
{
    public static ListarGeneroResponseApiModel ParaResponse(this Genero genero) => new()
    {
        Id = genero.Id,
        Nome = genero.Nome,
    };

    public static List<ListarGeneroResponseApiModel> ParaResponse(this IEnumerable<Genero> generos) =>
        generos.Select(genero => genero.ParaResponse()).ToList();
}
