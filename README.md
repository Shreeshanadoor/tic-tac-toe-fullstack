# Tic Tac Toe Application

## Overview

This project is a full-stack Tic Tac Toe application built using:

* Angular (Frontend)
* ASP.NET Core Web API (Backend)

The application supports:

* Two-player mode
* Play against computer mode
* Move history
* Undo functionality
* Scoreboard tracking
* Win detection
* Draw detection
* Winning cell highlighting

---

# Tech Stack

## Frontend

* Angular
* TypeScript
* HTML/CSS

## Backend

* ASP.NET Core Web API
* C#

## Testing

* xUnit

---

# Features

## Game Features

* 3x3 Tic Tac Toe board
* Two-player mode
* Computer opponent mode
* Automatic turn switching
* Win detection:

  * Row
  * Column
  * Diagonal
* Draw detection
* Winning cell highlight
* Reset game
* Undo move
* Move history tracking
* Scoreboard management

---

# Computer Mode Logic

The computer player (`O`) follows this move priority:

1. Play winning move if available
2. Block opponent winning move
3. Take center cell
4. Take corner cell
5. Take any available cell

---

# Backend State Ownership

The backend is the source of truth for:

* Game state
* Move validation
* Game status
* Scoreboard
* Move history
* Turn management

The frontend only renders backend responses.

---

# Undo Behavior

This implementation follows **Option A** from the assignment clarification.

* Undo is disabled after game completion
* Scoreboard remains final once a game is completed

This ensures scoreboard consistency.

---

# Project Structure

```text
TicTacToeProject/
│
├── TicTacToe.Api
├── tic-tac-toe-ui
├── TicTacToe.Tests
├── TicTacToe.sln
└── README.md
```

---

# Setup Instructions

## Prerequisites

Install:

* .NET SDK 8+
* Node.js
* Angular CLI

Install Angular CLI globally:

npm install -g @angular/cli

---

# Backend Setup

Navigate to backend project:

cd TicTacToe.Api


Run backend:

dotnet run
```

Backend URL:

http://localhost:5260
```

---

# Frontend Setup

Navigate to frontend project:

cd tic-tac-toe-ui


Install dependencies:

npm install


Run Angular application:

ng serve


Frontend URL:

http://localhost:4200


---

# Running Tests

Navigate to solution root:

dotnet test


Covered test scenarios:

* Valid move
* Invalid move
* Turn switching
* Row win
* Column win
* Diagonal win
* Draw detection
* Reset game
* Undo functionality
* Scoreboard update
* Computer move logic
* Move after completion

---

# API Documentation

## Create Game

POST /api/games?mode={mode}


Modes:

* 0 = Two Player
* 1 = Computer Mode

---

## Make Move

POST /api/games/{id}/moves


Request Body:
{
  "row": 0,
  "column": 0
}


---

## Undo Move


POST /api/games/{id}/undo

---

## Reset Game


POST /api/games/{id}/reset

---

## Get Scoreboard

GET /api/scoreboard

---

## Reset Scoreboard

POST /api/scoreboard/reset

---

# Prompt Summary / AI Workflow Notes

AI assistance was used for:

Architecture guidance
UI improvement suggestions
API design discussions
Test case brainstorming
General development support

All generated code was reviewed, integrated, and tested manually.

---

# Assumptions

* Human player is always `X`
* Computer player is always `O`
* Single active game state per created game
* In-memory storage is used (no database)

---

# Known Limitations

* No persistent database storage
* No multiplayer networking
* No authentication/authorization
* Basic AI logic only
* Responsive design is minimal

---

# Author

Shreesha Shetty
