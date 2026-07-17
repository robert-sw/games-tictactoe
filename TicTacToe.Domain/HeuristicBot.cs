namespace TicTacToe.Domain;

public sealed class HeuristicBot : IPlayer
{
    public int ChooseMove(Board board, Player symbol)
    {
        for (int square = 1; square <= 9; square++)
        {
            if (board.WouldWin(square, symbol))
            {
                return square;
            }
        }

        throw new NotImplementedException("Implementera nästa steg i strategin.");
    }
}
