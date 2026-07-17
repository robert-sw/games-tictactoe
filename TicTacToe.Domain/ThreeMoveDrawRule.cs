namespace TicTacToe.Domain;

public sealed class ThreeMoveDrawRule : IDrawRule
{
    // !HasWon-kontrollerna gör regeln fristående: den ger rätt svar även när den
    // anropas utanför GameResult.Evaluate, där vinst annars kollas före oavgjort.
    public bool IsDraw(Board board) =>
        board.MovesPlayed >= 6
        && !board.HasWon(Player.X)
        && !board.HasWon(Player.O);
}
