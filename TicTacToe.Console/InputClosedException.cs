namespace TicTacToe.ConsoleApp;

// Kastas när inmatningsströmmen är stängd (EOF). Icke återhämtningsbart för en
// konsolapp - fångas på toppnivån i Program för en kontrollerad avslutning.
public sealed class InputClosedException : Exception
{
    public InputClosedException() : base("Inmatningsströmmen är stängd")
    {
    }
}
