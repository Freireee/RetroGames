using FluentValidation;
using RetroGames.WebApi.ApiModels.Pedido;

namespace RetroGames.WebApi.Validators.Pedido;

/// <summary>
/// Formato do pedido: ao menos um item e quantidade de 1 a 10. Se o jogo existe, está ativo
/// e tem estoque depende do banco: fica no PedidoService.
/// </summary>
public class InserirPedidoRequestValidator : AbstractValidator<InserirPedidoRequestApiModel>
{
    public InserirPedidoRequestValidator()
    {
        RuleFor(request => request.Itens)
            .NotEmpty().WithMessage("O pedido precisa ter ao menos um jogo.");

        RuleForEach(request => request.Itens).ChildRules(item =>
        {
            item.RuleFor(itemPedido => itemPedido.IdJogo)
                .GreaterThan(0).WithMessage("Informe o jogo.");

            item.RuleFor(itemPedido => itemPedido.Quantidade)
                .InclusiveBetween(1, 10).WithMessage("A quantidade deve estar entre 1 e 10.");
        });
    }
}
