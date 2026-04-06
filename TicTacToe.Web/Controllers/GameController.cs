using Microsoft.AspNetCore.Mvc;
using TicTacToe.Web.Domain;
using TicTacToe.Web.Models.Game;
using TicTacToe.Web.Services;

namespace TicTacToe.Web.Controllers;

public sealed class GameController : Controller
{
    private readonly ITicTacToeGameService _gameService;

    public GameController(ITicTacToeGameService gameService)
    {
        _gameService = gameService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult New(int mode)
    {
        if (!Enum.IsDefined(typeof(GameMode), mode))
        {
            TempData["Message"] = "Please choose a valid game mode.";
            return RedirectToAction(nameof(Index));
        }

        _gameService.StartNewGame((GameMode)mode);
        return RedirectToAction(nameof(Play));
    }

    [HttpGet]
    public IActionResult Play()
    {
        var state = _gameService.GetCurrentState();
        if (state is null)
        {
            TempData["Message"] = "Start a new game to play.";
            return RedirectToAction(nameof(Index));
        }

        _gameService.EnsureComputerHasMovedIfNeeded();

        state = _gameService.GetCurrentState();
        if (state is null)
        {
            return RedirectToAction(nameof(Index));
        }

        var viewModel = GamePlayViewModelFactory.FromState(state);
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Move(int cellIndex)
    {
        var state = _gameService.GetCurrentState();
        if (state is null)
        {
            TempData["Message"] = "No active game.";
            return RedirectToAction(nameof(Index));
        }

        if (cellIndex < 0 || cellIndex > 8)
        {
            TempData["Message"] = "The selected cell is out of range.";
            return RedirectToAction(nameof(Play));
        }

        var ok = _gameService.TryHumanMove(cellIndex);
        if (!ok)
        {
            TempData["Message"] = "That move is not allowed.";
        }

        return RedirectToAction(nameof(Play));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Reset()
    {
        _gameService.Reset();
        TempData["Message"] = "Game cleared. You can start a new match.";
        return RedirectToAction(nameof(Index));
    }
}
