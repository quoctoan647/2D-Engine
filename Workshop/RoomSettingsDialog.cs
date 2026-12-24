using System.Numerics;
using Engine2D.Core;

namespace Workshop;

internal sealed record RoomSettings(string Name, Vector2 Size, Vector2 Gravity, float PixelsPerMeter,
    float FixedStepSeconds, int Substeps)
{
    public static RoomSettings Read(Scene2D scene) => new(scene.Name, scene.Size, scene.Physics.Gravity,
        scene.Physics.PixelsPerMeter, scene.Physics.FixedStepSeconds, scene.Physics.Substeps);

    public void Apply(Scene2D scene)
    {
        scene.Name = Name;
        scene.Size = Size;
        scene.Physics.Gravity = Gravity;
        scene.Physics.PixelsPerMeter = PixelsPerMeter;
        scene.Physics.FixedStepSeconds = FixedStepSeconds;
        scene.Physics.Substeps = Substeps;
    }

    public void Validate()
    {
        var test = new Scene2D();
        Apply(test);
        if (test.Validate().FirstOrDefault() is { } error) throw new ArgumentException(error);
    }
}

internal sealed class RoomSettingsDialog : Form
{
    public RoomSettings Value { get; private set; }

    public RoomSettingsDialog(Scene2D scene)
    {
        Value = RoomSettings.Read(scene);
        Text = "Scene Settings";
        var fields = new FormFields(this);
        ClientSize = new Size(490, 470);
        var name = fields.Add("Scene name", new TextBox { Text = scene.Name });
        var width = fields.Number("Room width (px)", scene.Size.X);
        var height = fields.Number("Room height (px)", scene.Size.Y);
        var gx = fields.Number("Gravity X (px/s²)", Value.Gravity.X);
        var gy = fields.Number("Gravity Y (px/s²)", Value.Gravity.Y);
        var ppm = fields.Number("Pixels per meter", Value.PixelsPerMeter);
        var step = fields.Number("Fixed step (seconds)", Value.FixedStepSeconds, 9);
        var substeps = fields.Number("Substeps", Value.Substeps, 0);
        fields.Finish("Room size sets world dimensions. The window size and camera zoom are separate settings.", "Apply", () =>
        {
            Value = new(name.Text.Trim(), new((float)width.Value, (float)height.Value), new((float)gx.Value, (float)gy.Value),
                (float)ppm.Value, (float)step.Value, (int)substeps.Value);
            Value.Validate();
        });
    }
}
