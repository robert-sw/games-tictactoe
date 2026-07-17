namespace TicTacToe.Domain;

public interface IPlayer
{
    int ChooseMove(Board board, Player symbol);
}
