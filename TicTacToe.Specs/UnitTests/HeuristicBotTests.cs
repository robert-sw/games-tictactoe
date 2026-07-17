using TicTacToe.Domain;

namespace TicTacToe.Specs.UnitTests;

public class HeuristicBotTests
{
    [Fact]
    public void ChooseMove_NarBotenKanVinna_ValjerVinstrutan()
    {
        // Arrange: X har två i rad på 1-2, ruta 3 fullbordar linjen.
        var board = Board.Empty();
        board.TryPlace(1, Player.X);
        board.TryPlace(2, Player.X);
        var bot = new HeuristicBot();

        // Act
        int move = bot.ChooseMove(board, Player.X);

        // Assert
        Assert.Equal(3, move);
    }

    [Fact]
    public void ChooseMove_NarLagreRutaArTomMenHogreVinner_ValjerVinstrutan()
    {
        // Arrange: X har 3 och 5 (vinst på 7 via linjen 3-5-7). Rutorna 1, 2, 4 är tomma
        // och lägre numrerade men vinner inte - en "första tomma"-bot skulle välja 1.
        var board = Board.Empty();
        board.TryPlace(3, Player.X);
        board.TryPlace(5, Player.X);
        var bot = new HeuristicBot();

        // Act
        int move = bot.ChooseMove(board, Player.X);

        // Assert
        Assert.Equal(7, move);
    }

    [Fact]
    public void ChooseMove_NarMotstandarenKanVinna_ValjerBlockeringsrutan()
    {
        // Arrange: O har två i rad på 4-5; ruta 6 skulle ge O vinst.
        var board = Board.Empty();
        board.TryPlace(4, Player.O);
        board.TryPlace(5, Player.O);
        var bot = new HeuristicBot();

        // Act
        int move = bot.ChooseMove(board, Player.X);

        // Assert
        Assert.Equal(6, move);
    }

    [Fact]
    public void ChooseMove_NarBotenInteKanVinnaEllerBlockera_ValjerBastaRuta()
    {
        // Arrange: O har tagit hörnet ruta 1; boten kan varken vinna eller blockera.
        var board = Board.Empty();
        board.TryPlace(1, Player.O);
        var bot = new HeuristicBot();

        // Act
        int move = bot.ChooseMove(board, Player.X);

        // Assert
        Assert.Equal(5, move);
    }
}
