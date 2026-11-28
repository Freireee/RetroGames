using RetroGames.Model.Model;
using RetroGames.Repository.Modelos;
using RetroGames.Services.ServiceModels;

namespace RetroGames.Services.Interfaces;

/// <summary>Catálogo e regras de negócio dos jogos (RN03 e RN05).</summary>
public interface IJogoService
{
    /// <summary>
    /// Uma página do catálogo, com o detalhe de cada jogo e o total encontrado. Os filtros e a
    /// paginação vêm no <paramref name="filtro"/>; o filtro por gênero, que depende de outra
    /// tabela, vem à parte em <paramref name="idGenero"/> e é resolvido no Service.
    /// </summary>
    Task<ResultadoPaginado<JogoDetalheServiceModel>> ListarAsync(JogoFiltro filtro, int? idGenero = null);

    /// <summary>O detalhe do jogo. Se não existir: JOGO_NAO_ENCONTRADO.</summary>
    Task<JogoDetalheServiceModel> BuscarPorIdAsync(int id);

    /// <summary>Grava o jogo, ativo, com os gêneros informados, e devolve o detalhe do jogo criado.</summary>
    Task<JogoDetalheServiceModel> InserirAsync(Jogo jogo, List<int> idsGeneros);

    /// <summary>Altera o jogo e troca os gêneros, e devolve o detalhe do jogo alterado.</summary>
    Task<JogoDetalheServiceModel> AlterarAsync(Jogo jogo, List<int> idsGeneros);

    /// <summary>Marca o jogo como inativo. O jogo nunca é apagado (RN03).</summary>
    Task DesativarAsync(int id);
}
