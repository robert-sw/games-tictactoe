using TicTacToe.ConsoleApp;
using TicTacToe.Domain;

// Läge och draw-regel väljs EN gång; "nytt spel" behåller läget och är tillståndslöst.
var (playerX, playerO) = SelectMode();
var drawRule = new ThreeMoveDrawRule();

while (true)
{
    var game = new Game(new RandomStartingPlayerSelector());

    while (true)
    {
        Console.WriteLine(BoardRenderer.Render(game.Board));
        Console.WriteLine($"Spelare {game.Turn} är på tur.");

        IPlayer current = game.Turn == Player.X ? playerX : playerO;
        int square = current.ChooseMove(game.Board, game.Turn);

        if (current is HeuristicBot)
        {
            Console.WriteLine($"Boten valde ruta {square}.");
            Thread.Sleep(1500);
        }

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

    if (ReadPostGameAction() == PostGameAction.Quit)
    {
        break;
    }
}

(IPlayer x, IPlayer o) SelectMode()
{
    Console.WriteLine("Välj läge:");
    Console.WriteLine("  1 = Människa mot människa");
    Console.WriteLine("  2 = Människa mot bot");
    Console.WriteLine("  3 = Bot mot bot");

    while (true)
    {
        Console.Write("Val: ");
        switch (Console.ReadLine()?.Trim())
        {
            case "1":
                return (new ConsoleHumanPlayer(), new ConsoleHumanPlayer());
            case "2":
                return (new ConsoleHumanPlayer(), new HeuristicBot());
            case "3":
                return (new HeuristicBot(), new HeuristicBot());
            default:
                Console.WriteLine("Ogiltigt val, skriv 1, 2 eller 3.");
                break;
        }
    }
}

PostGameAction ReadPostGameAction()
{
    while (true)
    {
        Console.Write("Nytt spel (n) eller avsluta (a)? ");
        PostGameAction? action = PostGameParser.Parse(Console.ReadLine());
        if (action is not null)
        {
            return action.Value;
        }

        Console.WriteLine("Ogiltigt val, skriv n eller a.");
    }
}
