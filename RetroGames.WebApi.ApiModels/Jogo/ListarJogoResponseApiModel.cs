namespace RetroGames.WebApi.ApiModels.Jogo;

/// <summary>Um jogo na listagem do catálogo, já com os dados de plataforma, condição e gêneros.</summary>
public class ListarJogoResponseApiModel
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public int AnoLancamento { get; set; }

    public decimal Preco { get; set; }

    public int Estoque { get; set; }

    public bool Ativo { get; set; }

    /// <summary>Vem de tb_plataforma.</summary>
    public string NomePlataforma { get; set; } = string.Empty;

    /// <summary>Vem de tb_condicao_jogo.</summary>
    public string DescricaoCondicao { get; set; } = string.Empty;

    /// <summary>Nomes dos gêneros do jogo, vindos de tb_genero.</summary>
    public List<string> Generos { get; set; } = [];
}
