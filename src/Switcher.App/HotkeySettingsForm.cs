namespace Switcher.App;

internal sealed class HotkeySettingsForm : Form
{
    private readonly CheckBox _showConversionMessages;
    private readonly CheckBox _launchAtStartup;
    private readonly CheckBox _saveHistory;
    private readonly NumericUpDown _historyLimit;
    private readonly HotkeyRow _autoRow;
    private readonly HotkeyRow _toRussianRow;
    private readonly HotkeyRow _toEnglishRow;

    public HotkeySettings Settings { get; private set; }

    public HotkeySettingsForm(HotkeySettings settings)
    {
        Settings = settings.Clone();

        Text = "Настройки Switcher";
        Font = SystemFonts.MessageBoxFont;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(720, 430);

        _showConversionMessages = CreateCheckBox("Показывать сообщения после перекодировки", Settings.ShowConversionMessages);
        _launchAtStartup = CreateCheckBox("Запускать Switcher вместе с Windows", Settings.LaunchAtStartup);
        _saveHistory = CreateCheckBox("Сохранять историю перекодировок", Settings.SaveHistory);
        _historyLimit = new NumericUpDown
        {
            Minimum = 1,
            Maximum = 200,
            Value = Math.Clamp(Settings.HistoryLimit, 1, 200),
            Width = 84
        };

        _autoRow = new HotkeyRow("Авто", Settings.Auto);
        _toRussianRow = new HotkeyRow("В русский", Settings.ToRussian);
        _toEnglishRow = new HotkeyRow("В английский", Settings.ToEnglish);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14),
            ColumnCount = 1,
            RowCount = 2
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));

        layout.Controls.Add(BuildTabs(), 0, 0);
        layout.Controls.Add(BuildButtons(), 0, 1);
        Controls.Add(layout);
    }

    private TabControl BuildTabs()
    {
        var tabs = new TabControl
        {
            Dock = DockStyle.Fill
        };

        tabs.TabPages.Add(BuildGeneralTab());
        tabs.TabPages.Add(BuildHotkeysTab());

        return tabs;
    }

    private TabPage BuildGeneralTab()
    {
        var tab = new TabPage("Общие");
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(18),
            ColumnCount = 1,
            RowCount = 6
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        layout.Controls.Add(_showConversionMessages, 0, 0);
        layout.Controls.Add(_launchAtStartup, 0, 1);
        layout.Controls.Add(_saveHistory, 0, 2);
        layout.Controls.Add(BuildHistoryLimitRow(), 0, 3);
        layout.Controls.Add(new Label
        {
            Text = "История хранится локально в профиле пользователя.",
            Dock = DockStyle.Fill,
            ForeColor = SystemColors.GrayText,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 4);

        tab.Controls.Add(layout);
        return tab;
    }

    private Control BuildHistoryLimitRow()
    {
        var row = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(0, 6, 0, 0)
        };

        row.Controls.Add(new Label
        {
            Text = "Максимум записей в истории:",
            AutoSize = true,
            Margin = new Padding(0, 6, 10, 0)
        });
        row.Controls.Add(_historyLimit);

        return row;
    }

    private TabPage BuildHotkeysTab()
    {
        var tab = new TabPage("Горячие клавиши");
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(18),
            ColumnCount = 1,
            RowCount = 3
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 150));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        layout.Controls.Add(new Label
        {
            Text = "Комбинации применяются сразу после сохранения.",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);

        var grid = BuildHotkeysGrid();
        layout.Controls.Add(grid, 0, 1);
        layout.Controls.Add(new Label
        {
            Text = "Совет: используйте хотя бы один модификатор. Комбинации с Win могут быть заняты Windows.",
            Dock = DockStyle.Fill,
            ForeColor = SystemColors.GrayText,
            TextAlign = ContentAlignment.TopLeft
        }, 0, 2);

        tab.Controls.Add(layout);
        return tab;
    }

    private TableLayoutPanel BuildHotkeysGrid()
    {
        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 6,
            RowCount = 4
        };

        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));

        AddHeader(grid, "Действие", 0);
        AddHeader(grid, "Ctrl", 1);
        AddHeader(grid, "Alt", 2);
        AddHeader(grid, "Shift", 3);
        AddHeader(grid, "Win", 4);
        AddHeader(grid, "Клавиша", 5);

        AddRow(grid, 1, _autoRow);
        AddRow(grid, 2, _toRussianRow);
        AddRow(grid, 3, _toEnglishRow);

        return grid;
    }

    private FlowLayoutPanel BuildButtons()
    {
        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 10, 0, 0),
            WrapContents = false
        };

        var saveButton = CreateButton("Сохранить");
        saveButton.Click += (_, _) => SaveSettings();

        var cancelButton = CreateButton("Отмена");
        cancelButton.DialogResult = DialogResult.Cancel;

        var resetButton = CreateButton("Сбросить");
        resetButton.Click += (_, _) => ApplySettings(HotkeySettings.CreateDefault());

        buttons.Controls.Add(saveButton);
        buttons.Controls.Add(cancelButton);
        buttons.Controls.Add(resetButton);

        AcceptButton = saveButton;
        CancelButton = cancelButton;

        return buttons;
    }

    private static Button CreateButton(string text)
    {
        return new Button
        {
            Text = text,
            Size = new Size(112, 34),
            MinimumSize = new Size(112, 34),
            UseVisualStyleBackColor = true
        };
    }

    private static CheckBox CreateCheckBox(string text, bool isChecked)
    {
        return new CheckBox
        {
            Text = text,
            Checked = isChecked,
            Dock = DockStyle.Fill,
            AutoSize = true
        };
    }

    private static void AddHeader(TableLayoutPanel grid, string text, int column)
    {
        grid.Controls.Add(new Label
        {
            Text = text,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        }, column, 0);
    }

    private static void AddRow(TableLayoutPanel grid, int rowIndex, HotkeyRow row)
    {
        grid.Controls.Add(row.Label, 0, rowIndex);
        grid.Controls.Add(row.Ctrl, 1, rowIndex);
        grid.Controls.Add(row.Alt, 2, rowIndex);
        grid.Controls.Add(row.Shift, 3, rowIndex);
        grid.Controls.Add(row.Win, 4, rowIndex);
        grid.Controls.Add(row.Key, 5, rowIndex);
    }

    private void ApplySettings(HotkeySettings settings)
    {
        _showConversionMessages.Checked = settings.ShowConversionMessages;
        _launchAtStartup.Checked = settings.LaunchAtStartup;
        _saveHistory.Checked = settings.SaveHistory;
        _historyLimit.Value = Math.Clamp(settings.HistoryLimit, 1, 200);
        _autoRow.SetBinding(settings.Auto);
        _toRussianRow.SetBinding(settings.ToRussian);
        _toEnglishRow.SetBinding(settings.ToEnglish);
    }

    private void SaveSettings()
    {
        var nextSettings = new HotkeySettings
        {
            Auto = _autoRow.GetBinding(),
            ToRussian = _toRussianRow.GetBinding(),
            ToEnglish = _toEnglishRow.GetBinding(),
            ShowConversionMessages = _showConversionMessages.Checked,
            LaunchAtStartup = _launchAtStartup.Checked,
            SaveHistory = _saveHistory.Checked,
            HistoryLimit = (int)_historyLimit.Value
        };

        if (!nextSettings.TryValidate(out var message))
        {
            MessageBox.Show(this, message, "Switcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Settings = nextSettings;
        DialogResult = DialogResult.OK;
        Close();
    }

    private sealed class HotkeyRow
    {
        public Label Label { get; }
        public CheckBox Ctrl { get; }
        public CheckBox Alt { get; }
        public CheckBox Shift { get; }
        public CheckBox Win { get; }
        public ComboBox Key { get; }

        public HotkeyRow(string label, HotkeyBinding binding)
        {
            Label = new Label
            {
                Text = label,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            Ctrl = CreateModifierCheckBox();
            Alt = CreateModifierCheckBox();
            Shift = CreateModifierCheckBox();
            Win = CreateModifierCheckBox();

            Key = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            Key.Items.AddRange(CreateKeyOptions());

            SetBinding(binding);
        }

        public HotkeyBinding GetBinding()
        {
            var modifiers = 0u;

            if (Ctrl.Checked)
            {
                modifiers |= (uint)HotkeyModifiers.Control;
            }

            if (Alt.Checked)
            {
                modifiers |= (uint)HotkeyModifiers.Alt;
            }

            if (Shift.Checked)
            {
                modifiers |= (uint)HotkeyModifiers.Shift;
            }

            if (Win.Checked)
            {
                modifiers |= (uint)HotkeyModifiers.Win;
            }

            var key = Key.SelectedItem is HotkeyKeyOption option ? option.Key : Keys.None;
            return new HotkeyBinding(key, (HotkeyModifiers)modifiers);
        }

        public void SetBinding(HotkeyBinding binding)
        {
            Ctrl.Checked = binding.Modifiers.HasFlag(HotkeyModifiers.Control);
            Alt.Checked = binding.Modifiers.HasFlag(HotkeyModifiers.Alt);
            Shift.Checked = binding.Modifiers.HasFlag(HotkeyModifiers.Shift);
            Win.Checked = binding.Modifiers.HasFlag(HotkeyModifiers.Win);

            foreach (HotkeyKeyOption option in Key.Items)
            {
                if (option.Key == binding.Key)
                {
                    Key.SelectedItem = option;
                    return;
                }
            }

            Key.SelectedIndex = 0;
        }

        private static CheckBox CreateModifierCheckBox()
        {
            return new CheckBox
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                CheckAlign = ContentAlignment.MiddleCenter
            };
        }

        private static object[] CreateKeyOptions()
        {
            var options = new List<HotkeyKeyOption>
            {
                new(Keys.Space)
            };

            for (var key = Keys.A; key <= Keys.Z; key++)
            {
                options.Add(new HotkeyKeyOption(key));
            }

            for (var key = Keys.D0; key <= Keys.D9; key++)
            {
                options.Add(new HotkeyKeyOption(key));
            }

            for (var key = Keys.F1; key <= Keys.F24; key++)
            {
                options.Add(new HotkeyKeyOption(key));
            }

            return options.Cast<object>().ToArray();
        }
    }

    private sealed class HotkeyKeyOption
    {
        public Keys Key { get; }

        public HotkeyKeyOption(Keys key)
        {
            Key = key;
        }

        public override string ToString()
        {
            return HotkeyBinding.GetKeyDisplayName(Key);
        }
    }
}
