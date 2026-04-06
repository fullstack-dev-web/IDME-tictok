using TicTacToe.Web.Domain;

namespace TicTacToe.Web.Models.Game;

public sealed class GamePlayViewModel
{
    public required IReadOnlyList<CellViewModel> Cells { get; init; }

    public required GameMode Mode { get; init; }

    public required GameOutcome Outcome { get; init; }

    public char? CurrentPlayer { get; init; }

    public required string StatusMessage { get; init; }
    public bool IsFirstLoad { get; init; }
}
