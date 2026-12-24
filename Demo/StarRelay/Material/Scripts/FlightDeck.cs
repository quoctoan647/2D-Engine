using System.Numerics;
using Engine2D.Core;

[GameScript("relay.flight-deck")]
public sealed class FlightDeck : ISceneScript
{
    [SceneProperty(DisplayName = "Button", ReferenceKind = ScenePropertyReferenceKind.Entity)]
    public string ButtonId { get; set; } = "";

    [SceneProperty(DisplayName = "Hover offset X", Description = "Horizontal shift in scene units.")]
    public float HoverOffsetX { get; set; } = 20;

    private Entity2D? button;
    private Vector2 origin;

    public void OnEnter(SceneContext context)
    {
        button = context.Find(ButtonId);
        if (button != null) origin = button.Position;
    }

    public void OnUpdate(SceneContext context, float deltaTime)
    {
        if (button == null) return;

        // Always test the original rectangle so the left edge cannot flicker.
        button.Position = origin;
        var pointer = context.Input.Pointer;
        if (!button.Enabled || pointer.WorldPosition is not Vector2 point) return;

        // SceneButton processes clicks after this scene script, at the original position.
        if (pointer.WasPressed(PointerButton2D.Left)) return;

        Vector2 local = button.InverseTransformPoint(point);
        Vector2 half = button.Size / 2;
        if (MathF.Abs(local.X) <= half.X && MathF.Abs(local.Y) <= half.Y)
            button.Position = origin + new Vector2(HoverOffsetX, 0);
    }

    public void OnExit(SceneContext context)
    {
        if (button != null) button.Position = origin;
    }
}
