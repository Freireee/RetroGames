using FluentValidation;
using RetroGames.WebApi.ApiModels.Autenticacao;

namespace RetroGames.WebApi.Validators.Autenticacao;

/// <summary>Formato do cadastro de cliente. E-mail repetido depende do banco: fica no Service.</summary>
public class CadastrarRequestValidator : AbstractValidator<CadastrarRequestApiModel>
{
    public CadastrarRequestValidator()
    {
        RuleFor(request => request.Nome)
            .NotEmpty().WithMessage("Informe o nome.")
            .MaximumLength(100).WithMessage("O nome deve ter até 100 caracteres.");

        RuleFor(request => request.Email)
            .NotEmpty().WithMessage("Informe o e-mail.")
            .EmailAddress().WithMessage("E-mail inválido.")
            .MaximumLength(256).WithMessage("O e-mail deve ter até 256 caracteres.");

        RuleFor(request => request.Senha)
            .NotEmpty().WithMessage("Informe a senha.")
            .MinimumLength(6).WithMessage("A senha deve ter pelo menos 6 caracteres.")
            .MaximumLength(100).WithMessage("A senha deve ter até 100 caracteres.");
    }
}
