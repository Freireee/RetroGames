using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services.Interfaces;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Configuration;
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
    [AllowAnonymous]
    public async Task<ActionResult<RetroGamesResponseApiModel<PaginaResponseApiModel<ListarJogoResponseApiModel>>>> Listar(
        [FromQuery] ListarJogoRequestApiModel request)
    {
        var resultado = await jogoService.ListarAsync(request.ParaFiltro(), request.IdGenero);
        return Ok(new RetroGamesResponseApiModel<PaginaResponseApiModel<ListarJogoResponseApiModel>>(
            resultado.ParaPaginaResponse(request)));
    }

    /// <summary>GET /api/Jogo/5: o detalhe do jogo. Se não existir, 404 com responseCode 103.</summary>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>>> ListarPorId(int id)
    {
        var detalhe = await jogoService.BuscarPorIdAsync(id);
        return Ok(new RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>(detalhe.ParaListarPorIdResponse()));
    }

    /// <summary>
    /// POST /api/Jogo: inclui um jogo com os seus gêneros (numa transação, no Service).
    /// Responde 201 Created, com o detalhe do jogo e o cabeçalho Location.
    /// </summary>
    [HttpPost]
    [Authorize(Policy = Politicas.Administrador)]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>>> Inserir(
        InserirJogoRequestApiModel request)
    {
        var criado = await jogoService.InserirAsync(request.ParaModel(), request.IdsGeneros);
        return CreatedAtAction(nameof(ListarPorId), new { id = criado.Jogo.Id },
            new RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>(criado.ParaListarPorIdResponse()));
    }

    /// <summary>PUT /api/Jogo/5: altera o jogo, troca os gêneros e responde 200 com o detalhe alterado.</summary>
    [HttpPut("{id:int}")]
    [Authorize(Policy = Politicas.Administrador)]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>>> Alterar(
        int id, AlterarJogoRequestApiModel request)
    {
        var alterado = await jogoService.AlterarAsync(request.ParaModel(id), request.IdsGeneros);
        return Ok(new RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>(alterado.ParaListarPorIdResponse()));
    }

    /// <summary>
    /// DELETE /api/Jogo/5: não apaga o jogo, só o desativa (RN03, exclusão lógica).
    /// Responde 200 com o envelope.
    /// </summary>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = Politicas.Administrador)]
    public async Task<ActionResult<RetroGamesResponseApiModel>> Excluir(int id)
    {
        await jogoService.DesativarAsync(id);
        return Ok(new RetroGamesResponseApiModel(ResponseCodes.SUCESSO, null));
    }
}
