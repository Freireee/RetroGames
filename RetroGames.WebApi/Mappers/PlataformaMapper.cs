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

    /// <summary>Converte o corpo do POST na entidade. O id fica 0: quem gera é o banco.</summary>
    public static Plataforma ParaModel(this InserirPlataformaRequestApiModel request) => new()
    {
        Nome = request.Nome,
        Fabricante = request.Fabricante,
        AnoLancamento = request.AnoLancamento,
    };

    /// <summary>Converte o corpo do PUT na entidade, com o id que veio da rota.</summary>
    public static Plataforma ParaModel(this AlterarPlataformaRequestApiModel request, int id) => new()
    {
        Id = id,
        Nome = request.Nome,
        Fabricante = request.Fabricante,
        AnoLancamento = request.AnoLancamento,
    };
}
