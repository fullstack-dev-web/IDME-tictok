# Tic-Tac-Toe

A web-based Tic-Tac-Toe game built with ASP.NET Core MVC. Play against a friend locally, or go head-to-head against a computer that literally cannot lose.

## What it does

- **Two Player mode** — pass the keyboard back and forth. X always goes first.
- **Versus Computer mode** — you play as X, the computer plays as O. It uses the Minimax algorithm, so it will never make a mistake. Best you can hope for is a draw.

The board is a standard 3x3 grid. First to get three in a row (horizontal, vertical, or diagonal) wins. If all nine cells fill up with no winner, it's a draw. You can start a new game or reset at any time.

## Tech stack

- .NET 10 / ASP.NET Core MVC
- Session-based game state (stored server-side, expires after 45 minutes of inactivity)
- Razor views for the UI

## Running it locally

Make sure you have the [.NET 10 SDK](https://dotnet.microsoft.com/download) installed, then:

```bash
cd TicTacToe.Web
dotnet run
```

Open your browser and go to `http://localhost:5000` (or whatever port the console shows). You'll land on the game lobby where you pick a mode and start playing.

## Project structure

```
TicTacToe.Web/
├── Ai/                  # Minimax computer player
├── Controllers/         # GameController (play, move, reset) + HomeController
├── Domain/              # Game rules, state, outcomes, and game modes
├── Models/              # View models for rendering the board
├── Services/            # Game service — sits between the controller and domain logic
└── Views/               # Razor pages for the lobby and game board
```

## How the AI works

The computer player (`UnbeatableComputerPlayer`) runs a full Minimax search over every possible game state before each move. It scores positions as a win (+10), loss (-10), or draw (0), then picks the move with the best outcome. There's no depth limit — the search tree is small enough for 3x3 Tic-Tac-Toe that it just solves it completely every time.

In practice: if you play perfectly, you'll draw. If you slip up, you'll lose.
