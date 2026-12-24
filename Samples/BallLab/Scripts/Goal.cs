using Engine2D.Core;

[GameScript("lab.goal")]
public sealed class Goal : IGameScript
{
    [SceneProperty(DisplayName = "Ball", ReferenceKind = ScenePropertyReferenceKind.Entity)]
    public string BallId { get; set; } = "ball";

    public void OnUpdate(GameContext context, float deltaTime)
    {
        if (context.GetTriggerOverlaps().Contains(BallId))
            context.SetStatusText("You win! Use the configured restart action.");
    }
}
