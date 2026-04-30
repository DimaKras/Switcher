using System.Text.Json;
using System.Text.Json.Serialization;

namespace Switcher.App;

internal sealed class HotkeySettingsStore
{
    private readonly JsonSerializerOptions _serializerOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public HotkeySettings Load()
    {
        try
        {
            if (!File.Exists(SettingsPath))
            {
                return HotkeySettings.CreateDefault();
            }

            var json = File.ReadAllText(SettingsPath);
            var settings = JsonSerializer.Deserialize<HotkeySettings>(json, _serializerOptions);

            if (settings is not null && settings.TryValidate(out _))
            {
                return settings;
            }
        }
        catch (IOException)
        {
        }
        catch (JsonException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }

        return HotkeySettings.CreateDefault();
    }

    public void Save(HotkeySettings settings)
    {
        Directory.CreateDirectory(SettingsDirectory);
        var json = JsonSerializer.Serialize(settings, _serializerOptions);
        File.WriteAllText(SettingsPath, json);
    }

    private static string SettingsDirectory
    {
        get
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            return Path.Combine(appData, "Switcher");
        }
    }

    private static string SettingsPath => Path.Combine(SettingsDirectory, "settings.json");
}
