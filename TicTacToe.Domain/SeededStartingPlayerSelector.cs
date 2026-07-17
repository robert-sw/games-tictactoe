namespace TicTacToe.Domain;

public sealed class SeededStartingPlayerSelector : IStartingPlayerSelector
{
    private readonly int _seed;

    public SeededStartingPlayerSelector(int seed)
    {
        _seed = seed;
    }

    public Player SelectStartingPlayer()
    {
        Random random = new Random(_seed);
        return random.Next(0, 2) == 0 ? Player.X : Player.O;
    }
}
