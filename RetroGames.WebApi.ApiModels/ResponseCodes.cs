namespace RetroGames.WebApi.ApiModels;

/// <summary>
/// Catálogo dos códigos que nascem na própria API (0 a 99). Os erros de negócio não se
/// repetem aqui: ficam no BusinessErrors (projeto Services), a partir de 100, e o envelope
/// devolve o código que o Service lançou. Código novo recebe o próximo número livre;
/// a partir de 2, no formato (Code, DefaultMessage).
/// </summary>
public static class ResponseCodes
{
    /// <summary>Deu certo.</summary>
    public const int SUCESSO = 0;

    /// <summary>Exceção não tratada. A mensagem genérica é definida no GlobalExceptionHandler.</summary>
    public const int ERRO = 1;
}
