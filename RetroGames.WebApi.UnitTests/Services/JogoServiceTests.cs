using Moq;
using RetroGames.Model.Model;
using RetroGames.Repository.Interfaces;
using RetroGames.Repository.Modelos;
using RetroGames.Services.Erros;
using RetroGames.Services.Interfaces;
using RetroGames.Services.Services;

namespace RetroGames.WebApi.UnitTests.Services;

/// <summary>
/// Testes do JogoService. Cada repositório que ele usa vira um mock, e o IRepositorySet
/// simulado devolve todos. O usuário atual também é simulado (visitante, por padrão).
/// </summary>
public class JogoServiceTests
{
    private readonly Mock<IJogoRepository> _jogoRepository = new();
    private readonly Mock<IPlataformaRepository> _plataformaRepository = new();
    private readonly Mock<ICondicaoJogoRepository> _condicaoJogoRepository = new();
    private readonly Mock<IGeneroRepository> _generoRepository = new();
    private readonly Mock<IJogoGeneroRepository> _jogoGeneroRepository = new();
    private readonly Mock<IRepositorySet> _repositorio = new();
    private readonly Mock<IUsuarioAtualService> _usuarioAtual = new();

    public JogoServiceTests()
    {
        _repositorio.Setup(repositorio => repositorio.Jogo).Returns(_jogoRepository.Object);
        _repositorio.Setup(repositorio => repositorio.Plataforma).Returns(_plataformaRepository.Object);
        _repositorio.Setup(repositorio => repositorio.CondicaoJogo).Returns(_condicaoJogoRepository.Object);
        _repositorio.Setup(repositorio => repositorio.Genero).Returns(_generoRepository.Object);
        _repositorio.Setup(repositorio => repositorio.JogoGenero).Returns(_jogoGeneroRepository.Object);
    }

    private JogoService CriarService() => new(_repositorio.Object, _usuarioAtual.Object);

    /// <summary>Um jogo válido para os testes de inclusão: cada teste muda só o que interessa.</summary>
    private static Jogo NovoJogo() => new()
    {
        Nome = "Chrono Trigger",
        AnoLancamento = 1995,
        Preco = 899.90m,
        Estoque = 1,
        IdPlataforma = 1,
        IdCondicaoJogo = 1,
    };

    /// <summary>Plataforma 1, condição 1 e gênero 1 existem.</summary>
    private void ConfigurarReferenciasExistentes()
    {
        _plataformaRepository.Setup(repositorio => repositorio.BuscarPorIdAsync(1))
            .ReturnsAsync(new Plataforma { Id = 1, Nome = "Super Nintendo" });
        _condicaoJogoRepository.Setup(repositorio => repositorio.ListarAsync())
            .ReturnsAsync([new CondicaoJogo { Id = 1, Descricao = "Novo" }]);
        _generoRepository.Setup(repositorio => repositorio.ListarAsync())
            .ReturnsAsync([new Genero { Id = 1, Nome = "RPG" }]);
    }

    [Fact]
    public async Task Inserir_PlataformaInexistente_LancaPlataformaNaoEncontradaENaoGrava()
    {
        // Arrange: a plataforma 99 não existe
        _plataformaRepository.Setup(repositorio => repositorio.BuscarPorIdAsync(99)).ReturnsAsync((Plataforma?)null);
        var jogo = NovoJogo();
        jogo.IdPlataforma = 99;
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(() => service.InserirAsync(jogo, [1]));

        // Assert
        Assert.Equal(BusinessErrors.PLATAFORMA_NAO_ENCONTRADA, excecao.Erro);
        _jogoRepository.Verify(repositorio => repositorio.InserirAsync(It.IsAny<Jogo>()), Times.Never);
    }

    [Fact]
    public async Task Inserir_CondicaoInexistente_LancaCondicaoNaoEncontradaENaoGrava()
    {
        // Arrange: tudo existe, menos a condição 99
        ConfigurarReferenciasExistentes();
        var jogo = NovoJogo();
        jogo.IdCondicaoJogo = 99;
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(() => service.InserirAsync(jogo, [1]));

        // Assert
        Assert.Equal(BusinessErrors.CONDICAO_NAO_ENCONTRADA, excecao.Erro);
        _jogoRepository.Verify(repositorio => repositorio.InserirAsync(It.IsAny<Jogo>()), Times.Never);
    }

    [Fact]
    public async Task Inserir_GeneroInexistente_LancaGeneroNaoEncontradoENaoGrava()
    {
        // Arrange: o gênero 1 existe, o 99 não
        ConfigurarReferenciasExistentes();
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(() => service.InserirAsync(NovoJogo(), [1, 99]));

        // Assert
        Assert.Equal(BusinessErrors.GENERO_NAO_ENCONTRADO, excecao.Erro);
        _jogoRepository.Verify(repositorio => repositorio.InserirAsync(It.IsAny<Jogo>()), Times.Never);
    }

