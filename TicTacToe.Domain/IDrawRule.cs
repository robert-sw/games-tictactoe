namespace TicTacToe.Domain;

public interface IDrawRule
{
    bool IsDraw(Board board);
}
