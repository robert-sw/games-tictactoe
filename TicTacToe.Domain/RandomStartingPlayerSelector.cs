namespace TicTacToe.Domain;

public sealed class RandomStartingPlayerSelector : IStartingPlayerSelector
{
    public Player SelectStartingPlayer() =>
        Random.Shared.Next(0, 2) == 0 ? Player.X : Player.O;
}
