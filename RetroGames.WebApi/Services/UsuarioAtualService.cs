using RetroGames.Model.Constantes;
using RetroGames.Services.Interfaces;
using RetroGames.WebApi.Extensions;

namespace RetroGames.WebApi.Services;

/// <summary>
/// Implementa IUsuarioAtualService lendo o usuário da requisição atual (as claims do cookie),
/// por meio do IHttpContextAccessor. É a única parte que conhece HTTP; o Service só vê a interface.
/// </summary>
public class UsuarioAtualService(IHttpContextAccessor httpContextAccessor) : IUsuarioAtualService
{
    public bool EstaAutenticado => httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated ?? false;

    public int? Id => EstaAutenticado ? httpContextAccessor.HttpContext!.User.ObterIdUsuario() : null;

    public bool EhAdministrador => EstaAutenticado && httpContextAccessor.HttpContext!.User.IsInRole(Perfis.Administrador);
}
