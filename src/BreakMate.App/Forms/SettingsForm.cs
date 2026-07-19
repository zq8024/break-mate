using BreakMate.Core.Configuration;
using BreakMate.Core.Localization;
using BreakMate.Core.Scheduling;

namespace BreakMate.App.Forms;

/// <summary>
/// Settings window. Edits are applied immediately via <see cref="SettingsChanged"/> (the host
/// persists them). Language changes apply live so this window and others refresh without a restart.
/// Closing or minimizing hides to the tray rather than exiting.
/// </summary>
internal sealed class SettingsForm : Form
{
    // Fixed width of the left label column, sized to the English labels so the layout does not
    // shift when the language changes.
    private const int LabelColumnWidth = 200;

    // Shared width for every dropdown so they line up.
    private const int ComboWidth = 150;

    private readonly ILocalizationService _loc;

    private readonly Label _minutesLabel = new();
    private readonly FlowLayoutPanel _minutesFlow = new();
    private readonly ComboBox _addMinuteCombo = new();
    private readonly Button _addMinuteButton = new();
    private readonly Label _emptyMinutesWarning = new();

    private readonly Label _durationLabel = new();
    private readonly ComboBox _durationCombo = new();

    private readonly CheckBox _doubleConfirmCheck = new();

    private readonly Label _languageLabel = new();
    private readonly ComboBox _languageCombo = new();

    private readonly CheckBox _startWithWindowsCheck = new();

    private readonly Button _testButton = new();
    private readonly Button _minimizeButton = new();

    private readonly List<int> _minutes = new();
    private bool _loading;

    public SettingsForm(ILocalizationService loc, BreakMateConfig config)
    {
        _loc = loc;
        BuildLayout();
        LoadFrom(config);
        ApplyLocalization();
        _loc.LanguageChanged += OnLanguageChanged;
    }

    /// <summary>Raised whenever the user changes a setting; carries the full current config.</summary>
    public event Action<BreakMateConfig>? SettingsChanged;

    /// <summary>Raised when the user clicks "Test reminder" to preview the reminder window.</summary>
    public event Action? TestReminderRequested;

    private void BuildLayout()
    {
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = true;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(860, 320);
        KeyPreview = true;
        AutoScaleMode = AutoScaleMode.Dpi;

        _testButton.AutoSize = true;
        _testButton.Padding = new Padding(8, 4, 8, 4);
        _testButton.Click += (_, _) => TestReminderRequested?.Invoke();
        _minimizeButton.AutoSize = true;
        _minimizeButton.Padding = new Padding(8, 4, 8, 4);
        _minimizeButton.Click += (_, _) => Hide();

        var buttonRow = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.RightToLeft,
            Anchor = AnchorStyles.Right | AnchorStyles.Bottom,
            Margin = new Padding(0, 14, 0, 0),
        };
        buttonRow.Controls.Add(_minimizeButton); // rightmost
        buttonRow.Controls.Add(_testButton);

