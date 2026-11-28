namespace RetroGames.WebApi.ApiModels.Autenticacao;

/// <summary>Corpo do POST /api/Autenticacao/cadastrar: a conta de um novo cliente.</summary>
public class CadastrarRequestApiModel
{
    public string Nome { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Senha { get; set; } = string.Empty;
}
