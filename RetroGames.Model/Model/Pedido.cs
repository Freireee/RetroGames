namespace RetroGames.Model.Model;

/// <summary>Pedido de um cliente. Tabela: tb_pedido.</summary>
public class Pedido
{
    /// <summary>co_seq_pedido</summary>
    public int Id { get; set; }

    /// <summary>dt_pedido (UTC)</summary>
    public DateTime Data { get; set; }

    /// <summary>vl_total (calculado no Service, nunca vindo do front-end)</summary>
    public decimal Total { get; set; }

    /// <summary>co_usuario (FK para tb_usuario)</summary>
    public int IdUsuario { get; set; }

    /// <summary>co_situacao_pedido (FK para tb_situacao_pedido)</summary>
    public int IdSituacaoPedido { get; set; }
}
