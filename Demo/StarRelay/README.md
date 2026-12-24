# Star Relay · Workshop demo

[Watch or download the MP4](https://raw.githubusercontent.com/trungdangtapcode/2d-engine/main/Demo/StarRelay/StarRelay-Workshop.mp4) · [Download Material.zip](https://raw.githubusercontent.com/trungdangtapcode/2d-engine/main/Demo/StarRelay/Material.zip) · [Browse the 17 PNGs and two scripts](Material/)

[![Crown Array in the Workshop scene editor](preview.jpg)](https://raw.githubusercontent.com/trungdangtapcode/2d-engine/main/Demo/StarRelay/StarRelay-Workshop.mp4)

**4:29 · 1440 × 960 · H.264 · Vietnamese captions · Silent**

The recording uses an automated driver to operate the real WinForms controls on a Windows desktop. The orange outline marks the active control. The clock shows elapsed time, with compilation waits sped up. The recording briefly tests each level and launches the exported player.

## Follow along

1. [Start Workshop in Visual Studio](../../Workshop/README.md#run-the-editor-in-visual-studio). Choose **File → New Project → Empty**. Pick an unused destination outside the material folder.
2. Extract [Material.zip](Material.zip) or use the checked-in [Material](Material/) folder. In **Assets → Import PNG**, select all the images from [Assets](Material/Assets/). Leave their filenames unchanged.
3. Choose **Create → Import Script** twice. Import [Squadron.cs](Material/Scripts/Squadron.cs) and [FlightDeck.cs](Material/Scripts/FlightDeck.cs). Attach Squadron to the **Pilot** in each level. Attach FlightDeck to the **menu scene root**. In its **Properties**, choose Route 1 for Button and enter 20 for Hover offset X.
4. Follow the [scene layout and input guide](../../Samples/StarRelay/README.md#build-from-empty-in-workshop-t29). Give Route 1 the ID `route-1` and use `invaders` for the drone group. Keep each route's **SceneButton** attached to its entity. FlightDeck controls the hover offset, while SceneButton handles navigation.
5. Use **Play Scene** to try each level, then **Build**. Run `Build/MyGame.exe` on Windows x64 with the .NET 10 runtime installed. Keep the entire Build folder together.

| Video time | Step |
| --- | --- |
| 00:00 | Create an Empty project |
| 00:04 | Import the artwork and both scripts |
| 00:10 | Bind keyboard actions |
| 00:26 | Register the three levels |
| 00:35 | Build Flight Deck and connect its buttons |
| 00:58 | Low Orbit · 12 drones |
| 01:40 | The Rift · 18 drones |
| 02:40 | Crown Array · 26 drones |
| 03:48 | Export the Windows build |
| 03:57 | Launch the standalone player and try all three routes |

The times refer to the video timeline. The MP4 includes chapter markers. If the browser downloads the video, open it locally and use the chapter list.

## Inputs and controls

The material contains only the images and gameplay scripts used in the recording. Workshop generates the manifest, scene files, entry point and project reference. To inspect a finished game, open the separate [Star Relay sample](../../Samples/StarRelay/).

Use **1**, **2** or **3** to select a route, **A/D** to move, **Space** to fire, **R** to retry and **M** to return to the menu.

The original recording and input archive can be checked against [SHA256SUMS](SHA256SUMS).
