namespace RetroGames.WebApi.ApiModels.Jogo;

/// <summary>
/// Parâmetros da listagem de jogos, lidos da query string
/// (GET /api/Jogo?busca=zelda&amp;idPlataforma=2&amp;pagina=1). Todos são opcionais.
/// </summary>
public class ListarJogoRequestApiModel
{
    /// <summary>Parte do nome do jogo.</summary>
    public string? Busca { get; set; }

    /// <summary>Só os jogos desta plataforma.</summary>
    public int? IdPlataforma { get; set; }

    /// <summary>Só os jogos deste gênero.</summary>
    public int? IdGenero { get; set; }

    /// <summary>Inclui os jogos inativos. Só vale para o administrador (RN04).</summary>
    public bool IncluirInativos { get; set; }

    /// <summary>Página desejada, começando em 1.</summary>
    public int Pagina { get; set; } = 1;

    /// <summary>Quantidade de jogos por página.</summary>
    public int TamanhoPagina { get; set; } = 12;
}
