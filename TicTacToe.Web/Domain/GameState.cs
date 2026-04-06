using System.Text.Json.Serialization;

namespace TicTacToe.Web.Domain;

public sealed class GameState
{
    public string Board { get; set; } = TicTacToeRules.CreateEmptyBoard();
    public char CurrentPlayer { get; set; } = TicTacToeRules.PlayerX;
    public GameMode Mode { get; set; }
    public GameOutcome Outcome { get; set; } = GameOutcome.InProgress;

    // Tracks which cells were placed this turn, so only new marks animate.
    public List<int> LastMoveIndices { get; set; } = new();
    public int MoveCount { get; set; }

    [JsonIgnore]
    public bool IsFinished => Outcome != GameOutcome.InProgress;
}
