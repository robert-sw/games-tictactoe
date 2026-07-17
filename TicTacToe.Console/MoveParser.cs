using System.Globalization;

namespace TicTacToe.ConsoleApp;

public static class MoveParser
{
    // null = ingen giltig rutsiffra (fel format ELLER utanför 1-9). Validering redan vid
    // UI-gränsen, så domänen aldrig ser en ruta utanför brädet via inmatningen.
    public static int? Parse(string? input)
    {
        if (!int.TryParse(input?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int square))
        {
            return null;
        }

        return square is >= 1 and <= 9 ? square : null;
    }
}
