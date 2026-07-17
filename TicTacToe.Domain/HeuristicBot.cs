namespace TicTacToe.Domain;

public sealed class HeuristicBot : IPlayer
{
    private const int FirstSquare = 1;
    private const int LastSquare = 9;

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

        throw new NotImplementedException("Implementera nästa steg i strategin.");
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
