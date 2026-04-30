using System.Runtime.InteropServices;
using Switcher.Core;

namespace Switcher.App;

internal sealed class ClipboardTextReplacer
{
    private readonly KeyboardLayoutConverter _converter = new();
    private bool _isBusy;

    public async Task<ReplacementResult> ConvertSelectionAsync(ConversionDirection direction)
    {
        if (_isBusy)
        {
            return ReplacementResult.Busy();
        }

        _isBusy = true;

        try
        {
            var targetWindow = NativeMethods.GetForegroundWindow();
            await KeyboardInput.WaitForModifiersReleasedAsync();

            var originalClipboard = TryGetClipboardData();
            if (originalClipboard is null)
            {
                return ReplacementResult.ClipboardUnavailable();
            }

            var copySentinel = $"__SWITCHER_COPY_{Guid.NewGuid():N}__";
            if (!TrySetClipboardText(copySentinel))
            {
                return ReplacementResult.ClipboardUnavailable();
            }

            var copyResult = await CopySelectedTextAsync(targetWindow, copySentinel);
            if (copyResult.Status == CopyTextStatus.NoSelection)
            {
                RestoreClipboard(originalClipboard);
                return ReplacementResult.NoSelection();
            }

            if (copyResult.Status == CopyTextStatus.NoText)
            {
                RestoreClipboard(originalClipboard);
                return ReplacementResult.NoText();
            }

            var selectedText = copyResult.Text;
            if (string.IsNullOrWhiteSpace(selectedText))
            {
                RestoreClipboard(originalClipboard);
                return ReplacementResult.NoText();
            }

            var converted = _converter.Convert(selectedText, direction);
            if (converted == selectedText)
            {
                RestoreClipboard(originalClipboard);
                return ReplacementResult.Unchanged();
            }

            if (!TrySetClipboardText(converted))
            {
                RestoreClipboard(originalClipboard);
                return ReplacementResult.ClipboardUnavailable();
            }

            await Task.Delay(60);
            KeyboardInput.SendShortcut(targetWindow, Keys.V);
            await Task.Delay(600);

            RestoreClipboard(originalClipboard);
            return ReplacementResult.Success(selectedText, converted);
        }
        catch (Exception exception)
        {
            return ReplacementResult.Failed(exception.Message);
        }
        finally
        {
            _isBusy = false;
        }
    }

    public ReplacementResult ConvertClipboard(ConversionDirection direction)
    {
        if (!TryGetClipboardText(out var clipboardText) || string.IsNullOrWhiteSpace(clipboardText))
        {
            return ReplacementResult.NoClipboardText();
        }

        var converted = _converter.Convert(clipboardText, direction);
        if (converted == clipboardText)
        {
            return ReplacementResult.Unchanged();
        }

        return TrySetClipboardText(converted)
            ? ReplacementResult.Success(clipboardText, converted)
            : ReplacementResult.ClipboardUnavailable();
    }

    private static IDataObject? TryGetClipboardData()
    {
        return RetryClipboardOperation(() => Clipboard.GetDataObject());
    }

    private static bool TryGetClipboardText(out string text)
    {
        text = string.Empty;

        var value = RetryClipboardOperation(() => GetClipboardTextOrNull());

        if (value is null)
        {
            return false;
        }

        text = value;
        return true;
    }

    private static bool TrySetClipboardText(string text)
    {
        return RetryClipboardOperation(() =>
        {
            Clipboard.SetText(text, TextDataFormat.UnicodeText);
            return true;
        });
    }

    private static async Task<CopyTextResult> CopySelectedTextAsync(IntPtr targetWindow, string sentinel)
    {
        var beforeCopySequence = NativeMethods.GetClipboardSequenceNumber();
        var sawClipboardChange = false;
        var sawEmptyText = false;
        var retriedCopy = false;
        var startedAt = Environment.TickCount64;

        KeyboardInput.SendShortcut(targetWindow, Keys.C);

        while (Environment.TickCount64 - startedAt < 2500)
        {
            var elapsed = Environment.TickCount64 - startedAt;
            if (!retriedCopy && elapsed > 700)
            {
                KeyboardInput.SendShortcut(targetWindow, Keys.C);
                retriedCopy = true;
            }

            var currentSequence = NativeMethods.GetClipboardSequenceNumber();
            if (currentSequence != beforeCopySequence)
            {
                sawClipboardChange = true;
            }

            if (TryGetClipboardText(out var text) && text != sentinel)
            {
                if (!string.IsNullOrWhiteSpace(text))
                {
                    return CopyTextResult.Success(text);
                }

                sawEmptyText = true;
            }

            await Task.Delay(45);
        }

        if (sawEmptyText || sawClipboardChange)
        {
            return CopyTextResult.NoText();
        }

        return CopyTextResult.NoSelection();
    }

    private static string? GetClipboardTextOrNull()
    {
        if (Clipboard.ContainsText(TextDataFormat.UnicodeText))
        {
            return Clipboard.GetText(TextDataFormat.UnicodeText);
        }

        if (Clipboard.ContainsText(TextDataFormat.Text))
        {
            return Clipboard.GetText(TextDataFormat.Text);
        }

        return null;
    }

    private static void RestoreClipboard(IDataObject? originalClipboard)
    {
        if (originalClipboard is null)
        {
            return;
        }

        RetryClipboardOperation(() =>
        {
            Clipboard.SetDataObject(originalClipboard, true);
            return true;
        });
    }

    private static T? RetryClipboardOperation<T>(Func<T> action)
    {
        for (var attempt = 0; attempt < 6; attempt++)
        {
            try
            {
                return action();
            }
            catch (ExternalException)
            {
                Thread.Sleep(35);
            }
            catch (ThreadStateException)
            {
                Thread.Sleep(35);
            }
        }

        return default;
    }

    private enum CopyTextStatus
    {
        Success,
        NoSelection,
        NoText
    }

    private sealed record CopyTextResult(CopyTextStatus Status, string Text)
    {
        public static CopyTextResult Success(string text)
        {
            return new CopyTextResult(CopyTextStatus.Success, text);
        }

        public static CopyTextResult NoSelection()
        {
            return new CopyTextResult(CopyTextStatus.NoSelection, string.Empty);
        }

        public static CopyTextResult NoText()
        {
            return new CopyTextResult(CopyTextStatus.NoText, string.Empty);
        }
    }
}
