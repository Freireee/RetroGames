using System.Transactions;
using RetroGames.Model.Constantes;
using RetroGames.Model.Model;
using RetroGames.Repository.Interfaces;
using RetroGames.Services.Erros;
using RetroGames.Services.Interfaces;
using RetroGames.Services.ServiceModels;

namespace RetroGames.Services.Services;

/// <summary>
/// Regras da compra. O front-end só informa quais jogos e quantas unidades: o preço, o total,
/// a data e a situação são definidos aqui. Pedido, itens e baixa de estoque são gravados
/// numa única transação: ou a compra inteira é gravada, ou nada é.
/// </summary>
public class PedidoService(IRepositorySet repositorio, IUsuarioAtualService usuarioAtual) : IPedidoService
{
    public async Task<PedidoDetalheServiceModel> CriarAsync(List<ItemPedido> itensSolicitados)
    {
        // A rota exige login: aqui sempre há um usuário.
        var idUsuario = usuarioAtual.Id
            ?? throw new InvalidOperationException("Finalizar compra exige um usuário logado.");

        // O mesmo jogo duas vezes vira um item só (UNIQUE co_pedido, co_jogo).
        var itens = itensSolicitados
            .GroupBy(item => item.IdJogo)
            .Select(grupo => new ItemPedido { IdJogo = grupo.Key, Quantidade = grupo.Sum(item => item.Quantidade) })
            .ToList();

        var jogos = await repositorio.Jogo.BuscarPorIdsAsync(itens.Select(item => item.IdJogo).ToList());

        // Todo jogo do pedido precisa existir e estar ativo.
        if (itens.Any(item => !jogos.Any(jogo => jogo.Id == item.IdJogo && jogo.Ativo)))
        {
            throw new BusinessRuleException(BusinessErrors.JOGO_INDISPONIVEL);
        }

        // Conferência antes de gravar: a mensagem clara no caso comum, sem abrir transação.
        if (itens.Any(item => item.Quantidade > jogos.First(jogo => jogo.Id == item.IdJogo).Estoque))
        {
            throw new BusinessRuleException(BusinessErrors.ESTOQUE_INSUFICIENTE);
        }

        // O preço vem do banco, nunca do front-end: o cliente não escolhe quanto paga.
        foreach (var item in itens)
        {
            item.PrecoUnitario = jogos.First(jogo => jogo.Id == item.IdJogo).Preco;
        }

        var pedido = new Pedido
        {
            Data = DateTime.UtcNow,
            IdUsuario = idUsuario,
            IdSituacaoPedido = SituacaoPedidoIds.Pendente, // todo pedido nasce Pendente
            Total = itens.Sum(item => item.PrecoUnitario * item.Quantidade),
        };

        // Vários comandos (pedido, itens e baixa de cada estoque): uma transação só.
        var transactionOptions = new TransactionOptions
        {
            IsolationLevel = IsolationLevel.ReadCommitted,
            Timeout = TransactionManager.DefaultTimeout,
        };
        using (var transactionScope = new TransactionScope(TransactionScopeOption.Required,
                   transactionOptions, TransactionScopeAsyncFlowOption.Enabled))
        {
            pedido.Id = await repositorio.Pedido.InserirAsync(pedido);

            foreach (var item in itens)
            {
                item.IdPedido = pedido.Id;
                await repositorio.ItemPedido.InserirAsync(item);

                // Se outra compra levou o estoque depois da conferência, a baixa não acontece.
                // A exceção sai do using sem o Complete(): pedido e itens já gravados são desfeitos.
                if (!await repositorio.Jogo.BaixarEstoqueAsync(item.IdJogo, item.Quantidade))
                {
                    throw new BusinessRuleException(BusinessErrors.ESTOQUE_INSUFICIENTE);
                }
            }

            transactionScope.Complete();
        }

        var detalhes = await MontarDetalhesAsync([pedido]);
        return detalhes[0];
    }

    public async Task<List<PedidoDetalheServiceModel>> ListarMeusAsync()
    {
        var idUsuario = usuarioAtual.Id
            ?? throw new InvalidOperationException("Meus pedidos exige um usuário logado.");

        // Só os pedidos do usuário logado: o id vem da sessão, nunca da requisição.
        var pedidos = await repositorio.Pedido.ListarPorUsuarioAsync(idUsuario);
        return await MontarDetalhesAsync(pedidos);
    }

    /// <summary>
    /// Junta pedidos, itens, jogos e situações com LINQ, com um número fixo de consultas
    /// (três), qualquer que seja a quantidade de pedidos.
    /// </summary>
    private async Task<List<PedidoDetalheServiceModel>> MontarDetalhesAsync(List<Pedido> pedidos)
    {
        if (pedidos.Count == 0)
        {
            return [];
        }

        var itens = await repositorio.ItemPedido.ListarPorPedidosAsync(pedidos.Select(pedido => pedido.Id).ToList());
        var jogos = await repositorio.Jogo.BuscarPorIdsAsync(itens.Select(item => item.IdJogo).Distinct().ToList());
        var situacoes = await repositorio.SituacaoPedido.ListarAsync();

        return (from pedido in pedidos
                join situacao in situacoes on pedido.IdSituacaoPedido equals situacao.Id
                select new PedidoDetalheServiceModel
                {
                    Pedido = pedido,
                    DescricaoSituacaoPedido = situacao.Descricao,
                    Itens = (from item in itens
                             where item.IdPedido == pedido.Id
                             join jogo in jogos on item.IdJogo equals jogo.Id
                             select new ItemPedidoDetalheServiceModel { Item = item, NomeJogo = jogo.Nome }).ToList(),
                }).ToList();
    }
}
