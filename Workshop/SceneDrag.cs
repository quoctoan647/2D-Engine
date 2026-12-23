using System.Numerics;
using Engine2D.Core;

namespace Workshop;

// A drag edits one object in place. History only sees its start and final positions.
internal sealed class SceneDrag(EditorSession session, Entity2D item, Vector2 press)
{
    private readonly EditorSession.Pose original = EditorSession.Pose.Read(item);
    private readonly Vector2 start = session.Center(item);
    private bool ended;

    public bool Move(Vector2 pointer)
    {
        if (ended || session.Selected != item) return false;
        // Use total displacement to retain the grab offset without accumulating rounding errors.
        var position = start + (pointer - press);
        if (position == session.Center(item)) return false;
        if (position == start) original.Restore(item);
        else session.SetCenter(item, position);
        return true;
    }

    public void End(bool commit)
    {
        if (ended) return;
        ended = true;
        if (commit && session.Selected == item)
            session.FinishEdit(item, original);
        else
            original.Restore(item);
    }
}
