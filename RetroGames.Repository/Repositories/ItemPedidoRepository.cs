using System.Data;
using System.Data.Common;
using RetroGames.Model.Model;
using RetroGames.Repository.Base;
using RetroGames.Repository.Interfaces;

namespace RetroGames.Repository.Repositories;

/// <summary>
/// Todo o SQL da tabela tb_item_pedido. Participa da transação aberta pelo PedidoService.
/// </summary>
public class ItemPedidoRepository(RepositoryConfig config) : RepositoryBase(config), IItemPedidoRepository
{
    public async Task InserirAsync(ItemPedido item)
    {
        const string sql = """
            INSERT INTO tb_item_pedido (qt_item, vl_unitario, co_pedido, co_jogo)
            VALUES (@quantidade, @preco_unitario, @id_pedido, @id_jogo)
            """;

        await using var conexao = await CriarConexaoAsync();
        await using var comando = CriarComando(conexao, sql);
        AdicionarParametro(comando, "@quantidade", item.Quantidade);
        AdicionarParametro(comando, "@preco_unitario", item.PrecoUnitario);
        AdicionarParametro(comando, "@id_pedido", item.IdPedido);
        AdicionarParametro(comando, "@id_jogo", item.IdJogo);

        // UNIQUE (co_pedido, co_jogo): 1062 vira RegistroDuplicadoException
        await ExecutarGravacaoAsync(comando);
    }

    public async Task<List<ItemPedido>> ListarPorPedidosAsync(List<int> idsPedidos)
    {
        if (idsPedidos.Count == 0)
        {
            return [];
        }

        // Um parâmetro por pedido (@id0, @id1...): todos os itens numa única consulta.
        var parametros = idsPedidos.Select((_, indice) => $"@id{indice}");
        var sql = $"""
            SELECT co_seq_item_pedido, qt_item, vl_unitario, co_pedido, co_jogo
            FROM tb_item_pedido
            WHERE co_pedido IN ({string.Join(", ", parametros)})
            ORDER BY co_pedido, co_seq_item_pedido
            """;

        await using var conexao = await CriarConexaoAsync();
        await using var comando = CriarComando(conexao, sql);
        for (var indice = 0; indice < idsPedidos.Count; indice++)
        {
            AdicionarParametro(comando, $"@id{indice}", idsPedidos[indice]);
        }
        await using var leitor = await comando.ExecuteReaderAsync();

        var itens = new List<ItemPedido>();
        while (await leitor.ReadAsync())
        {
            itens.Add(Mapear(leitor));
        }
        return itens;
    }

    private static ItemPedido Mapear(DbDataReader leitor) => new()
    {
        Id = leitor.GetInt32("co_seq_item_pedido"),
        Quantidade = leitor.GetInt32("qt_item"),
        PrecoUnitario = leitor.GetDecimal("vl_unitario"),
        IdPedido = leitor.GetInt32("co_pedido"),
        IdJogo = leitor.GetInt32("co_jogo"),
    };
}
