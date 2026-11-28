using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services.Interfaces;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.ApiModels.CondicaoJogo;
using RetroGames.WebApi.Mappers;

namespace RetroGames.WebApi.Controllers;

/// <summary>
/// Rotas de condições de jogo. A rota /api/CondicaoJogo vem do nome do controller
/// ([controller]), sem texto fixo.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CondicaoJogoController(ICondicaoJogoService condicaoJogoService) : ControllerBase
{
    /// <summary>GET /api/CondicaoJogo: todas as condições (Novo, Usado, Recondicionado).</summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<RetroGamesResponseApiModel<List<ListarCondicaoJogoResponseApiModel>>>> Listar()
    {
        var condicoes = await condicaoJogoService.ListarAsync();
        return Ok(new RetroGamesResponseApiModel<List<ListarCondicaoJogoResponseApiModel>>(condicoes.ParaResponse()));
    }
}
