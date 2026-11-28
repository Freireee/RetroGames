namespace RetroGames.WebApi.ApiModels.Pedido;

/// <summary>
/// Corpo do POST /api/Pedido: só os jogos e as quantidades. Preço, total, data e situação
/// não vêm do cliente: são definidos pela API.
/// </summary>
public class InserirPedidoRequestApiModel
{
    public List<ItemInserirPedidoRequestApiModel> Itens { get; set; } = [];
}

/// <summary>Um item do carrinho: qual jogo e quantas unidades.</summary>
public class ItemInserirPedidoRequestApiModel
{
    public int IdJogo { get; set; }

    public int Quantidade { get; set; }
}
