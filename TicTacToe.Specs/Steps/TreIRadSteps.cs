using Reqnroll;
using TicTacToe.Domain;

namespace TicTacToe.Specs.Steps;

[Binding]
public class TreIRadSteps
{
    private readonly TreIRadContext _context;

    public TreIRadSteps(TreIRadContext context)
    {
        _context = context;
    }

    [Given("ett tomt bräde")]
    public void GivetEttTomtBrade()
    {
        _context.Board = Board.Empty();
        _context.Game = new Game(Player.X, new ThreeMoveDrawRule());
    }

    [Given("ett bräde där ruta {int} är upptagen av {word}")]
    public void GivetEttBradeDarRutaArUpptagenAv(int ruta, string spelare)
    {
        _context.Board = Board.Empty();
        AssertAccepted(_context.Board.TryPlace(ruta, Enum.Parse<Player>(spelare)));
    }

    [Given("en slumpkälla seedad med värdet {int}")]
    public void GivetEnSlumpkallaSeedadMedVardet(int seed)
    {
        _context.Game = new Game(new SeededStartingPlayerSelector(seed), new ThreeMoveDrawRule());
    }

    [Given("ett bräde där {word} har markeringar på rutorna {int}, {int} och {int}")]
    public void GivetEttBradeDarSpelarenHarMarkeringarPaRutorna(string spelare, int ruta1, int ruta2, int ruta3)
    {
        var player = Enum.Parse<Player>(spelare);
        _context.Board = Board.Empty();
        AssertAccepted(_context.Board.TryPlace(ruta1, player));
        AssertAccepted(_context.Board.TryPlace(ruta2, player));
        AssertAccepted(_context.Board.TryPlace(ruta3, player));
    }

    [Given("ett bräde där X och O tillsammans gjort sex drag utan att någon har tre i rad")]
    public void GivetEttBradeDarXOchOTillsammansGjortSexDrag()
    {
        _context.Board = Board.Empty();
        AssertAccepted(_context.Board.TryPlace(1, Player.X));
        AssertAccepted(_context.Board.TryPlace(2, Player.O));
        AssertAccepted(_context.Board.TryPlace(3, Player.X));
        AssertAccepted(_context.Board.TryPlace(4, Player.O));
        AssertAccepted(_context.Board.TryPlace(5, Player.X));
        AssertAccepted(_context.Board.TryPlace(6, Player.O));
    }

    [When("ett parti startar")]
    public void NarEttPartiStartar()
    {
        // Partiet sätts upp i Given-steget; startskedet kräver ingen åtgärd här.
    }

    [When("{word} försöker lägga på ruta {int}")]
    public void NarSpelarenForsokerLaggaPaRuta(string spelare, int ruta)
    {
        _context.LastMove = _context.Board.TryPlace(ruta, Enum.Parse<Player>(spelare));
    }

    [When("{word} lägger på ruta {int}")]
    public void NarSpelarenLaggerPaRuta(string spelare, int ruta)
    {
        _context.LastMove = RequireGame().TryPlace(ruta, Enum.Parse<Player>(spelare));
    }

    [Then("är startspelaren {word}")]
    public void SaArStartspelaren(string spelare)
    {
        Assert.Equal(Enum.Parse<Player>(spelare), RequireGame().Turn);
    }

    [Then("är det O:s tur att lägga nästa drag")]
    public void SaArDetOsTurAttLaggaNastaDrag()
    {
        Assert.Equal(Player.O, RequireGame().Turn);
    }

    [Then("har {word} vunnit")]
    public void SaHarSpelarenVunnit(string spelare)
    {
        var player = Enum.Parse<Player>(spelare);
        Assert.True(CurrentBoard().HasWon(player));
    }

    [Then("är partiet inte oavgjort")]
    public void SaArPartietInteOavgjort()
    {
        Assert.False(EvaluateResult().IsDraw);
    }

    [Then("är partiet oavgjort")]
    public void SaArPartietOavgjort()
    {
        Assert.True(EvaluateResult().IsDraw);
    }

    [Then("resultatet är skilt från en vinst")]
    public void SaResultatetArSkiltFranEnVinst()
    {
        Assert.False(EvaluateResult().IsWin);
    }

    [Then("avvisas draget med orsaken {string}")]
    public void SaAvvisasDragetMedOrsaken(string orsak)
    {
        Assert.NotNull(_context.LastMove);
        Assert.False(_context.LastMove.IsAccepted);
        Assert.Equal(orsak, _context.LastMove.RejectionReason);
    }

    [Given("att ett parti precis är slut")]
    public void GivetAttEttPartiPrecisArSlut()
    {
        // Spela ett riktigt parti till vinst i en session: X (seed 1) får tre i rad på 1-2-3.
        _context.Session = new GameSession(new SeededStartingPlayerSelector(1), new ThreeMoveDrawRule());
        _context.Game = _context.Session.CurrentGame;
        AssertAccepted(_context.Game.TryPlace(1, Player.X));
        AssertAccepted(_context.Game.TryPlace(4, Player.O));
        AssertAccepted(_context.Game.TryPlace(2, Player.X));
        AssertAccepted(_context.Game.TryPlace(5, Player.O));
        AssertAccepted(_context.Game.TryPlace(3, Player.X));

        // Preconditionen ska hålla: partiet är verkligen slut innan scenariot fortsätter.
        Assert.True(_context.Game.Result.IsWin, "Setupen ska lämna ett avslutat parti");
    }

    [When("spelaren väljer att starta nytt spel")]
    public void NarSpelarenValjerAttStartaNyttSpel()
    {
        RequireSession().Apply(PostGameAction.NewGame);
        _context.Game = RequireSession().CurrentGame;
    }

    [Then("är brädet tomt och en ny startspelare slumpas")]
    public void SaArBradetTomtOchEnNyStartspelareSlumpas()
    {
        Assert.Equal(0, RequireGame().Board.MovesPlayed);
        Assert.Equal(Player.X, RequireGame().Turn);
    }

    [When("spelaren väljer att avsluta")]
    public void NarSpelarenValjerAttAvsluta()
    {
        RequireSession().Apply(PostGameAction.Quit);
    }

    [Then("avslutas programmet")]
    public void SaAvslutasProgrammet()
    {
        Assert.True(RequireSession().IsOver);
    }

    private Game RequireGame() =>
        _context.Game ?? throw new InvalidOperationException("Partiet har inte startats");

    private GameSession RequireSession() =>
        _context.Session ?? throw new InvalidOperationException("Sessionen har inte startats");

    private Board CurrentBoard() =>
        _context.Game?.Board ?? _context.Board;

    private GameResult EvaluateResult() =>
        GameResult.Evaluate(CurrentBoard(), new ThreeMoveDrawRule());

    private static void AssertAccepted(MoveResult result) =>
        Assert.True(result.IsAccepted, $"Uppläggningsdraget avvisades: {result.RejectionReason}");
}
