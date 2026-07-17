using TicTacToe.Domain;

namespace TicTacToe.Specs.UnitTests;

public class HeuristicBotTests
{
    [Fact]
    public void ChooseMove_NarBotenKanVinna_ValjerVinstrutan()
    {
        var board = Board.Empty();
        board.TryPlace(1, Player.X);
        board.TryPlace(2, Player.X);
        var bot = new HeuristicBot();

        int move = bot.ChooseMove(board, Player.X);

        Assert.Equal(3, move);
    }

    [Fact]
    public void ChooseMove_NarLagreRutaArTomMenHogreVinner_ValjerVinstrutan()
    {
        // X har 3 och 5 (vinst på 7 via linjen 3-5-7). Rutorna 1, 2, 4 är tomma och
        // lägre numrerade men vinner inte - en "första tomma"-bot skulle välja 1 och missa vinsten.
        var board = Board.Empty();
        board.TryPlace(3, Player.X);
        board.TryPlace(5, Player.X);
        var bot = new HeuristicBot();

        int move = bot.ChooseMove(board, Player.X);

        Assert.Equal(7, move);
    }
}
