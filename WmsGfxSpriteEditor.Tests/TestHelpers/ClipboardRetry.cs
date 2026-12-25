namespace WmsGfxSpriteEditor.Tests.TestHelpers
{
    /// <summary>
    /// Reads the clipboard, trying again if it seems to be empty. Another app, such as the clipboard history in Windows, may
    /// have the clipboard open for a moment after it changes, and Windows Forms then says that there is nothing on it.
    /// </summary>
    internal static class ClipboardRetry
    {
        private static readonly TimeSpan _timeout = TimeSpan.FromSeconds(2);
        private static readonly TimeSpan _delay = TimeSpan.FromMilliseconds(20);

        public static Bitmap GetBitmap()
        {
            Image? image = null;
            WaitUntil(() => (image = Clipboard.GetImage()) != null);
            return Assert.IsType<Bitmap>(image);
        }

        public static string GetText(TextDataFormat format = TextDataFormat.UnicodeText)
        {
            string text = string.Empty;
            WaitUntil(() => (text = Clipboard.GetText(format)).Length > 0);
            return text;
        }

        /// <summary>
        /// Runs an action that throws <see cref="InvalidOperationException"/> if there is nothing on the clipboard to use.
        /// </summary>
        public static void Run(Action action)
        {
            Exception? exception = null;
            WaitUntil(() =>
            {
                exception = Record.Exception(action);
                return exception is not InvalidOperationException;
            });

            Assert.Null(exception);
        }

        /// <summary>
        /// Checks a condition until it is true, or until it has been false for too long.
        /// </summary>
        /// <returns>True if the condition became true; otherwise, false.</returns>
        public static bool WaitUntil(Func<bool> condition)
        {
            long startTime = System.Diagnostics.Stopwatch.GetTimestamp();
            while (!condition())
            {
                if (System.Diagnostics.Stopwatch.GetElapsedTime(startTime) > _timeout)
                {
                    return false;
                }

                Thread.Sleep(_delay);
            }

            return true;
        }
    }
}
