# Bridge Run

Bridge Run is a side-view platformer built with the same Engine2D manifest, scene, and scripting APIs as the other samples.

## Game

Default controls are A/D or the arrow keys to move, Space to jump and R to restart. These controls come from the project input actions and can be rebound in Project Settings without editing C#. Jump between platforms, collect three amber beacons and reach the green gate.

## What this project demonstrates

- A data-authored scene with ordinary entities and transform components.
- A dynamic player body under the scene's downward Box2D gravity.
- Static bridge segments and trigger colliders for pickups and the exit.
- A camera entity that follows the player.
- C# scripts attached by stable type IDs in scene JSON. The scripts own movement, pickup, and win rules.
- A portable project manifest that chooses its startup scene, window and graphics backend.

## Files

- `project.engine2d.json` selects the startup scene and runtime settings.
- `Scenes/Main.scene.json` contains the bridge, player, camera, pickups and exit.
- `Scripts/BridgeGame.cs` defines the player, pickups and exit. The runtime finds each script by its GameScript ID.
- `Assets/Textures/player.png` is the project-owned player sprite.

## Run the game

Open this folder in Workshop and click **Play Project**, or open
`MyGame.csproj` in Visual Studio Community and press **F5**.

To replay the level without opening a window, run this command from this folder.

```powershell
dotnet run -c Release -- --verify-gameplay
```

The replay checks movement, pickups, the win condition and a restart.
