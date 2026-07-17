namespace TicTacToe.Domain;

public sealed class MoveResult
{
    public bool IsAccepted { get; }
    public string? RejectionReason { get; }

    private MoveResult(bool isAccepted, string? rejectionReason)
    {
        IsAccepted = isAccepted;
        RejectionReason = rejectionReason;
    }

    public static MoveResult Accepted() => new(isAccepted: true, rejectionReason: null);

    public static MoveResult Rejected(string reason) => new(isAccepted: false, rejectionReason: reason);
}
