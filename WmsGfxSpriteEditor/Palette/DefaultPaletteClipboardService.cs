using WmsGfxSpriteEditor.Extensions;

namespace WmsGfxSpriteEditor.Palette
{
    public class DefaultPaletteClipboardService : IPaletteClipboardService
    {
        // Bigger than any sprite, so that the editor won't offer to paste a swatch over the active sprite.
        private const int SwatchSize = 64;

        // Another app may have the clipboard open for a moment, so try again if it does.
        private const int ClipboardRetries = 5;
        private const int ClipboardRetryDelayMilliseconds = 50;

        public string CopyAsRGBString(Color color)
        {
            string asRGB = $"{color.R},{color.G},{color.B}";
            Clipboard.SetText(asRGB);
            return asRGB;
        }

        public string CopyAsHexString(Color color)
        {
            string asHex = color.ToHexString();
            Clipboard.SetText(asHex);
            return asHex;
        }

        public void CopyAsColour(Color color)
        {
            using Bitmap swatch = new(SwatchSize, SwatchSize);
            using (Graphics graphics = Graphics.FromImage(swatch))
            {
                graphics.Clear(color);
            }

            DataObject data = new();
            data.SetImage(swatch);
            data.SetText(color.ToHexString());

            Clipboard.SetDataObject(data, true, ClipboardRetries, ClipboardRetryDelayMilliseconds);
        }
    }
}