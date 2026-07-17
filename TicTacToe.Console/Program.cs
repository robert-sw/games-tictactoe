using TicTacToe.ConsoleApp;
using TicTacToe.Domain;

var board = Board.Empty();
Console.WriteLine(BoardRenderer.Render(board));

int square = ReadMove();
MoveResult result = board.TryPlace(square, Player.X);
if (!result.IsAccepted)
{
    Console.WriteLine(result.RejectionReason);
}

Console.WriteLine(BoardRenderer.Render(board));

int ReadMove()
{
    while (true)
    {
        Console.Write("Ditt drag (1-9): ");
        int? parsed = MoveParser.Parse(Console.ReadLine());
        if (parsed is not null)
        {
            return parsed.Value;
        }

        Console.WriteLine("Ogiltig inmatning, skriv en siffra mellan 1 och 9.");
    }
}
