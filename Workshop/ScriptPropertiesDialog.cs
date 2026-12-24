using System.Numerics;
using System.Text.Json;
using Engine2D.Core;

namespace Workshop;

/// <summary>Edits the serialized, exported properties of one attached script.</summary>
internal sealed class ScriptPropertiesDialog : Form
{
    private sealed record Choice(string Value, string Label)
    {
        public override string ToString() => Label;
    }
    private readonly IReadOnlyList<ScenePropertyDescriptor> descriptors;
    private readonly string[] unknown;
    private readonly ToolTip help = new();
    private readonly Dictionary<string, CheckBox> use = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Control> editors = new(StringComparer.Ordinal);
    private readonly Dictionary<string, CheckBox> nullValues = new(StringComparer.Ordinal);

    public Dictionary<string, JsonElement>? Values { get; private set; }

    public ScriptPropertiesDialog(string title, IReadOnlyList<ScenePropertyDescriptor> properties,
        IReadOnlyDictionary<string, JsonElement> current,
        Engine2D.Runtime.Engine2DProjectSettings settings, Scene2D scene, string assetRoot)
    {
        descriptors = properties;
        unknown = current.Keys.Except(properties.Select(p => p.Name), StringComparer.Ordinal).ToArray();
        Text = $"Script Properties - {title}";
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        FormBorderStyle = FormBorderStyle.Sizable;
        MinimumSize = new Size(540, 360);
        Size = new Size(700, Math.Min(780, 190 + properties.Count * 68));
        AutoScaleMode = AutoScaleMode.Dpi;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            ColumnCount = 3,
            Padding = new Padding(12)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Controls.Add(layout);

        foreach (ScenePropertyDescriptor descriptor in properties)
        {
            layout.RowCount++;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute,
                descriptor.PropertyType == typeof(Vector4) ? 88 : descriptor.PropertyType == typeof(Vector2) ? 66 : 54));
            var name = new Label
            {
                Text = descriptor.DisplayName,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Dock = DockStyle.Fill
            };
            var enabled = new CheckBox
            {
                Text = "Override",
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Tag = descriptor.Name
            };
            bool hasValue = current.TryGetValue(descriptor.Name, out JsonElement value);
            string? currentString = hasValue && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
            Control editor = CreateEditor(descriptor, settings, scene, assetRoot, currentString);
            editor.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            editor.Enabled = hasValue && value.ValueKind != JsonValueKind.Null;
            help.SetToolTip(name, descriptor.Description ?? descriptor.Name);
            help.SetToolTip(enabled, "Clear Override to restore the C# default.");
            name.AccessibleDescription = descriptor.Description;
            enabled.Checked = hasValue;
            bool setNull = hasValue && value.ValueKind == JsonValueKind.Null;
            CheckBox? nullCheck = null;
            if (descriptor.IsNullable || Nullable.GetUnderlyingType(descriptor.PropertyType) != null)
            {
                nullCheck = new CheckBox { Text = "Null", AutoSize = true, Margin = new Padding(6, 4, 0, 0), Checked = setNull };
                nullCheck.Enabled = enabled.Checked;
                nullCheck.CheckedChanged += (_, _) => editor.Enabled = enabled.Checked && !nullCheck.Checked;
                enabled.CheckedChanged += (_, _) =>
                {
                    nullCheck.Enabled = enabled.Checked;
                    editor.Enabled = enabled.Checked && !nullCheck.Checked;
                };
                nullValues.Add(descriptor.Name, nullCheck);
            }
            if (hasValue && !setNull) ReadValue(editor, descriptor, value);
            else if (!hasValue && descriptor.DefaultValue is { } initial && initial.ValueKind != JsonValueKind.Null)
                ReadValue(editor, descriptor, initial);
            if (nullCheck is null) enabled.CheckedChanged += (_, _) => editor.Enabled = enabled.Checked;
            use.Add(descriptor.Name, enabled);
            editors.Add(descriptor.Name, editor);
            layout.Controls.Add(name, 0, layout.RowCount - 1);
            layout.Controls.Add(enabled, 1, layout.RowCount - 1);
            if (nullCheck is null) layout.Controls.Add(editor, 2, layout.RowCount - 1);
            else
            {
                var row = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
                row.Controls.Add(editor);
                row.Controls.Add(nullCheck);
                layout.Controls.Add(row, 2, layout.RowCount - 1);
            }
        }

        layout.RowCount++;
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 52,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(8, 4, 12, 4)
        };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true };
        var apply = new Button { Text = "Apply", AutoSize = true };
        apply.Click += (_, _) => TryBuildValues();
        buttons.Controls.Add(cancel);
        buttons.Controls.Add(apply);
        Controls.Add(buttons);
        if (unknown.Length > 0)
            Controls.Add(new Label { Dock = DockStyle.Bottom, AutoSize = true, ForeColor = Color.Firebrick,
                Text = $"Unknown properties: {string.Join(", ", unknown)}. Apply to remove them, or Cancel to keep them." });
        AcceptButton = apply;
        CancelButton = cancel;
        Shown += (_, _) => editors.Values.FirstOrDefault(c => c.Enabled)?.Focus();
    }

    private Control CreateEditor(ScenePropertyDescriptor property,
        Engine2D.Runtime.Engine2DProjectSettings settings, Scene2D scene, string assetRoot, string? current)
    {
        Type type = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
        if (type == typeof(bool)) return new CheckBox { Text = "Enabled", AutoSize = true };
        if (property.EnumValues is { Count: > 0 } || property.ReferenceKind != ScenePropertyReferenceKind.None || type.IsEnum)
        {
            var combo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, IntegralHeight = false };
            IEnumerable<Choice> choices = property.ReferenceKind switch
            {
                ScenePropertyReferenceKind.Scene => settings.Scenes.Select(item => new Choice(item.Id, $"{item.Name} ({item.Id})")),
                ScenePropertyReferenceKind.Entity => scene.Entities.Select(item => new Choice(item.Id, $"{item.Name} ({item.Id})")),
                ScenePropertyReferenceKind.InputAction => settings.InputActions.Keys.Select(id => new Choice(id, id)),
                ScenePropertyReferenceKind.Asset => FindAssets(assetRoot, settings.AssetRoot).Select(path => new Choice(path, path)),
                _ => (property.EnumValues ?? Enum.GetNames(type)).Select(name => new Choice(name, name))
            };
            var available = choices.ToArray();
            if (property.ReferenceKind != ScenePropertyReferenceKind.None) combo.Items.Add(new Choice("", "(none)"));
            combo.Items.AddRange(available);
            if (combo.Items.Count > 0) combo.SelectedIndex = 0;
            if (current is not null && available.All(choice => choice.Value != current))
                combo.Items.Add(new Choice(current, $"{current} (missing)"));
            return combo;
        }
        if (type == typeof(Vector2) || type == typeof(Vector4))
        {
            var pair = new TableLayoutPanel { AutoSize = true, ColumnCount = 4, Margin = Padding.Empty };
            pair.ColumnStyles.Add(new(SizeType.AutoSize));
            pair.ColumnStyles.Add(new(SizeType.Percent, 50));
            pair.ColumnStyles.Add(new(SizeType.AutoSize));
            pair.ColumnStyles.Add(new(SizeType.Percent, 50));
            string[] axes = type == typeof(Vector2) ? ["X", "Y"] : ["X", "Y", "Z", "W"];
            foreach (string axis in axes)
            {
                pair.Controls.Add(new Label { Text = axis, AutoSize = true, Padding = new Padding(4, 6, 2, 0) });
                var field = Numeric(property, -1_000_000_000, 1_000_000_000);
                field.Dock = DockStyle.Fill;
                pair.Controls.Add(field);
            }
            return pair;
        }
        if (type == typeof(int) || type == typeof(float) || type == typeof(double))
            return Numeric(property, type == typeof(int) ? int.MinValue : double.MinValue,
                type == typeof(int) ? int.MaxValue : double.MaxValue,
                type == typeof(int) ? 0 : 3);
        return new TextBox();
    }

    private static NumericUpDown Numeric(ScenePropertyDescriptor property, double fallbackMin, double fallbackMax, int decimals = 3)
    {
        decimal min = SafeDecimal(property.Min, fallbackMin);
        decimal max = SafeDecimal(property.Max, fallbackMax);
        if (min >= max) { min = SafeDecimal(fallbackMin, -1_000_000_000); max = SafeDecimal(fallbackMax, 1_000_000_000); }
        return new NumericUpDown
        {
            Minimum = min,
            Maximum = max,
            DecimalPlaces = decimals,
            Increment = decimals == 0 ? 1 : 0.1m,
            ThousandsSeparator = false,
            Width = 102,
            TextAlign = HorizontalAlignment.Right
        };
    }

    private static decimal SafeDecimal(double? value, double fallback) => SafeDecimal(value ?? fallback, fallback);

    private static decimal SafeDecimal(double value, double fallback)
    {
        if (!double.IsFinite(value) || value < (double)decimal.MinValue || value > (double)decimal.MaxValue)
            value = fallback;
        return (decimal)Math.Clamp(value, -1_000_000_000, 1_000_000_000);
    }

    private static void ReadValue(Control editor, ScenePropertyDescriptor descriptor, JsonElement value)
    {
        Type declaredType = descriptor.PropertyType;
        Type type = Nullable.GetUnderlyingType(declaredType) ?? declaredType;
        try
        {
            if (type == typeof(bool) && editor is CheckBox check) check.Checked = value.GetBoolean();
            else if ((descriptor.EnumValues is not null || descriptor.ReferenceKind != ScenePropertyReferenceKind.None ||
                      type.IsEnum) && editor is ComboBox combo)
            {
                string? text = value.ValueKind == JsonValueKind.String ? value.GetString() : Enum.GetName(type, value.GetInt32());
                combo.SelectedItem = combo.Items.Cast<object>().FirstOrDefault(item =>
                    item is Choice choice ? string.Equals(choice.Value, text, type.IsEnum || descriptor.EnumValues != null
                        ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal) : (string)item == text);
            }
            else if ((type == typeof(Vector2) || type == typeof(Vector4)) && editor is TableLayoutPanel pair)
            {
                var values = pair.Controls.OfType<NumericUpDown>().ToArray();
                string[] axes = type == typeof(Vector2) ? ["x", "y"] : ["x", "y", "z", "w"];
                for (int index = 0; index < axes.Length; index++)
                    values[index].Value = Clamp(values[index], value.GetProperty(axes[index]).GetDecimal());
            }
            else if (editor is NumericUpDown numeric)
                numeric.Value = Clamp(numeric, value.GetDecimal());
            else if (editor is TextBox text)
                text.Text = value.ValueKind == JsonValueKind.String ? value.GetString() ?? "" : value.GetRawText();
        }
        catch (Exception exception) when (exception is InvalidOperationException or FormatException or OverflowException or KeyNotFoundException)
        {
            throw new InvalidDataException($"Cannot display the stored value for '{declaredType.Name}'.", exception);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) help.Dispose();
        base.Dispose(disposing);
    }

    private static decimal Clamp(NumericUpDown editor, decimal value) =>
        Math.Clamp(value, editor.Minimum, editor.Maximum);

    private void TryBuildValues()
    {
        try
        {
            Dictionary<string, JsonElement> values = new(StringComparer.Ordinal);
            foreach (ScenePropertyDescriptor property in descriptors)
            {
                if (!use[property.Name].Checked) continue;
                Control editor = editors[property.Name];
                Type type = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
                if (nullValues.TryGetValue(property.Name, out CheckBox? nullCheck) && nullCheck.Checked)
                {
                    using JsonDocument nullDocument = JsonDocument.Parse("null");
                    values.Add(property.Name, nullDocument.RootElement.Clone());
                    continue;
                }
                object value = type == typeof(bool) ? ((CheckBox)editor).Checked :
                    type.IsEnum ? Enum.Parse(type, (string?)((ComboBox)editor).SelectedItem
                        ?? throw new InvalidDataException($"Choose a value for '{property.DisplayName}'.")) :
                    property.EnumValues is { Count: > 0 } || property.ReferenceKind != ScenePropertyReferenceKind.None
                        ? Selected((ComboBox)editor, property) :
                    type == typeof(Vector2) ? ReadVector((TableLayoutPanel)editor) :
                    type == typeof(Vector4) ? ReadVector4((TableLayoutPanel)editor) :
                    type == typeof(int) ? decimal.ToInt32(((NumericUpDown)editor).Value) :
                    type == typeof(float) ? decimal.ToSingle(((NumericUpDown)editor).Value) :
                    type == typeof(double) ? decimal.ToDouble(((NumericUpDown)editor).Value) :
                    ((TextBox)editor).Text;
                values.Add(property.Name, ScriptPropertyBinder.SerializeValue(value, type));
            }
            Values = values;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception exception) when (exception is InvalidDataException or ArgumentException or OverflowException)
        {
            MessageBox.Show(this, exception.Message, "Invalid script property", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static Vector2 ReadVector(TableLayoutPanel panel)
    {
        NumericUpDown[] values = panel.Controls.OfType<NumericUpDown>().ToArray();
        return new Vector2(decimal.ToSingle(values[0].Value), decimal.ToSingle(values[1].Value));
    }

    private static Vector4 ReadVector4(TableLayoutPanel panel)
    {
        NumericUpDown[] values = panel.Controls.OfType<NumericUpDown>().ToArray();
        return new Vector4(decimal.ToSingle(values[0].Value), decimal.ToSingle(values[1].Value),
            decimal.ToSingle(values[2].Value), decimal.ToSingle(values[3].Value));
    }

    private static string Selected(ComboBox combo, ScenePropertyDescriptor property) =>
        combo.SelectedItem switch
        {
            Choice choice when choice.Value.Length > 0 || property.ReferenceKind != ScenePropertyReferenceKind.None => choice.Value,
            string value => value,
            _ => throw new InvalidDataException($"Choose a value for '{property.DisplayName}'.")
        };

    private static IEnumerable<string> FindAssets(string assetRoot, string relativeRoot)
    {
        if (!Directory.Exists(assetRoot)) yield break;
        var pending = new Stack<string>();
        pending.Push(assetRoot);
        while (pending.TryPop(out string? directory))
        {
            foreach (string child in Directory.EnumerateDirectories(directory))
                if ((File.GetAttributes(child) & FileAttributes.ReparsePoint) == 0) pending.Push(child);
            foreach (string file in Directory.EnumerateFiles(directory, "*.png"))
                if ((File.GetAttributes(file) & FileAttributes.ReparsePoint) == 0)
                    yield return Path.Combine(relativeRoot, Path.GetRelativePath(assetRoot, file)).Replace('\\', '/');
        }
    }

}
