using Microsoft.AspNetCore.Mvc;
using RetroGames.Services.Interfaces;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.ApiModels.Jogo;
using RetroGames.WebApi.Mappers;

namespace RetroGames.WebApi.Controllers;

/// <summary>Rotas do catálogo de jogos (/api/Jogo).</summary>
[ApiController]
[Route("api/[controller]")]
public class JogoController(IJogoService jogoService) : ControllerBase
{
    /// <summary>
    /// GET /api/Jogo?busca=zelda&amp;idPlataforma=2&amp;idGenero=3&amp;pagina=1&amp;tamanhoPagina=12:
    /// uma página do catálogo, só com jogos ativos.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<RetroGamesResponseApiModel<PaginaResponseApiModel<ListarJogoResponseApiModel>>>> Listar(
        [FromQuery] ListarJogoRequestApiModel request)
    {
        var resultado = await jogoService.ListarAsync(request.ParaFiltro(), request.IdGenero);
        return Ok(new RetroGamesResponseApiModel<PaginaResponseApiModel<ListarJogoResponseApiModel>>(
            resultado.ParaPaginaResponse(request)));
    }

    /// <summary>GET /api/Jogo/5: o detalhe do jogo. Se não existir, 404 com responseCode 103.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>>> ListarPorId(int id)
    {
        var detalhe = await jogoService.BuscarPorIdAsync(id);
        return Ok(new RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>(detalhe.ParaListarPorIdResponse()));
    }
}
