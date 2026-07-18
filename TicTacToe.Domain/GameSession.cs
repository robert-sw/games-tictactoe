namespace TicTacToe.Domain;

public sealed class GameSession
{
    private readonly IStartingPlayerSelector _startingPlayerSelector;
    private readonly IDrawRule _drawRule;

    public Game CurrentGame { get; private set; }
    public bool IsOver { get; private set; }

    public GameSession(IStartingPlayerSelector startingPlayerSelector, IDrawRule drawRule)
    {
        _startingPlayerSelector = startingPlayerSelector;
        _drawRule = drawRule;
        CurrentGame = new Game(startingPlayerSelector, drawRule);
    }

    // Sessionsflödet är beteende, inte IO: nytt parti med samma regler, eller avslut.
    // Konsolloopen (och en framtida webbfrontend) behöver bara fråga IsOver.
    public void Apply(PostGameAction action)
    {
        if (action == PostGameAction.NewGame)
        {
            CurrentGame = new Game(_startingPlayerSelector, _drawRule);
            return;
        }

        IsOver = true;
    }
}
