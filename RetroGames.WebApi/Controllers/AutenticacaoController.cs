using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services.Interfaces;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.ApiModels.Autenticacao;
using RetroGames.WebApi.Extensions;

namespace RetroGames.WebApi.Controllers;

/// <summary>Login, logout e "quem sou eu" (/api/Autenticacao).</summary>
[ApiController]
[Route("api/[controller]")]
public class AutenticacaoController(IAutenticacaoService autenticacaoService) : ControllerBase
{
    /// <summary>
    /// POST /api/Autenticacao/login: confere e-mail e senha. Certo: cria a sessão (cookie) e
    /// responde 200 com o usuário. Errado: 401 com o código 6.
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<RetroGamesResponseApiModel<UsuarioLogadoResponseApiModel>>> Login(
        LoginRequestApiModel request)
    {
        var usuario = await autenticacaoService.AutenticarAsync(request.Email, request.Senha);
        if (usuario is null)
        {
            return Unauthorized(new RetroGamesResponseApiModel(
                ResponseCodes.CREDENCIAIS_INVALIDAS.Code, ResponseCodes.CREDENCIAIS_INVALIDAS.DefaultMessage));
        }

        var principal = usuario.ParaClaimsPrincipal();
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        return Ok(new RetroGamesResponseApiModel<UsuarioLogadoResponseApiModel>(ParaResponse(principal)));
    }

    /// <summary>
    /// POST /api/Autenticacao/cadastrar: cria a conta de um cliente (C01) e já inicia a sessão.
    /// Responde 201 com o usuário. E-mail já usado: 409 com o código 106.
    /// </summary>
    [HttpPost("cadastrar")]
    [AllowAnonymous]
    public async Task<ActionResult<RetroGamesResponseApiModel<UsuarioLogadoResponseApiModel>>> Cadastrar(
        CadastrarRequestApiModel request)
    {
        var cliente = await autenticacaoService.CadastrarClienteAsync(request.Nome, request.Email, request.Senha);

        var principal = cliente.ParaClaimsPrincipal();
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        return Created("/api/Autenticacao/eu",
            new RetroGamesResponseApiModel<UsuarioLogadoResponseApiModel>(ParaResponse(principal)));
    }

    /// <summary>POST /api/Autenticacao/logout: apaga o cookie e encerra a sessão.</summary>
    [HttpPost("logout")] // usuário logado: vale a política padrão
    public async Task<ActionResult<RetroGamesResponseApiModel>> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok(new RetroGamesResponseApiModel(ResponseCodes.SUCESSO, null));
    }

    /// <summary>GET /api/Autenticacao/eu: o usuário logado, lido das claims do cookie.</summary>
    [HttpGet("eu")] // usuário logado: vale a política padrão
    public ActionResult<RetroGamesResponseApiModel<UsuarioLogadoResponseApiModel>> Eu()
    {
        return Ok(new RetroGamesResponseApiModel<UsuarioLogadoResponseApiModel>(ParaResponse(User)));
    }

    private static UsuarioLogadoResponseApiModel ParaResponse(ClaimsPrincipal principal) => new()
    {
        Id = principal.ObterIdUsuario() ?? 0,
        Nome = principal.FindFirstValue(ClaimTypes.Name) ?? string.Empty,
        Email = principal.FindFirstValue(ClaimTypes.Email) ?? string.Empty,
        Perfil = principal.FindFirstValue(ClaimTypes.Role) ?? string.Empty,
    };
}
