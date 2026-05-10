using System.ComponentModel;
using Switcher.Core;

namespace Switcher.App;

internal sealed class TrayApplicationContext : ApplicationContext
{
    private const int AutoHotkeyId = 1;
    private const int ToRussianHotkeyId = 2;
    private const int ToEnglishHotkeyId = 3;

    private readonly ClipboardTextReplacer _replacer = new();
    private readonly GlobalHotkeyWindow _hotkeys = new();
    private readonly HotkeySettingsStore _settingsStore = new();
    private readonly StartupManager _startupManager = new();
    private readonly ConversionHistoryStore _historyStore = new();
    private readonly Icon _trayIcon;
    private readonly NotifyIcon _notifyIcon;
    private HotkeySettings _settings;
    private NotificationPopupForm? _notificationPopup;

    public TrayApplicationContext()
    {
        _settings = _settingsStore.Load();
        _settings.LaunchAtStartup = _startupManager.IsEnabled();
        _trayIcon = LoadAppIcon();
        _notifyIcon = new NotifyIcon
        {
            Icon = _trayIcon,
            Text = "Switcher",
            Visible = true,
            ContextMenuStrip = BuildMenu()
        };

        ApplyStartupHotkeys();
        ShowNotification("Switcher запущен", _settings.ToHelpText());
    }

    private static Icon LoadAppIcon()
    {
        using var stream = typeof(TrayApplicationContext).Assembly.GetManifestResourceStream("Switcher.App.app-icon.ico");
        return stream is null ? (Icon)SystemIcons.Application.Clone() : new Icon(stream);
    }

    private ContextMenuStrip BuildMenu()
    {
        var menu = new ContextMenuStrip();

        menu.Items.Add("Буфер: авто", null, (_, _) => ConvertClipboard(ConversionDirection.Auto));
        menu.Items.Add("Буфер: в русский", null, (_, _) => ConvertClipboard(ConversionDirection.EnglishToRussian));
        menu.Items.Add("Буфер: в английский", null, (_, _) => ConvertClipboard(ConversionDirection.RussianToEnglish));
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("История...", null, (_, _) => OpenHistory());
        menu.Items.Add("Настройки...", null, (_, _) => OpenHotkeySettings());
        menu.Items.Add("Показать горячие клавиши", null, (_, _) => ShowNotification("Горячие клавиши", _settings.ToHelpText()));
        menu.Items.Add("Выход", null, (_, _) => ExitThread());

        return menu;
    }

    private void ApplyStartupHotkeys()
    {
        if (TryRegisterHotkeys(_settings, out var error))
        {
            return;
        }

        var defaultSettings = HotkeySettings.CreateDefault();
        if (TryRegisterHotkeys(defaultSettings, out _))
        {
            _settings = defaultSettings;
            ShowNotification("Сохраненные горячие клавиши не применены", error);
            return;
        }

        ShowNotification("Горячие клавиши не зарегистрированы", error);
    }

    private bool TryRegisterHotkeys(HotkeySettings settings, out string error)
    {
        if (!settings.TryValidate(out error))
        {
            return false;
        }

        _hotkeys.UnregisterAll();

        try
        {
            _hotkeys.Register(AutoHotkeyId, settings.Auto.Key, settings.Auto.Modifiers, () => ConvertSelectionAsync(ConversionDirection.Auto));
            _hotkeys.Register(ToRussianHotkeyId, settings.ToRussian.Key, settings.ToRussian.Modifiers, () => ConvertSelectionAsync(ConversionDirection.EnglishToRussian));
            _hotkeys.Register(ToEnglishHotkeyId, settings.ToEnglish.Key, settings.ToEnglish.Modifiers, () => ConvertSelectionAsync(ConversionDirection.RussianToEnglish));
        }
        catch (Win32Exception exception)
        {
            _hotkeys.UnregisterAll();
            error = $"Не удалось зарегистрировать комбинацию: {exception.Message}";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private void OpenHotkeySettings()
    {
        using var form = new HotkeySettingsForm(_settings);
        if (form.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        var previousSettings = _settings.Clone();
        if (!TryRegisterHotkeys(form.Settings, out var error))
        {
            TryRegisterHotkeys(previousSettings, out _);
            MessageBox.Show(error, "Switcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _startupManager.SetEnabled(form.Settings.LaunchAtStartup);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            TryRegisterHotkeys(previousSettings, out _);
            MessageBox.Show($"Не удалось обновить автозапуск: {exception.Message}", "Switcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _settings = form.Settings.Clone();

        try
        {
            _settingsStore.Save(_settings);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            ShowNotification("Настройки применены, но не сохранены", exception.Message);
            return;
        }

        RefreshTrayMenu();
        ShowNotification("Горячие клавиши обновлены", _settings.ToHelpText());
    }

    private void OpenHistory()
    {
        using var form = new HistoryForm(_historyStore);
        form.ShowDialog();
    }

    private void RefreshTrayMenu()
    {
        var previousMenu = _notifyIcon.ContextMenuStrip;
        _notifyIcon.ContextMenuStrip = BuildMenu();
        previousMenu?.Dispose();
    }

    private async void ConvertSelectionAsync(ConversionDirection direction)
    {
        var result = await _replacer.ConvertSelectionAsync(direction);
        RecordHistory(direction, result);
        NotifyResult(result);
    }

    private void ConvertClipboard(ConversionDirection direction)
    {
        var result = _replacer.ConvertClipboard(direction);
        RecordHistory(direction, result);
        NotifyResult(result);
    }

    private void RecordHistory(ConversionDirection direction, ReplacementResult result)
    {
        if (!_settings.SaveHistory || result.Status != ReplacementStatus.Success || result.OriginalText is null || result.ConvertedText is null)
        {
            return;
        }

        try
        {
            _historyStore.Add(direction, result.OriginalText, result.ConvertedText, _settings.HistoryLimit);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            ShowNotification("История не сохранена", exception.Message);
        }
    }

    private void NotifyResult(ReplacementResult result)
    {
        if (!_settings.ShowConversionMessages && result.Status is ReplacementStatus.Success or ReplacementStatus.Unchanged)
        {
            return;
        }

        if (result.Status == ReplacementStatus.Success)
        {
            ShowNotification("Switcher", "Текст перекодирован.");
            return;
        }

        ShowNotification("Switcher", result.Message);
    }

    private void ShowNotification(string title, string text)
    {
        var previousPopup = _notificationPopup;
        previousPopup?.Close();
        previousPopup?.Dispose();

        var popup = new NotificationPopupForm(_trayIcon, title, text, durationMilliseconds: 2500);
        _notificationPopup = popup;
        popup.FormClosed += (_, _) =>
        {
            if (ReferenceEquals(_notificationPopup, popup))
            {
                _notificationPopup = null;
            }

            popup.Dispose();
        };
        popup.Show();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _notifyIcon.Visible = false;
            _notificationPopup?.Close();
            _notificationPopup?.Dispose();
            _notifyIcon.Dispose();
            _trayIcon.Dispose();
            _hotkeys.Dispose();
            _replacer.Dispose();
        }

        base.Dispose(disposing);
    }
}
