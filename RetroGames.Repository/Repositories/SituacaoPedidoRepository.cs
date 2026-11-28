using System.Data;
using System.Data.Common;
using RetroGames.Model.Model;
using RetroGames.Repository.Base;
using RetroGames.Repository.Interfaces;

namespace RetroGames.Repository.Repositories;

/// <summary>Todo o SQL da tabela tb_situacao_pedido (dados fixos, só lidos).</summary>
public class SituacaoPedidoRepository(RepositoryConfig config) : RepositoryBase(config), ISituacaoPedidoRepository
{
    public async Task<List<SituacaoPedido>> ListarAsync()
    {
        const string sql = """
            SELECT co_situacao_pedido, ds_situacao_pedido
            FROM tb_situacao_pedido
            ORDER BY co_situacao_pedido
            """;

        await using var conexao = await CriarConexaoAsync();
        await using var comando = CriarComando(conexao, sql);
        await using var leitor = await comando.ExecuteReaderAsync();

        var situacoes = new List<SituacaoPedido>();
        while (await leitor.ReadAsync())
        {
            situacoes.Add(Mapear(leitor));
        }
        return situacoes;
    }

    private static SituacaoPedido Mapear(DbDataReader leitor) => new()
    {
        Id = leitor.GetInt32("co_situacao_pedido"),
        Descricao = leitor.GetString("ds_situacao_pedido"),
    };
}
