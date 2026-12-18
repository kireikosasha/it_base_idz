namespace Idz.App.Views;

internal sealed class PromptDialog : Form
{
    private readonly TextBox[] _fields;

    public PromptDialog(string title, string[] labels, string ok, string cancel)
    {
        Text = title;
        Font = new Font("Segoe UI", 10F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96F, 96F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = MaximizeBox = ShowInTaskbar = false;
        ClientSize = new Size(440, 72 + 36 * labels.Length);
        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(12) };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        _fields = labels.Select(_ => new TextBox { Dock = DockStyle.Fill }).ToArray();
        foreach (var (label, field) in labels.Zip(_fields))
        {
            grid.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 6, 12, 3) }, 0, grid.RowCount);
            grid.Controls.Add(field, 1, grid.RowCount++);
        }

        var okButton = new Button { Text = ok, DialogResult = DialogResult.OK, AutoSize = true };
        var cancelButton = new Button { Text = cancel, DialogResult = DialogResult.Cancel, AutoSize = true };
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.RightToLeft, AutoSize = true, Padding = new Padding(9, 0, 9, 6) };
        buttons.Controls.AddRange(new Control[] { cancelButton, okButton });
        Controls.AddRange(new Control[] { grid, buttons });
        (AcceptButton, CancelButton) = (okButton, cancelButton);
    }

    public string[] Values => _fields.Select(field => field.Text).ToArray();
}
