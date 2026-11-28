using RetroGames.Model.Model;
using RetroGames.Services.ServiceModels;
using RetroGames.WebApi.ApiModels.Pedido;

namespace RetroGames.WebApi.Mappers;

/// <summary>Conversões do pedido: do carrinho para os itens do Service, e do detalhe para o JSON.</summary>
public static class PedidoMapper
{
    /// <summary>Só o id do jogo e a quantidade: o preço é lido do banco pelo Service.</summary>
    public static List<ItemPedido> ParaItens(this InserirPedidoRequestApiModel request) =>
        request.Itens.Select(item => new ItemPedido { IdJogo = item.IdJogo, Quantidade = item.Quantidade }).ToList();

    public static ListarPedidoResponseApiModel ParaResponse(this PedidoDetalheServiceModel detalhe) => new()
    {
        Id = detalhe.Pedido.Id,
        Data = detalhe.Pedido.Data,
        Total = detalhe.Pedido.Total,
        IdSituacaoPedido = detalhe.Pedido.IdSituacaoPedido,
        DescricaoSituacaoPedido = detalhe.DescricaoSituacaoPedido,
        Itens = detalhe.Itens.Select(item => new ItemListarPedidoResponseApiModel
        {
            IdJogo = item.Item.IdJogo,
            NomeJogo = item.NomeJogo,
            Quantidade = item.Item.Quantidade,
            PrecoUnitario = item.Item.PrecoUnitario,
            Subtotal = item.Item.PrecoUnitario * item.Item.Quantidade,
        }).ToList(),
    };
}
