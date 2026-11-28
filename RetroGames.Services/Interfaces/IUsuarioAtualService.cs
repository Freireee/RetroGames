namespace RetroGames.Services.Interfaces;

/// <summary>
/// Quem está fazendo a requisição. O Service não conhece HTTP nem cookie: recebe esta
/// interface, e a WebApi a implementa lendo o usuário da requisição. Nos testes, um dublê
/// diz "é administrador" ou "não é".
/// </summary>
public interface IUsuarioAtualService
{
    /// <summary>Há um usuário logado nesta requisição.</summary>
    bool EstaAutenticado { get; }

    /// <summary>Id do usuário logado; null sem login.</summary>
    int? Id { get; }

    /// <summary>O usuário logado tem o perfil Administrador.</summary>
    bool EhAdministrador { get; }
}
