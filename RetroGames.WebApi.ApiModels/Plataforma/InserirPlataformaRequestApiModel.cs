namespace RetroGames.WebApi.ApiModels.Plataforma;

/// <summary>
/// Corpo do POST /api/Plataforma. Só os campos que o cliente pode enviar: o id é gerado
/// pelo banco e nunca vem do cliente.
/// </summary>
public class InserirPlataformaRequestApiModel
{
    public string Nome { get; set; } = string.Empty;

    public string Fabricante { get; set; } = string.Empty;

    public int AnoLancamento { get; set; }
}
