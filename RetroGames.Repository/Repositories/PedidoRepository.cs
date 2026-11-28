using System.Data;
using System.Data.Common;
using RetroGames.Model.Model;
using RetroGames.Repository.Base;
using RetroGames.Repository.Interfaces;

namespace RetroGames.Repository.Repositories;

/// <summary>
/// Todo o SQL da tabela tb_pedido. Participa da transação aberta pelo PedidoService:
/// não abre transação própria.
/// </summary>
public class PedidoRepository(RepositoryConfig config) : RepositoryBase(config), IPedidoRepository
{
    public async Task<int> InserirAsync(Pedido pedido)
    {
        const string sql = """
            INSERT INTO tb_pedido (dt_pedido, vl_total, co_usuario, co_situacao_pedido)
            VALUES (@data, @total, @id_usuario, @id_situacao_pedido)
            """;

        await using var conexao = await CriarConexaoAsync();
        await using var comando = CriarComando(conexao, sql);
        AdicionarParametro(comando, "@data", pedido.Data);
        AdicionarParametro(comando, "@total", pedido.Total);
        AdicionarParametro(comando, "@id_usuario", pedido.IdUsuario);
        AdicionarParametro(comando, "@id_situacao_pedido", pedido.IdSituacaoPedido);

        await ExecutarGravacaoAsync(comando);
        return (int)comando.LastInsertedId;
    }

    public async Task<List<Pedido>> ListarPorUsuarioAsync(int idUsuario)
    {
        const string sql = """
            SELECT co_seq_pedido, dt_pedido, vl_total, co_usuario, co_situacao_pedido
            FROM tb_pedido
            WHERE co_usuario = @id_usuario
            ORDER BY dt_pedido DESC, co_seq_pedido DESC
            """;

        await using var conexao = await CriarConexaoAsync();
        await using var comando = CriarComando(conexao, sql);
        AdicionarParametro(comando, "@id_usuario", idUsuario);
        await using var leitor = await comando.ExecuteReaderAsync();

        var pedidos = new List<Pedido>();
        while (await leitor.ReadAsync())
        {
            pedidos.Add(Mapear(leitor));
        }
        return pedidos;
    }

    private static Pedido Mapear(DbDataReader leitor) => new()
    {
        Id = leitor.GetInt32("co_seq_pedido"),
        Data = DateTime.SpecifyKind(leitor.GetDateTime("dt_pedido"), DateTimeKind.Utc),
        Total = leitor.GetDecimal("vl_total"),
        IdUsuario = leitor.GetInt32("co_usuario"),
        IdSituacaoPedido = leitor.GetInt32("co_situacao_pedido"),
    };
}
