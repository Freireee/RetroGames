namespace RetroGames.WebApi.ApiModels.Plataforma;

/// <summary>
/// Corpo do PUT /api/Plataforma/{id}. O PUT substitui o recurso inteiro: vêm todos os campos,
/// mesmo os que não mudaram. O id vem da rota, e não do corpo.
/// </summary>
public class AlterarPlataformaRequestApiModel
{
    public string Nome { get; set; } = string.Empty;

    public string Fabricante { get; set; } = string.Empty;

    public int AnoLancamento { get; set; }
}
