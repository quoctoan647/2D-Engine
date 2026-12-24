using System.Text.Json;
using Engine2D.Core;

namespace Workshop;

public sealed partial class EditorSession
{
    private sealed record GroupsChange(Entity2D Item, string[] From, string[] To) : Change;
    private sealed record ReferenceEdit(ScriptComponent Script, string Key, JsonElement? Previous);
    private sealed record RenameChange(Entity2D Item, string From, string To, List<ReferenceEdit> References) : Change;

    public void SetGroups(IEnumerable<string> names)
    {
        var item = Selected ?? throw new InvalidOperationException("Select an entity.");
        var next = names.Select(name => name.Trim()).Where(name => name.Length != 0)
            .Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        if (item.Groups.SequenceEqual(next)) return;
        undo.Push(new GroupsChange(item, [.. item.Groups], next));
        item.Groups = [.. next];
        redo.Clear();
        Dirty = true;
    }

    internal void RenameSelected(string newId, IReadOnlyList<ScriptMetadataEntry> scripts)
    {
        var item = Selected ?? throw new InvalidOperationException("Select an entity.");
        if (item.Id == newId) return;
        var edits = new List<ReferenceEdit>();
        void Inspect(ScriptComponent? script, bool isScene)
        {
            if (script == null) return;
            var entry = scripts.SingleOrDefault(s => s.TypeId == script.TypeId && s.IsScene == isScene)
                ?? throw new InvalidOperationException($"Cannot check '{script.TypeId}'. Resolve the missing script before renaming.");
            foreach (var property in entry.Properties.Where(p => p.ReferenceKind == ScenePropertyReferenceKind.Entity))
            {
                bool overridden = script.Properties.TryGetValue(property.Name, out var stored);
                var effective = overridden ? stored : property.DefaultValue;
                if (effective is { ValueKind: JsonValueKind.String } value && value.GetString() == item.Id)
                    edits.Add(new(script, property.Name, overridden ? stored : null));
            }
        }

        Inspect(Scene.Script, true);
        foreach (var owner in Scene.Entities) Inspect(owner.Script, false);
        var change = new RenameChange(item, item.Id, newId, edits);
        ApplyRename(change, true);
        undo.Push(change);
        redo.Clear();
        Dirty = true;
    }

    private void ApplyRename(RenameChange change, bool forward)
    {
        string id = forward ? change.To : change.From;
        var value = JsonSerializer.SerializeToElement(id);
        Scene.RenameEntity(change.Item, id);
        foreach (var edit in change.References)
        {
            if (forward) edit.Script.Properties[edit.Key] = value;
            else if (edit.Previous is { } previous) edit.Script.Properties[edit.Key] = previous;
            else edit.Script.Properties.Remove(edit.Key);
        }
        SelectedId = id;
    }
}
