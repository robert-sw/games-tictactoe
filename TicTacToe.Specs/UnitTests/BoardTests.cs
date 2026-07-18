using TicTacToe.Domain;

namespace TicTacToe.Specs.UnitTests;

public class BoardTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(10)]
    [InlineData(-1)]
    public void At_RutaUtanforBradet_KastarArgumentOutOfRange(int square)
    {
        // Arrange
        var board = Board.Empty();

        // Act + Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => board.At(square));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(10)]
    [InlineData(-1)]
    public void IsEmpty_RutaUtanforBradet_KastarArgumentOutOfRange(int square)
    {
        // Arrange
        var board = Board.Empty();

        // Act + Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => board.IsEmpty(square));
    }

    [Fact]
    public void At_GiltigRuta_ReturnerarMarkeringen()
    {
        // Arrange
        var board = Board.Empty();
        board.TryPlace(5, Player.X);

        // Act + Assert
        Assert.Equal(Player.X, board.At(5));
        Assert.True(board.IsEmpty(1));
    }
}
