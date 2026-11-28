using System.Text.Json.Serialization;

namespace RetroGames.WebApi.ApiModels;

/// <summary>
/// O envelope de toda resposta da API: { "responseCode", "data", "errorMessage" }.
/// Esta versão, sem Data, é a das respostas de erro: nelas, data é omitido.
/// </summary>
public class RetroGamesResponseApiModel
{
    public RetroGamesResponseApiModel()
    {
    }

    public RetroGamesResponseApiModel(int responseCode, string? errorMessage)
    {
        ResponseCode = responseCode;
        ErrorMessage = errorMessage;
    }

    /// <summary>0 = sucesso; 1 a 99 = códigos da API (ResponseCodes); 100 em diante = erros de negócio.</summary>
    [JsonPropertyOrder(1)]
    public int ResponseCode { get; set; }

    /// <summary>Mensagem para o usuário quando algo falha; null no sucesso.</summary>
    [JsonPropertyOrder(3)]
    public string? ErrorMessage { get; set; }
}

/// <summary>Envelope com dados: usado no sucesso, com o conteúdo da resposta em Data.</summary>
public class RetroGamesResponseApiModel<T> : RetroGamesResponseApiModel
{
    public RetroGamesResponseApiModel()
    {
    }

    /// <summary>Resposta de sucesso: responseCode 0, os dados e nenhuma mensagem de erro.</summary>
    public RetroGamesResponseApiModel(T data)
        : base(ResponseCodes.SUCESSO, null)
    {
        Data = data;
    }

    /// <summary>
    /// Resposta com código, mensagem e dados. Usada na falha de validação (código 3),
    /// a única resposta de erro que leva data: os erros indexados por campo.
    /// </summary>
    public RetroGamesResponseApiModel(int responseCode, string? errorMessage, T data)
        : base(responseCode, errorMessage)
    {
        Data = data;
    }

    /// <summary>O conteúdo da resposta (um ApiModel, uma lista ou uma página).</summary>
    [JsonPropertyOrder(2)]
    public T? Data { get; set; }
}
