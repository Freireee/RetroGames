using Moq;
using RetroGames.Model.Model;
using RetroGames.Repository.Base;
using RetroGames.Repository.Interfaces;
using RetroGames.Services.Erros;
using RetroGames.Services.Services;

namespace RetroGames.WebApi.UnitTests.Services;

/// <summary>
/// Testes do PlataformaService. O Repository é um mock (Moq): devolve o que o teste mandar
/// e registra as chamadas. Nenhum teste usa banco nem connection string.
/// </summary>
public class PlataformaServiceTests
{
    private readonly Mock<IPlataformaRepository> _plataformaRepository = new();
    private readonly Mock<IRepositorySet> _repositorio = new();

    public PlataformaServiceTests()
    {
        // O xUnit cria uma instância da classe por teste: cada teste começa com mocks novos.
        _repositorio.Setup(repositorio => repositorio.Plataforma).Returns(_plataformaRepository.Object);
    }

    private PlataformaService CriarService() => new(_repositorio.Object);

    [Fact]
    public async Task BuscarPorId_IdInexistente_LancaNaoEncontrada()
    {
        // Arrange: o Repository não encontra nada (devolve null)
        _plataformaRepository.Setup(repositorio => repositorio.BuscarPorIdAsync(99)).ReturnsAsync((Plataforma?)null);
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(() => service.BuscarPorIdAsync(99));

        // Assert: confere o erro do catálogo, e não o texto da mensagem
        Assert.Equal(BusinessErrors.PLATAFORMA_NAO_ENCONTRADA, excecao.Erro);
    }

    [Fact]
    public async Task Inserir_NomeJaCadastrado_LancaNomeDuplicadoENaoGrava()
    {
        // Arrange: já existe uma plataforma com o nome (RN01)
        _plataformaRepository.Setup(repositorio => repositorio.ExisteComNomeAsync("Super Nintendo", It.IsAny<int?>()))
            .ReturnsAsync(true);
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.InserirAsync(new Plataforma { Nome = "Super Nintendo", Fabricante = "Nintendo", AnoLancamento = 1990 }));

        // Assert: o erro certo, e nada foi gravado
        Assert.Equal(BusinessErrors.PLATAFORMA_NOME_DUPLICADO, excecao.Erro);
        _plataformaRepository.Verify(repositorio => repositorio.InserirAsync(It.IsAny<Plataforma>()), Times.Never);
    }

    [Fact]
    public async Task Inserir_RepositoryLancaRegistroDuplicado_LancaNomeDuplicado()
    {
        // Arrange: a conferência passa, mas outra requisição gravou o mesmo nome antes do INSERT
        // e o UNIQUE do banco recusou (erro 1062, convertido pelo Repository)
        _plataformaRepository.Setup(repositorio => repositorio.ExisteComNomeAsync(It.IsAny<string>(), It.IsAny<int?>()))
            .ReturnsAsync(false);
        _plataformaRepository.Setup(repositorio => repositorio.InserirAsync(It.IsAny<Plataforma>()))
            .ThrowsAsync(new RegistroDuplicadoException("Duplicate entry"));
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.InserirAsync(new Plataforma { Nome = "Neo Geo", Fabricante = "SNK", AnoLancamento = 1990 }));

        // Assert: o erro técnico virou o erro de negócio
        Assert.Equal(BusinessErrors.PLATAFORMA_NOME_DUPLICADO, excecao.Erro);
    }

    [Fact]
    public async Task Inserir_NomeLivre_DevolvePlataformaComIdGerado()
    {
        // Arrange: nome livre, e o banco gera o id 7
        _plataformaRepository.Setup(repositorio => repositorio.ExisteComNomeAsync(It.IsAny<string>(), It.IsAny<int?>()))
            .ReturnsAsync(false);
        _plataformaRepository.Setup(repositorio => repositorio.InserirAsync(It.IsAny<Plataforma>()))
            .ReturnsAsync(7);
        var service = CriarService();

        // Act
        var criada = await service.InserirAsync(new Plataforma { Nome = "  Neo Geo  ", Fabricante = "SNK", AnoLancamento = 1990 });

        // Assert: devolve o id gerado e o nome sem espaços nas pontas
        Assert.Equal(7, criada.Id);
        Assert.Equal("Neo Geo", criada.Nome);
        _plataformaRepository.Verify(repositorio => repositorio.InserirAsync(It.IsAny<Plataforma>()), Times.Once);
    }

    [Fact]
    public async Task Alterar_MantendoProprioNome_GravaAlteracao()
    {
        // Arrange: a plataforma 1 existe; ignorando o próprio id, não há outra com o mesmo nome
        _plataformaRepository.Setup(repositorio => repositorio.BuscarPorIdAsync(1))
            .ReturnsAsync(new Plataforma { Id = 1, Nome = "Super Nintendo", Fabricante = "Nintendo", AnoLancamento = 1990 });
        _plataformaRepository.Setup(repositorio => repositorio.ExisteComNomeAsync("Super Nintendo", 1))
            .ReturnsAsync(false);
        var service = CriarService();

        // Act: mesmo nome, só o ano muda
        await service.AlterarAsync(new Plataforma { Id = 1, Nome = "Super Nintendo", Fabricante = "Nintendo", AnoLancamento = 1991 });

        // Assert: a alteração foi aceita e gravada
        _plataformaRepository.Verify(repositorio => repositorio.AlterarAsync(It.Is<Plataforma>(p => p.Id == 1 && p.AnoLancamento == 1991)), Times.Once);
    }

    [Fact]
    public async Task Excluir_PlataformaComJogos_LancaPossuiJogosENaoExclui()
    {
        // Arrange: a plataforma existe e tem jogos (RN02)
        _plataformaRepository.Setup(repositorio => repositorio.BuscarPorIdAsync(1))
            .ReturnsAsync(new Plataforma { Id = 1, Nome = "Super Nintendo" });
        _plataformaRepository.Setup(repositorio => repositorio.PossuiJogosAsync(1)).ReturnsAsync(true);
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(() => service.ExcluirAsync(1));

        // Assert: o erro certo, e nada foi excluído
        Assert.Equal(BusinessErrors.PLATAFORMA_POSSUI_JOGOS, excecao.Erro);
        _plataformaRepository.Verify(repositorio => repositorio.ExcluirAsync(It.IsAny<int>()), Times.Never);
    }
}
