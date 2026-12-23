using System.Numerics;
using System.Runtime.CompilerServices;
using Engine2D.Core;

public sealed class RelicRoomsState
{
    public int RelicCount { get; set; }
    public bool Won { get; set; }

    // A restart creates a new runtime scene with its own score.
    private static readonly ConditionalWeakTable<Scene2D, RelicRoomsState> States = new();
    public static RelicRoomsState For(Scene2D scene) => States.GetOrCreateValue(scene);

    public void ShowStatus(GameContext context)
    {
        context.SetStatusText(Won ? "All relics delivered. R to restart" :
            $"Relics {RelicCount}/3 | WASD or arrows to move");
    }
}

[GameScript("topdown.player")]
public sealed class TopDownPlayerController : IGameScript
{
    [SceneProperty(DisplayName = "Move speed", Description = "Free movement speed in world pixels per second.", Min = 0, Max = 800)]
    public float MoveSpeed { get; set; } = 240;

    public void OnStart(GameContext context) => RelicRoomsState.For(context.Scene).ShowStatus(context);

    public void OnUpdate(GameContext context, float deltaTime)
    {
        var state = RelicRoomsState.For(context.Scene);
        if (context.Input.WasPressed(GameKey2D.R))
        {
            context.RequestRestart();
            return;
        }

        if (state.Won) return;
        float x = (context.Input.IsDown(GameKey2D.Right) || context.Input.IsDown(GameKey2D.D) ? 1 : 0)
            - (context.Input.IsDown(GameKey2D.Left) || context.Input.IsDown(GameKey2D.A) ? 1 : 0);
        float y = (context.Input.IsDown(GameKey2D.Down) || context.Input.IsDown(GameKey2D.S) ? 1 : 0)
            - (context.Input.IsDown(GameKey2D.Up) || context.Input.IsDown(GameKey2D.W) ? 1 : 0);
        Vector2 direction = new(x, y);
        if (direction.LengthSquared() > 1) direction = Vector2.Normalize(direction);

        if (context.Entity.Rigidbody is { } body)
            body.LinearVelocity = direction * MoveSpeed;
    }
}

[GameScript("topdown.relic")]
public sealed class RelicPickup : IGameScript
{
    [SceneProperty(DisplayName = "Player entity", Description = "Stable scene ID of the collecting player.")]
    public string PlayerEntityId { get; set; } = "player";

    [SceneProperty(DisplayName = "Relic value", Min = 1, Max = 10)]
    public int Value { get; set; } = 1;

    public void OnUpdate(GameContext context, float deltaTime)
    {
        var state = RelicRoomsState.For(context.Scene);
        if (state.Won || !context.GetTriggerOverlaps().Contains(PlayerEntityId, StringComparer.Ordinal)) return;
        state.RelicCount += Value;
        state.ShowStatus(context);
        context.DestroyEntity(context.Entity.Id);
    }
}

[GameScript("topdown.exit")]
public sealed class RelicExit : IGameScript
{
    [SceneProperty(DisplayName = "Player entity", Description = "Stable scene ID of the player allowed to use the exit.")]
    public string PlayerEntityId { get; set; } = "player";

    [SceneProperty(DisplayName = "Relics required", Min = 0, Max = 20)]
    public int RequiredRelics { get; set; } = 3;

    public void OnUpdate(GameContext context, float deltaTime)
    {
        var state = RelicRoomsState.For(context.Scene);
        if (state.Won || state.RelicCount < RequiredRelics ||
            !context.GetTriggerOverlaps().Contains(PlayerEntityId, StringComparer.Ordinal)) return;
        state.Won = true;
        state.ShowStatus(context);
        if (context.Entity.Sprite is { } sprite) sprite.Tint = new Vector4(0.3f, 1, 0.56f, 1);
    }
}
