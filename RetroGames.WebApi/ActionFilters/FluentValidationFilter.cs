using System.Text.Json;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.ActionFilters;

/// <summary>
/// Roda antes de toda action e confere o formato dos dados recebidos. Para cada argumento
/// que tem um validator registrado, executa o validator; se houver erro, a action nem é
/// chamada e a API responde 400 com o código 3 e os erros por campo em data.
/// </summary>
/// <remarks>
/// O validator só confere formato (obrigatório, tamanho, faixa) e não consulta o banco.
/// Regras que dependem do que já está gravado, como nome repetido, ficam no Service.
/// </remarks>
public class FluentValidationFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        foreach (var parametro in context.ActionDescriptor.Parameters)
        {
            context.ActionArguments.TryGetValue(parametro.Name, out var argumento);

            if (argumento is null)
            {
                // Corpo ausente. Em geral o [ApiController] já responde antes (código 3);
                // esta é uma proteção extra.
                if (parametro.BindingInfo?.BindingSource == BindingSource.Body)
                {
                    context.Result = new BadRequestObjectResult(new RetroGamesResponseApiModel(
                        ResponseCodes.MODEL_NULL.Code, ResponseCodes.MODEL_NULL.DefaultMessage));
                    return;
                }
                continue;
            }

            // Procura no contêiner um IValidator<TipoDoArgumento>. Sem validator, segue em frente.
            var tipoValidator = typeof(IValidator<>).MakeGenericType(argumento.GetType());
            if (context.HttpContext.RequestServices.GetService(tipoValidator) is not IValidator validator)
            {
                continue;
            }

            var resultado = await validator.ValidateAsync(new ValidationContext<object>(argumento));
            if (resultado.IsValid)
            {
                continue;
            }

            // Erros agrupados por campo, com o nome em camelCase, como no JSON:
            // { "nome": ["Informe o nome."], "anoLancamento": ["Ano de lançamento inválido."] }
            var erros = resultado.Errors
                .GroupBy(erro => JsonNamingPolicy.CamelCase.ConvertName(erro.PropertyName))
                .ToDictionary(grupo => grupo.Key, grupo => grupo.Select(erro => erro.ErrorMessage).Distinct().ToArray());

            context.Result = new BadRequestObjectResult(new RetroGamesResponseApiModel<Dictionary<string, string[]>>(
                ResponseCodes.MODEL_STATE_INVALIDO.Code, ResponseCodes.MODEL_STATE_INVALIDO.DefaultMessage, erros));
            return;
        }

        await next();
    }
}
