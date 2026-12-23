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

using (GameSession2D session = new(authored, scripts))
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

using (GameSession2D session = new(authored, scripts))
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

using (GameSession2D session = new(authored, scripts))
{
    PointerSnapshot2D outside = new(ButtonsDown: PointerButton2D.Left);
    session.Advance(session.FixedStepSeconds, new InputSnapshot(outside));
    Vector2 velocity = Ball(session).Rigidbody!.LinearVelocity;
    Require(MathF.Abs(velocity.X) < 0.01f && velocity.Y > 0,
        $"click outside viewport must not apply a pointer impulse; got {velocity}");
    Console.WriteLine($"PASS click outside viewport ignored: velocity {velocity}");
}

using (GameSession2D session = new(authored, scripts))
{
    session.Advance(session.FixedStepSeconds, new InputSnapshot([GameKey2D.Right]));
    Vector2 velocity = Ball(session).Rigidbody!.LinearVelocity;
    Require(MathF.Abs(velocity.X - 220) < 0.01f,
        $"keyboard control should keep its authored 220 px/s speed; got {velocity}");
    Console.WriteLine($"PASS right key compatibility: velocity {velocity}");
}

// The original tutorial has no goal. The Workshop sample adds a movable trigger.
if (authored.Entities.SingleOrDefault(e => e.Id == "goal") is { } goal)
{
    Require(goal.Script?.TypeId == "lab.goal", "Attach lab.goal to Goal in Workshop.");
    Vector2 previous = goal.Position;
    goal.Position = new(180, 440);
    using var session = new GameSession2D(authored, scripts);
    Vector2 start = Ball(session).Position;
    for (int round = 0; round < 2; round++)
    {
        Require(session.StatusText is null, "A new round must start without a win message.");
        for (int i = 0; i < 240; i++) session.StepOnce(new InputSnapshot([GameKey2D.D]));
        Require(Ball(session).Position.X > previous.X && session.StatusText is null, "The old goal still wins.");
        for (int i = 0; i < 300; i++) session.StepOnce(new InputSnapshot([GameKey2D.A]));
        Require(session.StatusText == "You win! Press R", "The moved goal did not latch the win.");
        session.StepOnce(new InputSnapshot([GameKey2D.R]));
        Require(session.StatusText is null && Ball(session).Position == start,
            $"Expected restart at {start}, got {Ball(session).Position} with status '{session.StatusText}'.");
    }
    Console.WriteLine("PASS T12: moved trigger, no win at the old position, two wins and two restarts.");
}

return 0;

static Entity2D Ball(GameSession2D session) =>
    session.RuntimeScene.Entities.Single(entity => entity.Id == "ball");

static void Require(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}
