using System.Numerics;
using System.Runtime.CompilerServices;
using Engine2D.Core;

public sealed class BridgeRunState
{
    public int BeaconCount { get; set; }
    public bool Won { get; set; }
    public bool Lost { get; set; }
    public bool Grounded { get; set; }

    // A restart creates a new runtime scene with its own score.
    private static readonly ConditionalWeakTable<Scene2D, BridgeRunState> States = new();
    public static BridgeRunState For(Scene2D scene) => States.GetOrCreateValue(scene);

    public void ShowStatus(GameContext context)
    {
        context.SetStatusText(Won ? $"Victory - {BeaconCount}/3 beacons - R restart" :
            Lost ? "Fell from the bridge - R restart" :
            $"Beacons {BeaconCount}/3 - A/D move - Space jump - R restart");
    }
}

[GameScript("bridge.player")]
public sealed class BridgePlayerController : IGameScript
{
    [SceneProperty(DisplayName = "Run speed", Description = "Horizontal speed in world pixels per second.", Min = 0, Max = 800)]
    public float MoveSpeed { get; set; } = 260;

    [SceneProperty(DisplayName = "Jump speed", Description = "Initial upward velocity in world pixels per second.", Min = 0, Max = 900)]
    public float JumpSpeed { get; set; } = 520;

    public void OnStart(GameContext context) => BridgeRunState.For(context.Scene).ShowStatus(context);

    public void OnUpdate(GameContext context, float deltaTime)
    {
        var state = BridgeRunState.For(context.Scene);
        if (context.Input.WasPressed(GameKey2D.R))
        {
            context.RequestRestart();
            return;
        }

        state.Grounded = context.GetContacts().Any(contact => contact.NormalTowardOther.Y > 0.45f);
        if (state.Won || state.Lost) return;

        float horizontal = (context.Input.IsDown(GameKey2D.Right) || context.Input.IsDown(GameKey2D.D) ? 1 : 0)
            - (context.Input.IsDown(GameKey2D.Left) || context.Input.IsDown(GameKey2D.A) ? 1 : 0);
        Rigidbody2D? body = context.Entity.Rigidbody;
        if (body is not null)
        {
            float vertical = state.Grounded && context.Input.WasPressed(GameKey2D.Space)
                ? -JumpSpeed
                : body.LinearVelocity.Y;
            body.LinearVelocity = new Vector2(horizontal * MoveSpeed, vertical);
        }

        if (context.Entity.Position.Y > context.Scene.Size.Y + 100)
        {
            state.Lost = true;
            state.ShowStatus(context);
            if (body is not null) body.LinearVelocity = Vector2.Zero;
            if (context.Entity.Sprite is { } sprite) sprite.Tint = new Vector4(1, 0.22f, 0.18f, 1);
        }
    }
}

[GameScript("bridge.beacon")]
public sealed class BridgeBeacon : IGameScript
{
    [SceneProperty(DisplayName = "Player entity", Description = "Stable scene ID of the collecting player.")]
    public string PlayerEntityId { get; set; } = "player";

    [SceneProperty(DisplayName = "Beacon value", Min = 1, Max = 10)]
    public int Value { get; set; } = 1;

    public void OnUpdate(GameContext context, float deltaTime)
    {
        var state = BridgeRunState.For(context.Scene);
        if (state.Won || !context.GetTriggerOverlaps().Contains(PlayerEntityId, StringComparer.Ordinal)) return;
        state.BeaconCount += Value;
        state.ShowStatus(context);
        context.DestroyEntity(context.Entity.Id);
    }
}

[GameScript("bridge.exit")]
public sealed class BridgeExit : IGameScript
{
    [SceneProperty(DisplayName = "Player entity", Description = "Stable scene ID of the player that can use the exit.")]
    public string PlayerEntityId { get; set; } = "player";

    [SceneProperty(DisplayName = "Beacons required", Min = 0, Max = 20)]
    public int RequiredBeacons { get; set; } = 3;

    public void OnUpdate(GameContext context, float deltaTime)
    {
        var state = BridgeRunState.For(context.Scene);
        if (state.Won || state.Lost || state.BeaconCount < RequiredBeacons ||
            !context.GetTriggerOverlaps().Contains(PlayerEntityId, StringComparer.Ordinal)) return;
        state.Won = true;
        state.ShowStatus(context);
        if (context.Entity.Sprite is { } sprite) sprite.Tint = new Vector4(0.3f, 1, 0.56f, 1);
    }
}
