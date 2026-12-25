using WmsGfxSpriteEditor.Palette;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.DefaultPaletteClipboardServiceTests.CopyAsColourTests
{
    public sealed class CopyAsColourTests
    {
        [StaFact]
        public void Should_CopySwatchAndHexadecimalText_When_ColourIsGiven()
        {
            using ClipboardBackup backup = new();
            Color colour = Color.FromArgb(240, 0, 10);

            new DefaultPaletteClipboardService().CopyAsColour(colour);

            using Bitmap swatch = ClipboardRetry.GetBitmap();
            Assert.Equal(new Size(64, 64), swatch.Size);
            Assert.Equal(colour, swatch.GetPixel(0, 0));
            Assert.Equal(colour, swatch.GetPixel(63, 63));
            Assert.Equal("#F0000A", ClipboardRetry.GetText());
        }
    }
}
