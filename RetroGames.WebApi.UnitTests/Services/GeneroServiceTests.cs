using Moq;
using RetroGames.Model.Model;
using RetroGames.Repository.Interfaces;
using RetroGames.Services.Services;

namespace RetroGames.WebApi.UnitTests.Services;

/// <summary>Testes do GeneroService: só leitura, mas todo Service tem testes.</summary>
public class GeneroServiceTests
{
    [Fact]
    public async Task Listar_RepositoryComGeneros_DevolveOsMesmosGeneros()
    {
        // Arrange
        var generos = new List<Genero> { new() { Id = 1, Nome = "RPG" }, new() { Id = 2, Nome = "Ação" } };
        var generoRepository = new Mock<IGeneroRepository>();
        generoRepository.Setup(repositorio => repositorio.ListarAsync()).ReturnsAsync(generos);
        var repositorio = new Mock<IRepositorySet>();
        repositorio.Setup(conjunto => conjunto.Genero).Returns(generoRepository.Object);
        var service = new GeneroService(repositorio.Object);

        // Act
        var resultado = await service.ListarAsync();

        // Assert: devolve exatamente o que o Repository entregou
        Assert.Same(generos, resultado);
    }
}
