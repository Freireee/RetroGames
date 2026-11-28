using RetroGames.Model.Model;

namespace RetroGames.Services.Interfaces;

/// <summary>Regras de negócio das plataformas (RN01 e RN02).</summary>
public interface IPlataformaService
{
    /// <summary>Todas as plataformas, ordenadas por nome.</summary>
    Task<List<Plataforma>> ListarAsync();

    /// <summary>A plataforma do id informado. Se não existir: PLATAFORMA_NAO_ENCONTRADA.</summary>
    Task<Plataforma> BuscarPorIdAsync(int id);

    /// <summary>Grava uma nova plataforma e a devolve com o id gerado. Nome repetido: PLATAFORMA_NOME_DUPLICADO.</summary>
    Task<Plataforma> InserirAsync(Plataforma plataforma);

    /// <summary>Altera nome, fabricante e ano e devolve a plataforma alterada.</summary>
    Task<Plataforma> AlterarAsync(Plataforma plataforma);

    /// <summary>Exclui a plataforma. Com jogos vinculados: PLATAFORMA_POSSUI_JOGOS.</summary>
    Task ExcluirAsync(int id);
}
