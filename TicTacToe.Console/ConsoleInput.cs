namespace TicTacToe.ConsoleApp;

public static class ConsoleInput
{
    // Console.ReadLine ger null vid EOF (Ctrl-D, slut på pipe:ad input, container
    // utan TTY).
    public static string ReadLine() =>
        Console.ReadLine() ?? throw new InputClosedException();
}
