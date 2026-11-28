using Moq;
using RetroGames.Model.Model;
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
}
