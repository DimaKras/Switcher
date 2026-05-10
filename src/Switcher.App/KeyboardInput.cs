using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Switcher.App;

internal static class KeyboardInput
{
    private const int KeyPressedMask = 0x8000;
    private static readonly int[] ModifierKeys =
    {
        NativeMethods.VkShift,
        NativeMethods.VkControl,
        NativeMethods.VkAlt,
        NativeMethods.VkLeftWin,
        NativeMethods.VkRightWin,
        NativeMethods.VkLeftShift,
        NativeMethods.VkRightShift,
        NativeMethods.VkLeftControl,
        NativeMethods.VkRightControl,
        NativeMethods.VkLeftAlt,
        NativeMethods.VkRightAlt
    };

    public static async Task WaitForModifiersReleasedAsync()
    {
        var startedAt = Environment.TickCount64;

        while (AnyModifierPressed())
        {
            if (Environment.TickCount64 - startedAt > 1800)
            {
                break;
            }

            await Task.Delay(20);
        }

        await Task.Delay(35);
    }

    public static void SendShortcut(IntPtr targetWindow, Keys key)
    {
        if (targetWindow != IntPtr.Zero)
        {
            NativeMethods.SetForegroundWindow(targetWindow);
            Thread.Sleep(70);
        }

        ReleasePressedModifiers();
        Thread.Sleep(25);

        SendShortcutInputs(key);
    }

    public static async Task SendShortcutAsync(IntPtr targetWindow, Keys key)
    {
        if (targetWindow != IntPtr.Zero)
        {
            NativeMethods.SetForegroundWindow(targetWindow);
            await Task.Delay(70);
        }

        ReleasePressedModifiers();
        await Task.Delay(25);

        SendShortcutInputs(key);
    }

    private static void SendShortcutInputs(Keys key)
    {
        var inputs = new[]
        {
            CreateKeyInput((ushort)Keys.ControlKey, keyUp: false),
            CreateKeyInput((ushort)key, keyUp: false),
            CreateKeyInput((ushort)key, keyUp: true),
            CreateKeyInput((ushort)Keys.ControlKey, keyUp: true)
        };

        var sent = NativeMethods.SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<NativeMethods.Input>());
        if (sent != inputs.Length)
        {
            throw new Win32Exception(Marshal.GetLastWin32Error(), "Windows did not accept the keyboard input request.");
        }
    }

    private static void ReleasePressedModifiers()
    {
        var inputs = new List<NativeMethods.Input>();

        foreach (var key in ModifierKeys)
        {
            if ((NativeMethods.GetAsyncKeyState(key) & KeyPressedMask) != 0)
            {
                inputs.Add(CreateKeyInput((ushort)key, keyUp: true));
            }
        }

        if (inputs.Count == 0)
        {
            return;
        }

        NativeMethods.SendInput((uint)inputs.Count, inputs.ToArray(), Marshal.SizeOf<NativeMethods.Input>());
    }

    private static bool AnyModifierPressed()
    {
        foreach (var key in ModifierKeys)
        {
            if ((NativeMethods.GetAsyncKeyState(key) & KeyPressedMask) != 0)
            {
                return true;
            }
        }

        return false;
    }

    private static NativeMethods.Input CreateKeyInput(ushort virtualKey, bool keyUp)
    {
        return new NativeMethods.Input
        {
            Type = NativeMethods.InputKeyboard,
            Data = new NativeMethods.InputData
            {
                Keyboard = new NativeMethods.KeyboardInput
                {
                    VirtualKey = virtualKey,
                    ScanCode = 0,
                    Flags = keyUp ? NativeMethods.KeyEventKeyUp : 0,
                    Time = 0,
                    ExtraInfo = UIntPtr.Zero
                }
            }
        };
    }
}
