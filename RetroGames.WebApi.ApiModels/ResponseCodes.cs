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

    /// <summary>O corpo da requisição não chegou (proteção extra do FluentValidationFilter).</summary>
    public static readonly (int Code, string DefaultMessage) MODEL_NULL =
        (2, "O modelo veio nulo.");

    /// <summary>Erro de formato: validator recusou, JSON malformado ou valor que não converte.</summary>
    public static readonly (int Code, string DefaultMessage) MODEL_STATE_INVALIDO =
        (3, "Há um erro com o modelo enviado.");
}