        // Equal 20px inset on all sides, so the buttons sit the same distance from the bottom
        // edge as the first row sits from the top edge. A filler row pushes them down.
        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 7,
            Padding = new Padding(20),
            BackColor = Color.Transparent,
        };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, LabelColumnWidth));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 44)); // minutes (chips + add, single line)
        grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // duration
        grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // double confirm
        grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // start with Windows
        grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // language
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // filler
        grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // buttons

        // Reminder minutes: chips, then the add dropdown + button, all in one row.
        ConfigureLabel(_minutesLabel, top: true);
        _minutesFlow.FlowDirection = FlowDirection.LeftToRight;
        _minutesFlow.WrapContents = false;
        _minutesFlow.AutoScroll = false;
        _minutesFlow.Dock = DockStyle.Fill;
        _minutesFlow.Margin = new Padding(0, 2, 0, 0);

        _addMinuteCombo.DropDownStyle = ComboBoxStyle.DropDownList;
        _addMinuteCombo.Width = ComboWidth / 2; // half the standard dropdown width
        _addMinuteCombo.Margin = new Padding(2, 1, 6, 6);
        _addMinuteButton.AutoSize = true;
        _addMinuteButton.Margin = new Padding(0, 0, 6, 6);
        _addMinuteButton.Click += OnAddMinute;
        _emptyMinutesWarning.ForeColor = Color.FromArgb(0xB0, 0x3A, 0x2E);
        _emptyMinutesWarning.AutoSize = true;
        _emptyMinutesWarning.Margin = new Padding(2, 6, 0, 0);
        // Persistent trailing controls; chips are inserted before them on refresh.
        _minutesFlow.Controls.Add(_addMinuteCombo);
        _minutesFlow.Controls.Add(_addMinuteButton);
        _minutesFlow.Controls.Add(_emptyMinutesWarning);

        // Break duration
        ConfigureLabel(_durationLabel);
        _durationCombo.DropDownStyle = ComboBoxStyle.DropDownList;
        _durationCombo.Width = ComboWidth;
        _durationCombo.Anchor = AnchorStyles.Left;
        _durationCombo.Margin = new Padding(0, 6, 0, 6);
        foreach (var value in ConfigDefaults.AllowedBreakDurations)
        {
            _durationCombo.Items.Add(value);
        }

        _durationCombo.SelectedIndexChanged += OnAnyChanged;

        // Behavior
        _doubleConfirmCheck.AutoSize = true;
        _doubleConfirmCheck.Margin = new Padding(0, 8, 0, 2);
        _doubleConfirmCheck.CheckedChanged += OnAnyChanged;
        _startWithWindowsCheck.AutoSize = true;
        _startWithWindowsCheck.Margin = new Padding(0, 2, 0, 8);
        _startWithWindowsCheck.CheckedChanged += OnAnyChanged;

        // Language: items display their own native name regardless of UI language.
        ConfigureLabel(_languageLabel);
        _languageCombo.DropDownStyle = ComboBoxStyle.DropDownList;
        _languageCombo.Width = ComboWidth;
        _languageCombo.Anchor = AnchorStyles.Left;
        _languageCombo.Margin = new Padding(0, 6, 0, 6);
        _languageCombo.Items.Add(new LanguageOption(LanguageCodes.English, "English"));
        _languageCombo.Items.Add(new LanguageOption(LanguageCodes.Chinese, "简体中文"));
        _languageCombo.SelectedIndexChanged += OnAnyChanged;

        // Column 0 is left empty for the checkbox rows (they have no label).
        grid.Controls.Add(_minutesLabel, 0, 0);
        grid.Controls.Add(_minutesFlow, 1, 0);
        grid.Controls.Add(_durationLabel, 0, 1);
        grid.Controls.Add(_durationCombo, 1, 1);
        grid.Controls.Add(_doubleConfirmCheck, 1, 2);
        grid.Controls.Add(_startWithWindowsCheck, 1, 3);
        grid.Controls.Add(_languageLabel, 0, 4);
        grid.Controls.Add(_languageCombo, 1, 4);
        grid.Controls.Add(buttonRow, 0, 6);
        grid.SetColumnSpan(buttonRow, 2);

        Controls.Add(grid);

        AcceptButton = _minimizeButton;
    }

    private static void ConfigureLabel(Label label, bool top = false)
    {
        label.AutoSize = true;
        label.Anchor = top ? AnchorStyles.Top | AnchorStyles.Right : AnchorStyles.Right;
        label.Margin = new Padding(0, top ? 6 : 8, 12, 8);
    }

    /// <summary>A language choice whose displayed text is its own native name.</summary>
    private sealed class LanguageOption
    {
        public LanguageOption(string code, string display)
        {
            Code = code;
            Display = display;
        }

        public string Code { get; }

        private string Display { get; }

        public override string ToString() => Display;
    }

    private void LoadFrom(BreakMateConfig config)
    {
        _loading = true;
        _minutes.Clear();
        _minutes.AddRange(config.ReminderMinutes);
        RefreshMinutes();

        _durationCombo.SelectedItem = config.BreakDurationMinutes;
        if (_durationCombo.SelectedIndex < 0)
        {
            _durationCombo.SelectedItem = ConfigDefaults.BreakDurationMinutes;
        }

        _doubleConfirmCheck.Checked = config.SkipRequiresDoubleConfirm;
        SelectLanguage(LanguageCodes.IsSupported(config.Language) ? config.Language : LanguageCodes.Default);
        _startWithWindowsCheck.Checked = config.StartWithWindows;
        _loading = false;
    }

    /// <summary>Applies (or re-applies) all localized text. Safe to call on language change.</summary>
    private void ApplyLocalization()
    {
        Text = _loc[StringKeys.SettingsTitle];
        _minutesLabel.Text = _loc[StringKeys.SettingsReminderMinutes];
        _addMinuteButton.Text = _loc[StringKeys.SettingsAddMinute];
        _emptyMinutesWarning.Text = _loc[StringKeys.SettingsEmptyMinutesWarning];
        _durationLabel.Text = _loc[StringKeys.SettingsBreakDuration];
        _doubleConfirmCheck.Text = _loc[StringKeys.SettingsDoubleConfirm];
        _languageLabel.Text = _loc[StringKeys.SettingsLanguage];
        _startWithWindowsCheck.Text = _loc[StringKeys.SettingsStartWithWindows];
        _testButton.Text = _loc[StringKeys.SettingsTest];
        _minimizeButton.Text = _loc[StringKeys.SettingsMinimize];
        // Language names are native endonyms, so they need no re-translation on language change.
    }

    private void SelectLanguage(string code)
    {
        foreach (var item in _languageCombo.Items)
        {
            if (item is LanguageOption option && option.Code == code)
            {
                _languageCombo.SelectedItem = item;
                return;
            }
        }
    }

    private void OnLanguageChanged(object? sender, EventArgs e) => ApplyLocalization();

    private void OnAddMinute(object? sender, EventArgs e)
    {
        if (_addMinuteCombo.SelectedItem is int minute)
        {
            _minutes.Add(minute);
            RefreshMinutes();
            RaiseChanged();
        }
    }

    private void OnRemoveMinute(int minute)
    {
        _minutes.Remove(minute);
        RefreshMinutes();
        RaiseChanged();
    }

    private void RefreshMinutes()
    {
        var normalized = ReminderMinuteSet.Normalize(_minutes);
        _minutes.Clear();
        _minutes.AddRange(normalized);

        _minutesFlow.SuspendLayout();

        foreach (var chip in _minutesFlow.Controls.OfType<MinuteChip>().ToList())
        {
            chip.Removed -= OnRemoveMinute;
            _minutesFlow.Controls.Remove(chip);
            chip.Dispose();
        }

        for (var i = 0; i < _minutes.Count; i++)
        {
            var chip = new MinuteChip(_minutes[i], Font) { Margin = new Padding(0, 0, 6, 6) };
            chip.Removed += OnRemoveMinute;
            _minutesFlow.Controls.Add(chip);
            _minutesFlow.Controls.SetChildIndex(chip, i); // keep chips ahead of the add controls
        }

        RefreshAddOptions();
        _emptyMinutesWarning.Visible = _minutes.Count == 0;
        _minutesFlow.ResumeLayout();
    }

    private void RefreshAddOptions()
    {
        var options = ReminderMinuteOptions.Compute(_minutes);

        _addMinuteCombo.BeginUpdate();
        _addMinuteCombo.Items.Clear();
        foreach (var m in options.Available)
        {
            _addMinuteCombo.Items.Add(m);
        }

        _addMinuteCombo.EndUpdate();

        _addMinuteCombo.Enabled = options.CanAdd;
        _addMinuteButton.Enabled = options.CanAdd;
        if (_addMinuteCombo.Items.Count > 0)
        {
            _addMinuteCombo.SelectedIndex = 0;
        }
    }

    private void OnAnyChanged(object? sender, EventArgs e) => RaiseChanged();

    private void RaiseChanged()
    {
        if (_loading)
        {
            return;
        }

        SettingsChanged?.Invoke(BuildConfig());
    }

    private BreakMateConfig BuildConfig() => new()
    {
        ReminderMinutes = ReminderMinuteSet.Normalize(_minutes),
        BreakDurationMinutes = _durationCombo.SelectedItem is int duration
            ? duration
            : ConfigDefaults.BreakDurationMinutes,
        SkipRequiresDoubleConfirm = _doubleConfirmCheck.Checked,
        Language = (_languageCombo.SelectedItem as LanguageOption)?.Code ?? LanguageCodes.Default,
        StartWithWindows = _startWithWindowsCheck.Checked,
    };

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        // Closing the settings window hides it to the tray instead of exiting the app.
        if (e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            Hide();
        }

        base.OnFormClosing(e);
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Escape)
        {
            Hide();
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _loc.LanguageChanged -= OnLanguageChanged;
        }

        base.Dispose(disposing);
    }
}
