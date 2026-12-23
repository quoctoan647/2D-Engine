using System.Numerics;
using Engine2D.Core;
using Workshop;

internal static class GizmoChecks
{
    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private static void Near(Vector2 expected, Vector2 actual, string message, float tolerance = 0.01f)
    {
        if (Vector2.Distance(expected, actual) > tolerance)
            throw new InvalidOperationException($"{message}. Expected {expected}, got {actual}.");
    }

    public static void Run(string sample)
    {
        string root = Path.Combine(Path.GetTempPath(), $"T19 gizmo check {Guid.NewGuid():N}");
        Directory.CreateDirectory(root);
        try
        {
            Copy("project.engine2d.json");
            Copy(Path.Combine("Scenes", "Main.scene.json"));
            Copy(Path.Combine("Assets", "Textures", "ball.png"));
            var session = new EditorSession(root) { SelectedId = "ball" };
            Entity2D item = session.Selected!;

            item.Size = new(100, 60);
            item.RotationRadians = MathF.PI / 6;
            foreach (float scale in new[] { 0.25f, 1f, 4f })
            {
                foreach (DragHandle handle in Gizmo.ResizeHandles)
                    Require(Gizmo.Hit(item, SceneTool.Resize, Gizmo.HandlePoint(item, handle, scale), scale) == handle,
                        $"Rotated resize handle {handle} missed at zoom scale {scale}.");
                Vector2 ringPoint = item.Position +
                    new Vector2(0, -Gizmo.RingRadius(item, scale));
                Require(Gizmo.Hit(item, SceneTool.Rotate, ringPoint, scale) == DragHandle.Ring,
                    $"Rotation ring missed at zoom scale {scale}.");
                Require(Gizmo.Hit(item, SceneTool.Move, Gizmo.HandlePoint(item, DragHandle.X, scale), scale) == DragHandle.X &&
                    Gizmo.Hit(item, SceneTool.Move, Gizmo.HandlePoint(item, DragHandle.Y, scale), scale) == DragHandle.Y,
                    $"Move arrow missed at zoom scale {scale}.");
            }

            item.RotationRadians = MathF.PI / 5;
            item.Size = new(100, 50);
            float arrow = Gizmo.ArrowPixels;
            Near(item.Position + new Vector2(arrow, 0), Gizmo.HandlePoint(item, DragHandle.X, 1),
                "The X arrow must keep its world direction after item rotation");
            Near(item.Position + new Vector2(0, arrow), Gizmo.HandlePoint(item, DragHandle.Y, 1),
                "The Y arrow must point down in world space");
            Near(item.Position + new Vector2(arrow / 0.25f, 0), Gizmo.HandlePoint(item, DragHandle.X, 0.25f),
                "World arrow length must stay fixed in screen pixels");
            Require(Gizmo.Hit(item, SceneTool.Select, item.Position, 1) == DragHandle.None,
                "Selection handles should remain owned by sprite picking.");
            Require(Gizmo.Hit(item, SceneTool.Move, item.Position, 1) == DragHandle.Body,
                "The move tool should fall back to its sprite body.");

            item.RotationRadians = 0;
            item.Position = new(103, 104);
            var still = new SceneDrag(session, item, item.Position);
            still.Move(item.Position, ctrl: true);
            still.End(true);
            Require(!session.CanUndo && !session.Dirty, "Ctrl-click snapped without dragging.");
            var move = new SceneDrag(session, item, item.Position);
            Require(move.Move(item.Position + new Vector2(13, 12), ctrl: true), "Grid move did not change.");
            Near(new(112, 112), item.Position, "Ctrl move must snap in 16-unit world increments");
            move.End(true);
            Require(session.CanUndo && session.Dirty, "A completed move must create history.");
            session.History(false);
            Near(new(103, 104), item.Position, "Move undo");
            session.History(true);
            Near(new(112, 112), item.Position, "Move redo");

            Vector2 beforeAxis = item.Position;
            var axis = new SceneDrag(session, item, beforeAxis, DragHandle.X);
            Require(axis.Move(beforeAxis + new Vector2(13, 29), ctrl: true), "Axis move did not change.");
            Require(MathF.Abs(item.Position.Y - beforeAxis.Y) < 0.001f,
                "X movement did not stay on the world X axis.");
            Near(new(128, beforeAxis.Y), item.Position, "Snapped world X movement");
            axis.End(false);
            Near(beforeAxis, item.Position, "Axis cancel");

            float beforeRotate = item.RotationRadians;
            Vector2 ring = Gizmo.HandlePoint(item, DragHandle.Ring, 1);
            var rotate = new SceneDrag(session, item, ring, DragHandle.Ring);
            float targetAngle = -MathF.PI / 2 + float.DegreesToRadians(20);
            Vector2 atTwentyDegrees = item.Position + Gizmo.RingRadius(item, 1) *
                new Vector2(MathF.Cos(targetAngle), MathF.Sin(targetAngle));
            Require(rotate.Move(atTwentyDegrees, ctrl: true), "Angle drag did not change.");
            Near(new(MathF.PI / 12, 0), new(item.RotationRadians, 0),
                "Ctrl rotation must snap to 15 degrees", 0.001f);
            rotate.End(false);
            Near(new(beforeRotate, 0), new(item.RotationRadians, 0), "Rotation cancel");

            item.RotationRadians = 0;
            item.Size = new(100, 50);
            item.LocalScale = 1;
            Vector2 fixedCorner = Gizmo.HandlePoint(item, DragHandle.NW, 1);
            Vector2 movingCorner = Gizmo.HandlePoint(item, DragHandle.SE, 1);
            var resize = new SceneDrag(session, item, movingCorner, DragHandle.SE);
            resize.Move(movingCorner + new Vector2(30, 10), shift: true);
            Require(MathF.Abs(item.Size.X / item.Size.Y - 2) < 0.001f,
                "Shift resize lost the initial aspect ratio.");
            Near(fixedCorner, Gizmo.HandlePoint(item, DragHandle.NW, 1),
                "Opposite corner moved during Shift resize");
            resize.End(true);

            item.Size = new(100, 50);
            fixedCorner = Gizmo.HandlePoint(item, DragHandle.NW, 1);
            movingCorner = Gizmo.HandlePoint(item, DragHandle.SE, 1);
            var shifted = new SceneDrag(session, item, movingCorner, DragHandle.SE);
            Vector2 centeredAt = item.Position;
            shifted.Move(movingCorner + new Vector2(30, 10), shift: true, alt: true);
            Near(centeredAt, item.Position, "Alt resize moved the center");
            Require(MathF.Abs(item.Size.X / item.Size.Y - 2) < 0.001f,
                "Shift+Alt resize lost its aspect ratio.");
            shifted.End(false);

            var beforeTiny = item.Size;
            movingCorner = Gizmo.HandlePoint(item, DragHandle.SE, 1);
            var tiny = new SceneDrag(session, item, movingCorner, DragHandle.SE);
            tiny.Move(movingCorner - new Vector2(500, 500));
            Require(item.Size.X >= Gizmo.MinimumSize && item.Size.Y >= Gizmo.MinimumSize,
                "Resize dimensions must stay positive.");
            tiny.End(false);
            Require(item.Size == beforeTiny, "Resize cancel did not restore the original size.");

            // A rotated, scaled parent must keep the opposite world corner fixed.
            item.Size = new(100, 50);
            item.RotationRadians = 0.2f;
            var parent = session.Scene.Entities.Single(e => e.Id == "floor");
            parent.Position = new(420, 300);
            parent.Size = new(200, 120);
            parent.RotationRadians = 0.35f;
            parent.LocalScale = 1.4f;
            session.Scene.Reparent(item, parent);
            foreach (var handle in Gizmo.ResizeHandles)
            {
                Vector2 start = Gizmo.HandlePoint(item, handle, 1);
                Vector2 anchor = 2 * item.Position - start;
                var gesture = new SceneDrag(session, item, start, handle);
                gesture.Move(start + new Vector2(15, -9));
                gesture.Move(start + new Vector2(24, 17));
                Near(anchor, 2 * item.Position - Gizmo.HandlePoint(item, handle, 1), $"Moving anchor on {handle}");
                gesture.End(false);
            }
            Vector2 parentedAnchor = Gizmo.HandlePoint(item, DragHandle.NW, 1);
            Vector2 parentedMoving = Gizmo.HandlePoint(item, DragHandle.SE, 1);
            var parented = new SceneDrag(session, item, parentedMoving, DragHandle.SE);
            parented.Move(parentedMoving + new Vector2(30, 12));
            Near(parentedAnchor, Gizmo.HandlePoint(item, DragHandle.NW, 1),
                "Opposite corner moved under a transformed parent");
            parented.End(false);
            Near(parentedAnchor, Gizmo.HandlePoint(item, DragHandle.NW, 1),
                "Parented cancel moved the anchor");

            // T10 owns independent hitbox settings; T19 changes only an auto-sized box.
            session.Scene.Reparent(item, null);
            item.RotationRadians = 0;
            item.Size = new(56, 56);
            item.LocalScale = 1;
            item.Position = new(480, 150);
            var southEast = Gizmo.HandlePoint(item, DragHandle.SE, 1);
            var snapped = new SceneDrag(session, item, southEast, DragHandle.SE);
            snapped.Move(new(527, 190), ctrl: true);
            Near(new(528, 192), Gizmo.HandlePoint(item, DragHandle.SE, 1), "Resize grid");
            snapped.End(false);
            var centered = new SceneDrag(session, item, southEast, DragHandle.SE);
            centered.Move(southEast + new Vector2(12), alt: true);
            Near(new(80), item.Size, "Alt must resize symmetrically");
            Near(new(480, 150), item.Position, "Alt center");
            centered.End(false);
            item.CircleCollider = null;
            item.BoxCollider = new BoxCollider2D { Size = null };
            var automatic = new SceneDrag(session, item, Gizmo.HandlePoint(item, DragHandle.SE, 1), DragHandle.SE);
            automatic.Move(Gizmo.HandlePoint(item, DragHandle.SE, 1) + new Vector2(12, 12));
            automatic.End(true);
            Require(item.Size == new Vector2(68) && item.BoxCollider.Size is null,
                "Automatic box collider did not follow sprite size.");
            session.History(false);
            Require(item.Size == new Vector2(56) && item.BoxCollider.Size is null, "Auto box undo failed.");
            session.History(true);
            item.BoxCollider.Size = new(24, 18);
            var explicitBox = new SceneDrag(session, item, Gizmo.HandlePoint(item, DragHandle.SE, 1), DragHandle.SE);
            explicitBox.Move(Gizmo.HandlePoint(item, DragHandle.SE, 1) + new Vector2(10, 10));
            explicitBox.End(true);
            Require(item.BoxCollider.Size == new Vector2(24, 18),
                "An explicit box hitbox changed with sprite size.");
            item.BoxCollider = null;
            item.CircleCollider = new CircleCollider2D { Radius = 28 };
            var circle = new SceneDrag(session, item, Gizmo.HandlePoint(item, DragHandle.SE, 1), DragHandle.SE);
            circle.Move(Gizmo.HandlePoint(item, DragHandle.SE, 1) + new Vector2(10, 10));
            circle.End(true);
            Require(item.CircleCollider.Radius == 28, "Circle radius changed with sprite size.");
            session.Save();
            var reopened = new EditorSession(root) { SelectedId = "ball" };
            Require(reopened.Selected!.Size == item.Size && reopened.Selected.CircleCollider!.Radius == 28,
                "Resize save/reopen failed.");
            Console.WriteLine("PASS T19: handles, axis locks, modifier resize, snap, history, parent anchors and collider ownership.");
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, recursive: true);
        }

        void Copy(string relative)
        {
            string source = Path.Combine(sample, relative);
            string destination = Path.Combine(root, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.Copy(source, destination);
        }
    }
}
