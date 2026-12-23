using System.Numerics;
using Engine2D.Core;
using Engine2D.Runtime;

internal static class GameplayCheck
{
    public static int Run(Engine2DWorkspace workspace)
    {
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
}
