using RetroGames.Model.Model;
using RetroGames.Services.ServiceModels;

namespace RetroGames.Services.Interfaces;

/// <summary>Compras do cliente logado (C04 e C05).</summary>
public interface IPedidoService
{
    /// <summary>
    /// Finaliza a compra do usuário logado. De cada item, só valem o id do jogo e a quantidade:
    /// o preço vem do banco. Jogo inexistente ou inativo: JOGO_INDISPONIVEL.
    /// Quantidade maior que o estoque: ESTOQUE_INSUFICIENTE.
    /// </summary>
    Task<PedidoDetalheServiceModel> CriarAsync(List<ItemPedido> itensSolicitados);

    /// <summary>Os pedidos do usuário logado, do mais recente para o mais antigo.</summary>
    Task<List<PedidoDetalheServiceModel>> ListarMeusAsync();
}
