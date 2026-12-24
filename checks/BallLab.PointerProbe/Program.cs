using System.Numerics;
using Engine2D.Core;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: BallLab.PointerProbe <path-to-engine2d-ball-lab>");
    return 2;
}

string labRoot = Path.GetFullPath(args[0]);
Scene2D authored = Scene2D.Load(Path.Combine(labRoot, "Scenes", "Main.scene.json"));
IReadOnlyDictionary<string, Func<IGameScript>> scripts =
    new Dictionary<string, Func<IGameScript>>
    {
        ["lab.ball"] = static () => new BallController(),
        ["lab.goal"] = static () => new Goal()
    };

using (GameSession2D session = new(authored, scripts, new InputActionMap2D(DefaultActions())))
{
    Vector2 target = new(680, 80);
    PointerSnapshot2D pointer = new(
        ViewportPosition: target,
        WorldPosition: target,
        ButtonsDown: PointerButton2D.Left);
    session.Advance(session.FixedStepSeconds, new InputSnapshot(pointer));
    Vector2 velocity = Ball(session).Rigidbody!.LinearVelocity;
    Require(velocity.X > 100 && velocity.Y < -20,
        $"upper-right click should push diagonally up/right; got {velocity}");

    session.Advance(session.FixedStepSeconds, new InputSnapshot());
    Vector2 coast = Ball(session).Rigidbody!.LinearVelocity;
    Require(coast.X > 100, $"mouse impulse should retain horizontal momentum while idle; got {coast}");
    Console.WriteLine($"PASS upper-right room click: velocity {velocity}; idle coast {coast}");
}

using (GameSession2D session = new(authored, scripts, new InputActionMap2D(DefaultActions())))
{
    Vector2 target = new(280, 350);
    PointerSnapshot2D pointer = new(
        ViewportPosition: target,
        WorldPosition: target,
        ButtonsDown: PointerButton2D.Left);
    session.Advance(session.FixedStepSeconds, new InputSnapshot(pointer));
    Vector2 velocity = Ball(session).Rigidbody!.LinearVelocity;
    Require(velocity.X < -100 && velocity.Y > 20,
        $"lower-left click should push diagonally down/left; got {velocity}");
    Console.WriteLine($"PASS lower-left room click: velocity {velocity}");
}

using (GameSession2D session = new(authored, scripts, new InputActionMap2D(DefaultActions())))
{
    PointerSnapshot2D outside = new(ButtonsDown: PointerButton2D.Left);
    session.Advance(session.FixedStepSeconds, new InputSnapshot(outside));
    Vector2 velocity = Ball(session).Rigidbody!.LinearVelocity;
    Require(MathF.Abs(velocity.X) < 0.01f && velocity.Y > 0,
        $"click outside viewport must not apply a pointer impulse; got {velocity}");
    Console.WriteLine($"PASS click outside viewport ignored: velocity {velocity}");
}

using (GameSession2D session = new(authored, scripts, new InputActionMap2D(DefaultActions())))
{
    session.Advance(session.FixedStepSeconds, new InputSnapshot([GameKey2D.Right]));
    Vector2 velocity = Ball(session).Rigidbody!.LinearVelocity;
    Require(MathF.Abs(velocity.X - 220) < 0.01f,
        $"keyboard control should keep its authored 220 px/s speed; got {velocity}");
    Console.WriteLine($"PASS right key compatibility: velocity {velocity}");
}

CheckRebinding(authored, scripts);

