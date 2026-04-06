using TicTacToe.Web.Domain;

namespace TicTacToe.Web.Services;

public interface ITicTacToeGameService
{
    void StartNewGame(GameMode mode);
    bool TryHumanMove(int cellIndex);
    void EnsureComputerHasMovedIfNeeded();
    GameState? GetCurrentState();
    void Reset();
}
