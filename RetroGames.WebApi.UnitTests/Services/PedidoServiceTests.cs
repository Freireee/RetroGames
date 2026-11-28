using Moq;
using RetroGames.Model.Constantes;
using RetroGames.Model.Model;
using RetroGames.Repository.Interfaces;
using RetroGames.Services.Erros;
using RetroGames.Services.Interfaces;
using RetroGames.Services.Services;

namespace RetroGames.WebApi.UnitTests.Services;

/// <summary>
/// Testes do PedidoService (C04 e C05). Os repositórios e o usuário logado são mocks:
/// nenhum teste usa banco.
/// </summary>
public class PedidoServiceTests
{
    private readonly Mock<IJogoRepository> _jogoRepository = new();
    private readonly Mock<IPedidoRepository> _pedidoRepository = new();
    private readonly Mock<IItemPedidoRepository> _itemPedidoRepository = new();
    private readonly Mock<ISituacaoPedidoRepository> _situacaoPedidoRepository = new();
    private readonly Mock<IRepositorySet> _repositorio = new();
    private readonly Mock<IUsuarioAtualService> _usuarioAtual = new();

    public PedidoServiceTests()
    {
        _repositorio.Setup(repositorio => repositorio.Jogo).Returns(_jogoRepository.Object);
        _repositorio.Setup(repositorio => repositorio.Pedido).Returns(_pedidoRepository.Object);
        _repositorio.Setup(repositorio => repositorio.ItemPedido).Returns(_itemPedidoRepository.Object);
        _repositorio.Setup(repositorio => repositorio.SituacaoPedido).Returns(_situacaoPedidoRepository.Object);

        // O cliente 7 está logado.
        _usuarioAtual.Setup(usuario => usuario.Id).Returns(7);

        _situacaoPedidoRepository.Setup(repositorio => repositorio.ListarAsync())
            .ReturnsAsync([new SituacaoPedido { Id = SituacaoPedidoIds.Pendente, Descricao = "Pendente" }]);
    }

    private PedidoService CriarService() => new(_repositorio.Object, _usuarioAtual.Object);

    /// <summary>O banco tem estes jogos: Zelda (R$ 100, 5 unidades) e um jogo inativo.</summary>
    private void ConfigurarJogos()
    {
        _jogoRepository.Setup(repositorio => repositorio.BuscarPorIdsAsync(It.IsAny<List<int>>())).ReturnsAsync(
        [
            new Jogo { Id = 1, Nome = "Zelda", Preco = 100m, Estoque = 5, Ativo = true },
            new Jogo { Id = 3, Nome = "Jogo antigo", Preco = 10m, Estoque = 9, Ativo = false },
        ]);
    }

    [Fact]
    public async Task Criar_JogoInexistente_LancaJogoIndisponivelENaoGrava()
    {
        // Arrange: o jogo 99 não existe no banco
        ConfigurarJogos();
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.CriarAsync([new ItemPedido { IdJogo = 99, Quantidade = 1 }]));

