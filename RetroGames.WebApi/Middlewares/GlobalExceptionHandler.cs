using Microsoft.AspNetCore.Diagnostics;
using RetroGames.Services.Erros;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Middlewares;

/// <summary>
/// Ponto único que transforma qualquer exceção não tratada em resposta HTTP com o envelope.
/// Por isso nenhum controller tem try/catch: o Service lança, a exceção sobe sozinha e chega aqui.
/// </summary>
public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    private const string MensagemErroInesperado = "Ocorreu um erro inesperado. Tente novamente mais tarde.";

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        RetroGamesResponseApiModel resposta;

        if (exception is BusinessRuleException erroNegocio)
        {
            // Regra de negócio violada: o status (400, 404 ou 409) e o código vêm do catálogo.
            httpContext.Response.StatusCode = (int)erroNegocio.Erro.Status;
            resposta = new RetroGamesResponseApiModel(erroNegocio.Erro.Code, erroNegocio.Message);
        }
        else
        {
            // Erro inesperado: o detalhe completo vai só para o log (terminal da API).
            // A resposta é genérica: SQL, nome de tabela ou caminho de arquivo ajudariam um atacante.
            logger.LogError(exception, "Erro não tratado em {Metodo} {Caminho}",
                httpContext.Request.Method, httpContext.Request.Path);

            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            resposta = new RetroGamesResponseApiModel(ResponseCodes.ERRO, MensagemErroInesperado);
        }

        await httpContext.Response.WriteAsJsonAsync(resposta, cancellationToken);
        return true; // exceção tratada: o ASP.NET Core não faz mais nada com ela
    }
}
