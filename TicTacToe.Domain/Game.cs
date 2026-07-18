namespace TicTacToe.Domain;

public sealed class Game
{
    private readonly IDrawRule _drawRule;

    public Board Board { get; }
    public Player Turn { get; private set; }
    public GameResult Result { get; private set; }

    public Game(Player startingPlayer, IDrawRule drawRule)
    {
        Board = Board.Empty();
        Turn = startingPlayer;
        Result = GameResult.InProgress();
        _drawRule = drawRule;
    }

    public Game(IStartingPlayerSelector selector, IDrawRule drawRule)
        : this(selector.SelectStartingPlayer(), drawRule)
    {
    }

    // Valideringsordning: partiets status, sedan tur, sedan brädet - ett avslutat
    // parti kan aldrig ta emot fler drag, oavsett vem som frågar.
    public MoveResult TryPlace(int square, Player player)
    {
        if (Result.IsFinished)
        {
            return MoveResult.Rejected("Partiet är redan avslutat");
        }

        if (player != Turn)
        {
            return MoveResult.Rejected("Inte din tur");
        }

        var result = Board.TryPlace(square, player);

        if (result.IsAccepted)
        {
            Result = GameResult.Evaluate(Board, _drawRule);
            Turn = player == Player.X ? Player.O : Player.X;
        }

        return result;
    }
}
