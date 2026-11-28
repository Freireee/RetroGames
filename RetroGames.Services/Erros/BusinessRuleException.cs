using System.Net;

namespace RetroGames.Services.Erros;

/// <summary>
/// Única exceção de negócio do sistema. O Service lança sempre
/// <c>throw new BusinessRuleException(BusinessErrors.X)</c>; a exceção guarda o erro do
/// catálogo na propriedade <see cref="Erro"/>, e a API usa o Code e o Status dele para
/// montar a resposta.
/// </summary>
public class BusinessRuleException((int Code, string DefaultMessage, HttpStatusCode Status) erro)
    : Exception(erro.DefaultMessage)
{
    /// <summary>O erro do catálogo <see cref="BusinessErrors"/> que foi violado.</summary>
    public (int Code, string DefaultMessage, HttpStatusCode Status) Erro { get; } = erro;
}
