using Switcher.Core;

namespace Switcher.App;

internal sealed class ConversionHistoryItem
{
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.Now;
    public ConversionDirection Direction { get; set; }
    public string OriginalText { get; set; } = string.Empty;
    public string ConvertedText { get; set; } = string.Empty;

    public string DirectionText => Direction switch
    {
        ConversionDirection.EnglishToRussian => "В русский",
        ConversionDirection.RussianToEnglish => "В английский",
        _ => "Авто"
    };
}
