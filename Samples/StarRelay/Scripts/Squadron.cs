using System.Numerics;
using Engine2D.Core;

[GameScript("relay.squadron")]
public sealed class Squadron : IGameScript
{
    [SceneProperty(ReferenceKind = ScenePropertyReferenceKind.Scene)] public string NextScene { get; set; } = "menu";
    [SceneProperty(Min = 1)] public float Speed { get; set; } = 60;
    [SceneProperty(Min = 0.1)] public float FireInterval { get; set; } = 1.5f;
    [SceneProperty(Min = 1)] public float ShotSpeed { get; set; } = 175;

    private readonly List<Entity2D> fleet = [];
    private readonly List<(Entity2D Shot, Vector2 Velocity)> shots = [];
    private readonly List<(Entity2D Spark, Vector2 Velocity)> sparks = [];
    private int direction = 1, lives = 3, volley, initialCount;
    private float cooldown, incoming, shield;
    private bool finished;

    public void OnStart(GameContext context)
    {
        fleet.AddRange(context.Scene.Entities.Where(e => e.Enabled && e.Id.StartsWith("drone-", StringComparison.Ordinal)));
        initialCount = fleet.Count;
        incoming = FireInterval;
    }

    public void OnUpdate(GameContext context, float deltaTime)
    {
        var input = context.Input;
        if (input.WasActionPressed("menu")) { context.RequestScene("menu"); return; }
        if (input.WasActionPressed("restart")) { context.RequestRestart(); return; }
        UpdateSparks(context, deltaTime);
        if (finished)
        {
            if (input.WasActionPressed("confirm"))
            {
                if (fleet.Count == 0) context.RequestScene(NextScene);
                else context.RequestRestart();
            }
            return;
        }

        var player = context.Entity;
        float axis = (input.IsActionDown("right") ? 1 : 0) - (input.IsActionDown("left") ? 1 : 0);
        float margin = player.Size.X / 2 + 16;
        float x = Math.Clamp(player.Position.X + axis * 385 * deltaTime, margin, context.Scene.Size.X - margin);
        player.Position = new(x, player.Position.Y);
        shield -= deltaTime;
        player.Sprite!.Tint = shield > 0 && (int)(shield * 12) % 2 == 0 ? new(1, 1, 1, 0.3f) : Vector4.One;
        cooldown -= deltaTime;
        if (input.IsActionDown("fire") && cooldown <= 0)
        {
            Fire(context, player.Position - new Vector2(0, 20), new(0, -700));
            cooldown = 0.16f;
        }

        MoveFleet(context, deltaTime);
        UpdateShots(context, deltaTime);
        if (fleet.Count == 0 || lives == 0 || fleet.Any(e => e.Position.Y + e.Size.Y / 2 >= player.Position.Y - player.Size.Y / 2))
        {
            finished = true;
            context.Find(fleet.Count == 0 ? "clear" : "loss")!.Enabled = true;
        }
    }

    private void MoveFleet(GameContext context, float dt)
    {
        if (fleet.Count == 0) return;
        float dx = direction * Speed * (2 - (float)fleet.Count / initialCount) * dt;
        bool turn = fleet.Any(e => dx > 0
            ? e.Position.X + dx + e.Size.X / 2 > context.Scene.Size.X - 24
            : e.Position.X + dx - e.Size.X / 2 < 24);
        if (turn) direction *= -1;
        foreach (var drone in fleet) drone.Position += turn ? new Vector2(0, 14) : new Vector2(dx, 0);

        incoming -= dt;
        if (incoming > 0) return;
        incoming = FireInterval;
        var origin = fleet[volley++ * 5 % fleet.Count].Position;
        float aim = Math.Clamp((context.Entity.Position.X - origin.X) * 0.7f, -120, 120);
        Fire(context, origin, new(aim, ShotSpeed));
    }

    private void Fire(GameContext context, Vector2 origin, Vector2 velocity)
    {
        bool friendly = velocity.Y < 0;
        var shot = context.CreateEntity(friendly ? "Pulse" : "Flare");
        shot.Position = origin;
        shot.Size = friendly ? new(6, 20) : new(10, 16);
        shot.Sprite = new() { Layer = 3, AssetPath = friendly ? "Assets/Pulse.png" : "Assets/Flare.png" };
        shots.Add((shot, velocity));
    }

    private static bool Hit(Entity2D shot, Entity2D target)
    {
        var distance = Vector2.Abs(shot.Position - target.Position);
        var bounds = (shot.Size + target.Size * 0.8f) / 2;
        return distance.X <= bounds.X && distance.Y <= bounds.Y;
    }

    private void UpdateShots(GameContext context, float dt)
    {
        for (int i = shots.Count - 1; i >= 0; i--)
        {
            var (shot, velocity) = shots[i];
            shot.Position += velocity * dt;
            if (velocity.Y < 0 && fleet.Find(e => Hit(shot, e)) is { } drone)
            {
                Burst(context, drone.Position);
                drone.Enabled = false;
                fleet.Remove(drone);
            }
            else if (velocity.Y > 0 && shield <= 0 && Hit(shot, context.Entity))
            {
                Burst(context, context.Entity.Position);
                context.Find($"life-{lives}")!.Enabled = false;
                lives--;
                shield = 1.35f;
            }
            else if (shot.Position.Y > 48 && shot.Position.Y < context.Scene.Size.Y - 44) continue;
            context.DestroyEntity(shot.Id);
            shots.RemoveAt(i);
        }
    }

    private void Burst(GameContext context, Vector2 position)
    {
        for (int i = 0; i < 8; i++)
        {
            var spark = context.CreateEntity("Spark");
            spark.Position = position;
            spark.Size = new(5);
            spark.Sprite = new() { Layer = 4, Tint = new(1, 0.72f, 0.36f, 1) };
            sparks.Add((spark, new Vector2(MathF.Cos(i * MathF.Tau / 8), MathF.Sin(i * MathF.Tau / 8)) * 120));
        }
    }

    private void UpdateSparks(GameContext context, float dt)
    {
        for (int i = sparks.Count - 1; i >= 0; i--)
        {
            var (spark, velocity) = sparks[i];
            spark.Position += velocity * dt;
            spark.Size -= new Vector2(18 * dt);
            if (spark.Size.X > 0) continue;
            context.DestroyEntity(spark.Id);
            sparks.RemoveAt(i);
        }
    }
}
