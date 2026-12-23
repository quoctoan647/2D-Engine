using Engine2D.Core;
[GameScript("lab.goal")]

public sealed class Goal:IGameScript
{
    public static bool Won { get; private set; }

    public void OnStart(GameContext context)
    {
        Won = false;
    }

    public void OnStop(GameContext context)
    {
        Won = false;
    }

    public void OnUpdate(GameContext context, float deltaTime)
    {
        if (context.GetTriggerOverlaps().Contains("ball"))
            Won = true;
    }
}