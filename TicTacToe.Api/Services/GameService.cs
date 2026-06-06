using TicTacToe.Api.Models;

namespace TicTacToe.Api.Services;

public class GameService
{
    private readonly Dictionary<Guid, Game> _games = new();

    private readonly Scoreboard _scoreboard = new();

    public Game CreateGame(GameMode mode)
    {
        var game = new Game
        {
            Mode = mode
        };

        _games[game.Id] = game;

        return game;
    }

    public Game? GetGame(Guid id)
    {
        return _games.ContainsKey(id)
            ? _games[id]
            : null;
    }

    public Scoreboard GetScoreboard()
    {
        return _scoreboard;
    }

    public void ResetScoreboard()
    {
        _scoreboard.XWins = 0;
        _scoreboard.OWins = 0;
        _scoreboard.Draws = 0;
    }

    public Game ResetGame(Guid id)
    {
        var game = _games[id];

        game.Board =
        [
            ["", "", ""],
            ["", "", ""],
            ["", "", ""]
        ];

        game.CurrentPlayer = "X";
        game.Status = GameStatus.InProgress;
        game.Winner = null;
        game.MoveHistory.Clear();
        game.WinningCells.Clear();

        return game;
    }

    public Game MakeMove(Guid id, int row, int col)
    {
        var game = _games[id];

        if (game.Status != GameStatus.InProgress)
            throw new Exception("Game completed");

        if (row < 0 || row > 2 || col < 0 || col > 2)
            throw new Exception("Invalid position");

        if (game.Board[row][col] != "")
            throw new Exception("Cell occupied");

        game.Board[row][col] = game.CurrentPlayer;

        game.MoveHistory.Add(new Move
        {
            MoveNumber = game.MoveHistory.Count + 1,
            Player = game.CurrentPlayer,
            Row = row,
            Column = col
        });

        CheckWinner(game);

        if (game.Status == GameStatus.InProgress)
        {
            game.CurrentPlayer =
                game.CurrentPlayer == "X" ? "O" : "X";
        }

        if (game.Mode == GameMode.Computer &&
            game.CurrentPlayer == "O" &&
            game.Status == GameStatus.InProgress)
        {
            ComputerMove(game);
        }

        return game;
    }

    private void CheckWinner(Game game)
    {
        var b = game.Board;

        int[][][] wins =
        [
            [[0,0],[0,1],[0,2]],
            [[1,0],[1,1],[1,2]],
            [[2,0],[2,1],[2,2]],

            [[0,0],[1,0],[2,0]],
            [[0,1],[1,1],[2,1]],
            [[0,2],[1,2],[2,2]],

            [[0,0],[1,1],[2,2]],
            [[0,2],[1,1],[2,0]]
        ];

        foreach (var combo in wins)
        {
            var a = combo[0];
            var b1 = combo[1];
            var c = combo[2];

            string first = b[a[0]][a[1]];

            if (first != "" &&
                first == b[b1[0]][b1[1]] &&
                first == b[c[0]][c[1]])
            {
                game.Status = GameStatus.Won;
                game.Winner = first;
                game.WinningCells = combo.ToList();

                if (first == "X")
                    _scoreboard.XWins++;
                else
                    _scoreboard.OWins++;

                return;
            }
        }

        bool full = true;

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                if (b[i][j] == "")
                    full = false;
            }
        }

        if (full)
        {
            game.Status = GameStatus.Draw;
            _scoreboard.Draws++;
        }
    }

    public Game Undo(Guid id)
    {
        var game = _games[id];

        if (game.Status != GameStatus.InProgress)
        {
            throw new Exception("Undo disabled after completion");
        }

        if (!game.MoveHistory.Any())
            return game;

        int undoCount = game.Mode == GameMode.Computer ? 2 : 1;

        for (int i = 0; i < undoCount; i++)
        {
            if (!game.MoveHistory.Any())
                break;

            var last = game.MoveHistory.Last();

            game.Board[last.Row][last.Column] = "";

            game.MoveHistory.Remove(last);
        }

        game.Status = GameStatus.InProgress;
        game.Winner = null;
        game.WinningCells.Clear();

        game.CurrentPlayer =
            game.MoveHistory.Count % 2 == 0 ? "X" : "O";

        return game;
    }

    private void ComputerMove(Game game)
    {
        // 1. WIN if possible
        var winningMove = FindWinningMove(game, "O");

        if (winningMove != null)
        {
            MakeComputerMove(game, winningMove[0], winningMove[1]);
            return;
        }

        // 2. BLOCK X if X can win next
        var blockingMove = FindWinningMove(game, "X");

        if (blockingMove != null)
        {
            MakeComputerMove(game, blockingMove[0], blockingMove[1]);
            return;
        }

        // 3. TAKE CENTER
        if (game.Board[1][1] == "")
        {
            MakeComputerMove(game, 1, 1);
            return;
        }

        // 4. TAKE CORNER
        int[][] corners =
        [
            [0,0],
            [0,2],
            [2,0],
            [2,2]
        ];

        foreach (var c in corners)
        {
            if (game.Board[c[0]][c[1]] == "")
            {
                MakeComputerMove(game, c[0], c[1]);
                return;
            }
        }

        // 5. TAKE ANY AVAILABLE CELL
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                if (game.Board[i][j] == "")
                {
                    MakeComputerMove(game, i, j);
                    return;
                }
            }
        }
    }

    private void MakeComputerMove(Game game, int row, int col)
    {
        game.Board[row][col] = "O";

        game.MoveHistory.Add(new Move
        {
            MoveNumber = game.MoveHistory.Count + 1,
            Player = "O",
            Row = row,
            Column = col
        });

        CheckWinner(game);

        if (game.Status == GameStatus.InProgress)
        {
            game.CurrentPlayer = "X";
        }
    }

    private int[]? FindWinningMove(Game game, string player)
    {
        int[][][] wins =
        [
            [[0,0],[0,1],[0,2]],
            [[1,0],[1,1],[1,2]],
            [[2,0],[2,1],[2,2]],

            [[0,0],[1,0],[2,0]],
            [[0,1],[1,1],[2,1]],
            [[0,2],[1,2],[2,2]],

            [[0,0],[1,1],[2,2]],
            [[0,2],[1,1],[2,0]]
        ];

        foreach (var combo in wins)
        {
            int playerCount = 0;

            int emptyCount = 0;

            int[]? emptyCell = null;

            foreach (var cell in combo)
            {
                var value = game.Board[cell[0]][cell[1]];

                if (value == player)
                {
                    playerCount++;
                }
                else if (value == "")
                {
                    emptyCount++;
                    emptyCell = cell;
                }
            }

            if (playerCount == 2 &&
                emptyCount == 1)
            {
                return emptyCell;
            }
        }

        return null;
    }
}