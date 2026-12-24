using System.Numerics;
using Engine2D.Core;

[GameScript("relay.squadron")]
public sealed class Squadron : IGameScript
{
    [SceneProperty(ReferenceKind = ScenePropertyReferenceKind.Scene)] public string NextScene { get; set; } = "menu";
    [SceneProperty(ReferenceKind = ScenePropertyReferenceKind.Scene)] public string MenuScene { get; set; } = "menu";
    [SceneProperty(Min = 1)] public float Speed { get; set; } = 60;
    [SceneProperty(Min = 0.1)] public float FireInterval { get; set; } = 1.5f;
    [SceneProperty(Min = 1)] public float ShotSpeed { get; set; } = 175;
    [SceneProperty(DisplayName = "Drone group")] public string DroneGroup { get; set; } = "drones";
    [SceneProperty(DisplayName = "Include legacy drone sprites", Description = "Turn off to identify enemies only by group.")]
    public bool IncludeLegacySprites { get; set; } = true;
    [SceneProperty(DisplayName = "Drone 1 texture", ReferenceKind = ScenePropertyReferenceKind.Asset)] public string DroneTexture1 { get; set; } = "Assets/Drone1.png";
    [SceneProperty(DisplayName = "Drone 2 texture", ReferenceKind = ScenePropertyReferenceKind.Asset)] public string DroneTexture2 { get; set; } = "Assets/Drone2.png";
    [SceneProperty(DisplayName = "Drone 3 texture", ReferenceKind = ScenePropertyReferenceKind.Asset)] public string DroneTexture3 { get; set; } = "Assets/Drone3.png";
    [SceneProperty(DisplayName = "Loss indicator", ReferenceKind = ScenePropertyReferenceKind.Entity)] public string LossIndicatorId { get; set; } = "loss";
    [SceneProperty(DisplayName = "Clear indicator", ReferenceKind = ScenePropertyReferenceKind.Entity)] public string ClearIndicatorId { get; set; } = "clear";
    [SceneProperty(DisplayName = "Life 3 indicator", ReferenceKind = ScenePropertyReferenceKind.Entity)] public string Life3IndicatorId { get; set; } = "life-3";
    [SceneProperty(DisplayName = "Life 2 indicator", ReferenceKind = ScenePropertyReferenceKind.Entity)] public string Life2IndicatorId { get; set; } = "life-2";
    [SceneProperty(DisplayName = "Life 1 indicator", ReferenceKind = ScenePropertyReferenceKind.Entity)] public string Life1IndicatorId { get; set; } = "life-1";
    [SceneProperty(DisplayName = "Left action", ReferenceKind = ScenePropertyReferenceKind.InputAction)] public string LeftAction { get; set; } = "left";
    [SceneProperty(DisplayName = "Right action", ReferenceKind = ScenePropertyReferenceKind.InputAction)] public string RightAction { get; set; } = "right";
    [SceneProperty(DisplayName = "Fire action", ReferenceKind = ScenePropertyReferenceKind.InputAction)] public string FireAction { get; set; } = "fire";
    [SceneProperty(DisplayName = "Menu action", ReferenceKind = ScenePropertyReferenceKind.InputAction)] public string MenuAction { get; set; } = "menu";
    [SceneProperty(DisplayName = "Restart action", ReferenceKind = ScenePropertyReferenceKind.InputAction)] public string RestartAction { get; set; } = "restart";
    [SceneProperty(DisplayName = "Confirm action", ReferenceKind = ScenePropertyReferenceKind.InputAction)] public string ConfirmAction { get; set; } = "confirm";
    [SceneProperty(DisplayName = "Friendly projectile", ReferenceKind = ScenePropertyReferenceKind.Asset)] public string FriendlyProjectile { get; set; } = "Assets/Pulse.png";
    [SceneProperty(DisplayName = "Enemy projectile", ReferenceKind = ScenePropertyReferenceKind.Asset)] public string EnemyProjectile { get; set; } = "Assets/Flare.png";

    private readonly List<Entity2D> fleet = [];
    private readonly List<(Entity2D Shot, Vector2 Velocity)> shots = [];
    private readonly List<(Entity2D Spark, Vector2 Velocity)> sparks = [];
    private int direction = 1, lives = 3, volley, initialCount;
    private float cooldown, incoming, shield;
    private bool finished;

