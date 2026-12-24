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
            CheckDroneRecognition();
            CheckLossAndRestart(workspace);
            CheckCompleteRun(workspace);
            Console.WriteLine("StarRelay gameplay: routes, sprite and group drone recognition, loss/retry and level progression passed.");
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
        var routes = session.RuntimeScene.Entities.Where(e => e.Enabled && e.Script?.TypeId == "engine2d.scene-button")
            .OrderBy(e => e.Script!.Properties.TryGetValue("navigationOrder", out var order) ? order.GetInt32() : 0)
            .ThenBy(e => e.Id, StringComparer.Ordinal).ToArray();
        Require(routes.Length >= 3, "Missing menu routes.");
        var marker = Find(session, routes[0].Script!.Properties["selectionEntityId"].GetString()!)!;
        for (int i = 1; i <= routes.Length; i++)
        {
            Tap(session, GameKey2D.Down);
            Require(marker.Position == routes[i % routes.Length].Position, "Unexpected route navigation order.");
        }

        Entity2D second = routes[1];
        Advance(session, session.FixedStepSeconds, pointer: new PointerSnapshot2D(WorldPosition: second.Position));
        Require(marker.Position == second.Position && session.RuntimeScene.Name == "Flight Deck",
            "Pointer hover should select a route without activating it.");
        Tap(session, GameKey2D.Digit3);
        Require(session.RuntimeScene.Name == "Crown Array",
            "A button's configured input action should open its configured scene.");
    }

    private static void CheckDirectStarts(Engine2DWorkspace workspace)
    {
        foreach (Engine2DSceneEntry entry in workspace.Settings.Scenes.Where(entry => entry.Id != workspace.Settings.StartupScene))
        {
            using var session = Engine2DGame.CreateSession(workspace, entry.Id);
            Require(session.RuntimeScene.Name == Scene2D.Load(workspace.GetScenePath(entry.Id)).Name, $"Could not directly open {entry.Name}.");
            Require(session.RuntimeScene.Entities.Any(e => e.Enabled && e.Script?.TypeId == "relay.squadron"), $"{entry.Name} has no active pilot.");
            var drones = Enemies(session).Select(e => (Entity: e, Start: e.Position)).ToArray();
            Require(drones.Length > 0, $"{entry.Name} has no recognized active drones.");
            session.StepOnce(new InputSnapshot());
            Require(drones.All(d => d.Entity.Position != d.Start), $"{entry.Name} left a drone behind.");
            Console.WriteLine($"PASS {entry.Id}: {drones.Length} drones moved.");
        }
        using var menu = Engine2DGame.CreateSession(workspace);
        foreach (var route in menu.RuntimeScene.Entities.Where(e => e.Script?.TypeId == "engine2d.scene-button" && e.Enabled))
        {
            var properties = route.Script!.Properties;
            if (!properties.TryGetValue("inputActionName", out var input) ||
                !workspace.Settings.InputActions.TryGetValue(input.GetString() ?? "", out var action) || action.Keys.Count == 0) continue;
            using var game = Engine2DGame.CreateSession(workspace);
            Tap(game, action.Keys[0]);
            string target = properties["targetSceneId"].GetString()!;
            Require(game.RuntimeScene.Name == Scene2D.Load(workspace.GetScenePath(target)).Name, $"Route to {target} failed.");
        }
    }

    private static void CheckDroneRecognition()
    {
        var rules = new Squadron();
        var drone = new Entity2D { Sprite = new() { AssetPath = "Assets/Drone3.png" } };
        Require(rules.IsDrone(drone), "Legacy copies with unique IDs must join the fleet.");
        rules.IncludeLegacySprites = false;
        Require(!rules.IsDrone(drone), "The sprite fallback was not disabled.");
        drone.Groups.Add(rules.DroneGroup);
        drone.Sprite.AssetPath = "Assets/Pilot.png";
        Require(rules.IsDrone(drone), "Group membership must be independent of artwork and ID.");
        drone.Enabled = false;
        Require(!rules.IsDrone(drone), "Disabled drone joined the fleet.");
    }

    private static void CheckSelection(Engine2DWorkspace workspace)
    {
        using var session = Engine2DGame.CreateSession(workspace);
        Tap(session, GameKey2D.Down);
        Tap(session, GameKey2D.Enter);
        Require(session.RuntimeScene.Name == "The Rift", "Down and Enter should start level 2.");
        Tap(session, GameKey2D.M);
        var target = session.RuntimeScene.Entities.Single(e => e.Script?.TypeId == "engine2d.scene-button" &&
            e.Script.Properties.TryGetValue("inputActionName", out var key) && key.GetString() == "level3");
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

    private static IEnumerable<Entity2D> Enemies(GameSession2D session)
    {
        var pilot = session.RuntimeScene.Entities.Single(e => e.Script?.TypeId == "relay.squadron");
        var rules = new Squadron();
        ScriptPropertyBinder.Apply(rules, pilot.Script!.Properties);
        return session.RuntimeScene.Entities.Where(e => e != pilot && rules.IsDrone(e));
    }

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
