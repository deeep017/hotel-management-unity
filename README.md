# Kitchen Game | Recipes and delivery

A kitchen game project with timed recipe orders, ingredient matching and delivery feedback. The source folder identifies it as a tutorial project associated with Reyansh (YT).

**Unity 2022.3.11f1** · **C#** · **Game development prototype**

## Gameplay

No gameplay recording was available in the supplied captures.

The recordings were captured in the Unity Editor.

## Code highlights

- **[Recipe queue](Assets/_Assets/Scripts/DeliveryManager.cs)** — Spawns waiting recipes on a timer while the game is active, with a cap on the number of pending orders.
- **[Order validation](Assets/_Assets/Scripts/DeliveryManager.cs)** — Compares the ingredients on a plate against waiting recipes and raises success or failure events.
- **[Game flow](Assets/_Assets/Scripts/KitchenGameManager.cs)** — Coordinates game states used by the kitchen and delivery systems.

These links point to the actual implementation, making it easy to explore the mechanics in context.

## Open in Unity

1. Install Unity Hub, Unity **2022.3.11f1**, and [Git LFS](https://git-lfs.com/).
2. Run `git lfs install`, then clone this repository.
3. Add the cloned directory in Unity Hub and allow Unity to import its assets.
4. Open `Assets/Scenes/GameMenuScene.unity` and press Play.

## Repository layout

- `Assets/` — C# scripts, scenes, prefabs and game assets
- `Packages/` — Unity package configuration
- `ProjectSettings/` — Unity project and build settings

## Status and credits

The project is shared as a learning and portfolio prototype; behaviour and full rule coverage have not been independently verified in Unity.
> **Attribution:** The original project folder references Reyansh (YT), and the project includes Code Monkey utilities. Verify the tutorial, asset licenses and individual contributions before presenting the work as original.

