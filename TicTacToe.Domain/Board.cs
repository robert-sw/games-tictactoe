namespace TicTacToe.Domain;

public sealed class Board
{
    private const int SquareCount = 9;

    private static readonly int[][] s_winningLines =
    [
        [1, 2, 3],
        [4, 5, 6],
        [7, 8, 9],
        [1, 4, 7],
        [2, 5, 8],
        [3, 6, 9],
        [1, 5, 9],
        [3, 5, 7]
    ];

    private readonly Player?[] _squares = new Player?[SquareCount];
    public int MovesPlayed => _squares.Count(s => s is not null);

    public int CountOf(Player player) => _squares.Count(s => s == player);

    public static Board Empty() => new();

    public bool IsEmpty(int square) => _squares[IndexOf(square)] is null;

    public Player? At(int square) => _squares[IndexOf(square)];

    private static int IndexOf(int square)
    {
        if (square < 1 || square > SquareCount)
        {
            throw new ArgumentOutOfRangeException(nameof(square), square, "Rutan måste vara 1-9");
        }

        return square - 1;
    }

    public MoveResult TryPlace(int square, Player player)
    {
        if (square < 1 || square > SquareCount)
        {
            return MoveResult.Rejected("Rutan är utanför brädet");
        }

        if (_squares[square - 1] is not null)
        {
            return MoveResult.Rejected("Rutan är upptagen");
        }

        _squares[square - 1] = player;
        return MoveResult.Accepted();
    }

    public bool HasWon(Player player)
    {
        foreach (var line in s_winningLines)
        {
            if (LineCompletedBy(line, player))
            {
                return true;
            }
        }

        return false;
    }

    public bool WouldWin(int square, Player player)
    {
        if (!IsEmpty(square))
        {
            return false;
        }

        foreach (var line in s_winningLines)
        {
            if (LineCompletedBy(line, player, pendingSquare: square))
            {
                return true;
            }
        }

        return false;
    }

    // pendingSquare räknas som spelarens trots att rutan är tom (0 = ingen ruta)
    private bool LineCompletedBy(int[] line, Player player, int pendingSquare = 0) =>
        line.All(s => s == pendingSquare || _squares[s - 1] == player);
}
