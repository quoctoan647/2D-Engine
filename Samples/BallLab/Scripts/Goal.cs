using Engine2D.Core;

[GameScript("lab.goal")]
public sealed class Goal : IGameScript
{
    public void OnUpdate(GameContext context, float deltaTime)
    {
        if (context.GetTriggerOverlaps().Contains("ball"))
            context.SetStatusText("You win! Use the configured restart action.");
    }
}
