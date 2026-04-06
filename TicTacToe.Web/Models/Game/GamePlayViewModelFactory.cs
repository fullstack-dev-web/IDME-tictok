using TicTacToe.Web.Domain;

namespace TicTacToe.Web.Models.Game;

public static class GamePlayViewModelFactory
{
    public static GamePlayViewModel FromState(GameState state)
    {
        int[]? winningLine = null;
        if (state.Outcome is GameOutcome.XWins or GameOutcome.OWins)
        {
            winningLine = TicTacToeRules.GetWinningLine(state.Board);
        }

        HashSet<int>? winSet = winningLine is null ? null : new HashSet<int>(winningLine);
        var newMoveSet = new HashSet<int>(state.LastMoveIndices);

        var cells = new CellViewModel[9];
        for (var i = 0; i < 9; i++)
        {
            var mark = state.Board[i];
            var isEmpty = mark == TicTacToeRules.EmptyCell;
            var canClick = ComputeCanClick(state, isEmpty);
            cells[i] = new CellViewModel
            {
                Index = i,
                Symbol = isEmpty ? null : mark,
                CanClick = canClick,
                IsWinningCell = winSet is not null && winSet.Contains(i),
                IsNewMove = newMoveSet.Contains(i)
            };
        }

        return new GamePlayViewModel
        {
            Cells = cells,
            Mode = state.Mode,
            Outcome = state.Outcome,
            CurrentPlayer = state.IsFinished ? null : state.CurrentPlayer,
            StatusMessage = BuildStatusMessage(state),
            IsFirstLoad = state.MoveCount == 0
        };
    }

    private static bool ComputeCanClick(GameState state, bool isEmpty)
    {
        if (!isEmpty || state.IsFinished)
        {
            return false;
        }

        if (state.Mode == GameMode.VersusComputer && state.CurrentPlayer != TicTacToeRules.PlayerX)
        {
            return false;
        }

        return true;
    }

    private static string BuildStatusMessage(GameState state)
    {
        switch (state.Outcome)
        {
            case GameOutcome.XWins:
                return "Result: X wins.";
            case GameOutcome.OWins:
                return "Result: O wins.";
            case GameOutcome.Draw:
                return "Result: draw.";
            case GameOutcome.InProgress:
            default:
                if (state.Mode == GameMode.VersusComputer)
                {
                    return state.CurrentPlayer == TicTacToeRules.PlayerX
                        ? "Your turn — you play X."
                        : "Computer (O) is thinking…";
                }

                return $"Turn: player {state.CurrentPlayer}.";
        }
    }
}
