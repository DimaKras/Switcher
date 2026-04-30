namespace Switcher.App;

internal sealed class HotkeySettings
{
    public HotkeyBinding Auto { get; set; } = new(Keys.Space, HotkeyModifiers.Control | HotkeyModifiers.Alt);
    public HotkeyBinding ToRussian { get; set; } = new(Keys.R, HotkeyModifiers.Control | HotkeyModifiers.Alt);
    public HotkeyBinding ToEnglish { get; set; } = new(Keys.E, HotkeyModifiers.Control | HotkeyModifiers.Alt);
    public bool ShowConversionMessages { get; set; } = true;
    public bool LaunchAtStartup { get; set; }
    public bool SaveHistory { get; set; } = true;
    public int HistoryLimit { get; set; } = 30;

    public static HotkeySettings CreateDefault()
    {
        return new HotkeySettings();
    }

    public HotkeySettings Clone()
    {
        return new HotkeySettings
        {
            Auto = Auto.Clone(),
            ToRussian = ToRussian.Clone(),
            ToEnglish = ToEnglish.Clone(),
            ShowConversionMessages = ShowConversionMessages,
            LaunchAtStartup = LaunchAtStartup,
            SaveHistory = SaveHistory,
            HistoryLimit = HistoryLimit
        };
    }

    public IEnumerable<(string Label, HotkeyBinding Binding)> Enumerate()
    {
        yield return ("Авто", Auto);
        yield return ("В русский", ToRussian);
        yield return ("В английский", ToEnglish);
    }

    public bool TryValidate(out string message)
    {
        foreach (var (label, binding) in Enumerate())
        {
            if (!binding.IsValid())
            {
                message = $"Для действия \"{label}\" выберите клавишу и хотя бы один модификатор.";
                return false;
            }
        }

        var duplicates = Enumerate()
            .GroupBy(item => item.Binding.ToSignature())
            .FirstOrDefault(group => group.Count() > 1);

        if (duplicates is not null)
        {
            message = $"Комбинация {duplicates.First().Binding.ToDisplayText()} назначена на несколько действий.";
            return false;
        }

        if (HistoryLimit is < 1 or > 200)
        {
            message = "Размер истории должен быть от 1 до 200 записей.";
            return false;
        }

        message = string.Empty;
        return true;
    }

    public string ToHelpText()
    {
        return $"Авто: {Auto.ToDisplayText()}; в русский: {ToRussian.ToDisplayText()}; в английский: {ToEnglish.ToDisplayText()}.";
    }
}
