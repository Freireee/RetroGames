using Microsoft.AspNetCore.Mvc;
using RetroGames.Services.Interfaces;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.ApiModels.Plataforma;
using RetroGames.WebApi.Mappers;

namespace RetroGames.WebApi.Controllers;

/// <summary>
/// Rotas de plataformas (/api/Plataforma). O controller só liga o HTTP ao Service: recebe,
/// chama o Service, converte em ApiModel e responde com o envelope. Sem regra, sem SQL e
/// sem try/catch: os erros sobem até o GlobalExceptionHandler.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class PlataformaController(IPlataformaService plataformaService) : ControllerBase
{
    /// <summary>GET /api/Plataforma: todas as plataformas, ordenadas por nome.</summary>
    [HttpGet]
    public async Task<ActionResult<RetroGamesResponseApiModel<List<ListarPlataformaResponseApiModel>>>> Listar()
    {
        var plataformas = await plataformaService.ListarAsync();
        return Ok(new RetroGamesResponseApiModel<List<ListarPlataformaResponseApiModel>>(plataformas.ParaResponse()));
    }

    /// <summary>GET /api/Plataforma/5: uma plataforma. Se não existir, 404 com responseCode 100.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarPlataformaResponseApiModel>>> ListarPorId(int id)
    {
        var plataforma = await plataformaService.BuscarPorIdAsync(id);
        return Ok(new RetroGamesResponseApiModel<ListarPlataformaResponseApiModel>(plataforma.ParaResponse()));
    }
}
