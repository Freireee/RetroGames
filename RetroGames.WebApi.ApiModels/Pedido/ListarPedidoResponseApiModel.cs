namespace RetroGames.WebApi.ApiModels.Pedido;

/// <summary>Um pedido no JSON: situação, data, total e itens.</summary>
public class ListarPedidoResponseApiModel
{
    public int Id { get; set; }

    /// <summary>Data e hora do pedido, em UTC.</summary>
    public DateTime Data { get; set; }

    public decimal Total { get; set; }

    public int IdSituacaoPedido { get; set; }

    /// <summary>Vem de tb_situacao_pedido.</summary>
    public string DescricaoSituacaoPedido { get; set; } = string.Empty;

    public List<ItemListarPedidoResponseApiModel> Itens { get; set; } = [];
}

/// <summary>Um item do pedido: o jogo, a quantidade e o preço pago.</summary>
public class ItemListarPedidoResponseApiModel
{
    public int IdJogo { get; set; }

    /// <summary>Vem de tb_jogo.</summary>
    public string NomeJogo { get; set; } = string.Empty;

    public int Quantidade { get; set; }

    /// <summary>Preço do jogo no momento da compra.</summary>
    public decimal PrecoUnitario { get; set; }

    public decimal Subtotal { get; set; }
}
