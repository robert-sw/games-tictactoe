using TicTacToe.ConsoleApp;
using TicTacToe.Domain;

var game = new Game(new RandomStartingPlayerSelector());
var drawRule = new ThreeMoveDrawRule();

while (true)
{
    Console.WriteLine(BoardRenderer.Render(game.Board));
    Console.WriteLine($"Spelare {game.Turn} är på tur.");

    int square = ReadMove();
    MoveResult result = game.TryPlace(square, game.Turn);

    if (!result.IsAccepted)
    {
        Console.WriteLine(result.RejectionReason);
        continue;
    }

    GameResult outcome = GameResult.Evaluate(game.Board, drawRule);

    if (outcome.IsWin)
    {
        Console.WriteLine(BoardRenderer.Render(game.Board));
        Console.WriteLine($"Spelare {outcome.Winner} vann!");
        break;
    }

    if (outcome.IsDraw)
    {
        Console.WriteLine(BoardRenderer.Render(game.Board));
        Console.WriteLine("Oavgjort!");
        break;
    }
}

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
