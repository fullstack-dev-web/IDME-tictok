using TicTacToe.Web.Domain;

namespace TicTacToe.Web.Ai;

public sealed class UnbeatableComputerPlayer
{
    private const int WinScore = 10;
    private const int LossScore = -10;
    private const int DrawScore = 0;

    public int ChooseMove(string board)
    {
        if (board.Length != 9)
        {
            throw new ArgumentException("Board must have length 9.", nameof(board));
        }

        var bestScore = int.MinValue;
        var bestMove = -1;

        for (var index = 0; index < 9; index++)
        {
            if (board[index] != TicTacToeRules.EmptyCell)
            {
                continue;
            }

            if (!TicTacToeRules.TryApplyMove(board, index, TicTacToeRules.PlayerO, out var nextBoard))
            {
                continue;
            }

            var score = Minimax(nextBoard, isMaximizingForO: false);
            if (score > bestScore)
            {
                bestScore = score;
                bestMove = index;
            }
        }

        if (bestMove < 0)
        {
            throw new InvalidOperationException("No legal move available for the computer.");
        }

        return bestMove;
    }

    private static int Minimax(string board, bool isMaximizingForO)
    {
        var outcome = TicTacToeRules.EvaluateOutcome(board);
        switch (outcome)
        {
            case GameOutcome.XWins:
                return LossScore;
            case GameOutcome.OWins:
                return WinScore;
            case GameOutcome.Draw:
                return DrawScore;
            default:
                break;
        }

        if (isMaximizingForO)
        {
            var best = int.MinValue;
            for (var index = 0; index < 9; index++)
            {
                if (board[index] != TicTacToeRules.EmptyCell)
                {
                    continue;
                }

                if (!TicTacToeRules.TryApplyMove(board, index, TicTacToeRules.PlayerO, out var nextBoard))
                {
                    continue;
                }

                var score = Minimax(nextBoard, isMaximizingForO: false);
                best = Math.Max(best, score);
            }

            return best;
        }
        else
        {
            var best = int.MaxValue;
            for (var index = 0; index < 9; index++)
            {
                if (board[index] != TicTacToeRules.EmptyCell)
                {
                    continue;
                }

                if (!TicTacToeRules.TryApplyMove(board, index, TicTacToeRules.PlayerX, out var nextBoard))
                {
                    continue;
                }

                var score = Minimax(nextBoard, isMaximizingForO: true);
                best = Math.Min(best, score);
            }

            return best;
        }
    }
}
