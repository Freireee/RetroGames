using RetroGames.Repository.Base;
using RetroGames.Repository.Interfaces;

namespace RetroGames.Repository.Repositories;

/// <summary>
/// Reúne os repositórios num só objeto, todos com a mesma <see cref="RepositoryConfig"/>.
/// Tabela nova no sistema: cria-se o Repository dela e o conjunto ganha uma propriedade.
/// </summary>
public class RepositorySet(RepositoryConfig config) : IRepositorySet
{
    public IPlataformaRepository Plataforma { get; } = new PlataformaRepository(config);

    public IJogoRepository Jogo { get; } = new JogoRepository(config);

    public IJogoGeneroRepository JogoGenero { get; } = new JogoGeneroRepository(config);

    public IGeneroRepository Genero { get; } = new GeneroRepository(config);

    public ICondicaoJogoRepository CondicaoJogo { get; } = new CondicaoJogoRepository(config);

    public IUsuarioRepository Usuario { get; } = new UsuarioRepository(config);

    public IPedidoRepository Pedido { get; } = new PedidoRepository(config);

    public IItemPedidoRepository ItemPedido { get; } = new ItemPedidoRepository(config);

    public ISituacaoPedidoRepository SituacaoPedido { get; } = new SituacaoPedidoRepository(config);
}
