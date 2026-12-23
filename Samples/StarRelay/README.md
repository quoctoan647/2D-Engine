# Star Relay

Protect the relay by clearing three descending drone fleets. Each sector starts
with three hull points. Dodge red bolts and shoot down every drone before
the front row reaches your ship. A hit grants a short shield while the ship flashes.

## Run from Visual Studio Community

1. Open `2D-Engine.sln`, set **Workshop** as the startup project, and press **F5**.
2. In Workshop click **Open** and select the folder containing this README.
3. Click **Play Project**. If prompted, select `tools/Engine2D.Cli/Engine2D.Cli.csproj`
   in the same repository. Check both paths and confirm. The player opens on the flight deck.
4. Select a route with W/S or the arrow keys and press Enter. You can also
   click a route or press 1, 2 or 3 to start it immediately.
5. Use A/D or Left/Right to move. Hold Space or the left mouse button to fire.
   Press R to retry, M to return to the deck, or Esc to exit.
6. After a win press Enter for the next sector. After a defeat press Enter
   to retry. After sector 3, Enter returns to the flight deck.

The flight deck uses one built-in **SceneButton** on each route. In Workshop,
select a route and edit **Target scene**, **Input action** and **Navigation order**
in the script property panel. The route's entity sprite is its hit area. The
selection marker follows keyboard focus, while pointer hover and click use the
same route objects. Use **Create → Scene Button** to add another route.

For standalone development open `MyGame.csproj` directly in
Visual Studio and press F5. It references Engine2D.Runtime in this repository.

## Scene files

| ID | File in Scenes | Fleet | Route after a win |
| --- | --- | ---: | --- |
| menu | Menu.scene.json | — | Pick a sector |
| level1 | Level1.scene.json | 12 | The Rift |
| level2 | Level2.scene.json | 18 | Crown Array |
| level3 | Level3.scene.json | 26 | Flight Deck |

The manifest sets `startupScene` to `menu`. To launch a single level in
Visual Studio, open the game project's **Debug** launch profile and enter
`--scene level2` in **Command line arguments**. Remove the argument to
restore normal startup. The argument leaves the manifest unchanged.
In Workshop select **The Rift (level2)** in the Scene list. **Play Scene**
(F6) opens The Rift directly. **Play Project** (F5) opens the flight deck.
Selecting a route in the running game leaves the editor document unchanged.

In each level, select **Pilot → Properties** to change Speed (fleet speed),
FireInterval (seconds between enemy shots), ShotSpeed or NextScene. Click
**Apply** and save the scene. Each enemy has an ID starting
with `drone-`. Change its position to reshape a formation. Every level
owns its camera and ship. Buttons test the pointer in their local coordinates.
All PNGs are original artwork for this sample.

## Verify without opening a window

Run from this game folder with the .NET 10 SDK on Windows x64.

```powershell
dotnet run -c Release -- --verify-gameplay
```

The check feeds keyboard and pointer snapshots into real game sessions.
It checks the sector shortcuts, menu controls, loss, retry, restart,
and a complete sweep-and-fire playthrough. GPU presentation and native
window input require a separate interactive check.
