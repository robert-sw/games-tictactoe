using TicTacToe.Domain;

namespace TicTacToe.ConsoleApp;

public static class BoardRenderer
{
    public static string Render(Board board)
    {
        string GetCell(int square)
        {
            var player = board.At(square);
            return player switch
            {
                Player.X => "X",
                Player.O => "O",
                null => " ",
                _ => throw new InvalidOperationException($"Oväntat spelarvärde: {player}")
            };
        }

        string[] rows =
        [
            $" {GetCell(1)} | {GetCell(2)} | {GetCell(3)}",
            "---+---+---",
            $" {GetCell(4)} | {GetCell(5)} | {GetCell(6)}",
            "---+---+---",
            $" {GetCell(7)} | {GetCell(8)} | {GetCell(9)}"
        ];

        return string.Join("\n", rows);
    }
}
