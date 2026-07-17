using TicTacToe.ConsoleApp;
using TicTacToe.Domain;

namespace TicTacToe.Specs.UnitTests;

public class PostGameParserTests
{
    [Theory]
    [InlineData("n", PostGameAction.NewGame)]
    [InlineData("N", PostGameAction.NewGame)]
    [InlineData(" a ", PostGameAction.Quit)]
    public void Parse_GiltigtVal_ReturnerarAction(string input, PostGameAction expected)
    {
        Assert.Equal(expected, PostGameParser.Parse(input));
    }

    [Theory]
    [InlineData("x")]
    [InlineData("")]
    [InlineData(null)]
    public void Parse_OgiltigtVal_ReturnerarNull(string? input)
    {
        Assert.Null(PostGameParser.Parse(input));
    }
}
