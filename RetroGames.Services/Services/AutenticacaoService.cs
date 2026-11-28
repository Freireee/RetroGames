using Microsoft.AspNetCore.Identity;
using RetroGames.Model.Constantes;
using RetroGames.Model.Model;
using RetroGames.Repository.Interfaces;
using RetroGames.Services.Interfaces;

namespace RetroGames.Services.Services;

/// <summary>
/// Confere o login e cria o administrador inicial. A senha nunca é guardada: o banco guarda
/// um hash (resumo de mão única, com sal aleatório e muitas repetições), gerado pelo
/// PasswordHasher. No login, o hasher confere se a senha digitada gera o mesmo resumo.
/// </summary>
/// <remarks>
/// O hasher chega pela interface IPasswordHasher, como o repositório: nos testes,
/// os dois podem ser trocados por dublês.
/// </remarks>
public class AutenticacaoService(IRepositorySet repositorio, IPasswordHasher<Usuario> hasher) : IAutenticacaoService
{
    public async Task<Usuario?> AutenticarAsync(string email, string senha)
    {
        var usuario = await repositorio.Usuario.BuscarPorEmailAsync(email.Trim());

        // E-mail inexistente, senha errada e usuário inativo dão o mesmo resultado (null).
        // Assim, quem tenta adivinhar não descobre quais e-mails estão cadastrados.
        if (usuario is null || !usuario.Ativo)
        {
            return null;
        }

        var resultado = hasher.VerifyHashedPassword(usuario, usuario.SenhaHash, senha);
        return resultado == PasswordVerificationResult.Failed ? null : usuario;
    }

    public async Task GarantirAdministradorInicialAsync(string email, string senha)
    {
        // Subir a API de novo não cria um segundo administrador.
        if (await repositorio.Usuario.ExisteAdministradorAsync())
        {
            return;
        }

        var administrador = new Usuario
        {
            Nome = Perfis.Administrador,
            Email = email.Trim(),
            IdPerfil = PerfilIds.Administrador,
            Ativo = true,
            DataCadastro = DateTime.UtcNow,
        };
        administrador.SenhaHash = hasher.HashPassword(administrador, senha); // a senha vira hash antes de ir ao banco

        await repositorio.Usuario.InserirAsync(administrador);
    }
}
