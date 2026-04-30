using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Switcher.App;

[Flags]
internal enum HotkeyModifiers : uint
{
    Alt = 0x0001,
    Control = 0x0002,
    Shift = 0x0004,
    Win = 0x0008,
    NoRepeat = 0x4000
}

internal sealed class GlobalHotkeyWindow : NativeWindow, IDisposable
{
    private const int WmHotkey = 0x0312;
    private readonly Dictionary<int, Action> _actions = new();
    private bool _disposed;

    public GlobalHotkeyWindow()
    {
        CreateHandle(new CreateParams());
    }

    public void Register(int id, Keys key, HotkeyModifiers modifiers, Action action)
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(GlobalHotkeyWindow));
        }

        var nativeModifiers = modifiers | HotkeyModifiers.NoRepeat;
        if (!NativeMethods.RegisterHotKey(Handle, id, (uint)nativeModifiers, (uint)key))
        {
            throw new Win32Exception(Marshal.GetLastWin32Error());
        }

        _actions[id] = action;
    }

    public void Unregister(int id)
    {
        if (!_actions.Remove(id))
        {
            return;
        }

        NativeMethods.UnregisterHotKey(Handle, id);
    }

    public void UnregisterAll()
    {
        foreach (var id in _actions.Keys.ToArray())
        {
            Unregister(id);
        }
    }

    protected override void WndProc(ref Message message)
    {
        if (message.Msg == WmHotkey && _actions.TryGetValue(message.WParam.ToInt32(), out var action))
        {
            action();
            return;
        }

        base.WndProc(ref message);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        UnregisterAll();
        DestroyHandle();
        _disposed = true;
    }
}
