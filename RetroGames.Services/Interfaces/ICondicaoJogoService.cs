using RetroGames.Model.Model;

namespace RetroGames.Services.Interfaces;

/// <summary>Leitura das condições de jogo (Novo, Usado, Recondicionado).</summary>
public interface ICondicaoJogoService
{
    /// <summary>Todas as condições, como o Repository entrega.</summary>
    Task<List<CondicaoJogo>> ListarAsync();
}
