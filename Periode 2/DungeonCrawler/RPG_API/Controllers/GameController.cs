using Microsoft.AspNetCore.Mvc;
using Game.Api.Services;
using Game.Api.Models;

namespace Game.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GameController : ControllerBase
{
    private readonly GameService _gameService;

    public GameController(GameService gameService)
    {
        _gameService = gameService;
    }

    [HttpGet("status")]
    public IActionResult Status()
    {
        return Ok(new { message = "De Dungeon Crawler API draait." });
    }

    [HttpGet("info")]
    public IActionResult Info()
    {
        return Ok(_gameService.GetInfo());
    }

    [HttpPost]
    public async Task<ActionResult<GameResponse>> Start(StartGameRequest request)
    {
        try
        {
            var game = await _gameService.StartAsync(request);
            return Ok(game);
        }
        catch (ArgumentException fout)
        {
            return BadRequest(new { message = fout.Message });
        }
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<GameResponse>> Get(int id)
    {
        var game = await _gameService.GetAsync(id);

        if (game is null)
        {
            return NotFound(new { message = "Dit spel bestaat niet." });
        }

        return Ok(game);
    }
}

