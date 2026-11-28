using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services.Interfaces;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.ApiModels.Genero;
using RetroGames.WebApi.Mappers;

namespace RetroGames.WebApi.Controllers;

/// <summary>Rotas de gêneros (/api/Genero): lista de apoio para filtros e formulários.</summary>
[ApiController]
[Route("api/[controller]")]
public class GeneroController(IGeneroService generoService) : ControllerBase
{
    /// <summary>GET /api/Genero: todos os gêneros.</summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<RetroGamesResponseApiModel<List<ListarGeneroResponseApiModel>>>> Listar()
    {
        var generos = await generoService.ListarAsync();
        return Ok(new RetroGamesResponseApiModel<List<ListarGeneroResponseApiModel>>(generos.ParaResponse()));
    }
}
