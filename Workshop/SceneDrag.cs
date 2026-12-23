using System.Numerics;
using Engine2D.Core;

namespace Workshop;

// A drag edits one object in place. History only sees its start and final positions.
internal sealed class SceneDrag(EditorSession session, Entity2D item, Vector2 press)
{
    private readonly Vector2 start = item.Position;
    private bool ended;

    public bool Move(Vector2 pointer)
    {
        if (ended || session.Selected != item) return false;
        // Use total displacement to retain the grab offset without accumulating rounding errors.
        var position = start + (pointer - press);
        if (position == item.Position) return false;
        item.Position = position;
        return true;
    }

    public void End(bool commit)
    {
        if (ended) return;
        ended = true;
        if (commit && session.Selected == item)
            session.FinishMove(start);
        else
            item.Position = start;
    }
}
