using RetroGames.Model.Model;
using RetroGames.Repository.Interfaces;
using RetroGames.Services.Interfaces;

namespace RetroGames.Services.Services;

/// <summary>
/// Leitura dos gêneros. Mesmo sem regra, existe para que o controller fale só com Services,
/// nunca direto com o Repository.
/// </summary>
public class GeneroService(IRepositorySet repositorio) : IGeneroService
{
    public async Task<List<Genero>> ListarAsync()
    {
        return await repositorio.Genero.ListarAsync();
    }
}
