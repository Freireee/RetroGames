using Microsoft.AspNetCore.Authorization;
using RetroGames.Model.Constantes;

namespace RetroGames.WebApi.Configuration;

/// <summary>
/// Autorização: o que cada usuário pode fazer. A API é segura por padrão: a FallbackPolicy
/// exige login em toda rota, e só as rotas públicas são liberadas, uma a uma, com
/// [AllowAnonymous]. Rota esquecida fica fechada, nunca aberta.
/// </summary>
public static class AutorizacaoConfig
{
    public static IServiceCollection AddAutorizacao(this IServiceCollection services)
    {
        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
            .AddPolicy(Politicas.Administrador, politica => politica.RequireRole(Perfis.Administrador));

        return services;
    }
}
