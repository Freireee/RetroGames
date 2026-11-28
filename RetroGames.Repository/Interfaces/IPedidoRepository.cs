using RetroGames.Model.Model;

namespace RetroGames.Repository.Interfaces;

public interface IPedidoRepository
{
    /// <summary>Grava o pedido e devolve o id gerado.</summary>
    Task<int> InserirAsync(Pedido pedido);

    /// <summary>Pedidos de um usuário, do mais recente para o mais antigo.</summary>
    Task<List<Pedido>> ListarPorUsuarioAsync(int idUsuario);
}
