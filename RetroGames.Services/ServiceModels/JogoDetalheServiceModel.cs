using RetroGames.Model.Model;

namespace RetroGames.Services.ServiceModels;

/// <summary>
/// Um jogo com os dados que vêm de outras tabelas: o nome da plataforma, a descrição da
/// condição e os gêneros. O Repository lê uma tabela por vez; o JogoService junta tudo
/// com LINQ e devolve este ServiceModel, sem alterar a entidade <see cref="Model.Model.Jogo"/>.
/// </summary>
public class JogoDetalheServiceModel
{
    /// <summary>O jogo, como veio de tb_jogo.</summary>
    public Jogo Jogo { get; set; } = new();

    /// <summary>no_plataforma, de tb_plataforma.</summary>
    public string NomePlataforma { get; set; } = string.Empty;

    /// <summary>ds_condicao_jogo, de tb_condicao_jogo.</summary>
    public string DescricaoCondicaoJogo { get; set; } = string.Empty;

    /// <summary>Gêneros do jogo, de tb_jogo_genero e tb_genero, ordenados por nome.</summary>
    public List<Genero> Generos { get; set; } = [];
}
