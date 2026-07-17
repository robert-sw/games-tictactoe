using TicTacToe.Domain;

namespace TicTacToe.ConsoleApp;

public static class PostGameParser
{
    public static PostGameAction? Parse(string? input) =>
        input?.Trim().ToLowerInvariant() switch
        {
            "n" => PostGameAction.NewGame,
            "a" => PostGameAction.Quit,
            _ => null
        };
}
