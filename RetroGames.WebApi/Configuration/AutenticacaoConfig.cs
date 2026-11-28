using Microsoft.AspNetCore.Authentication.Cookies;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Configuration;

/// <summary>
/// Sessão por cookie. Depois do login, a API grava o cookie retrogames.sessao com as claims
/// do usuário, criptografadas; o navegador o envia sozinho em toda requisição seguinte.
/// </summary>
public static class AutenticacaoConfig
{
    public static IServiceCollection AddAutenticacao(this IServiceCollection services)
    {
        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(opcoes =>
            {
                opcoes.Cookie.Name = "retrogames.sessao";
                opcoes.Cookie.HttpOnly = true;                          // o JavaScript não lê o cookie (XSS)
                opcoes.Cookie.SameSite = SameSiteMode.Strict;           // não vai em requisições de outros sites (CSRF)
                opcoes.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; // em produção, com HTTPS, só por HTTPS
                opcoes.ExpireTimeSpan = TimeSpan.FromHours(2);          // 2 horas...
                opcoes.SlidingExpiration = true;                        // ...renovadas enquanto há uso

                // Uma API não redireciona para uma página de login: responde no envelope.
                opcoes.Events.OnRedirectToLogin = contexto => ResponderAsync(contexto.Response,
                    StatusCodes.Status401Unauthorized, ResponseCodes.NAO_AUTENTICADO);
                opcoes.Events.OnRedirectToAccessDenied = contexto => ResponderAsync(contexto.Response,
                    StatusCodes.Status403Forbidden, ResponseCodes.ACESSO_NEGADO);
            });

        return services;
    }

    private static Task ResponderAsync(HttpResponse resposta, int status, (int Code, string DefaultMessage) codigo)
    {
        resposta.StatusCode = status;
        return resposta.WriteAsJsonAsync(new RetroGamesResponseApiModel(codigo.Code, codigo.DefaultMessage));
    }
}
