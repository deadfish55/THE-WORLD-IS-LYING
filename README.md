# THE WORLD IS LYING

A Unity/C# psychological horror survival game set in Havenwood.

## Project status
This repository contains the **Stage 1 playable foundation**, not the complete game. It establishes a first-person exploration scene, a procedural greybox town, flashlight and sprint controls, a 60-second reality-shift director, and an initial anomaly event. The full entity roster, multiplayer networking, progression, journal, authored districts, audio, and polished art remain future development work.

## Requirements
- Unity 2022.3 LTS (2022.3.62f1)
- Windows, Linux, or macOS editor
- Input is read through Unity's legacy Input Manager for broad compatibility.

## Open the project
1. Clone this repository.
2. Open the `TWIL_Unity` folder in Unity Hub.
3. Let Unity import packages and compile scripts.
4. Open `Assets/Scenes/Havenwood.unity` if it exists, or create an empty scene and add the `ProjectBootstrap` component to an empty GameObject.
5. Press Play.

## Controls
- WASD: move
- Mouse: look
- Shift: sprint
- F: toggle flashlight
- Escape: release cursor

## Build
The GitHub Actions workflow builds a Windows x86-64 player using GameCI. Configure the repository secrets required by GameCI's Unity licensing instructions before expecting a successful build. A successful run uploads a zipped Windows build as an Actions artifact.

## Horror direction
Havenwood should feel familiar before it feels hostile. Reality shifts are deliberately unsettling: the town changes around the player, ordinary spaces become subtly incorrect, and the player is never given complete certainty about what they saw.
