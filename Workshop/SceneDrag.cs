using System.Numerics;
using Engine2D.Core;

namespace Workshop;

// One pointer gesture edits an entity in place. History records only its final transform.
internal sealed class SceneDrag(EditorSession session, Entity2D item, Vector2 press,
    DragHandle handle = DragHandle.Body)
{
    private readonly EditorSession.Pose original = EditorSession.Pose.Read(item);
    private readonly Vector2 start = session.Center(item);
    private readonly Vector2 startPosition = item.Position;
    private readonly float startAngle = item.RotationRadians;
    private readonly Vector2 startSize = item.Size;
    private readonly float startWorldScale = item.WorldScale;
    private readonly float pressAngle = Angle(item.Position, press);
    private readonly Vector2 handleStart = Gizmo.HandlePoint(item, handle, 1);
    private bool ended;

    public DragHandle Handle { get; } = handle;

    public bool Move(Vector2 pointer, bool shift = false, bool alt = false, bool ctrl = false)
    {
        if (ended || session.Selected != item) return false;
        if (!float.IsFinite(pointer.X) || !float.IsFinite(pointer.Y)) return false;

        var before = (item.LocalPosition, item.Size, item.LocalRotationRadians, item.Camera?.FollowOffset);
        if (pointer == press) original.Restore(item);
        else Transform(pointer, shift, alt, ctrl);
        return before != (item.LocalPosition, item.Size, item.LocalRotationRadians, item.Camera?.FollowOffset);
    }

    private void Transform(Vector2 pointer, bool shift, bool alt, bool ctrl)
    {
        switch (Handle)
        {
            case DragHandle.Body:
                MoveBody(pointer, ctrl);
                break;
            case DragHandle.X:
            case DragHandle.Y:
                MoveAxis(pointer, ctrl);
                break;
            case DragHandle.Ring:
                Rotate(pointer, ctrl);
                break;
            default:
                Resize(pointer, shift, alt, ctrl);
                break;
        }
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

    private void MoveBody(Vector2 pointer, bool snap)
    {
        Vector2 target = start + (pointer - press);
        SetCenter(snap ? Snap(target) : target);
    }

    private void MoveAxis(Vector2 pointer, bool snap)
    {
        Vector2 axis = Handle == DragHandle.X ? Vector2.UnitX : Vector2.UnitY;
        Vector2 target = start + axis * Vector2.Dot(pointer - press, axis);
        if (snap)
        {
            Vector2 snapped = Snap(target);
            target += axis * Vector2.Dot(snapped - target, axis);
        }
        SetCenter(target);
    }

    private void Rotate(Vector2 pointer, bool snap)
    {
        if (Vector2.DistanceSquared(pointer, item.Position) < 0.0001f) return;
        float angle = startAngle + Normalize(Angle(item.Position, pointer) - pressAngle);
        if (snap) angle = MathF.Round(angle / (MathF.PI / 12)) * MathF.PI / 12;
        item.RotationRadians = angle;
    }

    private void Resize(Vector2 pointer, bool shift, bool alt, bool snap)
    {
        Vector2 direction = Gizmo.Direction(Handle);
        if (direction == Vector2.Zero) return;

        // Preserve the click offset when the cursor lands anywhere inside a screen-sized handle.
        Vector2 movingPoint = handleStart + (pointer - press);
        if (snap) movingPoint = Snap(movingPoint);
        var delta = Rotate(movingPoint - handleStart, -startAngle) / startWorldScale;
        var size = startSize + direction * delta * (alt ? 2 : 1);

        if (shift)
        {
            // Project the free handle onto its original diagonal, or the active edge axis.
            var axis = Vector2.Abs(direction) * startSize;
            float factor = Vector2.Dot(size, axis) / axis.LengthSquared();
            size = startSize * MathF.Max(factor, Gizmo.MinimumSize / MathF.Min(startSize.X, startSize.Y));
        }
        else size = Vector2.Max(size, new(Gizmo.MinimumSize));
        item.Size = size;
        if (alt || size == startSize) item.LocalPosition = original.Position;
        else item.Position = startPosition + Rotate(direction * (size - startSize) * (startWorldScale / 2), startAngle);
    }

    private void SetCenter(Vector2 point)
    {
        if (point == start) original.Restore(item);
        else session.SetCenter(item, point);
    }

    private static Vector2 Snap(Vector2 point) =>
        new(MathF.Round(point.X / Gizmo.GridStep) * Gizmo.GridStep,
            MathF.Round(point.Y / Gizmo.GridStep) * Gizmo.GridStep);

    private static float Angle(Vector2 origin, Vector2 point) => MathF.Atan2(point.Y - origin.Y, point.X - origin.X);

    private static float Normalize(float value)
    {
        while (value > MathF.PI) value -= MathF.Tau;
        while (value < -MathF.PI) value += MathF.Tau;
        return value;
    }

    private static Vector2 Rotate(Vector2 point, float angle) => Vector2.Transform(point, Matrix3x2.CreateRotation(angle));
}
