namespace Switcher.App;

internal sealed class HistoryForm : Form
{
    private readonly ConversionHistoryStore _historyStore;
    private readonly ListView _historyList;
    private readonly Button _copyConvertedButton;
    private readonly Button _copyOriginalButton;
    private readonly Button _clearButton;
    private IReadOnlyList<ConversionHistoryItem> _history;

    public HistoryForm(ConversionHistoryStore historyStore)
    {
        _historyStore = historyStore;
        _history = _historyStore.Load();

        Text = "История перекодировок";
        Font = SystemFonts.MessageBoxFont;
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(760, 420);
        ClientSize = new Size(860, 520);
        AutoScaleMode = AutoScaleMode.Dpi;

        _historyList = new ListView
        {
            Dock = DockStyle.Fill,
            FullRowSelect = true,
            HideSelection = false,
            MultiSelect = false,
            View = View.Details
        };
        _historyList.Columns.Add("Когда", 150);
        _historyList.Columns.Add("Действие", 110);
        _historyList.Columns.Add("Исходный текст", 275);
        _historyList.Columns.Add("Результат", 275);
        _historyList.SelectedIndexChanged += (_, _) => RefreshButtons();
        _historyList.DoubleClick += (_, _) => CopySelectedConvertedText();

        _copyConvertedButton = CreateButton("Копировать результат");
        _copyConvertedButton.Click += (_, _) => CopySelectedConvertedText();

        _copyOriginalButton = CreateButton("Копировать исходный");
        _copyOriginalButton.Click += (_, _) => CopySelectedOriginalText();

        _clearButton = CreateButton("Очистить");
        _clearButton.Click += (_, _) => ClearHistory();

        var closeButton = CreateButton("Закрыть");
        closeButton.Click += (_, _) => Close();

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 10, 0, 0),
            WrapContents = false
        };
        buttons.Controls.Add(closeButton);
        buttons.Controls.Add(_clearButton);
        buttons.Controls.Add(_copyConvertedButton);
        buttons.Controls.Add(_copyOriginalButton);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14),
            RowCount = 2,
            ColumnCount = 1
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        layout.Controls.Add(_historyList, 0, 0);
        layout.Controls.Add(buttons, 0, 1);

        Controls.Add(layout);
        LoadHistory();
    }

    private static Button CreateButton(string text)
    {
        return new Button
        {
            Text = text,
            Size = new Size(150, 34),
            MinimumSize = new Size(120, 34),
            UseVisualStyleBackColor = true
        };
    }

    private void LoadHistory()
    {
        _history = _historyStore.Load();
        _historyList.BeginUpdate();
        _historyList.Items.Clear();

        foreach (var item in _history)
        {
            var row = new ListViewItem(item.CreatedAt.LocalDateTime.ToString("dd.MM.yyyy HH:mm:ss"))
            {
                Tag = item
            };
            row.SubItems.Add(item.DirectionText);
            row.SubItems.Add(ToSingleLinePreview(item.OriginalText));
            row.SubItems.Add(ToSingleLinePreview(item.ConvertedText));
            _historyList.Items.Add(row);
        }

        _historyList.EndUpdate();
        RefreshButtons();
    }

    private void RefreshButtons()
    {
        var hasSelection = SelectedItem is not null;
        _copyConvertedButton.Enabled = hasSelection;
        _copyOriginalButton.Enabled = hasSelection;
        _clearButton.Enabled = _history.Count > 0;
    }

    private ConversionHistoryItem? SelectedItem
    {
        get
        {
            if (_historyList.SelectedItems.Count == 0)
            {
                return null;
            }

            return _historyList.SelectedItems[0].Tag as ConversionHistoryItem;
        }
    }

    private void CopySelectedConvertedText()
    {
        if (SelectedItem is { } item)
        {
            Clipboard.SetText(item.ConvertedText);
        }
    }

    private void CopySelectedOriginalText()
    {
        if (SelectedItem is { } item)
        {
            Clipboard.SetText(item.OriginalText);
        }
    }

    private void ClearHistory()
    {
        var result = MessageBox.Show(
            this,
            "Очистить всю историю перекодировок?",
            "Switcher",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result != DialogResult.Yes)
        {
            return;
        }

        _historyStore.Clear();
        LoadHistory();
    }

    private static string ToSingleLinePreview(string text)
    {
        var preview = text.ReplaceLineEndings(" ");
        return preview.Length <= 120 ? preview : $"{preview[..117]}...";
    }
}