    [Fact]
    public async Task Listar_FiltrandoPorGenero_EnviaSoOsIdsDosJogosDoGenero()
    {
        // Arrange: os jogos 1 e 3 são do gênero 2; o jogo 5 é do gênero 4
        _jogoGeneroRepository.Setup(repositorio => repositorio.ListarTodosAsync()).ReturnsAsync(
        [
            new JogoGenero { IdJogo = 1, IdGenero = 2 },
            new JogoGenero { IdJogo = 3, IdGenero = 2 },
            new JogoGenero { IdJogo = 5, IdGenero = 4 },
        ]);
        _jogoRepository.Setup(repositorio => repositorio.ListarAsync(It.IsAny<JogoFiltro>()))
            .ReturnsAsync(new ResultadoPaginado<Jogo>());
        var service = CriarService();

        // Act
        await service.ListarAsync(new JogoFiltro(), idGenero: 2);

        // Assert: o filtro que chegou ao Repository tem só os ids 1 e 3 (LINQ, sem banco)
        _jogoRepository.Verify(repositorio => repositorio.ListarAsync(
            It.Is<JogoFiltro>(filtro => filtro.Ids != null && filtro.Ids.SequenceEqual(new[] { 1, 3 }))), Times.Once);
    }

    [Fact]
    public async Task Listar_SemGenero_NaoConsultaVinculosNemRestringeIds()
    {
        // Arrange
        _jogoRepository.Setup(repositorio => repositorio.ListarAsync(It.IsAny<JogoFiltro>()))
            .ReturnsAsync(new ResultadoPaginado<Jogo>());
        var service = CriarService();

        // Act
        await service.ListarAsync(new JogoFiltro());

        // Assert
        _jogoGeneroRepository.Verify(repositorio => repositorio.ListarTodosAsync(), Times.Never);
        _jogoRepository.Verify(repositorio => repositorio.ListarAsync(It.Is<JogoFiltro>(filtro => filtro.Ids == null)), Times.Once);
    }

    [Fact]
    public async Task Listar_PaginaComJogos_MontaNomePlataformaEDescricaoCondicao()
    {
        // Arrange: o Repository de jogos só tem os ids; os nomes vêm de outras tabelas
        _jogoRepository.Setup(repositorio => repositorio.ListarAsync(It.IsAny<JogoFiltro>())).ReturnsAsync(
            new ResultadoPaginado<Jogo>
            {
                Itens = [new Jogo { Id = 10, Nome = "Super Mario World", IdPlataforma = 1, IdCondicaoJogo = 2 }],
                Total = 1,
            });
        _plataformaRepository.Setup(repositorio => repositorio.ListarAsync())
            .ReturnsAsync([new Plataforma { Id = 1, Nome = "Super Nintendo" }]);
        _condicaoJogoRepository.Setup(repositorio => repositorio.ListarAsync())
            .ReturnsAsync([new CondicaoJogo { Id = 1, Descricao = "Novo" }, new CondicaoJogo { Id = 2, Descricao = "Usado" }]);
        _generoRepository.Setup(repositorio => repositorio.ListarAsync())
            .ReturnsAsync([new Genero { Id = 3, Nome = "Plataforma" }]);
        _jogoGeneroRepository.Setup(repositorio => repositorio.ListarPorJogosAsync(It.IsAny<List<int>>()))
            .ReturnsAsync([new JogoGenero { IdJogo = 10, IdGenero = 3 }]);
        var service = CriarService();

        // Act
        var resultado = await service.ListarAsync(new JogoFiltro());

        // Assert: o LINQ juntou o jogo com a plataforma, a condição e os gêneros
        var detalhe = Assert.Single(resultado.Itens);
        Assert.Equal("Super Nintendo", detalhe.NomePlataforma);
        Assert.Equal("Usado", detalhe.DescricaoCondicaoJogo);
        Assert.Equal("Plataforma", Assert.Single(detalhe.Generos).Nome);
        Assert.Equal(1, resultado.Total);
    }

    [Fact]
    public async Task BuscarPorId_IdInexistente_LancaJogoNaoEncontrado()
    {
        // Arrange
        _jogoRepository.Setup(repositorio => repositorio.BuscarPorIdAsync(99)).ReturnsAsync((Jogo?)null);
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(() => service.BuscarPorIdAsync(99));

        // Assert
        Assert.Equal(BusinessErrors.JOGO_NAO_ENCONTRADO, excecao.Erro);
    }

    [Fact]
    public async Task Desativar_IdInexistente_LancaJogoNaoEncontradoENaoDesativa()
    {
        // Arrange
        _jogoRepository.Setup(repositorio => repositorio.BuscarPorIdAsync(99)).ReturnsAsync((Jogo?)null);
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(() => service.DesativarAsync(99));

        // Assert
        Assert.Equal(BusinessErrors.JOGO_NAO_ENCONTRADO, excecao.Erro);
        _jogoRepository.Verify(repositorio => repositorio.DesativarAsync(It.IsAny<int>()), Times.Never);
    }
}
