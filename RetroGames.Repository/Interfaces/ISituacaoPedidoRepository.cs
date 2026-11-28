using RetroGames.Model.Model;

namespace RetroGames.Repository.Interfaces;

public interface ISituacaoPedidoRepository
{
    /// <summary>Todas as situações de pedido, pela chave.</summary>
    Task<List<SituacaoPedido>> ListarAsync();
}