// The original tutorial has no goal. The Workshop sample adds a movable trigger.
if (authored.Entities.SingleOrDefault(e => e.Id == "goal") is { } goal)
{
    Require(goal.Script?.TypeId == "lab.goal", "Attach lab.goal to Goal in Workshop.");
    Vector2 previous = goal.Position;
    goal.Position = new(180, 440);
    var rebind = DefaultActions();
    rebind["restart"] = new InputActionBinding2D { Keys = [GameKey2D.Escape] };
    using var session = new GameSession2D(authored, scripts, new InputActionMap2D(rebind));
    Vector2 start = Ball(session).Position;
    for (int round = 0; round < 2; round++)
    {
        Require(session.StatusText is null, "A new round must start without a win message.");
        for (int i = 0; i < 240; i++) session.StepOnce(new InputSnapshot([GameKey2D.D]));
        Require(Ball(session).Position.X > previous.X && session.StatusText is null, "The old goal still wins.");
        for (int i = 0; i < 300; i++) session.StepOnce(new InputSnapshot([GameKey2D.A]));
        Require(session.StatusText == "You win! Use the configured restart action.", "The moved goal did not latch the win.");
        session.StepOnce(new InputSnapshot([GameKey2D.R]));
        Require(session.StatusText == "You win! Use the configured restart action.", "The removed R restart binding still resets the game.");
        session.StepOnce(new InputSnapshot([GameKey2D.Escape]));
        Require(session.StatusText is null && Ball(session).Position == start,
            $"Expected restart at {start}, got {Ball(session).Position} with status '{session.StatusText}'.");
    }
    Console.WriteLine("PASS T12: moved trigger, no win at the old position, remapped restart ignores R, and Escape restarts both rounds.");
}

return 0;

static Dictionary<string, InputActionBinding2D> DefaultActions() => new(StringComparer.Ordinal)
{
    ["left"] = new() { Keys = [GameKey2D.A, GameKey2D.Left] },
    ["right"] = new() { Keys = [GameKey2D.D, GameKey2D.Right] },
    ["restart"] = new() { Keys = [GameKey2D.R] },
    ["impulse"] = new() { PointerButtons = [PointerButton2D.Left] }
};
static void CheckRebinding(Scene2D authored, IReadOnlyDictionary<string, Func<IGameScript>> scripts)
{
    var actions = DefaultActions();
    actions["left"] = new InputActionBinding2D { Keys = [GameKey2D.J] };
    actions["right"] = new InputActionBinding2D { Keys = [GameKey2D.I] };
    actions["restart"] = new InputActionBinding2D { Keys = [GameKey2D.Escape] };
    actions["impulse"] = new InputActionBinding2D { PointerButtons = [PointerButton2D.Right] };
    var map = new InputActionMap2D(actions);

    using (var session = new GameSession2D(authored, scripts, new InputActionMap2D(actions)))
    {
        session.Advance(session.FixedStepSeconds, new InputSnapshot([GameKey2D.Right]));
        Require(MathF.Abs(Ball(session).Rigidbody!.LinearVelocity.X) < 0.01f,
            "The removed right-arrow binding still moves the ball.");
        session.Advance(session.FixedStepSeconds, new InputSnapshot([GameKey2D.I]));
        Require(MathF.Abs(Ball(session).Rigidbody!.LinearVelocity.X - 220) < 0.01f,
            "The remapped right action did not move the ball.");
    }

    using (var session = new GameSession2D(authored, scripts, new InputActionMap2D(actions)))
    {
        var pointer = new PointerSnapshot2D(new Vector2(680, 80), new Vector2(680, 80), PointerButton2D.Left);
        session.Advance(session.FixedStepSeconds, new InputSnapshot(pointer));
        Require(Ball(session).Rigidbody!.LinearVelocity.X < 1,
            "The removed left-click impulse binding still pushes the ball.");
        pointer = new PointerSnapshot2D(new Vector2(680, 80), new Vector2(680, 80), PointerButton2D.Right);
        session.Advance(session.FixedStepSeconds, new InputSnapshot(pointer));
        Require(Ball(session).Rigidbody!.LinearVelocity.X > 100,
            "The remapped right-click impulse did not push the ball.");
    }

    Console.WriteLine("PASS Input Manager: remapped movement, pointer impulse and restart; old bindings no longer trigger.");
}
static Entity2D Ball(GameSession2D session) =>
    session.RuntimeScene.Entities.Single(entity => entity.Id == "ball");

static void Require(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}
