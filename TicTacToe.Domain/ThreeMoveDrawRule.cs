namespace TicTacToe.Domain;

public sealed class ThreeMoveDrawRule : IDrawRule
{
    private const int MarksPerPlayer = 3;

    // Räknar per spelare - "båda har satt sina tre" - inte totalsumman, så regeln
    // ger rätt svar även för bräden som inte byggts via Games turordning.
    // !HasWon-kontrollerna gör den fristående: rätt svar även utanför
    // GameResult.Evaluate, där vinst annars kollas före oavgjort.
    public bool IsDraw(Board board) =>
        board.CountOf(Player.X) >= MarksPerPlayer
        && board.CountOf(Player.O) >= MarksPerPlayer
        && !board.HasWon(Player.X)
        && !board.HasWon(Player.O);
}
