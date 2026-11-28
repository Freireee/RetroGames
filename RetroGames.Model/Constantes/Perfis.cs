namespace RetroGames.Model.Constantes;

/// <summary>
/// Nomes dos perfis (iguais a ds_perfil em tb_perfil). Vão na claim de perfil do cookie
/// e são usados nas políticas de autorização.
/// </summary>
public static class Perfis
{
    public const string Administrador = "Administrador";
    public const string Cliente = "Cliente";
}
