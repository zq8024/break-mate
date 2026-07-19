using BreakMate.Core.Localization;

namespace BreakMate.App.Forms;

/// <summary>A small modal "About" dialog: app name, version, and a short description.</summary>
internal sealed class AboutForm : Form
{
    private Font? _nameFont;

    public AboutForm(ILocalizationService loc, string version)
    {
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        // Opened from the tray with no owner window, so center on the screen (not the parent).
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(500, 320);
        Text = loc[StringKeys.AboutTitle];

        _nameFont = new Font(Font.FontFamily, 18f, FontStyle.Bold);

        // Six rows: a flexible spacer top and bottom vertically center the four content rows.
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 6,
            Padding = new Padding(24, 16, 24, 16),
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        var nameLabel = new Label
        {
            AutoSize = true,
            Anchor = AnchorStyles.None,
            Font = _nameFont,
            Text = loc[StringKeys.AppName],
            Margin = new Padding(0, 0, 0, 8),
        };
        var versionLabel = new Label
        {
            AutoSize = true,
            Anchor = AnchorStyles.None,
            ForeColor = SystemColors.GrayText,
            Text = loc.Format(StringKeys.AboutVersion, version),
            Margin = new Padding(0, 0, 0, 16),
        };
        var descriptionLabel = new Label
        {
            AutoSize = true,
            Anchor = AnchorStyles.None,
            MaximumSize = new Size(440, 0),
            TextAlign = ContentAlignment.MiddleCenter,
            Text = loc[StringKeys.AboutDescription],
        };

        var okButton = new Button
        {
            AutoSize = true,
            Anchor = AnchorStyles.None,
            Padding = new Padding(16, 4, 16, 4),
            Text = loc[StringKeys.ConfirmOk],
            Margin = new Padding(0, 16, 0, 0),
            DialogResult = DialogResult.OK,
        };

        layout.Controls.Add(nameLabel, 0, 1);
        layout.Controls.Add(versionLabel, 0, 2);
        layout.Controls.Add(descriptionLabel, 0, 3);
        layout.Controls.Add(okButton, 0, 4);
        Controls.Add(layout);

        AcceptButton = okButton;
        CancelButton = okButton;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _nameFont?.Dispose();
        }

        base.Dispose(disposing);
    }
}
