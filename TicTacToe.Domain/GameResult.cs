namespace TicTacToe.Domain;

public sealed class GameResult
{
    public bool IsWin { get; }
    public bool IsDraw { get; }
    public Player? Winner { get; }
    public bool IsFinished => IsWin || IsDraw;

    private GameResult(bool isWin, bool isDraw, Player? winner)
    {
        IsWin = isWin;
        IsDraw = isDraw;
        Winner = winner;
    }

    public static GameResult Win(Player winner) => new(isWin: true, isDraw: false, winner: winner);
    public static GameResult Draw() => new(isWin: false, isDraw: true, winner: null);
    public static GameResult InProgress() => new(isWin: false, isDraw: false, winner: null);

    public static GameResult Evaluate(Board board, IDrawRule drawRule)
    {
        if (board.HasWon(Player.X))
        {
            return Win(Player.X);
        }

        if (board.HasWon(Player.O))
        {
            return Win(Player.O);
        }

        if (drawRule.IsDraw(board))
        {
            return Draw();
        }

        return InProgress();
    }
}
