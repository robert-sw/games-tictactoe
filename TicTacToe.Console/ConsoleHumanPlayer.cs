using TicTacToe.Domain;

namespace TicTacToe.ConsoleApp;

public sealed class ConsoleHumanPlayer : IPlayer
{
    public int ChooseMove(Board board, Player symbol)
    {
        while (true)
        {
            Console.Write($"Spelare {symbol}, ditt drag (1-9): ");
            int? square = MoveParser.Parse(ConsoleInput.ReadLine());
            if (square is not null)
            {
                return square.Value;
            }

            Console.WriteLine("Ogiltig inmatning, skriv en siffra mellan 1 och 9.");
        }
    }
}
