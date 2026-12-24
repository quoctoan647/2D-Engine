using System.Text.Json;
using Engine2D.Core;

namespace Workshop;

internal sealed class SceneButtonDialog : Form
{
    private readonly Entity2D button = new() { Name = "Scene Button", Size = new(200, 48), Sprite = new() { Layer = 10 } };
    public Entity2D CreateButton() => button;

    public SceneButtonDialog(EditorSession session)
    {
        Text = "Create Scene Button";
        var fields = new FormFields(this);
        var id = fields.Add("Entity ID", new TextBox { PlaceholderText = "Leave blank to generate" });
        var name = fields.Add("Name", new TextBox { Text = button.Name });
        var scenes = session.Workspace.Settings.Scenes;
        ComboBox Pick(string label, IEnumerable<string> options)
        {
            var picker = fields.Add(label, new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList });
            picker.Items.AddRange(options.Cast<object>().ToArray());
            picker.SelectedIndex = 0;
            return picker;
        }
        var scene = Pick("Destination", scenes.Select(s => $"{s.Name} ({s.Id})"));
        var actions = session.Workspace.Settings.InputActions.Keys.ToList();
        var action = Pick("Input action", actions.Prepend("(No shortcut)"));
        var images = new AssetLibrary(session).ListAssets().Where(a => a.IsImage).Select(a => a.RelativePath).ToList();
        var sprite = Pick("Image", images.Prepend("(Solid color)"));
        var order = fields.Number("Navigation order", session.Scene.Entities.Count(e => e.Script?.TypeId == "engine2d.scene-button"), 0);
        order.Minimum = 0;
        order.Maximum = 999;
        fields.Finish("Move the button in Scene. Use Script Properties to change its destination, input or selection marker.", "Create", () =>
        {
            if (string.IsNullOrWhiteSpace(name.Text)) throw new ArgumentException("Enter a button name.");
            if (!string.IsNullOrWhiteSpace(id.Text)) button.Id = id.Text.Trim();
            if (session.Scene.Entities.Any(e => e.Id == button.Id)) throw new ArgumentException("Choose a unique ID.");
            button.Name = name.Text.Trim();
            button.Position = session.Scene.Size / 2;
            button.Sprite!.AssetPath = sprite.SelectedIndex == 0 ? "" : images[sprite.SelectedIndex - 1];
            button.Script = new()
            {
                TypeId = "engine2d.scene-button",
                Properties = new()
                {
                    ["targetSceneId"] = JsonSerializer.SerializeToElement(scenes[scene.SelectedIndex].Id),
                    ["inputActionName"] = JsonSerializer.SerializeToElement(action.SelectedIndex == 0 ? "" : actions[action.SelectedIndex - 1]),
                    ["navigationOrder"] = JsonSerializer.SerializeToElement((int)order.Value)
                }
            };
        });
    }
}
