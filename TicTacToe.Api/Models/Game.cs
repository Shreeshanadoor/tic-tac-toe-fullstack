namespace TicTacToe.Api.Models;

public class Game
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public List<List<string>> Board { get; set; } =
    [
        ["", "", ""],
        ["", "", ""],
        ["", "", ""]
    ];

    public string CurrentPlayer { get; set; } = "X";

    public GameMode Mode { get; set; }

    public GameStatus Status { get; set; } = GameStatus.InProgress;

    public string? Winner { get; set; }

    public List<int[]> WinningCells { get; set; } = new();

    public List<Move> MoveHistory { get; set; } = new();
}