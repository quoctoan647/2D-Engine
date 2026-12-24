using System.Numerics;
using Engine2D.Core;
using Engine2D.Runtime;

internal static class GameplayCheck
{
    public static int Run(Engine2DWorkspace workspace)
    {
        CheckRebinding(workspace);
        using var session = Engine2DGame.CreateSession(workspace);
        var state = RelicRoomsState.For(session.RuntimeScene);
        Vector2 start = PlayerPosition(session);
        for (int frame = 0; frame < 40; frame++)
            session.Advance(session.FixedStepSeconds, new InputSnapshot([GameKey2D.Left]));
        Vector2 wallStop = PlayerPosition(session);
        if (wallStop.X < 118 || wallStop.X > 128 || MathF.Abs(wallStop.Y - start.Y) > 1)
        {
            Console.Error.WriteLine($"Relic Rooms replay did not stop at the west wall; player={wallStop}.");
            return 1;
        }

        Vector2[] waypoints = [new(380, 180), new(420, 360), new(650, 360), new(910, 180), new(930, 540), new(1110, 360)];
        foreach (Vector2 waypoint in waypoints)
        {
            if (!MovePlayerTo(session, waypoint))
            {
                Console.Error.WriteLine($"Relic Rooms replay could not reach waypoint {waypoint}; player={PlayerPosition(session)}.");
                return 1;
            }
        }

        if (!state.Won || state.RelicCount != 3)
        {
            Console.Error.WriteLine($"Relic Rooms replay did not win (relics={state.RelicCount}, player={PlayerPosition(session)}).");
            return 1;
        }

        session.Advance(session.FixedStepSeconds, new InputSnapshot([GameKey2D.R]));
        session.Advance(session.FixedStepSeconds, new InputSnapshot());
        state = RelicRoomsState.For(session.RuntimeScene);
        bool restarted = !state.Won && state.RelicCount == 0 &&
            session.RuntimeScene.Entities.Count(entity => entity.Script?.TypeId == "topdown.relic") == 3 &&
            Vector2.Distance(PlayerPosition(session), start) <= 8;
        if (!restarted)
        {
            Console.Error.WriteLine("Relic Rooms did not restore its authored scene after the restart input.");
            return 1;
        }

        Console.WriteLine("Relic Rooms gameplay passed: two-axis movement, Box2D wall collisions, all relics, exit, and restart.");
        return 0;
    }

    private static bool MovePlayerTo(GameSession2D session, Vector2 target)
    {
        for (int frame = 0; frame < 720; frame++)
        {
            Vector2 delta = target - PlayerPosition(session);
            if (delta.Length() <= 18) return true;
            Vector2 direction = Vector2.Normalize(delta);
            List<GameKey2D> keys = [];
            if (direction.X < -0.2f) keys.Add(GameKey2D.Left);
            if (direction.X > 0.2f) keys.Add(GameKey2D.Right);
            if (direction.Y < -0.2f) keys.Add(GameKey2D.Up);
            if (direction.Y > 0.2f) keys.Add(GameKey2D.Down);
            session.Advance(session.FixedStepSeconds, new InputSnapshot(keys));
        }
        return Vector2.Distance(PlayerPosition(session), target) <= 30;
    }

    private static Vector2 PlayerPosition(GameSession2D session) =>
        session.RuntimeScene.Entities.Single(entity => entity.Id == "player").Position;
    private static void CheckRebinding(Engine2DWorkspace workspace)
    {
        var controls = workspace.Settings.InputActions.ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
        controls["right"] = new InputActionBinding2D { Keys = [GameKey2D.L] };
        controls["up"] = new InputActionBinding2D { Keys = [GameKey2D.I] };
        controls["restart"] = new InputActionBinding2D { Keys = [GameKey2D.Escape] };
        using var session = Engine2DGame.CreateSession(workspace);
        session.SetInputActionMap(new InputActionMap2D(controls));
        // Let the body settle against the west wall before measuring keyboard response.
        for (int step = 0; step < 30; step++) session.Advance(session.FixedStepSeconds, new InputSnapshot());
        Vector2 start = PlayerPosition(session);
        session.Advance(session.FixedStepSeconds, new InputSnapshot([GameKey2D.D]));
        if (Vector2.Distance(start, PlayerPosition(session)) > 0.01f)
            throw new InvalidOperationException("Relic Rooms still responds to the removed D binding.");
        session.Advance(session.FixedStepSeconds, new InputSnapshot([GameKey2D.L]));
        if (PlayerPosition(session).X <= start.X + 1)
            throw new InvalidOperationException("Relic Rooms does not respond to the rebound right action.");

        Vector2 afterRight = PlayerPosition(session);
        session.Advance(session.FixedStepSeconds, new InputSnapshot([GameKey2D.W]));
        if (MathF.Abs(PlayerPosition(session).Y - afterRight.Y) > 0.01f)
            throw new InvalidOperationException("Relic Rooms still responds to the removed W binding.");
        session.Advance(session.FixedStepSeconds, new InputSnapshot([GameKey2D.I]));
        if (PlayerPosition(session).Y >= afterRight.Y - 1)
            throw new InvalidOperationException("Relic Rooms does not respond to the rebound up action.");

        RelicRoomsState.For(session.RuntimeScene).Won = true;
        Scene2D beforeOldRestart = session.RuntimeScene;
        session.Advance(session.FixedStepSeconds, new InputSnapshot([GameKey2D.R]));
        if (!ReferenceEquals(beforeOldRestart, session.RuntimeScene))
            throw new InvalidOperationException("Relic Rooms still responds to the removed R restart binding.");
        session.Advance(session.FixedStepSeconds, new InputSnapshot([GameKey2D.Escape]));
        if (ReferenceEquals(beforeOldRestart, session.RuntimeScene) || RelicRoomsState.For(session.RuntimeScene).Won)
            throw new InvalidOperationException("Relic Rooms does not respond to the rebound restart action.");
        Console.WriteLine("PASS Relic Rooms Input Manager: movement and restart rebind; old keys do not trigger.");
    }
}
