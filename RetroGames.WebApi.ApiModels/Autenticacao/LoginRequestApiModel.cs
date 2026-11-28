namespace RetroGames.WebApi.ApiModels.Autenticacao;

/// <summary>Corpo do POST /api/Autenticacao/login.</summary>
public class LoginRequestApiModel
{
    public string Email { get; set; } = string.Empty;

    public string Senha { get; set; } = string.Empty;
}
