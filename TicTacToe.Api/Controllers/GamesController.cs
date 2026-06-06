using Microsoft.AspNetCore.Mvc;
using TicTacToe.Api.Models;
using TicTacToe.Api.Services;

namespace TicTacToe.Api.Controllers;

[ApiController]
[Route("api/games")]
public class GamesController : ControllerBase
{
    private readonly GameService _service;

    public GamesController(GameService service)
    {
        _service = service;
    }

    [HttpPost]
    public IActionResult Create(GameMode mode)
    {
        return Ok(_service.CreateGame(mode));
    }

    [HttpGet("{id}")]
    public IActionResult Get(Guid id)
    {
        return Ok(_service.GetGame(id));
    }

    [HttpPost("{id}/moves")]
    public IActionResult Move(Guid id, [FromBody] MoveRequest req)
    {
        return Ok(_service.MakeMove(id, req.Row, req.Column));
    }

    [HttpPost("{id}/undo")]
    public IActionResult Undo(Guid id)
    {
        return Ok(_service.Undo(id));
    }

    [HttpPost("{id}/reset")]
    public IActionResult Reset(Guid id)
    {
        return Ok(_service.ResetGame(id));
    }
}

public class MoveRequest
{
    public int Row { get; set; }
    public int Column { get; set; }
}