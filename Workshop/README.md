# Workshop · first session

All four developers start from `feat/workshop-starter`. This branch includes Ball Lab.
Each person needs their own clone and feature branch. Keep the shared branch as a working baseline.

## Open the same editor

1. Use Windows x64, Visual Studio Community 2026 with **.NET desktop development**, and the .NET SDK specified in [global.json](../global.json).
2. Clone https://github.com/trungdangtapcode/2d-engine.git in Visual Studio. In **Git → Manage Branches**, expand **Remotes → origin**, find **feat/workshop-starter**, right-click and check it out. If it is missing, use **Git → Fetch**. Verify you see the Workshop folder and Samples/BallLab.
3. Double-click **Check-Workshop.cmd** in the repository root. The first run restores packages. Expect a successful solution build followed by four checks and a final PASS. This tests the session, projection and CLI without showing a form. The check builds and executes the bundled sample in a temporary folder.
4. Open **2D-Engine.sln**, press Ctrl+Alt+L and right-click **Workshop → Set as Startup Project**. Press Ctrl+Shift+B to compile. Press **F5** to open the editor. The alternative **Run-Workshop.cmd** builds and opens the same editor without attaching a debugger.
5. Click **Open...** and choose the **Samples/BallLab** folder. Select **Bouncing Ball** in Hierarchy. Expect five entities, X 480, Y 150, width and height 56, radius 28 and a highlighted outline. The starter shows bounds only. The native preview belongs to T03.
6. Click **Validate**, select **tools/Engine2D.Cli/Engine2D.Cli.csproj** and check both paths before accepting. Validation runs code, so use trusted workspaces. Wait for the last Output line to say **Validated Engine2D project, scenes, assets, and script bindings.**
7. Stop debugging with Shift+F5. Use **Git → New Branch** and select **feat/workshop-starter** as the base. Use your row below. Keep each change on your own branch.

## First independent change

These exercises can run separately. The initial shell already wires Open, selection and Validate.
Implement one row, build again, run the listed experiment, then rerun **Check-Workshop.cmd**.
A green baseline alone cannot confirm new button behavior.

| Owner | Branch and files | First change | How to verify |
|---|---|---|---|
| [TV1 · #2](https://github.com/trungdangtapcode/2d-engine/issues/2) | `feat/tv1-session` · EditorSession.cs, ../checks/Workshop.Checks/Program.cs | Add Dirty, Move(Vector2) and Save(). Test using an isolated copy. | Move the ball from 480 to 500, check Dirty, save and reload the copy. Keep the original at 480. |
| [TV2 · #3](https://github.com/trungdangtapcode/2d-engine/issues/3) | `feat/tv2-inspector` · MainForm.cs and Designer | Show the Radius label and field together only for a circular collider. Check resize and keyboard order. | Select Bouncing Ball, Floor, then Bouncing Ball. Expect 28, hidden, 28. |
| [TV3 · #4](https://github.com/trungdangtapcode/2d-engine/issues/4) | `feat/tv3-zoom` · MainForm.View.cs and Preview.cs | Attach the existing zoom buttons, clamp zoom and pass it to Fit. | Press + then −. The outline grows then returns to its original size. X and Y stay unchanged. |
| [TV4 · #5](https://github.com/trungdangtapcode/2d-engine/issues/5) | `feat/tv4-validation` · MainForm.Play.cs and PlayService.cs | Show result, elapsed time and folder in Output. Keep CLI errors visible. | Validate a good copy, remove its image after opening, validate again, restore and retry. Expect PASS, FAIL with path, PASS. |

## How the files cooperate

- MainForm.cs creates one EditorSession after a successful Open. All partial MainForm files share the same `doc`. Only TV2 edits the Designer and the constructor. Do not duplicate event subscriptions.
- MainForm.View.cs draws static bounds. Use the same camera math for picking and rendering. TV3 replaces this helper with GraphicsViewport later.
- MainForm.Play.cs calls PlayService with the current folder. The service launches the CLI asynchronously. The current project is read-only. After T05 introduces editing, coordinate saving before validation and play.
- Save, editing, undo, build, play and stop remain disabled until implemented. Do not treat these exercises as completion of the corresponding issues.

## Troubleshooting

- Missing Workshop or Ball Lab usually means the wrong branch. Check the current branch and open the solution at the repository root.
- If a console starts on F5, select Workshop as the startup project again. F7 opens code and Shift+F7 opens the Designer. Expand MainForm.cs or search by file name with Ctrl+T.
- If build fails, open **View → Output → Build**, copy the first error and include your branch and changed files when asking for help.
- Close the app before rebuilding. If packages fail to restore, verify the SDK and access to NuGet.
- Send your branch, commit, check result and one observed before/after result to the group. Keep #2–#5 open until all acceptance criteria have been verified.
