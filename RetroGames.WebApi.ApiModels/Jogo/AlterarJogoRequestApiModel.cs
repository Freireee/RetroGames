namespace RetroGames.WebApi.ApiModels.Jogo;

/// <summary>
/// Corpo do PUT /api/Jogo/{id}. Os mesmos campos da inclusão, mais ativo: com ele, um jogo
/// desativado pode ser reativado. O id vem da rota.
/// </summary>
public class AlterarJogoRequestApiModel
{
    public string Nome { get; set; } = string.Empty;

    /// <summary>Opcional. Vazia vira null.</summary>
    public string? Descricao { get; set; }

    public int AnoLancamento { get; set; }

    public decimal Preco { get; set; }

    public int Estoque { get; set; }

    public bool Ativo { get; set; }

    public int IdPlataforma { get; set; }

    public int IdCondicaoJogo { get; set; }

    /// <summary>A nova lista de gêneros: substitui a anterior.</summary>
    public List<int> IdsGeneros { get; set; } = [];
}
