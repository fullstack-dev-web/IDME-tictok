namespace TicTacToe.Web.Domain;

public static class TicTacToeRules
{
    public const char EmptyCell = ' ';
    public const char PlayerX = 'X';
    public const char PlayerO = 'O';

    private static readonly int[][] WinLines =
    {
        new[] { 0, 1, 2 },
        new[] { 3, 4, 5 },
        new[] { 6, 7, 8 },
        new[] { 0, 3, 6 },
        new[] { 1, 4, 7 },
        new[] { 2, 5, 8 },
        new[] { 0, 4, 8 },
        new[] { 2, 4, 6 }
    };

    public static string CreateEmptyBoard()
    {
        return new string(EmptyCell, 9);
    }

    public static bool IsValidBoard(string board)
    {
        if (board.Length != 9)
        {
            return false;
        }

        foreach (var ch in board)
        {
            if (ch is not (EmptyCell or PlayerX or PlayerO))
            {
                return false;
            }
        }

        return true;
    }

    public static bool TryApplyMove(string board, int index, char player, out string newBoard)
    {
        newBoard = board;

        if (!IsValidBoard(board))
        {
            return false;
        }

        if (index < 0 || index > 8)
        {
            return false;
        }

        if (player is not (PlayerX or PlayerO))
        {
            return false;
        }

        if (board[index] != EmptyCell)
        {
            return false;
        }

        var cells = board.ToCharArray();
        cells[index] = player;
        newBoard = new string(cells);
        return true;
    }

    public static GameOutcome EvaluateOutcome(string board)
    {
        foreach (var line in WinLines)
        {
            var a = board[line[0]];
            var b = board[line[1]];
            var c = board[line[2]];

            if (a != EmptyCell && a == b && b == c)
            {
                return a == PlayerX ? GameOutcome.XWins : GameOutcome.OWins;
            }
        }

        for (var i = 0; i < 9; i++)
        {
            if (board[i] == EmptyCell)
            {
                return GameOutcome.InProgress;
            }
        }

        return GameOutcome.Draw;
    }

    public static int[]? GetWinningLine(string board)
    {
        foreach (var line in WinLines)
        {
            var a = board[line[0]];
            var b = board[line[1]];
            var c = board[line[2]];

            if (a != EmptyCell && a == b && b == c)
            {
                return new[] { line[0], line[1], line[2] };
            }
        }

        return null;
    }

    public static char Opponent(char player)
    {
        return player == PlayerX ? PlayerO : PlayerX;
    }
}