    public void OnStart(GameContext context)
    {
        fleet.AddRange(context.Scene.Entities.Where(e => e != context.Entity && IsDrone(e)));
        initialCount = fleet.Count;
        incoming = FireInterval;
    }

    public bool IsDrone(Entity2D entity)
    {
        if (!entity.Enabled) return false;
        if (entity.Groups.Contains(DroneGroup, StringComparer.OrdinalIgnoreCase)) return true;
        if (!IncludeLegacySprites) return false;
        string? asset = entity.Sprite?.AssetPath;
        return !string.IsNullOrWhiteSpace(asset) &&
            new[] { DroneTexture1, DroneTexture2, DroneTexture3 }.Any(configured =>
                !string.IsNullOrWhiteSpace(configured) &&
                string.Equals(asset.Replace('\\', '/'), configured.Replace('\\', '/'),
                    StringComparison.OrdinalIgnoreCase));
    }

    public void OnUpdate(GameContext context, float deltaTime)
    {
        var input = context.Input;
        if (Pressed(input, MenuAction)) { RequestScene(context, MenuScene); return; }
        if (Pressed(input, RestartAction)) { context.RequestRestart(); return; }
        UpdateSparks(context, deltaTime);
        if (finished)
        {
            if (Pressed(input, ConfirmAction))
            {
                if (fleet.Count == 0) RequestScene(context, NextScene);
                else context.RequestRestart();
            }
            return;
        }

        var player = context.Entity;
        float axis = (Down(input, RightAction) ? 1 : 0) - (Down(input, LeftAction) ? 1 : 0);
        float margin = player.Size.X / 2 + 16;
        float x = Math.Clamp(player.Position.X + axis * 385 * deltaTime, margin, context.Scene.Size.X - margin);
        player.Position = new(x, player.Position.Y);
        shield -= deltaTime;
        if (player.Sprite is { } sprite)
            sprite.Tint = shield > 0 && (int)(shield * 12) % 2 == 0 ? new(1, 1, 1, 0.3f) : Vector4.One;
        cooldown -= deltaTime;
        if (Down(input, FireAction) && cooldown <= 0)
        {
            Fire(context, player.Position - new Vector2(0, 20), new(0, -700));
            cooldown = 0.16f;
        }

        MoveFleet(context, deltaTime);
        UpdateShots(context, deltaTime);
        if (fleet.Count == 0 || lives == 0 || fleet.Any(e => e.Position.Y + e.Size.Y / 2 >= player.Position.Y - player.Size.Y / 2))
        {
            finished = true;
            SetEnabled(context, fleet.Count == 0 ? ClearIndicatorId : LossIndicatorId, true);
        }
    }

    private static bool Down(InputSnapshot input, string action) =>
        !string.IsNullOrWhiteSpace(action) && input.IsActionDown(action);

    private static bool Pressed(InputSnapshot input, string action) =>
        !string.IsNullOrWhiteSpace(action) && input.WasActionPressed(action);

    private static void RequestScene(GameContext context, string sceneId)
    {
        if (!string.IsNullOrWhiteSpace(sceneId)) context.RequestScene(sceneId);
    }

    private static void SetEnabled(GameContext context, string entityId, bool enabled)
    {
        if (!string.IsNullOrWhiteSpace(entityId) && context.Find(entityId) is { } entity)
            entity.Enabled = enabled;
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
        // A stride of five would skip four in five shooters in a 30-ship fleet.
        int stride = fleet.Count % 5 == 0 ? 1 : 5;
        Entity2D origin = fleet[volley++ * stride % fleet.Count];
        float aim = Math.Clamp((context.Entity.Position.X - origin.Position.X) * 0.7f, -120, 120);
        Fire(context, origin.Position, new(aim, ShotSpeed));
    }

    private void Fire(GameContext context, Vector2 origin, Vector2 velocity)
    {
        bool friendly = velocity.Y < 0;
        var shot = context.CreateEntity(friendly ? "Pulse" : "Flare");
        shot.Position = origin;
        shot.Size = friendly ? new(6, 20) : new(10, 16);
        shot.Sprite = new() { Layer = 3, AssetPath = friendly ? FriendlyProjectile : EnemyProjectile };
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
                string lifeIndicator = lives switch
                {
                    3 => Life3IndicatorId,
                    2 => Life2IndicatorId,
                    1 => Life1IndicatorId,
                    _ => ""
                };
                SetEnabled(context, lifeIndicator, false);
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
