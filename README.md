# Snowball Game

Snowball Game is a two-player C# console game developed as a team project for the CME1251 course. Two teams take turns throwing snowballs by entering an angle and velocity. The aim is to eliminate both snowmen of the opposing team.

## Features

- Blue and red teams with one thrower and two snowmen each
- A 40 x 120 game area divided into blue, neutral, and red zones
- Random team and wall placement every three rounds
- Two random vertical walls in the neutral zone
- Random wind between `-2.00` and `2.00` for each round
- Angle and velocity based snowball movement
- Friendly-fire collisions
- One-turn rest after a thrower is hit

## Team Members

- Melih Küçük
- Mustafa Koçaş
- Muhammed Mustafa Ayyıldız

## Game Rules

- Throw velocity must be between `5.00` and `25.00`.
- Throw angle must be between `-85.00` and `85.00` degrees.
- Blue snowmen are represented by `A` and `B`.
- Red snowmen are represented by `C` and `D`.
- The first team to lose both snowmen loses the game.

## Requirements

- .NET 8.0 SDK or a newer compatible SDK
- A console window that supports at least 120 columns and 44 rows

## Run

Open a terminal in the project folder and run:

```bash
dotnet run
```

Enter the requested angle and velocity values when it is your team's turn.

## Project Structure

```text
CME1251-Snowball-Game/
|-- Program.cs
|-- CME1251.SnowballGame.csproj
|-- README.md
|-- .gitattributes
`-- .gitignore
```
