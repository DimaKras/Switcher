using Switcher.Core;

var converter = new KeyboardLayoutConverter();

AssertEqual("привет", converter.Convert("ghbdtn"), "Auto converts English letters to Russian");
AssertEqual("Привет", converter.Convert("Ghbdtn"), "Auto keeps Russian uppercase intent");
AssertEqual("как дела", converter.Convert("rfr ltkf"), "Auto converts a Russian phrase typed in English layout");
AssertEqual("hello", converter.Convert("руддщ"), "Auto converts English typed in Russian layout");
AssertEqual("Hello", converter.Convert("Руддщ"), "Auto keeps English uppercase intent");
AssertEqual("ёйцукенгшщзхъ", converter.Convert("`qwertyuiop[]"), "Converts top Russian letter row");
AssertEqual("!\"№;%:?*()", converter.Convert("!@#$%^&*()", ConversionDirection.EnglishToRussian), "Converts shifted number row");
AssertEqual("QWERTY", converter.Convert("ЙЦУКЕН", ConversionDirection.RussianToEnglish), "Forced Russian to English");

Console.WriteLine("All layout conversion tests passed.");

static void AssertEqual(string expected, string actual, string testName)
{
    if (!string.Equals(expected, actual, StringComparison.Ordinal))
    {
        throw new InvalidOperationException($"{testName}: expected '{expected}', got '{actual}'.");
    }
}
