using Engine2D.Core;
using Engine2D.Runtime;

namespace Workshop;

// TV1 owns the shared scene. Add edit tracking and save here.
public sealed class EditorSession
{
    public Engine2DWorkspace Workspace { get; }
    public Scene2D Scene { get; }
    public string? SelectedId { get; set; }
    public Entity2D? Selected => Scene.Entities.FirstOrDefault(entity => entity.Id == SelectedId);

    public EditorSession(string folder)
    {
        Workspace = Engine2DWorkspace.Load(folder);
        Scene = Scene2D.Load(Workspace.StartupScenePath);
    }
}
