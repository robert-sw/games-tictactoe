using TicTacToe.ConsoleApp;
using TicTacToe.Domain;

namespace TicTacToe.Specs.UnitTests;

public class BoardRendererTests
{
    [Fact]
    public void Render_TomtBrade_VisarTommaRutor()
    {
        // Arrange
        var board = Board.Empty();

        // Act
        var rendered = BoardRenderer.Render(board);

        // Assert
        var expected =
            "   |   |  \n" +
            "---+---+---\n" +
            "   |   |  \n" +
            "---+---+---\n" +
            "   |   |  ";
        Assert.Equal(expected, rendered);
    }

    [Fact]
    public void Render_MedDragna_VisarXOchO()
    {
        // Arrange
        var board = Board.Empty();
        board.TryPlace(1, Player.X);
        board.TryPlace(5, Player.O);

        // Act
        var rendered = BoardRenderer.Render(board);

        // Assert
        var expected =
            " X |   |  \n" +
            "---+---+---\n" +
            "   | O |  \n" +
            "---+---+---\n" +
            "   |   |  ";
        Assert.Equal(expected, rendered);
    }
}
