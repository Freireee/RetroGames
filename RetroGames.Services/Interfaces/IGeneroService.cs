using RetroGames.Model.Model;

namespace RetroGames.Services.Interfaces;

/// <summary>Leitura dos gêneros. Ainda não há regra de negócio.</summary>
public interface IGeneroService
{
    /// <summary>Todos os gêneros, como o Repository entrega.</summary>
    Task<List<Genero>> ListarAsync();
}
