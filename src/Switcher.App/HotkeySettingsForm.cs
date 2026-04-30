namespace Switcher.App;

internal sealed class HotkeySettingsForm : Form
{
    private readonly HotkeyRow _autoRow;
    private readonly HotkeyRow _toRussianRow;
    private readonly HotkeyRow _toEnglishRow;
    private readonly CheckBox _showConversionMessages;

    public HotkeySettings Settings { get; private set; }

    public HotkeySettingsForm(HotkeySettings settings)
    {
        Settings = settings.Clone();

        Text = "Настройки горячих клавиш";
        Font = SystemFonts.MessageBoxFont;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(680, 350);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14),
            ColumnCount = 1,
            RowCount = 5
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 148));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));

        var header = new Label
        {
            Text = "Выберите комбинации для действий с выделенным текстом.",
            AutoSize = true,
            Dock = DockStyle.Fill
        };
        layout.Controls.Add(header, 0, 0);

        var grid = BuildGrid();
        layout.Controls.Add(grid, 0, 1);

        _showConversionMessages = new CheckBox
        {
            Text = "Показывать сообщения о перекодировке",
            Checked = Settings.ShowConversionMessages,
            Dock = DockStyle.Fill,
            AutoSize = true
        };
        layout.Controls.Add(_showConversionMessages, 0, 2);

        var hint = new Label
        {
            Text = "Совет: используйте хотя бы один модификатор. Комбинации с Win могут быть заняты Windows.",
            Dock = DockStyle.Fill,
            ForeColor = SystemColors.GrayText
        };
        layout.Controls.Add(hint, 0, 3);

        var buttons = BuildButtons();
        layout.Controls.Add(buttons, 0, 4);

        Controls.Add(layout);

        _autoRow = new HotkeyRow("Авто", Settings.Auto);
        _toRussianRow = new HotkeyRow("В русский", Settings.ToRussian);
        _toEnglishRow = new HotkeyRow("В английский", Settings.ToEnglish);

        AddRow(grid, 1, _autoRow);
        AddRow(grid, 2, _toRussianRow);
        AddRow(grid, 3, _toEnglishRow);
    }

    private static TableLayoutPanel BuildGrid()
    {
        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 6,
            RowCount = 4
        };

        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));

        AddHeader(grid, "Действие", 0);
        AddHeader(grid, "Ctrl", 1);
        AddHeader(grid, "Alt", 2);
        AddHeader(grid, "Shift", 3);
        AddHeader(grid, "Win", 4);
        AddHeader(grid, "Клавиша", 5);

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

        var saveButton = new Button
        {
            Text = "Сохранить",
            DialogResult = DialogResult.None,
            Size = new Size(112, 34),
            MinimumSize = new Size(112, 34),
            UseVisualStyleBackColor = true
        };
        saveButton.Click += (_, _) => SaveSettings();

        var cancelButton = new Button
        {
            Text = "Отмена",
            DialogResult = DialogResult.Cancel,
            Size = new Size(112, 34),
            MinimumSize = new Size(112, 34),
            UseVisualStyleBackColor = true
        };

        var resetButton = new Button
        {
            Text = "Сбросить",
            Size = new Size(112, 34),
            MinimumSize = new Size(112, 34),
            UseVisualStyleBackColor = true
        };
        resetButton.Click += (_, _) => ApplySettings(HotkeySettings.CreateDefault());

        buttons.Controls.Add(saveButton);
        buttons.Controls.Add(cancelButton);
        buttons.Controls.Add(resetButton);

        AcceptButton = saveButton;
        CancelButton = cancelButton;

        return buttons;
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
        _autoRow.SetBinding(settings.Auto);
        _toRussianRow.SetBinding(settings.ToRussian);
        _toEnglishRow.SetBinding(settings.ToEnglish);
        _showConversionMessages.Checked = settings.ShowConversionMessages;
    }

    private void SaveSettings()
    {
        var nextSettings = new HotkeySettings
        {
            Auto = _autoRow.GetBinding(),
            ToRussian = _toRussianRow.GetBinding(),
            ToEnglish = _toEnglishRow.GetBinding(),
            ShowConversionMessages = _showConversionMessages.Checked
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

            Ctrl = CreateCheckBox();
            Alt = CreateCheckBox();
            Shift = CreateCheckBox();
            Win = CreateCheckBox();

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

        private static CheckBox CreateCheckBox()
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
