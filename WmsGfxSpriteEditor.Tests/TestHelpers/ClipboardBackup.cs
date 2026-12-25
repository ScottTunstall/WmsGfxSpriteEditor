using System.Collections.Specialized;

namespace WmsGfxSpriteEditor.Tests.TestHelpers
{
    /// <summary>
    /// Empties the clipboard for a test, and puts back the text, picture or files that the user had on it afterwards.
    /// Anything else that was on the clipboard is lost.
    /// </summary>
    internal sealed class ClipboardBackup : IDisposable
    {
        private const int Retries = 10;
        private const int RetryDelayMilliseconds = 50;

        private readonly DataObject _backup = new();

        public ClipboardBackup()
        {
            foreach (TextDataFormat format in new[] { TextDataFormat.UnicodeText, TextDataFormat.Html, TextDataFormat.Rtf })
            {
                if (Clipboard.ContainsText(format) && ClipboardRetry.GetText(format) is { Length: > 0 } text)
                {
                    _backup.SetText(text, format);
                }
            }

            if (Clipboard.ContainsFileDropList())
            {
                StringCollection files = Clipboard.GetFileDropList();
                _backup.SetFileDropList(files);
            }

            if (Clipboard.ContainsImage())
            {
                _backup.SetImage(ClipboardRetry.GetBitmap());
            }

            Clipboard.Clear();
        }

        public void Dispose()
        {
            if (_backup.GetFormats().Length > 0)
            {
                Clipboard.SetDataObject(_backup, true, Retries, RetryDelayMilliseconds);
            }
            else
            {
                Clipboard.Clear();
            }
        }
    }
}
