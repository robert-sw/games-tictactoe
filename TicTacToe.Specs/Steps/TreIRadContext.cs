using TicTacToe.Domain;

namespace TicTacToe.Specs.Steps;

public sealed class TreIRadContext
{
    public Board Board { get; set; } = Board.Empty();
    public MoveResult? LastMove { get; set; }
    public Game? Game { get; set; }
    public PostGameAction? Action { get; set; }
}
