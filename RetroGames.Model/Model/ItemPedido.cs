namespace RetroGames.Model.Model;

/// <summary>Um jogo dentro de um pedido. Tabela: tb_item_pedido.</summary>
public class ItemPedido
{
    /// <summary>co_seq_item_pedido</summary>
    public int Id { get; set; }

    /// <summary>qt_item</summary>
    public int Quantidade { get; set; }

    /// <summary>vl_unitario (preço do jogo no momento da compra)</summary>
    public decimal PrecoUnitario { get; set; }

    /// <summary>co_pedido (FK para tb_pedido)</summary>
    public int IdPedido { get; set; }

    /// <summary>co_jogo (FK para tb_jogo)</summary>
    public int IdJogo { get; set; }
}
