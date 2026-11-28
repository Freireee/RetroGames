using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using RetroGames.Model.Constantes;
using RetroGames.Model.Model;

namespace RetroGames.WebApi.Extensions;

/// <summary>
/// Claims: afirmações sobre o usuário ("o id é 1", "o perfil é Administrador") que viajam,
/// criptografadas, dentro do cookie de sessão. Nunca vai senha nem hash numa claim.
/// </summary>
public static class ClaimsPrincipalExtensions
{
    /// <summary>Monta a identidade que vai para o cookie no login.</summary>
    public static ClaimsPrincipal ParaClaimsPrincipal(this Usuario usuario)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.Nome),
            new(ClaimTypes.Email, usuario.Email),
            new(ClaimTypes.Role, usuario.IdPerfil.NomePerfil()),
        };
        return new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
    }

    /// <summary>O id do usuário logado, lido do cookie; null se não houver sessão.</summary>
    public static int? ObterIdUsuario(this ClaimsPrincipal usuario) =>
        int.TryParse(usuario.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    /// <summary>Converte o id do perfil (tb_perfil) no nome usado nas claims e nas políticas.</summary>
    public static string NomePerfil(this int idPerfil) =>
        idPerfil == PerfilIds.Administrador ? Perfis.Administrador : Perfis.Cliente;
}
