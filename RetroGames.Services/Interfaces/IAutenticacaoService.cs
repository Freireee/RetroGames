using RetroGames.Model.Model;

namespace RetroGames.Services.Interfaces;

/// <summary>Conferência de login e criação do administrador inicial.</summary>
public interface IAutenticacaoService
{
    /// <summary>
    /// Devolve o usuário se o e-mail existe, a senha confere e o usuário está ativo.
    /// Em qualquer outro caso devolve null, sem dizer qual foi o motivo.
    /// </summary>
    Task<Usuario?> AutenticarAsync(string email, string senha);

    /// <summary>
    /// Cria a conta de um cliente: ativo, perfil Cliente e senha em hash (C01).
    /// E-mail já usado: EMAIL_JA_CADASTRADO.
    /// </summary>
    Task<Usuario> CadastrarClienteAsync(string nome, string email, string senha);

    /// <summary>Cria o administrador com o e-mail e a senha informados, se ainda não houver nenhum.</summary>
    Task GarantirAdministradorInicialAsync(string email, string senha);
}
