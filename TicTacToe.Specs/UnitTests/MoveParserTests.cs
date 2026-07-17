using TicTacToe.ConsoleApp;

namespace TicTacToe.Specs.UnitTests;

public class MoveParserTests
{
    [Theory]
    [InlineData("5", 5)]
    [InlineData(" 3 ", 3)]
    [InlineData("1", 1)]
    [InlineData("9", 9)]
    public void Parse_GiltigRutsiffra_ReturnerarTalet(string input, int expected)
    {
        Assert.Equal(expected, MoveParser.Parse(input));
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("0")]
    [InlineData("10")]
    [InlineData("-1")]
    public void Parse_OgiltigInmatning_ReturnerarNull(string? input)
    {
        Assert.Null(MoveParser.Parse(input));
    }
}
