# Dooze Off

A local multiplayer party game for up to four players, made in Unity as Game Project 1 by Made by Futuregames Students in Team 09.

Players join from a shared lobby with their gamepads, then compete through a rotation of short minigames. Each minigame starts with a quick tutorial, points carry over between rounds, and the first player to reach the winning score takes the match.

## Minigames

| Minigame | What you do |
| --- | --- |
| Auto Run | Dodge obstacles while the pace keeps climbing |
| Hole in the Wall | Get into position to fit through the gap before the wall arrives |
| Paddle | Race a boat through the checkpoints to the finish |
| Confirm / Deny | Sort a stream of items as fast as you can; everyone gets the same order |

## Features

- 1 to 4 players on gamepads, with drop-in joining from the lobby
- Split screen that adapts to the number of players
- Shared scoring across minigames, with a scoreboard and results screen
- A tutorial screen before every minigame
- Randomised minigame order

## How to play

You need one gamepad per player.

1. Start the game and press the join button on your gamepad in the lobby.
2. Pick your colour and ready up.
3. Play through the minigames. Placement in each one earns points.
4. The first player to reach the winning score wins.

## Download

non compiled builds are on the [Releases](https://github.com/DevAStenstrom/GP1_DoozeOff_Team09/releases) page.

If a release is split into parts (`.zip.001`, `.zip.002`), download all of them into the same folder and join them before unzipping. In Command Prompt:

```
cd "PATH_TO_ZIP_FILES"

copy /b PART1_FG26_GP1_Team09.zip + PART2_FG26_GP1_Team09.zip FG26_GP1_Team09.zip
```

## Built with

- Unity (Universal Render Pipeline)
- C#
- Unity Input System
- DOTween

## Project structure

```
FG26_GP1_Team09/Assets/
├── Scripts/
│   ├── Lobby/               Joining, colour selection, main menu
│   ├── Scoring/             Player data, score manager, scoreboard
│   ├── Tutorial/            Tutorial screens shown before each minigame
│   ├── AutoRunGameScripts/  Auto Run
│   ├── HoleInTheWall/       Hole in the Wall
│   ├── Paddel Game/         Paddle
│   ├── ConfirmDeny/         Confirm / Deny
│   ├── Audio/               Audio manager and UI sounds
│   └── Timer/               Round timer and start countdown
├── Resources/               Sound effects, wall layouts, tutorial data
└── Videos/                  Tutorial clips
```