using System.Text.Json;
using TicTacToe.Web.Ai;
using TicTacToe.Web.Domain;

namespace TicTacToe.Web.Services;

public sealed class TicTacToeGameService : ITicTacToeGameService
{
    private const string SessionKey = "TicTacToe.GameState";

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly UnbeatableComputerPlayer _computer;

    public TicTacToeGameService(IHttpContextAccessor httpContextAccessor, UnbeatableComputerPlayer computer)
    {
        _httpContextAccessor = httpContextAccessor;
        _computer = computer;
    }

    public void StartNewGame(GameMode mode)
    {
        var state = new GameState
        {
            Board = TicTacToeRules.CreateEmptyBoard(),
            CurrentPlayer = TicTacToeRules.PlayerX,
            Mode = mode,
            Outcome = GameOutcome.InProgress
        };

        SaveState(state);
    }

    public bool TryHumanMove(int cellIndex)
    {
        var state = LoadState();
        if (state is null || state.IsFinished)
        {
            return false;
        }

        if (state.Mode == GameMode.VersusComputer && state.CurrentPlayer != TicTacToeRules.PlayerX)
        {
            return false;
        }

        if (!TicTacToeRules.TryApplyMove(state.Board, cellIndex, state.CurrentPlayer, out var updatedBoard))
        {
            return false;
        }

        state.Board = updatedBoard;
        state.Outcome = TicTacToeRules.EvaluateOutcome(state.Board);
        state.LastMoveIndices = new List<int> { cellIndex };
        state.MoveCount++;

        if (state.Outcome != GameOutcome.InProgress)
        {
            SaveState(state);
            return true;
        }

        state.CurrentPlayer = TicTacToeRules.Opponent(state.CurrentPlayer);

        if (state.Mode == GameMode.VersusComputer && state.CurrentPlayer == TicTacToeRules.PlayerO)
        {
            ApplyComputerMove(state);
        }

        SaveState(state);
        return true;
    }

    public void EnsureComputerHasMovedIfNeeded()
    {
        var state = LoadState();
        if (state is null || state.IsFinished)
        {
            return;
        }

        if (state.Mode != GameMode.VersusComputer)
        {
            return;
        }

        if (state.CurrentPlayer != TicTacToeRules.PlayerO)
        {
            return;
        }

        ApplyComputerMove(state);
        SaveState(state);
    }

    public GameState? GetCurrentState()
    {
        return LoadState();
    }

    public void Reset()
    {
        var session = GetSession();
        session.Remove(SessionKey);
    }

    private void ApplyComputerMove(GameState state)
    {
        var moveIndex = _computer.ChooseMove(state.Board);
        if (!TicTacToeRules.TryApplyMove(state.Board, moveIndex, TicTacToeRules.PlayerO, out var afterComputer))
        {
            throw new InvalidOperationException("Computer selected an illegal move.");
        }

        state.Board = afterComputer;
        state.Outcome = TicTacToeRules.EvaluateOutcome(state.Board);
        state.LastMoveIndices.Add(moveIndex);
        state.MoveCount++;

        if (state.Outcome == GameOutcome.InProgress)
        {
            state.CurrentPlayer = TicTacToeRules.PlayerX;
        }
    }

    private ISession GetSession()
    {
        var context = _httpContextAccessor.HttpContext
                      ?? throw new InvalidOperationException("No active HTTP context.");

        return context.Session;
    }

    private GameState? LoadState()
    {
        var session = GetSession();
        var json = session.GetString(SessionKey);
        if (string.IsNullOrEmpty(json))
        {
            return null;
        }

        return JsonSerializer.Deserialize<GameState>(json, SerializerOptions);
    }

    private void SaveState(GameState state)
    {
        var json = JsonSerializer.Serialize(state, SerializerOptions);
        GetSession().SetString(SessionKey, json);
    }
}
