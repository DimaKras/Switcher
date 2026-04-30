using System.Text.Json;
using System.Text.Json.Serialization;
using Switcher.Core;

namespace Switcher.App;

internal sealed class ConversionHistoryStore
{
    private readonly JsonSerializerOptions _serializerOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public IReadOnlyList<ConversionHistoryItem> Load()
    {
        try
        {
            if (!File.Exists(HistoryPath))
            {
                return Array.Empty<ConversionHistoryItem>();
            }

            var json = File.ReadAllText(HistoryPath);
            var history = JsonSerializer.Deserialize<List<ConversionHistoryItem>>(json, _serializerOptions);
            return history is null
                ? Array.Empty<ConversionHistoryItem>()
                : history.OrderByDescending(item => item.CreatedAt).ToList();
        }
        catch (Exception exception) when (exception is IOException or JsonException or UnauthorizedAccessException)
        {
            return Array.Empty<ConversionHistoryItem>();
        }
    }

    public void Add(ConversionDirection direction, string originalText, string convertedText, int limit)
    {
        if (string.IsNullOrWhiteSpace(originalText) || string.IsNullOrWhiteSpace(convertedText))
        {
            return;
        }

        var history = Load().ToList();
        history.Insert(0, new ConversionHistoryItem
        {
            CreatedAt = DateTimeOffset.Now,
            Direction = direction,
            OriginalText = TrimForStorage(originalText),
            ConvertedText = TrimForStorage(convertedText)
        });

        Save(history.Take(Math.Clamp(limit, 1, 200)).ToList());
    }

    public void Clear()
    {
        Save(new List<ConversionHistoryItem>());
    }

    private void Save(IReadOnlyList<ConversionHistoryItem> history)
    {
        Directory.CreateDirectory(SettingsDirectory);
        var json = JsonSerializer.Serialize(history, _serializerOptions);
        File.WriteAllText(HistoryPath, json);
    }

    private static string TrimForStorage(string text)
    {
        const int maxLength = 4000;
        return text.Length <= maxLength ? text : text[..maxLength];
    }

    private static string SettingsDirectory
    {
        get
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            return Path.Combine(appData, "Switcher");
        }
    }

    private static string HistoryPath => Path.Combine(SettingsDirectory, "history.json");
}
