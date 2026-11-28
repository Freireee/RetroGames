namespace RetroGames.WebApi.ApiModels.Jogo;

/// <summary>
/// Corpo do POST /api/Jogo. Não tem id, ativo nem data de cadastro: o jogo nasce ativo e
/// esses valores são definidos pelo sistema, nunca pelo cliente.
/// </summary>
public class InserirJogoRequestApiModel
{
    public string Nome { get; set; } = string.Empty;

    /// <summary>Opcional. Vazia vira null.</summary>
    public string? Descricao { get; set; }

    public int AnoLancamento { get; set; }

    public decimal Preco { get; set; }

    public int Estoque { get; set; }

    public int IdPlataforma { get; set; }

    public int IdCondicaoJogo { get; set; }

    /// <summary>Ids dos gêneros do jogo; ao menos um (RN05).</summary>
    public List<int> IdsGeneros { get; set; } = [];
}
