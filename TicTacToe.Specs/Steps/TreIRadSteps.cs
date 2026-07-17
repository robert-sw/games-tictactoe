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
    }

    [Given("ett bräde där ruta {int} är upptagen av {word}")]
    public void GivetEttBradeDarRutaArUpptagenAv(int ruta, string spelare)
    {
        _context.Board = Board.Empty();
        AssertAccepted(_context.Board.TryPlace(ruta, Enum.Parse<Player>(spelare)));
    }

    [When("{word} försöker lägga på ruta {int}")]
    public void NarSpelarenForsokerLaggaPaRuta(string spelare, int ruta)
    {
        _context.LastMove = _context.Board.TryPlace(ruta, Enum.Parse<Player>(spelare));
    }

    [Then("avvisas draget med orsaken {string}")]
    public void SaAvvisasDragetMedOrsaken(string orsak)
    {
        Assert.NotNull(_context.LastMove);
        Assert.False(_context.LastMove.IsAccepted);
        Assert.Equal(orsak, _context.LastMove.RejectionReason);
    }

    private static void AssertAccepted(MoveResult result) =>
        Assert.True(result.IsAccepted, $"Uppläggningsdraget avvisades: {result.RejectionReason}");
}
