using TicTacToe.ConsoleApp;

namespace TicTacToe.Specs.UnitTests;

public class ConsoleInputTests
{
    [Fact]
    public void ReadLine_NarStrommenArStangd_KastarInputClosedException()
    {
        // Arrange: en tom inläsare simulerar stängd stdin (EOF).
        Console.SetIn(new StringReader(""));

        // Act + Assert
        Assert.Throws<InputClosedException>(() => ConsoleInput.ReadLine());
    }

    [Fact]
    public void ReadLine_NarEnRadFinns_ReturnerarRaden()
    {
        // Arrange
        Console.SetIn(new StringReader("5\n"));

        // Act
        string line = ConsoleInput.ReadLine();

        // Assert
        Assert.Equal("5", line);
    }
}
