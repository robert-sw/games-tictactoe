namespace TicTacToe.Domain;

public sealed class HeuristicBot : IPlayer
{
    private const int FirstSquare = 1;
    private const int LastSquare = 9;

    // Center först, sedan hörn, sedan kanter - stark spelordning i tre i rad.
    private static readonly int[] s_movePreference = [5, 1, 3, 7, 9, 2, 4, 6, 8];

    public int ChooseMove(Board board, Player symbol)
    {
        int? winningMove = FindWinningMove(board, symbol);
        if (winningMove is not null)
        {
            return winningMove.Value;
        }

        Player opponent = symbol == Player.X ? Player.O : Player.X;
        int? blockingMove = FindWinningMove(board, opponent);
        if (blockingMove is not null)
        {
            return blockingMove.Value;
        }

        foreach (int square in s_movePreference)
        {
            if (board.IsEmpty(square))
            {
                return square;
            }
        }

        throw new InvalidOperationException("Inga giltiga drag återstår");
    }

    private static int? FindWinningMove(Board board, Player player)
    {
        for (int square = FirstSquare; square <= LastSquare; square++)
        {
            if (board.WouldWin(square, player))
            {
                return square;
            }
        }

        return null;
    }
}
