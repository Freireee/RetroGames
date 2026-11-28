using RetroGames.Model.Model;

namespace RetroGames.Services.ServiceModels;

/// <summary>
/// Um pedido com os dados de outras tabelas: a descrição da situação e, em cada item, o
/// nome do jogo. O PedidoService junta tudo com LINQ, como no JogoDetalheServiceModel.
/// </summary>
public class PedidoDetalheServiceModel
{
    /// <summary>O pedido, como veio de tb_pedido.</summary>
    public Pedido Pedido { get; set; } = new();

    /// <summary>ds_situacao_pedido, de tb_situacao_pedido.</summary>
    public string DescricaoSituacaoPedido { get; set; } = string.Empty;

    /// <summary>Os itens do pedido, cada um com o nome do jogo.</summary>
    public List<ItemPedidoDetalheServiceModel> Itens { get; set; } = [];
}

/// <summary>Um item do pedido com o nome do jogo, que vem de tb_jogo.</summary>
public class ItemPedidoDetalheServiceModel
{
    /// <summary>O item, como veio de tb_item_pedido (quantidade e preço pago).</summary>
    public ItemPedido Item { get; set; } = new();

    /// <summary>no_jogo, de tb_jogo.</summary>
    public string NomeJogo { get; set; } = string.Empty;
}
