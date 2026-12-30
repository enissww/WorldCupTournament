# ⚽ World Cup Tournament Simulator (C#)

A console-based football tournament simulation built with **C# and Object-Oriented Programming (OOP)**. The application simulates a full 32-team World Cup format—from random group draws and group stage standings to knockout rounds with penalty shootouts and detailed player statistics.

## ✨ Key Features
* **Group Stage Management:** Random group draw (8 groups of 4 teams) using the Fisher-Yates shuffle algorithm and automatic standings calculation (Points, Goal Difference, W/D/L).
* **Realistic Match Engine:** Simulates match outcomes based on team strength ratings and calculates individual goal-scoring probabilities by player position (`ATT`, `MID`, `DEF`, `GK`).
* **Live Match Events:** Generates minute-by-minute goal scorers, assists, yellow cards, and red cards.
* **Knockout Stage & Penalties:** Full elimination bracket (Round of 16, Quarter-finals, Semi-finals, Final) with simulated penalty shootouts on draws.
* **Player & Team Analytics:** Search teams, inspect squad rosters, track individual player stats, and view the tournament Top Scorers leaderboard.

## 🛠️ Technologies & Concepts Used
* **Language:** C# (.NET)
* **Architecture:** Modular OOP design (`Tournament`, `GroupManager`, `KnockoutManager`, `MatchManager`, `Team`, `Player`, `Match`, `GoalEvent`)
* **Algorithms & Data Structures:** Multi-dimensional arrays, Fisher-Yates shuffle, custom sorting, LINQ (`OrderBy`), and probability simulation.

## 🚀 How to Run
1. Clone the repository:
   ```bash
   git clone https://github.com
   ```
2. Open `WorldCupTournament.sln` in **Visual Studio**.
3. Press `F5` or click **Start** to run the console application.
