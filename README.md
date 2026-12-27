# Skyscraper Game (Tower Of Blocks)

▶️ **[Play the WebGL demo](https://ahsan-rana007.github.io/Skyscraper-Game/)**

A tower-stacking arcade game built in Unity. A block swings back and forth above your tower — tap to drop it, line it up as precisely as you can, and build the tallest skyscraper possible.

## Gameplay / Features

- Moving-block stacking gameplay with a cube spawner and precise drop timing
- Camera that follows the tower as it grows taller
- Score tracking with a dedicated score display
- Main menu with mode selection, settings and a loading panel
- Sound manager for effects and background audio
- Unity Ads (banner and interstitial) plus Facebook SDK integration

## Tech Stack

- Unity 2022.3.11f1
- C#
- Unity Ads, AI Navigation, TextMesh Pro, Unity UI (uGUI)
- Facebook SDK

## Project Structure

- `Assets/Scripts/` — game manager, cube spawner/movement, camera follow, UI and ads
- `Assets/Scenes/` — Splash, MainMenu and GamePlay scenes
- `Assets/Prefabs/`, `Assets/Animations/`, `Assets/Stack_Master_UI/` — blocks, animation and UI art
- `Assets/FacebookSDK/` — Facebook SDK and its example scenes
- `Packages/` and `ProjectSettings/` — Unity package and project configuration

## Getting Started

1. Open the project in Unity 2022.3.11f1 (or a compatible 2022.3 LTS version).
2. Open `Assets/Scenes/Splash.unity`, the first scene in the build settings.
3. Press Play, or build for Android/iOS from Build Settings.

## Notes

- Unity Ads and Facebook app IDs in this repository are placeholders — replace them with your own before publishing.
