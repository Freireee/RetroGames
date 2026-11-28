using FluentValidation;
using RetroGames.WebApi.ApiModels.Plataforma;

namespace RetroGames.WebApi.Validators.Plataforma;

/// <summary>
/// Formato dos dados de uma nova plataforma. Só confere o que se vê no próprio dado;
/// nome repetido (RN01) depende do banco e fica no PlataformaService.
/// </summary>
public class InserirPlataformaRequestValidator : AbstractValidator<InserirPlataformaRequestApiModel>
{
    public InserirPlataformaRequestValidator()
    {
        RuleFor(request => request.Nome)
            .NotEmpty().WithMessage("Informe o nome.")
            .MaximumLength(80).WithMessage("O nome deve ter até 80 caracteres.");

        RuleFor(request => request.Fabricante)
            .NotEmpty().WithMessage("Informe o fabricante.")
            .MaximumLength(80).WithMessage("O fabricante deve ter até 80 caracteres.");

        RuleFor(request => request.AnoLancamento)
            .InclusiveBetween(1970, 2100).WithMessage("Ano de lançamento inválido.");
    }
}
