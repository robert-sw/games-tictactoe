using System.Text;
using TicTacToe.ConsoleApp;
using TicTacToe.Domain;

try
{
    Console.OutputEncoding = Encoding.UTF8;
}
catch (IOException)
{
}

// Hela sessionen ligger i try-blocket: stängd stdin (EOF) kan inträffa vid vilken
// inmatning som helst och ger en enda kontrollerad utgång i stället för evig loop.
try
{
    // Läge väljs EN gång; sessionen äger reglerna och nytt spel/avsluta-flödet.
    var (playerX, playerO) = SelectMode();
    var session = new GameSession(new RandomStartingPlayerSelector(), new ThreeMoveDrawRule());

    while (!session.IsOver)
    {
        var game = session.CurrentGame;
        string? errorMessage = null;

        while (true)
        {
            DrawBoard(game.Board);
            Console.WriteLine($"Spelare {game.Turn} är på tur.");

            if (errorMessage is not null)
            {
                Console.WriteLine(errorMessage);
                errorMessage = null;
            }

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
                errorMessage = result.RejectionReason;
                continue;
            }

            GameResult outcome = game.Result;

            if (outcome.IsWin)
            {
                DrawBoard(game.Board);
                Console.WriteLine($"Spelare {outcome.Winner} vann!");
                break;
            }

            if (outcome.IsDraw)
            {
                DrawBoard(game.Board);
                Console.WriteLine("Oavgjort!");
                break;
            }
        }

        session.Apply(ReadPostGameAction());
    }
}
catch (InputClosedException)
{
    Console.WriteLine();
    Console.WriteLine("Inmatningen stängdes - avslutar spelet.");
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
        switch (ConsoleInput.ReadLine().Trim())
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
        PostGameAction? action = PostGameParser.Parse(ConsoleInput.ReadLine());
        if (action is not null)
        {
            return action.Value;
        }

        Console.WriteLine("Ogiltigt val, skriv n eller a.");
    }
}

void DrawBoard(Board board)
{
    // Console.Clear kastar IOException vid omdirigerad utdata (t.ex. pipe:ad input) - hoppa clear då.
    try
    {
        Console.Clear();
    }
    catch (IOException)
    {
    }

    Console.WriteLine(BoardRenderer.Render(board));
}
