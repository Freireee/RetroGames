namespace RetroGames.WebApi.ApiModels.Plataforma;

/// <summary>
/// Os dados de uma plataforma que saem no JSON. É o contrato da API com quem a usa:
/// a tabela pode mudar sem quebrar o front-end.
/// </summary>
public class ListarPlataformaResponseApiModel
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string Fabricante { get; set; } = string.Empty;

    public int AnoLancamento { get; set; }
}
