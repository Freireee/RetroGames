using FluentValidation;
using RetroGames.WebApi.ApiModels.Jogo;

namespace RetroGames.WebApi.Validators.Jogo;

/// <summary>
/// Formato dos dados de um novo jogo (RN06 e a parte de formato da RN05). Se a plataforma,
/// a condição e os gêneros existem é conferido no JogoService, que consulta o banco.
/// </summary>
public class InserirJogoRequestValidator : AbstractValidator<InserirJogoRequestApiModel>
{
    public InserirJogoRequestValidator()
    {
        RuleFor(request => request.Nome)
            .NotEmpty().WithMessage("Informe o nome.")
            .MaximumLength(150).WithMessage("O nome deve ter até 150 caracteres.");

        RuleFor(request => request.Descricao)
            .MaximumLength(1000).WithMessage("A descrição deve ter até 1000 caracteres.");

        RuleFor(request => request.AnoLancamento)
            .InclusiveBetween(1970, 2100).WithMessage("Ano de lançamento inválido.");

        RuleFor(request => request.Preco)
            .GreaterThan(0).WithMessage("O preço deve ser maior que zero.")
            .PrecisionScale(10, 2, true).WithMessage("O preço deve ter até duas casas decimais.");

        RuleFor(request => request.Estoque)
            .GreaterThanOrEqualTo(0).WithMessage("O estoque não pode ser negativo.");

        RuleFor(request => request.IdPlataforma)
            .GreaterThan(0).WithMessage("Informe a plataforma.");

        RuleFor(request => request.IdCondicaoJogo)
            .GreaterThan(0).WithMessage("Informe a condição.");

        RuleFor(request => request.IdsGeneros)
            .NotEmpty().WithMessage("Informe ao menos um gênero.");
    }
}
