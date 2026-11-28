using FluentValidation;
using RetroGames.WebApi.ApiModels.Jogo;

namespace RetroGames.WebApi.Validators.Jogo;

/// <summary>Formato dos parâmetros da listagem de jogos (GET /api/Jogo).</summary>
public class ListarJogoRequestValidator : AbstractValidator<ListarJogoRequestApiModel>
{
    public ListarJogoRequestValidator()
    {
        RuleFor(request => request.Pagina)
            .GreaterThan(0).WithMessage("A página deve ser maior que zero.");

        // Limite de 50: impede que alguém peça o catálogo inteiro de uma vez.
        RuleFor(request => request.TamanhoPagina)
            .InclusiveBetween(1, 50).WithMessage("O tamanho da página deve estar entre 1 e 50.");
    }
}
