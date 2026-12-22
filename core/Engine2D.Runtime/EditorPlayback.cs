using Engine2D.Core;

namespace Engine2D.Runtime;

// The pipe reader never touches the session. Its owner thread applies one command per frame.
internal sealed class EditorPlayback
{
    private Task<string?> pending = Task.Run(Console.ReadLine);
    private bool paused;
    private bool step;

    public bool Poll()
    {
        if (!pending.IsCompleted) return true;
        string? command = pending.GetAwaiter().GetResult();
        if (command is null or "stop") return false;
        pending = Task.Run(Console.ReadLine);
        switch (command)
        {
            case "pause":
                paused = true;
                Reply("paused");
                break;
            case "resume":
                paused = step = false;
                Reply("running");
                break;
            case "step" when paused:
                step = true;
                break;
        }
        return true;
    }

    public void Update(GameSession2D session, float elapsed, InputSnapshot input)
    {
        if (!paused) session.Advance(elapsed, input);
        else if (step)
        {
            session.StepOnce(input);
            step = false;
            Reply("stepped");
        }
    }

    public static void Reply(string state) => Console.WriteLine($"ENGINE2D {state}");
}
