namespace TicTacToe.Domain;

public sealed class Board
{
    private const int SquareCount = 9;

    private readonly Player?[] _squares = new Player?[SquareCount];

    public static Board Empty() => new();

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
}
