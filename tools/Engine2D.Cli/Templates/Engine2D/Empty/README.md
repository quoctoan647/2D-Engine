# New Game

Open `MyGame.csproj` in Visual Studio Community. `project.engine2d.json`
selects `Scenes/Main.scene.json`. The scene contains a camera entity.

Add entities to that scene, place their PNG textures under `Assets/`, and
put game rules in C# files under `Scripts/`. Use **Create Script** in Workshop,
attach the script to a scene or entity and save. The runtime discovers
classes with a `[GameScript]` ID in the game assembly.
