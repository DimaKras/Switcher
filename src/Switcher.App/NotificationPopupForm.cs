namespace Switcher.App;

internal sealed class NotificationPopupForm : Form
{
    private const int PopupWidth = 360;
    private const int PopupMinHeight = 104;
    private const int ScreenMargin = 18;
    private readonly System.Windows.Forms.Timer _closeTimer;
    private readonly Image _iconImage;

    public NotificationPopupForm(Icon icon, string title, string text, int durationMilliseconds)
    {
        _iconImage = icon.ToBitmap();
        _closeTimer = new System.Windows.Forms.Timer
        {
            Interval = durationMilliseconds
        };
        _closeTimer.Tick += (_, _) => Close();

        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        FormBorderStyle = FormBorderStyle.None;
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        TopMost = true;
        Font = SystemFonts.MessageBoxFont;
        Padding = new Padding(14);

        BuildContent(title, text);
        Size = new Size(PopupWidth, Math.Max(PopupMinHeight, PreferredSize.Height));
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            const int wsExNoActivate = 0x08000000;
            const int wsExToolWindow = 0x00000080;

            var createParams = base.CreateParams;
            createParams.ExStyle |= wsExNoActivate | wsExToolWindow;
            return createParams;
        }
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        PositionNearWorkAreaCorner();
        _closeTimer.Start();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        using var borderPen = new Pen(Color.FromArgb(210, 210, 210));
        var borderRectangle = new Rectangle(0, 0, Width - 1, Height - 1);
        e.Graphics.DrawRectangle(borderPen, borderRectangle);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _closeTimer.Dispose();
            _iconImage.Dispose();
        }

        base.Dispose(disposing);
    }

    private void BuildContent(string title, string text)
    {
        var layout = new TableLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            RowCount = 1
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 54));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var iconBox = new PictureBox
        {
            Image = _iconImage,
            SizeMode = PictureBoxSizeMode.Zoom,
            Size = new Size(42, 42),
            Margin = new Padding(0, 4, 12, 0)
        };

        var textLayout = new TableLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            RowCount = 2
        };
        textLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        textLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        textLayout.Controls.Add(new Label
        {
            AutoEllipsis = true,
            Dock = DockStyle.Top,
            Font = new Font(Font, FontStyle.Bold),
            Margin = Padding.Empty,
            MaximumSize = new Size(PopupWidth - 92, 0),
            Text = title
        }, 0, 0);

        textLayout.Controls.Add(new Label
        {
            AutoSize = true,
            Dock = DockStyle.Top,
            ForeColor = Color.FromArgb(72, 72, 72),
            Margin = new Padding(0, 6, 0, 0),
            MaximumSize = new Size(PopupWidth - 92, 0),
            Text = text
        }, 0, 1);

        layout.Controls.Add(iconBox, 0, 0);
        layout.Controls.Add(textLayout, 1, 0);
        Controls.Add(layout);
    }

    private void PositionNearWorkAreaCorner()
    {
        var workArea = Screen.FromPoint(Cursor.Position).WorkingArea;
        Location = new Point(
            workArea.Right - Width - ScreenMargin,
            workArea.Bottom - Height - ScreenMargin);
    }
}
