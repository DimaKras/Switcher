using System.Text;

namespace Switcher.Core;

public sealed class KeyboardLayoutConverter
{
    private static readonly Dictionary<char, char> EnglishToRussianMap = CreateEnglishToRussianMap();
    private static readonly Dictionary<char, char> RussianToEnglishMap = CreateReverseMap(EnglishToRussianMap);

    public string Convert(string text, ConversionDirection direction = ConversionDirection.Auto)
    {
        ArgumentNullException.ThrowIfNull(text);

        var resolvedDirection = direction == ConversionDirection.Auto
            ? DetectDirection(text)
            : direction;

        var map = resolvedDirection == ConversionDirection.RussianToEnglish
            ? RussianToEnglishMap
            : EnglishToRussianMap;

        return ConvertWithMap(text, map);
    }

    public ConversionDirection DetectDirection(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        var latinCount = 0;
        var cyrillicCount = 0;

        foreach (var character in text)
        {
            if (IsLatinLetter(character))
            {
                latinCount++;
            }
            else if (IsCyrillicLetter(character))
            {
                cyrillicCount++;
            }
        }

        return cyrillicCount > latinCount
            ? ConversionDirection.RussianToEnglish
            : ConversionDirection.EnglishToRussian;
    }

    private static string ConvertWithMap(string text, IReadOnlyDictionary<char, char> map)
    {
        var builder = new StringBuilder(text.Length);

        foreach (var character in text)
        {
            builder.Append(map.TryGetValue(character, out var converted)
                ? converted
                : character);
        }

        return builder.ToString();
    }

    private static Dictionary<char, char> CreateEnglishToRussianMap()
    {
        var map = new Dictionary<char, char>();

        AddPairs(map, "`qwertyuiop[]asdfghjkl;'zxcvbnm,./\\", "ёйцукенгшщзхъфывапролджэячсмитьбю.\\");
        AddPairs(map, "~QWERTYUIOP{}ASDFGHJKL:\"ZXCVBNM<>?|", "ЁЙЦУКЕНГШЩЗХЪФЫВАПРОЛДЖЭЯЧСМИТЬБЮ,/");
        AddPairs(map, "!@#$%^&*()", "!\"№;%:?*()");

        return map;
    }

    private static Dictionary<char, char> CreateReverseMap(Dictionary<char, char> source)
    {
        var reverse = new Dictionary<char, char>();

        foreach (var pair in source)
        {
            reverse[pair.Value] = pair.Key;
        }

        return reverse;
    }

    private static void AddPairs(IDictionary<char, char> map, string source, string target)
    {
        if (source.Length != target.Length)
        {
            throw new InvalidOperationException("Keyboard layout maps must have equal lengths.");
        }

        for (var index = 0; index < source.Length; index++)
        {
            map[source[index]] = target[index];
        }
    }

    private static bool IsLatinLetter(char character)
    {
        return character is >= 'A' and <= 'Z' or >= 'a' and <= 'z';
    }

    private static bool IsCyrillicLetter(char character)
    {
        return character is >= 'А' and <= 'я' or 'Ё' or 'ё';
    }
}
