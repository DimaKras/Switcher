using System.Runtime.InteropServices;
using Switcher.Core;

namespace Switcher.App;

internal sealed class ClipboardTextReplacer : IDisposable
{
    private readonly KeyboardLayoutConverter _converter = new();
    private readonly SemaphoreSlim _conversionLock = new(1, 1);

    public async Task<ReplacementResult> ConvertSelectionAsync(ConversionDirection direction)
    {
        if (!await _conversionLock.WaitAsync(0))
        {
            return ReplacementResult.Busy();
        }

        IDataObject? originalClipboard = null;

        try
        {
            var targetWindow = NativeMethods.GetForegroundWindow();
            await KeyboardInput.WaitForModifiersReleasedAsync();

            originalClipboard = await TryCreateClipboardSnapshotAsync();
            if (originalClipboard is null)
            {
                return ReplacementResult.ClipboardUnavailable();
            }

            var copySentinel = $"__SWITCHER_COPY_{Guid.NewGuid():N}__";
            if (!await TrySetClipboardTextAsync(copySentinel))
            {
                return ReplacementResult.ClipboardUnavailable();
            }

            var copyResult = await CopySelectedTextAsync(targetWindow, copySentinel);
            if (copyResult.Status == CopyTextStatus.NoSelection)
            {
                return ReplacementResult.NoSelection();
            }

            if (copyResult.Status == CopyTextStatus.NoText)
            {
                return ReplacementResult.NoText();
            }

            var selectedText = copyResult.Text;
            if (string.IsNullOrWhiteSpace(selectedText))
            {
                return ReplacementResult.NoText();
            }

            var converted = _converter.Convert(selectedText, direction);
            if (converted == selectedText)
            {
                return ReplacementResult.Unchanged();
            }

            if (!await TrySetClipboardTextAsync(converted))
            {
                return ReplacementResult.ClipboardUnavailable();
            }

            await Task.Delay(60);
            await KeyboardInput.SendShortcutAsync(targetWindow, Keys.V);
            await Task.Delay(600);

            return ReplacementResult.Success(selectedText, converted);
        }
        catch (Exception exception)
        {
            return ReplacementResult.Failed(exception.Message);
        }
        finally
        {
            await RestoreClipboardAsync(originalClipboard);
            _conversionLock.Release();
        }
    }

    public ReplacementResult ConvertClipboard(ConversionDirection direction)
    {
        if (!_conversionLock.Wait(0))
        {
            return ReplacementResult.Busy();
        }

        try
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
        finally
        {
            _conversionLock.Release();
        }
    }

    public void Dispose()
    {
        _conversionLock.Dispose();
    }

    private static Task<IDataObject?> TryCreateClipboardSnapshotAsync()
    {
        return RetryClipboardOperationAsync(() =>
        {
            var clipboardData = Clipboard.GetDataObject();
            return clipboardData is null ? null : CreateClipboardSnapshot(clipboardData);
        });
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

    private static Task<bool> TrySetClipboardTextAsync(string text)
    {
        return RetryClipboardOperationAsync(() =>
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

        await KeyboardInput.SendShortcutAsync(targetWindow, Keys.C);

        while (Environment.TickCount64 - startedAt < 2500)
        {
            var elapsed = Environment.TickCount64 - startedAt;
            if (!retriedCopy && elapsed > 700)
            {
                await KeyboardInput.SendShortcutAsync(targetWindow, Keys.C);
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

    private static Task RestoreClipboardAsync(IDataObject? originalClipboard)
    {
        if (originalClipboard is null)
        {
            return Task.CompletedTask;
        }

        return RetryClipboardOperationAsync(() =>
        {
            Clipboard.SetDataObject(originalClipboard, true);
            return true;
        });
    }

    private static IDataObject? CreateClipboardSnapshot(IDataObject clipboardData)
    {
        var snapshot = new DataObject();
        var copiedFormats = 0;

        foreach (var format in clipboardData.GetFormats(autoConvert: false))
        {
            try
            {
                var data = clipboardData.GetData(format, autoConvert: false);
                if (data is null)
                {
                    continue;
                }

                snapshot.SetData(format, autoConvert: false, CloneClipboardValue(data));
                copiedFormats++;
            }
            catch (ExternalException)
            {
            }
            catch (NotSupportedException)
            {
            }
            catch (ArgumentException)
            {
            }
        }

        return copiedFormats == 0 ? null : snapshot;
    }

    private static object CloneClipboardValue(object data)
    {
        if (data is MemoryStream memoryStream)
        {
            return new MemoryStream(memoryStream.ToArray());
        }

        if (data is Stream stream)
        {
            var originalPosition = stream.CanSeek ? stream.Position : 0;
            var copy = new MemoryStream();

            if (stream.CanSeek)
            {
                stream.Position = 0;
            }

            stream.CopyTo(copy);
            copy.Position = 0;

            if (stream.CanSeek)
            {
                stream.Position = originalPosition;
            }

            return copy;
        }

        if (data is Image image)
        {
            return image.Clone();
        }

        if (data is Array array)
        {
            return array.Clone();
        }

        if (data is System.Collections.Specialized.StringCollection strings)
        {
            var copy = new System.Collections.Specialized.StringCollection();
            copy.AddRange(strings.Cast<string>().ToArray());
            return copy;
        }

        return data;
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

    private static async Task<T?> RetryClipboardOperationAsync<T>(Func<T> action)
    {
        for (var attempt = 0; attempt < 6; attempt++)
        {
            try
            {
                return action();
            }
            catch (ExternalException)
            {
                await Task.Delay(35);
            }
            catch (ThreadStateException)
            {
                await Task.Delay(35);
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
