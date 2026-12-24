# Relic Rooms

Relic Rooms is a small top-down game built on the generic Engine2D workspace. It uses the same entities, Box2D bodies, scripts, renderer and native runtime as Bridge Run, with a different authored scene and game-specific C# behavior.

## Game

Default controls are WASD or the arrow keys to move and R to restart. These controls come from the project input actions and can be rebound in Project Settings without editing C#. Navigate around the stone walls, collect all three relics and reach the exit.

## What this project demonstrates

- Free movement on both world axes with a zero-gravity Box2D world.
- Dynamic player physics and static box colliders for the maze walls.
- Trigger colliders for collectibles and the exit.
- An active camera entity with a follow target.
- C# scripts attached by stable type IDs in scene JSON. The scripts own movement, pickup, and win rules.
- The same generic project format used by a different game genre.

## Files

- `project.engine2d.json` selects the startup scene and runtime settings.
- `Scenes/Main.scene.json` contains the maze, player, camera, relics and exit.
- `Scripts/RelicRooms.cs` defines the player, pickups and exit. The runtime finds each script by its GameScript ID.
- `Assets/Textures/player.png` is the project-owned player sprite.

## Run the game

Open this folder in Workshop and click **Play Project**, or open
`MyGame.csproj` in Visual Studio Community and press **F5**.

To replay the level without opening a window, run this command from this folder.

```powershell
dotnet run -c Release -- --verify-gameplay
```

The replay checks movement, pickups, the win condition and a restart.
