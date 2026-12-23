using Engine2D.Core;
using Engine2D.Runtime;

internal static class GameplayCheck
{
    public static int Run(Engine2DWorkspace workspace)
    {
        ArgumentNullException.ThrowIfNull(workspace);
        try
        {
            CheckDirectStarts(workspace);
            CheckSelection(workspace);
            CheckSceneButtons(workspace);
            CheckLossAndRestart(workspace);
            CheckCompleteRun(workspace);
            Console.WriteLine("StarRelay gameplay: direct starts, loss/retry, and all three levels passed.");
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"StarRelay gameplay check failed: {exception.Message}");
            return 1;
        }
    }

    private static void CheckSceneButtons(Engine2DWorkspace workspace)
    {
        using var session = Engine2DGame.CreateSession(workspace);
        Entity2D marker = Find(session, "cursor")!;
        Tap(session, GameKey2D.Down);
        Require(marker.Position == Find(session, "level2")!.Position,
            "Down should move the built-in button selection marker to route 2.");
        Tap(session, GameKey2D.Down);
        Require(marker.Position == Find(session, "level3")!.Position,
            "Down should move the built-in button selection marker to route 3.");
        Tap(session, GameKey2D.Down);
        Require(marker.Position == Find(session, "level1")!.Position,
            "Menu navigation should wrap to the first button.");

        Entity2D second = Find(session, "level2")!;
        Advance(session, session.FixedStepSeconds, pointer: new PointerSnapshot2D(WorldPosition: second.Position));
        Require(marker.Position == second.Position && session.RuntimeScene.Name == "Flight Deck",
            "Pointer hover should select a route without activating it.");
        Tap(session, GameKey2D.Digit3);
        Require(session.RuntimeScene.Name == "Crown Array",
            "A button's configured input action should open its configured scene.");
    }

    private static void CheckDirectStarts(Engine2DWorkspace workspace)
    {
        for (int level = 1; level <= 3; level++)
        {
            using GameSession2D session = Engine2DGame.CreateSession(workspace);
            using var direct = Engine2DGame.CreateSession(workspace, $"level{level}");
            Tap(session, Enum.Parse<GameKey2D>($"Digit{level}"));
            Require(session.RuntimeScene.Name == direct.RuntimeScene.Name, $"Digit{level} loaded the wrong level.");
            Require(Find(session, "player") is { Enabled: true }, $"Digit{level} did not start gameplay.");
            Require(Enemies(session).Any(), $"Level {level} has no active drones.");
        }
    }

    private static void CheckSelection(Engine2DWorkspace workspace)
    {
        using var session = Engine2DGame.CreateSession(workspace);
        Tap(session, GameKey2D.Down);
        Tap(session, GameKey2D.Enter);
        Require(session.RuntimeScene.Name == "The Rift", "Down and Enter should start level 2.");
        Tap(session, GameKey2D.M);
        var target = Find(session, "level3")!;
        var click = new PointerSnapshot2D(WorldPosition: target.Position, ButtonsDown: PointerButton2D.Left);
        session.Advance(session.FixedStepSeconds, new InputSnapshot(click));
        Require(session.RuntimeScene.Name == "Crown Array", "Clicking the third option should start level 3.");
    }

    private static void CheckLossAndRestart(Engine2DWorkspace workspace)
    {
        using GameSession2D session = Engine2DGame.CreateSession(workspace);
        Tap(session, GameKey2D.Digit1);
        for (int i = 0; i < 6000 && Find(session, "loss") is not { Enabled: true }; i++)
            Advance(session, session.FixedStepSeconds);
        Require(Find(session, "loss") is { Enabled: true }, "Unattended player did not reach the loss state.");
        Tap(session, GameKey2D.Enter);
        Require(Find(session, "loss") is { Enabled: false }, "Enter did not retry after loss.");
        float startX = Find(session, "player")!.Position.X;
        Advance(session, session.FixedStepSeconds, GameKey2D.Left);
        Require(Find(session, "player")!.Position.X < startX, "Left did not move the ship.");
        Tap(session, GameKey2D.R);
        Require(Find(session, "player")?.Position.X == startX, "R did not restart gameplay.");
        Tap(session, GameKey2D.M);
        Require(Find(session, "cursor") is { Enabled: true }, "M did not return to the menu.");
    }

    private static void CheckCompleteRun(Engine2DWorkspace workspace)
    {
        using GameSession2D session = Engine2DGame.CreateSession(workspace);
        Tap(session, GameKey2D.Enter);
        for (int level = 1; level <= 3; level++)
        {
            Require(session.RuntimeScene.Name == workspace.Settings.Scenes[level].Name, $"Expected level {level}.");
            Console.WriteLine($"Playing {session.RuntimeScene.Name} with {Enemies(session).Count()} drones.");
            WinLevel(session);
            Require(Find(session, "clear") is { Enabled: true }, $"Level {level} did not clear.");
            Tap(session, GameKey2D.Enter);
            if (level < 3)
                Require(Find(session, "player") is { Enabled: true }, $"Enter did not advance from level {level}.");
            else
                Require(Find(session, "cursor") is { Enabled: true }, "Level 3 Enter did not return to menu.");
        }
    }

    private static void WinLevel(GameSession2D session)
    {
        // Reverse before hitting a wall so the ship stays in motion under incoming fire.
        GameKey2D direction = GameKey2D.Right;
        for (int frame = 0; frame < 2400; frame++)
        {
            if (Find(session, "clear") is { Enabled: true } || Find(session, "loss") is { Enabled: true }) break;
            Entity2D? player = Find(session, "player");
            if (player is null || !player.Enabled) break;
            if (player.Position.X > 885) direction = GameKey2D.Left;
            if (player.Position.X < 75) direction = GameKey2D.Right;
            Advance(session, session.FixedStepSeconds, direction, GameKey2D.Space);
        }
        if (Find(session, "loss") is { Enabled: true })
            throw new InvalidOperationException($"Sweep lost. Drones left {Enemies(session).Count()}, lowest Y {Enemies(session).Max(e => e.Position.Y)}.");
        Require(Find(session, "clear") is { Enabled: true }, "Sweep-and-fire bot timed out before clearing the level.");
    }

    private static IEnumerable<Entity2D> Enemies(GameSession2D session) =>
        session.RuntimeScene.Entities.Where(entity => entity.Id.StartsWith("drone-", StringComparison.Ordinal) && entity.Enabled);

    private static Entity2D? Find(GameSession2D session, string id) =>
        session.RuntimeScene.Entities.FirstOrDefault(entity => entity.Id == id);

    private static void Tap(GameSession2D session, GameKey2D key)
    {
        Advance(session, session.FixedStepSeconds, key);
        Advance(session, session.FixedStepSeconds);
    }

    private static void Advance(GameSession2D session, float seconds, params GameKey2D[] keys) =>
        session.Advance(seconds, new InputSnapshot(keys));

    private static void Advance(GameSession2D session, float seconds, PointerSnapshot2D pointer) =>
        session.Advance(seconds, new InputSnapshot(pointer));

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
