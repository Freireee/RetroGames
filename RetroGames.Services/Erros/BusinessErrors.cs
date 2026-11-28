using System.Net;

namespace RetroGames.Services.Erros;

/// <summary>
/// Catálogo dos erros de negócio. Cada erro é definido uma vez só, aqui, no formato
/// (Code, DefaultMessage, Status). O código começa em 100 (de 0 a 99 são os códigos da
/// própria API, em ResponseCodes) e o Status é o status HTTP com que a API vai responder:
/// 400 para regra violada, 404 para registro não encontrado e 409 para conflito com dados
/// já gravados. Erro novo recebe o próximo número livre.
/// </summary>
/// <remarks>
/// HttpStatusCode é só um enum do .NET (System.Net): usá-lo aqui não faz o Service
/// depender de HTTP. Quem transforma o erro em resposta é o GlobalExceptionHandler, na API.
/// </remarks>
public static class BusinessErrors
{
    /// <summary>Plataforma pedida, ou informada no jogo, não existe (RN05).</summary>
    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) PLATAFORMA_NAO_ENCONTRADA =
        (100, "Plataforma não encontrada.", HttpStatusCode.NotFound);

    /// <summary>Já existe uma plataforma com o mesmo nome (RN01).</summary>
    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) PLATAFORMA_NOME_DUPLICADO =
        (101, "Já existe uma plataforma com este nome.", HttpStatusCode.Conflict);

    /// <summary>A plataforma tem jogos e não pode ser excluída (RN02).</summary>
    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) PLATAFORMA_POSSUI_JOGOS =
        (102, "Não é possível excluir: existem jogos desta plataforma.", HttpStatusCode.Conflict);

    /// <summary>O id do jogo não existe.</summary>
    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) JOGO_NAO_ENCONTRADO =
        (103, "Jogo não encontrado.", HttpStatusCode.NotFound);

    /// <summary>A condição informada no jogo não existe (RN05).</summary>
    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) CONDICAO_NAO_ENCONTRADA =
        (104, "Condição de jogo não encontrada.", HttpStatusCode.NotFound);

    /// <summary>Um dos gêneros informados no jogo não existe (RN05).</summary>
    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) GENERO_NAO_ENCONTRADO =
        (105, "Gênero não encontrado.", HttpStatusCode.NotFound);

    // ----- Módulo de Compras (versão básica: 106, 110 e 111) -----

    /// <summary>Cadastro com um e-mail que já tem conta (C01).</summary>
    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) EMAIL_JA_CADASTRADO =
        (106, "Já existe uma conta com este e-mail.", HttpStatusCode.Conflict);

    /// <summary>Pedido com jogo inexistente ou inativo (C04).</summary>
    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) JOGO_INDISPONIVEL =
        (110, "Um ou mais jogos não estão disponíveis para venda.", HttpStatusCode.BadRequest);

    /// <summary>Pedido com quantidade maior que o estoque (C04).</summary>
    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) ESTOQUE_INSUFICIENTE =
        (111, "Estoque insuficiente.", HttpStatusCode.Conflict);
}
