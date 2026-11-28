using Moq;
using RetroGames.Model.Model;
using RetroGames.Repository.Interfaces;
using RetroGames.Services.Services;

namespace RetroGames.WebApi.UnitTests.Services;

/// <summary>Testes do CondicaoJogoService: só leitura, mas todo Service tem testes.</summary>
public class CondicaoJogoServiceTests
{
    [Fact]
    public async Task Listar_RepositoryComCondicoes_DevolveAsMesmasCondicoes()
    {
        // Arrange
        var condicoes = new List<CondicaoJogo> { new() { Id = 1, Descricao = "Novo" }, new() { Id = 2, Descricao = "Usado" } };
        var condicaoJogoRepository = new Mock<ICondicaoJogoRepository>();
        condicaoJogoRepository.Setup(repositorio => repositorio.ListarAsync()).ReturnsAsync(condicoes);
        var repositorio = new Mock<IRepositorySet>();
        repositorio.Setup(conjunto => conjunto.CondicaoJogo).Returns(condicaoJogoRepository.Object);
        var service = new CondicaoJogoService(repositorio.Object);

        // Act
        var resultado = await service.ListarAsync();

        // Assert: devolve exatamente o que o Repository entregou
        Assert.Same(condicoes, resultado);
    }
}