        // Assert
        Assert.Equal(BusinessErrors.JOGO_INDISPONIVEL, excecao.Erro);
        _pedidoRepository.Verify(repositorio => repositorio.InserirAsync(It.IsAny<Pedido>()), Times.Never);
    }

    [Fact]
    public async Task Criar_JogoInativo_LancaJogoIndisponivelENaoGrava()
    {
        // Arrange: o jogo 3 existe, mas está inativo
        ConfigurarJogos();
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.CriarAsync([new ItemPedido { IdJogo = 3, Quantidade = 1 }]));

        // Assert
        Assert.Equal(BusinessErrors.JOGO_INDISPONIVEL, excecao.Erro);
        _pedidoRepository.Verify(repositorio => repositorio.InserirAsync(It.IsAny<Pedido>()), Times.Never);
    }

    [Fact]
    public async Task Criar_QuantidadeMaiorQueEstoque_LancaEstoqueInsuficienteENaoGravaNada()
    {
        // Arrange: Zelda tem 5 unidades; o cliente pede 6
        ConfigurarJogos();
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.CriarAsync([new ItemPedido { IdJogo = 1, Quantidade = 6 }]));

        // Assert: nem pedido, nem itens, nem baixa de estoque
        Assert.Equal(BusinessErrors.ESTOQUE_INSUFICIENTE, excecao.Erro);
        _pedidoRepository.Verify(repositorio => repositorio.InserirAsync(It.IsAny<Pedido>()), Times.Never);
        _itemPedidoRepository.Verify(repositorio => repositorio.InserirAsync(It.IsAny<ItemPedido>()), Times.Never);
        _jogoRepository.Verify(repositorio => repositorio.BaixarEstoqueAsync(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task Criar_EstoqueAcabaDuranteAGravacao_LancaEstoqueInsuficiente()
    {
        // Arrange: a conferência passou, mas outra compra levou o estoque antes da baixa
        ConfigurarJogos();
        _pedidoRepository.Setup(repositorio => repositorio.InserirAsync(It.IsAny<Pedido>())).ReturnsAsync(10);
        _jogoRepository.Setup(repositorio => repositorio.BaixarEstoqueAsync(1, 2)).ReturnsAsync(false);
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.CriarAsync([new ItemPedido { IdJogo = 1, Quantidade = 2 }]));

        // Assert: o erro sai da transação sem o Complete(), e o banco desfaz pedido e itens
        Assert.Equal(BusinessErrors.ESTOQUE_INSUFICIENTE, excecao.Erro);
    }

    [Fact]
    public async Task Criar_PedidoValido_GravaPendenteComPrecoDoBancoEBaixaEstoque()
    {
        // Arrange: o front-end manda um preço falso (R$ 0,01): ele deve ser ignorado
        ConfigurarJogos();
        _pedidoRepository.Setup(repositorio => repositorio.InserirAsync(It.IsAny<Pedido>())).ReturnsAsync(10);
        _jogoRepository.Setup(repositorio => repositorio.BaixarEstoqueAsync(1, 2)).ReturnsAsync(true);
        _itemPedidoRepository.Setup(repositorio => repositorio.ListarPorPedidosAsync(It.IsAny<List<int>>()))
            .ReturnsAsync([new ItemPedido { IdPedido = 10, IdJogo = 1, Quantidade = 2, PrecoUnitario = 100m }]);
        var service = CriarService();

        // Act
        var pedido = await service.CriarAsync([new ItemPedido { IdJogo = 1, Quantidade = 2, PrecoUnitario = 0.01m }]);

        // Assert: total calculado com o preço do banco, pedido Pendente do usuário logado
        Assert.Equal(10, pedido.Pedido.Id);
        Assert.Equal(200m, pedido.Pedido.Total);
        Assert.Equal(SituacaoPedidoIds.Pendente, pedido.Pedido.IdSituacaoPedido);
        Assert.Equal(7, pedido.Pedido.IdUsuario);
        Assert.Equal("Zelda", Assert.Single(pedido.Itens).NomeJogo);
        _itemPedidoRepository.Verify(repositorio => repositorio.InserirAsync(
            It.Is<ItemPedido>(item => item.IdPedido == 10 && item.PrecoUnitario == 100m && item.Quantidade == 2)), Times.Once);
        _jogoRepository.Verify(repositorio => repositorio.BaixarEstoqueAsync(1, 2), Times.Once);
    }

    [Fact]
    public async Task ListarMeus_UsuarioLogado_ConsultaSoOsPedidosDele()
    {
        // Arrange: o cliente 7 não tem pedidos
        _pedidoRepository.Setup(repositorio => repositorio.ListarPorUsuarioAsync(7)).ReturnsAsync([]);
        var service = CriarService();

        // Act
        var pedidos = await service.ListarMeusAsync();

        // Assert: o id veio da sessão (7), e nunca de outro usuário
        Assert.Empty(pedidos);
        _pedidoRepository.Verify(repositorio => repositorio.ListarPorUsuarioAsync(7), Times.Once);
        _pedidoRepository.Verify(repositorio => repositorio.ListarPorUsuarioAsync(It.Is<int>(id => id != 7)), Times.Never);
    }
}
