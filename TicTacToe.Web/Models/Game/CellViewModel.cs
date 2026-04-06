namespace TicTacToe.Web.Models.Game;

public sealed class CellViewModel
{
    public int Index { get; init; }

    public char? Symbol { get; init; }

    public bool CanClick { get; init; }

    public bool IsWinningCell { get; init; }
    public bool IsNewMove { get; init; }
}
