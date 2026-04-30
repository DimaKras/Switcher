namespace Switcher.App;

internal enum ReplacementStatus
{
    Success,
    NoSelection,
    NoText,
    Unchanged,
    Busy,
    ClipboardUnavailable,
    Failed
}

internal sealed record ReplacementResult(
    ReplacementStatus Status,
    string Message,
    string? OriginalText = null,
    string? ConvertedText = null)
{
    public static ReplacementResult Success(string originalText, string convertedText)
    {
        return new ReplacementResult(
            ReplacementStatus.Success,
            "Готово",
            originalText,
            convertedText);
    }

    public static ReplacementResult NoSelection()
    {
        return new ReplacementResult(
            ReplacementStatus.NoSelection,
            "Не получилось скопировать выделение. Выделите текст в обычном окне; для приложений от администратора запустите Switcher от администратора.");
    }

    public static ReplacementResult NoText()
    {
        return new ReplacementResult(
            ReplacementStatus.NoText,
            "Копирование сработало, но текст пока не появился в буфере. Попробуйте еще раз; если это окно администратора, запустите Switcher от администратора.");
    }

    public static ReplacementResult NoClipboardText()
    {
        return new ReplacementResult(
            ReplacementStatus.NoText,
            "В буфере обмена нет текста.");
    }

    public static ReplacementResult Unchanged()
    {
        return new ReplacementResult(
            ReplacementStatus.Unchanged,
            "Текст уже выглядит как нужная раскладка.");
    }

    public static ReplacementResult Busy()
    {
        return new ReplacementResult(
            ReplacementStatus.Busy,
            "Предыдущая конвертация еще выполняется.");
    }

    public static ReplacementResult ClipboardUnavailable()
    {
        return new ReplacementResult(
            ReplacementStatus.ClipboardUnavailable,
            "Буфер обмена временно занят другим приложением.");
    }

    public static ReplacementResult Failed(string details)
    {
        return new ReplacementResult(
            ReplacementStatus.Failed,
            $"Не удалось выполнить конвертацию: {details}");
    }
}
