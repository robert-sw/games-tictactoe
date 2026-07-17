namespace TicTacToe.Domain;

public sealed class Game
{
    public Board Board { get; }
    public Player Turn { get; private set; }

    public Game(Player startingPlayer)
    {
        Board = Board.Empty();
        Turn = startingPlayer;
    }

    public Game(IStartingPlayerSelector selector) : this(selector.SelectStartingPlayer())
    {
    }

    public MoveResult TryPlace(int square, Player player)
    {
        if (player != Turn)
        {
            return MoveResult.Rejected("Inte din tur");
        }

        var result = Board.TryPlace(square, player);

        if (result.IsAccepted)
        {
            Turn = player == Player.X ? Player.O : Player.X;
        }

        return result;
    }
}
