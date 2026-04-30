namespace Switcher.App;

internal sealed class HotkeyBinding
{
    public Keys Key { get; set; }
    public HotkeyModifiers Modifiers { get; set; }

    public HotkeyBinding()
    {
    }

    public HotkeyBinding(Keys key, HotkeyModifiers modifiers)
    {
        Key = key;
        Modifiers = modifiers;
    }

    public HotkeyBinding Clone()
    {
        return new HotkeyBinding(Key, Modifiers);
    }

    public string ToDisplayText()
    {
        var parts = new List<string>();

        if (Modifiers.HasFlag(HotkeyModifiers.Control))
        {
            parts.Add("Ctrl");
        }

        if (Modifiers.HasFlag(HotkeyModifiers.Alt))
        {
            parts.Add("Alt");
        }

        if (Modifiers.HasFlag(HotkeyModifiers.Shift))
        {
            parts.Add("Shift");
        }

        if (Modifiers.HasFlag(HotkeyModifiers.Win))
        {
            parts.Add("Win");
        }

        parts.Add(GetKeyDisplayName(Key));
        return string.Join("+", parts);
    }

    public string ToSignature()
    {
        return $"{(uint)Modifiers}:{(int)Key}";
    }

    public bool IsValid()
    {
        return Key != Keys.None && (Modifiers & HotkeyModifiers.NoRepeat) == 0 && Modifiers != 0;
    }

    public static string GetKeyDisplayName(Keys key)
    {
        if (key == Keys.Space)
        {
            return "Space";
        }

        if (key >= Keys.D0 && key <= Keys.D9)
        {
            return ((int)(key - Keys.D0)).ToString();
        }

        return key.ToString();
    }
}
