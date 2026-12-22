using System.Numerics;
using Engine2D.Core;

[GameScript("relay.menu")]
public sealed class FlightDeck : IGameScript
{
    private int selected;
    private Vector2? lastPointer;

    public void OnUpdate(GameContext context, float deltaTime)
    {
        var input = context.Input;
        if (input.WasActionPressed("up")) selected = (selected + 2) % 3;
        if (input.WasActionPressed("down")) selected = (selected + 1) % 3;

        var pointer = input.Pointer;
        for (int i = 0; i < 3; i++)
        {
            string id = $"level{i + 1}";
            var option = context.Find(id)!;
            bool over = pointer.WorldPosition is Vector2 point &&
                Math.Abs(point.X - option.Position.X) <= option.Size.X / 2 &&
                Math.Abs(point.Y - option.Position.Y) <= option.Size.Y / 2;
            if (over && pointer.WorldPosition != lastPointer) selected = i;
            if (input.WasActionPressed(id) || (over && pointer.WasPressed(PointerButton2D.Left)))
            {
                context.RequestScene(id);
                return;
            }
        }
        lastPointer = pointer.WorldPosition;
        string choice = $"level{selected + 1}";
        context.Entity.Position = context.Find(choice)!.Position;
        if (input.WasActionPressed("confirm")) context.RequestScene(choice);
    }
}
