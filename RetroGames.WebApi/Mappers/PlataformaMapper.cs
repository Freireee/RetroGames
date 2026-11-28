using RetroGames.Model.Model;
using RetroGames.WebApi.ApiModels.Plataforma;

namespace RetroGames.WebApi.Mappers;

/// <summary>Conversões entre a entidade Plataforma e os ApiModels, escritas à mão, campo a campo.</summary>
public static class PlataformaMapper
{
    public static ListarPlataformaResponseApiModel ParaResponse(this Plataforma plataforma) => new()
    {
        Id = plataforma.Id,
        Nome = plataforma.Nome,
        Fabricante = plataforma.Fabricante,
        AnoLancamento = plataforma.AnoLancamento,
    };

    public static List<ListarPlataformaResponseApiModel> ParaResponse(this IEnumerable<Plataforma> plataformas) =>
        plataformas.Select(plataforma => plataforma.ParaResponse()).ToList();
}
