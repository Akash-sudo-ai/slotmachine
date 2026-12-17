# Unity Slot Machine Game

## Game Overview

A simple interactive slot machine game developed using Unity. The game features three spinning reels, randomized symbol selection, smooth reel animations, and result detection.

The player can pull the lever to start a spin. If all three reels display the same symbol, the player wins a Jackpot. Otherwise, the result displays Bad Luck.

## Features

- Three independently spinning reels.
- Interactive lever with animation and sound effects.
- Randomized reel outcomes using RNG.
- Smooth spinning and stopping animations.
- Jackpot detection when all three symbols match.
- Win and lose result displays with audio.
- Retry functionality.
- WebGL build for browser-based gameplay.
- 
## How to Play

1. Open the game.
2. Click the lever to start spinning.
3. Wait for all three reels to stop.
4. Match all three symbols to win the Jackpot.
5. Use the Retry button to play again.

## Running the WebGL Build

1. Open the `Build/WebGL` folder.
2. Run the build using a local web server or access the hosted WebGL version.
3. The game can be played in a supported web browser.

## Project Structure

- `Assets/Scripts/` – Gameplay scripts and controllers.
- `Assets/Animations/` – Animation assets.
- `Assets/UI/` – User interface elements.
- `Assets/Sounds/` – Audio assets.
- `Build/WebGL/` – WebGL game build.

## Screenshots

![Gameplay](ss1.png)
![Gameplay retry](ss2.png)

## Development Approach

The project was developed using object-oriented programming principles, with separate scripts responsible for reel movement, slot machine logic, and lever interaction.

Each reel handles its own spinning and stopping behaviour. The main slot machine controller manages the overall spin sequence and evaluates the final results.

The project focuses on modularity, readable code, randomized outcomes, and a responsive gameplay experience.

## Technologies Used

- Unity
- C#
- TextMeshPro
- WebGL

## Developer

Developed by Akash.
