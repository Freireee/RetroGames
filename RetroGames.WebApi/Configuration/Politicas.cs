namespace RetroGames.WebApi.Configuration;

/// <summary>Nomes das políticas de autorização: regras de acesso com nome, usadas no [Authorize].</summary>
public static class Politicas
{
    /// <summary>Exige usuário logado com o perfil Administrador.</summary>
    public const string Administrador = "SomenteAdministrador";
}
