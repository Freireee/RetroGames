using RetroGames.Model.Model;
using RetroGames.Repository.Interfaces;
using RetroGames.Services.Interfaces;

namespace RetroGames.Services.Services;

/// <summary>
/// Leitura das condições de jogo. Mesmo sem regra, existe para que o controller fale só com
/// Services, nunca direto com o Repository.
/// </summary>
public class CondicaoJogoService(IRepositorySet repositorio) : ICondicaoJogoService
{
    public async Task<List<CondicaoJogo>> ListarAsync()
    {
        return await repositorio.CondicaoJogo.ListarAsync();
    }
}
