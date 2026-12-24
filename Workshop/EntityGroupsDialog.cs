using Engine2D.Core;

namespace Workshop;

internal sealed class EntityGroupsDialog : Form
{
    private sealed record Row(Entity2D Item)
    {
        public override string ToString() => $"{Item.Name}  ·  {Item.Id}";
    }

    public EntityGroupsDialog(EditorSession doc)
    {
        Text = "Entity Groups";
        var fields = new FormFields(this);
        ClientSize = new Size(560, 420);
        var groups = fields.Add("Find group", new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList });
        groups.Items.Add("All entities");
        groups.Items.AddRange(doc.Scene.Entities.SelectMany(e => e.Groups)
            .Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.OrdinalIgnoreCase).ToArray());
        var members = fields.Add("Members", new ListBox { Height = 170, HorizontalScrollbar = true, IntegralHeight = false });
        var names = fields.Add("Groups / tags", new TextBox { PlaceholderText = "drones, enemies" });
        var original = doc.Selected;
        members.SelectedIndexChanged += (_, _) =>
        {
            names.Text = members.SelectedItem is Row row ? string.Join(", ", row.Item.Groups) : "";
        };
        groups.SelectedIndexChanged += (_, _) =>
        {
            members.Items.Clear();
            var entities = groups.SelectedIndex == 0 ? doc.Scene.Entities : doc.Scene.InGroup((string)groups.SelectedItem!);
            foreach (var entity in entities) members.Items.Add(new Row(entity));
            if (original != null) members.SelectedItem = new Row(original);
            if (members.SelectedIndex == -1 && members.Items.Count > 0) members.SelectedIndex = 0;
        };
        groups.SelectedIndex = 0;
        fields.Finish("Select a member, then enter its groups separated by commas. Clear the field to remove all groups. Apply selects the member in Hierarchy.", "Apply", () =>
        {
            if (members.SelectedItem is not Row row) throw new ArgumentException("Select an entity.");
            doc.SelectedId = row.Item.Id;
            doc.SetGroups(names.Text.Split(','));
        });
    }
}
