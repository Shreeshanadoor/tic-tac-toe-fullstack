using TicTacToe.Api.Models;
using TicTacToe.Api.Services;

namespace TicTacToe.Tests;

public class GameServiceTests
{
    private readonly GameService _service;

    public GameServiceTests()
    {
        _service = new GameService();
    }

    [Fact]
    public void ValidMove_ShouldPlaceX()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);

        _service.MakeMove(game.Id, 0, 0);

        Assert.Equal("X", game.Board[0][0]);
    }

    [Fact]
    public void InvalidMove_ShouldThrowException()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);

        _service.MakeMove(game.Id, 0, 0);

        Assert.Throws<Exception>(() =>
        {
            _service.MakeMove(game.Id, 0, 0);
        });
    }

    [Fact]
    public void TurnShouldSwitch()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);

        _service.MakeMove(game.Id, 0, 0);

        Assert.Equal("O", game.CurrentPlayer);
    }

    [Fact]
    public void RowWin_ShouldDetectWinner()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);

        _service.MakeMove(game.Id, 0, 0);
        _service.MakeMove(game.Id, 1, 0);

        _service.MakeMove(game.Id, 0, 1);
        _service.MakeMove(game.Id, 1, 1);

        _service.MakeMove(game.Id, 0, 2);

        Assert.Equal(GameStatus.Won, game.Status);

        Assert.Equal("X", game.Winner);
    }

    [Fact]
    public void ColumnWin_ShouldDetectWinner()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);

        _service.MakeMove(game.Id, 0, 0);
        _service.MakeMove(game.Id, 0, 1);

        _service.MakeMove(game.Id, 1, 0);
        _service.MakeMove(game.Id, 1, 1);

        _service.MakeMove(game.Id, 2, 0);

        Assert.Equal(GameStatus.Won, game.Status);
    }

    [Fact]
    public void DiagonalWin_ShouldDetectWinner()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);

        _service.MakeMove(game.Id, 0, 0);
        _service.MakeMove(game.Id, 0, 1);

        _service.MakeMove(game.Id, 1, 1);
        _service.MakeMove(game.Id, 0, 2);

        _service.MakeMove(game.Id, 2, 2);

        Assert.Equal(GameStatus.Won, game.Status);
    }

    [Fact]
    public void Draw_ShouldBeDetected()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);

        _service.MakeMove(game.Id,0,0);
        _service.MakeMove(game.Id,0,1);

        _service.MakeMove(game.Id,0,2);
        _service.MakeMove(game.Id,1,1);

        _service.MakeMove(game.Id,1,0);
        _service.MakeMove(game.Id,1,2);

        _service.MakeMove(game.Id,2,1);
        _service.MakeMove(game.Id,2,0);

        _service.MakeMove(game.Id,2,2);

        Assert.Equal(GameStatus.Draw, game.Status);
    }

    [Fact]
    public void Reset_ShouldClearBoard()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);

        _service.MakeMove(game.Id, 0, 0);

        _service.ResetGame(game.Id);

        Assert.Equal("", game.Board[0][0]);
    }

    [Fact]
    public void UndoTwoPlayer_ShouldRemoveLastMove()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);

        _service.MakeMove(game.Id, 0, 0);

        _service.Undo(game.Id);

        Assert.Equal("", game.Board[0][0]);
    }

    [Fact]
    public void UndoComputerMode_ShouldRemoveTwoMoves()
    {
        var game = _service.CreateGame(GameMode.Computer);

        _service.MakeMove(game.Id, 0, 0);

        _service.Undo(game.Id);

        int count = game.MoveHistory.Count;

        Assert.Equal(0, count);
    }

    [Fact]
    public void Scoreboard_ShouldUpdate()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);

        _service.MakeMove(game.Id, 0, 0);
        _service.MakeMove(game.Id, 1, 0);

        _service.MakeMove(game.Id, 0, 1);
        _service.MakeMove(game.Id, 1, 1);

        _service.MakeMove(game.Id, 0, 2);

        var score = _service.GetScoreboard();

        Assert.Equal(1, score.XWins);
    }

    [Fact]
    public void Computer_ShouldMakeMove()
    {
        var game = _service.CreateGame(GameMode.Computer);

        _service.MakeMove(game.Id, 0, 0);

        Assert.Equal(2, game.MoveHistory.Count);
    }

    [Fact]
    public void MoveAfterCompletion_ShouldThrowException()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);

        _service.MakeMove(game.Id, 0, 0);
        _service.MakeMove(game.Id, 1, 0);

        _service.MakeMove(game.Id, 0, 1);
        _service.MakeMove(game.Id, 1, 1);

        _service.MakeMove(game.Id, 0, 2);

        Assert.Throws<Exception>(() =>
        {
            _service.MakeMove(game.Id, 2, 2);
        });
    }
}