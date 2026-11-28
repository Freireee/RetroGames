using Microsoft.AspNetCore.Mvc;
using RetroGames.Services.Interfaces;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.ApiModels.Pedido;
using RetroGames.WebApi.Mappers;

namespace RetroGames.WebApi.Controllers;

/// <summary>
/// Rotas de pedidos (/api/Pedido). Nenhuma action tem [AllowAnonymous]: vale a política
/// padrão, e toda rota exige usuário logado (sem sessão, 401 com o código 4).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class PedidoController(IPedidoService pedidoService) : ControllerBase
{
    /// <summary>
    /// POST /api/Pedido: finaliza a compra do usuário logado (C04). Responde 201 com o pedido.
    /// Jogo indisponível: 400, código 110. Estoque insuficiente: 409, código 111.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarPedidoResponseApiModel>>> Inserir(
        InserirPedidoRequestApiModel request)
    {
        var pedido = await pedidoService.CriarAsync(request.ParaItens());
        return Created($"/api/Pedido/{pedido.Pedido.Id}",
            new RetroGamesResponseApiModel<ListarPedidoResponseApiModel>(pedido.ParaResponse()));
    }

    /// <summary>GET /api/Pedido/meus: os pedidos do usuário logado, do mais recente ao mais antigo (C05).</summary>
    [HttpGet("meus")]
    public async Task<ActionResult<RetroGamesResponseApiModel<List<ListarPedidoResponseApiModel>>>> ListarMeus()
    {
        var pedidos = await pedidoService.ListarMeusAsync();
        return Ok(new RetroGamesResponseApiModel<List<ListarPedidoResponseApiModel>>(
            pedidos.Select(pedido => pedido.ParaResponse()).ToList()));
    }
}
