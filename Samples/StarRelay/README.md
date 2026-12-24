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
**Apply** and save the scene. Copy an enemy, move it and save. Every level
owns its camera and ship. Buttons test the pointer in their local coordinates.
All PNGs are original artwork for this sample.

## Build from Empty in Workshop (T29)

1. Choose **File → New Project → Empty**. Keep the default 960 × 540 window. Use **Assets → Import PNG** and select all the PNGs under this sample's Assets folder. Import them at the root. Close the browser.
2. Choose **Create → Import Script** and select [Squadron.cs](Scripts/Squadron.cs). This copies the gameplay code into your new project. Only import trusted C#.
3. Open **Project → Project Settings → Input**. For each row below, click **Add**, enter the action name, click **Rename**, then **Add binding** and press the key. Apply after assigning the controls.

| Actions in order | Keys in order |
| --- | --- |
| `left`, `right`, `fire`, `restart`, `menu` | A, D, Space, R, M |
| `up`, `down`, `confirm` | W, S, Enter |
| `first`, `second`, `third` | 1, 2, 3 |

4. Open **Project → Manage Scenes**. Rename Main to Flight Deck and keep its ID `main`. Create three scenes with IDs `orbit`, `rift`, `crown` and names Low Orbit, The Rift, Crown Array. Select Flight Deck and close the manager. The startup scene stays `main`.
5. For each sprite below, **Add** an entity. Enter the name, position and size in Pose, choose a layer in Sprite and **Apply**. Then use **Assets → Use selected** to assign the image. The coordinates describe sprite centers. Generated IDs work.

| Scene | Sprite | Center X, Y | Size | Layer |
| --- | --- | --- | --- | ---: |
| Flight Deck | Menu.png | 480, 270 | 960 × 540 | -5 |
| Flight Deck | Selection.png | 268, 250 | 384 × 56 | 0 |
| Each level | Level1.png, Level2.png or Level3.png | 480, 270 | 960 × 540 | -5 |
| Each level | Pilot.png | 480, 460 | 54 × 36 | 2 |
| Each level | Drone1.png, Drone2.png or Drone3.png | See rows below | 44 × 30 | 1 |
| Each level | Three hull icons using Pilot.png | 836, 28 · 868, 28 · 900, 28 | 27 × 18 | 5 |
| Each level | Clear.png (Victory.png in Crown Array) and Loss.png | 480, 270 | 960 × 540 | 10 |

6. In Flight Deck, choose **Create → Scene Button** three times. Choose Route1.png, Route2.png and Route3.png, their corresponding destinations, shortcuts first/second/third and order 0/1/2. Set each size to 384 × 56 and position them at X 268, Y 250/314/378. In **Properties**, set Selection marker to the Selection sprite. Save.
7. In each level, uncheck **Enabled** for both result screens and Apply. Select the first enemy and click **Groups** above Hierarchy. Enter `invaders` under **Groups / tags**, then Apply. **Copy** that enemy to create the rest. Move each copy before adding the next. The group survives duplication and image changes.
8. Select the ship. Choose **Squadron → Add Script → Properties**. Set Drone group to `invaders`. Check Override for **Include legacy drone sprites** and leave Enabled unchecked. This makes group membership the only rule. The original sample also recognizes its three configured enemy textures for compatibility. Assign the three hull icons, loss and clear indicators by name. Set MenuScene to Flight Deck and use the values below. Apply and save.

| Level | NextScene | Speed | FireInterval | ShotSpeed | Rows of enemies, top to bottom |
| --- | --- | ---: | ---: | ---: | --- |
| Low Orbit | The Rift | 54 | 1.55 | 172 | 5, 7 |
| The Rift | Crown Array | 77 | 1.1 | 210 | 3, 7, 6, 2 |
| Crown Array | Flight Deck | 94 | 0.84 | 242 | 5, 6, 7, 5, 3 |

9. Press **F6** for the open level, **F5** for the menu, then **Build** to publish. Enter after each win advances to NextScene. Use **Rename** beside the Inspector ID to test a new ID on a hull icon. Its Pilot reference should follow. Undo restores the former ID.

The exported game uses the existing gameplay script. The editor writes the scene and project files. Changes to game rules beyond the exported properties still require C#.

## Verify without opening a window

Run from this game folder with the .NET 10 SDK on Windows x64.

```powershell
dotnet run -c Release -- --verify-gameplay
```

The check feeds keyboard and pointer snapshots into real game sessions.
It checks the sector shortcuts, menu controls, loss, retry, restart,
and a complete sweep-and-fire playthrough. GPU presentation and native
window input require a separate interactive check.
