using RetroGames.Model.Model;

namespace RetroGames.Repository.Interfaces;

public interface IItemPedidoRepository
{
    /// <summary>Grava um item do pedido.</summary>
    Task InserirAsync(ItemPedido item);

    /// <summary>Os itens de vários pedidos, numa única consulta.</summary>
    Task<List<ItemPedido>> ListarPorPedidosAsync(List<int> idsPedidos);
}
