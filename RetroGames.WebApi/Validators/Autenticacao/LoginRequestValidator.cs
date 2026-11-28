using FluentValidation;
using RetroGames.WebApi.ApiModels.Autenticacao;

namespace RetroGames.WebApi.Validators.Autenticacao;

/// <summary>Formato do login. Se o e-mail existe e a senha confere é o AutenticacaoService que decide.</summary>
public class LoginRequestValidator : AbstractValidator<LoginRequestApiModel>
{
    public LoginRequestValidator()
    {
        RuleFor(request => request.Email)
            .NotEmpty().WithMessage("Informe o e-mail.")
            .EmailAddress().WithMessage("E-mail inválido.");

        RuleFor(request => request.Senha)
            .NotEmpty().WithMessage("Informe a senha.");
    }
}
