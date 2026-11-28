using Microsoft.AspNetCore.Identity;
using Moq;
using RetroGames.Model.Constantes;
using RetroGames.Model.Model;
using RetroGames.Repository.Interfaces;
using RetroGames.Services.Erros;
using RetroGames.Services.Services;

namespace RetroGames.WebApi.UnitTests.Services;

/// <summary>Testes do cadastro de cliente (C01) no AutenticacaoService.</summary>
public class AutenticacaoServiceTests
{
    private readonly Mock<IUsuarioRepository> _usuarioRepository = new();
    private readonly Mock<IRepositorySet> _repositorio = new();
    private readonly Mock<IPasswordHasher<Usuario>> _hasher = new();

    public AutenticacaoServiceTests()
    {
        _repositorio.Setup(repositorio => repositorio.Usuario).Returns(_usuarioRepository.Object);
        _hasher.Setup(hasher => hasher.HashPassword(It.IsAny<Usuario>(), It.IsAny<string>())).Returns("HASH");
    }

    private AutenticacaoService CriarService() => new(_repositorio.Object, _hasher.Object);

    [Fact]
    public async Task CadastrarCliente_EmailJaCadastrado_LancaEmailJaCadastradoENaoGrava()
    {
        // Arrange: já existe uma conta com o e-mail
        _usuarioRepository.Setup(repositorio => repositorio.BuscarPorEmailAsync("maria@teste.com"))
            .ReturnsAsync(new Usuario { Id = 2, Email = "maria@teste.com" });
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.CadastrarClienteAsync("Maria", "maria@teste.com", "123456"));

        // Assert
        Assert.Equal(BusinessErrors.EMAIL_JA_CADASTRADO, excecao.Erro);
        _usuarioRepository.Verify(repositorio => repositorio.InserirAsync(It.IsAny<Usuario>()), Times.Never);
    }

    [Fact]
    public async Task CadastrarCliente_EmailLivre_CriaClienteAtivoComSenhaEmHash()
    {
        // Arrange
        _usuarioRepository.Setup(repositorio => repositorio.BuscarPorEmailAsync(It.IsAny<string>()))
            .ReturnsAsync((Usuario?)null);
        _usuarioRepository.Setup(repositorio => repositorio.InserirAsync(It.IsAny<Usuario>())).ReturnsAsync(8);
        var service = CriarService();

        // Act
        var cliente = await service.CadastrarClienteAsync("Maria", "maria@teste.com", "123456");

        // Assert: perfil Cliente, ativo, e o banco recebe o hash, nunca a senha (RS04)
        Assert.Equal(8, cliente.Id);
        Assert.Equal(PerfilIds.Cliente, cliente.IdPerfil);
        Assert.True(cliente.Ativo);
        _usuarioRepository.Verify(repositorio => repositorio.InserirAsync(
            It.Is<Usuario>(usuario => usuario.SenhaHash == "HASH")), Times.Once);
    }
}
