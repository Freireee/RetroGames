using FluentValidation;
using RetroGames.WebApi.ApiModels.Pedido;

namespace RetroGames.WebApi.Validators.Pedido;

/// <summary>
/// Formato do pedido: ao menos um item, quantidade de 1 a 10 e, se o mesmo jogo aparecer
/// mais de uma vez, a soma das quantidades também até 10. Se o jogo existe, está ativo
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

        // O PedidoService junta itens repetidos do mesmo jogo; a soma não pode passar de 10.
        RuleFor(request => request.Itens)
            .Must(itens => itens.GroupBy(itemPedido => itemPedido.IdJogo)
                                .All(grupo => grupo.Sum(itemPedido => itemPedido.Quantidade) <= 10))
            .When(request => request.Itens is not null)
            .WithMessage("A soma das quantidades de um mesmo jogo deve ser no máximo 10.");
    }
}
