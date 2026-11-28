using Microsoft.AspNetCore.Identity;
using RetroGames.Model.Model;
using RetroGames.Repository.Base;
using RetroGames.Repository.Interfaces;
using RetroGames.Repository.Repositories;
using RetroGames.Services.Interfaces;
using RetroGames.Services.Services;
using RetroGames.WebApi.Services;

namespace RetroGames.WebApi.Configuration;

/// <summary>
/// Registro das dependências no contêiner do ASP.NET Core: "quem pedir esta interface
/// recebe esta classe". Nenhuma classe cria as próprias dependências com new; ela pede no
/// construtor, pela interface, e o contêiner entrega.
/// </summary>
public static class InjecaoDependenciaConfig
{
    /// <summary>
    /// Registra a configuração do banco e os repositórios.
    /// RepositoryConfig é singleton: uma instância só, que apenas guarda a connection string.
    /// Repositórios e RepositorySet são scoped: uma instância por requisição HTTP.
    /// </summary>
    public static IServiceCollection AddRepositorios(this IServiceCollection services, string connectionString)
    {
        services.AddSingleton(new RepositoryConfig { ConnectionString = connectionString });

        services.AddScoped<IPlataformaRepository, PlataformaRepository>();
        services.AddScoped<IJogoRepository, JogoRepository>();
        services.AddScoped<IJogoGeneroRepository, JogoGeneroRepository>();
        services.AddScoped<IGeneroRepository, GeneroRepository>();
        services.AddScoped<ICondicaoJogoRepository, CondicaoJogoRepository>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IPedidoRepository, PedidoRepository>();
        services.AddScoped<IItemPedidoRepository, ItemPedidoRepository>();
        services.AddScoped<ISituacaoPedidoRepository, SituacaoPedidoRepository>();
        services.AddScoped<IRepositorySet, RepositorySet>();

        return services;
    }

    /// <summary>Registra cada Service com a sua interface, um por requisição (scoped).</summary>
    public static IServiceCollection AddServicosDeNegocio(this IServiceCollection services)
    {
        services.AddScoped<IPlataformaService, PlataformaService>();
        services.AddScoped<IJogoService, JogoService>();
        services.AddScoped<IGeneroService, GeneroService>();
        services.AddScoped<ICondicaoJogoService, CondicaoJogoService>();
        services.AddScoped<IAutenticacaoService, AutenticacaoService>();
        services.AddScoped<IPedidoService, PedidoService>();

        // Quem está logado: a WebApi lê o cookie e entrega ao Service só a interface.
        services.AddHttpContextAccessor();
        services.AddScoped<IUsuarioAtualService, UsuarioAtualService>();

        // O PasswordHasher não guarda estado: uma instância serve à aplicação inteira.
        services.AddSingleton<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

        return services;
    }
}
