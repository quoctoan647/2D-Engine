namespace Workshop;

internal sealed class FormFields
{
    private readonly Form owner;
    private readonly TableLayoutPanel table = new()
    {
        Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2, Padding = new Padding(12)
    };

    public FormFields(Form owner)
    {
        this.owner = owner;
        owner.StartPosition = FormStartPosition.CenterParent;
        owner.AutoScroll = true;
        owner.ShowInTaskbar = false;
        owner.MinimizeBox = false;
        owner.ClientSize = new Size(470, 410);
        owner.MinimumSize = new Size(400, 270);
        table.ColumnStyles.Add(new(SizeType.AutoSize));
        table.ColumnStyles.Add(new(SizeType.Percent, 100));
        owner.Controls.Add(table);
    }

    public T Add<T>(string label, T field) where T : Control
    {
        int row = table.RowCount++;
        table.Controls.Add(new Label { AutoSize = true, Text = label, Anchor = AnchorStyles.Left }, 0, row);
        field.Dock = DockStyle.Fill;
        field.Margin = new Padding(8, 5, 4, 5);
        table.Controls.Add(field, 1, row);
        return field;
    }

    public NumericUpDown Number(string title, float value, int precision = 3) => Add(title, new NumericUpDown
    {
        Minimum = -1000000000, Maximum = 1000000000, DecimalPlaces = precision,
        Increment = precision > 3 ? .001m : 1, Value = (decimal)value
    });

    public void Finish(string hint, string action, Action validate)
    {
        var note = new Label { Text = hint, AutoSize = true, MaximumSize = new Size(420, 0), Padding = new Padding(0, 8, 0, 8) };
        table.Controls.Add(note, 0, table.RowCount++);
        table.SetColumnSpan(note, 2);
        var buttons = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill, AutoSize = true };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true };
        var ok = new Button { Text = action, AutoSize = true };
        ok.Click += (_, _) =>
        {
            try { validate(); owner.DialogResult = DialogResult.OK; }
            catch (Exception ex) when (ex is ArgumentException or InvalidDataException or IOException or UnauthorizedAccessException)
            { note.ForeColor = Color.Firebrick; note.Text = ex.Message; }
        };
        buttons.Controls.AddRange([cancel, ok]);
        table.Controls.Add(buttons, 0, table.RowCount++);
        table.SetColumnSpan(buttons, 2);
        owner.CancelButton = cancel;
        owner.AcceptButton = ok;
    }
}
