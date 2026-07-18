using TicTacToe.Domain;

namespace TicTacToe.Specs.UnitTests;

public class ThreeMoveDrawRuleTests
{
    [Fact]
    public void IsDraw_TrePerSpelareUtanVinst_ArOavgjort()
    {
        // Arrange: X på 1, 3, 5 och O på 2, 4, 6 - sex markeringar, ingen linje.
        var board = Board.Empty();
        board.TryPlace(1, Player.X);
        board.TryPlace(3, Player.X);
        board.TryPlace(5, Player.X);
        board.TryPlace(2, Player.O);
        board.TryPlace(4, Player.O);
        board.TryPlace(6, Player.O);
        var rule = new ThreeMoveDrawRule();

        // Act + Assert
        Assert.True(rule.IsDraw(board));
    }

    [Fact]
    public void IsDraw_FyraMotTvaUtanVinst_ArInteOavgjort()
    {
        // Arrange: handbyggt bräde som kringgår turordningen - X har fyra markeringar,
        // O bara två. Totalsumman är sex, men O har inte satt sina tre än.
        var board = Board.Empty();
        board.TryPlace(1, Player.X);
        board.TryPlace(3, Player.X);
        board.TryPlace(6, Player.X);
        board.TryPlace(8, Player.X);
        board.TryPlace(2, Player.O);
        board.TryPlace(4, Player.O);
        var rule = new ThreeMoveDrawRule();

        // Act + Assert
        Assert.False(rule.IsDraw(board));
    }

    [Fact]
    public void IsDraw_TrePerSpelareMedVinst_ArInteOavgjort()
    {
        // Arrange: X har tre i rad på 1-2-3 - vinst, inte oavgjort, även vid 3+3.
        var board = Board.Empty();
        board.TryPlace(1, Player.X);
        board.TryPlace(2, Player.X);
        board.TryPlace(3, Player.X);
        board.TryPlace(4, Player.O);
        board.TryPlace(5, Player.O);
        board.TryPlace(7, Player.O);
        var rule = new ThreeMoveDrawRule();

        // Act + Assert
        Assert.False(rule.IsDraw(board));
    }

    [Fact]
    public void IsDraw_FarreAnTrePerSpelare_ArInteOavgjort()
    {
        // Arrange: två markeringar var - partiet pågår.
        var board = Board.Empty();
        board.TryPlace(1, Player.X);
        board.TryPlace(3, Player.X);
        board.TryPlace(2, Player.O);
        board.TryPlace(4, Player.O);
        var rule = new ThreeMoveDrawRule();

        // Act + Assert
        Assert.False(rule.IsDraw(board));
    }
}
